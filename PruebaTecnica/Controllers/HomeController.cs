using Microsoft.AspNetCore.Mvc;

namespace PruebaTecnica.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Perfil()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("UsuarioId")))
                return RedirectToAction("Login", "Account");

            ViewBag.Nombre = HttpContext.Session.GetString("NombreCompleto");
            return View();
        }
    }
}
