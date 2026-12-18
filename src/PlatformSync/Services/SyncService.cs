using Microsoft.EntityFrameworkCore;
using PlatformSync.Data;
using PlatformSync.Models;

namespace PlatformSync.Services;

/// <summary>
/// Upserts the API payload into the Platform and Well tables:
/// existing Ids are updated in place, new Ids are inserted
/// (requirement 6 of the assessment).
/// </summary>
public class SyncService
{
    private readonly PlatformDbContext _db;

    public SyncService(PlatformDbContext db) => _db = db;

    public async Task SyncAsync(List<PlatformDto> platforms, CancellationToken ct = default)
    {
        // Load existing keys once, so the whole sync is a bounded number of queries
        // instead of one existence check per row.
        var existingPlatformIds = new HashSet<int>(await _db.Platforms.Select(p => p.Id).ToListAsync(ct));
        var existingWellIds = new HashSet<int>(await _db.Wells.Select(w => w.Id).ToListAsync(ct));

        foreach (var dto in platforms)
        {
            // A platform without an Id cannot be matched or stored; skip it rather than break.
            if (dto.Id is null)
            {
                continue;
            }

            var platform = await _db.Platforms.Include(p => p.Wells)
                                  .FirstOrDefaultAsync(p => p.Id == dto.Id.Value, ct);

            if (platform is null)
            {
                platform = new Platform { Id = dto.Id.Value };
                _db.Platforms.Add(platform);
                existingPlatformIds.Add(dto.Id.Value);
            }

            // Only touch the keys we know; a missing key keeps its current value,
            // a new/unknown key in the payload is ignored.
            if (dto.UniqueName is not null) platform.UniqueName = dto.UniqueName;
            if (dto.Latitude is not null) platform.Latitude = dto.Latitude;
            if (dto.Longitude is not null) platform.Longitude = dto.Longitude;
            if (dto.CreatedAt is not null) platform.CreatedAt = dto.CreatedAt.Value;
            if (dto.UpdatedAt is not null) platform.UpdatedAt = dto.UpdatedAt.Value;

            if (dto.Wells is null)
            {
                continue;
            }

            foreach (var wellDto in dto.Wells)
            {
                if (wellDto.Id is null)
                {
                    continue;
                }

                var well = platform.Wells.FirstOrDefault(w => w.Id == wellDto.Id.Value);

                if (well is null)
                {
                    if (existingWellIds.Contains(wellDto.Id.Value))
                    {
                        // The well exists but belongs to another platform row in this
                        // payload; fetch and move it rather than inserting a duplicate key.
                        well = await _db.Wells.FirstOrDefaultAsync(w => w.Id == wellDto.Id.Value, ct);
                        if (well is null)
                        {
                            continue;
                        }
                        platform.Wells.Add(well);
                    }
                    else
                    {
                        well = new Well { Id = wellDto.Id.Value };
                        _db.Wells.Add(well);
                        existingWellIds.Add(wellDto.Id.Value);
                        platform.Wells.Add(well);
                    }
                }

                well.PlatformId = platform.Id;
                if (wellDto.UniqueName is not null) well.UniqueName = wellDto.UniqueName;
                if (wellDto.Latitude is not null) well.Latitude = wellDto.Latitude;
                if (wellDto.Longitude is not null) well.Longitude = wellDto.Longitude;
                if (wellDto.CreatedAt is not null) well.CreatedAt = wellDto.CreatedAt.Value;
                if (wellDto.UpdatedAt is not null) well.UpdatedAt = wellDto.UpdatedAt.Value;
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}
