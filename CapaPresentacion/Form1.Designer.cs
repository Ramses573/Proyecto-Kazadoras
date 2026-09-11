namespace CapaPresentacion
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            gestionarUsuariosToolStripMenuItem = new ToolStripMenuItem();
            gestionarChoferesToolStripMenuItem = new ToolStripMenuItem();
            gestionarToolStripMenuItem = new ToolStripMenuItem();
            autobusesToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            revisionesToolStripMenuItem = new ToolStripMenuItem();
            consultasToolStripMenuItem = new ToolStripMenuItem();
            verRevisionesToolStripMenuItem = new ToolStripMenuItem();
            verBusAsignadoToolStripMenuItem = new ToolStripMenuItem();
            miPerfilToolStripMenuItem = new ToolStripMenuItem();
            verMisDatosToolStripMenuItem = new ToolStripMenuItem();
            acercaDeToolStripMenuItem = new ToolStripMenuItem();
            acercaDeToolStripMenuItem1 = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.FromArgb(96, 63, 129);
            menuStrip1.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.ForeColor = Color.White;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, usuariosToolStripMenuItem, autobusesToolStripMenuItem, consultasToolStripMenuItem, miPerfilToolStripMenuItem, acercaDeToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(6, 3, 0, 3);
            menuStrip1.RenderMode = ToolStripRenderMode.Professional;
            menuStrip1.Size = new Size(1280, 31);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { salirToolStripMenuItem });
            archivoToolStripMenuItem.ForeColor = Color.White;
            archivoToolStripMenuItem.Image = Properties.Resources.folder__1_;
            archivoToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(98, 25);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Image = Properties.Resources.logout__1_;
            salirToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(130, 26);
            salirToolStripMenuItem.Text = "Salir";
            salirToolStripMenuItem.Click += salirToolStripMenuItem_Click;
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { gestionarUsuariosToolStripMenuItem, gestionarChoferesToolStripMenuItem, gestionarToolStripMenuItem });
            usuariosToolStripMenuItem.ForeColor = Color.White;
            usuariosToolStripMenuItem.Image = Properties.Resources.person;
            usuariosToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new Size(103, 25);
            usuariosToolStripMenuItem.Text = "Gestión";
            usuariosToolStripMenuItem.Click += usuariosToolStripMenuItem_Click;
            // 
            // gestionarUsuariosToolStripMenuItem
            // 
            gestionarUsuariosToolStripMenuItem.Image = Properties.Resources.profile;
            gestionarUsuariosToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            gestionarUsuariosToolStripMenuItem.Name = "gestionarUsuariosToolStripMenuItem";
            gestionarUsuariosToolStripMenuItem.Size = new Size(224, 26);
            gestionarUsuariosToolStripMenuItem.Text = "Usuarios";
            gestionarUsuariosToolStripMenuItem.Click += gestionarUsuariosToolStripMenuItem_Click;
            // 
            // gestionarChoferesToolStripMenuItem
            // 
            gestionarChoferesToolStripMenuItem.Image = Properties.Resources.driver;
            gestionarChoferesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            gestionarChoferesToolStripMenuItem.Name = "gestionarChoferesToolStripMenuItem";
            gestionarChoferesToolStripMenuItem.Size = new Size(224, 26);
            gestionarChoferesToolStripMenuItem.Text = "Choferes";
            gestionarChoferesToolStripMenuItem.Click += gestionarChoferesToolStripMenuItem_Click;
            // 
            // gestionarToolStripMenuItem
            // 
            gestionarToolStripMenuItem.Image = Properties.Resources.user__1_;
            gestionarToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            gestionarToolStripMenuItem.Name = "gestionarToolStripMenuItem";
            gestionarToolStripMenuItem.Size = new Size(224, 26);
            gestionarToolStripMenuItem.Text = "Socios";
            gestionarToolStripMenuItem.Click += gestionarToolStripMenuItem_Click;
            // 
            // autobusesToolStripMenuItem
            // 
            autobusesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toolStripMenuItem1, revisionesToolStripMenuItem });
            autobusesToolStripMenuItem.ForeColor = Color.White;
            autobusesToolStripMenuItem.Image = Properties.Resources.transport;
            autobusesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            autobusesToolStripMenuItem.Name = "autobusesToolStripMenuItem";
            autobusesToolStripMenuItem.Size = new Size(116, 25);
            autobusesToolStripMenuItem.Text = "Autobuses";
            autobusesToolStripMenuItem.Click += autobusesToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Image = Properties.Resources.bus;
            toolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(236, 26);
            toolStripMenuItem1.Text = "Gestionar Autobuses";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // revisionesToolStripMenuItem
            // 
            revisionesToolStripMenuItem.Image = Properties.Resources.mechanical_gears_;
            revisionesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            revisionesToolStripMenuItem.Name = "revisionesToolStripMenuItem";
            revisionesToolStripMenuItem.Size = new Size(236, 26);
            revisionesToolStripMenuItem.Text = "Revisiones";
            revisionesToolStripMenuItem.Click += revisionesToolStripMenuItem_Click;
            // 
            // consultasToolStripMenuItem
            // 
            consultasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { verRevisionesToolStripMenuItem, verBusAsignadoToolStripMenuItem });
            consultasToolStripMenuItem.ForeColor = Color.White;
            consultasToolStripMenuItem.Image = Properties.Resources.search;
            consultasToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            consultasToolStripMenuItem.Name = "consultasToolStripMenuItem";
            consultasToolStripMenuItem.Size = new Size(111, 25);
            consultasToolStripMenuItem.Text = "Consultas";
            // 
            // verRevisionesToolStripMenuItem
            // 
            verRevisionesToolStripMenuItem.Image = Properties.Resources.search;
            verRevisionesToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            verRevisionesToolStripMenuItem.Name = "verRevisionesToolStripMenuItem";
            verRevisionesToolStripMenuItem.Size = new Size(211, 26);
            verRevisionesToolStripMenuItem.Text = "Ver Revisiones";
            verRevisionesToolStripMenuItem.Click += verRevisionesToolStripMenuItem_Click;
            // 
            // verBusAsignadoToolStripMenuItem
            // 
            verBusAsignadoToolStripMenuItem.Image = Properties.Resources.content_management_system;
            verBusAsignadoToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            verBusAsignadoToolStripMenuItem.Name = "verBusAsignadoToolStripMenuItem";
            verBusAsignadoToolStripMenuItem.Size = new Size(211, 26);
            verBusAsignadoToolStripMenuItem.Text = "Ver Bus Asignado";
            verBusAsignadoToolStripMenuItem.Click += verBusAsignadoToolStripMenuItem_Click;
            // 
            // miPerfilToolStripMenuItem
            // 
            miPerfilToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { verMisDatosToolStripMenuItem });
            miPerfilToolStripMenuItem.ForeColor = Color.White;
            miPerfilToolStripMenuItem.Image = Properties.Resources.user;
            miPerfilToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            miPerfilToolStripMenuItem.Name = "miPerfilToolStripMenuItem";
            miPerfilToolStripMenuItem.Size = new Size(90, 25);
            miPerfilToolStripMenuItem.Text = "Perfil";
            miPerfilToolStripMenuItem.Click += miPerfilToolStripMenuItem_Click;
            // 
            // verMisDatosToolStripMenuItem
            // 
            verMisDatosToolStripMenuItem.Image = Properties.Resources.id_card;
            verMisDatosToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            verMisDatosToolStripMenuItem.Name = "verMisDatosToolStripMenuItem";
            verMisDatosToolStripMenuItem.Size = new Size(211, 26);
            verMisDatosToolStripMenuItem.Text = "Mi Perfil";
            verMisDatosToolStripMenuItem.Click += verMisDatosToolStripMenuItem_Click;
            // 
            // acercaDeToolStripMenuItem
            // 
            acercaDeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { acercaDeToolStripMenuItem1 });
            acercaDeToolStripMenuItem.ForeColor = Color.White;
            acercaDeToolStripMenuItem.Image = Properties.Resources.about_us;
            acercaDeToolStripMenuItem.ImageScaling = ToolStripItemImageScaling.None;
            acercaDeToolStripMenuItem.Name = "acercaDeToolStripMenuItem";
            acercaDeToolStripMenuItem.Size = new Size(88, 25);
            acercaDeToolStripMenuItem.Text = "Ayuda";
            // 
            // acercaDeToolStripMenuItem1
            // 
            acercaDeToolStripMenuItem1.Image = Properties.Resources.info;
            acercaDeToolStripMenuItem1.ImageScaling = ToolStripItemImageScaling.None;
            acercaDeToolStripMenuItem1.Name = "acercaDeToolStripMenuItem1";
            acercaDeToolStripMenuItem1.Size = new Size(163, 26);
            acercaDeToolStripMenuItem1.Text = "Acerca de";
            acercaDeToolStripMenuItem1.Click += acercaDeToolStripMenuItem1_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 724);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1280, 26);
            statusStrip1.TabIndex = 5;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(151, 20);
            toolStripStatusLabel1.Text = "toolStripStatusLabel1";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(100, 20);
            toolStripStatusLabel2.Text = "toolStripStatusLabel2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 750);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Kazadoras - Gestión de Transportes";
            Load += Form1_Load;
            SizeChanged += Form1_SizeChanged;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem gestionarUsuariosToolStripMenuItem;
        private ToolStripMenuItem gestionarChoferesToolStripMenuItem;
        private ToolStripMenuItem gestionarToolStripMenuItem;
        private ToolStripMenuItem autobusesToolStripMenuItem;
        private ToolStripMenuItem revisionesToolStripMenuItem;
        private ToolStripMenuItem miPerfilToolStripMenuItem;
        private ToolStripMenuItem verMisDatosToolStripMenuItem;
        private ToolStripMenuItem verBusAsignadoToolStripMenuItem;
        private ToolStripMenuItem verRevisionesToolStripMenuItem;
        private ToolStripMenuItem acercaDeToolStripMenuItem;
        private ToolStripMenuItem acercaDeToolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem consultasToolStripMenuItem;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormAutobuses autobusesForm = new FormAutobuses();
            AbrirFormularioCentrado(autobusesForm);
        }
    }
}
