using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Asistencia
    {
        [Key]
        public int AsistenciaId { get; set; }
        public DateTime Fecha { get; set; }
        public int ClienteId { get; set; }

        public virtual Cliente? Cliente { get; set; }
    }
}