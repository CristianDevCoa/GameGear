using System;

namespace GameGear.Core
{
    // La calificación (1 a 5 estrellas) y el comentario que un cliente
    // le deja a un producto. Cada cliente tiene como máximo UNA por producto.
    public class Calificacion
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int UsuarioId { get; set; }
        public string NombreUsuario { get; set; }
        public int Puntaje { get; set; }
        public string Comentario { get; set; }
        public DateTime Fecha { get; set; }

        public Calificacion(int id, int productoId, int usuarioId, string nombreUsuario,
                            int puntaje, string comentario, DateTime fecha)
        {
            Id = id;
            ProductoId = productoId;
            UsuarioId = usuarioId;
            NombreUsuario = nombreUsuario;
            Puntaje = puntaje;
            Comentario = comentario;
            Fecha = fecha;
        }
    }
}
