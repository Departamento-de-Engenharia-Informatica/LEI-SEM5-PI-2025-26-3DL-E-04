using Microsoft.EntityFrameworkCore;

namespace PortManagement.Models;

public class PortManagementContext : DbContext
{
    public PortManagementContext(DbContextOptions<PortManagementContext> options)
        : base(options)
    {
    }

    public DbSet<Dock> Docks { get; set; } // = null!;
    public DbSet<VesselType> VesselTypes { get; set; } // = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder) 
    {
        modelBuilder.Entity<Dock>()
            .HasMany(d => d.AllowedVesselTypes)
            .WithMany(v => v.Docks);
    }
}