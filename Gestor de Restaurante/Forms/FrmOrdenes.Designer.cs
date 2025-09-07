namespace Gestor_de_Restaurante
{
    partial class FrmOrdenes
    {

        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code


        private void InitializeComponent()
        {
            label1 = new Label();
            cboCategoria = new ComboBox();
            lstPlatillos = new ListBox();
            dgvPedido = new DataGridView();
            label2 = new Label();
            lblTotal = new Label();
            btnEliminar = new Button();
            btnEditarCantidad = new Button();
            btnAgregar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPedido).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 19);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "Categoria";
            // 
            // cboCategoria
            // 
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(91, 19);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(310, 23);
            cboCategoria.TabIndex = 1;
            // 
            // lstPlatillos
            // 
            lstPlatillos.FormattingEnabled = true;
            lstPlatillos.ItemHeight = 15;
            lstPlatillos.Location = new Point(12, 48);
            lstPlatillos.Name = "lstPlatillos";
            lstPlatillos.Size = new Size(143, 154);
            lstPlatillos.TabIndex = 2;
            // 
            // dgvPedido
            // 
            dgvPedido.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPedido.Location = new Point(161, 48);
            dgvPedido.Name = "dgvPedido";
            dgvPedido.Size = new Size(240, 154);
            dgvPedido.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 217);
            label2.Name = "label2";
            label2.Size = new Size(44, 15);
            label2.TabIndex = 4;
            label2.Text = "TOTAL:";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(62, 217);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(0, 15);
            lblTotal.TabIndex = 5;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(326, 241);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(75, 23);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnEditarCantidad
            // 
            btnEditarCantidad.Location = new Point(212, 241);
            btnEditarCantidad.Name = "btnEditarCantidad";
            btnEditarCantidad.Size = new Size(108, 23);
            btnEditarCantidad.TabIndex = 7;
            btnEditarCantidad.Text = "Editar Cantidad";
            btnEditarCantidad.UseVisualStyleBackColor = true;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(108, 241);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(98, 23);
            btnAgregar.TabIndex = 8;
            btnAgregar.Text = "Agregar Platillo";
            btnAgregar.UseVisualStyleBackColor = true;
            // 
            // FrmOrdenes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(428, 288);
            Controls.Add(btnAgregar);
            Controls.Add(btnEditarCantidad);
            Controls.Add(btnEliminar);
            Controls.Add(lblTotal);
            Controls.Add(label2);
            Controls.Add(dgvPedido);
            Controls.Add(lstPlatillos);
            Controls.Add(cboCategoria);
            Controls.Add(label1);
            Name = "FrmOrdenes";
            Text = "FrmOrdenes";
            ((System.ComponentModel.ISupportInitialize)dgvPedido).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboCategoria;
        private ListBox lstPlatillos;
        private DataGridView dgvPedido;
        private Label label2;
        private Label lblTotal;
        private Button btnEliminar;
        private Button btnEditarCantidad;
        private Button btnAgregar;
    }
}