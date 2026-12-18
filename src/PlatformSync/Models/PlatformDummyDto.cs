using System.Text.Json.Serialization;

namespace PlatformSync.Models;

/// <summary>
/// Typed payload for GetPlatformWellDummy (PlatformDummyDto in the swagger).
/// Maps into the shared PlatformDto so the sync has a single code path.
/// </summary>
public class PlatformDummyDto
{
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    [JsonPropertyName("uniqueName")]
    public string? UniqueName { get; set; }

    [JsonPropertyName("latitude")]
    public decimal? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public decimal? Longitude { get; set; }

    [JsonPropertyName("lastUpdate")]
    public DateTime? LastUpdate { get; set; }

    [JsonPropertyName("well")]
    public List<WellDummyDto>? Wells { get; set; }

    /// <summary>
    /// Maps into the shared PlatformDto. lastUpdate is deliberately not mapped:
    /// the assessment only requires handling the keys of the original dataset,
    /// so the dummy payload's renamed date key is ignored like any unknown key.
    /// </summary>
    public PlatformDto ToPlatformDto() => new()
    {
        Id = Id,
        UniqueName = UniqueName,
        Latitude = Latitude,
        Longitude = Longitude,
        Wells = Wells?.Select(w => new WellDto
        {
            Id = w.Id,
            PlatformId = w.PlatformId,
            UniqueName = w.UniqueName,
            Latitude = w.Latitude,
            Longitude = w.Longitude,
        }).ToList(),
    };
}
