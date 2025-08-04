namespace PostCodeProcessor.Models;

public class PostCodeEntity
{
    public string Postcode { get; set; }

    public decimal Latitude { get; set; }

    public decimal Longitude { get; set; }

    public string PostTown { get; set; }

    public string DependentLocality { get; set; }
}
