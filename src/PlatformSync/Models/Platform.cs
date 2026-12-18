namespace PlatformSync.Models;

/// <summary>
/// Platform table. Keys mirror the API payload; Id comes from the API and is
/// used as the primary key so upserts can match on it.
/// </summary>
public class Platform
{
    public int Id { get; set; }
    public string UniqueName { get; set; } = string.Empty;
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Well> Wells { get; set; } = new List<Well>();
}
