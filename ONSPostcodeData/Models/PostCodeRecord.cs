// ReSharper disable InconsistentNaming

using CsvHelper.Configuration.Attributes;
using ONSPostcodeData.Models.Interfaces;

namespace ONSPostcodeData.Models;

public class PostCodeRecord : ICodedRecord
{
    [Name("pcd")]
    public string Code { get; set; }

    public string pcd2 { get; set; }

    public string pcds { get; set; }

    public string dointr { get; set; }

    public string doterm { get; set; }

    public string oscty { get; set; }

    public string ced { get; set; }

    public string oslaua { get; set; }

    public string osward { get; set; }

    public string parish { get; set; }

    public string usertype { get; set; }

    public string oseast1m { get; set; }

    public string osnrth1m { get; set; }

    public string osgrdind { get; set; }

    public string oshlthau { get; set; }

    public string nhser { get; set; }

    public string ctry { get; set; }

    public string rgn { get; set; }

    public string streg { get; set; }

    public string pcon { get; set; }

    public string eer { get; set; }

    public string teclec { get; set; }

    public string ttwa { get; set; }

    public string pct { get; set; }

    public string itl { get; set; }

    public string statsward { get; set; }

    public string oa01 { get; set; }

    public string casward { get; set; }

    public string npark { get; set; }

    public string lsoa01 { get; set; }

    public string msoa01 { get; set; }

    public string ur01ind { get; set; }

    public string oac01 { get; set; }

    public string oa11 { get; set; }

    public string lsoa11 { get; set; }

    public string msoa11 { get; set; }

    public string wz11 { get; set; }

    public string sicbl { get; set; }

    public string bua11 { get; set; }

    public string buasd11 { get; set; }

    public string ru11ind { get; set; }

    public string oac11 { get; set; }

    [Name("lat")]
    public decimal Latitude { get; set; }

    [Name("long")]
    public decimal Longitude { get; set; }

    public string lep1 { get; set; }

    public string lep2 { get; set; }

    public string pfa { get; set; }

    public string imd { get; set; }

    public string calncv { get; set; }

    public string icb { get; set; }

    public string oa21 { get; set; }

    public string lsoa21 { get; set; }

    public string msoa21 { get; set; }
}
