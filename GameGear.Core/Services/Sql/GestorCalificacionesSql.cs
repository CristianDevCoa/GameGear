using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

using GameGear.Core.Data;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services.Sql
{
    public class GestorCalificacionesSql : IGestorCalificaciones
    {
        private const string ConsultaBase =
            "SELECT c.Id, c.ProductoId, c.UsuarioId, u.Nombre, c.Puntaje, c.Comentario, c.Fecha " +
            "FROM Calificaciones c INNER JOIN Usuarios u ON u.Id = c.UsuarioId ";

        private readonly ConexionBD conexion;

        public GestorCalificacionesSql(ConexionBD conexion)
        {
            this.conexion = conexion;
        }

        public string Calificar(Usuario usuario, int productoId, int puntaje, string comentario)
        {
            string error = ReglasCalificacion.Validar(puntaje, comentario);
            if (error != null)
            {
                return error;
            }

            string texto = (comentario ?? "").Trim();

            try
            {
                using (SqlConnection con = conexion.Crear())
                {
                    con.Open();

                    // 1) Si el cliente ya había calificado este producto, se actualiza
                    string sqlActualizar =
                        "UPDATE Calificaciones SET Puntaje = @puntaje, Comentario = @comentario, Fecha = @fecha " +
                        "WHERE ProductoId = @productoId AND UsuarioId = @usuarioId";

                    using (SqlCommand cmd = new SqlCommand(sqlActualizar, con))
                    {
                        AgregarParametros(cmd, usuario.Id, productoId, puntaje, texto);

                        if (cmd.ExecuteNonQuery() > 0)
                        {
                            return "Tu calificación fue actualizada.";
                        }
                    }

                    // 2) Si no, se crea
                    string sqlInsertar =
                        "INSERT INTO Calificaciones (ProductoId, UsuarioId, Puntaje, Comentario, Fecha) " +
                        "VALUES (@productoId, @usuarioId, @puntaje, @comentario, @fecha)";

                    using (SqlCommand cmd = new SqlCommand(sqlInsertar, con))
                    {
                        AgregarParametros(cmd, usuario.Id, productoId, puntaje, texto);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return "Error: el producto no existe.";
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Dos envíos simultáneos del mismo cliente: la restricción UNIQUE lo frena
                return "Error: ya existe una calificación tuya para este producto, intenta de nuevo.";
            }

            return "¡Gracias por calificar este producto!";
        }

        public List<Calificacion> ObtenerPorProducto(int productoId)
        {
            List<Calificacion> lista = new List<Calificacion>();

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = ConsultaBase.Replace("SELECT ", "SELECT TOP 20 ") +
                             "WHERE c.ProductoId = @productoId ORDER BY c.Fecha DESC";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@productoId", productoId);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            lista.Add(LeerCalificacion(lector));
                        }
                    }
                }
            }

            return lista;
        }

        public Calificacion ObtenerDeUsuario(int usuarioId, int productoId)
        {
            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = ConsultaBase + "WHERE c.ProductoId = @productoId AND c.UsuarioId = @usuarioId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@productoId", productoId);
                    cmd.Parameters.AddWithValue("@usuarioId", usuarioId);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        return lector.Read() ? LeerCalificacion(lector) : null;
                    }
                }
            }
        }

        public ResumenCalificacion ObtenerResumen(int productoId)
        {
            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = "SELECT AVG(CAST(Puntaje AS FLOAT)), COUNT(*) FROM Calificaciones WHERE ProductoId = @productoId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@productoId", productoId);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        lector.Read();
                        int total = lector.GetInt32(1);
                        double promedio = total == 0 ? 0 : lector.GetDouble(0);
                        return new ResumenCalificacion(promedio, total);
                    }
                }
            }
        }

        public Dictionary<int, ResumenCalificacion> ObtenerResumenes()
        {
            Dictionary<int, ResumenCalificacion> resumenes = new Dictionary<int, ResumenCalificacion>();

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = "SELECT ProductoId, AVG(CAST(Puntaje AS FLOAT)), COUNT(*) FROM Calificaciones GROUP BY ProductoId";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        resumenes[lector.GetInt32(0)] = new ResumenCalificacion(lector.GetDouble(1), lector.GetInt32(2));
                    }
                }
            }

            return resumenes;
        }

        private void AgregarParametros(SqlCommand cmd, int usuarioId, int productoId, int puntaje, string comentario)
        {
            cmd.Parameters.AddWithValue("@usuarioId", usuarioId);
            cmd.Parameters.AddWithValue("@productoId", productoId);
            cmd.Parameters.AddWithValue("@puntaje", (byte)puntaje);
            cmd.Parameters.AddWithValue("@comentario", comentario);
            cmd.Parameters.AddWithValue("@fecha", DateTime.Now);
        }

        private Calificacion LeerCalificacion(SqlDataReader lector)
        {
            return new Calificacion(
                lector.GetInt32(0),
                lector.GetInt32(1),
                lector.GetInt32(2),
                lector.GetString(3),
                lector.GetByte(4),
                lector.GetString(5),
                lector.GetDateTime(6));
        }
    }
}
