using InventarioPapeleria.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InventarioPapeleria.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Producto> Productos => Set<Producto>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Producto>().Property(p => p.Precio).HasColumnType("decimal(18,2)");

            // Datos de ejemplo (RF-03: consulta de productos) para no arrancar con la tabla vacía
            builder.Entity<Producto>().HasData(
                new Producto { Id = 1, Codigo = "PAP-001", Nombre = "Cuaderno profesional 100 hojas", Precio = 35.50m, Stock = 120, Estado = EstadoProducto.Disponible, FechaRegistro = new DateTime(2026, 1, 10) },
                new Producto { Id = 2, Codigo = "PAP-002", Nombre = "Caja de lápices Faber-Castell (12 pzas)", Precio = 55.00m, Stock = 40, Estado = EstadoProducto.Disponible, FechaRegistro = new DateTime(2026, 1, 12) },
                new Producto { Id = 3, Codigo = "PAP-003", Nombre = "Marcador permanente negro", Precio = 12.00m, Stock = 0, Estado = EstadoProducto.Agotado, FechaRegistro = new DateTime(2026, 1, 15) },
                new Producto { Id = 4, Codigo = "PAP-004", Nombre = "Resma de papel bond carta", Precio = 145.00m, Stock = 30, Estado = EstadoProducto.Disponible, FechaRegistro = new DateTime(2026, 2, 1) },
                new Producto { Id = 5, Codigo = "PAP-005", Nombre = "Calculadora científica", Precio = 320.00m, Stock = 0, Estado = EstadoProducto.Agotado, FechaRegistro = new DateTime(2026, 2, 5) }
            );
        }
    }
}
