namespace CapaPresentacion
{
    partial class FormUsuarios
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
            panel2 = new Panel();
            txtDireccion = new TextBox();
            txtTelefono = new TextBox();
            txtCorreo = new TextBox();
            txtSegundoApellido = new TextBox();
            txtPrimerApellido = new TextBox();
            txtNombre = new TextBox();
            txtId = new TextBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel4 = new Panel();
            cbxSocio = new ComboBox();
            lblSocio = new Label();
            button2 = new Button();
            btnEliminar = new Button();
            btnBuscar = new Button();
            btnGuardar = new Button();
            cbxRol = new ComboBox();
            txtContraseña = new TextBox();
            txtUsuario = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            dgvUsuarios = new DataGridView();
            btnActualizar = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(96, 61, 130);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(1178, 39);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(465, 8);
            label1.Name = "label1";
            label1.Size = new Size(177, 25);
            label1.TabIndex = 0;
            label1.Text = "GESTOR USUARIOS";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(txtDireccion);
            panel2.Controls.Add(txtTelefono);
            panel2.Controls.Add(txtCorreo);
            panel2.Controls.Add(txtSegundoApellido);
            panel2.Controls.Add(txtPrimerApellido);
            panel2.Controls.Add(txtNombre);
            panel2.Controls.Add(txtId);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(12, 49);
            panel2.Name = "panel2";
            panel2.Size = new Size(437, 247);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(159, 215);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(267, 27);
            txtDireccion.TabIndex = 13;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(159, 182);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(267, 27);
            txtTelefono.TabIndex = 12;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(159, 149);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(267, 27);
            txtCorreo.TabIndex = 11;
            // 
            // txtSegundoApellido
            // 
            txtSegundoApellido.Location = new Point(159, 116);
            txtSegundoApellido.Name = "txtSegundoApellido";
            txtSegundoApellido.Size = new Size(267, 27);
            txtSegundoApellido.TabIndex = 10;
            // 
            // txtPrimerApellido
            // 
            txtPrimerApellido.Location = new Point(159, 79);
            txtPrimerApellido.Name = "txtPrimerApellido";
            txtPrimerApellido.Size = new Size(267, 27);
            txtPrimerApellido.TabIndex = 9;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(159, 42);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(267, 27);
            txtNombre.TabIndex = 8;
            // 
            // txtId
            // 
            txtId.Location = new Point(159, 7);
            txtId.Name = "txtId";
            txtId.Size = new Size(267, 27);
            txtId.TabIndex = 7;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label8.Location = new Point(3, 206);
            label8.Name = "label8";
            label8.Size = new Size(85, 23);
            label8.TabIndex = 6;
            label8.Text = "Direccion";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label7.Location = new Point(3, 176);
            label7.Name = "label7";
            label7.Size = new Size(78, 23);
            label7.TabIndex = 5;
            label7.Text = "Telefono";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label6.Location = new Point(3, 145);
            label6.Name = "label6";
            label6.Size = new Size(64, 23);
            label6.TabIndex = 4;
            label6.Text = "Correo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label5.Location = new Point(3, 116);
            label5.Name = "label5";
            label5.Size = new Size(154, 23);
            label5.TabIndex = 3;
            label5.Text = "Segundo Apellido";
            label5.Click += label5_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label4.Location = new Point(3, 79);
            label4.Name = "label4";
            label4.Size = new Size(134, 23);
            label4.TabIndex = 2;
            label4.Text = "Primer apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label3.Location = new Point(3, 42);
            label3.Name = "label3";
            label3.Size = new Size(76, 23);
            label3.TabIndex = 1;
            label3.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label2.Location = new Point(3, 11);
            label2.Name = "label2";
            label2.Size = new Size(119, 23);
            label2.TabIndex = 0;
            label2.Text = "Identificacion";
            label2.Click += label2_Click;
            // 
            // panel4
            // 
            panel4.BackColor = Color.FromArgb(96, 61, 130);
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(btnActualizar);
            panel4.Controls.Add(cbxSocio);
            panel4.Controls.Add(lblSocio);
            panel4.Controls.Add(button2);
            panel4.Controls.Add(btnEliminar);
            panel4.Controls.Add(btnBuscar);
            panel4.Controls.Add(btnGuardar);
            panel4.Controls.Add(cbxRol);
            panel4.Controls.Add(txtContraseña);
            panel4.Controls.Add(txtUsuario);
            panel4.Controls.Add(label12);
            panel4.Controls.Add(label11);
            panel4.Controls.Add(label10);
            panel4.Controls.Add(label9);
            panel4.Location = new Point(12, 315);
            panel4.Name = "panel4";
            panel4.Size = new Size(437, 297);
            panel4.TabIndex = 2;
            // 
            // cbxSocio
            // 
            cbxSocio.FormattingEnabled = true;
            cbxSocio.Location = new Point(143, 156);
            cbxSocio.Name = "cbxSocio";
            cbxSocio.Size = new Size(267, 28);
            cbxSocio.TabIndex = 23;
            cbxSocio.SelectedIndexChanged += cbxSocio_SelectedIndexChanged;
            // 
            // lblSocio
            // 
            lblSocio.AutoSize = true;
            lblSocio.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblSocio.ForeColor = SystemColors.ButtonHighlight;
            lblSocio.Location = new Point(3, 156);
            lblSocio.Name = "lblSocio";
            lblSocio.Size = new Size(53, 23);
            lblSocio.TabIndex = 22;
            lblSocio.Text = "Socio";
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.Location = new Point(8, 200);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 21;
            button2.Text = "Limpiar";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.Location = new Point(276, 200);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(94, 29);
            btnEliminar.TabIndex = 20;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += button1_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnBuscar.Location = new Point(152, 200);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 19;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.Black;
            btnGuardar.Location = new Point(152, 245);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 17;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // cbxRol
            // 
            cbxRol.FormattingEnabled = true;
            cbxRol.Location = new Point(143, 117);
            cbxRol.Name = "cbxRol";
            cbxRol.Size = new Size(267, 28);
            cbxRol.TabIndex = 16;
            cbxRol.SelectedIndexChanged += cbxRol_SelectedIndexChanged;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(143, 82);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(267, 27);
            txtContraseña.TabIndex = 15;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(143, 44);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(267, 27);
            txtUsuario.TabIndex = 14;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label12.ForeColor = SystemColors.ButtonHighlight;
            label12.Location = new Point(3, 117);
            label12.Name = "label12";
            label12.Size = new Size(36, 23);
            label12.TabIndex = 9;
            label12.Text = "Rol";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label11.ForeColor = Color.White;
            label11.Location = new Point(3, 86);
            label11.Name = "label11";
            label11.Size = new Size(99, 23);
            label11.TabIndex = 8;
            label11.Text = "Contraseña";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            label10.ForeColor = Color.White;
            label10.Location = new Point(3, 51);
            label10.Name = "label10";
            label10.Size = new Size(70, 23);
            label10.TabIndex = 7;
            label10.Text = "Usuario";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.White;
            label9.Location = new Point(159, 9);
            label9.Name = "label9";
            label9.Size = new Size(110, 23);
            label9.TabIndex = 7;
            label9.Text = "Credenciales";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsuarios.Location = new Point(481, 60);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.RowHeadersWidth = 51;
            dgvUsuarios.Size = new Size(684, 555);
            dgvUsuarios.TabIndex = 3;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellContentClick;
            // 
            // btnActualizar
            // 
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.Location = new Point(276, 245);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(94, 29);
            btnActualizar.TabIndex = 24;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += button1_Click_1;
            // 
            // FormUsuarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 227, 243);
            ClientSize = new Size(1182, 633);
            Controls.Add(dgvUsuarios);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "FormUsuarios";
            Text = "FormUsuarios";
            Load += FormUsuarios_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Panel panel4;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private TextBox txtDireccion;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private TextBox txtSegundoApellido;
        private TextBox txtPrimerApellido;
        private TextBox txtNombre;
        private TextBox txtId;
        private Label label12;
        private Label label11;
        private Label label10;
        private TextBox txtContraseña;
        private TextBox txtUsuario;
        private ComboBox cbxRol;
        private Button btnGuardar;
        private Button btnBuscar;
        private Button btnEliminar;
        private Button button2;
        private DataGridView dgvUsuarios;
        private Label lblSocio;
        private ComboBox cbxSocio;
        private Button btnActualizar;
    }
}