using System;

namespace GameGear.Core
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public RolUsuario Rol { get; set; }

        // Datos personales (se completan desde "Perfil principal"; son opcionales)
        public string Apellidos { get; set; } = "";
        public string Dni { get; set; } = "";
        public string Telefono { get; set; } = "";
        public DateTime? FechaNacimiento { get; set; }
        public string Direccion { get; set; } = "";
        public string Ciudad { get; set; } = "";

        public Usuario(int id, string nombre, string email, string password, RolUsuario rol)
        {
            Id = id;
            Nombre = nombre;
            Email = email;
            Password = password;
            Rol = rol;
        }
    }
}
