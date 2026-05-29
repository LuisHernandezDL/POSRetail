using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class DetalleDevolucionProveedor
    {
        [Key]
        public int IdDetalleDevolucion { get; set; }

        [Required]
        public int IdDevolucion { get; set; }

        [Required]
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        [ForeignKey("IdDevolucion")]
        public DevolucionProveedor? DevolucionProveedor { get; set; }

        [ForeignKey("IdProducto")]
        public Producto? Producto { get; set; }
    }
}