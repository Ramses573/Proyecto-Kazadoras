namespace CapaPresentacion
{
    partial class FormSocios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            btnMinimize = new Button();
            btnMaximize = new Button();
            btnClose = new Button();
            txtNombre = new TextBox();
            txtPrimerApellido = new TextBox();
            txtSegundoApellido = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            panel2 = new Panel();
            btnLimpiar = new Button();
            label7 = new Label();
            txtID = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnBuscar = new Button();
            btnBorrar = new Button();
            btnActualizar = new Button();
            btnGuardar = new Button();
            dgvSocios = new DataGridView();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSocios).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(96, 63, 129);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnMinimize);
            panel1.Controls.Add(btnMaximize);
            panel1.Controls.Add(btnClose);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1182, 48);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(12, 10);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 3;
            label1.Text = "SOCIOS";
            label1.Click += label1_Click;
            // 
            // btnMinimize
            // 
            btnMinimize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatStyle = FlatStyle.Flat;
            btnMinimize.Image = Properties.Resources.minimize_sign;
            btnMinimize.Location = new Point(1046, 4);
            btnMinimize.Name = "btnMinimize";
            btnMinimize.Size = new Size(40, 41);
            btnMinimize.TabIndex = 2;
            btnMinimize.UseVisualStyleBackColor = true;
            btnMinimize.Click += btnMinimize_Click;
            // 
            // btnMaximize
            // 
            btnMaximize.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnMaximize.FlatAppearance.BorderSize = 0;
            btnMaximize.FlatStyle = FlatStyle.Flat;
            btnMaximize.Image = Properties.Resources.maximize;
            btnMaximize.Location = new Point(1092, 4);
            btnMaximize.Name = "btnMaximize";
            btnMaximize.Size = new Size(40, 41);
            btnMaximize.TabIndex = 1;
            btnMaximize.UseVisualStyleBackColor = true;
            btnMaximize.Click += btnMaximize_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Image = Properties.Resources.close__3_;
            btnClose.Location = new Point(1138, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(40, 41);
            btnClose.TabIndex = 0;
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(166, 75);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(220, 27);
            txtNombre.TabIndex = 1;
            // 
            // txtPrimerApellido
            // 
            txtPrimerApellido.Location = new Point(166, 128);
            txtPrimerApellido.Name = "txtPrimerApellido";
            txtPrimerApellido.Size = new Size(220, 27);
            txtPrimerApellido.TabIndex = 2;
            // 
            // txtSegundoApellido
            // 
            txtSegundoApellido.Location = new Point(166, 184);
            txtSegundoApellido.Name = "txtSegundoApellido";
            txtSegundoApellido.Size = new Size(220, 27);
            txtSegundoApellido.TabIndex = 3;
            txtSegundoApellido.TextChanged += textBox1_TextChanged;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(166, 236);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(220, 27);
            txtCorreo.TabIndex = 4;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(166, 287);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(220, 27);
            txtTelefono.TabIndex = 5;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(96, 61, 130);
            panel2.Controls.Add(btnLimpiar);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(txtID);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(btnBuscar);
            panel2.Controls.Add(btnBorrar);
            panel2.Controls.Add(btnActualizar);
            panel2.Controls.Add(btnGuardar);
            panel2.Controls.Add(txtPrimerApellido);
            panel2.Controls.Add(txtTelefono);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(txtCorreo);
            panel2.Controls.Add(txtSegundoApellido);
            panel2.Location = new Point(29, 85);
            panel2.Name = "panel2";
            panel2.Size = new Size(405, 524);
            panel2.TabIndex = 6;
            panel2.Paint += panel2_Paint;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(22, 344);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 39);
            btnLimpiar.TabIndex = 16;
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.White;
            label7.Location = new Point(22, 34);
            label7.Name = "label7";
            label7.Size = new Size(104, 20);
            label7.TabIndex = 15;
            label7.Text = "Identificación";
            label7.Click += label7_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(166, 27);
            txtID.Name = "txtID";
            txtID.Size = new Size(220, 27);
            txtID.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(22, 290);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 13;
            label6.Text = "Telefono";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(22, 236);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 12;
            label5.Text = "Correo";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.White;
            label4.Location = new Point(22, 184);
            label4.Name = "label4";
            label4.Size = new Size(132, 20);
            label4.TabIndex = 11;
            label4.Text = "Segundo Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.White;
            label3.Location = new Point(22, 131);
            label3.Name = "label3";
            label3.Size = new Size(118, 20);
            label3.TabIndex = 10;
            label3.Text = "Primer Apellido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(22, 82);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 7;
            label2.Text = "Nombre";
            label2.Click += label2_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(166, 411);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 39);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "BUSCAR";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnBorrar
            // 
            btnBorrar.Location = new Point(277, 411);
            btnBorrar.Name = "btnBorrar";
            btnBorrar.Size = new Size(109, 39);
            btnBorrar.TabIndex = 8;
            btnBorrar.Text = "ELIMINAR";
            btnBorrar.UseVisualStyleBackColor = true;
            btnBorrar.Click += btnBorrar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(277, 344);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(109, 42);
            btnActualizar.TabIndex = 7;
            btnActualizar.Text = "ACTUALIZAR";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += button2_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(71, 45, 99);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(166, 344);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 42);
            btnGuardar.TabIndex = 6;
            btnGuardar.Text = "GUARDAR";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += button1_Click;
            // 
            // dgvSocios
            // 
            dgvSocios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSocios.Location = new Point(458, 85);
            dgvSocios.Name = "dgvSocios";
            dgvSocios.RowHeadersWidth = 51;
            dgvSocios.Size = new Size(703, 525);
            dgvSocios.TabIndex = 7;
            dgvSocios.CellClick += dgvSocios_CellClick;
            dgvSocios.CellContentClick += dvgSocios_CellContentClick;
            // 
            // FormSocios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 227, 243);
            ClientSize = new Size(1182, 633);
            Controls.Add(dgvSocios);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormSocios";
            Text = "FormSocios";
            Load += FormSocios_Load;
            MouseDown += FormSocios_MouseDown;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSocios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnClose;
        private Button btnMaximize;
        private Button btnMinimize;
        private Label label1;
        private TextBox txtNombre;
        private TextBox txtPrimerApellido;
        private TextBox txtSegundoApellido;
        private TextBox txtCorreo;
        private TextBox txtTelefono;
        private Panel panel2;
        private Button btnBorrar;
        private Button btnActualizar;
        private Button btnGuardar;
        private Label label2;
        private Button btnBuscar;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label6;
        private TextBox txtID;
        private Label label7;
        private Button btnLimpiar;
        private DataGridView dgvSocios;
    }
}