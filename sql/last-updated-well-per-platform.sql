USE PlatformWellDb;
WITH RankedWells AS (
    SELECT p.UniqueName AS PlatformName,
           w.Id,
           w.PlatformId,
           w.UniqueName,
           w.Latitude,
           w.Longitude,
           w.CreatedAt,
           w.UpdatedAt,
           ROW_NUMBER() OVER (PARTITION BY w.PlatformId
                              ORDER BY w.UpdatedAt DESC, w.Id DESC) AS rn
    FROM Wells w
    INNER JOIN Platforms p ON p.Id = w.PlatformId
)
SELECT PlatformName, Id, PlatformId, UniqueName, Latitude, Longitude, CreatedAt, UpdatedAt
FROM RankedWells
WHERE rn = 1
ORDER BY PlatformName;
