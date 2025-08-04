using System.Text;
using CommandLine;
using DNX.Extensions.Linq;
using DNX.Extensions.Strings;
using ONSPostcodeData.Models.Interfaces;
using ONSPostcodeData.Repository;
using PostCodeProcessor.Commands.Interfaces;
using PostCodeProcessor.Extensions;
using Serilog;
using StructureMap;

namespace PostCodeProcessor.Commands;

[Verb("show", HelpText = "Run queries against the ONS Data")]
public class ShowDataCommand : ICommand
{
    private readonly ILogger _logger;
    private readonly IONSRepository _onsRepository;
    private readonly ShowDataOptions _options;

    public class ShowDataOptions : BaseCommandOptions, ICommandOptions
    {
        [Option('d', "debug", Required = false, HelpText = "Show debug information")]
        public bool Debug { get; set; }

        [Option('v', "verbose", Required = false, HelpText = "Show verbose information")]
        public bool Verbose { get; set; }

        public void Execute(IContainer container)
        {
            var command = container.GetInstance<ShowDataCommand>();
            command.Execute();
        }
    }

    public ShowDataCommand(
        ILogger logger,
        IONSRepository onsRepository,
        ShowDataOptions options
    )
    {
        _logger = logger;
        _onsRepository = onsRepository;
        _options = options;
    }

    public void Execute()
    {
        var countries = _onsRepository.GetCountries();
        Show(_logger, countries, nameof(countries));

        var countriesIndexed = _onsRepository.GetCountriesIndexed();
        Show(_logger, countriesIndexed, nameof(countriesIndexed));

        var counties = _onsRepository.GetCounties();
        Show(_logger, counties, nameof(counties));

        var regions = _onsRepository.GetRegions();
        Show(_logger, regions, nameof(regions));

        var countyElectoralDivisions = _onsRepository.GetCountyElectoralDivisions();
        Show(_logger, countyElectoralDivisions, nameof(countyElectoralDivisions));

        var localUnitaryAuthorities = _onsRepository.GetLocalUnitaryAuthorities();
        Show(_logger, localUnitaryAuthorities, nameof(localUnitaryAuthorities));

        var localAuthorityDistricts = _onsRepository.GetLocalAuthorityDistricts();
        Show(_logger, localAuthorityDistricts, nameof(localAuthorityDistricts));

        var wards = _onsRepository.GetWards();
        Show(_logger, wards, nameof(wards));

        var travelToWorkAreas = _onsRepository.GetTravelToWorkAreas();
        Show(_logger, travelToWorkAreas, nameof(travelToWorkAreas));

        var parliamentaryConstituencies = _onsRepository.GetParliamentaryConstituencies();
        Show(_logger, parliamentaryConstituencies, nameof(parliamentaryConstituencies));

        var postCodeOutwardCodes = _onsRepository.GetPostCodesOutwardCodes();
        Show(_logger, postCodeOutwardCodes, nameof(postCodeOutwardCodes));

        var outwardCode = postCodeOutwardCodes.GetRandomItem();
        var postCodes = _onsRepository.GetPostCodesByOutwardCode(outwardCode);
        Show(_logger, postCodes, nameof(postCodes), count: 50, $"OutwardCode: {outwardCode}", record => $" [Lat: {record.Latitude}, Long: {record.Longitude}]");
    }

    private static void Show<T>(ILogger logger, IList<T> records,
        string variableName = "",
        int count = 10,
        string subtitle = null,
        Func<T, string> additionalText = null
    )
    {
        variableName = variableName.CoalesceNullOrWhitespaceWith(typeof(T).Name);

        logger.Debug(new string('-', 100));
        if (!subtitle.IsNullOrWhiteSpace())
            logger.Debug(subtitle);

        var limit = count < records.Count ? count : 0;

        logger.Debug("Items: {ItemType} (Top {limit})",
            typeof(T).Name,
            limit > 0 ? limit : "All"
        );

        var index = 0;
        foreach (var record in records.Take(count))
        {
            ++index;

            logger.Debug("{index}: {displayText}",
                index,
                GetItemDisplayText(record) + additionalText?.Invoke(record)
            );
        }
        logger.Debug("Found: {Count} {VariableName}",
            records.Count,
            variableName
        );
    }

    private static void Show<T>(ILogger logger, IDictionary<string, T> records,
        string variableName = "",
        int count = 10,
        string subtitle = null,
        Func<T, string> additionalText = null
    )
    {
        variableName = variableName.CoalesceNullOrWhitespaceWith(typeof(T).Name);

        logger.Debug(new string('-', 100));
        if (!subtitle.IsNullOrWhiteSpace())
            logger.Debug(subtitle);

        var limit = count < records.Count ? count : 0;

        logger.Debug("Items: {ItemType} (Top {limit})",
            typeof(T).Name,
            limit > 0 ? limit : "All"
        );

        var index = 0;
        foreach (var record in records.Take(count))
        {
            ++index;

            logger.Debug("{index}: [{key}] {displayText}",
                index,
                record.Key,
                GetItemDisplayText(record.Value) + additionalText?.Invoke(record.Value)
            );
        }
        logger.Debug("Found: {Count} {VariableName}",
            records.Count,
            variableName
        );
    }

    private static StringBuilder GetItemDisplayText<T>(T record)
    {
        var sb = new StringBuilder();

        if (record is string text)
            sb.Append(text);

        if (record is ICodedRecord codedRecord)
            sb.Append($" Code: {codedRecord.Code}");

        if (record is INamedRecord namedRecord)
            sb.Append($" Name: {namedRecord.Name}");

        if (record is IWelshNamedRecord welshNamedRecord && !string.IsNullOrWhiteSpace(welshNamedRecord.Name_Welsh))
            sb.Append($" ({welshNamedRecord.Name_Welsh})");

        if (sb.Length == 0)
        {
            sb.Append(record.ToDefinition());
        }

        return sb;
    }
}
