using System;
using System.Text.RegularExpressions;

namespace LibroTrueque.Utilidades
{
    /// <summary>
    /// Validaciones del lado del SERVIDOR. Aunque la página valide con JavaScript,
    /// alguien podría saltarse el navegador; por eso se valida otra vez aquí.
    /// </summary>
    public static class Validador
    {
        // Listas fijas que usan los formularios y que el servidor acepta.
        public static readonly string[] Grados =
        {
            "1.º Primaria", "2.º Primaria", "3.º Primaria", "4.º Primaria", "5.º Primaria", "6.º Primaria",
            "1.º Secundaria", "2.º Secundaria", "3.º Secundaria", "4.º Secundaria", "5.º Secundaria", "6.º Secundaria"
        };

        public static readonly string[] EstadosFisicos = { "Nuevo", "Bueno", "Usado" };

        // Sugerencias para el campo Materia (el usuario también puede escribir otra).
        public static readonly string[] Materias =
        {
            "Matemática", "Lengua Española", "Ciencias Naturales", "Ciencias Sociales",
            "Inglés", "Francés", "Formación Humana", "Educación Artística", "Educación Física"
        };

        // Expresiones regulares (las mismas que usan los validators de las páginas).
        public const string PatronCorreo = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        public const string PatronTelefono = @"^(809|829|849)-?\d{3}-?\d{4}$";

        // true si el correo tiene forma de correo: algo@algo.algo
        public static bool EsCorreoValido(string correo)
        {
            return !string.IsNullOrWhiteSpace(correo) && correo.Length <= 150 && Regex.IsMatch(correo, PatronCorreo);
        }

        // true si es un teléfono dominicano: 809, 829 u 849 + 7 dígitos (guiones opcionales).
        public static bool EsTelefonoValido(string telefono)
        {
            return !string.IsNullOrWhiteSpace(telefono) && Regex.IsMatch(telefono, PatronTelefono);
        }

        // Deja el teléfono siempre con el formato 809-555-1234.
        public static string FormatearTelefono(string telefono)
        {
            string digitos = telefono.Replace("-", "");
            return digitos.Substring(0, 3) + "-" + digitos.Substring(3, 3) + "-" + digitos.Substring(6, 4);
        }

        // true si el texto no está vacío y no pasa del máximo de caracteres.
        public static bool EsTextoValido(string texto, int maximo)
        {
            return !string.IsNullOrWhiteSpace(texto) && texto.Trim().Length <= maximo;
        }

        // true si el valor es uno de los permitidos de la lista (p. ej. un grado válido).
        public static bool EstaEnLista(string valor, string[] lista)
        {
            return Array.IndexOf(lista, valor) >= 0;
        }
    }
}
