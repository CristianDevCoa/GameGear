using System;
using System.Collections.Generic;
using System.Linq;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services
{
    public class GestorCalificaciones : IGestorCalificaciones
    {
        private List<Calificacion> calificaciones = new List<Calificacion>();
        private int siguienteId = 1;

        public string Calificar(Usuario usuario, int productoId, int puntaje, string comentario)
        {
            string error = ReglasCalificacion.Validar(puntaje, comentario);
            if (error != null)
            {
                return error;
            }

            string texto = (comentario ?? "").Trim();

            Calificacion existente = calificaciones.FirstOrDefault(c =>
                c.ProductoId == productoId && c.UsuarioId == usuario.Id);

            if (existente != null)
            {
                existente.Puntaje = puntaje;
                existente.Comentario = texto;
                existente.Fecha = DateTime.Now;
                return "Tu calificación fue actualizada.";
            }

            calificaciones.Add(new Calificacion(siguienteId, productoId, usuario.Id, usuario.Nombre, puntaje, texto, DateTime.Now));
            siguienteId++;

            return "¡Gracias por calificar este producto!";
        }

        public List<Calificacion> ObtenerPorProducto(int productoId)
        {
            return calificaciones
                .Where(c => c.ProductoId == productoId)
                .OrderByDescending(c => c.Fecha)
                .Take(20)
                .ToList();
        }

        public Calificacion ObtenerDeUsuario(int usuarioId, int productoId)
        {
            return calificaciones.FirstOrDefault(c => c.ProductoId == productoId && c.UsuarioId == usuarioId);
        }

        public ResumenCalificacion ObtenerResumen(int productoId)
        {
            Dictionary<int, ResumenCalificacion> todos = ObtenerResumenes();
            return todos.ContainsKey(productoId) ? todos[productoId] : new ResumenCalificacion(0, 0);
        }

        public Dictionary<int, ResumenCalificacion> ObtenerResumenes()
        {
            return calificaciones
                .GroupBy(c => c.ProductoId)
                .ToDictionary(g => g.Key, g => new ResumenCalificacion(g.Average(c => c.Puntaje), g.Count()));
        }
    }
}
