namespace GameGear.Core
{
    // Promedio de estrellas y cantidad de calificaciones de un producto.
    public class ResumenCalificacion
    {
        public double Promedio { get; set; }
        public int Total { get; set; }

        public ResumenCalificacion(double promedio, int total)
        {
            Promedio = promedio;
            Total = total;
        }
    }
}
