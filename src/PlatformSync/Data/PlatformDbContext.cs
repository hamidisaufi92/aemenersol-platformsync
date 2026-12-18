using Microsoft.EntityFrameworkCore;
using PlatformSync.Models;

namespace PlatformSync.Data;

public class PlatformDbContext : DbContext
{
    public PlatformDbContext(DbContextOptions<PlatformDbContext> options)
        : base(options)
    {
    }

    public DbSet<Platform> Platforms => Set<Platform>();
    public DbSet<Well> Wells => Set<Well>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Id is supplied by the API, so it must not be auto-generated:
        // without ValueGeneratedNever EF Core would make the int keys
        // identity columns and reject our explicit values on insert.
        modelBuilder.Entity<Platform>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).ValueGeneratedNever();
            entity.Property(p => p.UniqueName).IsRequired();
        });

        modelBuilder.Entity<Well>(entity =>
        {
            entity.HasKey(w => w.Id);
            entity.Property(w => w.Id).ValueGeneratedNever();
            entity.Property(w => w.UniqueName).IsRequired();

            entity.HasOne(w => w.Platform)
                  .WithMany(p => p.Wells)
                  .HasForeignKey(w => w.PlatformId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
