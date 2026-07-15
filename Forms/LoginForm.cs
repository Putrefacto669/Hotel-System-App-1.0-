using RoomDesk.Models;
using RoomDesk.Services;

namespace RoomDesk.Forms
{
    public class LoginForm : Form
    {
        private Panel mainPanel;
        private Panel loginCard;
        private PictureBox iconBox;
        private Label titleLabel;
        private Label subtitleLabel;
        private Label userLabel;
        private TextBox userTextBox;
        private Label passLabel;
        private TextBox passTextBox;
        private Button loginButton;
        private Label errorLabel;
        private Panel topBar;
        private Label hotelNameLabel;

        private readonly JsonService<Usuario> _usuarioService;

        public LoginForm()
        {
            _usuarioService = new JsonService<Usuario>("usuarios.json");
            InitDefaultUser();
            InitializeComponent();
        }

        private void InitDefaultUser()
        {
            var usuarios = _usuarioService.GetAll();
            if (usuarios.Count == 0)
            {
                _usuarioService.Add(new Usuario
                {
                    Nombre = "admin",
                    Contrasena = "1234",
                    Rol = "Admin"
                }, u => u.Id);
            }
        }

        private void InitializeComponent()
        {
            this.Text = "RoomDesk - Inicio de Sesión";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.FromArgb(15, 23, 42);
            this.DoubleBuffered = true;

            topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(30, 41, 59)
            };

            hotelNameLabel = new Label
            {
                Text = "🏨  RoomDesk",
                Font = new Font("Segoe UI", 15, FontStyle.Bold),
                ForeColor = Color.FromArgb(99, 179, 237),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            topBar.Controls.Add(hotelNameLabel);

            var closeButton = new Button
            {
                Text = "✕",
                Size = new Size(55, 55),
                Dock = DockStyle.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(30, 41, 59),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13),
                Cursor = Cursors.Hand
            };
            closeButton.FlatAppearance.BorderSize = 0;
            closeButton.Click += (s, e) => Application.Exit();
            topBar.Controls.Add(closeButton);
            topBar.BringToFront();

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(15, 23, 42)
            };

            loginCard = new Panel
            {
                Size = new Size(440, 470),
                BackColor = Color.FromArgb(30, 41, 59),
            };
            loginCard.Paint += LoginCard_Paint;

            int cardX = (1100 - 440) / 2;
            int cardY = (700 - 470) / 2 + 15;
            loginCard.Location = new Point(cardX, cardY);

            iconBox = new PictureBox
            {
                Size = new Size(90, 90),
                Location = new Point(175, 30),
                BackColor = Color.Transparent
            };
            iconBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                    iconBox.ClientRectangle, Color.FromArgb(99, 179, 237), Color.FromArgb(56, 189, 248),
                    System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal);
                e.Graphics.FillEllipse(brush, 10, 10, 70, 70);
                TextRenderer.DrawText(e.Graphics, "RD", new Font("Segoe UI", 20, FontStyle.Bold),
                    new Rectangle(10, 22, 70, 50), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            titleLabel = new Label
            {
                Text = "RoomDesk",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                BackColor = Color.Transparent
            };
            titleLabel.Location = new Point((440 - titleLabel.PreferredWidth) / 2, 130);

            subtitleLabel = new Label
            {
                Text = "Sistema de Gestión Hotelera",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                BackColor = Color.Transparent
            };
            subtitleLabel.Location = new Point((440 - subtitleLabel.PreferredWidth) / 2, 172);

            userLabel = new Label
            {
                Text = "USUARIO",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(50, 218),
                BackColor = Color.Transparent
            };

            userTextBox = new TextBox
            {
                Size = new Size(340, 42),
                Location = new Point(50, 240),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(10)
            };

            passLabel = new Label
            {
                Text = "CONTRASEÑA",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 163, 184),
                AutoSize = true,
                Location = new Point(50, 292),
                BackColor = Color.Transparent
            };

            passTextBox = new TextBox
            {
                Size = new Size(340, 42),
                Location = new Point(50, 314),
                Font = new Font("Segoe UI", 12),
                BackColor = Color.FromArgb(15, 23, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true,
                Padding = new Padding(10)
            };

            errorLabel = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(248, 113, 113),
                AutoSize = true,
                Location = new Point(50, 364),
                BackColor = Color.Transparent
            };

            loginButton = new Button
            {
                Text = "INICIAR SESIÓN",
                Size = new Size(340, 50),
                Location = new Point(50, 386),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(56, 189, 248),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            loginButton.FlatAppearance.BorderSize = 0;
            loginButton.Click += LoginButton_Click;

            loginCard.Controls.AddRange(new Control[] {
                iconBox, titleLabel, subtitleLabel, userLabel, userTextBox,
                passLabel, passTextBox, errorLabel, loginButton
            });

            mainPanel.Controls.Add(loginCard);
            this.Controls.Add(mainPanel);
            this.Controls.Add(topBar);

            userTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) loginButton.PerformClick(); };
            passTextBox.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) loginButton.PerformClick(); };
        }

        private void LoginCard_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            int radius = 20;
            using var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius * 2, radius * 2, 180, 90);
            path.AddArc(loginCard.Width - radius * 2, 0, radius * 2, radius * 2, 270, 90);
            path.AddArc(loginCard.Width - radius * 2, loginCard.Height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddArc(0, loginCard.Height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.CloseFigure();
            loginCard.Region = new Region(path);

            using var pen = new Pen(Color.FromArgb(51, 65, 85), 1);
            g.DrawPath(pen, path);
        }

        private void LoginButton_Click(object? sender, EventArgs e)
        {
            string user = userTextBox.Text.Trim();
            string pass = passTextBox.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                errorLabel.Text = "⚠ Por favor ingresa usuario y contraseña";
                ShakeForm();
                return;
            }

            var usuarios = _usuarioService.GetAll();
            var usuario = usuarios.FirstOrDefault(u =>
                u.Nombre.Equals(user, StringComparison.OrdinalIgnoreCase) &&
                u.Contrasena == pass);

            if (usuario != null)
            {
                this.Hide();
                var mainForm = new MainForm(usuario.Nombre);
                mainForm.FormClosed += (s, args) => Application.Exit();
                mainForm.Show();
            }
            else
            {
                errorLabel.Text = "⚠ Credenciales incorrectas. Intenta de nuevo.";
                ShakeForm();
                passTextBox.Clear();
                passTextBox.Focus();
            }
        }

        private void ShakeForm()
        {
            var original = this.Location;
            var rng = new Random();
            for (int i = 0; i < 6; i++)
            {
                this.Location = new Point(original.X + rng.Next(-8, 9), original.Y + rng.Next(-4, 5));
                System.Threading.Thread.Sleep(30);
            }
            this.Location = original;
        }
    }
}
