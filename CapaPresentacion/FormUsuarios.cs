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
    public partial class FormUsuarios : Form

    {
        private LogicaUsuarios logicaUsuarios;
        private string modoActual = "Nuevo";
        private string contraseniaOriginal = "";


        public FormUsuarios()
        {
            InitializeComponent();
            logicaUsuarios = new LogicaUsuarios();
            ConfigurarFormulario();
            CargarUsuarios();
            CargarSociosEnComboBox();

            panel1.Dock = DockStyle.Top;
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            AutoScroll = true;
            AutoScrollMinSize = new Size(1182, 633);
            Resize += FormUsuarios_Resize;
            FormUsuarios_Resize(this, EventArgs.Empty);
            AjustarBotones();
        }

        private void FormUsuarios_Resize(object? sender, EventArgs e)
        {
            label1.Left = Math.Max(12, (panel1.ClientSize.Width - label1.Width) / 2);
        }

        private void AjustarBotones()
        {
            int ancho = 100;
            int alto = 34;
            int separacion = 10;
            int x = 18;
            int yPrimeraFila = 198;
            int ySegundaFila = 242;

            button2.SetBounds(x, yPrimeraFila, ancho, alto);
            btnBuscar.SetBounds(x + ancho + separacion, yPrimeraFila, ancho, alto);
            btnEliminar.SetBounds(x + (ancho + separacion) * 2, yPrimeraFila, ancho, alto);
            btnGuardar.SetBounds(x + ancho + 5, ySegundaFila, ancho, alto);
            btnActualizar.SetBounds(x + (ancho + separacion) * 2 - 5, ySegundaFila, ancho, alto);

            foreach (Button button in new[] { button2, btnBuscar, btnEliminar, btnGuardar, btnActualizar })
            {
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 1;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                button.Cursor = Cursors.Hand;
            }

            btnGuardar.BackColor = Color.FromArgb(96, 63, 129);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnEliminar.BackColor = Color.FromArgb(192, 57, 43);
            btnEliminar.ForeColor = Color.White;
            btnEliminar.FlatAppearance.BorderSize = 0;
        }

        private void ConfigurarFormulario()
        {

            cbxRol.Items.AddRange(new string[] { "Administrador", "Consultor", "ChoferH" });
            cbxRol.SelectedIndex = 0;


            ConfigurarDataGridView();


            ActualizarInfoRol();
        }

        private void ConfigurarDataGridView() // esto es para agregar columnas 
        {
            dgvUsuarios.AutoGenerateColumns = false;
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Columns.Clear();


            dgvUsuarios.Columns.Add("Identificacion", "Identificación");
            dgvUsuarios.Columns.Add("Nombre", "Nombre");
            dgvUsuarios.Columns.Add("PrimerApellido", "Primer Apellido");
            dgvUsuarios.Columns.Add("Correo", "Correo");
            dgvUsuarios.Columns.Add("Telefono", "Teléfono");
            dgvUsuarios.Columns.Add("Rol", "Rol");
            dgvUsuarios.Columns.Add("NombreUsuario", "Usuario");
            dgvUsuarios.Columns.Add("IdSocio", "ID Socio");
            dgvUsuarios.Columns.Add("IdBusAsignado", "Bus Asignado");

            foreach (DataGridViewColumn columna in dgvUsuarios.Columns)
            {
                columna.DataPropertyName = columna.Name;
            }
        }
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void CargarUsuarios()
        {
            try
            {
                var todosUsuarios = logicaUsuarios.ObtenerTodosUsuarios();


                var lista = todosUsuarios.Select(u => new
                {
                    u.Identificacion,
                    u.Nombre,
                    u.PrimerApellido,
                    u.Telefono,
                    u.Correo,
                    u.Direccion,
                    u.NombreUsuario,
                    u.Rol,
                    IdBusAsignado = (u is ChoferH ch) ? ch.IdBusAsignado : "",
                    IdSocio = (u is ChoferH ch2) ? ch2.IdSocio : ""
                }).ToList();

                dgvUsuarios.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario() //metodo para limpiar formularios
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrimerApellido.Clear();
            txtSegundoApellido.Clear();
            txtCorreo.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            txtUsuario.Clear();
            txtContraseña.Clear();
            cbxRol.SelectedIndex = 0;

            txtId.Enabled = true;
            modoActual = "Nuevo";
            btnGuardar.Text = "Guardar Usuario";
            txtId.Focus();
        }

        private bool ValidarFormulario()
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("La identificación es obligatoria", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtId.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPrimerApellido.Text))
            {
                MessageBox.Show("El primer apellido es obligatorio", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrimerApellido.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtCorreo.Text))
            {
                MessageBox.Show("El correo electrónico es obligatorio", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCorreo.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtTelefono.Text))
            {
                MessageBox.Show("El teléfono es obligatorio", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtUsuario.Text))
            {
                MessageBox.Show("El nombre de usuario es obligatorio", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsuario.Focus();
                return false;
            }


            if (modoActual == "Nuevo" && string.IsNullOrEmpty(txtContraseña.Text))
            {
                MessageBox.Show("La contraseña es obligatoria para nuevos usuarios", "Validacion",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContraseña.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                if (modoActual != "Nuevo")
                {
                    button1_Click_1(sender, e);
                    return;
                }

                bool esChofer = string.Equals(cbxRol.SelectedItem?.ToString(), "Chofer", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(cbxRol.SelectedItem?.ToString(), "ChoferH", StringComparison.OrdinalIgnoreCase);

                if (modoActual == "Nuevo")
                {
                    if (esChofer)
                    {
                        if (cbxSocio.SelectedItem == null)
                        {
                            MessageBox.Show("Debe seleccionar un socio para el chofer", "Validación",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            cbxSocio.Focus();
                            return;
                        }

                        ChoferH nuevoChofer = new ChoferH
                        {
                            Identificacion = txtId.Text.Trim(),
                            Nombre = txtNombre.Text.Trim(),
                            PrimerApellido = txtPrimerApellido.Text.Trim(),
                            SegundoApellido = txtSegundoApellido.Text.Trim(),
                            Correo = txtCorreo.Text.Trim(),
                            Telefono = txtTelefono.Text.Trim(),
                            Direccion = txtDireccion.Text.Trim(),
                            NombreUsuario = txtUsuario.Text.Trim(),
                            Contrasenia = txtContraseña.Text.Trim(),
                            Rol = "ChoferH",
                            IdSocio = cbxSocio.SelectedValue?.ToString() ?? "",
                            IdBusAsignado = logicaUsuarios.BuscarUsuario(txtId.Text.Trim()) is ChoferH anterior
                                ? anterior.IdBusAsignado
                                : ""
                        };

                        logicaUsuarios.ValidarContrasenia(nuevoChofer.Contrasenia);
                        logicaUsuarios.ValidarUsuario(nuevoChofer);
                        logicaUsuarios.RegistrarUsuario(nuevoChofer);

                        // Sincronizar con Choferes.xml
                        SincronizarChoferEnXml(nuevoChofer);

                        MessageBox.Show("Chofer registrado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        Usuario nuevoUsuario = new Usuario
                        {
                            Identificacion = txtId.Text.Trim(),
                            Nombre = txtNombre.Text.Trim(),
                            PrimerApellido = txtPrimerApellido.Text.Trim(),
                            SegundoApellido = txtSegundoApellido.Text.Trim(),
                            Correo = txtCorreo.Text.Trim(),
                            Telefono = txtTelefono.Text.Trim(),
                            Direccion = txtDireccion.Text.Trim(),
                            NombreUsuario = txtUsuario.Text.Trim(),
                            Contrasenia = txtContraseña.Text.Trim(),
                            Rol = cbxRol.SelectedItem?.ToString()
                        };

                        logicaUsuarios.RegistrarUsuario(nuevoUsuario);
                        MessageBox.Show("Usuario registrado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    if (esChofer)
                    {
                        ChoferH choferActualizado = new ChoferH
                        {
                            Identificacion = txtId.Text.Trim(),
                            Nombre = txtNombre.Text.Trim(),
                            PrimerApellido = txtPrimerApellido.Text.Trim(),
                            SegundoApellido = txtSegundoApellido.Text.Trim(),
                            Correo = txtCorreo.Text.Trim(),
                            Telefono = txtTelefono.Text.Trim(),
                            Direccion = txtDireccion.Text.Trim(),
                            NombreUsuario = txtUsuario.Text.Trim(),
                            Contrasenia = string.IsNullOrEmpty(txtContraseña.Text) ? contraseniaOriginal : txtContraseña.Text.Trim(),
                            Rol = "ChoferH",
                            IdSocio = cbxSocio.SelectedValue?.ToString() ?? "",
                            IdBusAsignado = ""
                        };

                        logicaUsuarios.ActualizarUsuario(choferActualizado);
                        SincronizarChoferEnXml(choferActualizado);

                        MessageBox.Show("Chofer actualizado exitosamente", "Éxito",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el usuario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CargarUsuarios();
        }

        private void button1_Click(object sender, EventArgs e) //boton eliminar
        {
            try
            {
                if (string.IsNullOrEmpty(txtId.Text))
                {
                    MessageBox.Show("Primero busque un usuario para eliminar",
                        "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    $"¿Esta seguro de eliminar al usuario {txtNombre.Text}?",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    string idUsuario = txtId.Text.Trim();

                    logicaUsuarios.EliminarUsuario(idUsuario);

                    MessageBox.Show("Usuario eliminado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    LimpiarFormulario();

                    
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtId.Text))
            {
                MessageBox.Show("Ingrese una identificación para buscar", "Advertencia",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Usuario usuario = logicaUsuarios.BuscarUsuario(txtId.Text.Trim());

            if (usuario is ChoferH chofer)
            {
                LlenarFormularioConUsuario(chofer);
                modoActual = "Editar";
                btnGuardar.Text = "Actualizar Usuario";
                txtId.Enabled = false;
                MessageBox.Show("Chofer encontrado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (usuario != null)
            {
                LlenarFormularioConUsuario(usuario);
                modoActual = "Editar";
                btnGuardar.Text = "Actualizar Usuario";
                txtId.Enabled = false;
                MessageBox.Show("Usuario encontrado", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No se encontró un usuario con esa identificación", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void LlenarFormularioConUsuario(Usuario usuario)
        {
            txtId.Text = usuario.Identificacion;
            txtNombre.Text = usuario.Nombre;
            txtPrimerApellido.Text = usuario.PrimerApellido;
            txtSegundoApellido.Text = usuario.SegundoApellido;
            txtCorreo.Text = usuario.Correo;
            txtTelefono.Text = usuario.Telefono;
            txtDireccion.Text = usuario.Direccion;
            txtUsuario.Text = usuario.NombreUsuario;

            txtContraseña.Text = "";
            txtContraseña.PlaceholderText = "Dejar vacío para mantener actual";

            contraseniaOriginal = usuario.Contrasenia;
            cbxRol.SelectedItem = usuario is ChoferH ? "ChoferH" : usuario.Rol;


            if (usuario is ChoferH chofer)
            {
                cbxSocio.Visible = true;
                lblSocio.Visible = true;


                for (int i = 0; i < cbxSocio.Items.Count; i++)
                {
                    var item = (Socio)cbxSocio.Items[i];
                    if (item.Identificacion == chofer.IdSocio)
                    {
                        cbxSocio.SelectedIndex = i;
                        break;
                    }
                }


            }
            else
            {
                cbxSocio.SelectedIndex = -1;
                cbxSocio.Visible = false;
                lblSocio.Visible = false;
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsuarios.Rows[e.RowIndex];

                // Buscar el usuario completo por identificacion
                string identificacion = row.Cells["Identificacion"].Value?.ToString();
                if (!string.IsNullOrEmpty(identificacion))
                {
                    Usuario usuario = logicaUsuarios.BuscarUsuario(identificacion);
                    if (usuario != null)
                    {
                        LlenarFormularioConUsuario(usuario);
                        modoActual = "Editar";
                        btnGuardar.Text = "Actualizar Usuario";
                        txtId.Enabled = false;
                    }
                }
            }
        }

        private void cbxRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarInfoRol();
        }

        private void ActualizarInfoRol()
        {
            string rol = cbxRol.SelectedItem?.ToString();
            string info = "";

            switch (rol)
            {
                case "Administrador":
                    info = "Puede realizar todas las operaciones del sistema";
                    cbxSocio.Visible = false;
                    lblSocio.Visible = false;
                    break;
                case "Consultor":
                    info = "Solo puede consultar información, no modificar";
                    cbxSocio.Visible = false;
                    lblSocio.Visible = false;
                    break;
                case "ChoferH":
                    info = "Rol Chofer seleccionado";
                    cbxSocio.Visible = true;
                    lblSocio.Visible = true;
                    break;
                default:
                    info = "Seleccione un tipo de usuario";
                    cbxSocio.Visible = false;
                    lblSocio.Visible = false;
                    break;
            }



        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {

        }

        private void CargarSociosEnComboBox()
        {
            try
            {
                var logicaSocios = new LogicaSocio();
                var socios = logicaSocios.ObtenerTodosSocios() ?? new List<Socio>();

                cbxSocio.DataSource = socios;
                cbxSocio.DisplayMember = "NombreCompleto";
                cbxSocio.ValueMember = "Identificacion";
                cbxSocio.SelectedIndex = -1;
                cbxSocio.Visible = false;
                lblSocio.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar socios: {ex.Message}");
            }
        }

        private void cbxSocio_SelectedIndexChanged(object sender, EventArgs e)
        {
            string rol = cbxRol.SelectedItem?.ToString() ?? "";
            bool esChofer = string.Equals(rol, "Chofer", StringComparison.OrdinalIgnoreCase)
                            || string.Equals(rol, "ChoferH", StringComparison.OrdinalIgnoreCase);

            cbxSocio.Visible = esChofer;
            lblSocio.Visible = esChofer;
        }

        private void FormUsuarios_Load(object sender, EventArgs e)
        {
            var usuario = SesionActual.UsuarioLogueado;


            if (usuario.Rol.Equals("Consultor", StringComparison.OrdinalIgnoreCase))
            {
                btnGuardar.Enabled = false;

                btnEliminar.Enabled = false;
                btnActualizar.Enabled = false;

            }
        }

        private void SincronizarChoferEnXml(ChoferH chofer)
        {
            var gestorChoferes = new GestorChoferes();
            var lista = gestorChoferes.CargarChoferes();
            var existente = lista.FirstOrDefault(c => c.Id == chofer.Identificacion);
            if (existente != null)
            {
                existente.Nombre = chofer.Nombre;
                gestorChoferes.ModificarChofer(existente);
            }
            else
            {
                gestorChoferes.GuardarChofer(new Chofer { Id = chofer.Identificacion, Nombre = chofer.Nombre });
            }
        }


        private void EliminarChoferDeXml(string idChofer)
        {
            var gestorChoferes = new GestorChoferes();
            gestorChoferes.EliminarChofer(idChofer);
        }

        private void button1_Click_1(object sender, EventArgs e)//boton actualizar
        {
            try
            {
                if (!ValidarFormulario())
                    return;

                bool esChofer = string.Equals(cbxRol.SelectedItem?.ToString(), "Chofer", StringComparison.OrdinalIgnoreCase)
                                || string.Equals(cbxRol.SelectedItem?.ToString(), "ChoferH", StringComparison.OrdinalIgnoreCase);

                if (esChofer)
                {
                    if (cbxSocio.SelectedItem == null)
                    {
                        MessageBox.Show("Debe seleccionar un socio para el chofer", "Validación",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        cbxSocio.Focus();
                        return;
                    }

                    ChoferH choferActualizado = new ChoferH
                    {
                        Identificacion = txtId.Text.Trim(),
                        Nombre = txtNombre.Text.Trim(),
                        PrimerApellido = txtPrimerApellido.Text.Trim(),
                        SegundoApellido = txtSegundoApellido.Text.Trim(),
                        Correo = txtCorreo.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        NombreUsuario = txtUsuario.Text.Trim(),
                        Contrasenia = string.IsNullOrEmpty(txtContraseña.Text) ? contraseniaOriginal : txtContraseña.Text.Trim(),
                        Rol = "ChoferH",
                        IdSocio = cbxSocio.SelectedValue?.ToString() ?? "",
                            IdBusAsignado = (logicaUsuarios.BuscarUsuario(txtId.Text.Trim()) as ChoferH)?.IdBusAsignado ?? ""
                    };

                    logicaUsuarios.ActualizarUsuario(choferActualizado);
                    SincronizarChoferEnXml(choferActualizado);

                    MessageBox.Show("Chofer actualizado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Usuario usuarioActualizado = new Usuario
                    {
                        Identificacion = txtId.Text.Trim(),
                        Nombre = txtNombre.Text.Trim(),
                        PrimerApellido = txtPrimerApellido.Text.Trim(),
                        SegundoApellido = txtSegundoApellido.Text.Trim(),
                        Correo = txtCorreo.Text.Trim(),
                        Telefono = txtTelefono.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        NombreUsuario = txtUsuario.Text.Trim(),
                        Contrasenia = string.IsNullOrEmpty(txtContraseña.Text) ? contraseniaOriginal : txtContraseña.Text.Trim(),
                        Rol = cbxRol.SelectedItem?.ToString()
                    };

                    logicaUsuarios.ActualizarUsuario(usuarioActualizado);
                    MessageBox.Show("Usuario actualizado exitosamente", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarFormulario();

                CargarUsuarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el usuario: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    
    }
}
