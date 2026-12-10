using GameGear.Core;
using GameGear.Core.Services;
using Xunit;

namespace GameGear.Tests
{
    public class GestorUsuariosTests
    {
        [Fact]
        public void IniciarSesion_ConCredencialesValidas_DevuelveBienvenida()
        {
            // Arrange
            GestorUsuarios gestor = new GestorUsuarios();

            // Act
            string resultado = gestor.IniciarSesion("alberth@gamegear.com", "123456", out Usuario usuarioLogueado);

            // Assert
            Assert.Equal("Bienvenido, Alberth. Sesión iniciada como Administrador.", resultado);
        }

        [Fact]
        public void Registrar_ConDatosValidos_DevuelveCuentaCreada()
        {
            // Arrange
            GestorUsuarios gestor = new GestorUsuarios();

            // Act
            string resultado = gestor.Registrar("Maria Lopez", "maria@correo.com", "clave123", "clave123");

            // Assert
            Assert.Equal("Cuenta creada correctamente. Ya puede iniciar sesión.", resultado);
        }
    }
}
