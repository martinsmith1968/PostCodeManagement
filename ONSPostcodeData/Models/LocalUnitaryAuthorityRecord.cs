using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;
public class LocalUnitaryAuthorityRecord : ICodedRecord, INamedRecord, IWelshNamedRecord
{
    [Name("LAD23CD")]
    public string Code { get; set; }

    [Name("LAD23NM")]
    public string Name { get; set; }

    [Name("LAD23NMW")]
    public string Name_Welsh { get; set; }
}
