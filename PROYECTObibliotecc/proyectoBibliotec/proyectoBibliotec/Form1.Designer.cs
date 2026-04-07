namespace ProyectoBibliotec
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

        #region Código generado por el Diseñador de Windows Forms

        private void InitializeComponent()
        {
            txtID = new TextBox();
            txtTitulo = new TextBox();
            txtAutor = new TextBox();
            txtEditorial = new TextBox();
            cmbCategoria = new ComboBox();
            chkDisponible = new CheckBox();
            dgvLibros = new DataGridView();
            btnNuevo = new Button();
            btnGrabar = new Button();
            btnCancelar = new Button();
            btnEliminar = new Button();
            btnImprimir = new Button();
            btnSalir = new Button();
            lblID = new Label();
            lblTitulo = new Label();
            lblAutor = new Label();
            lblEditorial = new Label();
            lblCategoria = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLibros).BeginInit();
            SuspendLayout();
          
            txtID.Location = new Point(112, 147);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 23);
            txtID.TabIndex = 0;
            txtID.KeyPress += txtID_KeyPress;
          

            txtTitulo.Location = new Point(112, 187);
            txtTitulo.Name = "txtTitulo";
            txtTitulo.Size = new Size(250, 23);
            txtTitulo.TabIndex = 1;
             

            txtAutor.Location = new Point(112, 227);
            txtAutor.Name = "txtAutor";
            txtAutor.Size = new Size(250, 23);
            txtAutor.TabIndex = 2;
            
           
            txtEditorial.Location = new Point(112, 267);
            txtEditorial.Name = "txtEditorial";
            txtEditorial.Size = new Size(250, 23);
            txtEditorial.TabIndex = 3;
            
    
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Location = new Point(112, 307);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(250, 23);
            cmbCategoria.TabIndex = 4;
            
            
            chkDisponible.AutoSize = true;
            chkDisponible.Location = new Point(112, 347);
            chkDisponible.Name = "chkDisponible";
            chkDisponible.Size = new Size(82, 19);
            chkDisponible.TabIndex = 5;
            chkDisponible.Text = "Disponible";
            chkDisponible.UseVisualStyleBackColor = true;
            
         
            dgvLibros.BackgroundColor = SystemColors.Control;
            dgvLibros.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLibros.Location = new Point(12, 433);
            dgvLibros.Name = "dgvLibros";
            dgvLibros.Size = new Size(618, 138);
            dgvLibros.TabIndex = 6;
            dgvLibros.CellClick += dgvLibros_CellClick;
            

            
            btnNuevo.BackColor = Color.Teal;
            btnNuevo.FlatStyle = FlatStyle.Popup;
            btnNuevo.ForeColor = Color.White;
            btnNuevo.Location = new Point(540, 87);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(90, 30);
            btnNuevo.TabIndex = 7;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            btnNuevo.Click += btnNuevo_Click;
            
            

            btnGrabar.BackColor = Color.Teal;
            btnGrabar.FlatStyle = FlatStyle.Popup;
            btnGrabar.ForeColor = Color.White;
            btnGrabar.Location = new Point(540, 137);
            btnGrabar.Name = "btnGrabar";
            btnGrabar.Size = new Size(90, 30);
            btnGrabar.TabIndex = 8;
            btnGrabar.Text = "Grabar";
            btnGrabar.UseVisualStyleBackColor = false;
            btnGrabar.Click += btnGrabar_Click;
            

            btnCancelar.BackColor = Color.Teal;
            btnCancelar.FlatStyle = FlatStyle.Popup;
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Location = new Point(540, 191);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 30);
            btnCancelar.TabIndex = 9;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            

            btnEliminar.BackColor = Color.Teal;
            btnEliminar.FlatStyle = FlatStyle.Popup;
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(540, 242);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(90, 30);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            

            btnImprimir.BackColor = Color.Teal;
            btnImprimir.FlatStyle = FlatStyle.Popup;
            btnImprimir.ForeColor = Color.White;
            btnImprimir.Location = new Point(540, 292);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(90, 30);
            btnImprimir.TabIndex = 11;
            btnImprimir.Text = "Imprimir";
            btnImprimir.UseVisualStyleBackColor = false;
            btnImprimir.Click += btnImprimir_Click;
            

            btnSalir.BackColor = Color.Teal;
            btnSalir.FlatStyle = FlatStyle.Popup;
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(540, 342);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(90, 30);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;


            lblID.AutoSize = true;
            lblID.Location = new Point(12, 152);
            lblID.Name = "lblID";
            lblID.Size = new Size(21, 15);
            lblID.TabIndex = 0;
            lblID.Text = "ID:";


            lblTitulo.AutoSize = true;
            lblTitulo.Location = new Point(12, 192);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(41, 15);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "Título:";



            lblAutor.AutoSize = true;
            lblAutor.Location = new Point(12, 232);
            lblAutor.Name = "lblAutor";
            lblAutor.Size = new Size(40, 15);
            lblAutor.TabIndex = 2;
            lblAutor.Text = "Autor:";
           


            lblEditorial.AutoSize = true;
            lblEditorial.Location = new Point(12, 272);
            lblEditorial.Name = "lblEditorial";
            lblEditorial.Size = new Size(53, 15);
            lblEditorial.TabIndex = 3;
            lblEditorial.Text = "Editorial:";


            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(12, 312);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(61, 15);
            lblCategoria.TabIndex = 4;
            lblCategoria.Text = "Categoría:";



            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Teal;
            label1.Location = new Point(12, 26);
            label1.Name = "label1";
            label1.Size = new Size(295, 32);
            label1.TabIndex = 13;
            label1.Text = "GESTIÓN DE BIBLIOTECA";


            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(12, 396);
            label2.Name = "label2";
            label2.Size = new Size(106, 20);
            label2.TabIndex = 14;
            label2.Text = "Lista de libros";
            label2.Click += label2_Click;


            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(12, 97);
            label3.Name = "label3";
            label3.Size = new Size(107, 20);
            label3.TabIndex = 15;
            label3.Text = "Datos de libro";



            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(650, 592);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblID);
            Controls.Add(lblTitulo);
            Controls.Add(lblAutor);
            Controls.Add(lblEditorial);
            Controls.Add(lblCategoria);
            Controls.Add(txtID);
            Controls.Add(txtTitulo);
            Controls.Add(txtAutor);
            Controls.Add(txtEditorial);
            Controls.Add(cmbCategoria);
            Controls.Add(chkDisponible);
            Controls.Add(dgvLibros);
            Controls.Add(btnNuevo);
            Controls.Add(btnGrabar);
            Controls.Add(btnCancelar);
            Controls.Add(btnEliminar);
            Controls.Add(btnImprimir);
            Controls.Add(btnSalir);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            Text = "Gestión de Biblioteca";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLibros).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.TextBox txtEditorial;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.CheckBox chkDisponible;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGrabar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.Label lblEditorial;
        private System.Windows.Forms.Label lblCategoria;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
