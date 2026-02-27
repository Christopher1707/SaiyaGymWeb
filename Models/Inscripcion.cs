using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Inscripcion
    {
        [Key]
        public int InscripcionId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public int ClienteId { get; set; }
        public int MembresiaId { get; set; }

        // El setter es privado porque SQL maneja el cálculo
        public int EstadoVigencia { get; private set; }

        public virtual Cliente? Cliente { get; set; }
        public virtual Membresia? Membresia { get; set; }
    }
}
