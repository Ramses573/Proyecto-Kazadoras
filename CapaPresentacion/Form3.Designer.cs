namespace CapaPresentacion
{
    partial class FormChoferes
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
            txtId = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txt_Nombre = new TextBox();
            btnGuardar = new Button();
            dgvChoferes = new DataGridView();
            btnModificar = new Button();
            btn_Eliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvChoferes).BeginInit();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Location = new Point(165, 71);
            txtId.Margin = new Padding(3, 4, 3, 4);
            txtId.Name = "txtId";
            txtId.Size = new Size(283, 27);
            txtId.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(265, 24);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 1;
            label1.Text = "ID del chofer:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(249, 143);
            label2.Name = "label2";
            label2.Size = new Size(138, 20);
            label2.TabIndex = 2;
            label2.Text = "Nombre del chofer:";
            // 
            // txt_Nombre
            // 
            txt_Nombre.Location = new Point(165, 224);
            txt_Nombre.Margin = new Padding(3, 4, 3, 4);
            txt_Nombre.Name = "txt_Nombre";
            txt_Nombre.Size = new Size(283, 27);
            txt_Nombre.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(249, 333);
            btnGuardar.Margin = new Padding(3, 4, 3, 4);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(86, 31);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvChoferes
            // 
            dgvChoferes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChoferes.Location = new Point(3, 384);
            dgvChoferes.Margin = new Padding(3, 4, 3, 4);
            dgvChoferes.Name = "dgvChoferes";
            dgvChoferes.RowHeadersWidth = 51;
            dgvChoferes.Size = new Size(632, 200);
            dgvChoferes.TabIndex = 5;
            dgvChoferes.CellContentClick += dgvChoferes_CellContentClick;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(149, 333);
            btnModificar.Margin = new Padding(3, 4, 3, 4);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(86, 31);
            btnModificar.TabIndex = 6;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btn_Eliminar
            // 
            btn_Eliminar.Location = new Point(408, 333);
            btn_Eliminar.Margin = new Padding(3, 4, 3, 4);
            btn_Eliminar.Name = "btn_Eliminar";
            btn_Eliminar.Size = new Size(86, 31);
            btn_Eliminar.TabIndex = 7;
            btn_Eliminar.Text = "Eliminar";
            btn_Eliminar.UseVisualStyleBackColor = true;
            btn_Eliminar.Click += btn_Eliminar_Click;
            // 
            // FormChoferes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(648, 603);
            Controls.Add(btn_Eliminar);
            Controls.Add(btnModificar);
            Controls.Add(dgvChoferes);
            Controls.Add(btnGuardar);
            Controls.Add(txt_Nombre);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtId);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormChoferes";
            Text = "FormChoferes";
            Load += FormChoferes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvChoferes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtId;
        private Label label1;
        private Label label2;
        private TextBox txt_Nombre;
        private Button btnGuardar;
        private DataGridView dgvChoferes;
        private Button btnModificar;
        private Button btn_Eliminar;
    }
}