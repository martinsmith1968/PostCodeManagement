using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;
public class LocalAuthorityDistrictRecord : ICodedRecord, INamedRecord
{
    [Name("LAD23CD")]
    public string Code { get; set; }

    [Name("LAD23NM")]
    public string Name { get; set; }

    public string LAU121CD { get; set; }

    public string LAU121NM { get; set; }

    public string ITL321CD { get; set; }

    public string ITL321NM { get; set; }

    public string ITL221CD { get; set; }

    public string ITL221NM { get; set; }

    public string ITL121CD { get; set; }

    public string ITL121NM { get; set; }
}
