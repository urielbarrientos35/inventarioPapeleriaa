using System.ComponentModel.DataAnnotations;

namespace InventarioPapeleria.Models
{
    public enum EstadoProducto
    {
        Disponible,
        Agotado,
        Descontinuado
    }

    public class Producto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [Display(Name = "Código")]
        [StringLength(20)]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [Display(Name = "Nombre del producto")]
        [StringLength(150)]
        public string Nombre { get; set; } = string.Empty;

        [Display(Name = "Descripción")]
        [StringLength(500)]
        public string? Descripcion { get; set; }

        [Required]
        [Range(0, 999999, ErrorMessage = "El precio debe ser un valor positivo.")]
        [Display(Name = "Precio")]
        [DataType(DataType.Currency)]
        public decimal Precio { get; set; }

        [Required]
        [Range(0, 999999, ErrorMessage = "El stock debe ser un valor positivo.")]
        [Display(Name = "Cantidad en stock")]
        public int Stock { get; set; }

        [Display(Name = "Estado")]
        public EstadoProducto Estado { get; set; } = EstadoProducto.Disponible;

        [Display(Name = "Foto (URL)")]
        [StringLength(300)]
        public string? FotoUrl { get; set; }

        public DateTime FechaRegistro { get; set; } = DateTime.Now;

        public DateTime? FechaModificacion { get; set; }
    }
}
