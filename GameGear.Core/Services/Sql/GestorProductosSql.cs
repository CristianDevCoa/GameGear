using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Data.SqlClient;

using GameGear.Core.Data;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services.Sql
{
    public class GestorProductosSql : IGestorProductos
    {
        private const string Columnas =
            "Id, Nombre, Categoria, Precio, Stock, Marca, Descripcion, ImagenUrl, StockMinimo, Activo";

        private readonly ConexionBD conexion;

        public GestorProductosSql(ConexionBD conexion)
        {
            this.conexion = conexion;
        }

        // ------------------------- Tienda -------------------------

        public List<Producto> ObtenerTodos()
        {
            return Listar("WHERE Activo = 1", "Id", true);
        }

        public Producto ObtenerPorId(int id)
        {
            Producto producto = null;

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = $"SELECT {Columnas} FROM Productos WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        if (lector.Read())
                        {
                            producto = LeerProducto(lector);
                        }
                    }
                }

                if (producto != null)
                {
                    CargarAtributos(con, new List<Producto> { producto }, producto.Id);
                }
            }

            return producto;
        }

        public List<string> ObtenerCategorias()
        {
            return ListarTextos("SELECT DISTINCT Categoria FROM Productos WHERE Activo = 1 ORDER BY Categoria");
        }

        public List<string> ObtenerMarcas()
        {
            return ListarTextos("SELECT DISTINCT Marca FROM Productos WHERE Activo = 1 AND Marca <> '' ORDER BY Marca");
        }

        // ------------------- Panel de administración -------------------

        public List<Producto> ObtenerTodosAdmin()
        {
            return Listar("", "Id", false);
        }

        public List<Producto> ObtenerStockBajo()
        {
            return Listar("WHERE Activo = 1 AND Stock <= StockMinimo", "Stock, Id", false);
        }

        public string Crear(Producto producto)
        {
            string error = ReglasProducto.Validar(producto.Nombre, producto.Marca, producto.Categoria,
                producto.Descripcion, producto.Precio, producto.Stock, producto.StockMinimo, producto.ImagenUrl);
            if (error != null)
            {
                return error;
            }

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    try
                    {
                        string sql =
                            "INSERT INTO Productos (Nombre, Categoria, Precio, Stock, Marca, Descripcion, ImagenUrl, StockMinimo, Activo) " +
                            "OUTPUT INSERTED.Id " +
                            "VALUES (@nombre, @categoria, @precio, @stock, @marca, @descripcion, @imagen, @stockMinimo, @activo)";

                        int nuevoId;
                        using (SqlCommand cmd = new SqlCommand(sql, con, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@nombre", Texto(producto.Nombre));
                            cmd.Parameters.AddWithValue("@categoria", Texto(producto.Categoria));
                            cmd.Parameters.Add(CrearParametroDinero("@precio", producto.Precio));
                            cmd.Parameters.AddWithValue("@stock", producto.Stock);
                            cmd.Parameters.AddWithValue("@marca", Texto(producto.Marca));
                            cmd.Parameters.AddWithValue("@descripcion", Texto(producto.Descripcion));
                            cmd.Parameters.AddWithValue("@imagen", Texto(producto.ImagenUrl));
                            cmd.Parameters.AddWithValue("@stockMinimo", producto.StockMinimo);
                            cmd.Parameters.AddWithValue("@activo", producto.Activo);

                            nuevoId = (int)cmd.ExecuteScalar();
                        }

                        GuardarAtributos(con, transaccion, nuevoId, producto.Atributos);

                        transaccion.Commit();
                        producto.Id = nuevoId;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }

            return "Producto creado correctamente.";
        }

        public string Actualizar(Producto producto)
        {
            string error = ReglasProducto.Validar(producto.Nombre, producto.Marca, producto.Categoria,
                producto.Descripcion, producto.Precio, producto.Stock, producto.StockMinimo, producto.ImagenUrl);
            if (error != null)
            {
                return error;
            }

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    try
                    {
                        // El stock NO se toca aquí: solo cambia con AjustarStock o con las
                        // compras. Así, editar la ficha mientras alguien compra no pisa el stock.
                        string sql =
                            "UPDATE Productos SET Nombre = @nombre, Categoria = @categoria, Precio = @precio, " +
                            "Marca = @marca, Descripcion = @descripcion, ImagenUrl = @imagen, " +
                            "StockMinimo = @stockMinimo, Activo = @activo WHERE Id = @id";

                        using (SqlCommand cmd = new SqlCommand(sql, con, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@nombre", Texto(producto.Nombre));
                            cmd.Parameters.AddWithValue("@categoria", Texto(producto.Categoria));
                            cmd.Parameters.Add(CrearParametroDinero("@precio", producto.Precio));
                            cmd.Parameters.AddWithValue("@marca", Texto(producto.Marca));
                            cmd.Parameters.AddWithValue("@descripcion", Texto(producto.Descripcion));
                            cmd.Parameters.AddWithValue("@imagen", Texto(producto.ImagenUrl));
                            cmd.Parameters.AddWithValue("@stockMinimo", producto.StockMinimo);
                            cmd.Parameters.AddWithValue("@activo", producto.Activo);
                            cmd.Parameters.AddWithValue("@id", producto.Id);

                            if (cmd.ExecuteNonQuery() == 0)
                            {
                                transaccion.Rollback();
                                return "Error: el producto no existe.";
                            }
                        }

                        using (SqlCommand cmd = new SqlCommand("DELETE FROM ProductoAtributos WHERE ProductoId = @id", con, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@id", producto.Id);
                            cmd.ExecuteNonQuery();
                        }

                        GuardarAtributos(con, transaccion, producto.Id, producto.Atributos);

                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }

            return "Producto actualizado correctamente.";
        }

        public string AjustarStock(int productoId, int ajuste)
        {
            string error = ReglasProducto.ValidarAjusteStock(ajuste);
            if (error != null)
            {
                return error;
            }

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                // La suma y la comprobación de "no negativo" ocurren en la propia base de
                // datos, en una sola instrucción: es seguro aunque haya ventas simultáneas.
                string sql =
                    "UPDATE Productos SET Stock = Stock + @ajuste OUTPUT INSERTED.Stock " +
                    "WHERE Id = @id AND Stock + @ajuste >= 0";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@ajuste", ajuste);
                    cmd.Parameters.AddWithValue("@id", productoId);

                    object nuevoStock = cmd.ExecuteScalar();
                    if (nuevoStock != null)
                    {
                        return $"Stock actualizado: {(int)nuevoStock} unidades disponibles.";
                    }
                }

                // No se actualizó ninguna fila: o no existe, o el stock quedaría negativo
                using (SqlCommand cmd = new SqlCommand("SELECT Stock FROM Productos WHERE Id = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", productoId);
                    object stockActual = cmd.ExecuteScalar();

                    if (stockActual == null)
                    {
                        return "Error: el producto no existe.";
                    }

                    return $"Error: el stock no puede quedar negativo (stock actual: {(int)stockActual}).";
                }
            }
        }

        // ------------------------- Auxiliares -------------------------

        // 'condicion' y 'orden' son texto fijo escrito en este archivo (nunca viene
        // del usuario), así que no hay riesgo de inyección SQL aquí.
        private List<Producto> Listar(string condicion, string orden, bool conAtributos)
        {
            List<Producto> productos = new List<Producto>();

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = $"SELECT {Columnas} FROM Productos {condicion} ORDER BY {orden}";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        productos.Add(LeerProducto(lector));
                    }
                }

                if (conAtributos)
                {
                    CargarAtributos(con, productos, 0);
                }
            }

            return productos;
        }

        private List<string> ListarTextos(string sql)
        {
            List<string> textos = new List<string>();

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        textos.Add(lector.GetString(0));
                    }
                }
            }

            return textos;
        }

        // productoIdFiltro = 0 -> atributos de todos; distinto de 0 -> solo de ese producto
        private void CargarAtributos(SqlConnection con, List<Producto> productos, int productoIdFiltro)
        {
            if (productos.Count == 0)
            {
                return;
            }

            Dictionary<int, Producto> porId = productos.ToDictionary(p => p.Id);

            string sql = "SELECT ProductoId, Nombre, Valor FROM ProductoAtributos ";
            if (productoIdFiltro != 0)
            {
                sql += "WHERE ProductoId = @id ";
            }
            sql += "ORDER BY ProductoId, Id";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (productoIdFiltro != 0)
                {
                    cmd.Parameters.AddWithValue("@id", productoIdFiltro);
                }

                using (SqlDataReader lector = cmd.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        if (porId.TryGetValue(lector.GetInt32(0), out Producto producto))
                        {
                            producto.Atributos.Add(new AtributoProducto(lector.GetString(1), lector.GetString(2)));
                        }
                    }
                }
            }
        }

        private void GuardarAtributos(SqlConnection con, SqlTransaction transaccion, int productoId, List<AtributoProducto> atributos)
        {
            if (atributos == null)
            {
                return;
            }

            foreach (AtributoProducto atributo in atributos)
            {
                string sql = "INSERT INTO ProductoAtributos (ProductoId, Nombre, Valor) VALUES (@productoId, @nombre, @valor)";

                using (SqlCommand cmd = new SqlCommand(sql, con, transaccion))
                {
                    cmd.Parameters.AddWithValue("@productoId", productoId);
                    cmd.Parameters.AddWithValue("@nombre", atributo.Nombre);
                    cmd.Parameters.AddWithValue("@valor", atributo.Valor);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private Producto LeerProducto(SqlDataReader lector)
        {
            Producto producto = new Producto(
                lector.GetInt32(0),
                lector.GetString(1),
                lector.GetString(2),
                lector.GetDecimal(3),
                lector.GetInt32(4));

            producto.Marca = lector.GetString(5);
            producto.Descripcion = lector.GetString(6);
            producto.ImagenUrl = lector.GetString(7);
            producto.StockMinimo = lector.GetInt32(8);
            producto.Activo = lector.GetBoolean(9);

            return producto;
        }

        private string Texto(string valor)
        {
            return valor == null ? "" : valor.Trim();
        }

        private SqlParameter CrearParametroDinero(string nombre, decimal valor)
        {
            SqlParameter parametro = new SqlParameter(nombre, SqlDbType.Decimal);
            parametro.Precision = 10;
            parametro.Scale = 2;
            parametro.Value = valor;
            return parametro;
        }
    }
}
