using System.Text.Json.Serialization;

namespace Countries.Models;

public class Name
{
    [JsonPropertyName("common")]
    public string Common { get; set; } = string.Empty;
}