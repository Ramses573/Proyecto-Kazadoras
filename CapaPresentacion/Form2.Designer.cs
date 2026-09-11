namespace CapaPresentacion
{
    partial class FormAutobuses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitulo = new Label();
            panelFormulario = new Panel();
            label1 = new Label();
            txtCodigo = new TextBox();
            label2 = new Label();
            txtPlaca = new TextBox();
            label3 = new Label();
            cmbTipo = new ComboBox();
            label5 = new Label();
            cmbChofer = new ComboBox();
            label4 = new Label();
            cmbSocio = new ComboBox();
            btnGuardar = new Button();
            btn_Modificar = new Button();
            btnEliminar = new Button();
            dgvAutobuses = new DataGridView();
            panelHeader.SuspendLayout();
            panelFormulario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAutobuses).BeginInit();
            SuspendLayout();
            // panelHeader
            panelHeader.BackColor = Color.FromArgb(96, 63, 129);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1100, 50);
            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(18, 12);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "GESTIÓN DE AUTOBUSES";
            // panelFormulario
            panelFormulario.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelFormulario.AutoScroll = true;
            panelFormulario.BackColor = Color.White;
            panelFormulario.BorderStyle = BorderStyle.FixedSingle;
            panelFormulario.Controls.Add(label1);
            panelFormulario.Controls.Add(txtCodigo);
            panelFormulario.Controls.Add(label2);
            panelFormulario.Controls.Add(txtPlaca);
            panelFormulario.Controls.Add(label3);
            panelFormulario.Controls.Add(cmbTipo);
            panelFormulario.Controls.Add(label5);
            panelFormulario.Controls.Add(cmbChofer);
            panelFormulario.Controls.Add(label4);
            panelFormulario.Controls.Add(cmbSocio);
            panelFormulario.Controls.Add(btnGuardar);
            panelFormulario.Controls.Add(btn_Modificar);
            panelFormulario.Controls.Add(btnEliminar);
            panelFormulario.Location = new Point(18, 68);
            panelFormulario.Name = "panelFormulario";
            panelFormulario.Size = new Size(390, 610);
            // labels and fields
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(18, 22);
            label1.Text = "Código:";
            txtCodigo.BorderStyle = BorderStyle.FixedSingle;
            txtCodigo.Location = new Point(125, 18);
            txtCodigo.Size = new Size(240, 27);
            txtCodigo.TabIndex = 1;

            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(18, 77);
            label2.Text = "Placa:";
            txtPlaca.BorderStyle = BorderStyle.FixedSingle;
            txtPlaca.Location = new Point(125, 73);
            txtPlaca.Size = new Size(240, 27);
            txtPlaca.TabIndex = 2;

            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(18, 132);
            label3.Text = "Tipo:";
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.Location = new Point(125, 128);
            cmbTipo.Size = new Size(240, 28);
            cmbTipo.TabIndex = 3;

            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.Location = new Point(18, 187);
            label5.Text = "Chofer:";
            cmbChofer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChofer.Location = new Point(125, 183);
            cmbChofer.Size = new Size(240, 28);
            cmbChofer.TabIndex = 4;

            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(18, 242);
            label4.Text = "Socio:";
            cmbSocio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSocio.Location = new Point(125, 238);
            cmbSocio.Size = new Size(240, 28);
            cmbSocio.TabIndex = 5;

            btnGuardar.BackColor = Color.FromArgb(96, 63, 129);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(18, 305);
            btnGuardar.Size = new Size(108, 38);
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;

            btn_Modificar.Cursor = Cursors.Hand;
            btn_Modificar.FlatStyle = FlatStyle.Flat;
            btn_Modificar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btn_Modificar.Location = new Point(140, 305);
            btn_Modificar.Size = new Size(108, 38);
            btn_Modificar.Text = "Modificar";
            btn_Modificar.UseVisualStyleBackColor = true;
            btn_Modificar.Click += btn_Modificar_Click;

            btnEliminar.BackColor = Color.FromArgb(192, 57, 43);
            btnEliminar.Cursor = Cursors.Hand;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.Location = new Point(262, 305);
            btnEliminar.Size = new Size(103, 38);
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // dgvAutobuses
            dgvAutobuses.AllowUserToAddRows = false;
            dgvAutobuses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAutobuses.BackgroundColor = Color.White;
            dgvAutobuses.BorderStyle = BorderStyle.None;
            dgvAutobuses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAutobuses.Location = new Point(430, 68);
            dgvAutobuses.MultiSelect = false;
            dgvAutobuses.Name = "dgvAutobuses";
            dgvAutobuses.ReadOnly = true;
            dgvAutobuses.RowHeadersVisible = false;
            dgvAutobuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAutobuses.Size = new Size(652, 610);
            dgvAutobuses.TabIndex = 6;
            dgvAutobuses.CellClick += dgvAutobuses_CellClick;
            // FormAutobuses
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 250);
            ClientSize = new Size(1100, 700);
            Controls.Add(dgvAutobuses);
            Controls.Add(panelFormulario);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(700, 500);
            Name = "FormAutobuses";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Autobuses";
            Load += FormAutobuses_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFormulario.ResumeLayout(false);
            panelFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAutobuses).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitulo;
        private Panel panelFormulario;
        private Label label1;
        private TextBox txtCodigo;
        private Label label2;
        private TextBox txtPlaca;
        private Label label3;
        private ComboBox cmbTipo;
        private Label label5;
        private ComboBox cmbChofer;
        private Label label4;
        private ComboBox cmbSocio;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btn_Modificar;
        private DataGridView dgvAutobuses;
    }
}
