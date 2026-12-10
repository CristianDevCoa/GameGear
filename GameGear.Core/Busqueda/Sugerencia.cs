namespace GameGear.Core.Busqueda
{
    // Una recomendación de la barra de búsqueda: puede ser un producto,
    // una categoría o una marca.
    public class Sugerencia
    {
        public string Texto { get; set; }
        public string Detalle { get; set; }
        public string Tipo { get; set; }       // "Producto", "Categoria" o "Marca"
        public int ProductoId { get; set; }    // solo para Tipo = "Producto"
        public string Valor { get; set; }      // categoría o marca, para Tipo = "Categoria" / "Marca"
    }
}
