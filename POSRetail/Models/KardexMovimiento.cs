using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POSRetail.Models
{
    public class KardexMovimiento
    {
        [Key]
        public int IdMovimiento { get; set; }

        [Required]
        public int IdProducto { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        [StringLength(30)]
        public string TipoMovimiento { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Referencia { get; set; }

        public int Entrada { get; set; } = 0;

        public int Salida { get; set; } = 0;

        public int StockResultante { get; set; }

        [StringLength(250)]
        public string? Observacion { get; set; }

        [ForeignKey("IdProducto")]
        public Producto? Producto { get; set; }
    }
}