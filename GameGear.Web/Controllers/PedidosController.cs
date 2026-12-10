using System.Collections.Generic;
using GameGear.Core;
using GameGear.Core.Interfaces;
using GameGear.Web.Helpers;
using GameGear.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    public class PedidosController : Controller
    {
        private readonly IGestorProductos gestorProductos;
        private readonly IGestorUsuarios gestorUsuarios;
        private readonly IGestorPedidos gestorPedidos;

        public PedidosController(IGestorProductos gestorProductos, IGestorUsuarios gestorUsuarios, IGestorPedidos gestorPedidos)
        {
            this.gestorProductos = gestorProductos;
            this.gestorUsuarios = gestorUsuarios;
            this.gestorPedidos = gestorPedidos;
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Checkout(MedioPago medioPago, TipoEntrega tipoEntrega)
        {
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            Usuario usuario = usuarioId.HasValue ? gestorUsuarios.ObtenerPorId(usuarioId.Value) : null;

            List<CarritoItemSesion> itemsSesion = HttpContext.Session.Get<List<CarritoItemSesion>>("Carrito") ?? new List<CarritoItemSesion>();
            Carrito carrito = new Carrito(usuario);

            foreach (CarritoItemSesion itemSesion in itemsSesion)
            {
                Producto producto = gestorProductos.ObtenerPorId(itemSesion.ProductoId);
                if (producto != null)
                {
                    carrito.Items.Add(new ItemCarrito(producto, itemSesion.Cantidad));
                }
            }

            string resultado = gestorPedidos.ProcesarCompra(usuario, carrito, medioPago, tipoEntrega, out Pedido pedidoGenerado);

            if (pedidoGenerado == null)
            {
                ViewBag.Mensaje = resultado;
                return View();
            }

            HttpContext.Session.Remove("Carrito");

            return RedirectToAction("Confirmacion", new { id = pedidoGenerado.Id });
        }

        public IActionResult Confirmacion(int id)
        {
            ViewBag.PedidoId = id;
            return View();
        }

        // "Mis compras" ahora está dentro del perfil; esta ruta queda por compatibilidad
        public IActionResult Historial()
        {
            return RedirectToAction("MisCompras", "Perfil");
        }
    }
}
