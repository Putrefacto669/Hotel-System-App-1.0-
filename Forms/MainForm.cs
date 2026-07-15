using RoomDesk.Models;
using RoomDesk.Services;

namespace RoomDesk.Forms
{
    public class MainForm : Form
    {
        private Panel sidebar;
        private Panel contentPanel;
        private Panel topBar;
        private Label welcomeLabel;
        private string _currentUser;

        private readonly JsonService<Habitacion> _habitacionService;
        private readonly JsonService<Huesped> _huespedService;
        private readonly JsonService<Reservacion> _reservacionService;

        private Button? _activeButton;

        public MainForm(string userName)
        {
            _currentUser = userName;
            _habitacionService = new JsonService<Habitacion>("habitaciones.json");
            _huespedService = new JsonService<Huesped>("huespedes.json");
            _reservacionService = new JsonService<Reservacion>("reservaciones.json");

            InitializeComponent();
            ShowDashboard();
        }

        private void InitializeComponent()
        {
            this.Text = "RoomDesk - Sistema de Gestión Hotelera";
            this.Size = new Size(1400, 850);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(15, 23, 42);

            topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            var brandLabel = new Label
            {
                Text = "🏨  RoomDesk",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(99, 179, 237),
                AutoSize = true,
                Location = new Point(20, 17)
            };
            topBar.Controls.Add(brandLabel);

            welcomeLabel = new Label
            {
                Text = $"👤  {_currentUser}",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(203, 213, 225),
                AutoSize = true,
                Location = new Point(1100, 19)
            };
            topBar.Controls.Add(welcomeLabel);

            var logoutBtn = new Button
            {
                Text = "Cerrar Sesión",
                Size = new Size(130, 38),
                Location = new Point(1230, 11),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(220, 38, 38),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            logoutBtn.FlatAppearance.BorderSize = 0;
            logoutBtn.Click += LogoutBtn_Click;
            topBar.Controls.Add(logoutBtn);

            var closeBtn = new Button
            {
                Text = "✕",
                Size = new Size(50, 60),
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = new Font("Segoe UI", 13),
                Cursor = Cursors.Hand
            };
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.Click += (s, e) => Application.Exit();
            topBar.Controls.Add(closeBtn);

            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 260,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 23, 42),
                Padding = new Padding(15)
            };

            CreateSidebarButton("📊  Dashboard", 0, SidebarBtn_Click_Dashboard);
            CreateSidebarButton("🛏  Habitaciones", 60, SidebarBtn_Click_Habitaciones);
            CreateSidebarButton("🧑  Huéspedes", 120, SidebarBtn_Click_Huespedes);
            CreateSidebarButton("📅  Reservaciones", 180, SidebarBtn_Click_Reservaciones);
            CreateSidebarButton("📈  Reportes", 240, SidebarBtn_Click_Reportes);

            this.Controls.Add(contentPanel);
            this.Controls.Add(sidebar);
            this.Controls.Add(topBar);
        }

        private void CreateSidebarButton(string text, int y, EventHandler click)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(260, 55),
                Location = new Point(0, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 11),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand,
                Tag = text
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btn.Click += click;
            sidebar.Controls.Add(btn);
        }

        private void SetActiveButton(Button btn)
        {
            if (_activeButton != null)
            {
                _activeButton.BackColor = Color.FromArgb(30, 41, 59);
                _activeButton.ForeColor = Color.FromArgb(203, 213, 225);
            }
            _activeButton = btn;
            _activeButton.BackColor = Color.FromArgb(56, 189, 248);
            _activeButton.ForeColor = Color.White;
        }

        private void ClearContent()
        {
            contentPanel.Controls.Clear();
        }

        private Button FindSidebarButton(string tag)
        {
            return sidebar.Controls.OfType<Button>().First(b => b.Tag?.ToString() == tag);
        }

        private void SidebarBtn_Click_Dashboard(object? sender, EventArgs e)
        {
            SetActiveButton(FindSidebarButton("📊  Dashboard"));
            ShowDashboard();
        }

        private void SidebarBtn_Click_Habitaciones(object? sender, EventArgs e)
        {
            SetActiveButton(FindSidebarButton("🛏  Habitaciones"));
            ShowHabitaciones();
        }

        private void SidebarBtn_Click_Huespedes(object? sender, EventArgs e)
        {
            SetActiveButton(FindSidebarButton("🧑  Huéspedes"));
            ShowHuespedes();
        }

        private void SidebarBtn_Click_Reservaciones(object? sender, EventArgs e)
        {
            SetActiveButton(FindSidebarButton("📅  Reservaciones"));
            ShowReservaciones();
        }

        private void SidebarBtn_Click_Reportes(object? sender, EventArgs e)
        {
            SetActiveButton(FindSidebarButton("📈  Reportes"));
            ShowReportes();
        }

        private void LogoutBtn_Click(object? sender, EventArgs e)
        {
            this.Hide();
            var login = new LoginForm();
            login.FormClosed += (s, args) => Application.Exit();
            login.Show();
        }

        private void ShowDashboard()
        {
            ClearContent();

            var title = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(30, 25)
            };
            contentPanel.Controls.Add(title);

            var habitaciones = _habitacionService.GetAll();
            var huespedes = _huespedService.GetAll();
            var reservaciones = _reservacionService.GetAll();

            int disponible = habitaciones.Count(h => h.Estado == "Disponible");
            int ocupada = habitaciones.Count(h => h.Estado == "Ocupada");
            int reservada = habitaciones.Count(h => h.Estado == "Reservada");
            int activas = reservaciones.Count(r => r.Estado == "Activa");
            decimal ingresos = reservaciones.Where(r => r.Estado == "Completada").Sum(r => r.Total);

            CreateStatCard("🛏  Total Habitaciones", habitaciones.Count.ToString(), Color.FromArgb(56, 189, 248), 20, 100);
            CreateStatCard("✅  Disponibles", disponible.ToString(), Color.FromArgb(52, 211, 153), 290, 100);
            CreateStatCard("🔒  Ocupadas", ocupada.ToString(), Color.FromArgb(251, 146, 60), 560, 100);
            CreateStatCard("📌  Reservadas", reservada.ToString(), Color.FromArgb(167, 139, 250), 830, 100);

            CreateStatCard("🧑  Total Huéspedes", huespedes.Count.ToString(), Color.FromArgb(56, 189, 248), 20, 250);
            CreateStatCard("📅  Reservaciones Activas", activas.ToString(), Color.FromArgb(250, 204, 21), 290, 250);
            CreateStatCard("💰  Ingresos Totales", $"${ingresos:N2}", Color.FromArgb(52, 211, 153), 560, 250);

            int totalReserv = reservaciones.Count;
            CreateStatCard("📊  Total Reservaciones", totalReserv.ToString(), Color.FromArgb(167, 139, 250), 830, 250);

            var recentLabel = new Label
            {
                Text = "Reservaciones Recientes",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(20, 410)
            };
            contentPanel.Controls.Add(recentLabel);

            var recentRes = reservaciones.OrderByDescending(r => r.Id).Take(5).ToList();
            if (recentRes.Count > 0)
            {
                var dgv = CreateDataGridView();
                dgv.Location = new Point(20, 450);
                dgv.Size = new Size(1110, 200);
                dgv.Columns.Add("ID", "ID");
                dgv.Columns.Add("Huesped", "Huésped");
                dgv.Columns.Add("Habitacion", "Habitación");
                dgv.Columns.Add("Entrada", "Fecha Entrada");
                dgv.Columns.Add("Salida", "Fecha Salida");
                dgv.Columns.Add("Estado", "Estado");
                dgv.Columns.Add("Total", "Total");

                foreach (var r in recentRes)
                {
                    dgv.Rows.Add(r.Id, r.NombreHuesped, r.NumeroHabitacion,
                        r.FechaEntrada.ToShortDateString(), r.FechaSalida.ToShortDateString(),
                        r.Estado, $"${r.Total:N2}");
                }
                contentPanel.Controls.Add(dgv);
            }
            else
            {
                var emptyLabel = new Label
                {
                    Text = "No hay reservaciones recientes",
                    Font = new Font("Segoe UI", 12),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    AutoSize = true,
                    Location = new Point(20, 470)
                };
                contentPanel.Controls.Add(emptyLabel);
            }
        }

        private void CreateStatCard(string title, string value, Color accentColor, int x, int y)
        {
            var card = new Panel
            {
                Size = new Size(255, 120),
                Location = new Point(x, y),
                BackColor = Color.FromArgb(30, 41, 59)
            };

            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                int r = 12;
                using var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddArc(0, 0, r * 2, r * 2, 180, 90);
                path.AddArc(card.Width - r * 2, 0, r * 2, r * 2, 270, 90);
                path.AddArc(card.Width - r * 2, card.Height - r * 2, r * 2, r * 2, 0, 90);
                path.AddArc(0, card.Height - r * 2, r * 2, r * 2, 90, 90);
                path.CloseFigure();
                card.Region = new Region(path);

                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    new Rectangle(0, 0, 5, card.Height), accentColor, accentColor,
                    System.Drawing.Drawing2D.LinearGradientMode.Vertical);
                g.FillRectangle(brush, 0, 0, 5, card.Height);
            };

            var titleLabel = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(18, 15),
                BackColor = Color.Transparent
            };

            var valueLabel = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = accentColor,
                AutoSize = true,
                Location = new Point(18, 50),
                BackColor = Color.Transparent
            };

            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            contentPanel.Controls.Add(card);
        }

        private DataGridView CreateDataGridView()
        {
            var dgv = new DataGridView
            {
                BackgroundColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.FromArgb(203, 213, 225),
                GridColor = Color.FromArgb(51, 65, 85),
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(51, 65, 85),
                    ForeColor = Color.FromArgb(203, 213, 225),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(30, 41, 59),
                    ForeColor = Color.FromArgb(203, 213, 225),
                    Font = new Font("Segoe UI", 10),
                    SelectionBackColor = Color.FromArgb(51, 65, 85),
                    SelectionForeColor = Color.White,
                    Padding = new Padding(5)
                },
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(35, 48, 68)
                }
            };
            return dgv;
        }

        private void ShowHabitaciones()
        {
            ClearContent();

            var title = new Label
            {
                Text = "Gestión de Habitaciones",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 25)
            };
            contentPanel.Controls.Add(title);

            var addBtn = CreateActionButton("+ Nueva Habitación", Color.FromArgb(52, 211, 153), new Point(20, 80));
            addBtn.Click += (s, e) => ShowHabitacionForm(null);
            contentPanel.Controls.Add(addBtn);

            var habitaciones = _habitacionService.GetAll();
            var dgv = CreateDataGridView();
            dgv.Location = new Point(20, 130);
            dgv.Size = new Size(1110, 480);
            dgv.Columns.Add("ID", "ID");
            dgv.Columns.Add("Numero", "Número");
            dgv.Columns.Add("Tipo", "Tipo");
            dgv.Columns.Add("Precio", "Precio/Noche");
            dgv.Columns.Add("Estado", "Estado");
            dgv.Columns.Add("Piso", "Piso");
            dgv.Columns.Add("Capacidad", "Capacidad");
            dgv.Columns.Add("Descripcion", "Descripción");

            foreach (var h in habitaciones)
            {
                dgv.Rows.Add(h.Id, h.Numero, h.Tipo, $"${h.Precio:N2}", h.Estado, h.Piso, h.Capacidad, h.Descripcion);
            }

            var actionsPanel = new Panel { Location = new Point(20, 620), Size = new Size(1110, 45), BackColor = Color.Transparent };
            var editBtn = CreateActionButton("✏ Editar", Color.FromArgb(56, 189, 248), new Point(0, 0));
            editBtn.Size = new Size(130, 38);
            editBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var habitacion = _habitacionService.GetAll().FirstOrDefault(h => h.Id == id);
                    if (habitacion != null) ShowHabitacionForm(habitacion);
                }
            };

            var deleteBtn = CreateActionButton("🗑 Eliminar", Color.FromArgb(248, 113, 113), new Point(145, 0));
            deleteBtn.Size = new Size(130, 38);
            deleteBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var result = MessageBox.Show("¿Estás seguro de eliminar esta habitación?", "Confirmar",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        _habitacionService.Delete(h => h.Id, id);
                        ShowHabitaciones();
                    }
                }
            };

            actionsPanel.Controls.Add(editBtn);
            actionsPanel.Controls.Add(deleteBtn);
            contentPanel.Controls.Add(dgv);
            contentPanel.Controls.Add(actionsPanel);
        }

        private void ShowHabitacionForm(Habitacion? habitacion)
        {
            bool isEdit = habitacion != null;
            var form = new Form
            {
                Text = isEdit ? "Editar Habitación" : "Nueva Habitación",
                Size = new Size(520, 660),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            int y = 20;
            var numeroBox = CreateFormTextBox("Número:", isEdit ? habitacion!.Numero : "", ref y, form);
            var tipoBox = CreateFormComboBox("Tipo:", new[] { "Individual", "Doble", "Suite", "Familiar", "Presidencial" },
                isEdit ? habitacion!.Tipo : "", ref y, form);
            var precioBox = CreateFormTextBox("Precio por noche:", isEdit ? habitacion!.Precio.ToString() : "", ref y, form);
            var estadoBox = CreateFormComboBox("Estado:", new[] { "Disponible", "Ocupada", "Reservada", "Mantenimiento" },
                isEdit ? habitacion!.Estado : "Disponible", ref y, form);
            var pisoBox = CreateFormTextBox("Piso:", isEdit ? habitacion!.Piso.ToString() : "", ref y, form);
            var capacidadBox = CreateFormTextBox("Capacidad:", isEdit ? habitacion!.Capacidad.ToString() : "2", ref y, form);
            var descBox = CreateFormTextBox("Descripción:", isEdit ? habitacion!.Descripcion : "", ref y, form);

            var saveBtn = new Button
            {
                Text = "Guardar",
                Size = new Size(200, 44),
                Location = new Point(30, y + 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 211, 153),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            saveBtn.FlatAppearance.BorderSize = 0;

            var cancelBtn = new Button
            {
                Text = "Cancelar",
                Size = new Size(200, 44),
                Location = new Point(260, y + 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            cancelBtn.FlatAppearance.BorderSize = 0;

            saveBtn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(numeroBox.Text) || string.IsNullOrWhiteSpace(precioBox.Text))
                {
                    MessageBox.Show("Por favor completa los campos obligatorios.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(precioBox.Text, out decimal precio) || precio < 0)
                {
                    MessageBox.Show("Ingresa un precio válido.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int piso = 1, capacidad = 2;
                int.TryParse(pisoBox.Text, out piso);
                int.TryParse(capacidadBox.Text, out capacidad);

                var h = new Habitacion
                {
                    Id = isEdit ? habitacion!.Id : 0,
                    Numero = numeroBox.Text.Trim(),
                    Tipo = tipoBox.SelectedItem?.ToString() ?? "Individual",
                    Precio = precio,
                    Estado = estadoBox.SelectedItem?.ToString() ?? "Disponible",
                    Piso = piso,
                    Capacidad = capacidad,
                    Descripcion = descBox.Text.Trim()
                };

                if (isEdit)
                    _habitacionService.Update(h, x => x.Id);
                else
                    _habitacionService.Add(h, x => x.Id);

                form.Close();
                ShowHabitaciones();
            };

            cancelBtn.Click += (s, e) => form.Close();

            form.Controls.AddRange(new Control[] { saveBtn, cancelBtn });
            form.ShowDialog();
        }

        private void ShowHuespedes()
        {
            ClearContent();

            var title = new Label
            {
                Text = "Gestión de Huéspedes",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 25)
            };
            contentPanel.Controls.Add(title);

            var addBtn = CreateActionButton("+ Nuevo Huésped", Color.FromArgb(52, 211, 153), new Point(20, 80));
            addBtn.Click += (s, e) => ShowHuespedForm(null);
            contentPanel.Controls.Add(addBtn);

            var huespedes = _huespedService.GetAll();
            var dgv = CreateDataGridView();
            dgv.Location = new Point(20, 130);
            dgv.Size = new Size(1110, 480);
            dgv.Columns.Add("ID", "ID");
            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Apellido", "Apellido");
            dgv.Columns.Add("Documento", "Documento");
            dgv.Columns.Add("Telefono", "Teléfono");
            dgv.Columns.Add("Email", "Email");
            dgv.Columns.Add("Direccion", "Dirección");
            dgv.Columns.Add("Registro", "Fecha Registro");

            foreach (var h in huespedes)
            {
                dgv.Rows.Add(h.Id, h.Nombre, h.Apellido, h.Documento, h.Telefono, h.Email, h.Direccion, h.FechaRegistro.ToShortDateString());
            }

            var actionsPanel = new Panel { Location = new Point(20, 620), Size = new Size(1110, 45), BackColor = Color.Transparent };
            var editBtn = CreateActionButton("✏ Editar", Color.FromArgb(56, 189, 248), new Point(0, 0));
            editBtn.Size = new Size(130, 38);
            editBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var huesped = _huespedService.GetAll().FirstOrDefault(h => h.Id == id);
                    if (huesped != null) ShowHuespedForm(huesped);
                }
            };

            var deleteBtn = CreateActionButton("🗑 Eliminar", Color.FromArgb(248, 113, 113), new Point(145, 0));
            deleteBtn.Size = new Size(130, 38);
            deleteBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var result = MessageBox.Show("¿Estás seguro de eliminar este huésped?", "Confirmar",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        _huespedService.Delete(h => h.Id, id);
                        ShowHuespedes();
                    }
                }
            };

            actionsPanel.Controls.Add(editBtn);
            actionsPanel.Controls.Add(deleteBtn);
            contentPanel.Controls.Add(dgv);
            contentPanel.Controls.Add(actionsPanel);
        }

        private void ShowHuespedForm(Huesped? huesped)
        {
            bool isEdit = huesped != null;
            var form = new Form
            {
                Text = isEdit ? "Editar Huésped" : "Nuevo Huésped",
                Size = new Size(520, 610),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            int y = 20;
            var nombreBox = CreateFormTextBox("Nombre:", isEdit ? huesped!.Nombre : "", ref y, form);
            var apellidoBox = CreateFormTextBox("Apellido:", isEdit ? huesped!.Apellido : "", ref y, form);
            var documentoBox = CreateFormTextBox("Documento:", isEdit ? huesped!.Documento : "", ref y, form);
            var telefonoBox = CreateFormTextBox("Teléfono:", isEdit ? huesped!.Telefono : "", ref y, form);
            var emailBox = CreateFormTextBox("Email:", isEdit ? huesped!.Email : "", ref y, form);
            var direccionBox = CreateFormTextBox("Dirección:", isEdit ? huesped!.Direccion : "", ref y, form);

            var saveBtn = new Button
            {
                Text = "Guardar",
                Size = new Size(200, 44),
                Location = new Point(30, y + 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 211, 153),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            saveBtn.FlatAppearance.BorderSize = 0;

            var cancelBtn = new Button
            {
                Text = "Cancelar",
                Size = new Size(200, 44),
                Location = new Point(260, y + 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            cancelBtn.FlatAppearance.BorderSize = 0;

            saveBtn.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(nombreBox.Text) || string.IsNullOrWhiteSpace(apellidoBox.Text)
                    || string.IsNullOrWhiteSpace(documentoBox.Text))
                {
                    MessageBox.Show("Por favor completa los campos obligatorios (Nombre, Apellido, Documento).", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var h = new Huesped
                {
                    Id = isEdit ? huesped!.Id : 0,
                    Nombre = nombreBox.Text.Trim(),
                    Apellido = apellidoBox.Text.Trim(),
                    Documento = documentoBox.Text.Trim(),
                    Telefono = telefonoBox.Text.Trim(),
                    Email = emailBox.Text.Trim(),
                    Direccion = direccionBox.Text.Trim(),
                    FechaRegistro = isEdit ? huesped!.FechaRegistro : DateTime.Now
                };

                if (isEdit)
                    _huespedService.Update(h, x => x.Id);
                else
                    _huespedService.Add(h, x => x.Id);

                form.Close();
                ShowHuespedes();
            };

            cancelBtn.Click += (s, e) => form.Close();
            form.Controls.AddRange(new Control[] { saveBtn, cancelBtn });
            form.ShowDialog();
        }

        private void ShowReservaciones()
        {
            ClearContent();

            var title = new Label
            {
                Text = "Gestión de Reservaciones",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 25)
            };
            contentPanel.Controls.Add(title);

            var addBtn = CreateActionButton("+ Nueva Reservación", Color.FromArgb(52, 211, 153), new Point(20, 80));
            addBtn.Click += (s, e) => ShowReservacionForm(null);
            contentPanel.Controls.Add(addBtn);

            var reservaciones = _reservacionService.GetAll();
            var dgv = CreateDataGridView();
            dgv.Location = new Point(20, 130);
            dgv.Size = new Size(1110, 480);
            dgv.Columns.Add("ID", "ID");
            dgv.Columns.Add("Huesped", "Huésped");
            dgv.Columns.Add("Habitacion", "Habitación");
            dgv.Columns.Add("Entrada", "Fecha Entrada");
            dgv.Columns.Add("Salida", "Fecha Salida");
            dgv.Columns.Add("Estado", "Estado");
            dgv.Columns.Add("Total", "Total");
            dgv.Columns.Add("Notas", "Notas");

            foreach (var r in reservaciones)
            {
                dgv.Rows.Add(r.Id, r.NombreHuesped, r.NumeroHabitacion,
                    r.FechaEntrada.ToShortDateString(), r.FechaSalida.ToShortDateString(),
                    r.Estado, $"${r.Total:N2}", r.Notas);
            }

            var actionsPanel = new Panel { Location = new Point(20, 620), Size = new Size(1110, 45), BackColor = Color.Transparent };
            var editBtn = CreateActionButton("✏ Editar", Color.FromArgb(56, 189, 248), new Point(0, 0));
            editBtn.Size = new Size(130, 38);
            editBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var res = _reservacionService.GetAll().FirstOrDefault(r => r.Id == id);
                    if (res != null) ShowReservacionForm(res);
                }
            };

            var deleteBtn = CreateActionButton("🗑 Eliminar", Color.FromArgb(248, 113, 113), new Point(145, 0));
            deleteBtn.Size = new Size(130, 38);
            deleteBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var result = MessageBox.Show("¿Estás seguro de eliminar esta reservación?", "Confirmar",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        _reservacionService.Delete(r => r.Id, id);
                        ShowReservaciones();
                    }
                }
            };

            var completarBtn = CreateActionButton("✔ Completar", Color.FromArgb(52, 211, 153), new Point(290, 0));
            completarBtn.Size = new Size(130, 38);
            completarBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var res = _reservacionService.GetAll().FirstOrDefault(r => r.Id == id);
                    if (res != null)
                    {
                        res.Estado = "Completada";
                        _reservacionService.Update(res, x => x.Id);

                        var habitacion = _habitacionService.GetAll().FirstOrDefault(h => h.Id == res.HabitacionId);
                        if (habitacion != null)
                        {
                            habitacion.Estado = "Disponible";
                            _habitacionService.Update(habitacion, x => x.Id);
                        }
                        ShowReservaciones();
                    }
                }
            };

            var cancelarBtn = CreateActionButton("✖ Cancelar", Color.FromArgb(251, 146, 60), new Point(435, 0));
            cancelarBtn.Size = new Size(130, 38);
            cancelarBtn.Click += (s, e) =>
            {
                if (dgv.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dgv.CurrentRow.Cells["ID"].Value);
                    var res = _reservacionService.GetAll().FirstOrDefault(r => r.Id == id);
                    if (res != null)
                    {
                        res.Estado = "Cancelada";
                        _reservacionService.Update(res, x => x.Id);

                        var habitacion = _habitacionService.GetAll().FirstOrDefault(h => h.Id == res.HabitacionId);
                        if (habitacion != null)
                        {
                            habitacion.Estado = "Disponible";
                            _habitacionService.Update(habitacion, x => x.Id);
                        }
                        ShowReservaciones();
                    }
                }
            };

            actionsPanel.Controls.AddRange(new Control[] { editBtn, deleteBtn, completarBtn, cancelarBtn });
            contentPanel.Controls.Add(dgv);
            contentPanel.Controls.Add(actionsPanel);
        }

        private void ShowReservacionForm(Reservacion? reservacion)
        {
            bool isEdit = reservacion != null;
            var form = new Form
            {
                Text = isEdit ? "Editar Reservación" : "Nueva Reservación",
                Size = new Size(520, 590),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            int y = 20;

            var huespedes = _huespedService.GetAll();
            var habitaciones = _habitacionService.GetAll().Where(h => h.Estado == "Disponible" || (isEdit && h.Id == reservacion!.HabitacionId)).ToList();

            if (huespedes.Count == 0)
            {
                MessageBox.Show("Primero debes registrar al menos un huésped.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.Close();
                return;
            }
            if (habitaciones.Count == 0 && !isEdit)
            {
                MessageBox.Show("No hay habitaciones disponibles.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                form.Close();
                return;
            }

            var huespedLabel = new Label { Text = "Huésped:", Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(30, y), AutoSize = true, BackColor = Color.Transparent };
            form.Controls.Add(huespedLabel);
            y += 25;

            var huespedCombo = new ComboBox
            {
                Size = new Size(450, 35),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var h in huespedes)
                huespedCombo.Items.Add($"{h.Nombre} {h.Apellido} - {h.Documento}");
            if (isEdit)
            {
                var idx = huespedes.FindIndex(h => h.Id == reservacion!.HuespedId);
                if (idx >= 0) huespedCombo.SelectedIndex = idx;
            }
            else if (huespedCombo.Items.Count > 0)
                huespedCombo.SelectedIndex = 0;
            form.Controls.Add(huespedCombo);
            y += 50;

            var habLabel = new Label { Text = "Habitación:", Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(30, y), AutoSize = true, BackColor = Color.Transparent };
            form.Controls.Add(habLabel);
            y += 25;

            var habCombo = new ComboBox
            {
                Size = new Size(450, 35),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var h in habitaciones)
                habCombo.Items.Add($"{h.Numero} - {h.Tipo} (${h.Precio}/noche)");
            if (isEdit)
            {
                var idx = habitaciones.FindIndex(h => h.Id == reservacion!.HabitacionId);
                if (idx >= 0) habCombo.SelectedIndex = idx;
            }
            else if (habCombo.Items.Count > 0)
                habCombo.SelectedIndex = 0;
            form.Controls.Add(habCombo);
            y += 50;

            var entradaLabel = new Label { Text = "Fecha Entrada:", Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(30, y), AutoSize = true, BackColor = Color.Transparent };
            form.Controls.Add(entradaLabel);
            y += 25;

            var entradaPicker = new DateTimePicker
            {
                Size = new Size(450, 35),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Format = DateTimePickerFormat.Short,
                Value = isEdit ? reservacion!.FechaEntrada : DateTime.Now
            };
            form.Controls.Add(entradaPicker);
            y += 50;

            var salidaLabel = new Label { Text = "Fecha Salida:", Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(30, y), AutoSize = true, BackColor = Color.Transparent };
            form.Controls.Add(salidaLabel);
            y += 25;

            var salidaPicker = new DateTimePicker
            {
                Size = new Size(450, 35),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                Format = DateTimePickerFormat.Short,
                Value = isEdit ? reservacion!.FechaSalida : DateTime.Now.AddDays(1)
            };
            form.Controls.Add(salidaPicker);
            y += 50;

            var notasLabel = new Label { Text = "Notas:", Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184), Location = new Point(30, y), AutoSize = true, BackColor = Color.Transparent };
            form.Controls.Add(notasLabel);
            y += 25;

            var notasBox = new TextBox
            {
                Size = new Size(450, 60),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true,
                Text = isEdit ? reservacion!.Notas : ""
            };
            form.Controls.Add(notasBox);
            y += 70;

            var saveBtn = new Button
            {
                Text = "Guardar",
                Size = new Size(200, 44),
                Location = new Point(30, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(52, 211, 153),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            saveBtn.FlatAppearance.BorderSize = 0;

            var cancelBtn = new Button
            {
                Text = "Cancelar",
                Size = new Size(200, 44),
                Location = new Point(260, y),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(71, 85, 105),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11),
                Cursor = Cursors.Hand
            };
            cancelBtn.FlatAppearance.BorderSize = 0;

            saveBtn.Click += (s, e) =>
            {
                if (huespedCombo.SelectedIndex < 0 || habCombo.SelectedIndex < 0)
                {
                    MessageBox.Show("Selecciona un huésped y una habitación.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (salidaPicker.Value <= entradaPicker.Value)
                {
                    MessageBox.Show("La fecha de salida debe ser posterior a la de entrada.", "Validación",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var huespedSel = huespedes[huespedCombo.SelectedIndex];
                var habSel = habitaciones[habCombo.SelectedIndex];
                int noches = (salidaPicker.Value - entradaPicker.Value).Days;
                decimal total = noches * habSel.Precio;

                var r = new Reservacion
                {
                    Id = isEdit ? reservacion!.Id : 0,
                    HuespedId = huespedSel.Id,
                    HabitacionId = habSel.Id,
                    FechaEntrada = entradaPicker.Value,
                    FechaSalida = salidaPicker.Value,
                    Estado = isEdit ? reservacion!.Estado : "Activa",
                    Total = total,
                    Notas = notasBox.Text.Trim(),
                    NombreHuesped = $"{huespedSel.Nombre} {huespedSel.Apellido}",
                    NumeroHabitacion = habSel.Numero
                };

                if (isEdit)
                    _reservacionService.Update(r, x => x.Id);
                else
                {
                    _reservacionService.Add(r, x => x.Id);
                    habSel.Estado = "Reservada";
                    _habitacionService.Update(habSel, x => x.Id);
                }

                form.Close();
                ShowReservaciones();
            };

            cancelBtn.Click += (s, e) => form.Close();
            form.Controls.AddRange(new Control[] { saveBtn, cancelBtn });
            form.ShowDialog();
        }

        private void ShowReportes()
        {
            ClearContent();

            var title = new Label
            {
                Text = "Reportes",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 25)
            };
            contentPanel.Controls.Add(title);

            var habitaciones = _habitacionService.GetAll();
            var huespedes = _huespedService.GetAll();
            var reservaciones = _reservacionService.GetAll();

            var section1 = new Label
            {
                Text = "Ocupación por Tipo de Habitación",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(99, 179, 237),
                AutoSize = true,
                Location = new Point(20, 85)
            };
            contentPanel.Controls.Add(section1);

            var dgv1 = CreateDataGridView();
            dgv1.Location = new Point(20, 120);
            dgv1.Size = new Size(540, 200);
            dgv1.Columns.Add("Tipo", "Tipo");
            dgv1.Columns.Add("Total", "Total");
            dgv1.Columns.Add("Disponibles", "Disponibles");
            dgv1.Columns.Add("Ocupadas", "Ocupadas");
            dgv1.Columns.Add("IngresosPotenciales", "Ingresos Potenciales");

            var tipos = habitaciones.GroupBy(h => h.Tipo);
            foreach (var grupo in tipos)
            {
                decimal ingresos = grupo.Where(h => h.Estado == "Ocupada").Sum(h => h.Precio);
                dgv1.Rows.Add(grupo.Key, grupo.Count(),
                    grupo.Count(h => h.Estado == "Disponible"),
                    grupo.Count(h => h.Estado == "Ocupada"),
                    $"${ingresos:N2}");
            }
            contentPanel.Controls.Add(dgv1);

            var section2 = new Label
            {
                Text = "Reservaciones por Estado",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(99, 179, 237),
                AutoSize = true,
                Location = new Point(590, 85)
            };
            contentPanel.Controls.Add(section2);

            var dgv2 = CreateDataGridView();
            dgv2.Location = new Point(590, 120);
            dgv2.Size = new Size(540, 200);
            dgv2.Columns.Add("Estado", "Estado");
            dgv2.Columns.Add("Cantidad", "Cantidad");
            dgv2.Columns.Add("Ingresos", "Ingresos");

            var estados = reservaciones.GroupBy(r => r.Estado);
            foreach (var grupo in estados)
            {
                dgv2.Rows.Add(grupo.Key, grupo.Count(), $"${grupo.Sum(r => r.Total):N2}");
            }
            contentPanel.Controls.Add(dgv2);

            var section3 = new Label
            {
                Text = "Huéspedes Más Frecuentes",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(99, 179, 237),
                AutoSize = true,
                Location = new Point(20, 350)
            };
            contentPanel.Controls.Add(section3);

            var dgv3 = CreateDataGridView();
            dgv3.Location = new Point(20, 390);
            dgv3.Size = new Size(1110, 250);
            dgv3.Columns.Add("Huesped", "Huésped");
            dgv3.Columns.Add("Documento", "Documento");
            dgv3.Columns.Add("Reservaciones", "N° Reservaciones");
            dgv3.Columns.Add("GastoTotal", "Gasto Total");

            var topHuespedes = reservaciones
                .GroupBy(r => r.HuespedId)
                .OrderByDescending(g => g.Count())
                .Take(10);

            foreach (var grupo in topHuespedes)
            {
                var huesped = huespedes.FirstOrDefault(h => h.Id == grupo.Key);
                if (huesped != null)
                {
                    dgv3.Rows.Add($"{huesped.Nombre} {huesped.Apellido}", huesped.Documento,
                        grupo.Count(), $"${grupo.Sum(r => r.Total):N2}");
                }
            }
            contentPanel.Controls.Add(dgv3);
        }

        private TextBox CreateFormTextBox(string label, ref int y, Form form)
        {
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(30, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            form.Controls.Add(lbl);
            y += 25;

            var txt = new TextBox
            {
                Size = new Size(450, 35),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            form.Controls.Add(txt);
            y += 50;
            return txt;
        }

        private TextBox CreateFormTextBox(string label, string defaultValue, ref int y, Form form)
        {
            var txt = CreateFormTextBox(label, ref y, form);
            txt.Text = defaultValue;
            return txt;
        }

        private ComboBox CreateFormComboBox(string label, string[] items, string selected, ref int y, Form form)
        {
            var lbl = new Label
            {
                Text = label,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                Location = new Point(30, y),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            form.Controls.Add(lbl);
            y += 25;

            var combo = new ComboBox
            {
                Size = new Size(450, 35),
                Location = new Point(30, y),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            combo.Items.AddRange(items);
            if (!string.IsNullOrEmpty(selected))
                combo.SelectedItem = selected;
            if (combo.SelectedIndex < 0 && combo.Items.Count > 0)
                combo.SelectedIndex = 0;
            form.Controls.Add(combo);
            y += 50;
            return combo;
        }

        private Button CreateActionButton(string text, Color bgColor, Point location)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(190, 38),
                Location = location,
                FlatStyle = FlatStyle.Flat,
                BackColor = bgColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }
    }
}
