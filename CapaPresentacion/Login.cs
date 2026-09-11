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
    public partial class Login : Form
    {

        private LogicaUsuarios logicaUsuarios;
        public Login()
        {
            InitializeComponent();
            logicaUsuarios = new LogicaUsuarios();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            String nombreUsuario=txtUsuario.Text.Trim();
            String contrasenia=txtContraseña.Text.Trim();
            if (string.IsNullOrEmpty(nombreUsuario) || string.IsNullOrEmpty(contrasenia))
            {
                MessageBox.Show("Debe ingresar usuario y contraseña.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                var usuario = logicaUsuarios.Login(nombreUsuario, contrasenia);

                if (usuario != null)
                {
                    //guarfda el usuario en variable estatica global
                    SesionActual.UsuarioLogueado = usuario;

                    MessageBox.Show($"Bienvenido, {usuario.Nombre} ({usuario.Rol})", "Acceso correcto", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Abrir el formulario principal
                    Form1 frm = new Form1();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al iniciar sesión: {ex.Message}");
            }


        }
    }
}
