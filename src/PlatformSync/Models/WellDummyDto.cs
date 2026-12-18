using System.Text.Json.Serialization;

namespace PlatformSync.Models;

/// <summary>
/// Typed payload for a well inside the GetPlatformWellDummy response
/// (WellDummyDto in the swagger): same keys as the actual well payload
/// except the dates are collapsed into lastUpdate.
/// </summary>
public class WellDummyDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("platformId")]
    public int? PlatformId { get; set; }

    [JsonPropertyName("uniqueName")]
    public string? UniqueName { get; set; }

    [JsonPropertyName("latitude")]
    public decimal? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public decimal? Longitude { get; set; }

    [JsonPropertyName("lastUpdate")]
    public DateTime? LastUpdate { get; set; }
}
