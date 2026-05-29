using Microsoft.AspNetCore.Mvc;
using POSRetail.Data;

namespace POSRetail.Controllers
{
    public class PruebaConexionController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Este constructor recibe la conexión a la base de datos mediante Entity Framework Core.
        public PruebaConexionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Esta acción prueba si el proyecto puede leer la tabla Roles desde SQL Server.
        public IActionResult Index()
        {
            int cantidadRoles = _context.Roles.Count();

            return Content($"Conexión exitosa a POSRetailDB. Cantidad de roles encontrados: {cantidadRoles}");
        }
    }
}