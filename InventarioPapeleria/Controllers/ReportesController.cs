using InventarioPapeleria.Data;
using InventarioPapeleria.Models;
using InventarioPapeleria.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioPapeleria.Controllers
{
    [Authorize]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.Productos.ToListAsync();

            var modelo = new ReporteInventarioViewModel
            {
                TotalProductos = productos.Count,
                ValorInventario = productos.Sum(p => p.Precio * p.Stock),
                ProductosAgotados = productos.Count(p => p.Estado == EstadoProducto.Agotado),
                ListaAgotados = productos
                    .Where(p => p.Estado == EstadoProducto.Agotado)
                    .Select(p => new ProductoAgotadoViewModel { Codigo = p.Codigo, Nombre = p.Nombre })
                    .ToList(),
                ValorPorEstado = productos
                    .GroupBy(p => p.Estado.ToString())
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.Precio * p.Stock))
            };

            return View(modelo);
        }

        // Exportación simple del reporte a CSV
        public async Task<IActionResult> Exportar()
        {
            var productos = await _context.Productos.ToListAsync();

            var lineas = new List<string> { "Codigo,Nombre,Stock,Precio,Estado" };
            lineas.AddRange(productos.Select(p =>
                $"{p.Codigo},{p.Nombre.Replace(",", " ")},{p.Stock},{p.Precio},{p.Estado}"));

            var contenido = string.Join("\n", lineas);
            var bytes = System.Text.Encoding.UTF8.GetBytes(contenido);
            return File(bytes, "text/csv", $"reporte_inventario_{DateTime.Now:yyyyMMdd}.csv");
        }
    }
}
