using System.Collections.Generic;
using System.Linq;
using GameGear.Core;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;
using GameGear.Web.Helpers;
using GameGear.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace GameGear.Web.Controllers
{
    public class CarritoController : Controller
    {
        private readonly IGestorProductos gestorProductos;
        private readonly IGestorPedidos gestorPedidos;

        public CarritoController(IGestorProductos gestorProductos, IGestorPedidos gestorPedidos)
        {
            this.gestorProductos = gestorProductos;
            this.gestorPedidos = gestorPedidos;
        }

        public IActionResult Index()
        {
            List<ItemCarrito> items = ArmarCarritoDesdeSesion();

            // Descuento de bienvenida: se calcula con la misma regla que usa el servicio al comprar
            int? usuarioId = HttpContext.Session.GetInt32("UsuarioId");
            bool primeraCompra = usuarioId.HasValue && gestorPedidos.EsPrimeraCompra(usuarioId.Value);
            decimal subtotal = items.Sum(i => i.Subtotal());

            ViewBag.Descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(subtotal, primeraCompra);
            ViewBag.SinSesion = !usuarioId.HasValue;

            return View(items);
        }

        [HttpPost]
        public IActionResult Agregar(int productoId, int cantidad)
        {
            List<CarritoItemSesion> itemsSesion = ObtenerCarritoDeSesion();

            CarritoItemSesion existente = itemsSesion.FirstOrDefault(i => i.ProductoId == productoId);
            if (existente != null)
            {
                existente.Cantidad += cantidad;
            }
            else
            {
                itemsSesion.Add(new CarritoItemSesion { ProductoId = productoId, Cantidad = cantidad });
            }

            GuardarCarritoEnSesion(itemsSesion);

            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Eliminar(int productoId)
        {
            List<CarritoItemSesion> itemsSesion = ObtenerCarritoDeSesion();
            itemsSesion.RemoveAll(i => i.ProductoId == productoId);
            GuardarCarritoEnSesion(itemsSesion);

            return RedirectToAction("Index");
        }

        private List<CarritoItemSesion> ObtenerCarritoDeSesion()
        {
            return HttpContext.Session.Get<List<CarritoItemSesion>>("Carrito") ?? new List<CarritoItemSesion>();
        }

        private void GuardarCarritoEnSesion(List<CarritoItemSesion> items)
        {
            HttpContext.Session.Set("Carrito", items);
        }

        private List<ItemCarrito> ArmarCarritoDesdeSesion()
        {
            List<CarritoItemSesion> itemsSesion = ObtenerCarritoDeSesion();
            List<ItemCarrito> items = new List<ItemCarrito>();

            foreach (CarritoItemSesion itemSesion in itemsSesion)
            {
                Producto producto = gestorProductos.ObtenerPorId(itemSesion.ProductoId);
                if (producto != null)
                {
                    items.Add(new ItemCarrito(producto, itemSesion.Cantidad));
                }
            }

            return items;
        }
    }
}
