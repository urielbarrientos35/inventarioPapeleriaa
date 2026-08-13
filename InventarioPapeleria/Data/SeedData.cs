using InventarioPapeleria.Models;
using Microsoft.AspNetCore.Identity;

namespace InventarioPapeleria.Data
{
    public static class SeedData
    {
        public const string AdminEmail = "admin@empresaejemplo.com";
        public const string AdminPasswordInicial = "Admin123";

        public static async Task InicializarAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            foreach (var rol in new[] { "Administrador", "Estandar" })
            {
                if (!await roleManager.RoleExistsAsync(rol))
                {
                    await roleManager.CreateAsync(new IdentityRole(rol));
                }
            }

            var admin = await userManager.FindByEmailAsync(AdminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = AdminEmail,
                    Email = AdminEmail,
                    EmailConfirmed = true,
                    NombreCompleto = "Administrador del Sistema",
                    Activo = true
                };

                var resultado = await userManager.CreateAsync(admin, AdminPasswordInicial);
                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Administrador");
                }
            }
        }
    }
}
