using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        [Required]
        [StringLength(30)]
        public string Codigo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Descripcion { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioCompra { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }

        public int Stock { get; set; } = 0;

        public bool Estado { get; set; } = true;

        public ICollection<DetalleCompra>? DetalleCompras { get; set; }

        public ICollection<DetalleVenta>? DetalleVentas { get; set; }

        public ICollection<DetalleDevolucionProveedor>? DetalleDevolucionesProveedor { get; set; }

        public ICollection<KardexMovimiento>? KardexMovimientos { get; set; }
    }
}
