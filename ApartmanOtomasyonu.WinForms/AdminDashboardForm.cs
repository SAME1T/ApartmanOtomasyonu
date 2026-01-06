using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ApartmanOtomasyonu.WinForms
{
    public class AdminDashboardForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblWelcome;
        private Label lblRole;
        private Button btnLogout;

        // Sidebar buttons
        private Button btnDashboard;
        private Button btnUsers;
        private Button btnContracts;
        private Button btnLogs;
        private Button btnApartments;
        private Button btnUnits;

        // Content controls
        private Label lblContentTitle;
        private DataGridView dgvData;
        private Panel pnlActions;

        private bool isLoggingOut = false;

        public AdminDashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1300, 850);
            this.Text = "Admin Dashboard - Apartman Otomasyonu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header Panel
            pnlHeader = new Panel
            {
                Size = new Size(1300, 70),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(192, 57, 43) // Kırmızı tema
            };
            this.Controls.Add(pnlHeader);

            lblWelcome = new Label
            {
                Text = $"👑 Hoş geldin, {Session.FullName}",
                Location = new Point(220, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };
            pnlHeader.Controls.Add(lblWelcome);

            lblRole = new Label
            {
                Text = "Sistem Yöneticisi",
                Location = new Point(220, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(236, 240, 241)
            };
            pnlHeader.Controls.Add(lblRole);

            btnLogout = new Button
            {
                Text = "🚪 Çıkış Yap",
                Location = new Point(1150, 18),
                Size = new Size(120, 35),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(231, 76, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;
            pnlHeader.Controls.Add(btnLogout);

            // Sidebar
            pnlSidebar = new Panel
            {
                Size = new Size(200, 780),
                Location = new Point(0, 70),
                BackColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(pnlSidebar);

            int btnY = 15;
            int btnHeight = 45;
            int gap = 5;

            btnDashboard = CreateSidebarButton("📊 Dashboard", btnY); btnY += btnHeight + gap;
            btnDashboard.Click += (s, e) => LoadDashboard();

            btnUsers = CreateSidebarButton("👥 Kullanıcılar", btnY); btnY += btnHeight + gap;
            btnUsers.Click += (s, e) => LoadUsers();

            btnContracts = CreateSidebarButton("📝 Sözleşmeler", btnY); btnY += btnHeight + gap;
            btnContracts.Click += (s, e) => LoadContracts();

            btnApartments = CreateSidebarButton("🏢 Apartmanlar", btnY); btnY += btnHeight + gap;
            btnApartments.Click += (s, e) => LoadApartments();

            btnUnits = CreateSidebarButton("🚪 Daireler", btnY); btnY += btnHeight + gap;
            btnUnits.Click += (s, e) => LoadUnits();

            btnLogs = CreateSidebarButton("📋 Sistem Logları", btnY); btnY += btnHeight + gap;
            btnLogs.Click += (s, e) => LoadLogs();

            var btnPending = CreateSidebarButton("⏳ Bekleyen Onaylar", btnY); btnY += btnHeight + gap;
            btnPending.Click += (s, e) => LoadPendingApprovals();

            // Content Panel
            pnlContent = new Panel
            {
                Size = new Size(1080, 760),
                Location = new Point(210, 80),
                BackColor = Color.White
            };
            this.Controls.Add(pnlContent);

            lblContentTitle = new Label
            {
                Location = new Point(20, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };
            pnlContent.Controls.Add(lblContentTitle);

            pnlActions = new Panel
            {
                Size = new Size(1040, 50),
                Location = new Point(20, 55),
                BackColor = Color.Transparent
            };
            pnlContent.Controls.Add(pnlActions);

            dgvData = new DataGridView
            {
                Location = new Point(20, 115),
                Size = new Size(1040, 630),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(192, 57, 43);
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvData.ColumnHeadersHeight = 40;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 245);
            pnlContent.Controls.Add(dgvData);
        }

        private Button CreateSidebarButton(string text, int yPos)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(0, yPos),
                Size = new Size(200, 45),
                Font = new Font("Segoe UI", 11),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(192, 57, 43);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(44, 62, 80);
            pnlSidebar.Controls.Add(btn);
            return btn;
        }

        private Button CreateActionButton(string text, Color color, int xPos)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(xPos, 5),
                Size = new Size(150, 40),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        #region Load Methods

        private void LoadDashboard()
        {
            lblContentTitle.Text = "📊 Admin Dashboard - Sistem Özeti";
            pnlActions.Controls.Clear();
            ClearExtraControls();
            dgvData.Visible = false; // Dashboard'da grid gizle

            // Ana container panel
            var dashboardPanel = new Panel
            {
                Location = new Point(20, 115),
                Size = new Size(1040, 600),
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            // ====== BÖLÜM 1: İSTATİSTİK KARTLARI ======
            var lblStatsTitle = new Label
            {
                Text = "📈 Genel İstatistikler",
                Location = new Point(0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblStatsTitle);

            var cards = new[]
            {
                ("👥", "Toplam Kullanıcı", "0", Color.FromArgb(52, 152, 219)),
                ("👔", "Yöneticiler", "0", Color.FromArgb(155, 89, 182)),
                ("🏠", "Ev Sahipleri", "0", Color.FromArgb(46, 204, 113)),
                ("🔑", "Kiracılar", "0", Color.FromArgb(230, 126, 34))
            };

            for (int i = 0; i < cards.Length; i++)
            {
                var card = CreateStatCard(cards[i].Item1, cards[i].Item2, cards[i].Item3, cards[i].Item4, (i % 4) * 250, 30);
                dashboardPanel.Controls.Add(card);
            }

            var cards2 = new[]
            {
                ("🏢", "Apartmanlar", "0", Color.FromArgb(52, 73, 94)),
                ("🚪", "Toplam Daire", "0", Color.FromArgb(41, 128, 185)),
                ("📝", "Aktif Sözleşme", "0", Color.FromArgb(39, 174, 96)),
                ("📋", "Sistem Logu", "0", Color.FromArgb(192, 57, 43))
            };

            for (int i = 0; i < cards2.Length; i++)
            {
                var card = CreateStatCard(cards2[i].Item1, cards2[i].Item2, cards2[i].Item3, cards2[i].Item4, (i % 4) * 250, 150);
                dashboardPanel.Controls.Add(card);
            }

            // ====== BÖLÜM 2: KULLANICI DAĞILIMI ======
            var lblDistTitle = new Label
            {
                Text = "👤 Kullanıcı Dağılımı",
                Location = new Point(0, 280),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblDistTitle);

            var distPanel = new Panel
            {
                Location = new Point(0, 310),
                Size = new Size(500, 140),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            distPanel.Name = "pnlDistribution";
            dashboardPanel.Controls.Add(distPanel);

            // ====== BÖLÜM 3: SON AKTİVİTELER ======
            var lblActivityTitle = new Label
            {
                Text = "🕐 Son Aktiviteler",
                Location = new Point(520, 280),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblActivityTitle);

            var activityList = new ListBox
            {
                Location = new Point(520, 310),
                Size = new Size(480, 140),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };
            activityList.Name = "lstActivity";
            dashboardPanel.Controls.Add(activityList);

            // ====== BÖLÜM 4: SİSTEM DURUMU ======
            var lblSystemTitle = new Label
            {
                Text = "⚡ Sistem Durumu",
                Location = new Point(0, 460),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblSystemTitle);

            var systemPanel = new Panel
            {
                Location = new Point(0, 490),
                Size = new Size(1000, 80),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            systemPanel.Name = "pnlSystem";
            dashboardPanel.Controls.Add(systemPanel);

            pnlContent.Controls.Add(dashboardPanel);
            LoadDashboardStats(dashboardPanel);
        }

        private async void LoadDashboardStats(Panel dashboardPanel)
        {
            try
            {
                var stats = await ApiClient.Instance.GetAdminStatsAsync();
                var logs = await ApiClient.Instance.GetLogsAsync(100);
                var apartments = await ApiClient.Instance.GetApartmentsAsync();
                var contracts = await ApiClient.Instance.GetContractsAsync();

                // İstatistik kartlarını güncelle (ilk 8 kontrol = stat cards)
                // Index: 0=title, 1-4=first row cards, 5-8=second row cards
                if (stats != null)
                {
                    int cardIndex = 1; // 0 is the title label
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], stats.TotalUsers.ToString());
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], stats.ManagerCount.ToString());
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], stats.OwnerCount.ToString());
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], stats.TenantCount.ToString());
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], apartments?.Count.ToString() ?? "0");
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], stats.TotalUnits.ToString());
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], stats.ActiveContracts.ToString());
                    UpdateStatCard(dashboardPanel.Controls[cardIndex++], logs?.Count.ToString() ?? "0");
                }

                // Kullanıcı dağılımı panelini bul ve doldur
                var distPanel = dashboardPanel.Controls.Find("pnlDistribution", true).FirstOrDefault() as Panel;
                if (distPanel != null && stats != null)
                {
                    distPanel.Controls.Clear();
                    int total = stats.TotalUsers > 0 ? stats.TotalUsers : 1;
                    
                    // Yönetici oranı
                    AddDistributionBar(distPanel, "👔 Yöneticiler", stats.ManagerCount, total, Color.FromArgb(155, 89, 182), 10);
                    // Ev Sahibi oranı
                    AddDistributionBar(distPanel, "🏠 Ev Sahipleri", stats.OwnerCount, total, Color.FromArgb(46, 204, 113), 45);
                    // Kiracı oranı
                    AddDistributionBar(distPanel, "🔑 Kiracılar", stats.TenantCount, total, Color.FromArgb(230, 126, 34), 80);
                }

                // Son aktiviteler listesini doldur
                var activityList = dashboardPanel.Controls.Find("lstActivity", true).FirstOrDefault() as ListBox;
                if (activityList != null && logs != null)
                {
                    activityList.Items.Clear();
                    var recentLogs = logs.Take(10).ToList();
                    foreach (var log in recentLogs)
                    {
                        var time = log.CreatedAt.ToString("dd.MM HH:mm");
                        activityList.Items.Add($"[{time}] {log.UserName}: {log.Action} - {log.Description}");
                    }
                    if (activityList.Items.Count == 0)
                        activityList.Items.Add("Henüz aktivite kaydı yok.");
                }

                // Sistem durumu panelini doldur
                var systemPanel = dashboardPanel.Controls.Find("pnlSystem", true).FirstOrDefault() as Panel;
                if (systemPanel != null)
                {
                    systemPanel.Controls.Clear();
                    
                    int activeContracts = contracts?.Count(c => c.IsActive) ?? 0;
                    int totalContracts = contracts?.Count ?? 1;
                    int pendingContracts = contracts?.Count(c => c.Status == 0 || c.Status == 1) ?? 0;

                    // API durumu
                    AddSystemStatus(systemPanel, "🌐 API Durumu", "Çalışıyor ✅", Color.FromArgb(39, 174, 96), 10, 15);
                    // Veritabanı durumu  
                    AddSystemStatus(systemPanel, "💾 Veritabanı", "Bağlı ✅", Color.FromArgb(39, 174, 96), 200, 15);
                    // Aktif sözleşme oranı
                    var contractRate = totalContracts > 0 ? (activeContracts * 100 / totalContracts) : 0;
                    AddSystemStatus(systemPanel, "📝 Sözleşme Aktiflik", $"%{contractRate}", contractRate > 50 ? Color.FromArgb(39, 174, 96) : Color.FromArgb(230, 126, 34), 400, 15);
                    // Bekleyen sözleşmeler
                    AddSystemStatus(systemPanel, "⏳ Bekleyen Sözleşme", pendingContracts.ToString(), pendingContracts > 0 ? Color.FromArgb(230, 126, 34) : Color.FromArgb(39, 174, 96), 600, 15);
                    // Son log zamanı
                    var lastLog = logs?.FirstOrDefault();
                    var lastLogTime = lastLog != null ? lastLog.CreatedAt.ToString("dd.MM HH:mm") : "-";
                    AddSystemStatus(systemPanel, "📋 Son Log", lastLogTime, Color.FromArgb(52, 152, 219), 800, 15);
                }
            }
            catch { }
        }

        private void AddDistributionBar(Panel parent, string label, int value, int total, Color color, int yPos)
        {
            var percentage = total > 0 ? (int)((double)value / total * 100) : 0;
            
            var lbl = new Label
            {
                Text = label,
                Location = new Point(10, yPos),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 9)
            };
            parent.Controls.Add(lbl);

            var barBg = new Panel
            {
                Location = new Point(140, yPos + 2),
                Size = new Size(250, 16),
                BackColor = Color.FromArgb(236, 240, 241)
            };
            parent.Controls.Add(barBg);

            var barFill = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size((int)(250 * percentage / 100.0), 16),
                BackColor = color
            };
            barBg.Controls.Add(barFill);

            var lblValue = new Label
            {
                Text = $"{value} (%{percentage})",
                Location = new Point(400, yPos),
                Size = new Size(80, 20),
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = color
            };
            parent.Controls.Add(lblValue);
        }

        private void AddSystemStatus(Panel parent, string label, string value, Color valueColor, int xPos, int yPos)
        {
            var lbl = new Label
            {
                Text = label + ":",
                Location = new Point(xPos, yPos),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            parent.Controls.Add(lbl);

            var lblValue = new Label
            {
                Text = value,
                Location = new Point(xPos, yPos + 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = valueColor
            };
            parent.Controls.Add(lblValue);
        }

        private Panel CreateStatCard(string emoji, string title, string value, Color color, int xPos, int yPos)
        {
            var card = new Panel { Location = new Point(xPos, yPos), Size = new Size(250, 130), BackColor = color };
            card.Controls.Add(new Label { Text = emoji, Location = new Point(15, 12), AutoSize = true, Font = new Font("Segoe UI", 28) });
            card.Controls.Add(new Label { Text = title, Location = new Point(15, 60), AutoSize = true, Font = new Font("Segoe UI", 11), ForeColor = Color.White });
            card.Controls.Add(new Label { Text = value, Location = new Point(15, 90), AutoSize = true, Font = new Font("Segoe UI", 20, FontStyle.Bold), ForeColor = Color.White, Tag = "value" });
            return card;
        }

        private void UpdateStatCard(Control card, string value)
        {
            foreach (Control c in card.Controls)
                if (c.Tag?.ToString() == "value") { c.Text = value; break; }
        }

        private async void LoadUsers()
        {
            lblContentTitle.Text = "👥 Kullanıcı Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = true;

            var btnAdd = CreateActionButton("➕ Yeni Kullanıcı", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddUser_Click;
            pnlActions.Controls.Add(btnAdd);

            var btnEdit = CreateActionButton("✏️ Düzenle", Color.FromArgb(52, 152, 219), 160);
            btnEdit.Click += BtnEditUser_Click;
            pnlActions.Controls.Add(btnEdit);

            var btnDelete = CreateActionButton("🗑️ Sil", Color.FromArgb(231, 76, 60), 320);
            btnDelete.Click += BtnDeleteUser_Click;
            pnlActions.Controls.Add(btnDelete);

            var users = await ApiClient.Instance.GetAllUsersAdminAsync();
            dgvData.DataSource = users;
            FormatUserColumns();
        }

        private async void LoadContracts()
        {
            lblContentTitle.Text = "📝 Sözleşme Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = true;

            var btnDelete = CreateActionButton("🗑️ Sözleşme Sil", Color.FromArgb(231, 76, 60), 0);
            btnDelete.Click += BtnDeleteContract_Click;
            pnlActions.Controls.Add(btnDelete);

            var contracts = await ApiClient.Instance.GetAllContractsAdminAsync();
            dgvData.DataSource = contracts;
            FormatContractColumns();
        }

        private async void LoadApartments()
        {
            lblContentTitle.Text = "🏢 Apartman Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = true;

            var btnAdd = CreateActionButton("➕ Yeni Apartman", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddApartment_Click;
            pnlActions.Controls.Add(btnAdd);

            var apartments = await ApiClient.Instance.GetApartmentsAsync();
            dgvData.DataSource = apartments;
            FormatApartmentColumns();
        }

        private async void LoadUnits()
        {
            lblContentTitle.Text = "🚪 Daire Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = true;

            var btnAdd = CreateActionButton("➕ Yeni Daire", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddUnit_Click;
            pnlActions.Controls.Add(btnAdd);

            var units = await ApiClient.Instance.GetUnitsAsync();
            dgvData.DataSource = units;
            FormatUnitColumns();
        }

        private async void LoadLogs()
        {
            lblContentTitle.Text = "📋 Sistem Logları - Tüm İşlem Kayıtları";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = true;

            // Yenile butonu
            var btnRefresh = CreateActionButton("🔄 Yenile", Color.FromArgb(52, 152, 219), 0);
            btnRefresh.Click += (s, e) => LoadLogs();
            pnlActions.Controls.Add(btnRefresh);

            // Log temizle butonu
            var btnClear = CreateActionButton("🗑️ Logları Temizle", Color.FromArgb(231, 76, 60), 160);
            btnClear.Click += async (s, e) =>
            {
                var confirm = MessageBox.Show("Tüm sistem loglarını silmek istediğinize emin misiniz?", "Log Temizle", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm == DialogResult.Yes)
                {
                    MessageBox.Show("Log temizleme özelliği henüz aktif değil.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            pnlActions.Controls.Add(btnClear);

            // Tüm logları çek
            var logs = await ApiClient.Instance.GetLogsAsync(500);
            dgvData.DataSource = logs?.OrderByDescending(l => l.CreatedAt).ToList();
            FormatLogColumns();

            // CellFormatting ile renkli gösterim
            dgvData.CellFormatting -= DgvLogs_CellFormatting;
            dgvData.CellFormatting += DgvLogs_CellFormatting;
        }

        private void DgvLogs_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvData.Columns[e.ColumnIndex].Name == "Action" && e.Value != null)
            {
                var action = e.Value.ToString();
                if (action!.Contains("CREATE") || action.Contains("Oluştur"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (action.Contains("DELETE") || action.Contains("Sil"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(231, 76, 60);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (action.Contains("UPDATE") || action.Contains("Güncelle"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(230, 126, 34);
                    e.CellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                }
                else if (action.Contains("LOGIN") || action.Contains("Giriş"))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(52, 152, 219);
                }
            }
        }

        private async void LoadPendingApprovals()
        {
            lblContentTitle.Text = "⏳ Bekleyen Kullanıcı Onayları";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = true;

            var btnApprove = CreateActionButton("✅ Onayla", Color.FromArgb(46, 204, 113), 0);
            btnApprove.Click += BtnApproveUser_Click;
            pnlActions.Controls.Add(btnApprove);

            var btnReject = CreateActionButton("❌ Reddet", Color.FromArgb(231, 76, 60), 160);
            btnReject.Click += BtnRejectUser_Click;
            pnlActions.Controls.Add(btnReject);

            var btnRefresh = CreateActionButton("🔄 Yenile", Color.FromArgb(52, 152, 219), 320);
            btnRefresh.Click += (s, e) => LoadPendingApprovals();
            pnlActions.Controls.Add(btnRefresh);

            var pending = await ApiClient.Instance.GetPendingUsersAsync();
            dgvData.DataSource = pending;
            FormatPendingColumns();

            if (pending?.Count == 0)
            {
                MessageBox.Show("Bekleyen onay bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void BtnApproveUser_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen onaylanacak kullanıcıyı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = Convert.ToInt64(dgvData.SelectedRows[0].Cells["Id"].Value);
            var userName = dgvData.SelectedRows[0].Cells["FullName"].Value?.ToString();

            var confirm = MessageBox.Show($"{userName} kullanıcısını onaylamak istiyor musunuz?", "Kullanıcı Onaylama", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                var result = await ApiClient.Instance.ApproveUserAsync(userId);
                if (result)
                {
                    MessageBox.Show($"{userName} kullanıcısı onaylandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingApprovals();
                }
                else
                {
                    MessageBox.Show("Onaylama işlemi başarısız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void BtnRejectUser_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen reddedilecek kullanıcıyı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var userId = Convert.ToInt64(dgvData.SelectedRows[0].Cells["Id"].Value);
            var userName = dgvData.SelectedRows[0].Cells["FullName"].Value?.ToString();

            var confirm = MessageBox.Show($"{userName} kullanıcısını reddetmek ve hesabını silmek istiyor musunuz?", "Kullanıcı Reddetme", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                var result = await ApiClient.Instance.RejectUserAsync(userId);
                if (result)
                {
                    MessageBox.Show($"{userName} kullanıcısı reddedildi ve silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingApprovals();
                }
                else
                {
                    MessageBox.Show("Reddetme işlemi başarısız!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FormatPendingColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("FullName")) dgvData.Columns["FullName"].HeaderText = "Ad Soyad";
            if (dgvData.Columns.Contains("Email")) dgvData.Columns["Email"].HeaderText = "E-posta";
            if (dgvData.Columns.Contains("Phone")) dgvData.Columns["Phone"].HeaderText = "Telefon";
            if (dgvData.Columns.Contains("Role")) dgvData.Columns["Role"].HeaderText = "Rol";
            if (dgvData.Columns.Contains("CreatedAt")) dgvData.Columns["CreatedAt"].HeaderText = "Kayıt Tarihi";
            if (dgvData.Columns.Contains("IsApproved")) dgvData.Columns["IsApproved"].HeaderText = "Onaylı";
        }

        private void ClearExtraControls()
        {
            var toRemove = pnlContent.Controls.Cast<Control>()
                .Where(c => c != lblContentTitle && c != pnlActions && c != dgvData).ToList();
            foreach (var c in toRemove) { pnlContent.Controls.Remove(c); c.Dispose(); }
        }

        #endregion

        #region Format Columns

        private void FormatUserColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("FullName")) dgvData.Columns["FullName"].HeaderText = "Ad Soyad";
            if (dgvData.Columns.Contains("Email")) dgvData.Columns["Email"].HeaderText = "E-posta";
            if (dgvData.Columns.Contains("Role")) dgvData.Columns["Role"].HeaderText = "Rol";
            if (dgvData.Columns.Contains("CreatedAt")) dgvData.Columns["CreatedAt"].HeaderText = "Kayıt Tarihi";
            if (dgvData.Columns.Contains("UpdatedAt")) dgvData.Columns["UpdatedAt"].HeaderText = "Güncelleme";
        }

        private void FormatContractColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UnitId")) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns.Contains("UnitInfo")) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns.Contains("OwnerId")) dgvData.Columns["OwnerId"].Visible = false;
            if (dgvData.Columns.Contains("OwnerName")) dgvData.Columns["OwnerName"].HeaderText = "Ev Sahibi";
            if (dgvData.Columns.Contains("TenantId")) dgvData.Columns["TenantId"].Visible = false;
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            if (dgvData.Columns.Contains("StartDate")) dgvData.Columns["StartDate"].HeaderText = "Başlangıç";
            if (dgvData.Columns.Contains("EndDate")) dgvData.Columns["EndDate"].HeaderText = "Bitiş";
            if (dgvData.Columns.Contains("MonthlyRent")) dgvData.Columns["MonthlyRent"].HeaderText = "Kira (₺)";
            if (dgvData.Columns.Contains("Deposit")) dgvData.Columns["Deposit"].HeaderText = "Depozito (₺)";
            if (dgvData.Columns.Contains("PaymentDay")) dgvData.Columns["PaymentDay"].HeaderText = "Ödeme Günü";
            if (dgvData.Columns.Contains("Notes")) dgvData.Columns["Notes"].HeaderText = "Notlar";
            if (dgvData.Columns.Contains("IsActive")) dgvData.Columns["IsActive"].HeaderText = "Aktif?";
        }

        private void FormatApartmentColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("Name")) dgvData.Columns["Name"].HeaderText = "Apartman Adı";
            if (dgvData.Columns.Contains("Address")) dgvData.Columns["Address"].HeaderText = "Adres";
            if (dgvData.Columns.Contains("BlockCount")) dgvData.Columns["BlockCount"].HeaderText = "Blok Sayısı";
        }

        private void FormatUnitColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("ApartmentId")) dgvData.Columns["ApartmentId"].Visible = false;
            if (dgvData.Columns.Contains("ApartmentName")) dgvData.Columns["ApartmentName"].HeaderText = "Apartman";
            if (dgvData.Columns.Contains("Block")) dgvData.Columns["Block"].HeaderText = "Blok";
            if (dgvData.Columns.Contains("Floor")) dgvData.Columns["Floor"].HeaderText = "Kat";
            if (dgvData.Columns.Contains("DoorNo")) dgvData.Columns["DoorNo"].HeaderText = "Kapı No";
            if (dgvData.Columns.Contains("Type")) dgvData.Columns["Type"].HeaderText = "Tip";
            if (dgvData.Columns.Contains("OwnerId")) dgvData.Columns["OwnerId"].Visible = false;
            if (dgvData.Columns.Contains("OwnerName")) dgvData.Columns["OwnerName"].HeaderText = "Ev Sahibi";
            if (dgvData.Columns.Contains("TenantId")) dgvData.Columns["TenantId"].Visible = false;
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            if (dgvData.Columns.Contains("IsEmpty")) dgvData.Columns["IsEmpty"].HeaderText = "Boş?";
        }

        private void FormatLogColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UserId")) dgvData.Columns["UserId"].Visible = false;
            if (dgvData.Columns.Contains("UserName")) dgvData.Columns["UserName"].HeaderText = "Kullanıcı";
            if (dgvData.Columns.Contains("Action")) dgvData.Columns["Action"].HeaderText = "İşlem";
            if (dgvData.Columns.Contains("EntityType")) dgvData.Columns["EntityType"].HeaderText = "Tür";
            if (dgvData.Columns.Contains("EntityId")) dgvData.Columns["EntityId"].HeaderText = "Kayıt ID";
            if (dgvData.Columns.Contains("OldValue")) dgvData.Columns["OldValue"].HeaderText = "Eski Değer";
            if (dgvData.Columns.Contains("NewValue")) dgvData.Columns["NewValue"].HeaderText = "Yeni Değer";
            if (dgvData.Columns.Contains("Description")) dgvData.Columns["Description"].HeaderText = "Açıklama";
            if (dgvData.Columns.Contains("IpAddress")) dgvData.Columns["IpAddress"].Visible = false;
            if (dgvData.Columns.Contains("CreatedAt")) dgvData.Columns["CreatedAt"].HeaderText = "Tarih";
        }

        #endregion

        #region User Actions

        private async void BtnAddUser_Click(object? sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "Yeni Kullanıcı Ekle",
                Size = new Size(450, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblName = new Label { Text = "Ad Soyad:", Location = new Point(20, 20), AutoSize = true };
            var txtName = new TextBox { Location = new Point(20, 45), Size = new Size(390, 25) };

            var lblEmail = new Label { Text = "E-posta:", Location = new Point(20, 80), AutoSize = true };
            var txtEmail = new TextBox { Location = new Point(20, 105), Size = new Size(390, 25) };

            var lblPass = new Label { Text = "Şifre:", Location = new Point(20, 140), AutoSize = true };
            var txtPass = new TextBox { Location = new Point(20, 165), Size = new Size(390, 25), UseSystemPasswordChar = true };

            var lblRole = new Label { Text = "Rol:", Location = new Point(20, 200), AutoSize = true };
            var cmbRole = new ComboBox { Location = new Point(20, 225), Size = new Size(390, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "Manager (Yönetici)", "Owner (Ev Sahibi)", "Tenant (Kiracı)" });
            cmbRole.SelectedIndex = 2;

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(310, 290),
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
                {
                    MessageBox.Show("Tüm alanları doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = await ApiClient.Instance.CreateUserAsync(new CreateAdminUserRequest
                {
                    FullName = txtName.Text,
                    Email = txtEmail.Text,
                    Password = txtPass.Text,
                    Role = cmbRole.SelectedIndex + 1 // API enum 1'den başlıyor (Admin=1, Manager=2...)
                });

                if (result != null)
                {
                    MessageBox.Show("Kullanıcı eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadUsers();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblName, txtName, lblEmail, txtEmail, lblPass, txtPass, lblRole, cmbRole, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnEditUser_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek istediğiniz kullanıcıyı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvData.SelectedRows[0];
            var userId = Convert.ToInt64(row.Cells["Id"].Value);
            var currentName = row.Cells["FullName"].Value?.ToString() ?? "";
            var currentEmail = row.Cells["Email"].Value?.ToString() ?? "";
            var currentRole = row.Cells["Role"].Value?.ToString() ?? "";

            using var dialog = new Form
            {
                Text = "Kullanıcı Düzenle",
                Size = new Size(450, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblName = new Label { Text = "Ad Soyad:", Location = new Point(20, 20), AutoSize = true };
            var txtName = new TextBox { Location = new Point(20, 45), Size = new Size(390, 25), Text = currentName };

            var lblEmail = new Label { Text = "E-posta:", Location = new Point(20, 80), AutoSize = true };
            var txtEmail = new TextBox { Location = new Point(20, 105), Size = new Size(390, 25), Text = currentEmail };

            var lblPass = new Label { Text = "Yeni Şifre (boş bırakılabilir):", Location = new Point(20, 140), AutoSize = true };
            var txtPass = new TextBox { Location = new Point(20, 165), Size = new Size(390, 25), UseSystemPasswordChar = true };

            var lblRole = new Label { Text = "Rol:", Location = new Point(20, 200), AutoSize = true };
            var cmbRole = new ComboBox { Location = new Point(20, 225), Size = new Size(390, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Admin", "Manager", "Owner", "Tenant" });
            // Mevcut rolü SelectedIndex'e dönüştür (Admin=1 -> index 0, Manager=2 -> index 1 ...)
            cmbRole.SelectedIndex = currentRole switch { "Admin" => 0, "Manager" => 1, "Owner" => 2, "Tenant" => 3, _ => 2 };

            var btnSave = new Button
            {
                Text = "Güncelle",
                Location = new Point(310, 290),
                Size = new Size(100, 40),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                var result = await ApiClient.Instance.UpdateUserAsync(userId, new UpdateAdminUserRequest
                {
                    FullName = txtName.Text,
                    Email = txtEmail.Text,
                    Password = string.IsNullOrWhiteSpace(txtPass.Text) ? null : txtPass.Text,
                    Role = cmbRole.SelectedIndex + 1 // API enum 1'den başlıyor (Admin=1, Manager=2...)
                });

                if (result)
                {
                    MessageBox.Show("Kullanıcı güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadUsers();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblName, txtName, lblEmail, txtEmail, lblPass, txtPass, lblRole, cmbRole, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kullanıcıyı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvData.SelectedRows[0];
            var userId = Convert.ToInt64(row.Cells["Id"].Value);
            var userName = row.Cells["FullName"].Value?.ToString() ?? "";

            if (userId == Session.UserId)
            {
                MessageBox.Show("Kendinizi silemezsiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"{userName} kullanıcısını silmek istediğinizden emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var result = await ApiClient.Instance.DeleteUserAsync(userId);
                if (result)
                {
                    MessageBox.Show("Kullanıcı silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
            }
        }

        private async void BtnDeleteContract_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz sözleşmeyi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvData.SelectedRows[0];
            var contractId = Convert.ToInt64(row.Cells["Id"].Value);

            var confirm = MessageBox.Show("Bu sözleşmeyi silmek istediğinizden emin misiniz?\n(Kiracı ataması da kaldırılacak)",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                var result = await ApiClient.Instance.DeleteContractAsync(contractId);
                if (result)
                {
                    MessageBox.Show("Sözleşme silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadContracts();
                }
            }
        }

        private async void BtnAddApartment_Click(object? sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "Yeni Apartman Ekle",
                Size = new Size(400, 280),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblName = new Label { Text = "Apartman Adı:", Location = new Point(20, 20), AutoSize = true };
            var txtName = new TextBox { Location = new Point(20, 45), Size = new Size(340, 25) };

            var lblAddress = new Label { Text = "Adres:", Location = new Point(20, 80), AutoSize = true };
            var txtAddress = new TextBox { Location = new Point(20, 105), Size = new Size(340, 25) };

            var lblBlocks = new Label { Text = "Blok Sayısı:", Location = new Point(20, 140), AutoSize = true };
            var numBlocks = new NumericUpDown { Location = new Point(20, 165), Size = new Size(100, 25), Minimum = 1, Maximum = 50, Value = 1 };

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(260, 200),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Apartman adı zorunludur!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = await ApiClient.Instance.CreateApartmentAsync(new CreateApartmentRequest
                {
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    BlockCount = (int)numBlocks.Value
                });

                if (result != null)
                {
                    MessageBox.Show("Apartman eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadApartments();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblName, txtName, lblAddress, txtAddress, lblBlocks, numBlocks, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAddUnit_Click(object? sender, EventArgs e)
        {
            var apartments = await ApiClient.Instance.GetApartmentsAsync();
            if (apartments == null || apartments.Count == 0)
            {
                MessageBox.Show("Önce apartman eklemelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = "Yeni Daire Ekle",
                Size = new Size(400, 350),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblApt = new Label { Text = "Apartman:", Location = new Point(20, 20), AutoSize = true };
            var cmbApt = new ComboBox { Location = new Point(20, 45), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbApt.DisplayMember = "Name";
            cmbApt.ValueMember = "Id";
            cmbApt.DataSource = apartments;

            var lblBlock = new Label { Text = "Blok:", Location = new Point(20, 80), AutoSize = true };
            var txtBlock = new TextBox { Location = new Point(20, 105), Size = new Size(150, 25), Text = "A" };

            var lblFloor = new Label { Text = "Kat:", Location = new Point(190, 80), AutoSize = true };
            var numFloor = new NumericUpDown { Location = new Point(190, 105), Size = new Size(170, 25), Minimum = -2, Maximum = 50, Value = 1 };

            var lblDoor = new Label { Text = "Kapı No:", Location = new Point(20, 140), AutoSize = true };
            var txtDoor = new TextBox { Location = new Point(20, 165), Size = new Size(150, 25), Text = "1" };

            var lblType = new Label { Text = "Tip:", Location = new Point(190, 140), AutoSize = true };
            var cmbType = new ComboBox { Location = new Point(190, 165), Size = new Size(170, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "1+1", "2+1", "3+1", "4+1", "5+1", "Stüdyo", "Dubleks" });
            cmbType.SelectedIndex = 1;

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(260, 250),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                var result = await ApiClient.Instance.CreateUnitAsync(new CreateUnitRequest
                {
                    ApartmentId = (long)cmbApt.SelectedValue!,
                    Block = txtBlock.Text,
                    Floor = ((int)numFloor.Value).ToString(),
                    DoorNo = txtDoor.Text,
                    Type = cmbType.Text
                });

                if (result != null)
                {
                    MessageBox.Show("Daire eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadUnits();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblApt, cmbApt, lblBlock, txtBlock, lblFloor, numFloor, lblDoor, txtDoor, lblType, cmbType, btnSave });
            dialog.ShowDialog();
        }

        #endregion

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("Çıkış yapmak istediğinizden emin misiniz?", "Çıkış", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                isLoggingOut = true;
                Session.Clear();
                ApiClient.Instance.SetToken(null);
                new LoginForm().Show();
                this.Close();
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (!isLoggingOut && e.CloseReason == CloseReason.UserClosing)
            {
                System.Windows.Forms.Application.Exit();
            }
        }
    }
}
