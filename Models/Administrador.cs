using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaiyaGymWeb.Models
{
    [Table("Administrador")]
    public class Administrador
    {
        [Key]
        [Column("AdminId")]
        public int AdminId { get; set; }

        [Column("Usuario")]
        public string? Usuario { get; set; }

        [Column("Password")]
        public string? Password { get; set; }

        [Column("RolId")]
        public int? RolId { get; set; }

        public virtual Rol? Rol { get; set; }

        // Control de acceso (nullable in DB) - treat null as false when checking
        [Column("Activo")]
        public bool? Activo { get; set; } = false;
    }
}
