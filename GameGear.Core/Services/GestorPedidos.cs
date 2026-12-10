using System.Collections.Generic;
using System.Linq;

using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services
{
    public class GestorPedidos : IGestorPedidos
    {
        private List<Pedido> pedidos;
        private int siguienteId;

        public GestorPedidos()
        {
            pedidos = new List<Pedido>();
            siguienteId = 1;
        }

        // Partición de equivalencia + valores límite sobre la cantidad (Preguntas 6 y 7)
        public string ValidarCantidad(int cantidad)
        {
            return ReglasCompra.ValidarCantidad(cantidad);
        }

        // Tabla de decisión (Pregunta 8): usuario logueado, stock disponible, medio de pago válido
        public string ProcesarCompra(Usuario usuario, Carrito carrito, MedioPago medioPago, TipoEntrega tipoEntrega, out Pedido pedidoGenerado)
        {
            pedidoGenerado = null;

            string error = ReglasCompra.ValidarCompra(usuario, carrito, medioPago);
            if (error != null)
            {
                return error;
            }

            // Todas las condiciones se cumplieron: se confirma la compra
            bool primeraCompra = EsPrimeraCompra(usuario.Id);

            foreach (ItemCarrito item in carrito.Items)
            {
                item.Producto.Stock -= item.Cantidad;
            }

            Pedido nuevoPedido = new Pedido(siguienteId, usuario, carrito.Items, medioPago, tipoEntrega);

            // Descuento de bienvenida: S/ 25 en la primera compra (sin pasar del subtotal)
            nuevoPedido.Descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(nuevoPedido.Total, primeraCompra);
            nuevoPedido.Total = nuevoPedido.Total - nuevoPedido.Descuento;

            siguienteId++;
            pedidos.Add(nuevoPedido);
            pedidoGenerado = nuevoPedido;

            return $"Compra confirmada: se generó el pedido #{nuevoPedido.Id}.";
        }

        public List<Pedido> ObtenerHistorial(int usuarioId)
        {
            return pedidos.Where(p => p.Usuario.Id == usuarioId).OrderByDescending(p => p.Fecha).ToList();
        }

        public bool EsPrimeraCompra(int usuarioId)
        {
            return !pedidos.Any(p => p.Usuario.Id == usuarioId);
        }
    }
}
