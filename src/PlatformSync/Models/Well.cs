namespace PlatformSync.Models;

/// <summary>
/// Well table, matching the columns shown in the expected result:
/// Id, PlatformId, UniqueName, Latitude, Longitude, CreatedAt, UpdatedAt.
/// </summary>
public class Well
{
    public int Id { get; set; }
    public int PlatformId { get; set; }
    public string UniqueName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Platform Platform { get; set; } = null!;
}
