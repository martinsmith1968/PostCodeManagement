using CommandLine;
using ONSPostcodeData.Repository;
using PostCodeProcessor.Commands.Interfaces;
using Serilog;
using StructureMap;

namespace PostCodeProcessor.Commands;

public class ShitCommand : ICommand
{
    private readonly ILogger _logger;
    private readonly IONSRepository _onsRepository;
    private readonly ShitOptions _options;

    [Verb("shit", HelpText = "The shit")]
    public class ShitOptions : BaseCommandOptions, ICommandOptions
    {






        public void Execute(IContainer container)
        {
            container.GetInstance<ShitCommand>()
                .Execute();
        }
    }

    public ShitCommand(
        ILogger logger,
        IONSRepository onsRepository,
        ShitOptions options
        )
    {
        _logger = logger;
        _onsRepository = onsRepository;
        _options = options;
    }

    public void Execute()
    {
        _logger.Information("ShitCommand executed");

        _logger.Debug("ONSDataPath = {0}", _options.ONSDataPath);
    }
}
