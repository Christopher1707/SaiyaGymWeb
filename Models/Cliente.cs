using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaiyaGymWeb.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        [Column("ClienteId")]
        public int ClienteId { get; set; }

        [Required]
        [Column("Usuario")]
        public string Usuario { get; set; }

        [Required]
        [Column("Password")]
        public string Password { get; set; }

        [Required]
        [Column("Nombres")]
        public string Nombres { get; set; }

        [Required]
        [Column("Apellidos")]
        public string Apellidos { get; set; }

        [Column("Telefono")]
        public string? Telefono { get; set; }

        [Column("EstadoCuenta")]
        public string? EstadoCuenta { get; set; }

        [Column("FechaRegistro")]
        public DateTime? FechaRegistro { get; set; }

        [Column("EntrenadorId")]
        public int? EntrenadorId { get; set; }

        [Column("RolId")]
        public int? RolId { get; set; }

        public virtual Entrenador? Entrenador { get; set; }
        public virtual Rol? Rol { get; set; }

        // Navigation to inscripciones
        public virtual ICollection<Inscripcion>? Inscripciones { get; set; }

        // Computed property: true if latest inscripcion FechaFin is in the future (or today)
        public bool EstaActivo
        {
            get
            {
                var last = Inscripciones?.OrderByDescending(i => i.FechaFin).FirstOrDefault();
                if (last == null) return false;
                return last.FechaFin >= DateTime.Now;
            }
        }
    }
}
