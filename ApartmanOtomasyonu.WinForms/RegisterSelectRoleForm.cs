using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ApartmanOtomasyonu.Domain.Enums;

namespace ApartmanOtomasyonu.WinForms
{
    public class RegisterSelectRoleForm : Form
    {
        private Panel pnlMain;
        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnManager;
        private Button btnOwner;
        private Button btnTenant;
        private Button btnBack;

        public RegisterSelectRoleForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Rol Seçimi";
            this.Size = new Size(600, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);

            // Main Panel
            pnlMain = new Panel
            {
                Size = new Size(500, 650),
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

            // Title
            lblTitle = new Label
            {
                Text = "🎭 Rol Seçimi",
                Location = new Point(0, y),
                Size = new Size(500, 50),
                Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Color.FromArgb(142, 68, 173),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lblTitle);
            y += 70;

            // Subtitle
            lblSubtitle = new Label
            {
                Text = "Kayıt olmak istediğiniz kullanıcı tipini seçin",
                Location = new Point(0, y),
                Size = new Size(500, 30),
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(127, 140, 141),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlMain.Controls.Add(lblSubtitle);
            y += 60;

            // Manager Button
            btnManager = CreateRoleButton(
                "👔 Yönetici",
                "Site yönetimi ve daire işlemleri",
                Color.FromArgb(52, 152, 219),
                y
            );
            btnManager.Click += (s, e) => OpenRegister(Role.Manager);
            pnlMain.Controls.Add(btnManager);
            y += 120;

            // Owner Button
            btnOwner = CreateRoleButton(
                "🏠 Ev Sahibi",
                "Daire sahibi olarak kayıt",
                Color.FromArgb(46, 204, 113),
                y
            );
            btnOwner.Click += (s, e) => OpenRegister(Role.Owner);
            pnlMain.Controls.Add(btnOwner);
            y += 120;

            // Tenant Button
            btnTenant = CreateRoleButton(
                "🔑 Kiracı",
                "Kiracı olarak kayıt",
                Color.FromArgb(230, 126, 34),
                y
            );
            btnTenant.Click += (s, e) => OpenRegister(Role.Tenant);
            pnlMain.Controls.Add(btnTenant);
            y += 130;

            // Back Button
            btnBack = new Button
            {
                Text = "← Geri Dön",
                Location = new Point(150, y),
                Size = new Size(200, 45),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(189, 195, 199),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.MouseEnter += (s, e) => btnBack.BackColor = Color.FromArgb(149, 165, 166);
            btnBack.MouseLeave += (s, e) => btnBack.BackColor = Color.FromArgb(189, 195, 199);
            btnBack.Click += (s, e) => this.Close();
            pnlMain.Controls.Add(btnBack);
        }

        private Button CreateRoleButton(string title, string description, Color baseColor, int yPos)
        {
            var panel = new Panel
            {
                Location = new Point(50, yPos),
                Size = new Size(400, 100),
                BackColor = baseColor,
                Cursor = Cursors.Hand
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(15, 20),
                Size = new Size(370, 35),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            panel.Controls.Add(lblTitle);

            var lblDesc = new Label
            {
                Text = description,
                Location = new Point(15, 55),
                Size = new Size(370, 25),
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(236, 240, 241),
                BackColor = Color.Transparent
            };
            panel.Controls.Add(lblDesc);

            // Hover effect
            Color hoverColor = ControlPaint.Light(baseColor, 0.15f);
            panel.MouseEnter += (s, e) => panel.BackColor = hoverColor;
            panel.MouseLeave += (s, e) => panel.BackColor = baseColor;
            
            // Click events propagate to panel
            lblTitle.MouseEnter += (s, e) => panel.BackColor = hoverColor;
            lblTitle.MouseLeave += (s, e) => panel.BackColor = baseColor;
            lblDesc.MouseEnter += (s, e) => panel.BackColor = hoverColor;
            lblDesc.MouseLeave += (s, e) => panel.BackColor = baseColor;

            // Convert panel to button-like behavior
            var btn = new Button
            {
                Location = panel.Location,
                Size = panel.Size,
                FlatStyle = FlatStyle.Flat,
                BackColor = baseColor,
                ForeColor = Color.Transparent,
                Text = "",
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = hoverColor;

            // Add labels to button
            btn.Controls.Add(lblTitle);
            btn.Controls.Add(lblDesc);

            return btn;
        }

        private void OpenRegister(Role role)
        {
            this.Hide();
            var registerForm = new RegisterForm(role);
            registerForm.ShowDialog();
            this.Close();
        }
    }
}
