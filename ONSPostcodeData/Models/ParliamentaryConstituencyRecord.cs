using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;

public class ParliamentaryConstituencyRecord : ICodedRecord, INamedRecord
{
    [Name("PCON14CD")]
    public string Code { get; set; }

    [Name("PCON14NM")]
    public string Name { get; set; }
}
