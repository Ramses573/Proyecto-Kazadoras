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
    public partial class AcercaDe : Form
    {
        public AcercaDe()
        {
            InitializeComponent();
            Resize += AcercaDe_Resize;
            AcercaDe_Resize(this, EventArgs.Empty);
        }

        private void AcercaDe_Resize(object? sender, EventArgs e)
        {
            int bloqueAlto = 400;
            int superior = Math.Max(25, (ClientSize.Height - bloqueAlto) / 2);
            int ancho = ClientSize.Width;

            lblTitulo.SetBounds(0, superior, ancho, 45);
            lblEmpresa.SetBounds(0, superior + 50, ancho, 30);
            pnlLinea.SetBounds(Math.Max(0, (ancho - 400) / 2), superior + 92, Math.Min(400, ancho), 2);
            lblDesarrolladores.SetBounds(0, superior + 115, ancho, 30);
            lblDev1.SetBounds(0, superior + 150, ancho, 25);
            lblDev2.SetBounds(0, superior + 178, ancho, 25);
            lblTecnologias.SetBounds(0, superior + 220, ancho, 30);
            lblTech.SetBounds(0, superior + 255, ancho, 25);
            lblVersion.SetBounds(0, superior + 350, ancho, 20);
        }
    }
}
