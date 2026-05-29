using System.ComponentModel.DataAnnotations;

namespace POSRetail.ViewModels
{
    public class CompraViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un proveedor.")]
        public int IdProveedor { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el tipo de compra.")]
        public string TipoCompra { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la cantidad.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "Debe ingresar el precio unitario.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0.")]
        public decimal PrecioUnitario { get; set; }
    }
}