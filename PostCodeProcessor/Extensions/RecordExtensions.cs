using ONSPostcodeData.Models;
using PostCodeProcessor.Models;

namespace PostCodeProcessor.Extensions;

public static class RecordExtensions
{
    public static PostCodeEntity ToEntity(this PostCodeRecord postCodeRecord,
        TravelToWorkAreaRecord travelToWorkAreaRecord,
        WardRecord wardRecord
    )
    {
        return new PostCodeEntity
        {
            Postcode = postCodeRecord.Code,
            Latitude = postCodeRecord.Latitude,
            Longitude = postCodeRecord.Longitude,
            PostTown = travelToWorkAreaRecord?.Name,
            DependentLocality = wardRecord?.Name,
        };
    }
}
