using Microsoft.EntityFrameworkCore;

namespace FormularioFactura.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Tablas (DbSet) de la base de datos
        public DbSet<Nit> Nit { get; set; }
        public DbSet<Articulo> Articulos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<Cardex> FacturaCardex { get; set; }
    }
}
