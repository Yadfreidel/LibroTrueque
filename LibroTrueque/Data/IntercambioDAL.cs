using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using LibroTrueque.Models;

namespace LibroTrueque.Data
{
    /// <summary>
    /// Acceso a la tabla Intercambios: proponer, listar, aceptar, rechazar y cancelar.
    /// Todas las reglas se validan AQUÍ en el servidor, no solo en la pantalla.
    /// </summary>
    public static class IntercambioDAL
    {
        /// <summary>
        /// Crea una propuesta Pendiente: el usuario ofrece su libro "libroOfrecidoId"
        /// a cambio del libro "libroSolicitadoId" de otro padre.
        /// Devuelve null si se creó, o un mensaje de error para mostrar.
        /// </summary>
        public static string Proponer(int libroSolicitadoId, int libroOfrecidoId, int solicitanteId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();

                // 1) El libro solicitado existe, está disponible y NO es mío.
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Libros WHERE Id = @Id AND Disponible = 1 AND UsuarioId <> @UsuarioId", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = libroSolicitadoId;
                    cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = solicitanteId;
                    if ((int)cmd.ExecuteScalar() == 0)
                        return "El libro que pides ya no está disponible.";
                }

                // 2) El libro ofrecido es MÍO y está disponible.
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Libros WHERE Id = @Id AND Disponible = 1 AND UsuarioId = @UsuarioId", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = libroOfrecidoId;
                    cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = solicitanteId;
                    if ((int)cmd.ExecuteScalar() == 0)
                        return "Debes ofrecer uno de tus libros disponibles.";
                }

                // 3) No repetir una propuesta Pendiente con el mismo par de libros.
                using (SqlCommand cmd = new SqlCommand(@"
                    SELECT COUNT(*) FROM Intercambios
                    WHERE LibroSolicitadoId = @Solicitado AND LibroOfrecidoId = @Ofrecido AND Estado = 'Pendiente'", con))
                {
                    cmd.Parameters.Add("@Solicitado", SqlDbType.Int).Value = libroSolicitadoId;
                    cmd.Parameters.Add("@Ofrecido", SqlDbType.Int).Value = libroOfrecidoId;
                    if ((int)cmd.ExecuteScalar() > 0)
                        return "Ya enviaste esta misma propuesta y está pendiente de respuesta.";
                }

                // 4) Guardar la propuesta.
                using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Intercambios (LibroSolicitadoId, LibroOfrecidoId, SolicitanteId, Estado, Fecha)
                    VALUES (@Solicitado, @Ofrecido, @SolicitanteId, 'Pendiente', GETDATE())", con))
                {
                    cmd.Parameters.Add("@Solicitado", SqlDbType.Int).Value = libroSolicitadoId;
                    cmd.Parameters.Add("@Ofrecido", SqlDbType.Int).Value = libroOfrecidoId;
                    cmd.Parameters.Add("@SolicitanteId", SqlDbType.Int).Value = solicitanteId;
                    cmd.ExecuteNonQuery();
                }
                return null;
            }
        }

        /// <summary>
        /// Propuestas RECIBIDAS: las que piden uno de MIS libros. El "otro padre" es quien propone.
        /// El teléfono solo sale de la base de datos si el intercambio está Aceptado (CASE WHEN).
        /// </summary>
        public static List<Intercambio> ListarRecibidas(int usuarioId)
        {
            const string sql = @"
                SELECT i.Id, i.LibroSolicitadoId, i.LibroOfrecidoId, i.SolicitanteId, i.Estado, i.Fecha, i.FechaRespuesta,
                       ls.Titulo AS TituloSolicitado, lo.Titulo AS TituloOfrecido,
                       u.Nombre AS NombreOtroPadre,
                       CASE WHEN i.Estado = 'Aceptado' THEN u.Telefono ELSE NULL END AS TelefonoOtroPadre
                FROM Intercambios i
                INNER JOIN Libros ls  ON ls.Id = i.LibroSolicitadoId
                INNER JOIN Libros lo  ON lo.Id = i.LibroOfrecidoId
                INNER JOIN Usuarios u ON u.Id  = i.SolicitanteId
                WHERE ls.UsuarioId = @UsuarioId
                ORDER BY CASE WHEN i.Estado = 'Pendiente' THEN 0 ELSE 1 END, i.Fecha DESC";
            return Listar(sql, usuarioId);
        }

        /// <summary>
        /// Propuestas ENVIADAS: las que hice yo. El "otro padre" es el dueño del libro que pedí.
        /// El teléfono solo sale de la base de datos si el intercambio está Aceptado.
        /// </summary>
        public static List<Intercambio> ListarEnviadas(int usuarioId)
        {
            const string sql = @"
                SELECT i.Id, i.LibroSolicitadoId, i.LibroOfrecidoId, i.SolicitanteId, i.Estado, i.Fecha, i.FechaRespuesta,
                       ls.Titulo AS TituloSolicitado, lo.Titulo AS TituloOfrecido,
                       u.Nombre AS NombreOtroPadre,
                       CASE WHEN i.Estado = 'Aceptado' THEN u.Telefono ELSE NULL END AS TelefonoOtroPadre
                FROM Intercambios i
                INNER JOIN Libros ls  ON ls.Id = i.LibroSolicitadoId
                INNER JOIN Libros lo  ON lo.Id = i.LibroOfrecidoId
                INNER JOIN Usuarios u ON u.Id  = ls.UsuarioId
                WHERE i.SolicitanteId = @UsuarioId
                ORDER BY CASE WHEN i.Estado = 'Pendiente' THEN 0 ELSE 1 END, i.Fecha DESC";
            return Listar(sql, usuarioId);
        }

        /// <summary>
        /// Acepta una propuesta. Solo el dueño del libro solicitado puede aceptarla.
        /// Todo ocurre en UNA transacción: si un paso falla, se deshacen todos (Rollback).
        /// Los UPDATE incluyen las condiciones (Estado = 'Pendiente', Disponible = 1), así que
        /// si dos personas intentan aceptar a la vez, solo la primera cambia filas.
        /// Devuelve null si se aceptó, o un mensaje de error.
        /// </summary>
        public static string Aceptar(int intercambioId, int usuarioId)
        {
            using (SqlConnection con = Db.GetConnection())
            {
                con.Open();
                using (SqlTransaction tx = con.BeginTransaction())
                {
                    try
                    {
                        // 1) Leer la propuesta, verificando que es para un libro MÍO y que sigue Pendiente.
                        int libroSolicitadoId = 0, libroOfrecidoId = 0;
                        using (SqlCommand cmd = new SqlCommand(@"
                            SELECT i.LibroSolicitadoId, i.LibroOfrecidoId
                            FROM Intercambios i
                            INNER JOIN Libros ls ON ls.Id = i.LibroSolicitadoId
                            WHERE i.Id = @Id AND ls.UsuarioId = @UsuarioId AND i.Estado = 'Pendiente'", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = intercambioId;
                            cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                            using (SqlDataReader dr = cmd.ExecuteReader())
                            {
                                if (dr.Read())
                                {
                                    libroSolicitadoId = dr.GetInt32(0);
                                    libroOfrecidoId = dr.GetInt32(1);
                                }
                            }
                        }
                        if (libroSolicitadoId == 0)
                        {
                            tx.Rollback();
                            return "Esta propuesta ya no está pendiente o no te pertenece.";
                        }

                        // 2) Marcar ambos libros como intercambiados (solo si los DOS siguen disponibles).
                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE Libros SET Disponible = 0
                            WHERE Id IN (@LibroA, @LibroB) AND Disponible = 1", con, tx))
                        {
                            cmd.Parameters.Add("@LibroA", SqlDbType.Int).Value = libroSolicitadoId;
                            cmd.Parameters.Add("@LibroB", SqlDbType.Int).Value = libroOfrecidoId;
                            if (cmd.ExecuteNonQuery() != 2)
                            {
                                tx.Rollback();
                                return "Uno de los libros ya fue intercambiado con otra persona.";
                            }
                        }

                        // 3) Marcar la propuesta como Aceptada.
                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE Intercambios SET Estado = 'Aceptado', FechaRespuesta = GETDATE()
                            WHERE Id = @Id AND Estado = 'Pendiente'", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = intercambioId;
                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                tx.Rollback();
                                return "Esta propuesta ya fue respondida.";
                            }
                        }

                        // 4) Rechazar automáticamente las otras propuestas pendientes con cualquiera de esos dos libros.
                        using (SqlCommand cmd = new SqlCommand(@"
                            UPDATE Intercambios SET Estado = 'Rechazado', FechaRespuesta = GETDATE()
                            WHERE Estado = 'Pendiente' AND Id <> @Id
                              AND (LibroSolicitadoId IN (@LibroA, @LibroB) OR LibroOfrecidoId IN (@LibroA, @LibroB))", con, tx))
                        {
                            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = intercambioId;
                            cmd.Parameters.Add("@LibroA", SqlDbType.Int).Value = libroSolicitadoId;
                            cmd.Parameters.Add("@LibroB", SqlDbType.Int).Value = libroOfrecidoId;
                            cmd.ExecuteNonQuery();
                        }

                        tx.Commit(); // todo salió bien: se guardan los cambios
                        return null;
                    }
                    catch
                    {
                        tx.Rollback(); // algo falló: se deshace todo
                        throw;
                    }
                }
            }
        }

        // Rechaza una propuesta Pendiente de un libro MÍO. Los libros siguen disponibles. Devuelve true si se rechazó.
        public static bool Rechazar(int intercambioId, int usuarioId)
        {
            const string sql = @"
                UPDATE Intercambios SET Estado = 'Rechazado', FechaRespuesta = GETDATE()
                WHERE Id = @Id AND Estado = 'Pendiente'
                  AND LibroSolicitadoId IN (SELECT Id FROM Libros WHERE UsuarioId = @UsuarioId)";

            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = intercambioId;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        // Cancela (borra) una propuesta que YO envié y que sigue Pendiente. Devuelve true si se canceló.
        public static bool Cancelar(int intercambioId, int usuarioId)
        {
            const string sql = "DELETE FROM Intercambios WHERE Id = @Id AND SolicitanteId = @UsuarioId AND Estado = 'Pendiente'";
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = intercambioId;
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        // Ejecuta una de las consultas de listado (recibidas/enviadas) y arma la lista.
        private static List<Intercambio> Listar(string sql, int usuarioId)
        {
            List<Intercambio> lista = new List<Intercambio>();
            using (SqlConnection con = Db.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.Add("@UsuarioId", SqlDbType.Int).Value = usuarioId;
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Intercambio i = new Intercambio();
                        i.Id = (int)dr["Id"];
                        i.LibroSolicitadoId = (int)dr["LibroSolicitadoId"];
                        i.LibroOfrecidoId = (int)dr["LibroOfrecidoId"];
                        i.SolicitanteId = (int)dr["SolicitanteId"];
                        i.Estado = (string)dr["Estado"];
                        i.Fecha = (DateTime)dr["Fecha"];
                        i.FechaRespuesta = dr["FechaRespuesta"] == DBNull.Value ? (DateTime?)null : (DateTime)dr["FechaRespuesta"];
                        i.TituloSolicitado = (string)dr["TituloSolicitado"];
                        i.TituloOfrecido = (string)dr["TituloOfrecido"];
                        i.NombreOtroPadre = (string)dr["NombreOtroPadre"];
                        i.TelefonoOtroPadre = dr["TelefonoOtroPadre"] == DBNull.Value ? null : (string)dr["TelefonoOtroPadre"];
                        lista.Add(i);
                    }
                }
            }
            return lista;
        }
    }
}
