using System.Data;
using ClinicaDentalApp.Data;

namespace ClinicaDentalApp.Forms
{
    public class MainForm : Form
    {
        private readonly ClinicaDAL _dal = new();

        // Controles Tab 1: Pacientes y Profesionales
        private TextBox txtPacNombre = null!, txtPacApellido = null!, txtPacTel = null!, txtPacCorreo = null!;
        private DataGridView dgvPacientes = null!;
        private TextBox txtProfNombre = null!, txtProfApellido = null!, txtProfEsp = null!, txtProfTel = null!;
        private NumericUpDown nudProfPorcentaje = null!;
        private DataGridView dgvProfesionales = null!;

        // Controles Tab 2: Catálogo
        private TextBox txtServNombre = null!;
        private NumericUpDown nudServPrecio = null!;
        private CheckBox chkServDisponible = null!;
        private DataGridView dgvCatalogo = null!;

        // Controles Tab 3: Citas
        private ComboBox cmbPacienteCita = null!, cmbProfesionalCita = null!, cmbNuevoEstado = null!, cmbFiltroProfesionalCita = null!;
        private DateTimePicker dtpFechaHoraCita = null!;
        private TextBox txtObsCita = null!;
        private DataGridView dgvCitas = null!;

        // Controles Tab 4: Servicios Realizados
        private ComboBox cmbCitaServicio = null!, cmbServicioCatalogo = null!, cmbProfesionalServicio = null!;
        private DateTimePicker dtpFechaServicio = null!;
        private TextBox txtNotasServicio = null!;
        private DataGridView dgvServiciosRealizados = null!;

        // Controles Tab 5: Facturación
        private ComboBox cmbPacienteFactura = null!;
        private DataGridView dgvPendientesFacturar = null!, dgvFacturas = null!, dgvDetalleFactura = null!;
        private int? _pacientePendientesCargadoId;

        // Controles Tab 6: Pagos
        private ComboBox cmbProfesionalPago = null!;
        private DateTimePicker dtpDesde = null!, dtpHasta = null!;
        private DataGridView dgvPagosProfesional = null!;
        private Label lblTotalPagar = null!;

        public MainForm()
        {
            Text = "Sistema de Gestión — Clínica Dental";
            Size = new Size(1180, 740);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9.5F);

            ConstruirInterfaz();
            Load += MainForm_Load;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            try
            {
                RefrescarTodo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"No se pudo conectar con SQL Server. Revisa appsettings.json y verifica que ClinicaDentalDB exista.\n\nDetalle: {ex.Message}",
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConstruirInterfaz()
        {
            var tabs = new TabControl { Dock = DockStyle.Fill };
            tabs.TabPages.Add(CrearTabPacientesYProfesionales());
            tabs.TabPages.Add(CrearTabCatalogo());
            tabs.TabPages.Add(CrearTabCitas());
            tabs.TabPages.Add(CrearTabServiciosRealizados());
            tabs.TabPages.Add(CrearTabFacturacion());
            tabs.TabPages.Add(CrearTabPagos());
            Controls.Add(tabs);
        }

        // ============================================================
        // TAB 1: PACIENTES Y PROFESIONALES
        // ============================================================
        private TabPage CrearTabPacientesYProfesionales()
        {
            var tab = new TabPage("1. Pacientes y Profesionales");
            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 320 };

            // Panel Pacientes
            var pnlPacForm = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(8) };
            pnlPacForm.Controls.Add(new Label { Text = "Nombre:", Location = new Point(10, 12), AutoSize = true });
            txtPacNombre = new TextBox { Location = new Point(75, 9), Width = 140 };
            pnlPacForm.Controls.Add(new Label { Text = "Apellido:", Location = new Point(225, 12), AutoSize = true });
            txtPacApellido = new TextBox { Location = new Point(290, 9), Width = 140 };
            pnlPacForm.Controls.Add(new Label { Text = "Teléfono:", Location = new Point(440, 12), AutoSize = true });
            txtPacTel = new TextBox { Location = new Point(510, 9), Width = 120 };
            pnlPacForm.Controls.Add(new Label { Text = "Correo:", Location = new Point(640, 12), AutoSize = true });
            txtPacCorreo = new TextBox { Location = new Point(695, 9), Width = 180 };

            var btnGuardarPac = new Button { Text = "Registrar Paciente", Location = new Point(890, 7), Width = 150, Height = 30 };
            btnGuardarPac.Click += BtnGuardarPac_Click;

            pnlPacForm.Controls.AddRange(new Control[] { txtPacNombre, txtPacApellido, txtPacTel, txtPacCorreo, btnGuardarPac });
            dgvPacientes = CrearGrilla();

            split.Panel1.Controls.Add(dgvPacientes);
            split.Panel1.Controls.Add(pnlPacForm);

            // Panel Profesionales
            var pnlProfForm = new Panel { Dock = DockStyle.Top, Height = 85, Padding = new Padding(8) };
            pnlProfForm.Controls.Add(new Label { Text = "Nombre:", Location = new Point(10, 12), AutoSize = true });
            txtProfNombre = new TextBox { Location = new Point(75, 9), Width = 120 };
            pnlProfForm.Controls.Add(new Label { Text = "Apellido:", Location = new Point(205, 12), AutoSize = true });
            txtProfApellido = new TextBox { Location = new Point(270, 9), Width = 120 };
            pnlProfForm.Controls.Add(new Label { Text = "Especialidad:", Location = new Point(400, 12), AutoSize = true });
            txtProfEsp = new TextBox { Location = new Point(490, 9), Width = 140 };
            pnlProfForm.Controls.Add(new Label { Text = "Teléfono:", Location = new Point(640, 12), AutoSize = true });
            txtProfTel = new TextBox { Location = new Point(710, 9), Width = 110 };
            pnlProfForm.Controls.Add(new Label { Text = "% Pago:", Location = new Point(830, 12), AutoSize = true });
            nudProfPorcentaje = new NumericUpDown { Location = new Point(890, 9), Width = 65, DecimalPlaces = 2, Minimum = 1, Maximum = 100, Value = 30 };

            var btnGuardarProf = new Button { Text = "Registrar Profesional", Location = new Point(965, 7), Width = 160, Height = 30 };
            btnGuardarProf.Click += BtnGuardarProf_Click;

            pnlProfForm.Controls.AddRange(new Control[] { txtProfNombre, txtProfApellido, txtProfEsp, txtProfTel, nudProfPorcentaje, btnGuardarProf });
            dgvProfesionales = CrearGrilla();

            split.Panel2.Controls.Add(dgvProfesionales);
            split.Panel2.Controls.Add(pnlProfForm);

            tab.Controls.Add(split);
            return tab;
        }

        // ============================================================
        // TAB 2: CATÁLOGO DE SERVICIOS
        // ============================================================
        private TabPage CrearTabCatalogo()
        {
            var tab = new TabPage("2. Catálogo de Servicios");
            var pnl = new Panel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(10) };

            pnl.Controls.Add(new Label { Text = "Servicio:", Location = new Point(10, 20), AutoSize = true });
            txtServNombre = new TextBox { Location = new Point(75, 17), Width = 280 };
            pnl.Controls.Add(new Label { Text = "Precio (RD$):", Location = new Point(370, 20), AutoSize = true });
            nudServPrecio = new NumericUpDown { Location = new Point(460, 17), Width = 110, DecimalPlaces = 2, Minimum = 1, Maximum = 1000000, Value = 2000 };
            chkServDisponible = new CheckBox { Text = "Disponible", Location = new Point(585, 19), Checked = true, AutoSize = true };

            var btnGuardarServ = new Button { Text = "Agregar Servicio", Location = new Point(690, 15), Width = 150, Height = 30 };
            btnGuardarServ.Click += BtnGuardarServ_Click;

            pnl.Controls.AddRange(new Control[] { txtServNombre, nudServPrecio, chkServDisponible, btnGuardarServ });
            dgvCatalogo = CrearGrilla();

            tab.Controls.Add(dgvCatalogo);
            tab.Controls.Add(pnl);
            return tab;
        }

        // ============================================================
        // TAB 3: CITAS
        // ============================================================
        private TabPage CrearTabCitas()
        {
            var tab = new TabPage("3. Citas");
            var pnl = new Panel { Dock = DockStyle.Top, Height = 142, Padding = new Padding(10) };

            pnl.Controls.Add(new Label { Text = "Paciente:", Location = new Point(10, 15), AutoSize = true });
            cmbPacienteCita = new ComboBox { Location = new Point(80, 12), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            pnl.Controls.Add(new Label { Text = "Profesional:", Location = new Point(295, 15), AutoSize = true });
            cmbProfesionalCita = new ComboBox { Location = new Point(380, 12), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };
            pnl.Controls.Add(new Label { Text = "Fecha y Hora:", Location = new Point(595, 15), AutoSize = true });
            dtpFechaHoraCita = new DateTimePicker { Location = new Point(690, 12), Width = 170, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            var btnCrearCita = new Button { Text = "Crear Cita", Location = new Point(880, 10), Width = 130, Height = 30 };
            btnCrearCita.Click += BtnCrearCita_Click;

            pnl.Controls.Add(new Label { Text = "Observaciones:", Location = new Point(10, 58), AutoSize = true });
            txtObsCita = new TextBox { Location = new Point(115, 55), Width = 465 };

            pnl.Controls.Add(new Label { Text = "Cambiar estado a:", Location = new Point(595, 58), AutoSize = true });
            cmbNuevoEstado = new ComboBox { Location = new Point(715, 55), Width = 145, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbNuevoEstado.Items.AddRange(new object[] { "Programada", "Atendida", "Cancelada" });
            cmbNuevoEstado.SelectedIndex = 1;

            var btnCambiarEstado = new Button { Text = "Actualizar Estado", Location = new Point(880, 53), Width = 130, Height = 30 };
            btnCambiarEstado.Click += BtnCambiarEstado_Click;

            pnl.Controls.Add(new Label { Text = "Agenda por profesional:", Location = new Point(10, 102), AutoSize = true });
            cmbFiltroProfesionalCita = new ComboBox { Location = new Point(170, 99), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };

            var btnFiltrarCitas = new Button { Text = "Filtrar Agenda", Location = new Point(425, 97), Width = 130, Height = 30 };
            btnFiltrarCitas.Click += BtnFiltrarCitas_Click;

            pnl.Controls.AddRange(new Control[]
            {
                cmbPacienteCita, cmbProfesionalCita, dtpFechaHoraCita, btnCrearCita,
                txtObsCita, cmbNuevoEstado, btnCambiarEstado,
                cmbFiltroProfesionalCita, btnFiltrarCitas
            });
            dgvCitas = CrearGrilla();

            tab.Controls.Add(dgvCitas);
            tab.Controls.Add(pnl);
            return tab;
        }

        // ============================================================
        // TAB 4: SERVICIOS REALIZADOS
        // ============================================================
        private TabPage CrearTabServiciosRealizados()
        {
            var tab = new TabPage("4. Servicios Realizados");
            var pnl = new Panel { Dock = DockStyle.Top, Height = 100, Padding = new Padding(10) };

            pnl.Controls.Add(new Label { Text = "Cita:", Location = new Point(10, 15), AutoSize = true });
            cmbCitaServicio = new ComboBox { Location = new Point(55, 12), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList };
            pnl.Controls.Add(new Label { Text = "Servicio:", Location = new Point(380, 15), AutoSize = true });
            cmbServicioCatalogo = new ComboBox { Location = new Point(445, 12), Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
            pnl.Controls.Add(new Label { Text = "Profesional:", Location = new Point(720, 15), AutoSize = true });
            cmbProfesionalServicio = new ComboBox { Location = new Point(805, 12), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };

            pnl.Controls.Add(new Label { Text = "Fecha:", Location = new Point(10, 56), AutoSize = true });
            dtpFechaServicio = new DateTimePicker { Location = new Point(60, 53), Width = 165, Format = DateTimePickerFormat.Custom, CustomFormat = "yyyy-MM-dd HH:mm" };

            pnl.Controls.Add(new Label { Text = "Notas clínicas:", Location = new Point(240, 56), AutoSize = true });
            txtNotasServicio = new TextBox { Location = new Point(340, 53), Width = 450 };

            var btnRegistrarSR = new Button { Text = "Registrar Servicio Realizado", Location = new Point(805, 50), Width = 210, Height = 30 };
            btnRegistrarSR.Click += BtnRegistrarSR_Click;

            pnl.Controls.AddRange(new Control[] { cmbCitaServicio, cmbServicioCatalogo, cmbProfesionalServicio, dtpFechaServicio, txtNotasServicio, btnRegistrarSR });
            dgvServiciosRealizados = CrearGrilla();

            tab.Controls.Add(dgvServiciosRealizados);
            tab.Controls.Add(pnl);
            return tab;
        }

        // ============================================================
        // TAB 5: FACTURACIÓN
        // ============================================================
        private TabPage CrearTabFacturacion()
        {
            var tab = new TabPage("5. Facturación");
            var splitPrincipal = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, SplitterDistance = 260 };

            // Mitad superior: pendientes de facturar
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(10) };
            pnlTop.Controls.Add(new Label { Text = "Paciente:", Location = new Point(10, 17), AutoSize = true });
            cmbPacienteFactura = new ComboBox { Location = new Point(80, 14), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbPacienteFactura.SelectedIndexChanged += (_, _) =>
            {
                _pacientePendientesCargadoId = null;
                if (dgvPendientesFacturar != null)
                    dgvPendientesFacturar.DataSource = null;
            };

            var btnBuscarPendientes = new Button { Text = "Buscar Pendientes", Location = new Point(335, 12), Width = 145, Height = 30 };
            btnBuscarPendientes.Click += BtnBuscarPendientes_Click;

            var btnEmitirFactura = new Button { Text = "Emitir Factura (seleccionados)", Location = new Point(495, 12), Width = 220, Height = 30 };
            btnEmitirFactura.Click += BtnEmitirFactura_Click;

            var lblTip = new Label { Text = "Tip: Usa Ctrl + clic para seleccionar varios servicios.", Location = new Point(730, 17), AutoSize = true, ForeColor = Color.DimGray };

            pnlTop.Controls.AddRange(new Control[] { cmbPacienteFactura, btnBuscarPendientes, btnEmitirFactura, lblTip });
            dgvPendientesFacturar = CrearGrilla(multiSelect: true);

            splitPrincipal.Panel1.Controls.Add(dgvPendientesFacturar);
            splitPrincipal.Panel1.Controls.Add(pnlTop);

            // Mitad inferior: facturas emitidas + detalle
            var splitInferior = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Vertical, SplitterDistance = 520 };
            dgvFacturas = CrearGrilla();
            dgvFacturas.CellClick += DgvFacturas_CellClick;
            dgvDetalleFactura = CrearGrilla();

            splitInferior.Panel1.Controls.Add(dgvFacturas);
            splitInferior.Panel1.Controls.Add(new Label { Text = "Facturas Emitidas (haz clic para ver detalle):", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });

            splitInferior.Panel2.Controls.Add(dgvDetalleFactura);
            splitInferior.Panel2.Controls.Add(new Label { Text = "Detalle de la Factura Seleccionada:", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) });

            splitPrincipal.Panel2.Controls.Add(splitInferior);
            tab.Controls.Add(splitPrincipal);
            return tab;
        }

        // ============================================================
        // TAB 6: PAGOS A PROFESIONALES
        // ============================================================
        private TabPage CrearTabPagos()
        {
            var tab = new TabPage("6. Pagos a Profesionales");
            var pnl = new Panel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(10) };

            pnl.Controls.Add(new Label { Text = "Profesional:", Location = new Point(10, 20), AutoSize = true });
            cmbProfesionalPago = new ComboBox { Location = new Point(95, 17), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
            pnl.Controls.Add(new Label { Text = "Desde:", Location = new Point(330, 20), AutoSize = true });
            dtpDesde = new DateTimePicker { Location = new Point(380, 17), Width = 125, Format = DateTimePickerFormat.Short, Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1) };
            pnl.Controls.Add(new Label { Text = "Hasta:", Location = new Point(520, 20), AutoSize = true });
            dtpHasta = new DateTimePicker { Location = new Point(570, 17), Width = 125, Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            var btnConsultarPagos = new Button { Text = "Consultar Pagos", Location = new Point(710, 15), Width = 140, Height = 30 };
            btnConsultarPagos.Click += BtnConsultarPagos_Click;

            lblTotalPagar = new Label { Text = "Total a pagar: RD$ 0.00", Location = new Point(870, 19), AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.DarkGreen };

            pnl.Controls.AddRange(new Control[] { cmbProfesionalPago, dtpDesde, dtpHasta, btnConsultarPagos, lblTotalPagar });
            dgvPagosProfesional = CrearGrilla();

            tab.Controls.Add(dgvPagosProfesional);
            tab.Controls.Add(pnl);
            return tab;
        }

        private static DataGridView CrearGrilla(bool multiSelect = false) => new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = multiSelect,
            BackgroundColor = SystemColors.Window
        };

        // ============================================================
        // SINCRONIZACIÓN DE DATOS
        // ============================================================
        private void RefrescarTodo()
        {
            DataTable dtPacientes = _dal.ObtenerPacientes();
            DataTable dtProfesionalesTodos = _dal.ObtenerProfesionales();
            DataTable dtProfesionalesActivos = _dal.ObtenerProfesionales(soloActivos: true);
            DataTable dtServiciosDisponibles = _dal.ObtenerCatalogoServicios(soloDisponibles: true);
            DataTable dtCitas = _dal.ObtenerCitas();
            DataTable dtCitasActivas = _dal.ObtenerCitas(excluirCanceladas: true);

            dgvPacientes.DataSource = dtPacientes;
            dgvProfesionales.DataSource = dtProfesionalesTodos;
            dgvCatalogo.DataSource = _dal.ObtenerCatalogoServicios();
            dgvCitas.DataSource = dtCitas;
            dgvServiciosRealizados.DataSource = _dal.ObtenerServiciosRealizados();
            dgvFacturas.DataSource = _dal.ObtenerFacturas();

            CargarCombo(cmbPacienteCita, dtPacientes.Copy(), "NombreCompleto", "PacienteID");
            CargarCombo(cmbProfesionalCita, dtProfesionalesActivos.Copy(), "NombreCompleto", "ProfesionalID");

            var dtFiltroProf = new DataTable();
            dtFiltroProf.Columns.Add("ProfesionalID", typeof(int));
            dtFiltroProf.Columns.Add("NombreCompleto", typeof(string));
            dtFiltroProf.Rows.Add(0, "-- Todos los profesionales --");
            foreach (DataRow row in dtProfesionalesTodos.Rows)
                dtFiltroProf.Rows.Add(Convert.ToInt32(row["ProfesionalID"]), row["NombreCompleto"].ToString());
            CargarCombo(cmbFiltroProfesionalCita, dtFiltroProf, "NombreCompleto", "ProfesionalID");

            CargarCombo(cmbCitaServicio, dtCitasActivas.Copy(), "DescripcionCita", "CitaID");
            CargarCombo(cmbServicioCatalogo, dtServiciosDisponibles.Copy(), "Nombre", "ServicioID");
            CargarCombo(cmbProfesionalServicio, dtProfesionalesActivos.Copy(), "NombreCompleto", "ProfesionalID");

            CargarCombo(cmbPacienteFactura, dtPacientes.Copy(), "NombreCompleto", "PacienteID");
            CargarCombo(cmbProfesionalPago, dtProfesionalesActivos.Copy(), "NombreCompleto", "ProfesionalID");
        }

        private static void CargarCombo(ComboBox combo, DataTable dt, string display, string value)
        {
            combo.DataSource = dt;
            combo.DisplayMember = display;
            combo.ValueMember = value;
        }

        private static bool TryGetSelectedId(ComboBox combo, out int id)
        {
            if (combo.SelectedValue != null && combo.SelectedValue != DBNull.Value &&
                int.TryParse(combo.SelectedValue.ToString(), out id))
            {
                return true;
            }
            id = 0;
            return false;
        }

        // ============================================================
        // EVENTOS DE BOTONES
        // ============================================================
        private void BtnGuardarPac_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPacNombre.Text) || string.IsNullOrWhiteSpace(txtPacApellido.Text) || string.IsNullOrWhiteSpace(txtPacTel.Text))
            {
                MessageBox.Show("Nombre, apellido y teléfono son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _dal.RegistrarPaciente(txtPacNombre.Text, txtPacApellido.Text, txtPacTel.Text, txtPacCorreo.Text);
                txtPacNombre.Clear(); txtPacApellido.Clear(); txtPacTel.Clear(); txtPacCorreo.Clear();
                RefrescarTodo();
                MessageBox.Show("Paciente registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuardarProf_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProfNombre.Text) || string.IsNullOrWhiteSpace(txtProfApellido.Text) ||
                string.IsNullOrWhiteSpace(txtProfEsp.Text) || string.IsNullOrWhiteSpace(txtProfTel.Text))
            {
                MessageBox.Show("Todos los campos del profesional son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _dal.RegistrarProfesional(txtProfNombre.Text, txtProfApellido.Text, txtProfEsp.Text, txtProfTel.Text, nudProfPorcentaje.Value);
                txtProfNombre.Clear(); txtProfApellido.Clear(); txtProfEsp.Clear(); txtProfTel.Clear(); nudProfPorcentaje.Value = 30;
                RefrescarTodo();
                MessageBox.Show("Profesional registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnGuardarServ_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtServNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del servicio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _dal.RegistrarServicio(txtServNombre.Text, nudServPrecio.Value, chkServDisponible.Checked);
                txtServNombre.Clear();
                RefrescarTodo();
                MessageBox.Show("Servicio agregado al catálogo.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnCrearCita_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(cmbPacienteCita, out int pacienteId) ||
                !TryGetSelectedId(cmbProfesionalCita, out int profesionalId))
            {
                MessageBox.Show("Debe seleccionar un paciente y un profesional válidos.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                int citaId = _dal.CrearCita(pacienteId, profesionalId, dtpFechaHoraCita.Value, txtObsCita.Text);
                txtObsCita.Clear();
                RefrescarTodo();
                MessageBox.Show($"Cita #{citaId} creada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validación de horario", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnFiltrarCitas_Click(object? sender, EventArgs e)
        {
            try
            {
                int? profesionalId = TryGetSelectedId(cmbFiltroProfesionalCita, out int id) && id > 0 ? id : null;
                dgvCitas.DataSource = _dal.ObtenerCitas(profesionalId);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnCambiarEstado_Click(object? sender, EventArgs e)
        {
            if (dgvCitas.CurrentRow == null || cmbNuevoEstado.SelectedItem == null) return;
            try
            {
                int citaId = Convert.ToInt32(dgvCitas.CurrentRow.Cells["CitaID"].Value);
                _dal.ActualizarEstadoCita(citaId, cmbNuevoEstado.SelectedItem.ToString()!);
                RefrescarTodo();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnRegistrarSR_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(cmbCitaServicio, out int citaId) ||
                !TryGetSelectedId(cmbServicioCatalogo, out int servicioId) ||
                !TryGetSelectedId(cmbProfesionalServicio, out int profesionalId))
            {
                MessageBox.Show("Debe seleccionar una cita activa, un servicio disponible y un profesional.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                _dal.RegistrarServicioRealizado(citaId, servicioId, profesionalId, dtpFechaServicio.Value, txtNotasServicio.Text);
                txtNotasServicio.Clear();
                RefrescarTodo();
                MessageBox.Show("Servicio realizado registrado y cita marcada como Atendida.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnBuscarPendientes_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(cmbPacienteFactura, out int pacienteId)) return;
            try
            {
                dgvPendientesFacturar.DataSource = _dal.ObtenerServiciosPendientesDeFacturar(pacienteId);
                _pacientePendientesCargadoId = pacienteId;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnEmitirFactura_Click(object? sender, EventArgs e)
        {
            if (!_pacientePendientesCargadoId.HasValue || dgvPendientesFacturar.SelectedRows.Count == 0)
            {
                MessageBox.Show("Primero busque los servicios pendientes del paciente y seleccione al menos uno.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                int pacienteId = _pacientePendientesCargadoId.Value;
                var ids = new List<int>();
                foreach (DataGridViewRow row in dgvPendientesFacturar.SelectedRows)
                    ids.Add(Convert.ToInt32(row.Cells["ServicioRealizadoID"].Value));

                int facturaId = _dal.EmitirFactura(pacienteId, ids);
                dgvDetalleFactura.DataSource = _dal.ObtenerDetalleFactura(facturaId);
                RefrescarTodo();
                cmbPacienteFactura.SelectedValue = pacienteId;
                dgvPendientesFacturar.DataSource = _dal.ObtenerServiciosPendientesDeFacturar(pacienteId);
                _pacientePendientesCargadoId = pacienteId;
                MessageBox.Show($"Factura #{facturaId} emitida correctamente.", "Facturación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error al facturar", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void DgvFacturas_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvFacturas.CurrentRow == null) return;
            try
            {
                var valor = dgvFacturas.CurrentRow.Cells["FacturaID"].Value;
                if (valor != null && valor != DBNull.Value)
                    dgvDetalleFactura.DataSource = _dal.ObtenerDetalleFactura(Convert.ToInt32(valor));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnConsultarPagos_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(cmbProfesionalPago, out int profesionalId)) return;
            try
            {
                dgvPagosProfesional.DataSource = _dal.ConsultarPagosProfesional(
                    profesionalId, dtpDesde.Value, dtpHasta.Value, out decimal totalPagar);
                lblTotalPagar.Text = $"Total a pagar: RD$ {totalPagar:N2}";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validación de fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}