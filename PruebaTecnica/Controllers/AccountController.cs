using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Models;
using System.Security.Cryptography;
using System.Text;

namespace PruebaTecnica.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _db;

        public AccountController(AppDbContext db)
        {
            _db = db;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {

            int cvf = HttpContext.Session.GetInt32("CVF") ?? 0;

            var usuario = _db.Usuarios.FirstOrDefault(u => u.Username == username);

            if (usuario != null && usuario.Esta_Bloqueado)
            {
                return View("CuentaBloqueada");
            }

            var hash = HashearPassword(password);
            if (usuario != null && usuario.PasswordHash == hash)
            {

                HttpContext.Session.Remove("CVF");
                HttpContext.Session.SetString("UsuarioId", usuario.Id.ToString());
                HttpContext.Session.SetString("NombreCompleto", usuario.NombreCompleto);
                HttpContext.Session.SetString("InicioSesion", DateTime.Now.ToString());
                return RedirectToAction("Perfil", "Home");
            }
            else
            {
                cvf++;
                HttpContext.Session.SetInt32("CVF", cvf);

                if (cvf >= 5)
                {

                    if (usuario != null)
                    {
                        usuario.Esta_Bloqueado = true;
                        usuario.FechaBloqueo = DateTime.Now;
                        _db.SaveChanges();
                    }
                    return View("CuentaBloqueada");
                }
                else
                {
                    ViewBag.Error = $"Usuario o contraseña incorrectos. Intento {cvf} de 5.";
                }
                return View();
            }
        }

        public IActionResult ExtenderSesion()
        {
            HttpContext.Session.SetString("InicioSesion", DateTime.Now.ToString());
            return Ok();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
        public IActionResult Bienvenida()
        {
            return View();
        }

        private string HashearPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return BitConverter.ToString(bytes).Replace("-", "").ToUpper();
        }
    }
}