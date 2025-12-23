using IvalsHotel.Data.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IvalsHotel.Data;

public class AppDbContext : IdentityDbContext<User>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
       : base(options)
    {
    }

    public DbSet<Tire> Tires { get; set; }
    public DbSet<Log> Logs { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Tire configuration
        builder.Entity<Tire>(entity =>
        {
            entity.HasKey(x => x.Id);

            // Indexes за по-бързо търсене
            entity.HasIndex(t => new { t.Width, t.Height, t.RimSize })
                .HasDatabaseName("IX_Tires_Dimensions");

            entity.HasIndex(t => t.Season)
                .HasDatabaseName("IX_Tires_Season");

            entity.HasIndex(t => t.Available)
                .HasDatabaseName("IX_Tires_Available");

            // Season enum -> string conversion
            entity.Property(t => t.Season)
                .HasConversion<string>()
                .HasMaxLength(20);
        });

        // Log configurationss
        builder.Entity<Log>(entity =>
        {
            entity.HasKey(x => x.Id);

            // Index за Date (за сортиране)
            entity.HasIndex(l => l.Date)
                .HasDatabaseName("IX_Logs_Date");

            entity.Property(x => x.Type)
                .HasConversion<string>()
                .HasMaxLength(15);

            entity.Property(l => l.Description)
                .IsRequired();
        });
    }
}