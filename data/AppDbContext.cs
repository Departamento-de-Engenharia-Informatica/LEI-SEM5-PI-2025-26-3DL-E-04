using Microsoft.EntityFrameworkCore;
using PortManagement.Models;

namespace PortManagement.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tabla que representa las áreas de almacenamiento
        public DbSet<StorageArea> StorageAreas { get; set; }
    }
}
