using System.Collections.Generic;

namespace GameGear.Core.Interfaces
{
    public interface IGestorPedidos
    {
        string ValidarCantidad(int cantidad);

        string ProcesarCompra(
            Usuario usuario,
            Carrito carrito,
            MedioPago medioPago,
            TipoEntrega tipoEntrega,
            out Pedido pedidoGenerado);

        List<Pedido> ObtenerHistorial(int usuarioId);

        // true si el usuario todavía no hizo ninguna compra (tiene el descuento de bienvenida)
        bool EsPrimeraCompra(int usuarioId);
    }
}
