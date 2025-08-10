using System.Data.SqlClient;

namespace SistemaGestion
{
    public static class Conexion
    {
        public static string cadenaConexion = @"Server=localhost\SQLEXPRESS;Database=SistemaGestion;Trusted_Connection=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}
