namespace GameGear.Core
{
    // Una línea de la ficha técnica de un producto: por ejemplo
    // Nombre = "Frecuencia", Valor = "3200MHz". También sirve para los
    // filtros técnicos del catálogo (socket, capacidad, RGB...).
    public class AtributoProducto
    {
        public string Nombre { get; set; }
        public string Valor { get; set; }

        public AtributoProducto(string nombre, string valor)
        {
            Nombre = nombre;
            Valor = valor;
        }
    }
}
