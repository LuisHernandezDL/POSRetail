using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;
using POSRetail.Models;

namespace POSRetail.Controllers
{
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Este constructor recibe el contexto de base de datos para trabajar con la tabla Productos.
        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Muestra el listado de productos registrados.
        public async Task<IActionResult> Index()
        {
            // Valida que el usuario haya iniciado sesión.
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var productos = await _context.Productos.ToListAsync();
            return View(productos);
        }

        // Muestra el formulario para crear un producto.
        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        // Guarda el producto en la base de datos.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (ModelState.IsValid)
            {
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }

        // Muestra el formulario para editar un producto.
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // Actualiza los datos del producto.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (id != producto.IdProducto)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Update(producto);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(producto);
        }

        // Muestra la pantalla para confirmar eliminación.
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        // Desactiva el producto en lugar de eliminarlo físicamente.
        // Esto evita errores cuando el producto ya tiene compras, ventas o movimientos de Kardex relacionados.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var producto = await _context.Productos.FindAsync(id);

            if (producto != null)
            {
                producto.Estado = false;
                _context.Productos.Update(producto);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}