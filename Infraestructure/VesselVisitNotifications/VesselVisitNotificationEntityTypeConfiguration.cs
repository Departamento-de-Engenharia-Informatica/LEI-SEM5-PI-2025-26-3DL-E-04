using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DDDSample.Domain.VesselVisitNotifications;

namespace DDDSample.Infrastructure.VesselVisitNotifications
{
    public class VesselVisitNotificationEntityTypeConfiguration : IEntityTypeConfiguration<VesselVisitNotification>
    {
        public void Configure(EntityTypeBuilder<VesselVisitNotification> builder)
        {
            builder.ToTable("VesselVisitNotifications", SchemaNames.Port); // Asumo un SchemaName

            // Configurar la Clave Primaria (que es un Value Object)
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Id)
                .HasConversion(id => id.Value, value => new VesselVisitNotificationId(value))
                .HasColumnName("Id");
            
            // Configurar el Enum de Estado
            builder.Property(n => n.Status)
                .IsRequired()
                .HasConversion<string>() // Guardar como string (más legible)
                .HasMaxLength(50);

            // Configurar el Value Object CargoManifest
            builder.OwnsOne(n => n.CargoManifest, cm =>
            {
                cm.Property(p => p.Data)
                  .HasColumnName("CargoManifestData")
                  .IsRequired(false); // Puede ser nulo o vacío al inicio
            });

            // ... (Configurar otras propiedades...)
        }
    }
}