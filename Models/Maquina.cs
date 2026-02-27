using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Maquina
    {
        [Key]
        public int MaquinaId { get; set; }
        [Required]
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public string? ImagenUrl { get; set; }
        public string? Estado { get; set; }

        // Control para mostrar en Home (no existía antes)
        public bool MostrarEnHome { get; set; }
    }
}