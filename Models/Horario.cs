using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Horario
    {
        [Key]
        public int HorarioId { get; set; }
        public string? DiaSemana { get; set; }
        public TimeSpan HoraInicio { get; set; }
        public TimeSpan HoraFin { get; set; }
        public int? EntrenadorId { get; set; }

        public virtual Entrenador? Entrenador { get; set; }
    }
}
