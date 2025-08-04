using System.Reflection;
using CommandLine;
using DNX.Extensions.Reflection;
using DNX.Extensions.Strings;
using Microsoft.Extensions.Configuration;
using ONSPostcodeData.Configuration;
using ONSPostcodeData.Repository;
using PostCodeProcessor.Commands;
using PostCodeProcessor.Commands.Interfaces;
using PostCodeProcessor.Exceptions;
using PostCodeProcessor.Extensions;
using PostCodeProcessor.Repository;
using Serilog;
using Serilog.Core;
using StructureMap;

// ReSharper disable InconsistentNaming

namespace PostCodeProcessor;

internal class Program
{
    private const string ConnectionStringKey_PurplebricksDatabase = "PBCommon";
    private const string ConnectionStringKey_ONSDataPath = "ONSDataPath";

    private static Logger _logger = null;

    private static int Main(string[] args)
    {
        try
        {
            var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
                .CoalesceNullOrWhitespaceWith("Development");

            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", false)
                .AddJsonFile($"appsettings.{environment}.json", true)
                .Build();

            _logger = new LoggerConfiguration()
                .ReadFrom.Configuration(configuration)
                .CreateLogger();

            var onsConfiguration = new ONSConfiguration()
            {
                BasePath = configuration.GetConnectionString(ConnectionStringKey_ONSDataPath)
                    .ReplaceEnvironmentVariables()
                    .FixPathSeparators()
            };

            var commandTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => !t.IsAbstract)
                .Where(t => t.GetInterfaces().Contains(typeof(ICommand)))
                .ToArray();

            var commandOptionsTypes = Assembly.GetExecutingAssembly()
                .GetTypes()
                .Where(t => !t.IsAbstract)
                .Where(t => t.GetInterfaces().Contains(typeof(ICommandOptions)))
                .Where(t => t.HasTypeAttributes<VerbAttribute>(true))
                .ToArray();

            var container = new Container(c =>
                {
                    c.For(typeof(ILogger)).Use(_logger);
                    c.For<ONSConfiguration>().Use(onsConfiguration);
                    c.For<IONSRepository>().Use<ONSRepository>();
                    c.For<IPurplebricksSQLRepository>()
                        .Use(
                            new PurplebricksSQLRepository(
                                _logger,
                                configuration.GetConnectionString(ConnectionStringKey_PurplebricksDatabase)
                            )
                        );
                    c.Scan(x =>
                        {
                            x.TheCallingAssembly();
                            x.RegisterConcreteTypesAgainstTheFirstInterface();

                            x.Include(type =>
                                commandTypes.Contains(type)
                            );
                        }
                    );
                }
            );

            _logger.Information("Starting application...");

            Parser.Default.ParseArguments(args, commandOptionsTypes.ToArray())
                .WithParsed<ICommandOptions>(c =>
                    {
                        if (c is IValidatable validatable)
                            validatable.Validate();

                        if (c is BaseCommandOptions baseCommandOptions)
                            onsConfiguration.Update(baseCommandOptions);

                        container.Configure(config =>
                            {
                                config.For(c.GetType()).Use(c);
                            }
                        );

                        c.Execute(container);
                    }
                )
                .WithNotParsed(errors =>
                    throw new AggregateErrorException(errors.Select(e => e.ToString()))
                );

            return 0;
        }
        catch (ArgumentException ex)
        {
            Console.Error.WriteLine($"ERROR: {ex.Message}");
            _logger?.Error(ex, ex.Message);

            return 1;
        }
        catch (Exception ex)
        {
            if (_logger == null)
                Console.Error.WriteLine($"ERROR: {ex.Message}");
            else
                _logger.Error(ex, ex.Message);

            return 2;
        }
        finally
        {
            _logger?.Information("Application finished.");
        }
    }
}
