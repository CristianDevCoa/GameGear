using System;
using System.Net.Mail;

namespace GameGear.Core.Reglas
{
    // Reglas de negocio de usuarios, compartidas por TODAS las implementaciones
    // (en memoria y SQL Server). Así la validación vive en un solo lugar y las
    // pruebas (partición de equivalencia, valores límite) aplican a ambas.
    public static class ReglasUsuario
    {
        public static string ValidarCamposLogin(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                return "Error: debe ingresar el correo y la contraseña.";
            }

            return null; // null = sin errores
        }

        public static string ValidarRegistro(string nombre, string email, string password, string confirmarPassword)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(confirmarPassword))
            {
                return "Error: todos los campos son obligatorios.";
            }

            if (!EmailTieneFormatoValido(email))
            {
                return "Error: el correo no tiene un formato válido.";
            }

            if (password.Length < 6)
            {
                return "Error: la contraseña debe tener al menos 6 caracteres.";
            }

            if (password != confirmarPassword)
            {
                return "Error: las contraseñas no coinciden.";
            }

            return null;
        }

        public static bool EmailTieneFormatoValido(string email)
        {
            try
            {
                MailAddress direccion = new MailAddress(email.Trim());
                return direccion.Address == email.Trim();
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
