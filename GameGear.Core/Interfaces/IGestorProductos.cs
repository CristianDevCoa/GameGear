using System.Collections.Generic;

namespace GameGear.Core.Interfaces
{
    public interface IGestorProductos
    {
        // --- Tienda (público) ---
        List<Producto> ObtenerTodos();          // solo productos activos
        Producto ObtenerPorId(int id);          // cualquier producto (carrito, historial, panel)
        List<string> ObtenerCategorias();
        List<string> ObtenerMarcas();

        // --- Panel de administración ---
        List<Producto> ObtenerTodosAdmin();     // incluye los desactivados
        List<Producto> ObtenerStockBajo();      // activos con Stock <= StockMinimo
        string Crear(Producto producto);        // devuelve un mensaje; asigna producto.Id
        string Actualizar(Producto producto);   // no modifica el stock
        string AjustarStock(int productoId, int ajuste);  // + repone, - descuenta
    }
}
