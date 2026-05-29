using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;
using POSRetail.Models;
using POSRetail.ViewModels;

namespace POSRetail.Controllers
{
    public class ComprasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ComprasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var compras = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();

            return View(compras);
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
        public async Task<IActionResult> Create(CompraViewModel model)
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

            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            decimal subtotal = model.Cantidad * model.PrecioUnitario;

            using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                var compra = new Compra
                {
                    IdProveedor = model.IdProveedor,
                    IdUsuario = idUsuario,
                    Fecha = DateTime.Now,
                    TipoCompra = model.TipoCompra,
                    Total = subtotal,
                    Estado = "Registrada"
                };

                _context.Compras.Add(compra);
                await _context.SaveChangesAsync();

                var detalle = new DetalleCompra
                {
                    IdCompra = compra.IdCompra,
                    IdProducto = model.IdProducto,
                    Cantidad = model.Cantidad,
                    PrecioUnitario = model.PrecioUnitario,
                    Subtotal = subtotal
                };

                _context.DetalleCompras.Add(detalle);

                producto.Stock += model.Cantidad;
                producto.PrecioCompra = model.PrecioUnitario;

                _context.Productos.Update(producto);

                var kardex = new KardexMovimiento
                {
                    IdProducto = producto.IdProducto,
                    Fecha = DateTime.Now,
                    TipoMovimiento = "Compra",
                    Referencia = $"Compra #{compra.IdCompra}",
                    Entrada = model.Cantidad,
                    Salida = 0,
                    StockResultante = producto.Stock,
                    Observacion = $"Compra {model.TipoCompra} registrada al proveedor."
                };

                _context.KardexMovimientos.Add(kardex);

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch
            {
                await transaccion.RollbackAsync();

                ModelState.AddModelError("", "Ocurrió un error al registrar la compra.");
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

            var compra = await _context.Compras
                .Include(c => c.Proveedor)
                .Include(c => c.Usuario)
                .Include(c => c.DetalleCompras!)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(c => c.IdCompra == id);

            if (compra == null)
            {
                return NotFound();
            }

            return View(compra);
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

            ViewBag.TiposCompra = new SelectList(new List<string>
            {
                "Contado",
                "Credito"
            });
        }
    }
}
