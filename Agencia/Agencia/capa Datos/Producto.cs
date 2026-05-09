using System;
using System.Data;
using System.Data.SqlClient;

namespace Agencia.capa_Datos
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public int IdCategoria { get; set; }
        public string NitProveedor { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Producto()
        {
        }

        public Producto(int idProducto, int idCategoria, string nitProveedor, string nombre, decimal precio, int stock)
        {
            IdProducto = idProducto;
            IdCategoria = idCategoria;
            NitProveedor = nitProveedor;
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }

        public int GuardarProducto()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = @"INSERT INTO Productos
                                    (IdCategoria, NitProveedor, Nombre, Precio, Stock)
                                    VALUES
                                    (@IdCategoria, @NitProveedor, @Nombre, @Precio, @Stock)";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdCategoria", IdCategoria);
                cmd.Parameters.AddWithValue("@NitProveedor", NitProveedor);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Precio", Precio);
                cmd.Parameters.AddWithValue("@Stock", Stock);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int ActualizarProducto()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = @"UPDATE Productos 
                                    SET IdCategoria = @IdCategoria,
                                        NitProveedor = @NitProveedor,
                                        Nombre = @Nombre,
                                        Precio = @Precio,
                                        Stock = @Stock
                                    WHERE IdProducto = @IdProducto";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdProducto", IdProducto);
                cmd.Parameters.AddWithValue("@IdCategoria", IdCategoria);
                cmd.Parameters.AddWithValue("@NitProveedor", NitProveedor);
                cmd.Parameters.AddWithValue("@Nombre", Nombre);
                cmd.Parameters.AddWithValue("@Precio", Precio);
                cmd.Parameters.AddWithValue("@Stock", Stock);

                con.Open();
                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public int EliminarProducto()
        {
            int resultado = 0;

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                con.Open();

                string verificar = "SELECT COUNT(*) FROM DetalleVentas WHERE IdProducto = @IdProducto";

                SqlCommand cmdVerificar = new SqlCommand(verificar, con);
                cmdVerificar.Parameters.AddWithValue("@IdProducto", IdProducto);

                int cantidadVentas = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (cantidadVentas > 0)
                {
                    return -1;
                }

                string consulta = "DELETE FROM Productos WHERE IdProducto = @IdProducto";

                SqlCommand cmd = new SqlCommand(consulta, con);
                cmd.Parameters.AddWithValue("@IdProducto", IdProducto);

                resultado = cmd.ExecuteNonQuery();
            }

            return resultado;
        }

        public DataTable ListarProductos()
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                string consulta = @"SELECT 
                                        p.IdProducto,
                                        p.Nombre,
                                        p.Precio,
                                        p.Stock,
                                        c.Nombre AS Categoria,
                                        pr.Nombre AS Proveedor,
                                        p.IdCategoria,
                                        p.NitProveedor
                                    FROM Productos p
                                    INNER JOIN Categorias c ON p.IdCategoria = c.IdCategoria
                                    INNER JOIN Proveedores pr ON p.NitProveedor = pr.NitProveedor";

                SqlDataAdapter da = new SqlDataAdapter(consulta, con);
                da.Fill(dt);
            }

            return dt;
        }
    }
}