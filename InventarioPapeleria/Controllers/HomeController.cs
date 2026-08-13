using InventarioPapeleria.Data;
using InventarioPapeleria.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioPapeleria.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.ProductosAgotados = await _context.Productos.CountAsync(p => p.Estado == EstadoProducto.Agotado);
            ViewBag.ValorInventario = await _context.Productos.SumAsync(p => p.Precio * p.Stock);
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}
