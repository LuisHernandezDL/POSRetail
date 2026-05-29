using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;
using POSRetail.Models;

namespace POSRetail.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Este constructor permite usar la base de datos desde el controlador.
        public ProveedoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Muestra el listado de proveedores registrados.
        public async Task<IActionResult> Index()
        {
            // Verifica que exista una sesión activa.
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var proveedores = await _context.Proveedores.ToListAsync();
            return View(proveedores);
        }

        // Muestra el formulario para crear un proveedor.
        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // Guarda el proveedor en la base de datos.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Proveedor proveedor)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                proveedor.Estado = true;

                _context.Proveedores.Add(proveedor);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(proveedor);
        }

        // Muestra el formulario para editar un proveedor.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // Actualiza los datos del proveedor.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Proveedor proveedor)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != proveedor.IdProveedor)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(proveedor);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(proveedor);
        }

        // Muestra la pantalla de confirmación para eliminar.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor == null)
            {
                return NotFound();
            }

            return View(proveedor);
        }

        // Realiza eliminación lógica del proveedor.
        // No se borra físicamente para evitar problemas si luego tiene compras relacionadas.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var proveedor = await _context.Proveedores.FindAsync(id);

            if (proveedor != null)
            {
                proveedor.Estado = false;
                _context.Update(proveedor);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
