using Microsoft.AspNetCore.Identity;

namespace InventarioPapeleria.Models
{
    // Extiende el usuario estándar de ASP.NET Core Identity con datos propios
    // del sistema (RF-07: administración de usuarios).
    public class ApplicationUser : IdentityUser
    {
        public string NombreCompleto { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public DateTime FechaRegistro { get; set; } = DateTime.Now;
    }
}
