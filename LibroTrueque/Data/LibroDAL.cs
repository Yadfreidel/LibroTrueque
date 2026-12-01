using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibroTrueque.Models;

namespace LibroTrueque.Data
{
    /// <summary>
    /// Acceso a la tabla Libros. Todas las consultas usan parámetros y las operaciones
    /// sobre un libro propio filtran por "UsuarioId = @UsuarioId" para que nadie pueda
    /// tocar libros ajenos cambiando el Id en la URL.
    /// </summary>
    public static class LibroDAL
    {
        // Lista todos MIS libros (disponibles e intercambiados) y marca si tienen propuestas pendientes.
        public static List<Libro> ListarPorUsuario(int usuarioId)
        {
            const string sql = @"
                SELECT l.Id, l.UsuarioId, l.Titulo, l.Materia, l.Grado, l.Editorial, l.EstadoFisico, l.Disponible,
                       CASE WHEN EXISTS (SELECT 1 FROM Intercambios i
                                         WHERE i.Estado = 'Pendiente'
                                           AND (i.LibroSolicitadoId = l.Id OR i.LibroOfrecidoId = l.Id))
                            THEN 1 ELSE 0 END AS TienePendientes
                FROM Libros l
                WHERE l.UsuarioId = @UsuarioId
                ORDER BY l.Disponible DESC, l.Titulo";

            List<Libro> lista = new List<Libro>();
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Libro libro = LeerLibro(dr);
                        libro.TienePendientes = (int)dr["TienePendientes"] == 1;
                        lista.Add(libro);
                    }
                }
            }
            return lista;
        }

        // Lista solo MIS libros disponibles (para elegir cuál ofrecer en un intercambio).
        public static List<Libro> ListarDisponiblesPropios(int usuarioId)
        {
            const string sql = @"
                SELECT Id, UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible
                FROM Libros
                WHERE UsuarioId = @UsuarioId AND Disponible = 1
                ORDER BY Titulo";

            List<Libro> lista = new List<Libro>();
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                        lista.Add(LeerLibro(dr));
                }
            }
            return lista;
        }

        // Devuelve un libro solo si es del usuario indicado; si no, devuelve null.
        public static Libro ObtenerPropio(int id, int usuarioId)
        {
            const string sql = @"
                SELECT l.Id, l.UsuarioId, l.Titulo, l.Materia, l.Grado, l.Editorial, l.EstadoFisico, l.Disponible,
                       CASE WHEN EXISTS (SELECT 1 FROM Intercambios i
                                         WHERE i.Estado = 'Pendiente'
                                           AND (i.LibroSolicitadoId = l.Id OR i.LibroOfrecidoId = l.Id))
                            THEN 1 ELSE 0 END AS TienePendientes
                FROM Libros l
                WHERE l.Id = @Id AND l.UsuarioId = @UsuarioId";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;
                    Libro libro = LeerLibro(dr);
                    libro.TienePendientes = (int)dr["TienePendientes"] == 1;
                    return libro;
                }
            }
        }

        // Inserta un libro nuevo (siempre disponible) y devuelve su Id.
        public static int Agregar(Libro libro)
        {
            const string sql = @"
                INSERT INTO Libros (UsuarioId, Titulo, Materia, Grado, Editorial, EstadoFisico, Disponible)
                VALUES (@UsuarioId, @Titulo, @Materia, @Grado, @Editorial, @EstadoFisico, 1);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = libro.UsuarioId;
                AgregarParametrosDeTexto(cmd, libro);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // Actualiza un libro PROPIO y DISPONIBLE. Devuelve false si no se pudo (no es tuyo o ya fue intercambiado).
        public static bool Actualizar(Libro libro)
        {
            const string sql = @"
                UPDATE Libros
                SET Titulo = @Titulo, Materia = @Materia, Grado = @Grado,
                    Editorial = @Editorial, EstadoFisico = @EstadoFisico
                WHERE Id = @Id AND UsuarioId = @UsuarioId AND Disponible = 1";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = libro.Id;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = libro.UsuarioId;
                AgregarParametrosDeTexto(cmd, libro);
                con.Open();
                return cmd.ExecuteNonQuery() == 1; // 1 fila afectada = se actualizó
            }
        }

        /// <summary>
        /// Elimina un libro propio. Devuelve null si se eliminó, o un mensaje explicando por qué no.
        /// Decisión: NO se permite eliminar un libro intercambiado ni uno con propuestas Pendientes
        /// (primero hay que responderlas o cancelarlas). Las propuestas Rechazadas de ese libro se
        /// borran junto con él, porque la llave foránea no permitiría borrar el libro.
        /// Todo ocurre dentro de una transacción: o se hace completo o no se hace nada.
        /// </summary>
        public static string Eliminar(int id, int usuarioId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // 1) ¿El libro existe y es mío?
                        object disponible;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT Disponible FROM Libros WHERE Id = @Id AND UsuarioId = @UsuarioId", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                            disponible = cmd.ExecuteScalar(); // null si no hay fila
                        }

                        if (disponible == null)
                        {
                            tx.Rollback();
                            return "No encontramos ese libro entre los tuyos.";
                        }
                        if (!(bool)disponible)
                        {
                            tx.Rollback();
                            return "Este libro ya fue intercambiado y no se puede eliminar.";
                        }

                        // 2) ¿Tiene propuestas pendientes (como solicitado o como ofrecido)?
                        int pendientes;
                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT COUNT(*) FROM Intercambios
                            WHERE Estado = 'Pendiente' AND (LibroSolicitadoId = @Id OR LibroOfrecidoId = @Id)", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            pendientes = (int)cmd.ExecuteScalar();
                        }

                        if (pendientes > 0)
                        {
                            tx.Rollback();
                            return "Este libro tiene propuestas de intercambio pendientes. Respóndelas o cancélalas en \"Mis intercambios\" antes de eliminarlo.";
                        }

                        // 3) Borrar el historial de propuestas rechazadas de este libro (para respetar la llave foránea).
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM Intercambios WHERE LibroSolicitadoId = @Id OR LibroOfrecidoId = @Id", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.ExecuteNonQuery();
                        }

                        // 4) Borrar el libro.
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM Libros WHERE Id = @Id AND UsuarioId = @UsuarioId", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit();
                        return null;
                    }
                    catch
                    {
                        tx.Rollback(); // si algo falló, se deshace todo
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// Catálogo: libros DISPONIBLES de OTROS padres, filtrando por título y/o grado
        /// (un filtro vacío no filtra). Marca "Coincide" si el título contiene alguno de
        /// los libros que yo necesito. Máximo 50 resultados.
        /// El '%' del LIKE se une al parámetro DENTRO de SQL; el texto del usuario nunca
        /// se pega al comando, por eso no hay inyección SQL.
        /// </summary>
        public static List<Libro> BuscarCatalogo(int usuarioId, string titulo, string grado)
        {
            const string sql = @"
                SELECT TOP (50) l.Id, l.UsuarioId, l.Titulo, l.Materia, l.Grado, l.Editorial,
                       l.EstadoFisico, l.Disponible, u.Nombre AS NombreDueno,
                       CASE WHEN EXISTS (SELECT 1 FROM LibrosNecesitados n
                                         WHERE n.UsuarioId = @UsuarioId
                                           AND l.Titulo LIKE '%' + n.Titulo + '%')
                            THEN 1 ELSE 0 END AS Coincide
                FROM Libros l
                INNER JOIN Usuarios u ON u.Id = l.UsuarioId
                WHERE l.Disponible = 1
                  AND l.UsuarioId <> @UsuarioId
                  AND (@Titulo = '' OR l.Titulo LIKE '%' + @Titulo + '%')
                  AND (@Grado  = '' OR l.Grado = @Grado)
                ORDER BY Coincide DESC, l.Titulo";

            List<Libro> lista = new List<Libro>();
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                cmd.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = titulo ?? "";
                cmd.Parameters.Add("@Grado", SqlDbType.NVarChar, 30).Value = grado ?? "";
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Libro libro = LeerLibro(dr);
                        libro.NombreDueno = (string)dr["NombreDueno"];
                        libro.Coincide = (int)dr["Coincide"] == 1;
                        lista.Add(libro);
                    }
                }
            }
            return lista;
        }

        // Devuelve un libro del catálogo (disponible y que NO es mío), o null si no cumple.
        public static Libro ObtenerDeCatalogo(int id, int usuarioId)
        {
            const string sql = @"
                SELECT l.Id, l.UsuarioId, l.Titulo, l.Materia, l.Grado, l.Editorial,
                       l.EstadoFisico, l.Disponible, u.Nombre AS NombreDueno
                FROM Libros l
                INNER JOIN Usuarios u ON u.Id = l.UsuarioId
                WHERE l.Id = @Id AND l.Disponible = 1 AND l.UsuarioId <> @UsuarioId";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;
                    Libro libro = LeerLibro(dr);
                    libro.NombreDueno = (string)dr["NombreDueno"];
                    return libro;
                }
            }
        }

        // Convierte la fila actual del lector en un objeto Libro (columnas comunes).
        private static Libro LeerLibro(SqlDataReader dr)
        {
            Libro libro = new Libro();
            libro.Id = (int)dr["Id"];
            libro.UsuarioId = (int)dr["UsuarioId"];
            libro.Titulo = (string)dr["Titulo"];
            libro.Materia = (string)dr["Materia"];
            libro.Grado = (string)dr["Grado"];
            libro.Editorial = (string)dr["Editorial"];
            libro.EstadoFisico = (string)dr["EstadoFisico"];
            libro.Disponible = (bool)dr["Disponible"];
            return libro;
        }

        // Agrega los parámetros de texto que comparten Agregar y Actualizar.
        private static void AgregarParametrosDeTexto(SqlCommand cmd, Libro libro)
        {
            cmd.Parameters.Add("@Titulo", SqlDbType.NVarChar, 150).Value = libro.Titulo;
            cmd.Parameters.Add("@Materia", SqlDbType.NVarChar, 60).Value = libro.Materia;
            cmd.Parameters.Add("@Grado", SqlDbType.NVarChar, 30).Value = libro.Grado;
            cmd.Parameters.Add("@Editorial", SqlDbType.NVarChar, 80).Value = libro.Editorial;
            cmd.Parameters.Add("@EstadoFisico", SqlDbType.NVarChar, 10).Value = libro.EstadoFisico;
        }
    }
}
