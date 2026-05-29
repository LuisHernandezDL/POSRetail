using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class Pago
    {
        [Key]
        public int IdPago { get; set; }

        [Required]
        public int IdVenta { get; set; }

        public DateTime FechaPago { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Monto { get; set; }

        [Required]
        [StringLength(50)]
        public string MetodoPago { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string NumeroComprobante { get; set; } = string.Empty;

        [ForeignKey("IdVenta")]
        public Venta? Venta { get; set; }
    }
}
