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
    public partial class FrmProveedores : Form
    {
        public FrmProveedores()
        {
            InitializeComponent();
        }

        private void FrmProveedores_Load(object sender, EventArgs e)
        {
            dgvProveedores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProveedores.AllowUserToAddRows = false;
            CargarProveedores();
        }
        private void CargarProveedores()
        {
            Proveedor proveedor = new Proveedor();
            dgvProveedores.DataSource = proveedor.ListarProveedores();
        }
        private void Limpiar()
        {
            txtNit.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtTelefono.Clear();
            txtNit.Enabled = true;
            txtNit.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNit.Text.Trim() == "" || txtNombre.Text.Trim() == "" ||
               txtApellido.Text.Trim() == "" || txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Debe llenar los campos obligatorios.");
                return;
            }

            Proveedor proveedor = new Proveedor();
            proveedor.NitProveedor = txtNit.Text.Trim();
            proveedor.Nombre = txtNombre.Text.Trim();
            proveedor.Apellidos = txtApellido.Text.Trim();
            proveedor.Telefono = txtTelefono.Text.Trim();

            int resultado = proveedor.GuardarProveedor();

            if (resultado > 0)
            {
                MessageBox.Show("Proveedor guardado correctamente.");
                CargarProveedores();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo guardar el proveedor.");
            }
     }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtNit.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un proveedor.");
                return;
            }

            Proveedor proveedor = new Proveedor();
            proveedor.NitProveedor= txtNit.Text.Trim();
            proveedor.Nombre = txtNombre.Text.Trim();
            proveedor.Apellidos = txtApellido.Text.Trim();
            proveedor.Telefono = txtTelefono.Text.Trim();

            int resultado = proveedor.ActualizarProveedor();

            if (resultado > 0)
            {
                MessageBox.Show("Proveedor actualizado correctamente.");
                CargarProveedores();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el proveedor.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtNit.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un proveedor.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar este proveedor?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Proveedor proveedor = new Proveedor();
                proveedor.NitProveedor = txtNit.Text.Trim();

                int resultado = proveedor.EliminarProveedor();

                if (resultado == -1)
                {
                    MessageBox.Show("No se puede eliminar este proveedor porque tiene productos registrados.");
                }
                else if (resultado > 0)
                {
                    MessageBox.Show("Proveedor eliminado correctamente.");
                    CargarProveedores();
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el proveedor.");
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvProveedores_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtNit.Text = dgvProveedores.Rows[e.RowIndex].Cells["NitProveedor"].Value.ToString();
                txtNombre.Text = dgvProveedores.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtApellido.Text = dgvProveedores.Rows[e.RowIndex].Cells["Apellidos"].Value.ToString();
                txtTelefono.Text = dgvProveedores.Rows[e.RowIndex].Cells["Telefono"].Value.ToString();

                txtNit.Enabled = false;
            }
        }
    }
}
