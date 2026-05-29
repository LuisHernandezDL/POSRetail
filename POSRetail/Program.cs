using Microsoft.EntityFrameworkCore;
using POSRetail.Data;

var builder = WebApplication.CreateBuilder(args);

// Agrega servicios MVC al proyecto.
builder.Services.AddControllersWithViews();

// Configura la conexión a SQL Server.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Habilita sesiones para login más adelante.
builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}

app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

// Crea datos iniciales, como el usuario administrador, si no existen.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    SeedData.Inicializar(context);
}

app.Run();