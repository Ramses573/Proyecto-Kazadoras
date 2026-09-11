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
    public partial class FormPerfil : Form
    {

        public FormPerfil()
        {
            InitializeComponent();

            panel2.Anchor = AnchorStyles.Top;
            foreach (Control control in panel2.Controls)
            {
                if (control is TextBox textBox)
                {
                    textBox.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                }
            }

            AutoScroll = true;
            AutoScrollMinSize = new Size(600, 530);
            Resize += FormPerfil_Resize;
            FormPerfil_Resize(this, EventArgs.Empty);
        }

        private void FormPerfil_Resize(object? sender, EventArgs e)
        {
            panel2.Left = Math.Max(20, (ClientSize.Width - panel2.Width) / 2);
            btnGuardar.Left = Math.Max(20, (ClientSize.Width - btnGuardar.Width) / 2);
        }

        private void FormPerfil_Load(object sender, EventArgs e)
        {
            var usuario = SesionActual.UsuarioLogueado;

            txtID.Text = usuario.Identificacion;
            txtNombre.Text = usuario.Nombre;
            txtPrimerApellido.Text = usuario.PrimerApellido;
            txtSegundoApellido.Text = usuario.SegundoApellido;
            txtCorreo.Text = usuario.Correo;
            txtTelefono.Text = usuario.Telefono;
            txtDireccion.Text = usuario.Direccion;



            lbSocio.Visible = false;
            txtSocio.Visible = false;
            lbBus.Visible = false;
            txtIdBus.Visible = false;

            if (usuario is ChoferH chofer)
            {
                lbSocio.Visible = true;
                txtSocio.Visible = true;
                txtSocio.Text = chofer.IdSocio;

                lbBus.Visible = true;
                txtIdBus.Visible = true;
                txtIdBus.Text = chofer.IdBusAsignado;
            }

            txtNombre.ReadOnly = true;
            txtPrimerApellido.ReadOnly = true;
            txtSegundoApellido.ReadOnly = true;
            txtID.ReadOnly = true;


            txtCorreo.ReadOnly = false;
            txtTelefono.ReadOnly = false;
            txtDireccion.ReadOnly = false;


            txtSocio.ReadOnly = true;
            txtIdBus.ReadOnly = true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = SesionActual.UsuarioLogueado;

                
                usuario.Correo = txtCorreo.Text.Trim();
                usuario.Telefono = txtTelefono.Text.Trim();
                usuario.Direccion = txtDireccion.Text.Trim();

                LogicaUsuarios logica = new LogicaUsuarios();
                logica.ActualizarUsuario(usuario);

                MessageBox.Show("Guardado :) ", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error :( : {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
