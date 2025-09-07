using System;
using System.Linq;
using System.Windows.Forms;
using Gestor_de_Restaurante.Models;

namespace Gestor_de_Restaurante
{
    public partial class FrmCategorias : Form
    {
        public FrmCategorias()
        {
            InitializeComponent();
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            dgvCategorias.DataSource = null;
            dgvCategorias.DataSource = Datos.categorias.Select(c => new { c.id, c.nombre }).ToList();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese un nombre.");
                return;
            }

            int nuevoId = Datos.categorias.Any() ? Datos.categorias.Max(c => c.id) + 1 : 1;
            Datos.categorias.Add(new Categoria { id = nuevoId, nombre = txtNombre.Text });
            txtNombre.Clear();
            CargarCategorias();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;

            int id = (int)dgvCategorias.CurrentRow.Cells["Id"].Value;
            var categoria = Datos.categorias.First(c => c.id == id);
            categoria.nombre = txtNombre.Text;
            CargarCategorias();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCategorias.CurrentRow == null) return;

            int id = (int)dgvCategorias.CurrentRow.Cells["Id"].Value;
            Datos.categorias.RemoveAll(c => c.id == id);
            CargarCategorias();
        }
    }
}
