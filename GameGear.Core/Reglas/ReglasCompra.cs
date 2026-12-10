using System;

namespace GameGear.Core.Reglas
{
    // Reglas de la compra, compartidas por todas las implementaciones de
    // IGestorPedidos. Aquí viven la partición de equivalencia / valores límite
    // de la cantidad y las condiciones de la tabla de decisión.
    public static class ReglasCompra
    {
        public const int CantidadMinima = 1;
        public const int CantidadMaxima = 10;
        public const decimal DescuentoPrimeraCompra = 25m;   // S/ 25 en la primera compra

        // El descuento nunca supera el subtotal (el total no puede quedar negativo)
        public static decimal CalcularDescuentoPrimeraCompra(decimal subtotal, bool esPrimeraCompra)
        {
            if (!esPrimeraCompra || subtotal <= 0)
            {
                return 0;
            }

            return Math.Min(DescuentoPrimeraCompra, subtotal);
        }

        public static string ValidarCantidad(int cantidad)
        {
            if (cantidad <= 0)
            {
                return "Error: la cantidad debe ser mayor a 0.";
            }

            if (cantidad > CantidadMaxima)
            {
                return "Error: stock máximo por pedido excedido (límite: 10 unidades).";
            }

            return null; // null = cantidad válida
        }

        // Tabla de decisión: usuario logueado -> carrito -> cantidad/stock -> medio de pago.
        // Devuelve el mensaje de error, o null si la compra puede continuar.
        public static string ValidarCompra(Usuario usuario, Carrito carrito, MedioPago medioPago)
        {
            // Condición 1: usuario logueado
            if (usuario == null)
            {
                return "Error: sesión requerida, redirigiendo al login.";
            }

            if (carrito == null || carrito.Items.Count == 0)
            {
                return "Error: el carrito está vacío.";
            }

            foreach (ItemCarrito item in carrito.Items)
            {
                string errorCantidad = ValidarCantidad(item.Cantidad);
                if (errorCantidad != null)
                {
                    return errorCantidad;
                }

                if (!item.Producto.Activo)
                {
                    return $"Error: el producto '{item.Producto.Nombre}' ya no está disponible.";
                }

                // Condición 2: stock disponible
                if (item.Producto.Stock < item.Cantidad)
                {
                    return $"Error: stock insuficiente para '{item.Producto.Nombre}'.";
                }
            }

            // Condición 3: medio de pago válido
            if (medioPago == MedioPago.Ninguno)
            {
                return "Error: medio de pago inválido, el pedido no se procesa.";
            }

            return null;
        }
    }
}
