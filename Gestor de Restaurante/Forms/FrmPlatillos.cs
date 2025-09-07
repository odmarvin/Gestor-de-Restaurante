using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Gestor_de_Restaurante.Models;

namespace Gestor_de_Restaurante
{
    public partial class FrmPlatillos : Form
    {
        public FrmPlatillos()
        {
            InitializeComponent();
            CargarCategorias();
            CargarPlatillos();

            btnAgregar.Click += btnAgregar_Click;
            btnEditar.Click += btnEditar_Click;
            btnEliminar.Click += btnEliminar_Click;
            dgvPlatillos.SelectionChanged += DgvPlatillos_SelectionChanged;
        }

        private void CargarCategorias()
        {
            cboCategoria.DataSource = null;
            cboCategoria.DataSource = Datos.categorias.ToList();
            cboCategoria.DisplayMember = "nombre";
            cboCategoria.ValueMember = "id";
        }

        private void CargarPlatillos()
        {
            var lista = from p in Datos.platillos
                        join c in Datos.categorias on p.categoriaId equals c.id
                        select new
                        {
                            id = p.id,
                            nombre = p.nombre,
                            categoria = c.nombre,
                            precio = p.precio
                        };

            dgvPlatillos.DataSource = lista.ToList();

            dgvPlatillos.Columns["id"].Visible = false;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del platillo.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            int nuevoId = Datos.platillos.Any() ? Datos.platillos.Max(p => p.id) + 1 : 1;
            Datos.platillos.Add(new Platillo
            {
                id = nuevoId,
                nombre = txtNombre.Text,
                precio = precio,
                categoriaId = (int)cboCategoria.SelectedValue
            });

            LimpiarCampos();
            CargarPlatillos();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow == null) return;

            int id = (int)dgvPlatillos.CurrentRow.Cells["id"].Value;

            var platillo = Datos.platillos.FirstOrDefault(p => p.id == id);
            if (platillo == null) return;

            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del platillo.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) || precio <= 0)
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            platillo.nombre = txtNombre.Text;
            platillo.precio = precio;
            platillo.categoriaId = (int)cboCategoria.SelectedValue;

            LimpiarCampos();
            CargarPlatillos();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow == null) return;

            int id = (int)dgvPlatillos.CurrentRow.Cells["id"].Value;
            Datos.platillos.RemoveAll(p => p.id == id);

            LimpiarCampos();
            CargarPlatillos();
        }

        private void DgvPlatillos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPlatillos.CurrentRow == null) return;

            int id = (int)dgvPlatillos.CurrentRow.Cells["id"].Value;
            var platillo = Datos.platillos.FirstOrDefault(p => p.id == id);

            if (platillo != null)
            {
                txtNombre.Text = platillo.nombre;
                txtPrecio.Text = platillo.precio.ToString("0.00");
                cboCategoria.SelectedValue = platillo.categoriaId;
            }
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            cboCategoria.SelectedIndex = 0;
            dgvPlatillos.ClearSelection();
        }
    }
}
