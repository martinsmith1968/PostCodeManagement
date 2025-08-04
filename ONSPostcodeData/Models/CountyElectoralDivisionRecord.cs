using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;

public class CountyElectoralDivisionRecord : ICodedRecord, INamedRecord
{
    [Name("CED23CD")]
    public string Code { get; set; }

    [Name("CED23NM")]
    public string Name { get; set; }
}
