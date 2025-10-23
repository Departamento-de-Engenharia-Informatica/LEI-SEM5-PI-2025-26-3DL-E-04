using Microsoft.EntityFrameworkCore;
using PortManagement.Domain.Docks;
using PortManagement.Domain.VesselTypes;
using PortManagement.Domain.Vessels;
using PortManagement.Domain.ShippingAgentOrganizations;

namespace PortManagement.Infrastructure
{
    public class PortManagementContext : DbContext
    {
        public PortManagementContext(DbContextOptions<PortManagementContext> options)
            : base(options)
        {
        }

        public DbSet<Dock> Docks { get; set; }
        public DbSet<VesselType> VesselTypes { get; set; }
        public DbSet<Vessel> Vessels { get; set; }   // pluralized for consistency
        public DbSet<ShippingAgentOrganization> ShippingAgentOrganizations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply entity configurations
            modelBuilder.ApplyConfiguration(new DockEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VesselTypeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VesselEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ShippingAgentOrganizationEntityTypeConfiguration());

            // Configure many-to-many between Dock and VesselType
            modelBuilder.Entity<Dock>()
                .HasMany(d => d.AllowedVesselTypes)
                .WithMany(v => v.Docks);

            // Configure one-to-many: VesselType → Vessel
            modelBuilder.Entity<Vessel>()
                .HasOne(v => v.VesselType)
                .WithMany(vt => vt.Vessels) // A VesselType can be assigned to many Vessels
                .HasForeignKey("VesselTypeId")
                .OnDelete(DeleteBehavior.Restrict);

            // Configure one-to-many: ShippingAgentOrganization → Vessel
            modelBuilder.Entity<Vessel>()
                .HasOne(v => v.Owner)
                .WithMany(o => o.Vessels) // An owner can be assigned to many vessels
                .HasForeignKey("OwnerId")
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
