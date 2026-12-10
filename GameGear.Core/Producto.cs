using System.Collections.Generic;

namespace GameGear.Core
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        // Datos de la ficha del producto
        public string Marca { get; set; } = "";
        public string Descripcion { get; set; } = "";
        public string ImagenUrl { get; set; } = "";
        public List<AtributoProducto> Atributos { get; set; } = new List<AtributoProducto>();

        // Control de inventario
        public int StockMinimo { get; set; } = 5;   // por debajo de esto se genera alerta de reposición
        public bool Activo { get; set; } = true;    // false = oculto en la tienda (no se borra: puede tener pedidos)

        public Producto(int id, string nombre, string categoria, decimal precio, int stock)
        {
            Id = id;
            Nombre = nombre;
            Categoria = categoria;
            Precio = precio;
            Stock = stock;
        }

        public bool TieneStockBajo()
        {
            return Stock <= StockMinimo;
        }
    }
}
