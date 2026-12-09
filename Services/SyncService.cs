using PlatformWellSync.Data;
using PlatformWellSync.Dtos;
using PlatformWellSync.Models;

namespace PlatformWellSync.Services;

public class SyncService
{
    private readonly AppDbContext _db;

    public SyncService(AppDbContext db)
    {
        _db = db;
    }

    public async Task SyncAsync(List<PlatformDto> platforms)
    {
        foreach (var p in platforms)
        {
            var platform = await _db.Platforms.FindAsync(p.Id);
            if (platform == null)
            {
                platform = new Platform { Id = p.Id };
                _db.Platforms.Add(platform);
            }

            platform.UniqueName = p.UniqueName ?? platform.UniqueName;
            platform.Latitude = p.Latitude ?? platform.Latitude;
            platform.Longitude = p.Longitude ?? platform.Longitude;
            platform.CreatedAt = p.CreatedAt ?? platform.CreatedAt;
            platform.UpdatedAt = p.UpdatedAt ?? platform.UpdatedAt;

            foreach (var w in p.Well ?? new List<WellDto>())
            {
                var well = await _db.Wells.FindAsync(w.Id);
                if (well == null)
                {
                    well = new Well { Id = w.Id };
                    _db.Wells.Add(well);
                }

                well.PlatformId = w.PlatformId ?? p.Id;
                well.UniqueName = w.UniqueName ?? well.UniqueName;
                well.Latitude = w.Latitude ?? well.Latitude;
                well.Longitude = w.Longitude ?? well.Longitude;
                well.CreatedAt = w.CreatedAt ?? well.CreatedAt;
                well.UpdatedAt = w.UpdatedAt ?? well.UpdatedAt;
            }
        }

        await _db.SaveChangesAsync();
    }
}