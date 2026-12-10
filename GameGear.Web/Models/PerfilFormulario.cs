using System;
using System.Globalization;
using GameGear.Core;

namespace GameGear.Web.Models
{
    // Datos del formulario "Editar perfil". Todo viaja como texto para que el
    // controlador convierta la fecha con TryParse y muestre un mensaje claro.
    public class PerfilFormulario
    {
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Email { get; set; }
        public string Dni { get; set; }
        public string Telefono { get; set; }
        public string FechaNacimiento { get; set; }   // formato yyyy-MM-dd (el de <input type="date">)
        public string Direccion { get; set; }
        public string Ciudad { get; set; }

        public static PerfilFormulario Desde(Usuario usuario)
        {
            return new PerfilFormulario
            {
                Nombre = usuario.Nombre,
                Apellidos = usuario.Apellidos,
                Email = usuario.Email,
                Dni = usuario.Dni,
                Telefono = usuario.Telefono,
                FechaNacimiento = usuario.FechaNacimiento.HasValue
                    ? usuario.FechaNacimiento.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    : "",
                Direccion = usuario.Direccion,
                Ciudad = usuario.Ciudad
            };
        }
    }
}
