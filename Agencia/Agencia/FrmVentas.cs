using Agencia.capa_Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Agencia
{
    public partial class FrmVentas : Form
    {
        DataTable dtDetalle = new DataTable();
        public FrmVentas()
        {
            InitializeComponent();
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            txtIdVenta.Enabled = false;
            txtPrecio.Enabled = false;
            txtTotal.Enabled = false;

            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.AllowUserToAddRows = false;

           

            PrepararTablaDetalle();
            CargarClientes();
            CargarProductos();
           
        }
        private void PrepararTablaDetalle()
        {
            dtDetalle.Columns.Add("IdProducto");
            dtDetalle.Columns.Add("Producto");
            dtDetalle.Columns.Add("Precio");
            dtDetalle.Columns.Add("Cantidad");
            dtDetalle.Columns.Add("Total");

            dgvDetalle.DataSource = dtDetalle;
        }
        private void CargarClientes()
        {
            Cliente cliente = new Cliente();
            DataTable dt = cliente.ListarClientes();

            dt.Columns.Add("ClienteCompleto", typeof(string));

            foreach (DataRow fila in dt.Rows)
            {
                fila["ClienteCompleto"] = fila["NitCliente"].ToString() + " - " +
                                          fila["Nombre"].ToString() + " " +
                                          fila["Apellidos"].ToString();
            }

            cboCliente.DataSource = dt;
            cboCliente.DisplayMember = "ClienteCompleto";
            cboCliente.ValueMember = "NitCliente";
            cboCliente.SelectedIndex = -1;
        }
        private void CargarProductos()
        {
            Producto producto = new Producto();
            DataTable dt = producto.ListarProductos();

            cboProducto.DataSource = dt;
            cboProducto.DisplayMember = "Nombre";
            cboProducto.ValueMember = "IdProducto";
            cboProducto.SelectedIndex = -1;
        }
       

        private void cboProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex != -1 && cboProducto.SelectedValue != null)
            {
                DataRowView fila = cboProducto.SelectedItem as DataRowView;

                if (fila != null)
                {
                    txtPrecio.Text = fila["Precio"].ToString();
                }
            }
        }

        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboProducto.SelectedIndex == -1 || txtCantidad.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un producto e ingrese cantidad.");
                return;
            }

            int cantidad = Convert.ToInt32(txtCantidad.Text);
            decimal precio = Convert.ToDecimal(txtPrecio.Text);
            decimal total = cantidad * precio;

            DataRowView productoSeleccionado = cboProducto.SelectedItem as DataRowView;

            DataRow fila = dtDetalle.NewRow();
            fila["IdProducto"] = cboProducto.SelectedValue.ToString();
            fila["Producto"] = productoSeleccionado["Nombre"].ToString();
            fila["Precio"] = precio;
            fila["Cantidad"] = cantidad;
            fila["Total"] = total;

            dtDetalle.Rows.Add(fila);

            CalcularTotal();
            txtCantidad.Clear();
            cboProducto.SelectedIndex = -1;
            txtPrecio.Clear();

        }

        private void CalcularTotal()
        {
            decimal subtotal = 0;

            foreach (DataRow fila in dtDetalle.Rows)
            {
                subtotal += Convert.ToDecimal(fila["Total"]);
            }

            decimal descuento = 0;

            if (txtDescuento.Text.Trim() != "")
            {
                descuento = Convert.ToDecimal(txtDescuento.Text);
            }

            decimal totalFinal = subtotal - descuento;

            txtTotal.Text = totalFinal.ToString("0.00");
        }
        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            CalcularTotal();
        }
      
        
        private void Limpiar()
        {
            cboCliente.SelectedIndex = -1;
            cboProducto.SelectedIndex = -1;
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtDescuento.Clear();
            txtTotal.Clear();
            dtDetalle.Rows.Clear();
        }
       

        private void btnGuardarVenta_Click_1(object sender, EventArgs e)
        {
            if (cboCliente.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (dtDetalle.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar productos a la venta.");
                return;
            }

            decimal descuento = 0;

            if (txtDescuento.Text.Trim() != "")
            {
                descuento = Convert.ToDecimal(txtDescuento.Text);
            }

            decimal totalFinal = Convert.ToDecimal(txtTotal.Text);

            using (SqlConnection con = Conexion.GetConexion().crearConexion())
            {
                con.Open();

                SqlTransaction transaccion = con.BeginTransaction();

                try
                {
                    string queryVenta = @"INSERT INTO Ventas (NitCliente, Fecha, Descuento, MontoFinal)
                                          VALUES (@NitCliente, GETDATE(), @Descuento, @MontoFinal);
                                          SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdVenta = new SqlCommand(queryVenta, con, transaccion);
                    cmdVenta.Parameters.AddWithValue("@NitCliente", cboCliente.SelectedValue.ToString());
                    cmdVenta.Parameters.AddWithValue("@Descuento", descuento);
                    cmdVenta.Parameters.AddWithValue("@MontoFinal", totalFinal);

                    int idVenta = Convert.ToInt32(cmdVenta.ExecuteScalar());

                    foreach (DataRow fila in dtDetalle.Rows)
                    {
                        string queryDetalle = @"INSERT INTO DetalleVentas (IdVenta, IdProducto, Precio, Cantidad)
                                                VALUES (@IdVenta, @IdProducto, @Precio, @Cantidad)";

                        SqlCommand cmdDetalle = new SqlCommand(queryDetalle, con, transaccion);
                        cmdDetalle.Parameters.AddWithValue("@IdVenta", idVenta);
                        cmdDetalle.Parameters.AddWithValue("@IdProducto", Convert.ToInt32(fila["IdProducto"]));
                        cmdDetalle.Parameters.AddWithValue("@Precio", Convert.ToDecimal(fila["Precio"]));
                        cmdDetalle.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fila["Cantidad"]));
                        cmdDetalle.ExecuteNonQuery();

                        string queryStock = @"UPDATE Productos 
                                              SET Stock = Stock - @Cantidad 
                                              WHERE IdProducto = @IdProducto";

                        SqlCommand cmdStock = new SqlCommand(queryStock, con, transaccion);
                        cmdStock.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fila["Cantidad"]));
                        cmdStock.Parameters.AddWithValue("@IdProducto", Convert.ToInt32(fila["IdProducto"]));
                        cmdStock.ExecuteNonQuery();
                    }

                    transaccion.Commit();

                    txtIdVenta.Text = idVenta.ToString();

                    MessageBox.Show("Venta guardada correctamente.");

                    
                    CargarProductos();
                    Limpiar();

                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MessageBox.Show("Error al guardar venta: " + ex.Message);
                }
            }
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            cboCliente.SelectedIndex = -1;
            cboProducto.SelectedIndex = -1;
            txtPrecio.Clear();
            txtCantidad.Clear();
            txtDescuento.Clear();
            txtTotal.Clear();

            dtDetalle.Rows.Clear();
        }
    }
}
