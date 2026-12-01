using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibroTrueque.Models;

namespace LibroTrueque.Data
{
    /// <summary>Acceso a la tabla LibrosNecesitados. Solo se trabaja con los registros del usuario logueado.</summary>
    public static class NecesitadoDAL
    {
        // Lista los libros que necesita un usuario.
        public static List<LibroNecesitado> Listar(int usuarioId)
        {
            const string sql = @"
                SELECT Id, UsuarioId, Titulo, Materia, Grado
                FROM LibrosNecesitados
                WHERE UsuarioId = @UsuarioId
                ORDER BY Titulo";

            List<LibroNecesitado> lista = new List<LibroNecesitado>();
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        LibroNecesitado n = new LibroNecesitado();
                        n.Id = (int)dr["Id"];
                        n.UsuarioId = (int)dr["UsuarioId"];
                        n.Titulo = (string)dr["Titulo"];
                        n.Materia = (string)dr["Materia"];
                        n.Grado = (string)dr["Grado"];
                        lista.Add(n);
                    }
                }
            }
            return lista;
        }

        // Agrega un libro a la lista de necesitados del usuario.
        public static void Agregar(LibroNecesitado n)
        {
            const string sql = @"
                INSERT INTO LibrosNecesitados (UsuarioId, Titulo, Materia, Grado)
                VALUES (@UsuarioId, @Titulo, @Materia, @Grado)";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = n.UsuarioId;
                cmd.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = n.Titulo;
                cmd.Parameters.Add("@Materia", SqlDbType.NVarChar, 60).Value = n.Materia;
                cmd.Parameters.Add("@Grado", SqlDbType.NVarChar, 30).Value = n.Grado;
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Elimina un necesitado SOLO si es del usuario. Devuelve true si se eliminó.
        public static bool Eliminar(int id, int usuarioId)
        {
            const string sql = "DELETE FROM LibrosNecesitados WHERE Id = @Id AND UsuarioId = @UsuarioId";
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}
