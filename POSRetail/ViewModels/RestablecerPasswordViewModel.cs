using System.ComponentModel.DataAnnotations;

namespace POSRetail.ViewModels
{
    public class RestablecerPasswordViewModel
    {
        [Required(ErrorMessage = "Debe ingresar el token de recuperación.")]
        public string Token { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe ingresar la nueva contraseña.")]
        [DataType(DataType.Password)]
        public string NuevaPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe confirmar la nueva contraseña.")]
        [DataType(DataType.Password)]
        [Compare("NuevaPassword", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; } = string.Empty;
    }
}