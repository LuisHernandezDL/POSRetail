using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;

namespace POSRetail.Controllers
{
    public class KardexController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KardexController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Muestra todos los movimientos de inventario registrados en Kardex.
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var movimientos = await _context.KardexMovimientos
                .Include(k => k.Producto)
                .OrderByDescending(k => k.Fecha)
                .ToListAsync();

            return View(movimientos);
        }
    }
}