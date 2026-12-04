using AEMEnersolAssessment.Entities;
using AemSync.Data;
using Microsoft.EntityFrameworkCore;

namespace AEMEnersolAssessment.Features.PlatformWell
{
    public class SyncPlatformWellHandler
    {
        private readonly ApiLogin _api;
        private readonly AppDbContext _db;

        public SyncPlatformWellHandler(ApiLogin api, AppDbContext db)
        {
            _api = api;
            _db = db;
        }

        public async Task<(int Platforms, int Wells)> Handle(bool dummy)
        {
            var token = await _api.LoginAsync();
            var data = await _api.GetPlatformWellAsync(token, dummy);

            //load what already exists in db
            var platforms = await _db.Platforms.ToListAsync();
            var wells = await _db.Wells.ToListAsync();

            foreach (var p in data)
            {
                if (p.Id == null) continue; //skip if platform got no id

                //plaform table
                //update if exists, else insert
                var platform = platforms.FirstOrDefault(x => x.Id == p.Id.Value);

                if (platform != null)
                {
                    platform.UniqueName = p.UniqueName ?? platform.UniqueName;
                    platform.Latitude = p.Latitude ?? platform.Latitude;
                    platform.Longitude = p.Longitude ?? platform.Longitude;
                    platform.UpdatedAt = p.UpdatedAt ?? DateTime.UtcNow;
                }
                else
                {
                    //default value is used if any value is missing
                    platform = new Platform
                    {
                        Id = p.Id.Value,
                        UniqueName = p.UniqueName ?? "",
                        Latitude = p.Latitude ?? 0,
                        Longitude = p.Longitude ?? 0,
                        CreatedAt = p.CreatedAt ?? DateTime.UtcNow,
                        UpdatedAt = p.UpdatedAt ?? DateTime.UtcNow
                    };
                    _db.Platforms.Add(platform);
                    platforms.Add(platform);
                }

                //well table
                //update if exists, else insert
                foreach (var w in p.Well ?? new())
                {
                    if (w.Id == null) continue; //skip if well also got no id

                    var well = wells.FirstOrDefault(x => x.Id == w.Id.Value);

                    if (well != null)
                    {
                        well.PlatformId = p.Id.Value;
                        well.UniqueName = w.UniqueName ?? well.UniqueName;
                        well.Latitude = w.Latitude ?? well.Latitude;
                        well.Longitude = w.Longitude ?? well.Longitude;
                        well.UpdatedAt = w.UpdatedAt ?? DateTime.UtcNow;
                    }
                    else
                    {
                        //default value is used if any value is missing
                        well = new Well
                        {
                            Id = w.Id.Value,
                            PlatformId = p.Id.Value,
                            UniqueName = w.UniqueName ?? "",
                            Latitude = w.Latitude ?? 0,
                            Longitude = w.Longitude ?? 0,
                            CreatedAt = w.CreatedAt ?? DateTime.UtcNow,
                            UpdatedAt = w.UpdatedAt ?? DateTime.UtcNow
                        };
                        _db.Wells.Add(well);
                        wells.Add(well);
                    }
                }
            }

            await _db.SaveChangesAsync();
            return (platforms.Count, wells.Count);
        }
    }

    public static class SyncPlatformWellEndpoint
    {
        public static void Map(IEndpointRouteBuilder app)
        {
            app.MapPost("/sync/actual", async (SyncPlatformWellHandler handler) =>
            {
                var result = await handler.Handle(false);
                return Results.Ok(new { platforms = result.Platforms, wells = result.Wells });
            });

            app.MapPost("/sync/dummy", async (SyncPlatformWellHandler handler) =>
            {
                var result = await handler.Handle(true);
                return Results.Ok(new { platforms = result.Platforms, wells = result.Wells });
            });
        }
    }
}