using Microsoft.AspNetCore.Identity;
using POSRetail.Models;

namespace POSRetail.Data
{
    public static class SeedData
    {
        // Este método crea un usuario administrador inicial si no existe.
        public static void Inicializar(ApplicationDbContext context)
        {
            // Verifica si ya existe algún usuario.
            if (context.Usuarios.Any())
            {
                return;
            }

            // Busca el rol Administrador.
            var rolAdmin = context.Roles.FirstOrDefault(r => r.NombreRol == "Administrador");

            if (rolAdmin == null)
            {
                rolAdmin = new Rol
                {
                    NombreRol = "Administrador",
                    Descripcion = "Usuario con acceso completo al sistema"
                };

                context.Roles.Add(rolAdmin);
                context.SaveChanges();
            }

            var usuario = new Usuario
            {
                IdRol = rolAdmin.IdRol,
                NombreCompleto = "Administrador del Sistema",
                Correo = "admin@posretail.com",
                NombreUsuario = "admin",
                IntentosFallidos = 0,
                Bloqueado = false,
                FechaCreacion = DateTime.Now
            };

            var passwordHasher = new PasswordHasher<Usuario>();

            // Contraseña de prueba para iniciar sesión.
            usuario.PasswordHash = passwordHasher.HashPassword(usuario, "Admin123!");

            context.Usuarios.Add(usuario);
            context.SaveChanges();
        }
    }
}
