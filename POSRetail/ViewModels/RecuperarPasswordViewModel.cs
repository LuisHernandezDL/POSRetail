using System.ComponentModel.DataAnnotations;

namespace POSRetail.ViewModels
{
    public class RecuperarPasswordViewModel
    {
        [Required(ErrorMessage = "Debe ingresar su correo electrónico.")]
        [EmailAddress(ErrorMessage = "Debe ingresar un correo válido.")]
        public string Correo { get; set; } = string.Empty;
    }
}