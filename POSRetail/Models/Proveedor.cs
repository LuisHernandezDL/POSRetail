using System.ComponentModel.DataAnnotations;

namespace POSRetail.Models
{
    public class Proveedor
    {
        [Key]
        public int IdProveedor { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(25)]
        public string? Nit { get; set; }

        [StringLength(20)]
        public string? Telefono { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Correo { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        public bool Estado { get; set; } = true;

        public ICollection<Compra>? Compras { get; set; }

        public ICollection<DevolucionProveedor>? DevolucionesProveedor { get; set; }
    }
}
