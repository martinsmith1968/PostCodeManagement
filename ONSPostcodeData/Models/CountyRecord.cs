using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;

public class CountyRecord : ICodedRecord, INamedRecord
{
    [Name("CTY23CD")]
    public string Code { get; set; }

    [Name("CTY23NM")]
    public string Name { get; set; }
}
