using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace SaiyaGymWeb.Models
{
    [Table("Entrenadores")]
    public class Entrenador
    {
        [Key]
        [Column("EntrenadorId")]
        public int EntrenadorId { get; set; } // keep property name but map to DB column

        [Required]
        [Column("Nombre")]
        public string Nombre { get; set; }

        [Column("Especialidad")]
        public string? Especialidad { get; set; }

        [Column("Telefono")]
        public string? Telefono { get; set; }

        // Credenciales para login de entrenador
        // These fields may not exist in DB for Entrenadores table in some schemas.
        // Mark as NotMapped to avoid EF trying to read non-existent columns.
        [NotMapped]
        public string? Usuario { get; set; }

        [NotMapped]
        public string? Password { get; set; }

        // Control de acceso
        [Column("Activo")]
        public bool? Activo { get; set; } = true;

        // Navigation: Entrenador -> Clientes (one-to-many)
        public virtual ICollection<Cliente>? Clientes { get; set; }
    }
}
