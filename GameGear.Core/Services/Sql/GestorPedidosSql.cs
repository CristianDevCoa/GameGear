using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

using GameGear.Core.Data;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services.Sql
{
    public class GestorPedidosSql : IGestorPedidos
    {
        private readonly ConexionBD conexion;

        public GestorPedidosSql(ConexionBD conexion)
        {
            this.conexion = conexion;
        }

        public string ValidarCantidad(int cantidad)
        {
            return ReglasCompra.ValidarCantidad(cantidad);
        }

        public string ProcesarCompra(Usuario usuario, Carrito carrito, MedioPago medioPago, TipoEntrega tipoEntrega, out Pedido pedidoGenerado)
        {
            pedidoGenerado = null;

            // Mismas reglas que la versión en memoria (tabla de decisión)
            string error = ReglasCompra.ValidarCompra(usuario, carrito, medioPago);
            if (error != null)
            {
                return error;
            }

            Pedido pedido = new Pedido(0, usuario, carrito.Items, medioPago, tipoEntrega);

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                // Todo o nada: si algo falla a la mitad, no se descuenta stock
                // ni queda un pedido a medias.
                using (SqlTransaction transaccion = con.BeginTransaction())
                {
                    try
                    {
                        // 1) Descontar stock. La condición "Stock >= @cantidad" se evalúa
                        //    DENTRO de la base de datos, en el mismo instante del UPDATE:
                        //    si dos personas compran la última unidad a la vez, solo una gana.
                        foreach (ItemCarrito item in carrito.Items)
                        {
                            string sqlStock = "UPDATE Productos SET Stock = Stock - @cantidad WHERE Id = @id AND Stock >= @cantidad";

                            using (SqlCommand cmd = new SqlCommand(sqlStock, con, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.Parameters.AddWithValue("@id", item.Producto.Id);

                                if (cmd.ExecuteNonQuery() == 0)
                                {
                                    transaccion.Rollback();
                                    return $"Error: stock insuficiente para '{item.Producto.Nombre}'.";
                                }
                            }
                        }

                        // 2) Descuento de bienvenida (S/ 25 en la primera compra). Se consulta dentro de la
                        //    transacción y con bloqueo, para que dos compras simultáneas del mismo
                        //    cliente no reciban el descuento las dos.
                        bool primeraCompra;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT COUNT(*) FROM Pedidos WITH (UPDLOCK, HOLDLOCK) WHERE UsuarioId = @usuarioId", con, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@usuarioId", usuario.Id);
                            primeraCompra = (int)cmd.ExecuteScalar() == 0;
                        }

                        pedido.Descuento = ReglasCompra.CalcularDescuentoPrimeraCompra(pedido.Total, primeraCompra);
                        pedido.Total = pedido.Total - pedido.Descuento;

                        // 3) Registrar el pedido y recuperar su Id
                        string sqlPedido =
                            "INSERT INTO Pedidos (UsuarioId, Fecha, Total, Descuento, MedioPago, TipoEntrega, Estado) " +
                            "OUTPUT INSERTED.Id " +
                            "VALUES (@usuarioId, @fecha, @total, @descuento, @medioPago, @tipoEntrega, @estado)";

                        int nuevoId;
                        using (SqlCommand cmd = new SqlCommand(sqlPedido, con, transaccion))
                        {
                            cmd.Parameters.AddWithValue("@usuarioId", usuario.Id);
                            cmd.Parameters.AddWithValue("@fecha", pedido.Fecha);
                            cmd.Parameters.Add(CrearParametroDinero("@total", pedido.Total));
                            cmd.Parameters.Add(CrearParametroDinero("@descuento", pedido.Descuento));
                            cmd.Parameters.AddWithValue("@medioPago", medioPago.ToString());
                            cmd.Parameters.AddWithValue("@tipoEntrega", tipoEntrega.ToString());
                            cmd.Parameters.AddWithValue("@estado", pedido.Estado.ToString());

                            nuevoId = (int)cmd.ExecuteScalar();
                        }

                        // 4) Registrar cada línea del pedido con el precio de ese momento
                        foreach (ItemCarrito item in carrito.Items)
                        {
                            string sqlDetalle =
                                "INSERT INTO DetallePedido (PedidoId, ProductoId, Cantidad, PrecioUnitario) " +
                                "VALUES (@pedidoId, @productoId, @cantidad, @precio)";

                            using (SqlCommand cmd = new SqlCommand(sqlDetalle, con, transaccion))
                            {
                                cmd.Parameters.AddWithValue("@pedidoId", nuevoId);
                                cmd.Parameters.AddWithValue("@productoId", item.Producto.Id);
                                cmd.Parameters.AddWithValue("@cantidad", item.Cantidad);
                                cmd.Parameters.Add(CrearParametroDinero("@precio", item.Producto.Precio));
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaccion.Commit();
                        pedido.Id = nuevoId;
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }

            pedidoGenerado = pedido;
            return $"Compra confirmada: se generó el pedido #{pedido.Id}.";
        }

        public List<Pedido> ObtenerHistorial(int usuarioId)
        {
            List<Pedido> pedidos = new List<Pedido>();
            Dictionary<int, Pedido> porId = new Dictionary<int, Pedido>();

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                // 1) Los pedidos del usuario (más recientes primero)
                string sqlPedidos =
                    "SELECT p.Id, p.Fecha, p.Total, p.MedioPago, p.TipoEntrega, p.Estado, " +
                    "       u.Id, u.Nombre, u.Email, u.PasswordHash, u.Rol, p.Descuento " +
                    "FROM Pedidos p INNER JOIN Usuarios u ON u.Id = p.UsuarioId " +
                    "WHERE p.UsuarioId = @usuarioId " +
                    "ORDER BY p.Fecha DESC";

                using (SqlCommand cmd = new SqlCommand(sqlPedidos, con))
                {
                    cmd.Parameters.AddWithValue("@usuarioId", usuarioId);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            Usuario usuario = new Usuario(
                                lector.GetInt32(6),
                                lector.GetString(7),
                                lector.GetString(8),
                                lector.GetString(9),
                                Enum.TryParse(lector.GetString(10), out RolUsuario rol) ? rol : RolUsuario.Cliente);

                            Pedido pedido = new Pedido(
                                lector.GetInt32(0),
                                usuario,
                                new List<ItemCarrito>(),
                                Enum.Parse<MedioPago>(lector.GetString(3)),
                                Enum.Parse<TipoEntrega>(lector.GetString(4)));

                            pedido.Fecha = lector.GetDateTime(1);
                            pedido.Total = lector.GetDecimal(2);
                            pedido.Descuento = lector.GetDecimal(11);
                            pedido.Estado = Enum.Parse<EstadoPedido>(lector.GetString(5));

                            pedidos.Add(pedido);
                            porId[pedido.Id] = pedido;
                        }
                    }
                }

                // 2) Las líneas de todos esos pedidos, en una sola consulta
                string sqlDetalle =
                    "SELECT d.PedidoId, d.ProductoId, d.Cantidad, d.PrecioUnitario, pr.Nombre, pr.Categoria, pr.Stock " +
                    "FROM DetallePedido d INNER JOIN Productos pr ON pr.Id = d.ProductoId " +
                    "WHERE d.PedidoId IN (SELECT Id FROM Pedidos WHERE UsuarioId = @usuarioId)";

                using (SqlCommand cmd = new SqlCommand(sqlDetalle, con))
                {
                    cmd.Parameters.AddWithValue("@usuarioId", usuarioId);

                    using (SqlDataReader lector = cmd.ExecuteReader())
                    {
                        while (lector.Read())
                        {
                            // El producto se arma con el precio HISTÓRICO (el de la compra)
                            Producto producto = new Producto(
                                lector.GetInt32(1),
                                lector.GetString(4),
                                lector.GetString(5),
                                lector.GetDecimal(3),
                                lector.GetInt32(6));

                            porId[lector.GetInt32(0)].Items.Add(new ItemCarrito(producto, lector.GetInt32(2)));
                        }
                    }
                }
            }

            return pedidos;
        }

        public bool EsPrimeraCompra(int usuarioId)
        {
            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Pedidos WHERE UsuarioId = @usuarioId", con))
                {
                    cmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                    return (int)cmd.ExecuteScalar() == 0;
                }
            }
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
