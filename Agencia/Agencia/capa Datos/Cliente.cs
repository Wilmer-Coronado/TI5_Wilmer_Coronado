using System;
using System.Data;
using System.Data.SqlClient;

namespace Agencia.capa_Datos
{
    public class Cliente
    {
        public string NitCliente { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        public Cliente()
        {
        }

        public Cliente(string nitCliente, string nombre, string apellidos)
        {
            NitCliente = nitCliente;
            Nombre = nombre;
            Apellidos = apellidos;
        }

        public int GuardarCliente()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "INSERT INTO Clientes (NitCliente, Nombre, Apellidos) VALUES (@NitCliente, @Nombre, @Apellidos)";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@NitCliente", NitCliente);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Apellidos", Apellidos);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int ActualizarCliente()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "UPDATE Clientes SET Nombre = @Nombre, Apellidos = @Apellidos WHERE NitCliente = @NitCliente";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@NitCliente", NitCliente);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Apellidos", Apellidos);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int EliminarCliente()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                con.Open();

                string verificar = "SELECT COUNT(*) FROM Ventas WHERE NitCliente = @NitCliente";

                SqlCommand cmdVerificar = new SqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@NitCliente", NitCliente);

                int cantidadVentas = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (cantidadVentas > 0)
                {
                    return -1;
                }

                string consulta = "DELETE FROM Clientes WHERE NitCliente = @NitCliente";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@NitCliente", NitCliente);

                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public DataTable ListarClientes()
        {
            DataTable dtClientes = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "SELECT NitCliente, Nombre, Apellidos FROM Clientes";

                SqlDataAdapter da = new SqlDataAdapter(consulta, con);
                da.Fill(dtClientes);
            }

            return dtClientes;
        }
    }
}