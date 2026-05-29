using System.ComponentModel.DataAnnotations;

namespace POSRetail.Models
{
    public class Rol
    {
        [Key]
        public int IdRol { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreRol { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Descripcion { get; set; }

        // Relación: un rol puede tener muchos usuarios.
        public ICollection<Usuario>? Usuarios { get; set; }
    }
}
