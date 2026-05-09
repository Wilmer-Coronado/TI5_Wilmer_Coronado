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
    public partial class FrmCategorias : Form
    {
        public FrmCategorias()
        {
            InitializeComponent();
        }

        private void FrmCategorias_Load(object sender, EventArgs e)
        {
            txtIdCategoria.Enabled = false;
            dgvCategorias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCategorias.AllowUserToAddRows = false;
            CargarCategorias();
        }
        private void Limpiar()
        {
            txtIdCategoria.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtNombre.Focus();
        }
        private void CargarCategorias()
        {
            Categoria categoria = new Categoria();
            dgvCategorias.DataSource = categoria.ListarCategorias();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text.Trim() == "" || txtDescripcion.Text.Trim() == "")
            {
                MessageBox.Show("Debe llenar todos los campos.");
                return;
            }

            Categoria categoria = new Categoria();
            categoria.Nombre = txtNombre.Text.Trim();
            categoria.Descripcion = txtDescripcion.Text.Trim();

            int resultado = categoria.GuardarCategoria();

            if (resultado > 0)
            {
                MessageBox.Show("Categoría guardada correctamente.");
                CargarCategorias();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo guardar la categoría.");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (txtIdCategoria.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione una categoría.");
                return;
            }

            Categoria categoria = new Categoria();
            categoria.IdCategoria = Convert.ToInt32(txtIdCategoria.Text);
            categoria.Nombre = txtNombre.Text.Trim();
            categoria.Descripcion = txtDescripcion.Text.Trim();

            int resultado = categoria.ActualizarCategoria();

            if (resultado > 0)
            {
                MessageBox.Show("Categoría actualizada correctamente.");
                CargarCategorias();
                Limpiar();
            }
            else
            {
                MessageBox.Show("No se pudo actualizar la categoría.");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

            if (txtIdCategoria.Text.Trim() == "")
            {
                MessageBox.Show("Seleccione una categoría.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Desea eliminar esta categoría?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                Categoria categoria = new Categoria();
                categoria.IdCategoria = Convert.ToInt32(txtIdCategoria.Text);

                int resultado = categoria.EliminarCategoria();

                if (resultado == -1)
                {
                    MessageBox.Show("No se puede eliminar esta categoría porque tiene productos registrados.");
                }
                else if (resultado > 0)
                {
                    MessageBox.Show("Categoría eliminada correctamente.");
                    CargarCategorias();
                    Limpiar();
                }
                else
                {
                    MessageBox.Show("No se pudo eliminar la categoría.");
                }
            }

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvCategorias_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtIdCategoria.Text = dgvCategorias.Rows[e.RowIndex].Cells["IdCategoria"].Value.ToString();
                txtNombre.Text = dgvCategorias.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtDescripcion.Text = dgvCategorias.Rows[e.RowIndex].Cells["Descripcion"].Value.ToString();
            }
        }
    }
}
