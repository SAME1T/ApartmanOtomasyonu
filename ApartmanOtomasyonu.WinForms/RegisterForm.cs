using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ApartmanOtomasyonu.Application.DTOs.Auth;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.WinForms
{
    public class RegisterForm : Form
    {
        private Role _role;
        private Panel pnlMain;
        private Label lblTitle;
        private Label lblRoleInfo;
        private Label lblFullName;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblPassword;
        private TextBox txtFullName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtPassword;
        private Button btnSubmit;
        private Button btnCancel;
        private ProgressBar progressBar;

        public RegisterForm(Role role)
        {
            _role = role;
            InitializeComponent();
        }

        public RegisterForm() : this(Role.Tenant) { }
        public RegisterForm(object apiService) : this(Role.Tenant) { }

        private void InitializeComponent()
        {
            this.Text = "Yeni Hesap Oluştur";
            this.Size = new Size(600, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Main Panel
            pnlMain = new Panel
            {
                Size = new Size(500, 700),
                Location = new Point(50, 50),
                BackColor = Color.White
            };
            pnlMain.Paint += (s, e) =>
            {
                using (var path = new GraphicsPath())
                {
                    path.AddRectangle(new Rectangle(0, 0, pnlMain.Width, pnlMain.Height));
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.White;
                        brush.SurroundColors = new[] { Color.FromArgb(20, 0, 0, 0) };
                        e.Graphics.FillPath(brush, path);
                    }
                }
            };
            this.Controls.Add(pnlMain);

            int y = 40;

            // Role-specific icon and color
            string emoji = GetRoleEmoji(_role);
            Color themeColor = GetRoleColor(_role);

            // Title
            lblTitle = new Label
            {
                Text = $"{emoji} Kayıt Ol",
                Location = new Point(0, y),
                Size = new Size(500, 50),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = themeColor,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lblTitle);
            y += 60;

            // Role Info
            lblRoleInfo = new Label
            {
                Text = $"Rol: {GetRoleDisplayName(_role)}",
                Location = new Point(0, y),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(127, 140, 141),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lblRoleInfo);
            y += 60;

            // Full Name Label
            lblFullName = new Label
            {
                Text = "👤 Ad Soyad",
                Location = new Point(50, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            pnlMain.Controls.Add(lblFullName);
            y += 30;

            // Full Name TextBox
            txtFullName = new TextBox
            {
                Location = new Point(50, y),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtFullName.Enter += (s, e) => txtFullName.BackColor = Color.FromArgb(235, 245, 255);
            txtFullName.Leave += (s, e) =>
            {
                txtFullName.BackColor = Color.White;
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                    txtFullName.BackColor = Color.FromArgb(255, 240, 240);
            };
            pnlMain.Controls.Add(txtFullName);
            y += 60;

            // Email Label
            lblEmail = new Label
            {
                Text = "📧 E-Posta Adresi",
                Location = new Point(50, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            pnlMain.Controls.Add(lblEmail);
            y += 30;

            // Email TextBox
            txtEmail = new TextBox
            {
                Location = new Point(50, y),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtEmail.Enter += (s, e) => txtEmail.BackColor = Color.FromArgb(235, 245, 255);
            txtEmail.Leave += (s, e) =>
            {
                txtEmail.BackColor = Color.White;
                if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
                    txtEmail.BackColor = Color.FromArgb(255, 240, 240);
            };
            pnlMain.Controls.Add(txtEmail);
            y += 60;

            // Phone Label
            lblPhone = new Label
            {
                Text = "📞 Telefon Numarası",
                Location = new Point(50, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            pnlMain.Controls.Add(lblPhone);
            y += 30;

            // Phone TextBox
            txtPhone = new TextBox
            {
                Location = new Point(50, y),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 12),
                BorderStyle = BorderStyle.FixedSingle,
                PlaceholderText = "örn: 5551234567"
            };
            txtPhone.Enter += (s, e) => txtPhone.BackColor = Color.FromArgb(235, 245, 255);
            txtPhone.Leave += (s, e) =>
            {
                txtPhone.BackColor = Color.White;
                if (string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text.Length < 10)
                    txtPhone.BackColor = Color.FromArgb(255, 240, 240);
            };
            pnlMain.Controls.Add(txtPhone);
            y += 60;

            // Password Label
            lblPassword = new Label
            {
                Text = "🔒 Şifre (Min 6 karakter)",
                Location = new Point(50, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(52, 73, 94)
            };
            pnlMain.Controls.Add(lblPassword);
            y += 30;

            // Password TextBox
            txtPassword = new TextBox
            {
                Location = new Point(50, y),
                Size = new Size(400, 35),
                Font = new Font("Segoe UI", 12),
                PasswordChar = '●',
                BorderStyle = BorderStyle.FixedSingle
            };
            txtPassword.Enter += (s, e) => txtPassword.BackColor = Color.FromArgb(235, 245, 255);
            txtPassword.Leave += (s, e) =>
            {
                txtPassword.BackColor = Color.White;
                if (txtPassword.Text.Length < 6)
                    txtPassword.BackColor = Color.FromArgb(255, 240, 240);
            };
            pnlMain.Controls.Add(txtPassword);
            y += 70;

            // Progress Bar (hidden initially)
            progressBar = new ProgressBar
            {
                Location = new Point(50, y),
                Size = new Size(400, 8),
                Style = ProgressBarStyle.Marquee,
                Visible = false
            };
            pnlMain.Controls.Add(progressBar);
            y += 20;

            // Submit Button
            btnSubmit = new Button
            {
                Text = "✅ Kayıt Ol",
                Location = new Point(50, y),
                Size = new Size(400, 55),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = themeColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSubmit.FlatAppearance.BorderSize = 0;
            Color hoverColor = ControlPaint.Light(themeColor, 0.15f);
            btnSubmit.MouseEnter += (s, e) => btnSubmit.BackColor = hoverColor;
            btnSubmit.MouseLeave += (s, e) => btnSubmit.BackColor = themeColor;
            btnSubmit.Click += BtnSubmit_Click;
            pnlMain.Controls.Add(btnSubmit);
            y += 70;

            // Cancel Button
            btnCancel = new Button
            {
                Text = "← İptal",
                Location = new Point(150, y),
                Size = new Size(200, 45),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.MouseEnter += (s, e) => btnCancel.BackColor = Color.FromArgb(149, 165, 166);
            btnCancel.MouseLeave += (s, e) => btnCancel.BackColor = Color.FromArgb(189, 195, 199);
            btnCancel.Click += (s, e) => this.Close();
            pnlMain.Controls.Add(btnCancel);

            // Enter key support
            txtPassword.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    BtnSubmit_Click(btnSubmit, EventArgs.Empty);
                    e.Handled = true;
                }
            };
        }

        private async void BtnSubmit_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("❌ Lütfen ad soyad giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("❌ Lütfen geçerli bir e-posta adresi giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("❌ Şifre en az 6 karakter olmalıdır.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text.Length < 10)
            {
                MessageBox.Show("❌ Lütfen geçerli bir telefon numarası giriniz (10 haneli).", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            btnSubmit.Enabled = false;
            btnCancel.Enabled = false;
            btnSubmit.Text = "⏳ Kayıt yapılıyor...";
            progressBar.Visible = true;

            var dto = new RegisterDto
            {
                FullName = txtFullName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Password = txtPassword.Text,
                Role = _role
            };

            var success = await ApiClient.Instance.RegisterAsync(dto);

            progressBar.Visible = false;

            if (success)
            {
                MessageBox.Show("✅ Kayıt Başarılı!\n\nArtık giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                btnSubmit.Text = "✅ Kayıt Ol";
            }

            btnSubmit.Enabled = true;
            btnCancel.Enabled = true;
        }

        private string GetRoleEmoji(Role role)
        {
            return role switch
            {
                Role.Manager => "👔",
                Role.Owner => "🏠",
                Role.Tenant => "🔑",
                _ => "👤"
            };
        }

        private Color GetRoleColor(Role role)
        {
            return role switch
            {
                Role.Manager => Color.FromArgb(52, 152, 219),
                Role.Owner => Color.FromArgb(46, 204, 113),
                Role.Tenant => Color.FromArgb(230, 126, 34),
                _ => Color.FromArgb(149, 165, 166)
            };
        }

        private string GetRoleDisplayName(Role role)
        {
            return role switch
            {
                Role.Manager => "Yönetici",
                Role.Owner => "Ev Sahibi",
                Role.Tenant => "Kiracı",
                _ => role.ToString()
            };
        }
    }
}
