using AEMEnersolAssessment.Entities;
using Microsoft.EntityFrameworkCore;

namespace AemSync.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Well> Wells => Set<Well>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Platform>(e =>
        {
            e.ToTable("Platform");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
        });

        mb.Entity<Well>(e =>
        {
            e.ToTable("Well");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).ValueGeneratedNever();
            e.HasOne(x => x.Platform)
             .WithMany(p => p.Wells)
             .HasForeignKey(x => x.PlatformId)
             .OnDelete(DeleteBehavior.Cascade);
        });

    }
}