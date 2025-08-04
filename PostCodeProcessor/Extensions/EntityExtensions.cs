using ONSPostcodeData.Models;
using PostCodeProcessor.Models;

namespace PostCodeProcessor.Extensions;

public static class EntityExtensions
{
    public static void UpdateFrom(this PostCodeEntity entity, PostCodeRecord postCodeRecord, TravelToWorkAreaRecord travelToWorkAreaRecord, WardRecord wardRecord)
    {
        if (postCodeRecord != null)
        {
            entity.Latitude = postCodeRecord.Latitude;
            entity.Longitude = postCodeRecord.Longitude;
        }

        if (travelToWorkAreaRecord != null)
        {
            entity.PostTown = travelToWorkAreaRecord.Name;
        }

        if (wardRecord != null)
        {
            entity.DependentLocality = wardRecord.Name;
        }
    }

    public static bool AreEqual(this PostCodeEntity postCodeEntity, PostCodeRecord postCodeRecord, TravelToWorkAreaRecord travelToWorkAreaRecord, WardRecord wardRecord, out string differencesText)
    {
        var differences = new List<string>();

        if (postCodeEntity.Latitude != postCodeRecord.Latitude)
        {
            differences.Add($"{nameof(PostCodeEntity.Latitude)}: {postCodeRecord.Latitude} [{postCodeEntity.Latitude}]");
        }
        if (postCodeEntity.Longitude != postCodeRecord.Longitude)
        {
            differences.Add($"{nameof(PostCodeEntity.Longitude)}: {postCodeRecord.Longitude} [{postCodeEntity.Longitude}]");
        }
        if (postCodeEntity.PostTown != travelToWorkAreaRecord.Name)
        {
            differences.Add($"{nameof(PostCodeEntity.PostTown)}: {travelToWorkAreaRecord.Name} [{postCodeEntity.PostTown}]");
        }
        if (postCodeEntity.DependentLocality != wardRecord.Name)
        {
            differences.Add($"{nameof(PostCodeEntity.DependentLocality)}: {wardRecord.Name} [{postCodeEntity.DependentLocality}]");
        }

        differencesText = string.Join(", ", differences);

        return differences.Count == 0;
    }
}
