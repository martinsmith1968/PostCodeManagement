using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using CsvHelper;
using DNX.Extensions.Strings;
using ONSPostcodeData.Configuration;
using ONSPostcodeData.Models;
using ONSPostcodeData.Models.Interfaces;

// ReSharper disable InconsistentNaming

namespace ONSPostcodeData.Repository;

public class ONSRepository : IONSRepository
{
    private readonly ONSConfiguration _configuration;

    private const string PostCode_DataPath = @"Data\multi_csv";
    private const string Documents_DataPath = @"Documents";

    public ONSRepository(ONSConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void Validate()
    {
        var outwardCodeFilenames = GetPostCodesOutwardCodeFilenames();
        if (!outwardCodeFilenames.Any())
            throw new FileNotFoundException($"No outward code files found in {Path.Combine(_configuration.BasePath, PostCode_DataPath)}.");
    }

    public IList<PostCodeRecord> GetAllPostCodes()
    {
        var outwardCodes = GetPostCodesOutwardCodes();

        var postCodes = new List<PostCodeRecord>();

        foreach (var outwardCode in outwardCodes)
        {
            postCodes.AddRange(GetPostCodesByOutwardCode(outwardCode));
        }

        return postCodes;
    }

    public IList<PostCodeRecord> GetPostCodesByOutwardCode(string outwardCode)
    {
        var dataPath = Path.Combine(_configuration.BasePath, PostCode_DataPath);
        var filename = Path.Join(dataPath, GetPostCodesOutwardCodeFilename(outwardCode));

        return GetDataRecords<PostCodeRecord>(filename);
    }

    public string GetPostCodesOutwardCodeFilename(string outwardCode)
    {
        return $"{_configuration.Identifier}_{outwardCode}.csv";
    }

    public IList<string> GetPostCodesOutwardCodeFilenames()
    {
        var dataPath = Path.Combine(_configuration.BasePath, PostCode_DataPath);
        var filenames = Directory.GetFiles(dataPath, "*.csv", SearchOption.TopDirectoryOnly);

        return filenames;
    }

    public IList<string> GetPostCodesOutwardCodes()
    {
        var filenames = GetPostCodesOutwardCodeFilenames();

        var postcodes = filenames
            .Select(fn => fn
                .BeforeLast(".")
                .AfterLast("_")
            )
            .Where(pc => !string.IsNullOrEmpty(pc))
            .ToList();

        return postcodes;
    }

    public bool IsOutwardCodeValid(string outwardCode)
    {
        var filename = GetPostCodesOutwardCodeFilename(outwardCode);

        return File.Exists(Path.Combine(_configuration.BasePath, PostCode_DataPath, filename));
    }

    private string GetDataFileName(string relativeDataPath, string filePattern)
    {
        var dataPath = Path.Combine(_configuration.BasePath, relativeDataPath);
        var filenames = Directory.GetFiles(dataPath, filePattern, SearchOption.TopDirectoryOnly);

        return filenames.SingleOrDefault();
    }

    private static IList<T> GetDataRecords<T>(string filename)
    {
        if (string.IsNullOrEmpty(filename))
        {
            return new List<T>();
        }

        using var reader = new StreamReader(filename);
        var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        var records = csv.GetRecords<T>()
            .ToList();
        return records;
    }

    private static Dictionary<V, T>GetDataRecordsIndexed<V, T>(IList<T> records, Func<T, V> indexFunc)
    {
        var indexedRecords = records.ToDictionary(indexFunc);
        return indexedRecords;
    }

    private static Dictionary<string, T> GetDataRecordsIndexed<T>(IList<T> records)
        where T : ICodedRecord
        => GetDataRecordsIndexed(records, x => x.Code);

    private string GetCountriesFileName() => GetDataFileName(Documents_DataPath, "Country names*.csv");
    public IList<CountryRecord> GetCountries() => GetDataRecords<CountryRecord>(GetCountriesFileName());
    public IDictionary<string, CountryRecord> GetCountriesIndexed() => GetDataRecordsIndexed(GetCountries());

    private string GetCountiesFileName() => GetDataFileName(Documents_DataPath, "County names*.csv");
    public IList<CountyRecord> GetCounties() => GetDataRecords<CountyRecord>(GetCountiesFileName());

    private string GetRegionsFileName() => GetDataFileName(Documents_DataPath, "Region names*.csv");
    public IList<RegionRecord> GetRegions() => GetDataRecords<RegionRecord>(GetRegionsFileName());

    private string GetCountyElectoralDivisionsFileName() => GetDataFileName(Documents_DataPath,"County Electoral Division names*.csv");
    public IList<CountyElectoralDivisionRecord> GetCountyElectoralDivisions() => GetDataRecords<CountyElectoralDivisionRecord>(GetCountyElectoralDivisionsFileName());

    private string GetLocalUnitaryAuthoritiesFileName() => GetDataFileName(Documents_DataPath, "LA_UA names*.csv");
    public IList<LocalUnitaryAuthorityRecord> GetLocalUnitaryAuthorities() => GetDataRecords<LocalUnitaryAuthorityRecord>(GetLocalUnitaryAuthoritiesFileName());

    private string GetLocalAuthorityDistrictsFileName() => GetDataFileName(Documents_DataPath,"LAD*_LAU*.csv");
    public IList<LocalAuthorityDistrictRecord> GetLocalAuthorityDistricts() => GetDataRecords<LocalAuthorityDistrictRecord>(GetLocalAuthorityDistrictsFileName());

    private string GetWardsFileName() => GetDataFileName(Documents_DataPath, "Ward names*.csv");
    public IList<WardRecord> GetWards() => GetDataRecords<WardRecord>(GetWardsFileName());

    private string GetParliamentaryConstituenciesFileName() => GetDataFileName(Documents_DataPath, "*Parliamentary Constituency names*.csv");
    public IList<ParliamentaryConstituencyRecord> GetParliamentaryConstituencies() => GetDataRecords<ParliamentaryConstituencyRecord>(GetParliamentaryConstituenciesFileName());

    private string GetTravelToWorkAreaFileName() => GetDataFileName(Documents_DataPath, "TTWA names*.csv");
    public IList<TravelToWorkAreaRecord> GetTravelToWorkAreas() => GetDataRecords<TravelToWorkAreaRecord>(GetTravelToWorkAreaFileName());
}
