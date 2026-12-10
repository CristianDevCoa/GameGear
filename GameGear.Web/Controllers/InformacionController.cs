using GameGear.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    // Páginas informativas abiertas a todos (con o sin sesión).
    public class InformacionController : Controller
    {
        private readonly IGestorPedidos gestorPedidos;

        public InformacionController(IGestorPedidos gestorPedidos)
        {
            this.gestorPedidos = gestorPedidos;
        }

        public IActionResult Ofertas()
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            ViewBag.MostrarFlyer = !usuarioId.HasValue || gestorPedidos.EsPrimeraCompra(usuarioId.Value);
            ViewBag.FlyerInvitado = !usuarioId.HasValue;

            return View();
        }

        public IActionResult Ayuda()
        {
            return View();
        }
    }
}
