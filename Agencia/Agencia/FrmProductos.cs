using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Agencia.capa_Datos;

namespace Agencia
{
    public partial class FrmProductos : Form
    {
        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            txtId.Enabled = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.AllowUserToAddRows = false;

            CargarCategorias();
            CargarProveedores();
            CargarProductos();
        }
        private void CargarCategorias()
        {
            Categoria categoria = new Categoria();
            DataTable dt = categoria.ListarCategorias();

            cboCategoria.DataSource = dt;
            cboCategoria.DisplayMember = "Nombre";
            cboCategoria.ValueMember = "IdCategoria";
            cboCategoria.SelectedIndex = -1;
        }
        private void CargarProveedores()
        {
            Proveedor proveedor = new Proveedor();
            DataTable dt = proveedor.ListarProveedores();

            cboProveedor.DataSource = dt;
            cboProveedor.DisplayMember = "Nombre";
            cboProveedor.ValueMember = "NitProveedor";
            cboProveedor.SelectedIndex = -1;
        }
        private void CargarProductos()
        {
            Producto producto = new Producto();
            dgvProductos.DataSource = producto.ListarProductos();
        }

        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            cboCategoria.SelectedIndex = -1;
            cboProveedor.SelectedIndex = -1;
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtPrecio.Text.Trim() == "" ||
               txtStock.Text.Trim() == "" || cboCategoria.SelectedIndex == -1 ||
               cboProveedor.SelectedIndex == -1)
            {
                MessageBox.Show("Debe llenar todos los campos.");
                return;
            }

            Producto producto = new Producto();
            producto.Nombre = txtNombre.Text.Trim();
            producto.Precio = Convert.ToDecimal(txtPrecio.Text);
            producto.Stock = Convert.ToInt32(txtStock.Text);
            producto.IdCategoria = Convert.ToInt32(cboCategoria.SelectedValue);
            producto.NitProveedor = cboProveedor.SelectedValue.ToString();

            int resultado = producto.GuardarProducto();

            if (resultado > 0)
            {
                MessageBox.Show("Producto guardado correctamente.");
                CargarProductos();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo guardar el producto.");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            Producto producto = new Producto();
            producto.IdProducto = Convert.ToInt32(txtId.Text);
            producto.Nombre = txtNombre.Text.Trim();
            producto.Precio = Convert.ToDecimal(txtPrecio.Text);
            producto.Stock = Convert.ToInt32(txtStock.Text);
            producto.IdCategoria = Convert.ToInt32(cboCategoria.SelectedValue);
            producto.NitProveedor = cboProveedor.SelectedValue.ToString();

            int resultado = producto.ActualizarProducto();

            if (resultado > 0)
            {
                MessageBox.Show("Producto actualizado correctamente.");
                CargarProductos();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el producto.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtId.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar este producto?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Producto producto = new Producto();
                producto.IdProducto = Convert.ToInt32(txtId.Text);

                int resultado = producto.EliminarProducto();

                if (resultado == -1)
                {
                    MessageBox.Show("No se puede eliminar este producto porque ya fue usado en una venta.");
                }
                else if (resultado > 0)
                {
                    MessageBox.Show("Producto eliminado correctamente.");
                    CargarProductos();
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el producto.");
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dgvProductos.Rows[e.RowIndex].Cells["IdProducto"].Value.ToString();
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
                txtStock.Text = dgvProductos.Rows[e.RowIndex].Cells["Stock"].Value.ToString();

                cboCategoria.SelectedValue = dgvProductos.Rows[e.RowIndex].Cells["IdCategoria"].Value;
                cboProveedor.SelectedValue = dgvProductos.Rows[e.RowIndex].Cells["NitProveedor"].Value;
            }
        }
    }
}
