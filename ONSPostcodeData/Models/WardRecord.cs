using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;

public class WardRecord : ICodedRecord, INamedRecord, IWelshNamedRecord
{
    [Name("WD23CD")]
    public string Code { get; set; }

    [Name("WD23NM")]
    public string Name { get; set; }

    [Name("WD23NMW")]
    public string Name_Welsh { get; set; }
}
