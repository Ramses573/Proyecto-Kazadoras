using System;
using System.Linq;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormVerBusAsignado : Form
    {
        private GestorAutobuses gestorAutobuses;
        private GestorChoferes gestorChoferes;
        private GestorSocios gestorSocios;

        public FormVerBusAsignado()
        {
            InitializeComponent();
            gestorAutobuses = new GestorAutobuses();
            gestorChoferes = new GestorChoferes();
            gestorSocios = new GestorSocios();
            ConfigurarDataGridView();

            dgvBuses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AutoScroll = true;
            AutoScrollMinSize = new Size(750, 520);
            Resize += FormVerBusAsignado_Resize;
            FormVerBusAsignado_Resize(this, EventArgs.Empty);
        }

        private void FormVerBusAsignado_Resize(object? sender, EventArgs e)
        {
            int margen = 30;
            btnBuscar.Left = Math.Max(cmbPersona.Right + 20, ClientSize.Width - btnBuscar.Width - margen);
            cmbPersona.Width = Math.Max(200, btnBuscar.Left - cmbPersona.Left - 20);
            dgvBuses.Location = new Point(margen, 200);
            dgvBuses.Size = new Size(Math.Max(320, ClientSize.Width - margen * 2), Math.Max(220, ClientSize.Height - 230));
        }

        private void FormVerBusAsignado_Load(object sender, EventArgs e)
        {
            var usuario = SesionActual.UsuarioLogueado;
            bool esChofer = usuario is ChoferH ||
                string.Equals(usuario?.Rol, "ChoferH", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(usuario?.Rol, "Chofer", StringComparison.OrdinalIgnoreCase);

            cmbTipo.Items.Clear();
            cmbTipo.Items.Add("Chofer");
            if (!esChofer)
                cmbTipo.Items.Add("Socio");
            cmbTipo.SelectedIndex = esChofer ? 0 : -1;

            if (esChofer)
            {
                label1.Text = "Mi bus:";
                cmbTipo.Enabled = false;
            }

            if (esChofer)
            {
                cmbPersona.Enabled = true;
                label2.Visible = true;
                cmbPersona.Visible = true;
                if (cmbPersona.Items.Count > 0)
                    cmbPersona.SelectedIndex = 0;
            }
            else
            {
                cmbPersona.Enabled = false;
                label2.Visible = false;
                cmbPersona.Visible = false;
            }
        }

        private void ConfigurarDataGridView()
        {
            dgvBuses.AutoGenerateColumns = false;
            dgvBuses.AllowUserToAddRows = false;
            dgvBuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBuses.ReadOnly = true;
            dgvBuses.Columns.Clear();

            dgvBuses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Codigo",
                HeaderText = "Código Bus",
                DataPropertyName = "codigo",
                Width = 120
            });

            dgvBuses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Placa",
                HeaderText = "Placa",
                DataPropertyName = "placa",
                Width = 120
            });

            dgvBuses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                HeaderText = "Tipo",
                DataPropertyName = "Tipo",
                Width = 120
            });

            dgvBuses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreChofer",
                HeaderText = "Chofer Asignado",
                DataPropertyName = "NombreChofer",
                Width = 150
            });

            dgvBuses.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NombreSocio",
                HeaderText = "Socio Propietario",
                DataPropertyName = "NombreSocio",
                Width = 150
            });

            dgvBuses.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvBuses.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Navy;
            dgvBuses.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvBuses.EnableHeadersVisualStyles = false;
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedIndex == -1) return;

            string tipoSeleccionado = cmbTipo.SelectedItem?.ToString() ?? "";
            cmbPersona.Items.Clear();
            cmbPersona.Enabled = true;
            label2.Visible = true;
            cmbPersona.Visible = true;

            if (tipoSeleccionado == "Chofer")
            {
                var usuario = SesionActual.UsuarioLogueado;
                bool esChoferActual = usuario is ChoferH ||
                    string.Equals(usuario?.Rol, "ChoferH", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(usuario?.Rol, "Chofer", StringComparison.OrdinalIgnoreCase);
                var choferes = esChoferActual
                    ? gestorChoferes.CargarChoferes().Where(c => c.Id == usuario!.Identificacion)
                    : gestorChoferes.CargarChoferes();
                foreach (var chofer in choferes)
                {
                    cmbPersona.Items.Add($"{chofer.Id} - {chofer.Nombre}");
                }
                label2.Text = "Chofer:";
            }
            else if (tipoSeleccionado == "Socio")
            {
                var socios = gestorSocios.ObtenerSocios();
                foreach (var socio in socios)
                {
                    cmbPersona.Items.Add($"{socio.Identificacion} - {socio.Nombre}");
                }
                label2.Text = "Socio:";
            }

            cmbPersona.SelectedIndex = -1;
            dgvBuses.DataSource = null;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedIndex == -1 || cmbPersona.SelectedIndex == -1)
            {
                MessageBox.Show("Selecciona el tipo y la persona.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tipoSeleccionado = cmbTipo.SelectedItem?.ToString() ?? "";
                string personaSeleccionada = cmbPersona.SelectedItem?.ToString() ?? "";
                string id = personaSeleccionada.Split('-')[0].Trim();

                var usuario = SesionActual.UsuarioLogueado;
                bool esChoferActual = usuario is ChoferH ||
                    string.Equals(usuario?.Rol, "ChoferH", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(usuario?.Rol, "Chofer", StringComparison.OrdinalIgnoreCase);
                if (esChoferActual && !string.Equals(id, usuario!.Identificacion, StringComparison.Ordinal))
                {
                    MessageBox.Show("Solo puede consultar sus propios autobuses.", "Acceso denegado",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var busesAsignados = tipoSeleccionado == "Chofer" 
                    ? gestorAutobuses.ObtenerPorChofer(id) 
                    : gestorAutobuses.ObtenerPorSocio(id);

                dgvBuses.DataSource = busesAsignados;

                if (busesAsignados.Count == 0)
                {
                    MessageBox.Show($"No se encontraron autobuses asignados a este {tipoSeleccionado.ToLower()}.", 
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Se encontraron {busesAsignados.Count} autobús(es) asignado(s).", 
                        "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al buscar autobuses: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
