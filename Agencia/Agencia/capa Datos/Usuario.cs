using System.Data.SqlClient;

using System.Data.SqlClient;

namespace Agencia.capa_Datos
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Contrasena { get; set; }

        public Usuario()
        {
        }

        public Usuario(string nombreUsuario, string contrasena)
        {
            NombreUsuario = nombreUsuario;
            Contrasena = contrasena;
        }

        public bool Login(string usuario, string contrasena)
        {
            bool existe = false;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = @Usuario AND Contrasena = @Contrasena";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@Usuario", usuario);
                cmd.Parameters.AddWithValue("@Contrasena", contrasena);

                con.Open();

                int cantidad = (int)cmd.ExecuteScalar();

                if (cantidad > 0)
                {
                    existe = true;
                }
            }

            return existe;
        }
    }
}
