using Microsoft.Data.SqlClient;

namespace GameGear.Core.Data
{
    // Fábrica de conexiones a SQL Server. Guarda la cadena de conexión (que
    // viene de appsettings.json) y entrega una conexión nueva cada vez que
    // un servicio la pide. Cada consulta abre, usa y cierra su conexión.
    public class ConexionBD
    {
        private readonly string cadenaConexion;

        public ConexionBD(string cadenaConexion)
        {
            this.cadenaConexion = cadenaConexion;
        }

        public SqlConnection Crear()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
