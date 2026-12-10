using GameGear.Core;
using GameGear.Core.Services;
using Xunit;

namespace GameGear.Tests
{
    public class GestorPedidosTests
    {
        [Fact]
        public void ProcesarCompra_ConDatosValidos_DevuelveCompraConfirmada()
        {
            // Arrange
            GestorPedidos gestor = new GestorPedidos();
            Usuario usuario = new Usuario(1, "Cliente Prueba", "cliente@gamegear.com", "123456", RolUsuario.Cliente);
            Producto producto = new Producto(1, "Mouse Gamer RGB", "Perifericos", 79.90m, 10);
            Carrito carrito = new Carrito(usuario);
            carrito.Items.Add(new ItemCarrito(producto, 2));

            // Act
            string resultado = gestor.ProcesarCompra(usuario, carrito, MedioPago.Tarjeta, TipoEntrega.RecojoEnTienda, out Pedido pedidoGenerado);

            // Assert
            Assert.Equal($"Compra confirmada: se generó el pedido #{pedidoGenerado.Id}.", resultado);
        }
    }
}
