using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;
using POSRetail.Models;
using POSRetail.ViewModels;
using System.Text.RegularExpressions;

namespace POSRetail.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        // Muestra la pantalla de login.
        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") != null)
            {
                return RedirectToAction("Index", "Home");
            }

            return View();
        }

        // Procesa los datos ingresados en el login.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u =>
                    u.NombreUsuario == model.UsuarioOCorreo ||
                    u.Correo == model.UsuarioOCorreo);

            if (usuario == null)
            {
                ViewBag.Error = "Usuario o contraseña incorrectos.";
                return View(model);
            }

            if (usuario.Bloqueado)
            {
                ViewBag.Error = "El usuario se encuentra bloqueado por intentos fallidos.";
                return View(model);
            }

            var resultado = _passwordHasher.VerifyHashedPassword(
                usuario,
                usuario.PasswordHash,
                model.Password
            );

            if (resultado == PasswordVerificationResult.Success)
            {
                usuario.IntentosFallidos = 0;
                await _context.SaveChangesAsync();

                HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
                HttpContext.Session.SetString("NombreUsuario", usuario.NombreUsuario);
                HttpContext.Session.SetString("Rol", usuario.Rol?.NombreRol ?? "Sin rol");

                return RedirectToAction("Index", "Home");
            }

            usuario.IntentosFallidos++;

            if (usuario.IntentosFallidos > 3)
            {
                usuario.Bloqueado = true;
                ViewBag.Error = "El usuario fue bloqueado por superar más de 3 intentos fallidos.";
            }
            else
            {
                ViewBag.Error = $"Usuario o contraseña incorrectos. Intentos fallidos: {usuario.IntentosFallidos}";
            }

            await _context.SaveChangesAsync();

            return View(model);
        }

        // Muestra la pantalla para solicitar recuperación de contraseña.
        [HttpGet]
        public IActionResult RecuperarPassword()
        {
            return View();
        }

        // Genera un token de recuperación para el correo ingresado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecuperarPassword(RecuperarPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Correo == model.Correo);

            if (usuario == null)
            {
                ViewBag.Error = "No se encontró un usuario registrado con ese correo.";
                return View(model);
            }

            string token = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            usuario.TokenRecuperacion = token;
            usuario.TokenExpira = DateTime.Now.AddMinutes(30);

            await _context.SaveChangesAsync();

            // Para el proyecto académico mostramos el token en pantalla.
            // En un sistema real, este token debería enviarse por correo electrónico.
            ViewBag.Mensaje = "Se generó un token de recuperación. Para la demostración académica se muestra en pantalla.";
            ViewBag.Token = token;

            return View(model);
        }

        // Muestra la pantalla para restablecer contraseña.
        [HttpGet]
        public IActionResult RestablecerPassword()
        {
            return View();
        }

        // Restablece la contraseña usando el token generado.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestablecerPassword(RestablecerPasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!PasswordEsValida(model.NuevaPassword))
            {
                ModelState.AddModelError(
                    "NuevaPassword",
                    "La contraseña debe tener más de 7 y menos de 12 caracteres, incluyendo mayúsculas, minúsculas, números y caracteres especiales."
                );

                return View(model);
            }

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.TokenRecuperacion == model.Token &&
                    u.TokenExpira != null &&
                    u.TokenExpira > DateTime.Now);

            if (usuario == null)
            {
                ViewBag.Error = "El token es inválido o ya expiró.";
                return View(model);
            }

            usuario.PasswordHash = _passwordHasher.HashPassword(usuario, model.NuevaPassword);
            usuario.TokenRecuperacion = null;
            usuario.TokenExpira = null;
            usuario.IntentosFallidos = 0;
            usuario.Bloqueado = false;

            await _context.SaveChangesAsync();

            ViewBag.Mensaje = "La contraseña fue restablecida correctamente. Ya puede iniciar sesión.";

            return View();
        }

        // Cierra la sesión del usuario y lo redirige al login.
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login", "Auth");
        }

        // Valida las reglas de contraseña solicitadas en el proyecto.
        private bool PasswordEsValida(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            // Más de 7 y menos de 12 significa de 8 a 11 caracteres.
            if (password.Length < 8 || password.Length > 11)
            {
                return false;
            }

            bool tieneMayuscula = Regex.IsMatch(password, "[A-Z]");
            bool tieneMinuscula = Regex.IsMatch(password, "[a-z]");
            bool tieneNumero = Regex.IsMatch(password, "[0-9]");
            bool tieneEspecial = Regex.IsMatch(password, @"[\W_]");

            return tieneMayuscula && tieneMinuscula && tieneNumero && tieneEspecial;
        }
    }
}