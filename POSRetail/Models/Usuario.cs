using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class Usuario
    {
        [Key]
        public int IdUsuario { get; set; }

        [Required]
        public int IdRol { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        public int IntentosFallidos { get; set; } = 0;

        public bool Bloqueado { get; set; } = false;

        [StringLength(255)]
        public string? TokenRecuperacion { get; set; }

        public DateTime? TokenExpira { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        // Relación con la tabla Roles.
        [ForeignKey("IdRol")]
        public Rol? Rol { get; set; }
    }
}
