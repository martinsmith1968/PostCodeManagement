using CommandLine;
using DNX.Extensions.Strings;
using ONSPostcodeData.Models;
using ONSPostcodeData.Repository;
using PostCodeProcessor.Commands.Interfaces;
using PostCodeProcessor.Exceptions;
using PostCodeProcessor.Extensions;
using PostCodeProcessor.Repository;
using Serilog;
using StructureMap;

#pragma warning disable CA2208  // Argument Exception ParamName

namespace PostCodeProcessor.Commands;

public class UpdateDBCommand : ICommand
{
    /// <summary>
    /// Use the ONS Data to populate a Target DB
    /// </summary>
    [Verb("update", HelpText = "Update the Target DB from the ONS data")]
    public class UpdateDBOptions : BaseCommandOptions, ICommandOptions, IValidatable
    {
        [Option('c', "postCode", Required = false)]
        public string PostCode { get; set; }

        [Option('w', "outwardCode", Required = false)]
        public string OutwardCode { get; set; }

        [Option('o', "overwrite", Required = false, Default = false)]
        public bool Overwrite { get; set; }

        [Option('p', "preview", Required = false, Default = false)]
        public bool PreviewOnly { get; set; }

        public void Validate()
        {
            if (!PostCode.IsNullOrWhiteSpace() && !OutwardCode.IsNullOrWhiteSpace())
                throw new ArgumentException("", $"You cannot specify both a {nameof(PostCode)} and an {nameof(OutwardCode)}");
        }

        public void Execute(IContainer container)
        {
            container.GetInstance<UpdateDBCommand>()
                .Execute();
        }
    }

    private readonly ILogger _logger;
    private readonly IONSRepository _onsRepository;
    private readonly IPurplebricksSQLRepository _purplebricksSQLRepository;
    private readonly UpdateDBOptions _options;

    public UpdateDBCommand(
        ILogger logger,
        IONSRepository onsRepository,
        IPurplebricksSQLRepository purplebricksSQLRepository,
        UpdateDBOptions options
    )
    {
        _logger = logger;
        _onsRepository = onsRepository;
        _purplebricksSQLRepository = purplebricksSQLRepository;
        _options = options;
    }


    private Dictionary<string, TravelToWorkAreaRecord> _travelToWorkAreas;
    private Dictionary<string, TravelToWorkAreaRecord> GetTravelToWorkAreas()
    {
        _travelToWorkAreas ??= _onsRepository.GetTravelToWorkAreas()
            .ToDictionary(x => x.Code, x => x);

        return _travelToWorkAreas;
    }

    private Dictionary<string, WardRecord> _wards;

    private Dictionary<string, WardRecord> GetWards()
    {
        _wards ??= _onsRepository.GetWards()
            .ToDictionary(x => x.Code, x => x);

        return _wards;
    }

    public void Execute()
    {
        if (!_options.OutwardCode.IsNullOrWhiteSpace())
        {
            var postCodes = _onsRepository.GetPostCodesByOutwardCode(_options.OutwardCode);
            foreach (var postCode in postCodes)
            {
                CompareAndUpdate(postCode);
            }
        }
        else if (!_options.PostCode.IsNullOrWhiteSpace())
        {
            var outwardCode = _options.PostCode[..4];
            while (!outwardCode.IsNullOrEmpty())
            {
                if (_onsRepository.IsOutwardCodeValid(outwardCode))
                    break;

                outwardCode = outwardCode[..^1];
            }

            if (outwardCode.IsNullOrEmpty())
                throw new ArgumentOutOfRangeException(nameof(_options.OutwardCode), "Outward Code is invalid or unknown");

            var postCode = _onsRepository.GetPostCodesByOutwardCode(outwardCode)
                .FirstOrDefault(pc => _options.PostCode.Equals(pc.Code, StringComparison.OrdinalIgnoreCase));

            CompareAndUpdate(postCode);
        }
        else
        {
            var postCodes = _onsRepository.GetAllPostCodes();
            foreach (var postCode in postCodes)
            {
                CompareAndUpdate(postCode);
            }
        }
    }

    private void CompareAndUpdate(PostCodeRecord postCodeRecord)
    {
        _logger.Information("Reading: {PostCode}", postCodeRecord.Code);

        GetTravelToWorkAreas().TryGetValue(postCodeRecord.ttwa, out var travelToWorkAreaRecord);
        GetWards().TryGetValue(postCodeRecord.osward, out var wardRecord);

        var postCodeEntity = _purplebricksSQLRepository.GetPostCode(postCodeRecord.Code);
        if (postCodeEntity == null)
        {
            postCodeEntity = postCodeRecord.ToEntity(travelToWorkAreaRecord, wardRecord);

            _logger.Information("Adding: {PostCode} - {Definition}", postCodeRecord.Code, postCodeEntity.ToDefinition());
            _purplebricksSQLRepository.AddPostCode(postCodeEntity);
        }
        else
        {
            if (!_options.Overwrite)
            {
                _logger.Warning("Ignoring Existing: {PostCode}", postCodeRecord.Code);
                return;
            }

            _logger.Information("Comparing: {PostCode}", postCodeRecord.Code);

            if (!postCodeEntity.AreEqual(postCodeRecord, travelToWorkAreaRecord, wardRecord, out var differences))
            {
                postCodeEntity.UpdateFrom(postCodeRecord, travelToWorkAreaRecord, wardRecord);

                _logger.Information("Updating: {PostCode} - {Differences}", postCodeRecord.Code, differences);
                _purplebricksSQLRepository.UpdatePostCode(postCodeEntity);
            }
        }
    }
}
