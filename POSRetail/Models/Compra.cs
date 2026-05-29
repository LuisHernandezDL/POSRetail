using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class Compra
    {
        [Key]
        public int IdCompra { get; set; }

        [Required]
        public int IdProveedor { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(20)]
        public string TipoCompra { get; set; } = string.Empty;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; } = 0;

        [StringLength(20)]
        public string Estado { get; set; } = "Registrada";

        [ForeignKey("IdProveedor")]
        public Proveedor? Proveedor { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario? Usuario { get; set; }

        public ICollection<DetalleCompra>? DetalleCompras { get; set; }
    }
}
