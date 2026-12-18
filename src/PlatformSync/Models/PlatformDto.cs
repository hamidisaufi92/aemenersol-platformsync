using System.Text.Json.Serialization;

namespace PlatformSync.Models;

/// <summary>
/// API payload for a platform. Every property is nullable so that a missing
/// key in the response deserializes to null instead of throwing
/// (requirement: the app must not break on a different set of keys).
/// Unknown keys are ignored by System.Text.Json by default.
/// </summary>
public class PlatformDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("uniqueName")]
    public string? UniqueName { get; set; }

    [JsonPropertyName("latitude")]
    public decimal? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public decimal? Longitude { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTime? CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTime? UpdatedAt { get; set; }

    [JsonPropertyName("well")]
    public List<WellDto>? Wells { get; set; }
}
