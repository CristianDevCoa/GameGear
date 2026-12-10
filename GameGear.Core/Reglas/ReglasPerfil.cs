using System;
using System.Text.RegularExpressions;

namespace GameGear.Core.Reglas
{
    // Restricciones habituales de un formulario de perfil en una tienda en línea.
    public static class ReglasPerfil
    {
        public const int EdadMinima = 18;
        private const int EdadMaxima = 120;

        // Letras (con tildes y ñ), espacios, apóstrofo, guion y punto. Sin números ni símbolos raros.
        private static readonly Regex PatronNombre = new Regex(@"^\p{L}[\p{L} '\.\-]*$");
        private static readonly Regex PatronDni = new Regex(@"^\d{8}$");
        private static readonly Regex PatronTelefono = new Regex(@"^9\d{8}$");   // celular de Perú: 9 dígitos, empieza con 9

        public static string ValidarDatos(string nombre, string apellidos, string email, string dni,
                                          string telefono, DateTime? fechaNacimiento, string direccion, string ciudad)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                return "Error: el nombre es obligatorio.";
            }

            string nombreLimpio = nombre.Trim();
            if (nombreLimpio.Length < 2 || nombreLimpio.Length > 100 || !PatronNombre.IsMatch(nombreLimpio))
            {
                return "Error: el nombre debe tener entre 2 y 100 letras (sin números ni símbolos).";
            }

            if (!string.IsNullOrWhiteSpace(apellidos))
            {
                string apellidosLimpios = apellidos.Trim();
                if (apellidosLimpios.Length > 100 || !PatronNombre.IsMatch(apellidosLimpios))
                {
                    return "Error: los apellidos deben tener hasta 100 letras (sin números ni símbolos).";
                }
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                return "Error: el correo es obligatorio.";
            }

            if (email.Trim().Length > 150 || !ReglasUsuario.EmailTieneFormatoValido(email))
            {
                return "Error: el correo no tiene un formato válido.";
            }

            if (!string.IsNullOrWhiteSpace(dni) && !PatronDni.IsMatch(dni.Trim()))
            {
                return "Error: el DNI debe tener exactamente 8 dígitos.";
            }

            if (!string.IsNullOrWhiteSpace(telefono) && !PatronTelefono.IsMatch(telefono.Trim()))
            {
                return "Error: el teléfono debe tener 9 dígitos y empezar con 9.";
            }

            if (fechaNacimiento.HasValue)
            {
                DateTime hoy = DateTime.Today;
                DateTime fecha = fechaNacimiento.Value.Date;

                if (fecha > hoy)
                {
                    return "Error: la fecha de nacimiento no puede ser futura.";
                }

                int edad = hoy.Year - fecha.Year;
                if (fecha > hoy.AddYears(-edad))
                {
                    edad--;
                }

                if (edad < EdadMinima)
                {
                    return $"Error: debes ser mayor de {EdadMinima} años.";
                }

                if (edad > EdadMaxima)
                {
                    return "Error: la fecha de nacimiento no es válida.";
                }
            }

            if (direccion != null && direccion.Trim().Length > 200)
            {
                return "Error: la dirección no puede superar los 200 caracteres.";
            }

            if (ciudad != null && ciudad.Trim().Length > 100)
            {
                return "Error: la ciudad no puede superar los 100 caracteres.";
            }

            return null; // null = sin errores
        }

        public static string ValidarCambioPassword(string actual, string nueva, string confirmar)
        {
            if (string.IsNullOrWhiteSpace(actual) || string.IsNullOrWhiteSpace(nueva) || string.IsNullOrWhiteSpace(confirmar))
            {
                return "Error: completa la contraseña actual, la nueva y su confirmación.";
            }

            if (nueva.Length < 6)
            {
                return "Error: la nueva contraseña debe tener al menos 6 caracteres.";
            }

            if (nueva == actual)
            {
                return "Error: la nueva contraseña debe ser distinta de la actual.";
            }

            if (nueva != confirmar)
            {
                return "Error: las contraseñas nuevas no coinciden.";
            }

            return null;
        }
    }
}
