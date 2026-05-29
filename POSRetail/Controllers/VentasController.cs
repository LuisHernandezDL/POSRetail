using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using POSRetail.Data;
using POSRetail.Models;
using POSRetail.ViewModels;

namespace POSRetail.Controllers
{
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var ventas = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .OrderByDescending(v => v.Fecha)
                .ToListAsync();

            return View(ventas);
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
        public async Task<IActionResult> Create(VentaViewModel model)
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
                ModelState.AddModelError("", "No hay stock suficiente para realizar la venta.");
                CargarListas();
                return View(model);
            }

            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            decimal precioUnitario = producto.PrecioVenta;
            decimal subtotal = model.Cantidad * precioUnitario;

            using var transaccion = await _context.Database.BeginTransactionAsync();

            try
            {
                var venta = new Venta
                {
                    IdCliente = model.IdCliente,
                    IdUsuario = idUsuario,
                    Fecha = DateTime.Now,
                    Total = subtotal,
                    Estado = "Registrada"
                };

                _context.Ventas.Add(venta);
                await _context.SaveChangesAsync();

                var detalle = new DetalleVenta
                {
                    IdVenta = venta.IdVenta,
                    IdProducto = producto.IdProducto,
                    Cantidad = model.Cantidad,
                    PrecioUnitario = precioUnitario,
                    Subtotal = subtotal
                };

                _context.DetalleVentas.Add(detalle);

                producto.Stock -= model.Cantidad;
                _context.Productos.Update(producto);

                var pago = new Pago
                {
                    IdVenta = venta.IdVenta,
                    FechaPago = DateTime.Now,
                    Monto = subtotal,
                    MetodoPago = model.MetodoPago,
                    NumeroComprobante = $"PAGO-{venta.IdVenta.ToString("D5")}"
                };

                _context.Pagos.Add(pago);

                var kardex = new KardexMovimiento
                {
                    IdProducto = producto.IdProducto,
                    Fecha = DateTime.Now,
                    TipoMovimiento = "Venta",
                    Referencia = $"Venta #{venta.IdVenta}",
                    Entrada = 0,
                    Salida = model.Cantidad,
                    StockResultante = producto.Stock,
                    Observacion = "Venta registrada desde el módulo de ventas."
                };

                _context.KardexMovimientos.Add(kardex);

                await _context.SaveChangesAsync();
                await transaccion.CommitAsync();

                return RedirectToAction("Comprobante", new { id = venta.IdVenta });
            }
            catch
            {
                await transaccion.RollbackAsync();

                ModelState.AddModelError("", "Ocurrió un error al registrar la venta.");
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

            var venta = await ObtenerVentaCompleta(id);

            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        public async Task<IActionResult> Comprobante(int id)
        {
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            var venta = await ObtenerVentaCompleta(id);

            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        private async Task<Venta?> ObtenerVentaCompleta(int id)
        {
            return await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Usuario)
                .Include(v => v.DetalleVentas!)
                    .ThenInclude(d => d.Producto)
                .Include(v => v.Pagos)
                .FirstOrDefaultAsync(v => v.IdVenta == id);
        }

        private void CargarListas()
        {
            ViewBag.Clientes = new SelectList(
                _context.Clientes.Where(c => c.Estado).ToList(),
                "IdCliente",
                "Nombre"
            );

            ViewBag.Productos = new SelectList(
                _context.Productos.Where(p => p.Estado && p.Stock > 0).ToList(),
                "IdProducto",
                "Nombre"
            );

            ViewBag.MetodosPago = new SelectList(new List<string>
            {
                "Efectivo",
                "Tarjeta",
                "Transferencia"
            });
        }
    }
}