using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DDDSample.Domain.VesselVisitNotifications;
using DDDSample.Domain.Docks; // Necesario para la relación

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

            builder.Property(n => n.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            builder.OwnsOne(n => n.CargoManifest, cm =>
            {
                cm.Property(p => p.Data)
                  .HasColumnName("CargoManifestData");
            });

            // --- CONFIGURACIÓN AÑADIDA PARA US 2.2.7 ---

            // Mapeo del Value Object AssignedDockId
            builder.Property(n => n.AssignedDockId)
                .HasConversion(id => id.Value, value => new DockId(value))
                .HasColumnName("AssignedDockId")
                .IsRequired(false); // Es NULABLE

            // Mapeo de la relación (Opcional, pero buena práctica)
            // Esto define la Clave Foránea
            builder.HasOne(typeof(Dock)) // Se relaciona con la entidad Dock
                .WithMany() // Un Dock puede tener muchas notificaciones asignadas
                .HasForeignKey("AssignedDockId")
                .IsRequired(false); // La relación no es obligatoria

            builder.Property(n => n.RejectionReason)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(n => n.DecidingOfficerId)
                .IsRequired(false);

            builder.Property(n => n.DecisionTimestamp)
                .IsRequired(false);

            // ... (Configurar otras propiedades...)
        }
    }
}

// THE CODE ABOVE MUST GO IN THE SAME FILE AS 2.2.9 AND MAYBE ANOTHER MORE
            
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
