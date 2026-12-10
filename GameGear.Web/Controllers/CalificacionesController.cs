using System.Globalization;
using GameGear.Core;
using GameGear.Core.Interfaces;
using GameGear.Web.Filters;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    // Solo los clientes califican productos (el administrador no).
    [RolRequerido("Cliente")]
    public class CalificacionesController : Controller
    {
        private readonly IGestorCalificaciones gestorCalificaciones;
        private readonly IGestorUsuarios gestorUsuarios;
        private readonly IGestorProductos gestorProductos;

        public CalificacionesController(IGestorCalificaciones gestorCalificaciones, IGestorUsuarios gestorUsuarios, IGestorProductos gestorProductos)
        {
            this.gestorCalificaciones = gestorCalificaciones;
            this.gestorUsuarios = gestorUsuarios;
            this.gestorProductos = gestorProductos;
        }

        [HttpPost]
        public IActionResult Calificar(int productoId, string puntaje, string comentario)
        {
            Producto producto = gestorProductos.ObtenerPorId(productoId);
            if (producto == null || !producto.Activo)
            {
                return NotFound();
            }

            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            Usuario usuario = usuarioId.HasValue ? gestorUsuarios.ObtenerPorId(usuarioId.Value) : null;
            if (usuario == null)
            {
                return RedirectToAction("Login", "Cuenta");
            }

            string resultado;
            if (!int.TryParse(puntaje?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int estrellas))
            {
                resultado = "Error: elige una calificación de 1 a 5 estrellas.";
            }
            else
            {
                resultado = gestorCalificaciones.Calificar(usuario, productoId, estrellas, comentario);
            }

            TempData[resultado.StartsWith("Error") ? "Error" : "Exito"] = resultado;

            return RedirectToAction("Detalle", "Catalogo", new { id = productoId });
        }
    }
}
