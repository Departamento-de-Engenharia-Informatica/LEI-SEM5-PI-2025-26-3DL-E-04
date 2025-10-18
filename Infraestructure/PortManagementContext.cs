using Microsoft.EntityFrameworkCore;
using PortManagement.Domain.Docks;
using PortManagement.Domain.VesselTypes;

namespace PortManagement.Infrastructure
{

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
        // Apply individual entity configurations
        modelBuilder.ApplyConfiguration(new DockEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new VesselTypeEntityTypeConfiguration());

        // Configure many-to-many between Dock and VesselType
        modelBuilder.Entity<Dock>()
            .HasMany(d => d.AllowedVesselTypes)
            .WithMany(v => v.Docks)
            // .UsingEntity<Dictionary<string, object>>(
            //     "DockVesselType",
            //     j => j.HasOne<VesselType>().WithMany().HasForeignKey("VesselTypeId"),
            //     j => j.HasOne<Dock>().WithMany().HasForeignKey("DockId"),
            //     j =>
            //     {
            //         j.HasKey("DockId", "VesselTypeId");
            //         j.ToTable("DockVesselTypes");
            //     }
            // );
    }

}
}