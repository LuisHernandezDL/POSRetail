using System.ComponentModel.DataAnnotations;

namespace POSRetail.ViewModels
{
    public class VentaViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar un cliente.")]
        public int IdCliente { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un producto.")]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "Debe ingresar la cantidad.")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0.")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "Debe seleccionar el método de pago.")]
        public string MetodoPago { get; set; } = string.Empty;
    }
}