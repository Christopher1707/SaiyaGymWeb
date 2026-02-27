using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Membresia
    {
        [Key]
        public int MembresiaId { get; set; }
        [Required]
        public string NombrePlan { get; set; }
        public decimal Precio { get; set; }
        public int DuracionDias { get; set; }
    }
}