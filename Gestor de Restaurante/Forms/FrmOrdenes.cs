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
    public partial class FrmOrdenes : Form
    {
        Orden orden = new Orden();

        public FrmOrdenes()
        {
            InitializeComponent();
            CargarCategorias();

            cboCategoria.SelectedIndexChanged += cboCategoria_SelectedIndexChanged;
            btnAgregar.Click += btnAgregar_Click;

            if (Datos.categorias.Any())
            {
                cboCategoria.SelectedValue = 1;
                cboCategoria_SelectedIndexChanged(this, EventArgs.Empty);
            }
        }

        private void CargarCategorias()
        {
            cboCategoria.DataSource = Datos.categorias.ToList();
            cboCategoria.DisplayMember = "nombre";
            cboCategoria.ValueMember = "id";
        }

        private void cboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboCategoria.SelectedValue is int categoriaId)
            {
                var platillos = Datos.platillos.Where(p => p.categoriaId == categoriaId).ToList();
                lstPlatillos.DataSource = platillos;
                lstPlatillos.DisplayMember = "nombre";
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (lstPlatillos.SelectedItem is Platillo platillo)
            {
                string input = Microsoft.VisualBasic.Interaction.InputBox("Cantidad:", "Agregar Platillo", "1");
                if (int.TryParse(input, out int cantidad) && cantidad >= 1)
                {
                    orden.detalles.Add(new DetalleOrden { platillo = platillo, cantidad = cantidad });
                    CargarPedido();
                }
            }
        }

        private void CargarPedido()
        {
            dgvPedido.DataSource = null;
            dgvPedido.DataSource = orden.detalles.Select(d => new
            {
                Platillo = d.platillo.nombre,
                d.cantidad,
                Precio = d.platillo.precio,
                Subtotal = d.subtotal
            }).ToList();

            lblTotal.Text = $"Total: {orden.total:C}";
        }
    }
}