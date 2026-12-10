using System;
using GameGear.Core;
using GameGear.Core.Services;

namespace GameGear.ConsoleTest
{
    // Este proyecto es solo para probar el login manualmente desde consola,
    // mientras GameGear.Web (ASP.NET Core MVC) todavía no está armado.
    class Program
    {
        static void Main(string[] args)
        {
            GestorUsuarios gestor = new GestorUsuarios();

            Console.WriteLine("=== GameGear - Prueba de Login ===");
            Console.WriteLine("(Prueba con: alberth@gamegear.com / 123456)");
            Console.WriteLine();

            Console.Write("Correo: ");
            string email = Console.ReadLine();

            Console.Write("Contraseña: ");
            string password = Console.ReadLine();

            string resultado = gestor.IniciarSesion(email, password, out Usuario usuarioLogueado);
            Console.WriteLine();
            Console.WriteLine(resultado);

            if (usuarioLogueado != null)
            {
                Console.WriteLine($"ID: {usuarioLogueado.Id} | Nombre: {usuarioLogueado.Nombre} | Rol: {usuarioLogueado.Rol}");
            }

            Console.WriteLine();
            Console.WriteLine("Presiona una tecla para salir...");
            Console.ReadKey();
        }
    }
}
