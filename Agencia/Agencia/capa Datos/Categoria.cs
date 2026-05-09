using System;
using System.Data;
using System.Data.SqlClient;

namespace Agencia.capa_Datos
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }

        public Categoria()
        {
        }

        public Categoria(int idCategoria, string nombre, string descripcion)
        {
            IdCategoria = idCategoria;
            Nombre = nombre;
            Descripcion = descripcion;
        }

        public int GuardarCategoria()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "INSERT INTO Categorias (Nombre, Descripcion) VALUES (@Nombre, @Descripcion)";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", Descripcion);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int ActualizarCategoria()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "UPDATE Categorias SET Nombre = @Nombre, Descripcion = @Descripcion WHERE IdCategoria = @IdCategoria";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdCategoria", IdCategoria);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Descripcion", Descripcion);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int EliminarCategoria()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                con.Open();

                string verificar = "SELECT COUNT(*) FROM Productos WHERE IdCategoria = @IdCategoria";

                SqlCommand cmdVerificar = new SqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@IdCategoria", IdCategoria);

                int cantidadProductos = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (cantidadProductos > 0)
                {
                    return -1;
                }

                string consulta = "DELETE FROM Categorias WHERE IdCategoria = @IdCategoria";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdCategoria", IdCategoria);

                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public DataTable ListarCategorias()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = "SELECT IdCategoria, Nombre, Descripcion FROM Categorias";

                SqlDataAdapter da = new SqlDataAdapter(consulta, con);
                da.Fill(dt);
            }

            return dt;
        }
    }
}