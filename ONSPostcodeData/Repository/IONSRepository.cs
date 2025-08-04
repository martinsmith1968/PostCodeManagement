using System.Collections.Generic;
using ONSPostcodeData.Models;

namespace ONSPostcodeData.Repository;

public interface IONSRepository
{
    void Validate();

    IList<PostCodeRecord> GetAllPostCodes();
    IList<PostCodeRecord> GetPostCodesByOutwardCode(string outwardCode);
    IList<string> GetPostCodesOutwardCodes();
    bool IsOutwardCodeValid(string outwardCode);

    IList<CountryRecord> GetCountries();
    IDictionary<string, CountryRecord> GetCountriesIndexed();
    IList<CountyRecord> GetCounties();
    IList<RegionRecord> GetRegions();
    IList<CountyElectoralDivisionRecord> GetCountyElectoralDivisions();
    IList<LocalUnitaryAuthorityRecord> GetLocalUnitaryAuthorities();
    IList<LocalAuthorityDistrictRecord> GetLocalAuthorityDistricts();
    IList<WardRecord> GetWards();
    IList<ParliamentaryConstituencyRecord> GetParliamentaryConstituencies();
    IList<TravelToWorkAreaRecord> GetTravelToWorkAreas();
}
