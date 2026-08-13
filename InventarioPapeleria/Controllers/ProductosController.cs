using InventarioPapeleria.Data;
using InventarioPapeleria.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventarioPapeleria.Controllers
{
    [Authorize]
    public class ProductosController : Controller
    {
        private const int PageSize = 5;
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // RF-03: Consulta de productos (listado + búsqueda + paginación)
        public async Task<IActionResult> Index(string? busqueda, int pagina = 1)
        {
            var query = _context.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                query = query.Where(p => p.Nombre.Contains(busqueda) || p.Codigo.Contains(busqueda));
            }

            var total = await query.CountAsync();
            var totalPaginas = (int)Math.Ceiling(total / (double)PageSize);
            pagina = Math.Max(1, Math.Min(pagina, Math.Max(totalPaginas, 1)));

            var productos = await query
                .OrderBy(p => p.Id)
                .Skip((pagina - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.Busqueda = busqueda;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPaginas;
            ViewBag.TotalProductos = total;

            return View(productos);
        }

        // RF-02: Registro de un nuevo producto
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Producto());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            producto.FechaRegistro = DateTime.Now;
            if (producto.Stock == 0)
            {
                producto.Estado = EstadoProducto.Agotado;
            }

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Producto \"{producto.Nombre}\" registrado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // RF-04: Modificación de productos
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(producto);
            }

            var existente = await _context.Productos.FindAsync(id);
            if (existente == null) return NotFound();

            existente.Nombre = producto.Nombre;
            existente.Codigo = producto.Codigo;
            existente.Descripcion = producto.Descripcion;
            existente.Precio = producto.Precio;
            existente.Stock = producto.Stock;
            existente.Estado = producto.Stock == 0 ? EstadoProducto.Agotado : producto.Estado;
            existente.FotoUrl = producto.FotoUrl;
            existente.FechaModificacion = DateTime.Now;

            await _context.SaveChangesAsync();

            TempData["Mensaje"] = $"Producto \"{existente.Nombre}\" actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // RF-05: Eliminación de productos (con confirmación)
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto != null)
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
                TempData["Mensaje"] = $"Producto \"{producto.Nombre}\" eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
