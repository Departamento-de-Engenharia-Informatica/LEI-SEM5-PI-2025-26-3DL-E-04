// En /Models/PortManagementContext.cs
using Microsoft.EntityFrameworkCore;

namespace PortManagement.Models
{
    public class PortManagementContext : DbContext
    {
        // CORRECCIÓN: El constructor debe llamarse igual que la clase.
        public PortManagementContext(DbContextOptions<PortManagementContext> options)
            : base(options)
        {
        }

    //    public DbSet<Dock> Docks { get; set; }
    //    public DbSet<VesselType> VesselTypes { get; set; }

        // AÑADIDO: DbSet para las nuevas entidades.
        // Entity Framework necesita esto para crear las tablas y consultarlas.
        public DbSet<StaffMember> StaffMembers { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
    //    public DbSet<VesselVisitNotification> VesselVisitNotifications { get; set; } // For US 2.2.9

        // CORRECCIÓN: El parámetro es de tipo ModelBuilder.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Relación Muchos-a-Muchos entre Dock y VesselType (ejemplo existente)
         //   modelBuilder.Entity<Dock>()
         //       .HasMany(d => d.AllowedVesselTypes)
         //       .WithMany(); // Asumo que VesselType no tiene una lista de Docks

            // AÑADIDO: Relación Muchos-a-Muchos entre StaffMember y Qualification
        //    modelBuilder.Entity<StaffMember>()
        //        .HasMany(s => s.Qualifications) // Un StaffMember tiene muchas Qualifications
        //        .WithMany(); // Y una Qualification puede estar en muchos StaffMembers
        }
    }
}