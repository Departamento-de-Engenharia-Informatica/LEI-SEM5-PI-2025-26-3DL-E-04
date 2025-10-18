using Microsoft.EntityFrameworkCore;
using LEI_SEM5_PI_2025_26_3DL_E_04.Models;

namespace LEI_SEM5_PI_2025_26_3DL_E_04.Data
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
