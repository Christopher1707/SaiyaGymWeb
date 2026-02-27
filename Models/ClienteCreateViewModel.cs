using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SaiyaGymWeb.Models
{
    public class ClienteCreateViewModel
    {
        [Required]
        public string Usuario { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Nombres { get; set; }
        [Required]
        public string Apellidos { get; set; }
        [Required]
        public string Telefono { get; set; }

        public bool TieneExperiencia { get; set; }

        [Required]
        [Display(Name = "Membresía")]
        public int MembresiaId { get; set; }

        [Display(Name = "Entrenador")]
        public int? EntrenadorId { get; set; }

        [Required]
        [Display(Name = "Método de Pago")]
        public int MetodoPagoId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        // Control para entrenamiento personalizado
        public bool TienePersonalizado { get; set; }

        // Mantener propiedad anterior por compatibilidad si alguna parte usa DeseaPersonalizado
        public bool DeseaPersonalizado { get; set; }

        // Monto total calculado en cliente
        public decimal MontoTotal { get; set; }

        // Listados para selects - do not validate/bind these from request
        [ValidateNever]
        public IEnumerable<Membresia> Membresias { get; set; }
        [ValidateNever]
        public IEnumerable<Entrenador> Entrenadores { get; set; }
        [ValidateNever]
        public IEnumerable<MetodoPago> MetodosPago { get; set; }
    }
}
