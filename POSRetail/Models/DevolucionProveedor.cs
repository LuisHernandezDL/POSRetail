using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class DevolucionProveedor
    {
        [Key]
        public int IdDevolucion { get; set; }

        [Required]
        public int IdProveedor { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(250)]
        public string Motivo { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; } = 0;

        [StringLength(20)]
        public string Estado { get; set; } = "Registrada";

        [ForeignKey("IdProveedor")]
        public Proveedor? Proveedor { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public ICollection<DetalleDevolucionProveedor>? DetalleDevolucionesProveedor { get; set; }
    }
}
