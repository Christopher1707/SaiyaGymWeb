using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class MetodoPago
    {
        [Key]
        public int MetodoPagoId { get; set; }
        [Required]
        public string NombreMetodo { get; set; }
    }
}
