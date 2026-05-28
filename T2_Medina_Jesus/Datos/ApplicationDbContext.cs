using Microsoft.EntityFrameworkCore;
using T2_Medina_Jesus.Models;

namespace T2_Medina_Jesus.Datos
{
    public class ApplicationDbContext : DbContext
    {
        // 1. Constructor normal para cuando la aplicación esté corriendo
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // 2. Constructor vacío de respaldo exclusivo para la consola de migraciones
        public ApplicationDbContext()
        {
        }

        // 3. Configuración manual de respaldo para que la consola encuentre tu SQL Server
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=DESKTOP-1KG2GS2;Database=BD_Medina_Jesus_t2;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        // Tu tabla de distribuidores
        public DbSet<Distribuidor> Distribuidor { get; set; }
    }
}