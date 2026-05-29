using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using POSRetail.Models;

namespace POSRetail.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Este bloque valida si existe una sesión activa.
            // Si no hay usuario en sesión, se redirige al login.
            if (HttpContext.Session.GetInt32("IdUsuario") == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
