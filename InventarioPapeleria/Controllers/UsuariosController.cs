using InventarioPapeleria.Models;
using InventarioPapeleria.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InventarioPapeleria.Controllers
{
    // RF-07: Administración de usuarios (solo Administrador)
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsuariosController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var lista = new List<UsuarioListItemViewModel>();

            foreach (var usuario in _userManager.Users.ToList())
            {
                var roles = await _userManager.GetRolesAsync(usuario);
                lista.Add(new UsuarioListItemViewModel
                {
                    Id = usuario.Id,
                    NombreCompleto = usuario.NombreCompleto,
                    Email = usuario.Email ?? string.Empty,
                    Activo = usuario.Activo,
                    Rol = roles.FirstOrDefault() ?? "Estandar"
                });
            }

            return View(lista);
        }

        [HttpGet]
        public IActionResult Create() => View(new RegisterViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RegisterViewModel modelo, string rol = "Estandar")
        {
            if (!ModelState.IsValid) return View(modelo);

            var nuevoUsuario = new ApplicationUser
            {
                UserName = modelo.Email,
                Email = modelo.Email,
                NombreCompleto = modelo.NombreCompleto,
                EmailConfirmed = true,
                Activo = true
            };

            var resultado = await _userManager.CreateAsync(nuevoUsuario, modelo.Password);
            if (resultado.Succeeded)
            {
                await _userManager.AddToRoleAsync(nuevoUsuario, rol);
                TempData["Mensaje"] = $"Usuario \"{nuevoUsuario.NombreCompleto}\" creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in resultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(usuario);

            var modelo = new UsuarioEditViewModel
            {
                Id = usuario.Id,
                NombreCompleto = usuario.NombreCompleto,
                Email = usuario.Email ?? string.Empty,
                Activo = usuario.Activo,
                Rol = roles.FirstOrDefault() ?? "Estandar"
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, UsuarioEditViewModel modelo)
        {
            if (id != modelo.Id) return NotFound();
            if (!ModelState.IsValid) return View(modelo);

            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario == null) return NotFound();

            usuario.NombreCompleto = modelo.NombreCompleto;
            usuario.Email = modelo.Email;
            usuario.UserName = modelo.Email;
            usuario.Activo = modelo.Activo;

            await _userManager.UpdateAsync(usuario);

            var rolesActuales = await _userManager.GetRolesAsync(usuario);
            if (!rolesActuales.Contains(modelo.Rol))
            {
                await _userManager.RemoveFromRolesAsync(usuario, rolesActuales);
                await _userManager.AddToRoleAsync(usuario, modelo.Rol);
            }

            TempData["Mensaje"] = "Usuario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // Baja lógica: se desactiva la cuenta en lugar de eliminarla
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(string id)
        {
            var usuario = await _userManager.FindByIdAsync(id);
            if (usuario != null)
            {
                usuario.Activo = !usuario.Activo;
                await _userManager.UpdateAsync(usuario);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
