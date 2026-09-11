using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System;
using System.Linq;
using System.Windows.Forms;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormVerRevisiones : Form
    {
        private readonly LogicaRevisiones _logica = new LogicaRevisiones();

        public FormVerRevisiones()
        {
            InitializeComponent();
            dgvRevisiones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AutoScroll = true;
            AutoScrollMinSize = new Size(800, 450);
            Resize += FormVerRevisiones_Resize;
            FormVerRevisiones_Resize(this, EventArgs.Empty);
        }

        private void FormVerRevisiones_Resize(object? sender, EventArgs e)
        {
            lblHeader.Left = Math.Max(20, (ClientSize.Width - lblHeader.Width) / 2);
            dgvRevisiones.Location = new Point(30, 70);
            dgvRevisiones.Size = new Size(Math.Max(320, ClientSize.Width - 60), Math.Max(220, ClientSize.Height - 90));
        }

        private void FormVerRevisiones_Load(object sender, EventArgs e)
        {
            lblHeader.Text = "CONSULTA DE REVISIONES";
            ConfigurarDataGridView();
            AplicarEstiloDGV();
            CargarRevisiones();
        }

        private void AplicarEstiloDGV()
        {
            var dgv = dgvRevisiones;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.Gainsboro;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(51, 51, 51);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 51, 51);

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
        }

        private void ConfigurarDataGridView()
        {
            var dgv = dgvRevisiones;
            dgv.AutoGenerateColumns = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Columns.Clear();

            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CodigoBus",
                HeaderText = "Código Bus",
                DataPropertyName = "CodigoBus",
                Width = 140
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                Width = 120
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                HeaderText = "Tipo",
                DataPropertyName = "Tipo",
                Width = 140
            });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Resultado",
                HeaderText = "Resultado",
                DataPropertyName = "Resultado",
                Width = 140
            });

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.EnableHeadersVisualStyles = false;
        }

        private void CargarRevisiones()
        {
            var usuario = SesionActual.UsuarioLogueado;

            List<Revision> revisiones;
            if (usuario is ChoferH ch)
            {
                revisiones = string.IsNullOrWhiteSpace(ch.IdBusAsignado)
                    ? new List<Revision>()
                    : _logica.ObtenerRevisionesPorBus(ch.IdBusAsignado);
            }
            else
            {
                revisiones = _logica.ObtenerTodasRevisiones();
            }

            var lista = revisiones.Select(r => new
            {
                r.CodigoBus,
                Fecha = r.Fecha.ToString("yyyy-MM-dd"),
                r.Tipo,
                r.Resultado
            }).ToList();

            dgvRevisiones.DataSource = lista;
        }
    }
}
