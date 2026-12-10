using System;
using System.Collections.Generic;

namespace GameGear.Core
{
    public class Pedido
    {
        public int Id { get; set; }
        public Usuario Usuario { get; set; }
        public List<ItemCarrito> Items { get; set; }
        public decimal Descuento { get; set; }   // por ejemplo, el descuento de primera compra
        public decimal Total { get; set; }       // lo que realmente se paga: subtotal - descuento
        public MedioPago MedioPago { get; set; }
        public TipoEntrega TipoEntrega { get; set; }
        public EstadoPedido Estado { get; set; }
        public DateTime Fecha { get; set; }

        public Pedido(int id, Usuario usuario, List<ItemCarrito> items, MedioPago medioPago, TipoEntrega tipoEntrega)
        {
            Id = id;
            Usuario = usuario;
            Items = items;
            MedioPago = medioPago;
            TipoEntrega = tipoEntrega;
            Estado = EstadoPedido.Procesando;
            Fecha = DateTime.Now;
            Descuento = 0;

            decimal total = 0;
            foreach (ItemCarrito item in items)
            {
                total += item.Subtotal();
            }
            Total = total;
        }

        // Suma de las líneas, antes de aplicar el descuento
        public decimal Subtotal()
        {
            return Total + Descuento;
        }
    }
}
