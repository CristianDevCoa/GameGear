using System.Collections.Generic;
using System.Linq;

namespace GameGear.Core
{
    public class Carrito
    {
        public Usuario Usuario { get; set; }
        public List<ItemCarrito> Items { get; set; }

        public Carrito(Usuario usuario)
        {
            Usuario = usuario;
            Items = new List<ItemCarrito>();
        }

        public decimal Total()
        {
            return Items.Sum(i => i.Subtotal());
        }
    }
}
