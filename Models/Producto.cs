using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Producto
    {
        [Key]
        public int ProductoId { get; set; }

        [Required]
        public string Nombre { get; set; }

        public string? Descripcion { get; set; }

        public string? ImagenUrl { get; set; }

        [Required]
        public decimal Precio { get; set; }

        public int Stock { get; set; }

        // Mostrar en la Home (HU9)
        public bool MostrarEnHome { get; set; }
    }
}
