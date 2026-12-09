SELECT PlatformName, Id, PlatformId, UniqueName, Latitude, Longitude, CreatedAt, UpdatedAt
FROM (
    SELECT
        p.UniqueName AS PlatformName,
        w.Id, w.PlatformId, w.UniqueName, w.Latitude, w.Longitude, w.CreatedAt, w.UpdatedAt,
        ROW_NUMBER() OVER (PARTITION BY w.PlatformId ORDER BY w.UpdatedAt DESC) AS rn
    FROM Well w
    JOIN Platform p ON p.Id = w.PlatformId
) x
WHERE rn = 1
ORDER BY PlatformId;