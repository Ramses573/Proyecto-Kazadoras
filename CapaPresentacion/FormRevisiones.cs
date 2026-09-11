using System;
using System.Linq;
using System.Windows.Forms;
using CapaDatos;
using CapaEntidades;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FormRevisiones : Form
    {
        private LogicaRevisiones logicaRevisiones;
        private GestorAutobuses gestorAutobuses;

        public FormRevisiones()
        {
            InitializeComponent();
            logicaRevisiones = new LogicaRevisiones();
            gestorAutobuses = new GestorAutobuses();
            ConfigurarDataGridView();
            AplicarTema();

            dgvRevisiones.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            AutoScroll = true;
            AutoScrollMinSize = new Size(900, 620);
            Resize += FormRevisiones_Resize;
            FormRevisiones_Resize(this, EventArgs.Empty);
            AjustarBotones();
        }

        private void FormRevisiones_Resize(object? sender, EventArgs e)
        {
            int xTabla = panelCampos.Right + 20;
            int anchoTabla = Math.Max(320, ClientSize.Width - xTabla - 20);
            int altoTabla = Math.Max(240, ClientSize.Height - 85);
            dgvRevisiones.Location = new Point(xTabla, 65);
            dgvRevisiones.Size = new Size(anchoTabla, altoTabla);
        }

        private void AjustarBotones()
        {
            int y = 210;
            btnGuardarRevision.SetBounds(14, y, 75, 38);
            btnVerRevisiones.SetBounds(95, y, 75, 38);
            btnFiltrarPorBus.SetBounds(176, y, 75, 38);
            btnEliminar.SetBounds(257, y, 55, 38);

            foreach (Button button in new[] { btnGuardarRevision, btnVerRevisiones, btnFiltrarPorBus, btnEliminar })
            {
                button.Cursor = Cursors.Hand;
                button.FlatStyle = FlatStyle.Flat;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }
        }

        private void FormRevisiones_Load(object sender, EventArgs e)
        {
            CargarCodigosBuses();
            CargarTiposYResultados();
            InicializarControles();
            CargarTodasRevisiones();
            var usuario = SesionActual.UsuarioLogueado;


            if (usuario.Rol.Equals("Consultor", StringComparison.OrdinalIgnoreCase))
            {
                btnVerRevisiones.Enabled = false;

                btnEliminar.Enabled = false;
                btnFiltrarPorBus.Enabled = false;
                btnGuardarRevision.Enabled= false;

            }
        }
        

        private void CargarCodigosBuses()
        {
            var lista = gestorAutobuses.CargarAutobuses();
            cmbCodigoBus.Items.Clear();

            foreach (var bus in lista)
            {
                cmbCodigoBus.Items.Add(bus.codigo);
            }
        }

        private void CargarTiposYResultados()
        {
            cmbTipo.Items.AddRange(new string[] { "Mecanica", "Tecnica", "General" });
            cmbResultado.Items.AddRange(new string[] { "Aprobada", "Rechazada", "Pendiente" });
        }

        private void InicializarControles()
        {
            cmbCodigoBus.SelectedIndex = -1;
            cmbTipo.SelectedIndex = -1;
            cmbResultado.SelectedIndex = -1;

            dtpFecha.Value = DateTime.Today;
            dtpFecha.Format = DateTimePickerFormat.Custom;
            dtpFecha.CustomFormat = "yyyy-MM-dd";

            cmbCodigoBus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbResultado.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ConfigurarDataGridView()
        {
            dgvRevisiones.AutoGenerateColumns = false;
            dgvRevisiones.AllowUserToAddRows = false;
            dgvRevisiones.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRevisiones.ReadOnly = true;
            dgvRevisiones.Columns.Clear();

            dgvRevisiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CodigoBus",
                HeaderText = "Código Bus",
                DataPropertyName = "CodigoBus",
                Width = 120
            });

            dgvRevisiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Fecha",
                HeaderText = "Fecha",
                DataPropertyName = "Fecha",
                Width = 100
            });

            dgvRevisiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tipo",
                HeaderText = "Tipo",
                DataPropertyName = "Tipo",
                Width = 120
            });

            dgvRevisiones.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Resultado",
                HeaderText = "Resultado",
                DataPropertyName = "Resultado",
                Width = 120
            });

            dgvRevisiones.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dgvRevisiones.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.Navy;
            dgvRevisiones.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvRevisiones.EnableHeadersVisualStyles = false;

            dgvRevisiones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevisiones.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            dgvRevisiones.RowHeadersVisible = false;
            dgvRevisiones.BackgroundColor = System.Drawing.Color.White;
            dgvRevisiones.BorderStyle = BorderStyle.None;
            dgvRevisiones.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRevisiones.GridColor = System.Drawing.Color.Gainsboro;

            dgvRevisiones.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            dgvRevisiones.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dgvRevisiones.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dgvRevisiones.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(230, 240, 255);
            dgvRevisiones.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.Black;

            dgvRevisiones.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(248, 248, 248);

            var colFecha = (DataGridViewTextBoxColumn)dgvRevisiones.Columns["Fecha"];
            colFecha.DefaultCellStyle.Format = "yyyy-MM-dd";
            colFecha.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            try
            {
                typeof(DataGridView)
                    .GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(dgvRevisiones, true, null);
            }
            catch { }
        }

        private void AplicarTema()
        {
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.Font = new System.Drawing.Font("Segoe UI", 9F);

            void EstilizarBoton(Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 1;
                b.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 120, 215);
                b.BackColor = System.Drawing.Color.FromArgb(239, 246, 255);
                b.ForeColor = System.Drawing.Color.FromArgb(0, 70, 140);
                b.Cursor = Cursors.Hand;
                b.Padding = new Padding(6, 4, 6, 4);
            }

            if (btnGuardarRevision != null) EstilizarBoton(btnGuardarRevision);
            if (btnVerRevisiones != null) EstilizarBoton(btnVerRevisiones);
            if (btnFiltrarPorBus != null) EstilizarBoton(btnFiltrarPorBus);
            if (btnEliminar != null) EstilizarBoton(btnEliminar);

            var tips = new ToolTip
            {
                AutomaticDelay = 200,
                AutoPopDelay = 8000,
                InitialDelay = 300,
                ReshowDelay = 100
            };
            tips.SetToolTip(btnGuardarRevision, "Guardar revisión");
            tips.SetToolTip(btnVerRevisiones, "Ver todas las revisiones");
            tips.SetToolTip(btnFiltrarPorBus, "Filtrar por bus seleccionado");
            tips.SetToolTip(btnEliminar, "Eliminar revisión seleccionada");
            tips.SetToolTip(cmbCodigoBus, "Selecciona el código del autobús");
            tips.SetToolTip(cmbTipo, "Tipo de revisión");
            tips.SetToolTip(cmbResultado, "Resultado de la revisión");
            tips.SetToolTip(dtpFecha, "Fecha de la revisión");
        }

        private void btnGuardarRevision_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCodigoBus.SelectedItem == null || cmbTipo.SelectedItem == null || cmbResultado.SelectedItem == null)
                {
                    MessageBox.Show("Todos los campos son obligatorios.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Revision r = new Revision
                {
                    CodigoBus = cmbCodigoBus.SelectedItem.ToString()!,
                    Fecha = dtpFecha.Value,
                    Tipo = cmbTipo.SelectedItem.ToString()!,
                    Resultado = cmbResultado.SelectedItem.ToString()!
                };

                logicaRevisiones.RegistrarRevision(r);

                MessageBox.Show("Revisión guardada correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarTodasRevisiones();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerRevisiones_Click(object sender, EventArgs e)
        {
            CargarTodasRevisiones();
        }

        private void btnFiltrarPorBus_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCodigoBus.SelectedItem == null)
                {
                    MessageBox.Show("Selecciona un código de autobús para filtrar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string codigoBus = cmbCodigoBus.SelectedItem.ToString()!;
                var revisionesFiltradas = logicaRevisiones.ObtenerRevisionesPorBus(codigoBus);
                var lista = revisionesFiltradas.Select(r => new
                {
                    CodigoBus = r.CodigoBus,
                    Fecha = r.Fecha,
                    Tipo = r.Tipo,
                    Resultado = r.Resultado
                }).ToList();

                dgvRevisiones.DataSource = lista;

                if (revisionesFiltradas.Count == 0)
                {
                    MessageBox.Show($"No se encontraron revisiones para el bus '{codigoBus}'.",
                        "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarTodasRevisiones()
        {
            try
            {
                var todasRevisiones = logicaRevisiones.ObtenerTodasRevisiones();

                var lista = todasRevisiones.Select(r => new
                {
                    CodigoBus = r.CodigoBus,
                    Fecha = r.Fecha,
                    Tipo = r.Tipo,
                    Resultado = r.Resultado
                }).ToList();

                dgvRevisiones.DataSource = lista;

                if (todasRevisiones.Count == 0)
                {
                    MessageBox.Show("No hay revisiones registradas.", "Información",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                if (dgvRevisiones.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Selecciona una revisión para eliminar.", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataGridViewRow row = dgvRevisiones.SelectedRows[0];
                string codigoBus = row.Cells["CodigoBus"].Value?.ToString() ?? "";
                var fechaCellValue = row.Cells["Fecha"].Value;

                string fechaTexto = fechaCellValue is DateTime d1 ? d1.ToString("yyyy-MM-dd") : (fechaCellValue?.ToString() ?? "");

                if (MessageBox.Show($"¿Estás seguro de eliminar la revisión del bus '{codigoBus}' del {fechaTexto}?",
                    "Confirmar Eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DateTime fecha;
                    if (fechaCellValue is DateTime d2)
                    {
                        fecha = d2;
                    }
                    else if (!DateTime.TryParse(fechaTexto, out fecha))
                    {
                        MessageBox.Show("No se pudo interpretar la fecha seleccionada.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    logicaRevisiones.EliminarRevision(codigoBus, fecha);

                    MessageBox.Show("Revisión eliminada correctamente.", "Éxito",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                    CargarTodasRevisiones();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarCampos()
        {
            cmbCodigoBus.SelectedIndex = -1;
            cmbTipo.SelectedIndex = -1;
            cmbResultado.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
        }

        private void dgvRevisiones_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRevisiones.Rows[e.RowIndex];

                string codigoBus = row.Cells["CodigoBus"].Value?.ToString() ?? "";
                string tipo = row.Cells["Tipo"].Value?.ToString() ?? "";
                string resultado = row.Cells["Resultado"].Value?.ToString() ?? "";

                cmbCodigoBus.SelectedItem = codigoBus;
                cmbTipo.SelectedItem = tipo;
                cmbResultado.SelectedItem = resultado;

                var fechaVal = row.Cells["Fecha"].Value;
                if (fechaVal is DateTime fdt)
                {
                    dtpFecha.Value = fdt;
                }
                else
                {
                    string fechaStr = fechaVal?.ToString() ?? "";
                    if (DateTime.TryParse(fechaStr, out DateTime fecha))
                    {
                        dtpFecha.Value = fecha;
                    }
                }
            }
        }
    }
}
