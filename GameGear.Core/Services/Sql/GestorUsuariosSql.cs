using System;
using Microsoft.Data.SqlClient;

using GameGear.Core.Data;
using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;
using GameGear.Core.Seguridad;

namespace GameGear.Core.Services.Sql
{
    // Misma interfaz que GestorUsuarios (memoria), pero guardando en SQL Server.
    // Todas las consultas usan PARÁMETROS (@email, @id...) y nunca se arma el
    // SQL concatenando texto del usuario: así se evita la inyección SQL.
    public class GestorUsuariosSql : IGestorUsuarios
    {
        private const string Columnas =
            "Id, Nombre, Email, PasswordHash, Rol, Apellidos, Dni, Telefono, FechaNacimiento, Direccion, Ciudad";

        private readonly ConexionBD conexion;

        public GestorUsuariosSql(ConexionBD conexion)
        {
            this.conexion = conexion;
        }

        public string IniciarSesion(string email, string password, out Usuario usuarioLogueado)
        {
            usuarioLogueado = null;

            string errorCampos = ReglasUsuario.ValidarCamposLogin(email, password);
            if (errorCampos != null)
            {
                return errorCampos;
            }

            Usuario usuario = BuscarPorEmail(email.Trim());

            if (usuario == null)
            {
                return "Error: no existe una cuenta con ese correo.";
            }

            // En Usuario.Password viene el HASH guardado en la base de datos
            if (!HashContrasena.Verificar(password, usuario.Password))
            {
                return "Error: contraseña incorrecta.";
            }

            usuarioLogueado = usuario;
            return $"Bienvenido, {usuario.Nombre}. Sesión iniciada como {usuario.Rol}.";
        }

        public string Registrar(string nombre, string email, string password, string confirmarPassword)
        {
            string errorValidacion = ReglasUsuario.ValidarRegistro(nombre, email, password, confirmarPassword);
            if (errorValidacion != null)
            {
                return errorValidacion;
            }

            if (BuscarPorEmail(email.Trim()) != null)
            {
                return "Error: ya existe una cuenta con ese correo.";
            }

            string hash = HashContrasena.Crear(password);

            try
            {
                using (SqlConnection con = conexion.Crear())
                {
                    con.Open();
                    string sql = "INSERT INTO Usuarios (Nombre, Email, PasswordHash, Rol) VALUES (@nombre, @email, @hash, @rol)";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre.Trim());
                        cmd.Parameters.AddWithValue("@email", email.Trim());
                        cmd.Parameters.AddWithValue("@hash", hash);
                        cmd.Parameters.AddWithValue("@rol", RolUsuario.Cliente.ToString());
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Dos personas registrando el mismo correo a la vez: la restricción
                // UNIQUE de la base de datos es la última barrera.
                return "Error: ya existe una cuenta con ese correo.";
            }

            return "Cuenta creada correctamente. Ya puede iniciar sesión.";
        }

        public Usuario ObtenerPorId(int id)
        {
            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = $"SELECT {Columnas} FROM Usuarios WHERE Id = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    return LeerUsuario(cmd);
                }
            }
        }

        public string ActualizarPerfil(Usuario datos)
        {
            string error = ReglasPerfil.ValidarDatos(datos.Nombre, datos.Apellidos, datos.Email, datos.Dni,
                datos.Telefono, datos.FechaNacimiento, datos.Direccion, datos.Ciudad);
            if (error != null)
            {
                return error;
            }

            string email = datos.Email.Trim();
            string dni = (datos.Dni ?? "").Trim();

            try
            {
                using (SqlConnection con = conexion.Crear())
                {
                    con.Open();

                    if (ExisteOtroConValor(con, "Email", email, datos.Id))
                    {
                        return "Error: ese correo ya pertenece a otra cuenta.";
                    }

                    if (dni != "" && ExisteOtroConValor(con, "Dni", dni, datos.Id))
                    {
                        return "Error: ese DNI ya está registrado en otra cuenta.";
                    }

                    string sql =
                        "UPDATE Usuarios SET Nombre = @nombre, Apellidos = @apellidos, Email = @email, Dni = @dni, " +
                        "Telefono = @telefono, FechaNacimiento = @fechaNacimiento, Direccion = @direccion, Ciudad = @ciudad " +
                        "WHERE Id = @id";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", datos.Nombre.Trim());
                        cmd.Parameters.AddWithValue("@apellidos", (datos.Apellidos ?? "").Trim());
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@dni", dni);
                        cmd.Parameters.AddWithValue("@telefono", (datos.Telefono ?? "").Trim());
                        cmd.Parameters.AddWithValue("@fechaNacimiento",
                            datos.FechaNacimiento.HasValue ? (object)datos.FechaNacimiento.Value.Date : DBNull.Value);
                        cmd.Parameters.AddWithValue("@direccion", (datos.Direccion ?? "").Trim());
                        cmd.Parameters.AddWithValue("@ciudad", (datos.Ciudad ?? "").Trim());
                        cmd.Parameters.AddWithValue("@id", datos.Id);

                        if (cmd.ExecuteNonQuery() == 0)
                        {
                            return "Error: el usuario no existe.";
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Las restricciones UNIQUE de la base son la última barrera ante envíos simultáneos
                return "Error: el correo o el DNI ya está registrado en otra cuenta.";
            }

            return "Tus datos se actualizaron correctamente.";
        }

        public string CambiarPassword(int usuarioId, string passwordActual, string passwordNueva, string confirmarPassword)
        {
            string error = ReglasPerfil.ValidarCambioPassword(passwordActual, passwordNueva, confirmarPassword);
            if (error != null)
            {
                return error;
            }

            Usuario usuario = ObtenerPorId(usuarioId);
            if (usuario == null)
            {
                return "Error: el usuario no existe.";
            }

            if (!HashContrasena.Verificar(passwordActual, usuario.Password))
            {
                return "Error: la contraseña actual es incorrecta.";
            }

            using (SqlConnection con = conexion.Crear())
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand("UPDATE Usuarios SET PasswordHash = @hash WHERE Id = @id", con))
                {
                    cmd.Parameters.AddWithValue("@hash", HashContrasena.Crear(passwordNueva));
                    cmd.Parameters.AddWithValue("@id", usuarioId);
                    cmd.ExecuteNonQuery();
                }
            }

            return "Tu contraseña se cambió correctamente.";
        }

        // 'columna' es texto fijo escrito en este archivo ("Email" o "Dni"), nunca viene del usuario
        private bool ExisteOtroConValor(SqlConnection con, string columna, string valor, int idExcluido)
        {
            string sql = $"SELECT COUNT(*) FROM Usuarios WHERE {columna} = @valor AND Id <> @id";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@valor", valor);
                cmd.Parameters.AddWithValue("@id", idExcluido);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        private Usuario BuscarPorEmail(string email)
        {
            using (SqlConnection con = conexion.Crear())
            {
                con.Open();
                string sql = $"SELECT {Columnas} FROM Usuarios WHERE Email = @email";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@email", email);
                    return LeerUsuario(cmd);
                }
            }
        }

        private Usuario LeerUsuario(SqlCommand cmd)
        {
            using (SqlDataReader lector = cmd.ExecuteReader())
            {
                if (!lector.Read())
                {
                    return null;
                }

                Usuario usuario = new Usuario(
                    lector.GetInt32(0),
                    lector.GetString(1),
                    lector.GetString(2),
                    lector.GetString(3),
                    Enum.TryParse(lector.GetString(4), out RolUsuario rol) ? rol : RolUsuario.Cliente);

                usuario.Apellidos = lector.GetString(5);
                usuario.Dni = lector.GetString(6);
                usuario.Telefono = lector.GetString(7);
                usuario.FechaNacimiento = lector.IsDBNull(8) ? (DateTime?)null : lector.GetDateTime(8);
                usuario.Direccion = lector.GetString(9);
                usuario.Ciudad = lector.GetString(10);

                return usuario;
            }
        }
    }
}
