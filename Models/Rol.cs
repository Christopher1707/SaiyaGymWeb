using System.ComponentModel.DataAnnotations;
namespace SaiyaGymWeb.Models
{
    public class Rol
    {
        [Key]
        public int RolId { get; set; }
        [Required]
        public string NombreRol { get; set; }
    }
}
