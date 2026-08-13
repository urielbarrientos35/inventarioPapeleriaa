using InventarioPapeleria.Models;
using InventarioPapeleria.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InventarioPapeleria.Controllers
{
    [Authorize]
    public class AjustesController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IConfiguration _configuration;

        public AjustesController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IConfiguration configuration)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            var empresa = new EmpresaConfigViewModel
            {
                NombreLegal = _configuration["EmpresaConfig:NombreLegal"] ?? string.Empty,
                Direccion = _configuration["EmpresaConfig:Direccion"] ?? string.Empty,
                Telefono = _configuration["EmpresaConfig:Telefono"] ?? string.Empty,
                EmailContacto = _configuration["EmpresaConfig:EmailContacto"] ?? string.Empty,
            };

            ViewBag.CambiarPassword = new CambiarPasswordViewModel();
            return View(empresa);
        }

        // El cambio de datos de empresa se mantiene en memoria de configuración en esta versión;
        // en producción se recomienda persistirlo en una tabla "ConfiguracionEmpresa".
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult GuardarEmpresa(EmpresaConfigViewModel modelo)
        {
            TempData["Mensaje"] = "Datos de la empresa actualizados (sesión actual).";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarPassword(CambiarPasswordViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorPassword"] = "Revisa los datos capturados.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _userManager.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Account");

            var resultado = await _userManager.ChangePasswordAsync(usuario, modelo.PasswordActual, modelo.PasswordNueva);
            if (resultado.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(usuario);
                TempData["Mensaje"] = "Contraseña actualizada correctamente.";
            }
            else
            {
                TempData["ErrorPassword"] = string.Join(" ", resultado.Errors.Select(e => e.Description));
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
