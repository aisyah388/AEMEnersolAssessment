SELECT
    p.UniqueName AS PlatformName,
    w.Id,
    w.PlatformId,
    w.UniqueName,
    w.Latitude,
    w.Longitude,
    w.CreatedAt,
    w.UpdatedAt
FROM Well w
JOIN Platform p ON p.Id = w.PlatformId
WHERE w.UpdatedAt = (
    SELECT MAX(UpdatedAt)
    FROM Well
    WHERE PlatformId = w.PlatformId
)
ORDER BY w.UniqueName ASC;