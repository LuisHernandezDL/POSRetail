using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;

namespace POSRetail.Controllers
{
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Muestra un reporte básico de ventas.
        public async Task<IActionResult> Ventas(DateTime? fechaInicio, DateTime? fechaFin)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var consulta = _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .AsQueryable();

            if (fechaInicio.HasValue)
            {
                consulta = consulta.Where(v => v.Fecha.Date >= fechaInicio.Value.Date);
            }

            if (fechaFin.HasValue)
            {
                consulta = consulta.Where(v => v.Fecha.Date <= fechaFin.Value.Date);
            }

            var ventas = await consulta
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            ViewBag.FechaInicio = fechaInicio?.ToString("yyyy-MM-dd");
            ViewBag.FechaFin = fechaFin?.ToString("yyyy-MM-dd");
            ViewBag.TotalVentas = ventas.Sum(v => v.Total);
            ViewBag.CantidadVentas = ventas.Count;

            return View(ventas);
        }
    }
}