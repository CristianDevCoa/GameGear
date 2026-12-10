using System;
using System.Security.Cryptography;

namespace GameGear.Core.Seguridad
{
    // Las contraseñas NUNCA se guardan tal cual en la base de datos: se guarda
    // un hash (PBKDF2-SHA256 con sal aleatoria). Formato guardado:
    //     iteraciones.sal.hash      (sal y hash en Base64)
    // Aunque alguien lea la tabla Usuarios, no puede ver las contraseñas.
    public static class HashContrasena
    {
        private const int Iteraciones = 100000;
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;

        public static string Crear(string password)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);

            return $"{Iteraciones}.{Convert.ToBase64String(sal)}.{Convert.ToBase64String(hash)}";
        }

        public static bool Verificar(string password, string hashGuardado)
        {
            if (string.IsNullOrEmpty(hashGuardado))
            {
                return false;
            }

            string[] partes = hashGuardado.Split('.');
            if (partes.Length != 3 || !int.TryParse(partes[0], out int iteraciones))
            {
                return false;
            }

            try
            {
                byte[] sal = Convert.FromBase64String(partes[1]);
                byte[] esperado = Convert.FromBase64String(partes[2]);
                byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(password, sal, iteraciones, HashAlgorithmName.SHA256, esperado.Length);

                // Comparación en tiempo constante (evita ataques por temporización)
                return CryptographicOperations.FixedTimeEquals(calculado, esperado);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
