using Microsoft.EntityFrameworkCore;
using POSRetail.Models;

namespace POSRetail.Data
{
    public class ApplicationDbContext : DbContext
    {
        // Este constructor permite recibir la configuración de conexión a la base de datos.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Estas propiedades representarán las tablas principales del sistema.
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<DetalleCompra> DetalleCompras { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<DevolucionProveedor> DevolucionesProveedor { get; set; }
        public DbSet<DetalleDevolucionProveedor> DetalleDevolucionesProveedor { get; set; }
        public DbSet<KardexMovimiento> KardexMovimientos { get; set; }
    }
}