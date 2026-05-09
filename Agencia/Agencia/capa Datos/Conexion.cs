using System.Data.SqlClient;

namespace Agencia.capa_Datos
{
    public class Conexion
    {
        private string BaseDeDatos;
        private string Servidor;

        private static Conexion con = null;

        private Conexion()
        {
            BaseDeDatos = "SalesAgencia";
            Servidor = "DESKTOP-4BJNCI8";
        }

        public SqlConnection crearConexion()
        {
            SqlConnection cadConexion = new SqlConnection();
            cadConexion.ConnectionString = "Server=" + Servidor +
                                          ";Database=" + BaseDeDatos +
                                          ";Integrated Security=True";
            return cadConexion;
        }

        public static Conexion GetConexion()
        {
            if (con == null)
            {
                con = new Conexion();
            }

            return con;
        }
    }
}