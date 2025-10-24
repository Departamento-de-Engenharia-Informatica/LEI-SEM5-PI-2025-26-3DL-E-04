using Microsoft.EntityFrameworkCore;
using DDDSample1.Domain.Categories;
using DDDSample1.Domain.Products;
using DDDSample1.Domain.Families;
using DDDSample1.Infrastructure.Categories;
using DDDSample1.Infrastructure.Products;
using DDDSample1.Infrastructure.Docks;
using DDDSample1.Domain.Docks;
using DDDSample1.Infrastructure.Vessels;
using DDDSample1.Domain.Vessels;

namespace DDDSample1.Infrastructure
{
    public class DDDSample1DbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }

        public DbSet<Product> Products { get; set; }

        public DbSet<Family> Families { get; set; }

        public DbSet<ShippingAgentOrganization> ShippingAgentOrganizations { get; set; }

        public DbSet<VesselType> VesselTypes { get; set; }

        public DbSet<Dock> Docks { get; set; }
        public DbSet<Vessel> Vessels { get; set; }

        public DDDSample1DbContext(DbContextOptions options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CategoryEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ProductEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new ShippingAgentOEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VesselTypeEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new DockEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration(new VesselEntityTypeConfiguration());

            // Configure many-to-many between Dock and VesselType
            modelBuilder.Entity<Dock>()
                .HasMany(d => d.AllowedVesselTypes)
                .WithMany();

            // Configure one-to-many: VesselType → Vessel
            modelBuilder.Entity<VesselType>()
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