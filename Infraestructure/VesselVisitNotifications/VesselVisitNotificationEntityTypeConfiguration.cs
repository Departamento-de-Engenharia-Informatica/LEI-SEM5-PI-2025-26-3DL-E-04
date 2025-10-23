using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DDDSample1.Domain.VesselVisitNotifications;

namespace DDDSample1.Infrastructure.VesselVisitNotifications
{
    internal class VesselVisitNotificationEntityTypeConfiguration : IEntityTypeConfiguration<VesselVisitNotification>
    {
        public void Configure(EntityTypeBuilder<VesselVisitNotification> builder)
        {
            builder.HasKey(vvn => vvn.Id);

            // Configure relationships
            builder.HasOne(vvn => vvn.Vessel)
                   .WithMany()
                   .HasForeignKey("VesselId");
                   
            builder.HasOne(vvn => vvn.SubmittedBy)
                   .WithMany()
                   .HasForeignKey("SubmittedById");
                   
            // Configure value objects as owned entities
            builder.OwnsOne(vvn => vvn.Status);
            
            // Configure collections of value objects
            builder.OwnsMany(vvn => vvn.CargoManifests, cmBuilder =>
            {
                cmBuilder.Property(cm => cm.ManifestType);
                cmBuilder.OwnsMany(cm => cm.Containers, cBuilder =>
                {
                    cBuilder.Property(c => c.Value).HasColumnName("ContainerIdentifier");
                });
            });

            builder.OwnsMany(vvn => vvn.CrewMembers, cmBuilder =>
            {
                cmBuilder.Property(cm => cm.Name);
                cmBuilder.Property(cm => cm.CitizenId);
                cmBuilder.Property(cm => cm.Nationality);
            });
        }
    }
}