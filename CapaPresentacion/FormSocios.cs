using CapaEntidades;
using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace CapaPresentacion
{
    public partial class FormSocios : Form
    {

        private LogicaSocio logicaSocio;

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;


        public FormSocios()
        {
            InitializeComponent();
            logicaSocio = new LogicaSocio();
            ConfigurarDataGridView();
            CargarSocios();

            this.FormBorderStyle = FormBorderStyle.None;
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvSocios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSocios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1100, 620);
            Resize += FormSocios_Resize;
            FormSocios_Resize(this, EventArgs.Empty);
            AjustarBotones();
        }

        private void FormSocios_Resize(object? sender, EventArgs e)
        {
            label1.Left = Math.Max(12, (panel1.ClientSize.Width - label1.Width) / 2);
        }

        private void AjustarBotones()
        {
            int ancho = 105;
            int alto = 38;
            int separacion = 10;
            int x = 22;
            int yPrimeraFila = 344;
            int ySegundaFila = 400;

            btnLimpiar.SetBounds(x, yPrimeraFila, ancho, alto);
            btnGuardar.SetBounds(x + ancho + separacion, yPrimeraFila, ancho, alto);
            btnActualizar.SetBounds(x + (ancho + separacion) * 2, yPrimeraFila, ancho, alto);
            btnBuscar.SetBounds(x + ancho + separacion, ySegundaFila, ancho, alto);
            btnBorrar.SetBounds(x + (ancho + separacion) * 2, ySegundaFila, ancho, alto);

            foreach (Button button in new[] { btnLimpiar, btnGuardar, btnActualizar, btnBuscar, btnBorrar })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 1;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
            }

            btnGuardar.BackColor = Color.FromArgb(96, 63, 129);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnBorrar.BackColor = Color.FromArgb(192, 57, 43);
            btnBorrar.ForeColor = Color.White;
            btnBorrar.FlatAppearance.BorderSize = 0;
        }

        private void FormSocios_Load(object sender, EventArgs e)
        {
            var usuario = SesionActual.UsuarioLogueado;
            

            if (usuario.Rol.Equals("Consultor", StringComparison.OrdinalIgnoreCase))
            {
                btnGuardar.Enabled = false;
                btnActualizar.Enabled = false;
                btnBorrar.Enabled = false;
            }
        }

        private void FormSocios_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }













        private void dvgSocios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)//guardar boton
        {
            try
            {
                if (!ValidarCamposFormulario())
                    return;

                Socio nuevoSocio = new Socio
                {
                    Identificacion = txtID.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    PrimerApellido = txtPrimerApellido.Text.Trim(),
                    SegundoApellido = txtSegundoApellido.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                logicaSocio.RegistrarSocio(nuevoSocio);

                MessageBox.Show("Socio registrado exitosamente", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarSocios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarCamposFormulario())
                    return;

                if (txtID.Enabled)//si esta disponible es por que no se ha buscado
                {
                    MessageBox.Show("Debe buscar un socio primero para actualizar", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Socio socioActualizado = new Socio
                {
                    Identificacion = txtID.Text.Trim(),
                    Nombre = txtNombre.Text.Trim(),
                    PrimerApellido = txtPrimerApellido.Text.Trim(),
                    SegundoApellido = txtSegundoApellido.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim()
                };

                logicaSocio.ActualizarSocio(socioActualizado);

                MessageBox.Show("Socio actualizado exitosamente", "Éxito",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimpiarFormulario();
                CargarSocios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))// si esta vacio advertencia
                {
                    MessageBox.Show("Ingrese una identificación para buscar", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Socio socio = logicaSocio.BuscarSocio(txtID.Text.Trim());

                if (socio != null)
                {

                    txtID.Text = socio.Identificacion;
                    txtNombre.Text = socio.Nombre;
                    txtPrimerApellido.Text = socio.PrimerApellido;
                    txtSegundoApellido.Text = socio.SegundoApellido;
                    txtCorreo.Text = socio.Correo;
                    txtTelefono.Text = socio.Telefono;


                    txtID.Enabled = false;// esto desactiva para modificar la id 

                    MessageBox.Show("Socio encontrado", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("No se encontró ningún socio con esa identificación",
                                  "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvSocios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSocios.Rows[e.RowIndex];

                // Con esto se selecciona una persona en el dgv y los datos se colocan en los txt correspondientes
                txtID.Text = row.Cells["Identificacion"].Value?.ToString() ?? "";
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                txtPrimerApellido.Text = row.Cells["PrimerApellido"].Value?.ToString() ?? "";
                txtSegundoApellido.Text = row.Cells["SegundoApellido"].Value?.ToString() ?? "";
                txtCorreo.Text = row.Cells["Correo"].Value?.ToString() ?? "";
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString() ?? "";

                // Deshabilitar la identificación
                txtID.Enabled = false;
            }
        }

        private void frmSocios_Load(object sender, EventArgs e) //1 BORRAR
        {
            CargarSocios();
        }

        private void dgvSocios_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgvSocios_CellClick(sender, e);
            }
        }

        private void ConfigurarDataGridView()
        {
            dgvSocios.AutoGenerateColumns = false;
            dgvSocios.AllowUserToAddRows = false;
            dgvSocios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;


            dgvSocios.Columns.Clear();


            dgvSocios.Columns.Add("Identificacion", "Identificación");
            dgvSocios.Columns.Add("Nombre", "Nombre");
            dgvSocios.Columns.Add("PrimerApellido", "Primer Apellido");
            dgvSocios.Columns.Add("SegundoApellido", "Segundo Apellido");
            dgvSocios.Columns.Add("Correo", "Correo Electrónico");
            dgvSocios.Columns.Add("Telefono", "Teléfono");


            foreach (DataGridViewColumn columna in dgvSocios.Columns)
            {
                columna.DataPropertyName = columna.Name;
            }
        }

        private void CargarSocios()
        {
            try
            {
                var socios = logicaSocio.ObtenerTodosSocios();
                dgvSocios.DataSource = socios;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar socios: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            txtID.Clear();
            txtNombre.Clear();
            txtPrimerApellido.Clear();
            txtSegundoApellido.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtID.Enabled = true;
            txtID.Focus();
        }

        private bool ValidarCamposFormulario()
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("La identificación es obligatoria", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtID.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPrimerApellido.Text))
            {
                MessageBox.Show("El primer apellido es obligatorio", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrimerApellido.Focus();
                return false;
            }

            return true;
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("Debe buscar un socio primero para eliminar", "Advertencia",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    $"¿Está seguro de eliminar al socio con identificación {txtID.Text}?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    logicaSocio.EliminarSocio(txtID.Text.Trim());

                    MessageBox.Show("Socio eliminado exitosamente", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LimpiarFormulario();
                    CargarSocios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void txtIdentificacion_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solo numeros en la identificacion
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }


}



