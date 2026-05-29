using System.ComponentModel.DataAnnotations;

namespace POSRetail.ViewModels
{
    public class LoginViewModel
    {
        // Este campo recibirá el correo o nombre de usuario ingresado en el formulario.
        [Required(ErrorMessage = "Debe ingresar su usuario o correo.")]
        public string UsuarioOCorreo { get; set; } = string.Empty;

        // Este campo recibirá la contraseña ingresada en el formulario.
        [Required(ErrorMessage = "Debe ingresar su contraseña.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
