using System.Globalization;
using GameGear.Core;
using GameGear.Core.Reglas;

namespace GameGear.Web.Models
{
    // Datos del formulario de producto. Todo viaja como TEXTO a propósito:
    // así el controlador convierte cada número con TryParse y puede mostrar
    // un mensaje claro si algo no es válido (en vez de que el formulario
    // falle en silencio o interprete mal "79,90" según el idioma del equipo).
    public class ProductoFormulario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Marca { get; set; }
        public string Categoria { get; set; }
        public string Precio { get; set; }
        public string Stock { get; set; } = "0";
        public string StockMinimo { get; set; } = "5";
        public string ImagenUrl { get; set; }
        public string Descripcion { get; set; }
        public string FichaTecnica { get; set; }   // una línea por atributo: "Nombre: valor"
        public bool Activo { get; set; } = true;

        public static ProductoFormulario Desde(Producto producto)
        {
            return new ProductoFormulario
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Marca = producto.Marca,
                Categoria = producto.Categoria,
                Precio = producto.Precio.ToString("0.00", CultureInfo.InvariantCulture),
                Stock = producto.Stock.ToString(CultureInfo.InvariantCulture),
                StockMinimo = producto.StockMinimo.ToString(CultureInfo.InvariantCulture),
                ImagenUrl = producto.ImagenUrl,
                Descripcion = producto.Descripcion,
                FichaTecnica = ReglasProducto.AtributosATexto(producto.Atributos),
                Activo = producto.Activo
            };
        }
    }
}
