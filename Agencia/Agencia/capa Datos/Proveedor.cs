using System.Data;
using System.Data.SqlClient;
using Agencia.capa_Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Agencia.capa_Datos
{
    public class Proveedor
    {
        public string NitProveedor { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        public string Telefono { get; set; }

        public Proveedor()
        {
        }

        public Proveedor(string nitProveedor, string nombre, string apellidos, string telefono)
        {
            NitProveedor = nitProveedor;
            Nombre = nombre;
            Apellidos = apellidos;
            Telefono = telefono;
        }

        public int GuardarProveedor()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = @"INSERT INTO Proveedores 
                                    (NitProveedor, Nombre, Apellidos, Telefono)
                                    VALUES 
                                    (@NitProveedor, @Nombre, @Apellidos, @Telefono)";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@NitProveedor", NitProveedor);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Apellidos", Apellidos);
                cmd.Parameters.AddWithValue("@Telefono", Telefono);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int ActualizarProveedor()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = @"UPDATE Proveedores 
                                    SET Nombre = @Nombre,
                                        Apellidos = @Apellidos,
                                        Telefono = @Telefono,
                                     
                                    WHERE NitProveedor = @NitProveedor";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@NitProveedor", NitProveedor);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Apellidos", Apellidos);
                cmd.Parameters.AddWithValue("@Telefono", Telefono);


                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int EliminarProveedor()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                con.Open();

                string verificar = "SELECT COUNT(*) FROM Productos WHERE NitProveedor = @NitProveedor";

                SqlCommand cmdVerificar = new SqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@NitProveedor", NitProveedor);

                int cantidadProductos = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (cantidadProductos > 0)
                {
                    return -1;
                }

                string consulta = "DELETE FROM Proveedores WHERE NitProveedor = @NitProveedor";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@NitProveedor", NitProveedor);

                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public DataTable ListarProveedores()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "SELECT NitProveedor, Nombre, Apellidos, Telefono FROM Proveedores";

                SqlDataAdapter da = new SqlDataAdapter(consulta, con);
                da.Fill(dt);
            }

            return dt;
        }
    }
}