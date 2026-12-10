using System;
using System.Collections.Generic;
using System.Linq;

using GameGear.Core.Interfaces;
using GameGear.Core.Reglas;

namespace GameGear.Core.Services
{
    public class GestorUsuarios : IGestorUsuarios
    {
        private List<Usuario> usuarios;

        public GestorUsuarios()
        {
            // Datos en memoria de prueba (mientras no se conecta la base de datos)
            usuarios = new List<Usuario>
            {
                new Usuario(1, "Alberth", "alberth@gamegear.com", "123456", RolUsuario.Administrador),
                new Usuario(2, "Cliente Prueba", "cliente@gamegear.com", "abcdef", RolUsuario.Cliente)
            };
        }

        // Login: recibe credenciales, retorna un mensaje y entrega el usuario logueado por parámetro de salida
        public string IniciarSesion(string email, string password, out Usuario usuarioLogueado)
        {
            usuarioLogueado = null;

            string errorCampos = ReglasUsuario.ValidarCamposLogin(email, password);
            if (errorCampos != null)
            {
                return errorCampos;
            }

            Usuario usuario = usuarios.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));

            if (usuario == null)
            {
                return "Error: no existe una cuenta con ese correo.";
            }

            if (usuario.Password != password)
            {
                return "Error: contraseña incorrecta.";
            }

            usuarioLogueado = usuario;
            return $"Bienvenido, {usuario.Nombre}. Sesión iniciada como {usuario.Rol}.";
        }

        public Usuario ObtenerPorId(int id)
        {
            return usuarios.FirstOrDefault(u => u.Id == id);
        }

        // Registro de un nuevo cliente. Cada validación corta el flujo con su mensaje de error.
        public string Registrar(string nombre, string email, string password, string confirmarPassword)
        {
            string errorValidacion = ReglasUsuario.ValidarRegistro(nombre, email, password, confirmarPassword);
            if (errorValidacion != null)
            {
                return errorValidacion;
            }

            bool correoYaExiste = usuarios.Any(u =>
                u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase));

            if (correoYaExiste)
            {
                return "Error: ya existe una cuenta con ese correo.";
            }

            int nuevoId = usuarios.Max(u => u.Id) + 1;
            usuarios.Add(new Usuario(nuevoId, nombre.Trim(), email.Trim(), password, RolUsuario.Cliente));

            return "Cuenta creada correctamente. Ya puede iniciar sesión.";
        }

        public string ActualizarPerfil(Usuario datos)
        {
            Usuario existente = ObtenerPorId(datos.Id);
            if (existente == null)
            {
                return "Error: el usuario no existe.";
            }

            string error = ReglasPerfil.ValidarDatos(datos.Nombre, datos.Apellidos, datos.Email, datos.Dni,
                datos.Telefono, datos.FechaNacimiento, datos.Direccion, datos.Ciudad);
            if (error != null)
            {
                return error;
            }

            string email = datos.Email.Trim();
            string dni = (datos.Dni ?? "").Trim();

            if (usuarios.Any(u => u.Id != datos.Id && u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                return "Error: ese correo ya pertenece a otra cuenta.";
            }

            if (dni != "" && usuarios.Any(u => u.Id != datos.Id && u.Dni == dni))
            {
                return "Error: ese DNI ya está registrado en otra cuenta.";
            }

            existente.Nombre = datos.Nombre.Trim();
            existente.Apellidos = (datos.Apellidos ?? "").Trim();
            existente.Email = email;
            existente.Dni = dni;
            existente.Telefono = (datos.Telefono ?? "").Trim();
            existente.FechaNacimiento = datos.FechaNacimiento?.Date;
            existente.Direccion = (datos.Direccion ?? "").Trim();
            existente.Ciudad = (datos.Ciudad ?? "").Trim();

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

            if (usuario.Password != passwordActual)
            {
                return "Error: la contraseña actual es incorrecta.";
            }

            usuario.Password = passwordNueva;
            return "Tu contraseña se cambió correctamente.";
        }
    }
}
