using DDDSample1.Domain.StorageAreas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DDDSample1.Infrastructure.StorageAreas
{
    internal class StorageAreaEntityTypeConfiguration : IEntityTypeConfiguration<StorageArea>
    {
        public void Configure(EntityTypeBuilder<StorageArea> builder)
        {
            builder.HasKey(x => x.Id);
            builder.OwnsOne(x => x.Id);
            builder.Property(x => x.Type).IsRequired();
            builder.Property(x => x.Location).IsRequired();
            builder.Property(x => x.MaxCapacityTEU).IsRequired();
            builder.Property(x => x.CurrentOccupancyTEU).IsRequired();
            builder.Property(x => x.DistanceToDock).IsRequired();
        }
    }
}
