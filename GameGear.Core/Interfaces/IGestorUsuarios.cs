namespace GameGear.Core.Interfaces
{
    // Define QUÉ hace la gestión de usuarios, sin decir CÓMO lo hace.
    // GestorUsuarios (memoria) y GestorUsuariosSql (SQL Server) la implementan.
    public interface IGestorUsuarios
    {
        string IniciarSesion(string email, string password, out Usuario usuarioLogueado);
        string Registrar(string nombre, string email, string password, string confirmarPassword);
        Usuario ObtenerPorId(int id);

        // Perfil: actualiza los datos personales (no cambia el rol ni la contraseña)
        string ActualizarPerfil(Usuario datos);
        string CambiarPassword(int usuarioId, string passwordActual, string passwordNueva, string confirmarPassword);
    }
}
