using CapaNegocio;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CapaPresentacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is MdiClient)
                {
                    ctrl.BackColor = Color.FromArgb(245, 240, 250);
                    break;
                }
            }

            FormClosed += Form1_FormClosed;
        }

        private void Form1_FormClosed(object? sender, FormClosedEventArgs e)
        {
            Application.ExitThread();
        }

        private void gestionarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSocios sociosForm = new FormSocios();
            AbrirFormularioCentrado(sociosForm);
        }

        private void miPerfilToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            var usuario = SesionActual.UsuarioLogueado;
            if (usuario != null)
            {
                this.Text = $"Kazadoras - Gestión de Transportes | {usuario.Nombre} ({usuario.Rol})";
                toolStripStatusLabel1.Text = $"Bienvenido: {usuario.Nombre} ({usuario.Rol})";
                toolStripStatusLabel2.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

                if (usuario.Rol.Equals("chofer", StringComparison.OrdinalIgnoreCase) ||
                    usuario.Rol.Equals("ChoferH", StringComparison.OrdinalIgnoreCase))
                {
                    usuariosToolStripMenuItem.Visible = false;
                    autobusesToolStripMenuItem.Visible = false;
                }
            }
            else
            {
                MessageBox.Show("No hay sesión activa.");
                this.Close();
            }
        }

        private void AbrirFormularioCentrado(Form childForm)
        {
            childForm.MdiParent = this;
            childForm.StartPosition = FormStartPosition.Manual;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.WindowState = FormWindowState.Maximized;
            childForm.Show();
            childForm.BringToFront();
        }

        private void Form1_SizeChanged(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child.WindowState != FormWindowState.Minimized)
                {
                    child.WindowState = FormWindowState.Maximized;
                }
            }
        }

        private void gestionarUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUsuarios usuariosForm = new FormUsuarios();
            AbrirFormularioCentrado(usuariosForm);
        }

        private void gestionarChoferesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormChoferes choferesForm = new FormChoferes();
            AbrirFormularioCentrado(choferesForm);
        }

        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void autobusesToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void verMisDatosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormPerfil perfilForm = new FormPerfil();
            AbrirFormularioCentrado(perfilForm);
        }

        private void verBusAsignadoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormVerBusAsignado formVerBusAsignado = new FormVerBusAsignado();
            AbrirFormularioCentrado(formVerBusAsignado);
        }

        private void verRevisionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                var form = new FormVerRevisiones();
                AbrirFormularioCentrado(form);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir 'Ver revisiones': " + ex.Message);
            }
        }

        private void revisionesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                FormRevisiones revisionesForm = new FormRevisiones();
                AbrirFormularioCentrado(revisionesForm);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al abrir FormRevisiones: " + ex.Message);
            }
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void acercaDeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            AcercaDe acercaDe = new AcercaDe();
            AbrirFormularioCentrado(acercaDe);
        }
    }
}
