using GameGear.Core;
using GameGear.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    public class CuentaController : Controller
    {
        private readonly IGestorUsuarios gestorUsuarios;

        // Se pide la INTERFAZ, no la clase concreta. ASP.NET Core entrega
        // automáticamente la instancia registrada en Program.cs.
        public CuentaController(IGestorUsuarios gestorUsuarios)
        {
            this.gestorUsuarios = gestorUsuarios;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            string resultado = gestorUsuarios.IniciarSesion(email, password, out Usuario usuario);

            if (usuario == null)
            {
                ViewBag.Mensaje = resultado;
                return View();
            }

            HttpContext.Session.SetInt32("UsuarioId", usuario.Id);
            HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre);
            HttpContext.Session.SetString("UsuarioRol", usuario.Rol.ToString());

            return RedirectToAction("Index", "Catalogo");
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Registro(string nombre, string email, string password, string confirmarPassword)
        {
            string resultado = gestorUsuarios.Registrar(nombre, email, password, confirmarPassword);

            if (resultado.StartsWith("Error"))
            {
                ViewBag.Mensaje = resultado;
                ViewBag.Nombre = nombre;
                ViewBag.Email = email;
                return View();
            }

            TempData["Exito"] = resultado;
            return RedirectToAction("Login");
        }

        public IActionResult AccesoDenegado()
        {
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
