using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;
public class RegionRecord : ICodedRecord, IONSClassificationCoded, INamedRecord, IWelshNamedRecord
{
    [Name("RGN20CD")]
    public string Code { get; set; }

    [Name("RGN20CDO")]
    public string ONSClassificationCode { get; set; }

    [Name("RGN20NM")]
    public string Name { get; set; }

    [Name("RGN20NMW")]
    public string Name_Welsh { get; set; }
}
