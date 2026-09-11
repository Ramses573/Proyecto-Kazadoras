using CapaDatos;
using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class FormAutobuses : Form
    {
        private LogicaAutobuses logicaAutobuses = new LogicaAutobuses();
        private GestorSocios gestorSocios = new GestorSocios();
        private GestorChoferes gestorChoferes = new GestorChoferes();

        public FormAutobuses()
        {
            InitializeComponent();
            this.DoubleBuffered = true; // Suaviza el repintado del formulario
            ConfigurarDataGridView();
            AplicarTema();
        }

        private void FormAutobuses_Load(object sender, EventArgs e)
        {
            CargarCombos();
            CargarAutobuses();
            ConfigurarColumnas();
            var usuario = SesionActual.UsuarioLogueado;


            if (usuario.Rol.Equals("Consultor", StringComparison.OrdinalIgnoreCase))
            {
                btnGuardar.Enabled = false;

                btnEliminar.Enabled = false;
                btn_Modificar.Enabled = false;

            }
        }
        

        private void CargarCombos()
        {
            // Combos más “limpios”
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbChofer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSocio.DropDownStyle = ComboBoxStyle.DropDownList;

            // Tipo
            cmbTipo.Items.Clear();
            cmbTipo.Items.AddRange(new string[] { "Microbus", "Buseta", "Coaster" });
            cmbTipo.SelectedIndex = -1; // en blanco

            // Choferes
            var choferes = gestorChoferes.CargarChoferes() ?? new List<Chofer>();
            cmbChofer.DataSource = null;
            cmbChofer.DataSource = choferes;
            cmbChofer.DisplayMember = "Nombre";
            cmbChofer.ValueMember = "Id";
            cmbChofer.SelectedIndex = -1; // en blanco

            // Socios
            var socios = gestorSocios.ObtenerSocios() ?? new List<Socio>();
            cmbSocio.DataSource = null;
            cmbSocio.DataSource = socios;
            cmbSocio.DisplayMember = "Nombre";
            cmbSocio.ValueMember = "Identificacion";
            cmbSocio.SelectedIndex = -1; // en blanco
        }

        private void CargarAutobuses()
        {
            try
            {
                dgvAutobuses.DataSource = null;
                dgvAutobuses.DataSource = logicaAutobuses.ObtenerTodosAutobuses();
                ConfigurarColumnas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar autobuses: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigo.Text.Trim();
                string placa = txtPlaca.Text.Trim();
                string tipo = cmbTipo.Text; // quedará "" si no hay selección
                string idChofer = cmbChofer.SelectedValue?.ToString() ?? "";
                string idSocio = cmbSocio.SelectedValue?.ToString() ?? "";

                Autobuses nuevo = new Autobuses(codigo, placa, tipo, idChofer, idSocio);

                logicaAutobuses.RegistrarAutobus(nuevo);

                MessageBox.Show("Autobús guardado exitosamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarAutobuses();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Modificar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigo.Text.Trim();
                string placa = txtPlaca.Text.Trim();
                string tipo = cmbTipo.Text;
                string idChofer = cmbChofer.SelectedValue?.ToString() ?? "";
                string idSocio = cmbSocio.SelectedValue?.ToString() ?? "";

                if (MessageBox.Show("¿Está seguro de modificar este autobús?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    Autobuses modificado = new Autobuses(codigo, placa, tipo, idChofer, idSocio);

                    logicaAutobuses.ActualizarAutobus(modificado);

                    MessageBox.Show("Autobús modificado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarAutobuses();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                string codigo = txtCodigo.Text.Trim();

                if (string.IsNullOrEmpty(codigo))
                {
                    MessageBox.Show("Debe seleccionar un autobús para eliminar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show("¿Está seguro de eliminar este autobús?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    logicaAutobuses.EliminarAutobus(codigo);

                    MessageBox.Show("Autobús eliminado exitosamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarAutobuses();
                    LimpiarFormulario();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvAutobuses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Autobuses seleccionado = (Autobuses)dgvAutobuses.Rows[e.RowIndex].DataBoundItem;
                txtCodigo.Text = seleccionado.codigo;
                txtPlaca.Text = seleccionado.placa;
                cmbTipo.Text = seleccionado.Tipo;
                cmbChofer.SelectedValue = seleccionado.IdChofer;
                cmbSocio.SelectedValue = seleccionado.IdSocio;
            }
        }

        private void LimpiarFormulario()
        {
            txtCodigo.Clear();
            txtPlaca.Clear();
            cmbTipo.SelectedIndex = -1;   // en blanco
            cmbChofer.SelectedIndex = -1; // en blanco
            cmbSocio.SelectedIndex = -1;  // en blanco
            txtCodigo.Focus();
        }

        private void ConfigurarColumnas()
        {
            // Ajustar encabezados amigables y ocultar IDs
            if (dgvAutobuses.Columns.Contains("IdChofer"))
                dgvAutobuses.Columns["IdChofer"].Visible = false;

            if (dgvAutobuses.Columns.Contains("IdSocio"))
                dgvAutobuses.Columns["IdSocio"].Visible = false;

            if (dgvAutobuses.Columns.Contains("NombreChofer"))
                dgvAutobuses.Columns["NombreChofer"].HeaderText = "Chofer";

            if (dgvAutobuses.Columns.Contains("NombreSocio"))
                dgvAutobuses.Columns["NombreSocio"].HeaderText = "Socio";
        }

        private void ConfigurarDataGridView()
        {
            // Estilo y comportamiento general
            dgvAutobuses.AllowUserToAddRows = false;
            dgvAutobuses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAutobuses.ReadOnly = true;

            // Apariencia moderna
            dgvAutobuses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAutobuses.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgvAutobuses.RowHeadersVisible = false;
            dgvAutobuses.BackgroundColor = Color.White;
            dgvAutobuses.BorderStyle = BorderStyle.None;
            dgvAutobuses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAutobuses.GridColor = Color.Gainsboro;

            // Tipografía y colores
            dgvAutobuses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvAutobuses.ColumnHeadersDefaultCellStyle.BackColor = Color.Navy;
            dgvAutobuses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAutobuses.EnableHeadersVisualStyles = false;

            dgvAutobuses.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvAutobuses.DefaultCellStyle.BackColor = Color.White;
            dgvAutobuses.DefaultCellStyle.ForeColor = Color.Black;
            dgvAutobuses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dgvAutobuses.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgvAutobuses.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);

            // Suavizar el dibujado del grid
            try
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(dgvAutobuses, true, null);
            }
            catch { /* Ignorar si no está disponible */ }
        }

        private void AplicarTema()
        {
            // Fondo y fuente del formulario
            this.BackColor = Color.WhiteSmoke;
            this.BackgroundImage = null;
            this.Font = new Font("Segoe UI", 9F);

            foreach (Label label in Controls.OfType<Label>())
            {
                label.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                label.ForeColor = Color.FromArgb(51, 51, 51);
            }

            // Botones planos con color de énfasis
            void EstilizarBoton(Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = Color.FromArgb(0, 120, 215);
                b.BackColor = Color.FromArgb(239, 246, 255);
                b.ForeColor = Color.FromArgb(0, 70, 140);
                b.Cursor = Cursors.Hand;
                b.Padding = new Padding(6, 4, 6, 4);
            }

            if (btnGuardar != null) EstilizarBoton(btnGuardar);
            if (btn_Modificar != null) EstilizarBoton(btn_Modificar);
            if (btnEliminar != null) EstilizarBoton(btnEliminar);

            btnGuardar.BackColor = Color.FromArgb(96, 63, 129);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnEliminar.BackColor = Color.FromArgb(192, 57, 43);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatAppearance.BorderSize = 0;

            // ToolTips útiles
            var tips = new ToolTip
            {
                AutomaticDelay = 200,
                AutoPopDelay = 8000,
                InitialDelay = 300,
                ReshowDelay = 100
            };
            tips.SetToolTip(btnGuardar, "Guardar autobús");
            tips.SetToolTip(btn_Modificar, "Modificar autobús seleccionado");
            tips.SetToolTip(btnEliminar, "Eliminar autobús seleccionado");

            tips.SetToolTip(txtCodigo, "Código único del autobús");
            tips.SetToolTip(txtPlaca, "Placa (ej.: ABC-123 o ABC-1234)");
            tips.SetToolTip(cmbTipo, "Tipo de autobús");
            tips.SetToolTip(cmbChofer, "Chofer asignado");
            tips.SetToolTip(cmbSocio, "Socio propietario");
            tips.SetToolTip(dgvAutobuses, "Listado de autobuses");
        }
    }
}
