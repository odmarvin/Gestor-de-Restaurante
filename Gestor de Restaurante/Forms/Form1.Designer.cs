namespace Gestor_de_Restaurante
{
    partial class Form1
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
            btnCategorias = new Button();
            btnPlatillos = new Button();
            btnOrdenes = new Button();
            SuspendLayout();

            btnCategorias.Location = new Point(87, 48);
            btnCategorias.Name = "btnCategorias";
            btnCategorias.Size = new Size(75, 23);
            btnCategorias.TabIndex = 0;
            btnCategorias.Text = "Categorias";
            btnCategorias.UseVisualStyleBackColor = true;
            btnCategorias.Click += btnCategorias_Click;

            btnPlatillos.Location = new Point(87, 77);
            btnPlatillos.Name = "btnPlatillos";
            btnPlatillos.Size = new Size(75, 23);
            btnPlatillos.TabIndex = 1;
            btnPlatillos.Text = "Platillos";
            btnPlatillos.UseVisualStyleBackColor = true;
            btnPlatillos.Click += btnPlatillos_Click;

            btnOrdenes.Location = new Point(87, 106);
            btnOrdenes.Name = "btnOrdenes";
            btnOrdenes.Size = new Size(75, 23);
            btnOrdenes.TabIndex = 2;
            btnOrdenes.Text = "Ordenes";
            btnOrdenes.UseVisualStyleBackColor = true;
            btnOrdenes.Click += btnOrdenes_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(264, 196);
            Controls.Add(btnOrdenes);
            Controls.Add(btnPlatillos);
            Controls.Add(btnCategorias);
            Name = "Form1";
            Text = "Gestor Restaurante";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCategorias;
        private Button btnPlatillos;
        private Button btnOrdenes;
    }
}
