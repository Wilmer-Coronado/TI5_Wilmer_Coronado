using Agencia.capa_Datos;
using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Agencia
{
    public partial class FrmClienes : Form
    {
        public FrmClienes()
        {
            InitializeComponent();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            PrepararListView();
            CargarClientes();
        }

        private void PrepararListView()
        {
            listView1.View = View.Details;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;

            listView1.Columns.Clear();
            listView1.Columns.Add("NIT", 120);
            listView1.Columns.Add("Nombre", 180);
            listView1.Columns.Add("Apellidos", 180);
        }

        private void CargarClientes()
        {
            DataTable dtCliente = new DataTable();
            Cliente objCliente = new Cliente();

            dtCliente = objCliente.ListarClientes();

            listView1.Items.Clear();

            foreach (DataRow fila in dtCliente.Rows)
            {
                ListViewItem item = new ListViewItem(fila["NitCliente"].ToString());
                item.SubItems.Add(fila["Nombre"].ToString());
                item.SubItems.Add(fila["Apellidos"].ToString());

                listView1.Items.Add(item);
            }
        }

        private void Limpiar()
        {
            txtNit.Clear();
            txtNombre.Clear();
            txtApellido.Clear();

            txtNit.Enabled = true;
            txtNit.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNit.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellido.Text.Trim() == "")
            {
                MessageBox.Show("Debe llenar todos los campos");
                return;
            }

            Cliente cliente = new Cliente(txtNit.Text.Trim(), txtNombre.Text.Trim(), txtApellido.Text.Trim());

            int resultado = cliente.GuardarCliente();

            if (resultado > 0)
            {
                MessageBox.Show("Cliente guardado correctamente");
                CargarClientes();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo guardar el cliente");
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count > 0)
            {
                ListViewItem item = listView1.SelectedItems[0];

                txtNit.Text = item.SubItems[0].Text;
                txtNombre.Text = item.SubItems[1].Text;
                txtApellido.Text = item.SubItems[2].Text;

                txtNit.Enabled = false;
            }
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            if (txtNit.Text.Trim() == "" || txtNombre.Text.Trim() == "" || txtApellido.Text.Trim() == "")
            {
                MessageBox.Show("Debe seleccionar un cliente y llenar todos los campos");
                return;
            }

            Cliente cliente = new Cliente(txtNit.Text.Trim(), txtNombre.Text.Trim(), txtApellido.Text.Trim());

            int resultado = cliente.ActualizarCliente();

            if (resultado > 0)
            {
                MessageBox.Show("Cliente actualizado correctamente");
                CargarClientes();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar el cliente");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtNit.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione un cliente para eliminar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea eliminar este cliente?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Cliente cliente = new Cliente();
                cliente.NitCliente = txtNit.Text.Trim();

                int resultado = cliente.EliminarCliente();

                if (resultado == -1)
                {
                    MessageBox.Show("No se puede eliminar este cliente porque ya tiene ventas registradas.");
                }
                else if (resultado > 0)
                {
                    MessageBox.Show("Cliente eliminado correctamente.");
                    CargarClientes();
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar el cliente.");
                }
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNit.Clear();
            txtNombre.Clear();
            txtApellido.Clear();

            txtNit.Enabled = true;
            txtNit.Focus();
        }
    }
}