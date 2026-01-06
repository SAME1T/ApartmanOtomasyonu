using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ApartmanOtomasyonu.Application.DTOs.Auth;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.WinForms
{
    public class LoginForm : Form
    {
        private Panel pnlMain;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;
        private Label lblVersion;

        public LoginForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Apartman Otomasyonu";
            this.Size = new Size(600, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Main Panel (Card)
            pnlMain = new Panel
            {
                Size = new Size(450, 550),
                Location = new Point(75, 75),
                BackColor = Color.White
            };
            pnlMain.Paint += (s, e) =>
            {
                // Soft shadow effect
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

            // Title
            lblTitle = new Label
            {
                Text = "🏢 Hoş Geldiniz",
                Location = new Point(0, y),
                Size = new Size(450, 50),
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Color.FromArgb(41, 128, 185),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lblTitle);
            y += 60;

            // Subtitle
            lblSubtitle = new Label
            {
                Text = "Apartman Yönetim Sistemi",
                Location = new Point(0, y),
                Size = new Size(450, 30),
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.FromArgb(127, 140, 141),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lblSubtitle);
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
                Size = new Size(350, 35),
                Font = new Font("Segoe UI", 12),
                Text = "admin@apartman.local",
                BorderStyle = BorderStyle.FixedSingle
            };
            txtEmail.Enter += (s, e) => txtEmail.BackColor = Color.FromArgb(235, 245, 255);
            txtEmail.Leave += (s, e) => txtEmail.BackColor = Color.White;
            pnlMain.Controls.Add(txtEmail);
            y += 50;

            // Password Label
            lblPassword = new Label
            {
                Text = "🔒 Şifre",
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
                Size = new Size(350, 35),
                Font = new Font("Segoe UI", 12),
                PasswordChar = '●',
                Text = "Admin123!",
                BorderStyle = BorderStyle.FixedSingle
            };
            txtPassword.Enter += (s, e) => txtPassword.BackColor = Color.FromArgb(235, 245, 255);
            txtPassword.Leave += (s, e) => txtPassword.BackColor = Color.White;
            pnlMain.Controls.Add(txtPassword);
            y += 60;

            // Login Button
            btnLogin = new Button
            {
                Text = "🚀 Giriş Yap",
                Location = new Point(50, y),
                Size = new Size(350, 50),
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.FromArgb(41, 128, 185),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = Color.FromArgb(41, 128, 185);
            btnLogin.Click += BtnLogin_Click;
            pnlMain.Controls.Add(btnLogin);
            y += 70;

            // Register Button
            btnRegister = new Button
            {
                Text = "✨ Yeni Hesap Oluştur",
                Location = new Point(50, y),
                Size = new Size(350, 50),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.MouseEnter += (s, e) => btnRegister.BackColor = Color.FromArgb(39, 174, 96);
            btnRegister.MouseLeave += (s, e) => btnRegister.BackColor = Color.FromArgb(46, 204, 113);
            btnRegister.Click += BtnRegister_Click;
            pnlMain.Controls.Add(btnRegister);
            y += 60;

            // Forgot Password Link
            var lnkForgotPassword = new LinkLabel
            {
                Text = "🔐 Şifremi Unuttum",
                Location = new Point(50, y),
                Size = new Size(350, 30),
                Font = new Font("Segoe UI", 11),
                LinkColor = Color.FromArgb(155, 89, 182),
                ActiveLinkColor = Color.FromArgb(142, 68, 173),
                TextAlign = ContentAlignment.MiddleCenter
            };
            lnkForgotPassword.Click += LnkForgotPassword_Click;
            pnlMain.Controls.Add(lnkForgotPassword);

            // Version Label
            lblVersion = new Label
            {
                Text = "v1.0 Sprint-1 | © 2025",
                Location = new Point(0, 620),
                Size = new Size(600, 30),
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(149, 165, 166),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblVersion);

            // Enter key support
            txtPassword.KeyPress += (s, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    BtnLogin_Click(btnLogin, EventArgs.Empty);
                    e.Handled = true;
                }
            };
        }

        private async void BtnLogin_Click(object sender, EventArgs e)
        {
            btnLogin.Enabled = false;
            btnLogin.Text = "⏳ Giriş yapılıyor...";

            var payload = new LoginDto
            {
                Email = txtEmail.Text.Trim(),
                Password = txtPassword.Text
            };

            var response = await ApiClient.Instance.LoginAsync(payload);

            if (response != null && !string.IsNullOrEmpty(response.Token))
            {
                // Set Session
                Session.Token = response.Token;
                Session.UserId = response.Id;
                Session.FullName = response.FullName;
                Session.Email = response.Email;
                Session.Role = response.Role;

                ApiClient.Instance.SetToken(Session.Token);

                // Determine Role and Open Dashboard
                Form dashboard = null;

                if (Session.Role == Role.Admin.ToString())
                    dashboard = new AdminDashboardForm();
                else if (Session.Role == Role.Manager.ToString())
                    dashboard = new ManagerDashboardForm();
                else if (Session.Role == Role.Owner.ToString())
                    dashboard = new OwnerDashboardForm();
                else if (Session.Role == Role.Tenant.ToString())
                    dashboard = new TenantDashboardForm();
                else
                {
                    MessageBox.Show($"Bilinmeyen Rol: {Session.Role}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnLogin.Enabled = true;
                    btnLogin.Text = "🚀 Giriş Yap";
                    return;
                }

                this.Hide();
                dashboard.Show();
            }
            else
            {
                btnLogin.Text = "🚀 Giriş Yap";
            }

            btnLogin.Enabled = true;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            var selectRoleForm = new RegisterSelectRoleForm();
            this.Hide();
            selectRoleForm.ShowDialog();
            this.Show();
        }

        private void LnkForgotPassword_Click(object? sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "🔐 Şifremi Unuttum",
                Size = new Size(450, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White
            };

            string currentEmail = "";
            string currentCode = "";
            int step = 1;

            // Step 1: Email
            var lblStep = new Label { Text = "Adım 1: E-posta adresinizi girin", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };
            var lblEmail = new Label { Text = "E-posta:", Location = new Point(20, 60), AutoSize = true };
            var txtEmail = new TextBox { Location = new Point(20, 85), Size = new Size(390, 30), Font = new Font("Segoe UI", 11) };

            // Step 2: Code
            var lblCode = new Label { Text = "Doğrulama Kodu:", Location = new Point(20, 130), AutoSize = true, Visible = false };
            var txtCode = new TextBox { Location = new Point(20, 155), Size = new Size(200, 30), Font = new Font("Segoe UI", 14), Visible = false };

            // Step 3: New Password
            var lblNewPass = new Label { Text = "Yeni Şifre:", Location = new Point(20, 200), AutoSize = true, Visible = false };
            var txtNewPass = new TextBox { Location = new Point(20, 225), Size = new Size(390, 30), Font = new Font("Segoe UI", 11), UseSystemPasswordChar = true, Visible = false };

            var lblConfirmPass = new Label { Text = "Şifreyi Onayla:", Location = new Point(20, 260), AutoSize = true, Visible = false };
            var txtConfirmPass = new TextBox { Location = new Point(20, 285), Size = new Size(390, 30), Font = new Font("Segoe UI", 11), UseSystemPasswordChar = true, Visible = false };

            var lblMessage = new Label { Text = "", Location = new Point(20, 330), Size = new Size(390, 40), ForeColor = Color.FromArgb(155, 89, 182), Font = new Font("Segoe UI", 10) };

            var btnAction = new Button
            {
                Text = "📧 Kod Gönder",
                Location = new Point(20, 375),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(155, 89, 182),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            var btnCancel = new Button
            {
                Text = "İptal",
                Location = new Point(230, 375),
                Size = new Size(180, 45),
                BackColor = Color.FromArgb(149, 165, 166),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnCancel.Click += (s, ev) => dialog.Close();

            btnAction.Click += async (s, ev) =>
            {
                btnAction.Enabled = false;
                lblMessage.Text = "İşleniyor...";

                if (step == 1)
                {
                    if (string.IsNullOrWhiteSpace(txtEmail.Text))
                    {
                        lblMessage.Text = "E-posta adresi giriniz!";
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                        btnAction.Enabled = true;
                        return;
                    }

                    var result = await ApiClient.Instance.ForgotPasswordAsync(txtEmail.Text);
                    if (result.Success)
                    {
                        currentEmail = txtEmail.Text;
                        step = 2;
                        lblStep.Text = "Adım 2: Kodu girin";
                        lblMessage.Text = "Kod e-posta adresinize gönderildi!";
                        lblMessage.ForeColor = Color.FromArgb(46, 204, 113);
                        lblCode.Visible = true;
                        txtCode.Visible = true;
                        txtEmail.Enabled = false;
                        btnAction.Text = "✓ Kodu Doğrula";
                    }
                    else
                    {
                        lblMessage.Text = result.Message;
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                    }
                }
                else if (step == 2)
                {
                    if (string.IsNullOrWhiteSpace(txtCode.Text))
                    {
                        lblMessage.Text = "Kodu giriniz!";
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                        btnAction.Enabled = true;
                        return;
                    }

                    var result = await ApiClient.Instance.VerifyResetCodeAsync(currentEmail, txtCode.Text);
                    if (result.Success)
                    {
                        currentCode = txtCode.Text;
                        step = 3;
                        lblStep.Text = "Adım 3: Yeni şifrenizi girin";
                        lblMessage.Text = "Kod doğrulandı!";
                        lblMessage.ForeColor = Color.FromArgb(46, 204, 113);
                        lblNewPass.Visible = true;
                        txtNewPass.Visible = true;
                        lblConfirmPass.Visible = true;
                        txtConfirmPass.Visible = true;
                        txtCode.Enabled = false;
                        btnAction.Text = "🔐 Şifreyi Değiştir";
                    }
                    else
                    {
                        lblMessage.Text = result.Message;
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                    }
                }
                else if (step == 3)
                {
                    if (string.IsNullOrWhiteSpace(txtNewPass.Text) || txtNewPass.Text.Length < 6)
                    {
                        lblMessage.Text = "Şifre en az 6 karakter olmalıdır!";
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                        btnAction.Enabled = true;
                        return;
                    }

                    if (txtNewPass.Text != txtConfirmPass.Text)
                    {
                        lblMessage.Text = "Şifreler eşleşmiyor!";
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                        btnAction.Enabled = true;
                        return;
                    }

                    var result = await ApiClient.Instance.ResetPasswordAsync(currentEmail, currentCode, txtNewPass.Text);
                    if (result.Success)
                    {
                        MessageBox.Show("Şifreniz başarıyla güncellendi!\nYeni şifrenizle giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dialog.Close();
                    }
                    else
                    {
                        lblMessage.Text = result.Message;
                        lblMessage.ForeColor = Color.FromArgb(231, 76, 60);
                    }
                }

                btnAction.Enabled = true;
            };

            dialog.Controls.AddRange(new Control[] { lblStep, lblEmail, txtEmail, lblCode, txtCode, lblNewPass, txtNewPass, lblConfirmPass, txtConfirmPass, lblMessage, btnAction, btnCancel });
            dialog.ShowDialog();
        }
    }
}

