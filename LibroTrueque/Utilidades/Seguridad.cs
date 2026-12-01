using System;
using System.Security.Cryptography;

namespace LibroTrueque.Utilidades
{
    /// <summary>
    /// Manejo seguro de contraseñas.
    ///
    /// ¿Cómo funciona? (en palabras simples)
    /// 1. Nunca guardamos la contraseña. Guardamos un "hash": una huella que se calcula
    ///    a partir de la contraseña y que NO se puede revertir para obtenerla de nuevo.
    /// 2. Antes de calcular el hash le agregamos un "salt": 16 bytes aleatorios distintos
    ///    para cada usuario. Así, dos personas con la misma clave tienen hashes diferentes.
    /// 3. Usamos PBKDF2 (Rfc2898DeriveBytes) que repite el cálculo 10 000 veces con SHA-256.
    ///    Eso lo hace lento a propósito para que adivinar claves por fuerza bruta cueste mucho.
    /// 4. En la columna Contrasena guardamos:  salt:hash  (ambos en Base64).
    /// 5. Para verificar un login, tomamos el salt guardado, recalculamos el hash con la
    ///    clave escrita y comparamos los dos hashes.
    /// </summary>
    public static class Seguridad
    {
        private const int Iteraciones = 10000;
        private const int TamanoSalt = 16;   // bytes
        private const int TamanoHash = 32;   // bytes (256 bits)

        // Devuelve el texto "salt:hash" que se guarda en la base de datos.
        public static string HashearContrasena(string contrasena)
        {
            byte[] salt = new byte[TamanoSalt];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            byte[] hash = CalcularHash(contrasena, salt);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        // Devuelve true si la contraseña escrita corresponde al hash guardado.
        public static bool VerificarContrasena(string contrasena, string hashGuardado)
        {
            if (string.IsNullOrEmpty(contrasena) || string.IsNullOrEmpty(hashGuardado))
                return false;

            string[] partes = hashGuardado.Split(':');
            if (partes.Length != 2)
                return false;

            byte[] salt;
            byte[] hashEsperado;
            try
            {
                salt = Convert.FromBase64String(partes[0]);
                hashEsperado = Convert.FromBase64String(partes[1]);
            }
            catch (FormatException)
            {
                return false; // el dato guardado no tiene el formato correcto
            }

            byte[] hashCalculado = CalcularHash(contrasena, salt);

            // Comparamos TODOS los bytes aunque encontremos una diferencia, para que el
            // tiempo de respuesta no le dé pistas a un atacante (comparación en tiempo constante).
            int diferencias = hashEsperado.Length ^ hashCalculado.Length;
            for (int i = 0; i < hashEsperado.Length && i < hashCalculado.Length; i++)
            {
                diferencias |= hashEsperado[i] ^ hashCalculado[i];
            }
            return diferencias == 0;
        }

        // Aplica PBKDF2 con SHA-256 a la contraseña y el salt.
        private static byte[] CalcularHash(string contrasena, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(contrasena, salt, Iteraciones, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(TamanoHash);
            }
        }
    }
}
