using System.ComponentModel.DataAnnotations;

namespace SaiyaGymWeb.Models
{
    public class Pago
    {
        [Key]
        public int PagoId { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }
        public int InscripcionId { get; set; }
        public int MetodoPagoId { get; set; }

        public virtual Inscripcion? Inscripcion { get; set; }
        public virtual MetodoPago? MetodoPago { get; set; }
    }
}
