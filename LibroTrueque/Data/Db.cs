using System.Configuration;
using System.Data.SqlClient;

namespace LibroTrueque.Data
{
    /// <summary>Punto único para obtener conexiones a SQL Server.</summary>
    public static class Db
    {
        // Crea una conexión nueva (cerrada) usando la cadena "LibroTrueque" del Web.config.
        // Quien la usa debe abrirla y envolverla en un "using" para que se cierre siempre.
        public static SqlConnection GetConnection()
        {
            string cadena = ConfigurationManager.ConnectionStrings["LibroTrueque"].ConnectionString;
            return new SqlConnection(cadena);
        }
    }
}
