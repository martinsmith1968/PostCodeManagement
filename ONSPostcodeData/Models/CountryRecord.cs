using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

// ReSharper disable InconsistentNaming

namespace ONSPostcodeData.Models;

public class CountryRecord : ICodedRecord, IONSClassificationCoded, INamedRecord, IWelshNamedRecord
{
    [Name("CTRY12CD")]
    public string Code { get; set; }

    [Name("CTRY12CDO")]
    public string ONSClassificationCode { get; set; }

    [Name("CTRY12NM")]
    public string Name { get; set; }

    [Name("CTRY12NMW")]
    public string Name_Welsh { get; set; }
}
