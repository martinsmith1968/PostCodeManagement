using CsvHelper.Configuration.Attributes;

namespace ONSPostcodeData.Models;
public class TravelToWorkAreaRecord
{
    [Name("TTWA11CD")]
    public string Code { get; set; }

    [Name("TTWA11NM")]
    public string Name { get; set; }
}
