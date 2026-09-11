namespace CapaPresentacion
{
    partial class FormRevisiones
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.panelCampos = new System.Windows.Forms.Panel();
            this.lblBus = new System.Windows.Forms.Label();
            this.lblFecha = new System.Windows.Forms.Label();
            this.lblTipo = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.cmbCodigoBus = new System.Windows.Forms.ComboBox();
            this.cmbTipo = new System.Windows.Forms.ComboBox();
            this.cmbResultado = new System.Windows.Forms.ComboBox();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.btnGuardarRevision = new System.Windows.Forms.Button();
            this.btnVerRevisiones = new System.Windows.Forms.Button();
            this.btnFiltrarPorBus = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvRevisiones = new System.Windows.Forms.DataGridView();
            this.panelHeader.SuspendLayout();
            this.panelCampos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevisiones)).BeginInit();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(96, 63, 129);
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 50);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(20, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(214, 28);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "GESTIÓN DE REVISIONES";
            // 
            // panelCampos
            // 
            this.panelCampos.BackColor = System.Drawing.Color.White;
            this.panelCampos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCampos.Controls.Add(this.lblBus);
            this.panelCampos.Controls.Add(this.lblFecha);
            this.panelCampos.Controls.Add(this.lblTipo);
            this.panelCampos.Controls.Add(this.lblResultado);
            this.panelCampos.Controls.Add(this.cmbCodigoBus);
            this.panelCampos.Controls.Add(this.cmbTipo);
            this.panelCampos.Controls.Add(this.cmbResultado);
            this.panelCampos.Controls.Add(this.dtpFecha);
            this.panelCampos.Controls.Add(this.btnGuardarRevision);
            this.panelCampos.Controls.Add(this.btnVerRevisiones);
            this.panelCampos.Controls.Add(this.btnFiltrarPorBus);
            this.panelCampos.Controls.Add(this.btnEliminar);
            this.panelCampos.Controls.Add(this.label5);
            this.panelCampos.Location = new System.Drawing.Point(20, 65);
            this.panelCampos.Name = "panelCampos";
            this.panelCampos.Size = new System.Drawing.Size(340, 290);
            this.panelCampos.TabIndex = 1;
            // 
            // lblBus
            // 
            this.lblBus.AutoSize = true;
            this.lblBus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBus.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.lblBus.Location = new System.Drawing.Point(18, 15);
            this.lblBus.Name = "lblBus";
            this.lblBus.Size = new System.Drawing.Size(75, 23);
            this.lblBus.TabIndex = 0;
            this.lblBus.Text = "Autobús:";
            // 
            // lblFecha
            // 
            this.lblFecha.AutoSize = true;
            this.lblFecha.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFecha.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.lblFecha.Location = new System.Drawing.Point(18, 60);
            this.lblFecha.Name = "lblFecha";
            this.lblFecha.Size = new System.Drawing.Size(56, 23);
            this.lblFecha.TabIndex = 1;
            this.lblFecha.Text = "Fecha:";
            // 
            // lblTipo
            // 
            this.lblTipo.AutoSize = true;
            this.lblTipo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTipo.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.lblTipo.Location = new System.Drawing.Point(18, 105);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Size = new System.Drawing.Size(47, 23);
            this.lblTipo.TabIndex = 2;
            this.lblTipo.Text = "Tipo:";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblResultado.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.lblResultado.Location = new System.Drawing.Point(18, 150);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(88, 23);
            this.lblResultado.TabIndex = 3;
            this.lblResultado.Text = "Resultado:";
            // 
            // cmbCodigoBus
            // 
            this.cmbCodigoBus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCodigoBus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbCodigoBus.FormattingEnabled = true;
            this.cmbCodigoBus.Location = new System.Drawing.Point(120, 12);
            this.cmbCodigoBus.Name = "cmbCodigoBus";
            this.cmbCodigoBus.Size = new System.Drawing.Size(200, 28);
            this.cmbCodigoBus.TabIndex = 4;
            // 
            // cmbTipo
            // 
            this.cmbTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbTipo.FormattingEnabled = true;
            this.cmbTipo.Location = new System.Drawing.Point(120, 100);
            this.cmbTipo.Name = "cmbTipo";
            this.cmbTipo.Size = new System.Drawing.Size(200, 28);
            this.cmbTipo.TabIndex = 5;
            // 
            // cmbResultado
            // 
            this.cmbResultado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbResultado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbResultado.FormattingEnabled = true;
            this.cmbResultado.Location = new System.Drawing.Point(120, 145);
            this.cmbResultado.Name = "cmbResultado";
            this.cmbResultado.Size = new System.Drawing.Size(200, 28);
            this.cmbResultado.TabIndex = 6;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dtpFecha.Location = new System.Drawing.Point(120, 55);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(200, 27);
            this.dtpFecha.TabIndex = 7;
            // 
            // btnGuardarRevision
            // 
            this.btnGuardarRevision.BackColor = System.Drawing.Color.FromArgb(96, 63, 129);
            this.btnGuardarRevision.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarRevision.FlatAppearance.BorderSize = 0;
            this.btnGuardarRevision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarRevision.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardarRevision.ForeColor = System.Drawing.Color.White;
            this.btnGuardarRevision.Location = new System.Drawing.Point(18, 210);
            this.btnGuardarRevision.Name = "btnGuardarRevision";
            this.btnGuardarRevision.Size = new System.Drawing.Size(95, 38);
            this.btnGuardarRevision.TabIndex = 8;
            this.btnGuardarRevision.Text = "Guardar";
            this.btnGuardarRevision.UseVisualStyleBackColor = false;
            this.btnGuardarRevision.Click += this.btnGuardarRevision_Click;
            // 
            // btnVerRevisiones
            // 
            this.btnVerRevisiones.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerRevisiones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerRevisiones.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVerRevisiones.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.btnVerRevisiones.Location = new System.Drawing.Point(123, 210);
            this.btnVerRevisiones.Name = "btnVerRevisiones";
            this.btnVerRevisiones.Size = new System.Drawing.Size(95, 38);
            this.btnVerRevisiones.TabIndex = 9;
            this.btnVerRevisiones.Text = "Cargar";
            this.btnVerRevisiones.UseVisualStyleBackColor = true;
            this.btnVerRevisiones.Click += this.btnVerRevisiones_Click;
            // 
            // btnFiltrarPorBus
            // 
            this.btnFiltrarPorBus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrarPorBus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrarPorBus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFiltrarPorBus.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.btnFiltrarPorBus.Location = new System.Drawing.Point(228, 210);
            this.btnFiltrarPorBus.Name = "btnFiltrarPorBus";
            this.btnFiltrarPorBus.Size = new System.Drawing.Size(95, 38);
            this.btnFiltrarPorBus.TabIndex = 10;
            this.btnFiltrarPorBus.Text = "Filtrar";
            this.btnFiltrarPorBus.UseVisualStyleBackColor = true;
            this.btnFiltrarPorBus.Click += this.btnFiltrarPorBus_Click;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(290, 175);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(45, 38);
            this.btnEliminar.TabIndex = 11;
            this.btnEliminar.Text = "X";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += this.btnEliminar_Click;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(51, 51, 51);
            this.label5.Location = new System.Drawing.Point(18, 257);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(194, 25);
            this.label5.TabIndex = 12;
            this.label5.Text = "Revisiones Registradas";
            // 
            // dgvRevisiones
            // 
            this.dgvRevisiones.AllowUserToAddRows = false;
            this.dgvRevisiones.BackgroundColor = System.Drawing.Color.White;
            this.dgvRevisiones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRevisiones.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRevisiones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevisiones.GridColor = System.Drawing.Color.Gainsboro;
            this.dgvRevisiones.Location = new System.Drawing.Point(20, 370);
            this.dgvRevisiones.Name = "dgvRevisiones";
            this.dgvRevisiones.ReadOnly = true;
            this.dgvRevisiones.RowHeadersVisible = false;
            this.dgvRevisiones.RowTemplate.Height = 29;
            this.dgvRevisiones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRevisiones.Size = new System.Drawing.Size(850, 230);
            this.dgvRevisiones.TabIndex = 2;
            this.dgvRevisiones.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvRevisiones_CellClick);
            // 
            // FormRevisiones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 240, 250);
            this.ClientSize = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.dgvRevisiones);
            this.Controls.Add(this.panelCampos);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormRevisiones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestión de Revisiones";
            this.Load += new System.EventHandler(this.FormRevisiones_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelCampos.ResumeLayout(false);
            this.panelCampos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevisiones)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel panelCampos;
        private System.Windows.Forms.Label lblBus;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.ComboBox cmbCodigoBus;
        private System.Windows.Forms.ComboBox cmbTipo;
        private System.Windows.Forms.ComboBox cmbResultado;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Button btnGuardarRevision;
        private System.Windows.Forms.Button btnVerRevisiones;
        private System.Windows.Forms.Button btnFiltrarPorBus;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView dgvRevisiones;
    }
}
