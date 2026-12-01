using System.Data;
using System.Data.SqlClient;
using LibroTrueque.Models;
using LibroTrueque.Utilidades;

namespace LibroTrueque.Data
{
    /// <summary>Acceso a la tabla Usuarios. Todas las consultas usan parámetros.</summary>
    public static class UsuarioDAL
    {
        // Devuelve true si ya hay un usuario con ese correo.
        public static bool CorreoExiste(string correo)
        {
            const string sql = "SELECT COUNT(*) FROM Usuarios WHERE Correo = @Correo";
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value = correo;
                con.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        // Inserta un usuario con la contraseña hasheada. Devuelve el Id nuevo, o 0 si el correo ya existe.
        public static int Registrar(Usuario usuario, string contrasena)
        {
            // SCOPE_IDENTITY() devuelve el Id que SQL Server acaba de generar.
            const string sql = @"
                INSERT INTO Usuarios (Nombre, Correo, Telefono, Contrasena)
                VALUES (@Nombre, @Correo, @Telefono, @Contrasena);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 100).Value = usuario.Nombre;
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value = usuario.Correo;
                cmd.Parameters.Add("@Telefono", SqlDbType.NVarChar, 20).Value = usuario.Telefono;
                cmd.Parameters.Add("@Contrasena", SqlDbType.NVarChar, 200).Value = Seguridad.HashearContrasena(contrasena);
                con.Open();
                try
                {
                    return (int)cmd.ExecuteScalar();
                }
                catch (SqlException ex)
                {
                    // 2627 / 2601 = se violó la restricción UNIQUE del correo
                    // (por ejemplo, dos personas registrando el mismo correo al mismo tiempo).
                    if (ex.Number == 2627 || ex.Number == 2601)
                        return 0;
                    throw;
                }
            }
        }

        // Busca al usuario por correo y verifica la contraseña. Devuelve null si algo no coincide.
        public static Usuario Login(string correo, string contrasena)
        {
            const string sql = "SELECT Id, Nombre, Correo, Telefono, Contrasena FROM Usuarios WHERE Correo = @Correo";
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Correo", SqlDbType.NVarChar, 150).Value = correo;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null; // no existe ese correo

                    string hashGuardado = dr.GetString(4);
                    if (!Seguridad.VerificarContrasena(contrasena, hashGuardado))
                        return null; // contraseña incorrecta

                    Usuario usuario = new Usuario();
                    usuario.Id = dr.GetInt32(0);
                    usuario.Nombre = dr.GetString(1);
                    usuario.Correo = dr.GetString(2);
                    usuario.Telefono = dr.GetString(3);
                    return usuario;
                }
            }
        }
    }
}
