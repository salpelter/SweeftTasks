using System.Text.Json.Serialization;

namespace Countries.Models;

public class Country
{
    [JsonPropertyName("name")]
    public required Name Name { get; set; }

    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;

    [JsonPropertyName("subregion")]
    public string Subregion { get; set; } = string.Empty;

    [JsonPropertyName("latlng")]
    public double[] LatLng { get; set; } = new double[2];

    [JsonPropertyName("area")]
    public double Area { get; set; }

    [JsonPropertyName("population")]
    public long Population { get; set; }
}