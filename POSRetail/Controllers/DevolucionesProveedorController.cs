using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;
using POSRetail.Models;
using POSRetail.ViewModels;

namespace POSRetail.Controllers
{
    public class DevolucionesProveedorController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DevolucionesProveedorController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var devoluciones = await _context.DevolucionesProveedor
                .Include(d => d.Proveedor)
                .Include(d => d.Usuario)
                .OrderByDescending(d => d.Fecha)
                .ToListAsync();

            return View(devoluciones);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            CargarListas();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DevolucionProveedorViewModel model)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            if (!ModelState.IsValid)
            {
                CargarListas();
                return View(model);
            }

            var producto = await _context.Productos.FindAsync(model.IdProducto);

            if (producto == null)
            {
                ModelState.AddModelError("", "El producto seleccionado no existe.");
                CargarListas();
                return View(model);
            }

            if (producto.Stock < model.Cantidad)
            {
                ModelState.AddModelError("", "No hay stock suficiente para realizar la devolución al proveedor.");
                CargarListas();
                return View(model);
            }

            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            decimal subtotal = model.Cantidad * model.PrecioUnitario;

            using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                var devolucion = new DevolucionProveedor
                {
                    IdProveedor = model.IdProveedor,
                    IdUsuario = idUsuario,
                    Fecha = DateTime.Now,
                    Motivo = model.Motivo,
                    Total = subtotal,
                    Estado = "Registrada"
                };

                _context.DevolucionesProveedor.Add(devolucion);
                await _context.SaveChangesAsync();

                var detalle = new DetalleDevolucionProveedor
                {
                    IdDevolucion = devolucion.IdDevolucion,
                    IdProducto = model.IdProducto,
                    Cantidad = model.Cantidad,
                    PrecioUnitario = model.PrecioUnitario,
                    Subtotal = subtotal
                };

                _context.DetalleDevolucionesProveedor.Add(detalle);

                producto.Stock -= model.Cantidad;
                _context.Productos.Update(producto);

                var kardex = new KardexMovimiento
                {
                    IdProducto = producto.IdProducto,
                    Fecha = DateTime.Now,
                    TipoMovimiento = "DevolucionProveedor",
                    Referencia = $"Devolución proveedor #{devolucion.IdDevolucion}",
                    Entrada = 0,
                    Salida = model.Cantidad,
                    StockResultante = producto.Stock,
                    Observacion = $"Devolución al proveedor. Motivo: {model.Motivo}"
                };

                _context.KardexMovimientos.Add(kardex);

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaccion.RollbackAsync();

                ModelState.AddModelError("", "Ocurrió un error al registrar la devolución.");
                CargarListas();
                return View(model);
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var devolucion = await _context.DevolucionesProveedor
                .Include(d => d.Proveedor)
                .Include(d => d.Usuario)
                .Include(d => d.DetalleDevolucionesProveedor!)
                    .ThenInclude(det => det.Producto)
                .FirstOrDefaultAsync(d => d.IdDevolucion == id);

            if (devolucion == null)
            {
                return NotFound();
            }

            return View(devolucion);
        }

        private void CargarListas()
        {
            ViewBag.Proveedores = new SelectList(
                _context.Proveedores.Where(p => p.Estado).ToList(),
                "IdProveedor",
                "Nombre"
            );

            ViewBag.Productos = new SelectList(
                _context.Productos.Where(p => p.Estado).ToList(),
                "IdProducto",
                "Nombre"
            );
        }
    }
}