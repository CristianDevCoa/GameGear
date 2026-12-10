namespace GameGear.Web.Models
{
    // Representa una línea del carrito guardada en la sesión del navegador:
    // solo el id del producto y la cantidad (el producto completo se busca
    // en GestorProductos cuando se necesita).
    public class CarritoItemSesion
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
    }
}
