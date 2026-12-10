using System.Collections.Generic;

namespace GameGear.Core.Interfaces
{
    public interface IGestorCalificaciones
    {
        // Crea la calificación del usuario para ese producto, o la actualiza si ya existía
        string Calificar(Usuario usuario, int productoId, int puntaje, string comentario);

        List<Calificacion> ObtenerPorProducto(int productoId);              // las más recientes primero
        Calificacion ObtenerDeUsuario(int usuarioId, int productoId);       // null si no calificó
        ResumenCalificacion ObtenerResumen(int productoId);                 // Total = 0 si no tiene
        Dictionary<int, ResumenCalificacion> ObtenerResumenes();            // por Id de producto
    }
}
