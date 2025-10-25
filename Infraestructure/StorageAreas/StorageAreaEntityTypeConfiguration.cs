using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DDDSample1.Domain.StorageAreas;

namespace DDDSample1.Infrastructure.StorageAreas
{
    internal class StorageAreaEntityTypeConfiguration : IEntityTypeConfiguration<StorageArea>
    {
        public void Configure(EntityTypeBuilder<StorageArea> builder)
        {
            builder.HasKey(x => x.Id);

            builder.OwnsOne(x => x.Type, sa =>
            {
                sa.Property(p => p.Value)
                    .IsRequired()
                    .HasColumnName("Type");
            });

            builder.OwnsOne(x => x.Location, sa =>
            {
                sa.Property(p => p.Value)
                    .IsRequired()
                    .HasColumnName("Location");
            });

            builder.OwnsOne(x => x.MaxCapacity, sa =>
            {
                sa.Property(p => p.Value)
                    .IsRequired()
                    .HasColumnName("MaxCapacityTEU");
            });

            builder.OwnsOne(x => x.CurrentOccupancy, sa =>
            {
                sa.Property(p => p.Value)
                    .IsRequired()
                    .HasColumnName("CurrentOccupancyTEU");
            });

            builder.OwnsOne(x => x.DistanceToDock, sa =>
            {
                sa.Property(p => p.Value)
                    .IsRequired()
                    .HasColumnName("DistanceToDock");
            });
        }
    }
}
