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
    public partial class FormChoferes : Form
    {
        private LogicaUsuarios logicaUsuarios = new LogicaUsuarios();
        private GestorChoferes gestorChoferes = new GestorChoferes();
        public FormChoferes()
        {
            InitializeComponent();
            BackColor = Color.FromArgb(245, 240, 250);
            Font = new Font("Segoe UI", 9F);
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            ConfigurarDataGridView();
            ConfigurarBotones();
            Resize += FormChoferes_Resize;
            AutoScroll = true;
            AutoScrollMinSize = new Size(648, 603);
            AjustarLayout();
        }

        private void ConfigurarDataGridView()
        {
            dgvChoferes.AllowUserToAddRows = false;
            dgvChoferes.ReadOnly = true;
            dgvChoferes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChoferes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChoferes.RowHeadersVisible = false;
            dgvChoferes.BackgroundColor = Color.White;
            dgvChoferes.BorderStyle = BorderStyle.None;
            dgvChoferes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(48, 63, 159);
            dgvChoferes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvChoferes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvChoferes.EnableHeadersVisualStyles = false;
            dgvChoferes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
        }

        private void ConfigurarBotones()
        {
            foreach (Button button in new[] { btnModificar, btnGuardar, btn_Eliminar })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 1;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
                button.Size = new Size(100, 38);
            }

            btnGuardar.BackColor = Color.FromArgb(96, 63, 129);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btn_Eliminar.BackColor = Color.FromArgb(192, 57, 43);
            btn_Eliminar.ForeColor = Color.White;
            btn_Eliminar.FlatAppearance.BorderSize = 0;
        }

        private void FormChoferes_Resize(object? sender, EventArgs e)
        {
            AjustarLayout();
        }

        private void AjustarLayout()
        {
            int anchoCampo = Math.Min(520, Math.Max(260, ClientSize.Width - 260));
            int xCampo = (ClientSize.Width - anchoCampo) / 2;

            label1.Location = new Point((ClientSize.Width - label1.Width) / 2, 24);
            txtId.Location = new Point(xCampo, 58);
            txtId.Size = new Size(anchoCampo, txtId.Height);

            label2.Location = new Point((ClientSize.Width - label2.Width) / 2, 112);
            txt_Nombre.Location = new Point(xCampo, 146);
            txt_Nombre.Size = new Size(anchoCampo, txt_Nombre.Height);

            int anchoBoton = 100;
            int separacion = 18;
            int anchoBotones = anchoBoton * 3 + separacion * 2;
            int xBotones = (ClientSize.Width - anchoBotones) / 2;
            btnModificar.Location = new Point(xBotones, 205);
            btnModificar.Size = new Size(anchoBoton, btnModificar.Height);
            btnGuardar.Location = new Point(xBotones + anchoBoton + separacion, 205);
            btnGuardar.Size = new Size(anchoBoton, btnGuardar.Height);
            btn_Eliminar.Location = new Point(xBotones + (anchoBoton + separacion) * 2, 205);
            btn_Eliminar.Size = new Size(anchoBoton, btn_Eliminar.Height);

            dgvChoferes.Location = new Point(16, 260);
            dgvChoferes.Size = new Size(Math.Max(300, ClientSize.Width - 32), Math.Max(180, ClientSize.Height - 276));
        }

        private void FormChoferes_Load(object sender, EventArgs e)
        {
            CargarChoferes();
            SincronizarConUsuarios();

            var usuario = SesionActual.UsuarioLogueado;


            if (usuario.Rol.Equals("Consultor", StringComparison.OrdinalIgnoreCase))
            {
                btnGuardar.Enabled = false;
                btnModificar.Enabled = false;
                btn_Eliminar.Enabled = false;
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            string nombre = txt_Nombre.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            Chofer nuevo = new Chofer(id, nombre);

            try
            {
                gestorChoferes.GuardarChofer(nuevo); // crea el chofer y su usuario provisional
                MessageBox.Show("Chofer guardado exitosamente.");
                CargarChoferes();
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar chofer: {ex.Message}");
            }
        }

        
        private void CargarChoferes()
        {
            dgvChoferes.DataSource = null;
            dgvChoferes.DataSource = gestorChoferes.CargarChoferes();
        }
        private void LimpiarFormulario()
        {
            txtId.Clear();
            txt_Nombre.Clear();
        }

        private void dgvChoferes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Chofer seleccionado = (Chofer)dgvChoferes.Rows[e.RowIndex].DataBoundItem;
                txtId.Text = seleccionado.Id;
                txt_Nombre.Text = seleccionado.Nombre;
            }

            // Podés agregar btnModificar_Click y btnEliminar_Click si querés cerrar el CRUD

        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            string nombre = txt_Nombre.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de modificar este chofer?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    Chofer modificado = new Chofer(id, nombre);
                    gestorChoferes.ModificarChofer(modificado);
                    MessageBox.Show("Chofer modificado exitosamente.");
                    CargarChoferes();
                    LimpiarFormulario();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al modificar chofer: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_Eliminar_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Debe seleccionar un chofer para eliminar.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este chofer?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    gestorChoferes.EliminarChofer(id);
                    MessageBox.Show("Chofer eliminado exitosamente.");
                    CargarChoferes();
                    LimpiarFormulario();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar chofer: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void SincronizarConUsuarios()
        {
            try
            {
                LogicaUsuarios logicaUsuarios = new LogicaUsuarios();
                var choferesUsuarios = logicaUsuarios.ObtenerUsuariosPorRol("ChoferH");

                // Asegurarse de que el archivo exista
                

                // Cargar choferes actuales del XML
                var choferesActuales = gestorChoferes.CargarChoferes();

                foreach (var u in logicaUsuarios.ObtenerUsuariosPorRol("ChoferH"))
                {
                    if (!choferesActuales.Any(c => c.Id == u.Identificacion))
                    {
                        Chofer nuevo = new Chofer
                        {
                            Id = u.Identificacion,
                            Nombre = u.Nombre
                        };
                        gestorChoferes.GuardarSoloChofer(nuevo);
                    }
                }

                // Recargar DataGridView
                CargarChoferes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al sincronizar choferes: {ex.Message}");
            }
        }
    }
}
