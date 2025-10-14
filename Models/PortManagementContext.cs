using Microsoft.EntityFrameworkCore;

namespace PortManagement.Models;

public class PortManagementContext : DbContext
{
    public DockContext(DbContextOptions<PortManagementContext> options)
        : base(options)
    {
    }

    public DbSet<Dock> Docks { get; set; }; // = null!;
    public DbSet<VesselType> VesselTypes { get; set; }; // = null!;

    protected override void OnModelCreating(DbModuleBuilder modelBuilder) 
    {
        modelBuilder.Entity<Dock>()
            .HasMany(d => d.AllowedVesselTypes)
            .WithMany(v => v.Docks)
    }
}