using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace ApartmanOtomasyonu.WinForms
{
    public class ManagerDashboardForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblWelcome;
        private Label lblRole;
        private Button btnLogout;

        // Sidebar buttons
        private Button btnDashboard;
        private Button btnApartments;
        private Button btnUnits;
        private Button btnAssignment;
        private Button btnContracts;
        private Button btnContractApprovals;
        private Button btnFinance;
        private Button btnAnnouncements;
        private Button btnTickets;

        // Content controls
        private Label lblContentTitle;
        private DataGridView dgvData;
        private Panel pnlActions;

        private bool isLoggingOut = false;

        public ManagerDashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 800);
            this.Text = "Yönetici Paneli - Apartman Otomasyonu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header Panel
            pnlHeader = new Panel
            {
                Size = new Size(1200, 70),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(52, 152, 219)
            };
            this.Controls.Add(pnlHeader);

            lblWelcome = new Label
            {
                Text = $"👔 Hoş geldin, {Session.FullName}",
                Location = new Point(220, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };
            pnlHeader.Controls.Add(lblWelcome);

            lblRole = new Label
            {
                Text = "Site Yöneticisi",
                Location = new Point(220, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(236, 240, 241)
            };
            pnlHeader.Controls.Add(lblRole);

            btnLogout = new Button
            {
                Text = "🚪 Çıkış",
                Location = new Point(1070, 20),
                Size = new Size(100, 35),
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
                Size = new Size(200, 730),
                Location = new Point(0, 70),
                BackColor = Color.FromArgb(44, 62, 80)
            };
            this.Controls.Add(pnlSidebar);

            int btnY = 10;
            int btnHeight = 40;
            int gap = 3;

            btnDashboard = CreateSidebarButton("📊 Dashboard", btnY); btnY += btnHeight + gap;
            btnDashboard.Click += (s, e) => LoadDashboard();
            
            btnApartments = CreateSidebarButton("🏢 Apartmanlar", btnY); btnY += btnHeight + gap;
            btnApartments.Click += (s, e) => LoadApartments();
            
            btnUnits = CreateSidebarButton("🚪 Daireler", btnY); btnY += btnHeight + gap;
            btnUnits.Click += (s, e) => LoadUnits();

            btnAssignment = CreateSidebarButton("👥 Daire Ataması", btnY); btnY += btnHeight + gap;
            btnAssignment.Click += (s, e) => LoadAssignment();

            btnContracts = CreateSidebarButton("📝 Sözleşmeler", btnY); btnY += btnHeight + gap;
            btnContracts.Click += (s, e) => LoadContracts();

            btnContractApprovals = CreateSidebarButton("✅ Onaylar", btnY); btnY += btnHeight + gap;
            btnContractApprovals.Click += (s, e) => LoadContractApprovals();
            
            btnFinance = CreateSidebarButton("💰 Finans / Ödemeler", btnY); btnY += btnHeight + gap;
            btnFinance.Click += (s, e) => LoadFinance();
            
            btnAnnouncements = CreateSidebarButton("📢 Duyurular", btnY); btnY += btnHeight + gap;
            btnAnnouncements.Click += (s, e) => LoadAnnouncements();
            
            btnTickets = CreateSidebarButton("🎫 Talepler", btnY); btnY += btnHeight + gap;
            btnTickets.Click += (s, e) => LoadTickets();

            // Content Panel
            pnlContent = new Panel
            {
                Size = new Size(980, 710),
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

            // Action Panel
            pnlActions = new Panel
            {
                Size = new Size(940, 50),
                Location = new Point(20, 55),
                BackColor = Color.Transparent
            };
            pnlContent.Controls.Add(pnlActions);

            // DataGridView
            dgvData = new DataGridView
            {
                Location = new Point(20, 115),
                Size = new Size(940, 580),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 10)
            };
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 152, 219);
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvData.ColumnHeadersHeight = 40;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 250);
            pnlContent.Controls.Add(dgvData);
        }

        private Button CreateSidebarButton(string text, int yPos)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(0, yPos),
                Size = new Size(200, 40),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(52, 73, 94);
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
            lblContentTitle.Text = "📊 Yönetici Dashboard - Site Özeti";
            pnlActions.Controls.Clear();
            ClearExtraControls();
            dgvData.Visible = false;

            var dashboardPanel = new Panel
            {
                Location = new Point(20, 115),
                Size = new Size(1040, 550),
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            // ====== BÖLÜM 1: İSTATİSTİK KARTLARI ======
            var lblStatsTitle = new Label
            {
                Text = "📈 Site İstatistikleri",
                Location = new Point(0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblStatsTitle);

            var cards = new[]
            {
                ("🏢", "Apartmanlar", "0", Color.FromArgb(52, 152, 219)),
                ("🚪", "Daireler", "0", Color.FromArgb(46, 204, 113)),
                ("💰", "Bekleyen Aidat", "0 ₺", Color.FromArgb(230, 126, 34)),
                ("🎫", "Açık Talepler", "0", Color.FromArgb(155, 89, 182))
            };

            for (int i = 0; i < cards.Length; i++)
            {
                var card = CreateStatCard(cards[i].Item1, cards[i].Item2, cards[i].Item3, cards[i].Item4, i * 250);
                card.Location = new Point(i * 250, 30);
                dashboardPanel.Controls.Add(card);
            }

            // İkinci sıra kartlar
            var cards2 = new[]
            {
                ("📝", "Aktif Sözleşme", "0", Color.FromArgb(39, 174, 96)),
                ("👥", "Toplam Kiracı", "0", Color.FromArgb(41, 128, 185)),
                ("✅", "Ödenen Aidat", "0 ₺", Color.FromArgb(39, 174, 96)),
                ("📢", "Duyurular", "0", Color.FromArgb(192, 57, 43))
            };

            for (int i = 0; i < cards2.Length; i++)
            {
                var card = CreateStatCard(cards2[i].Item1, cards2[i].Item2, cards2[i].Item3, cards2[i].Item4, i * 250);
                card.Location = new Point(i * 250, 150);
                dashboardPanel.Controls.Add(card);
            }

            // ====== BÖLÜM 2: AİDAT DURUMU ======
            var lblPaymentTitle = new Label
            {
                Text = "💳 Aidat Durumu",
                Location = new Point(0, 280),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblPaymentTitle);

            var paymentPanel = new Panel
            {
                Location = new Point(0, 310),
                Size = new Size(480, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Name = "pnlPaymentStatus"
            };
            dashboardPanel.Controls.Add(paymentPanel);

            // ====== BÖLÜM 3: SON TALEPLER ======
            var lblTicketTitle = new Label
            {
                Text = "🎫 Son Talepler",
                Location = new Point(500, 280),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblTicketTitle);

            var ticketList = new ListBox
            {
                Location = new Point(500, 310),
                Size = new Size(480, 100),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "lstTickets"
            };
            dashboardPanel.Controls.Add(ticketList);

            // ====== BÖLÜM 4: HIZLI İŞLEMLER ======
            var lblQuickTitle = new Label
            {
                Text = "⚡ Hızlı İşlemler",
                Location = new Point(0, 420),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblQuickTitle);

            var quickPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 450),
                Size = new Size(980, 50),
                FlowDirection = FlowDirection.LeftToRight,
                Name = "pnlQuickActions"
            };

            var quickBtns = new[]
            {
                ("➕ Yeni Aidat", Color.FromArgb(46, 204, 113)),
                ("📢 Duyuru Yap", Color.FromArgb(52, 152, 219)),
                ("🔄 Yenile", Color.FromArgb(155, 89, 182))
            };

            foreach (var btn in quickBtns)
            {
                var quickBtn = new Button
                {
                    Text = btn.Item1,
                    Size = new Size(140, 40),
                    BackColor = btn.Item2,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Margin = new Padding(5)
                };
                quickBtn.FlatAppearance.BorderSize = 0;
                if (btn.Item1.Contains("Yenile")) quickBtn.Click += (s, e) => LoadDashboard();
                quickPanel.Controls.Add(quickBtn);
            }
            dashboardPanel.Controls.Add(quickPanel);

            pnlContent.Controls.Add(dashboardPanel);
            LoadDashboardStats(dashboardPanel);
        }

        private async void LoadDashboardStats(Panel dashboardPanel)
        {
            try
            {
                var apartments = await ApiClient.Instance.GetApartmentsAsync();
                var units = await ApiClient.Instance.GetUnitsAsync();
                var charges = await ApiClient.Instance.GetChargesAsync();
                var tickets = await ApiClient.Instance.GetTicketsAsync();
                var contracts = await ApiClient.Instance.GetContractsAsync();
                var announcements = await ApiClient.Instance.GetAnnouncementsAsync();

                // İlk sıra kartları güncelle (index 1-4, 0 is title)
                int cardIdx = 1;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], apartments?.Count.ToString() ?? "0");
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], units?.Count.ToString() ?? "0");
                var unpaidTotal = charges?.Where(c => !c.IsPaid).Sum(c => c.Amount) ?? 0;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], $"{unpaidTotal:N0} ₺");
                var openTickets = tickets?.Count(t => t.Status == 0 || t.Status == 1) ?? 0;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], openTickets.ToString());

                // İkinci sıra kartlar
                var activeContracts = contracts?.Count(c => c.IsActive) ?? 0;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], activeContracts.ToString());
                var tenantCount = units?.Count(u => u.TenantId.HasValue) ?? 0;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], tenantCount.ToString());
                var paidTotal = charges?.Where(c => c.IsPaid).Sum(c => c.Amount) ?? 0;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], $"{paidTotal:N0} ₺");
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], announcements?.Count.ToString() ?? "0");

                // Aidat durumu paneli
                var paymentPanel = dashboardPanel.Controls.Find("pnlPaymentStatus", true).FirstOrDefault() as Panel;
                if (paymentPanel != null && charges != null)
                {
                    paymentPanel.Controls.Clear();
                    var totalCharges = charges.Count > 0 ? charges.Count : 1;
                    var paidCount = charges.Count(c => c.IsPaid);
                    var unpaidCount = charges.Count(c => !c.IsPaid);
                    var paidPercent = (int)((double)paidCount / totalCharges * 100);

                    AddPaymentBar(paymentPanel, "✅ Ödenen", paidCount, totalCharges, Color.FromArgb(39, 174, 96), 15);
                    AddPaymentBar(paymentPanel, "⏳ Bekleyen", unpaidCount, totalCharges, Color.FromArgb(230, 126, 34), 55);
                }

                // Son talepler listesi
                var ticketList = dashboardPanel.Controls.Find("lstTickets", true).FirstOrDefault() as ListBox;
                if (ticketList != null && tickets != null)
                {
                    ticketList.Items.Clear();
                    var recentTickets = tickets.OrderByDescending(t => t.CreatedAt).Take(5).ToList();
                    foreach (var t in recentTickets)
                    {
                        var status = t.Status == 0 ? "🟡" : t.Status == 1 ? "🔵" : "🟢";
                        ticketList.Items.Add($"{status} {t.Title} - {t.Description?.Substring(0, Math.Min(30, t.Description?.Length ?? 0))}...");
                    }
                    if (ticketList.Items.Count == 0) ticketList.Items.Add("Henüz talep yok.");
                }
            }
            catch { }
        }

        private void AddPaymentBar(Panel parent, string label, int value, int total, Color color, int yPos)
        {
            var percentage = total > 0 ? (int)((double)value / total * 100) : 0;
            var lbl = new Label { Text = label, Location = new Point(10, yPos), Size = new Size(100, 20), Font = new Font("Segoe UI", 9) };
            parent.Controls.Add(lbl);
            var barBg = new Panel { Location = new Point(115, yPos + 2), Size = new Size(250, 16), BackColor = Color.FromArgb(236, 240, 241) };
            parent.Controls.Add(barBg);
            var barFill = new Panel { Location = new Point(0, 0), Size = new Size((int)(250 * percentage / 100.0), 16), BackColor = color };
            barBg.Controls.Add(barFill);
            var lblVal = new Label { Text = $"{value} (%{percentage})", Location = new Point(375, yPos), AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = color };
            parent.Controls.Add(lblVal);
        }

        private Panel CreateStatCard(string emoji, string title, string value, Color color, int xPos)
        {
            var card = new Panel { Location = new Point(xPos, 0), Size = new Size(220, 120), BackColor = color };
            card.Controls.Add(new Label { Text = emoji, Location = new Point(15, 15), AutoSize = true, Font = new Font("Segoe UI", 28) });
            card.Controls.Add(new Label { Text = title, Location = new Point(15, 60), AutoSize = true, Font = new Font("Segoe UI", 11), ForeColor = Color.White });
            card.Controls.Add(new Label { Text = value, Location = new Point(15, 85), AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, Tag = "value" });
            return card;
        }

        private void UpdateStatCard(Control card, string value)
        {
            foreach (Control c in card.Controls)
                if (c.Tag?.ToString() == "value") { c.Text = value; break; }
        }

        private async void LoadApartments()
        {
            lblContentTitle.Text = "🏢 Apartman Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();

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

            var btnAdd = CreateActionButton("➕ Yeni Daire", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddUnit_Click;
            pnlActions.Controls.Add(btnAdd);

            var units = await ApiClient.Instance.GetUnitsAsync();
            dgvData.DataSource = units;
            FormatUnitColumns();
        }

        private async void LoadAssignment()
        {
            lblContentTitle.Text = "👥 Daire Ataması (Ev Sahibi / Kiracı)";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var btnAssignOwner = CreateActionButton("🏠 Ev Sahibi Ata", Color.FromArgb(52, 152, 219), 0);
            btnAssignOwner.Click += BtnAssignOwner_Click;
            pnlActions.Controls.Add(btnAssignOwner);

            var btnAssignTenant = CreateActionButton("🔑 Kiracı Ata", Color.FromArgb(46, 204, 113), 160);
            btnAssignTenant.Click += BtnAssignTenant_Click;
            pnlActions.Controls.Add(btnAssignTenant);

            var btnExpel = CreateActionButton("❌ Kiracıyı Çıkar", Color.FromArgb(231, 76, 60), 320);
            btnExpel.Click += BtnExpelTenant_Click;
            pnlActions.Controls.Add(btnExpel);

            var units = await ApiClient.Instance.GetUnitsAsync();
            dgvData.DataSource = units;
            FormatUnitColumns();
        }

        private async void LoadContracts()
        {
            lblContentTitle.Text = "📝 Kiracı Sözleşmeleri";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var btnAdd = CreateActionButton("➕ Yeni Sözleşme", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddContract_Click;
            pnlActions.Controls.Add(btnAdd);

            var contracts = await ApiClient.Instance.GetContractsAsync();
            dgvData.DataSource = contracts;
            FormatContractColumns();

            // CellFormatting olayını bağla
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private void LoadFinance()
        {
            lblContentTitle.Text = "💰 Finansal Yönetim (Borç ve Ödemeler)";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var btnViewCharges = CreateActionButton("📊 Borç Listesi", Color.FromArgb(52, 152, 219), 0);
            btnViewCharges.Click += (s, e) => LoadCharges();
            pnlActions.Controls.Add(btnViewCharges);

            var btnViewPayments = CreateActionButton("💳 Ödeme Takibi", Color.FromArgb(155, 89, 182), 160);
            btnViewPayments.Click += (s, e) => LoadPayments();
            pnlActions.Controls.Add(btnViewPayments);

            // Varsayılan olarak borçları göster
            LoadCharges();
        }

        private async void BtnExpelTenant_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen kiracısı çıkarılacak daireyi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvData.SelectedRows[0];
            var unitId = Convert.ToInt64(row.Cells["Id"].Value);
            var tenantName = row.Cells["TenantName"].Value?.ToString();

            if (string.IsNullOrEmpty(tenantName))
            {
                MessageBox.Show("Bu dairede zaten kiracı yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Ev sahibinden açık bir "Kiracı Çıkarma" talebi var mı kontrol et
            var tickets = await ApiClient.Instance.GetTicketsAsync();
            var evictionRequest = tickets?.FirstOrDefault(t => 
                t.UnitId == unitId && 
                t.Status == 0 && // Open
                (t.Title.Contains("Kiracı Çıkarma") || t.Title.Contains("Kiracı Çıkar")));

            if (evictionRequest == null)
            {
                MessageBox.Show("Bu daire için ev sahibinden 'Kiracı Çıkarma' talebi bulunamadı!\n\nKiracı çıkarma işlemi için önce ev sahibinin talep oluşturması gerekmektedir.", "Talep Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"{tenantName} isimli kiracıyı çıkarmak ve aktif sözleşmesini feshetmek istediğinize emin misiniz?\n\nEv Sahibi Talebi: {evictionRequest.Title}", "Kiracı Çıkar / Fesih", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                // Kiracıyı çıkar (bu işlem sözleşmeyi de pasifleştirir)
                var result = await ApiClient.Instance.RemoveTenantFromUnitAsync(unitId);
                if (result)
                {
                    MessageBox.Show("Kiracı çıkartıldı, sözleşme feshedildi ve bekleyen ödemeler iptal edildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAssignment();
                }
            }
        }

        private async void LoadCharges()
        {
            lblContentTitle.Text = "💰 Aidat/Borç Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var btnAdd = CreateActionButton("➕ Yeni Aidat", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddCharge_Click;
            pnlActions.Controls.Add(btnAdd);

            var btnApprove = CreateActionButton("✅ Ödemeyi Onayla", Color.FromArgb(52, 152, 219), 160);
            btnApprove.Click += async (s, e) =>
            {
                if (dgvData.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen ödemesi onaylanacak borcu seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var row = dgvData.SelectedRows[0];
                var chargeId = Convert.ToInt64(row.Cells["Id"].Value);
                var unitId = Convert.ToInt64(row.Cells["UnitId"].Value);
                var amount = Convert.ToDecimal(row.Cells["Amount"].Value);
                var isPaid = Convert.ToBoolean(row.Cells["IsPaid"].Value);

                if (isPaid)
                {
                    MessageBox.Show("Bu borç zaten ödenmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Önce bu borç için bekleyen bir ödeme talebi var mı kontrol et
                var allPayments = await ApiClient.Instance.GetPaymentsAsync();
                var pendingPayment = allPayments?.FirstOrDefault(p => p.ChargeId == chargeId && p.Status == 0); // 0 = Pending

                if (pendingPayment != null)
                {
                    var confirm = MessageBox.Show("Bu borç için bekleyen bir online ödeme talebi bulundu. Onaylamak istiyor musunuz?", "Ödeme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        var ok = await ApiClient.Instance.ApprovePaymentAsync(pendingPayment.Id);
                        if (ok) { MessageBox.Show("Ödeme onaylandı."); LoadCharges(); }
                    }
                }
                else
                {
                    var confirm = MessageBox.Show("Bu borç için sistemde ödeme talebi bulunamadı. Borcu 'Nakit' olarak kapatmak istiyor musunuz?", "Nakit Tahsilat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (confirm == DialogResult.Yes)
                    {
                        var payResult = await ApiClient.Instance.CreatePaymentAsync(new CreatePaymentRequest
                        {
                            UnitId = unitId,
                            ChargeId = chargeId,
                            Amount = amount,
                            PaymentDate = DateTime.Now,
                            Method = "Nakit",
                            PaidByUserId = Session.UserId
                        });

                        if (payResult != null)
                        {
                            await ApiClient.Instance.ApprovePaymentAsync(payResult.Id);
                            MessageBox.Show("Borç nakit olarak kapatıldı.");
                            LoadCharges();
                        }
                    }
                }
            };
            pnlActions.Controls.Add(btnApprove);

            var charges = await ApiClient.Instance.GetChargesAsync();
            dgvData.DataSource = charges;
            FormatChargeColumns();

            // CellFormatting olayını bağla
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void LoadPayments()
        {
            lblContentTitle.Text = "💳 Ödeme Takibi";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var payments = await ApiClient.Instance.GetPaymentsAsync();
            dgvData.DataSource = payments;
            FormatPaymentColumns();

            // Ödeme Onay Butonu
            var btnApprove = CreateActionButton("✅ Ödemeyi Onayla", Color.FromArgb(46, 204, 113), 0);
            btnApprove.Click += async (s, ev) =>
            {
                if (dgvData.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Lütfen onaylanacak ödemeyi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var row = dgvData.SelectedRows[0];
                var statusValue = row.Cells["Status"].Value;
                if (statusValue != null && int.TryParse(statusValue.ToString(), out int status) && status != 0)
                {
                    MessageBox.Show("Sadece 'Beklemede' olan ödemeler onaylanabilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var paymentId = Convert.ToInt64(row.Cells["Id"].Value);
                var confirm = MessageBox.Show("Bu ödemeyi onaylamak ve ilgili borcu kapatmak istiyor musunuz?", "Ödeme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirm == DialogResult.Yes)
                {
                    var result = await ApiClient.Instance.ApprovePaymentAsync(paymentId);
                    if (result)
                    {
                        MessageBox.Show("Ödeme onaylandı ve borç kapatıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadPayments();
                    }
                }
            };
            pnlActions.Controls.Add(btnApprove);

            // CellFormatting olayını bağla
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void LoadAnnouncements()
        {
            lblContentTitle.Text = "📢 Duyuru Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var btnAdd = CreateActionButton("➕ Yeni Duyuru", Color.FromArgb(46, 204, 113), 0);
            btnAdd.Click += BtnAddAnnouncement_Click;
            pnlActions.Controls.Add(btnAdd);

            var announcements = await ApiClient.Instance.GetAnnouncementsAsync();
            dgvData.DataSource = announcements;
            FormatAnnouncementColumns();
        }

        private async void LoadTickets()
        {
            lblContentTitle.Text = "🎫 Talep Yönetimi";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            // Durum Güncelle butonu
            var btnUpdateStatus = CreateActionButton("🔄 Durum Güncelle", Color.FromArgb(52, 152, 219), 0);
            btnUpdateStatus.Click += BtnUpdateTicketStatus_Click;
            pnlActions.Controls.Add(btnUpdateStatus);

            var tickets = await ApiClient.Instance.GetTicketsAsync();
            dgvData.DataSource = tickets;
            FormatTicketColumns();

             // CellFormatting olayını bağla
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private void DgvData_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvData.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int status))
                {
                    // TicketDto context
                    if (dgvData.DataSource is List<TicketDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Açık"; e.CellStyle.ForeColor = Color.OrangeRed; break;
                            case 1: e.Value = "⚙️ İşlemde"; e.CellStyle.ForeColor = Color.Orange; break;
                            case 2: e.Value = "✅ Çözüldü"; e.CellStyle.ForeColor = Color.Green; break;
                            case 3: e.Value = "🔒 Kapatıldı"; e.CellStyle.ForeColor = Color.Gray; break;
                            case 4: e.Value = "❌ Reddedildi"; e.CellStyle.ForeColor = Color.Red; break;
                        }
                    }
                    // PaymentDto context
                    else if (dgvData.DataSource is List<PaymentDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Beklemede"; e.CellStyle.ForeColor = Color.Orange; break;
                            case 1: e.Value = "✅ Onaylandı"; e.CellStyle.ForeColor = Color.Green; break;
                            case 2: e.Value = "❌ Reddedildi"; e.CellStyle.ForeColor = Color.Red; break;
                        }
                    }
                    // ContractDto context
                    else if (dgvData.DataSource is List<ContractDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Kiracı Bekliyor"; break;
                            case 1: e.Value = "👤 Kiracı Kabul Etti"; e.CellStyle.ForeColor = Color.Blue; break;
                            case 2: e.Value = "✅ Aktif"; e.CellStyle.ForeColor = Color.Green; break;
                            case 3: e.Value = "❌ Reddedildi"; e.CellStyle.ForeColor = Color.Red; break;
                        }
                    }
                }
            }
            else if (dgvData.Columns[e.ColumnIndex].Name == "Type" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int type))
                {
                    switch (type)
                    {
                        case 0: e.Value = "💰 Aidat"; break;
                        case 1: e.Value = "⚒️ Demirbaş"; break;
                        case 2: e.Value = "🏠 Kira"; break;
                    }
                }
            }
            else if (dgvData.Columns[e.ColumnIndex].Name == "IsPaid" && e.Value != null)
            {
                if (e.Value is bool isPaid)
                {
                    e.Value = isPaid ? "✅ Ödendi" : "⏳ Ödenmedi";
                    e.CellStyle.ForeColor = isPaid ? Color.Green : Color.Red;
                    e.FormattingApplied = true;
                }
            }
        }

        private async void BtnUpdateTicketStatus_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen durum güncellemek istediğiniz talebi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvData.SelectedRows[0];
            var ticketId = Convert.ToInt64(row.Cells["Id"].Value);
            var currentStatus = row.Cells["Status"].Value?.ToString() ?? "Open";
            var title = row.Cells["Title"].Value?.ToString() ?? "";

            using var dialog = new Form
            {
                Text = "Talep Durumu Güncelle",
                Size = new Size(400, 250),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblInfo = new Label { Text = $"Talep: {title}", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            var lblCurrent = new Label { Text = $"Mevcut Durum: {GetStatusText(currentStatus)}", Location = new Point(20, 50), AutoSize = true };

            var lblNewStatus = new Label { Text = "Yeni Durum:", Location = new Point(20, 85), AutoSize = true };
            var cmbStatus = new ComboBox { Location = new Point(20, 110), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Açık (Open)", "İşlemde (InProgress)", "Çözüldü (Resolved)", "Kapatıldı (Closed)", "Reddedildi (Rejected)" });
            cmbStatus.SelectedIndex = currentStatus switch { "Open" => 0, "InProgress" => 1, "Resolved" => 2, "Closed" => 3, "Rejected" => 4, _ => 0 };

            var btnSave = new Button
            {
                Text = "Güncelle",
                Location = new Point(260, 160),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                var newStatus = cmbStatus.SelectedIndex switch { 0 => "Open", 1 => "InProgress", 2 => "Resolved", 3 => "Closed", 4 => "Rejected", _ => "Open" };
                var result = await ApiClient.Instance.UpdateTicketStatusAsync(ticketId, newStatus);
                if (result)
                {
                    MessageBox.Show("Talep durumu güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadTickets();
                }
                else
                {
                    MessageBox.Show("Durum güncellenemedi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dialog.Controls.AddRange(new Control[] { lblInfo, lblCurrent, lblNewStatus, cmbStatus, btnSave });
            dialog.ShowDialog();
        }

        private string GetStatusText(string status)
        {
            return status switch
            {
                "Open" => "Açık",
                "InProgress" => "İşlemde",
                "Resolved" => "Çözüldü",
                "Closed" => "Kapatıldı",
                "Rejected" => "Reddedildi",
                _ => status
            };
        }

        private void ClearExtraControls()
        {
            var toRemove = pnlContent.Controls.Cast<Control>()
                .Where(c => c != lblContentTitle && c != pnlActions && c != dgvData).ToList();
            foreach (var c in toRemove) { pnlContent.Controls.Remove(c); c.Dispose(); }
        }

        #endregion

        #region Format Columns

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

        private void FormatContractColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UnitId")) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns.Contains("UnitInfo")) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns.Contains("TenantId")) dgvData.Columns["TenantId"].Visible = false;
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            if (dgvData.Columns.Contains("StartDate")) dgvData.Columns["StartDate"].HeaderText = "Başlangıç";
            if (dgvData.Columns.Contains("EndDate")) dgvData.Columns["EndDate"].HeaderText = "Bitiş";
            if (dgvData.Columns.Contains("MonthlyRent")) dgvData.Columns["MonthlyRent"].HeaderText = "Kira (₺)";
            if (dgvData.Columns.Contains("MonthlyDues")) dgvData.Columns["MonthlyDues"].HeaderText = "Aidat (₺)";
            if (dgvData.Columns.Contains("TotalMonthly")) dgvData.Columns["TotalMonthly"].HeaderText = "Toplam (₺)";
            if (dgvData.Columns.Contains("Deposit")) dgvData.Columns["Deposit"].Visible = false;
            if (dgvData.Columns.Contains("Notes")) dgvData.Columns["Notes"].HeaderText = "Notlar";
            if (dgvData.Columns.Contains("IsActive")) dgvData.Columns["IsActive"].HeaderText = "Aktif?";
        }

        private void FormatChargeColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UnitId")) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns.Contains("UnitInfo")) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns.Contains("Type")) dgvData.Columns["Type"].HeaderText = "Tür";
            if (dgvData.Columns.Contains("Amount")) dgvData.Columns["Amount"].HeaderText = "Tutar (₺)";
            if (dgvData.Columns.Contains("DueDate")) dgvData.Columns["DueDate"].HeaderText = "Son Ödeme";
            if (dgvData.Columns.Contains("Description")) dgvData.Columns["Description"].HeaderText = "Açıklama";
            
            if (dgvData.Columns.Contains("IsPaid"))
            {
                dgvData.Columns.Remove("IsPaid");
                var textCol = new DataGridViewTextBoxColumn { Name = "IsPaid", HeaderText = "Ödendi?", DataPropertyName = "IsPaid" };
                dgvData.Columns.Add(textCol);
            }
        }

        private void FormatPaymentColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UnitId")) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns.Contains("UnitInfo")) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            if (dgvData.Columns.Contains("ChargeId")) dgvData.Columns["ChargeId"].HeaderText = "Borç ID";
            if (dgvData.Columns.Contains("Amount")) dgvData.Columns["Amount"].HeaderText = "Tutar (₺)";
            if (dgvData.Columns.Contains("PaymentDate")) dgvData.Columns["PaymentDate"].HeaderText = "Ödeme Tarihi";
            if (dgvData.Columns.Contains("Status")) dgvData.Columns["Status"].HeaderText = "Durum";
            if (dgvData.Columns.Contains("Method")) dgvData.Columns["Method"].HeaderText = "Yöntem";
        }

        private void FormatAnnouncementColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("Title")) dgvData.Columns["Title"].HeaderText = "Başlık";
            if (dgvData.Columns.Contains("Content")) dgvData.Columns["Content"].HeaderText = "İçerik";
            if (dgvData.Columns.Contains("ApartmentId")) dgvData.Columns["ApartmentId"].Visible = false;
            if (dgvData.Columns.Contains("CreatedByUserId")) dgvData.Columns["CreatedByUserId"].Visible = false;
            if (dgvData.Columns.Contains("CreatedAt")) dgvData.Columns["CreatedAt"].HeaderText = "Tarih";
        }

        private void FormatTicketColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UnitId")) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns.Contains("UnitInfo")) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns.Contains("Title")) dgvData.Columns["Title"].HeaderText = "Başlık";
            if (dgvData.Columns.Contains("Description")) dgvData.Columns["Description"].HeaderText = "Açıklama";
            if (dgvData.Columns.Contains("Status")) dgvData.Columns["Status"].HeaderText = "Durum";
            if (dgvData.Columns.Contains("CreatedByUserId")) dgvData.Columns["CreatedByUserId"].Visible = false;
            if (dgvData.Columns.Contains("CreatedAt")) dgvData.Columns["CreatedAt"].HeaderText = "Tarih";
        }

        #endregion

        #region Add Dialogs

        private async void BtnAddApartment_Click(object? sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "Yeni Apartman Ekle",
                Size = new Size(400, 420),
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
            var numBlocks = new NumericUpDown { Location = new Point(20, 165), Size = new Size(150, 25), Minimum = 1, Maximum = 50, Value = 2 };

            var lblFloors = new Label { Text = "Toplam Kat Sayısı:", Location = new Point(190, 140), AutoSize = true };
            var numFloors = new NumericUpDown { Location = new Point(190, 165), Size = new Size(170, 25), Minimum = 1, Maximum = 100, Value = 5 };

            var lblUnitsPerFloor = new Label { Text = "Her Kata Düşen Daire Sayısı:", Location = new Point(20, 200), AutoSize = true };
            var numUnitsPerFloor = new NumericUpDown { Location = new Point(20, 225), Size = new Size(150, 25), Minimum = 1, Maximum = 20, Value = 4 };

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(140, 330),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Apartman adı boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var result = await ApiClient.Instance.CreateApartmentAsync(new CreateApartmentRequest
                {
                    Name = txtName.Text,
                    Address = txtAddress.Text,
                    BlockCount = (int)numBlocks.Value,
                    TotalFloors = (int)numFloors.Value,
                    UnitsPerFloor = (int)numUnitsPerFloor.Value
                });
                if (result != null)
                {
                    MessageBox.Show("Apartman eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadApartments();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblName, txtName, lblAddress, txtAddress, lblBlocks, numBlocks, lblFloors, numFloors, lblUnitsPerFloor, numUnitsPerFloor, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAddUnit_Click(object? sender, EventArgs e)
        {
            var apartments = await ApiClient.Instance.GetApartmentsAsync();
            if (apartments == null || apartments.Count == 0)
            {
                MessageBox.Show("Önce bir apartman eklemelisiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mevcut daireleri getir
            var existingUnits = await ApiClient.Instance.GetUnitsAsync();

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
            var cmbBlock = new ComboBox { Location = new Point(20, 105), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblFloor = new Label { Text = "Bulunduğu Kat:", Location = new Point(190, 80), AutoSize = true };
            var cmbFloor = new ComboBox { Location = new Point(190, 105), Size = new Size(170, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblDoor = new Label { Text = "Daire No:", Location = new Point(20, 140), AutoSize = true };
            var cmbDoor = new ComboBox { Location = new Point(20, 165), Size = new Size(150, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Blok, Kat ve Daire No seçeneklerini apartmana göre doldur
            void UpdateOptions()
            {
                cmbBlock.Items.Clear();
                cmbFloor.Items.Clear();
                cmbDoor.Items.Clear();
                if (cmbApt.SelectedValue == null) return;
                
                var selectedApt = apartments.FirstOrDefault(a => a.Id == (long)cmbApt.SelectedValue);
                if (selectedApt != null)
                {
                    // Blokları doldur (A, B, C...)
                    for (int i = 0; i < selectedApt.BlockCount; i++)
                    {
                        cmbBlock.Items.Add(((char)('A' + i)).ToString());
                    }
                    if (cmbBlock.Items.Count > 0) cmbBlock.SelectedIndex = 0;

                    // Katları doldur (1. Kat = Zemin, 2. Kat, 3. Kat...)
                    for (int i = 1; i <= selectedApt.TotalFloors; i++)
                    {
                        cmbFloor.Items.Add($"{i}. Kat");
                    }
                    if (cmbFloor.Items.Count > 0) cmbFloor.SelectedIndex = 0; // Varsayılan: 1. Kat (Zemin)

                    // Daire numaralarını doldur (1, 2, 3, ... UnitsPerFloor)
                    for (int i = 1; i <= selectedApt.UnitsPerFloor; i++)
                    {
                        cmbDoor.Items.Add(i.ToString());
                    }
                    if (cmbDoor.Items.Count > 0) cmbDoor.SelectedIndex = 0;
                }
            }

            cmbApt.SelectedIndexChanged += (s, ev) => UpdateOptions();
            UpdateOptions(); // İlk yükleme için

            var lblType = new Label { Text = "Tip:", Location = new Point(190, 140), AutoSize = true };
            var cmbType = new ComboBox { Location = new Point(190, 165), Size = new Size(170, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "1+1", "2+1", "3+1", "4+1", "5+1", "Stüdyo", "Dubleks" });
            cmbType.SelectedIndex = 1;

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(140, 250),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (cmbBlock.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir blok seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cmbFloor.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir kat seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (cmbDoor.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir daire numarası seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Kat numarasını hesapla (1. Kat = 1, 2. Kat = 2, ...)
                int floorNumber = cmbFloor.SelectedIndex + 1; // Index 0 = 1. Kat, Index 1 = 2. Kat...
                string selectedBlock = cmbBlock.SelectedItem.ToString()!;
                string selectedDoorNo = cmbDoor.SelectedItem.ToString()!;
                long selectedAptId = (long)cmbApt.SelectedValue!;

                // Aynı daire var mı kontrol et
                if (existingUnits != null)
                {
                    var duplicate = existingUnits.FirstOrDefault(u => 
                        u.ApartmentId == selectedAptId && 
                        u.Block == selectedBlock && 
                        u.Floor == floorNumber.ToString() && 
                        u.DoorNo == selectedDoorNo);

                    if (duplicate != null)
                    {
                        MessageBox.Show($"Bu daire zaten mevcut!\nBlok: {selectedBlock}, Kat: {cmbFloor.SelectedItem}, Daire: {selectedDoorNo}", 
                            "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                
                var result = await ApiClient.Instance.CreateUnitAsync(new CreateUnitRequest
                {
                    ApartmentId = selectedAptId,
                    Block = selectedBlock,
                    Floor = floorNumber.ToString(),
                    DoorNo = selectedDoorNo,
                    Type = cmbType.Text
                });
                if (result != null)
                {
                    MessageBox.Show("Daire eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadUnits();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblApt, cmbApt, lblBlock, cmbBlock, lblFloor, cmbFloor, lblDoor, cmbDoor, lblType, cmbType, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAssignOwner_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir daire seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var unitId = Convert.ToInt64(dgvData.SelectedRows[0].Cells["Id"].Value);
            var owners = await ApiClient.Instance.GetUsersByRoleAsync("Owner");

            if (owners == null || owners.Count == 0)
            {
                MessageBox.Show("Kayıtlı ev sahibi bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = "Ev Sahibi Ata",
                Size = new Size(400, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblOwner = new Label { Text = "Ev Sahibi Seçin:", Location = new Point(20, 20), AutoSize = true };
            var cmbOwner = new ComboBox { Location = new Point(20, 45), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbOwner.DisplayMember = "FullName";
            cmbOwner.ValueMember = "Id";
            cmbOwner.DataSource = owners;

            var btnSave = new Button
            {
                Text = "Ata",
                Location = new Point(140, 100),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                var ownerId = (long)cmbOwner.SelectedValue!;
                var result = await ApiClient.Instance.AssignOwnerToUnitAsync(unitId, ownerId);
                if (result)
                {
                    MessageBox.Show("Ev sahibi atandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadAssignment();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblOwner, cmbOwner, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAssignTenant_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir daire seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var unitId = Convert.ToInt64(dgvData.SelectedRows[0].Cells["Id"].Value);

            // Ev sahibinden açık bir "Kiracı Ekleme" talebi var mı kontrol et
            var tickets = await ApiClient.Instance.GetTicketsAsync();
            var assignRequest = tickets?.FirstOrDefault(t => 
                t.UnitId == unitId && 
                t.Status == 0 && // Open
                (t.Title.Contains("Kiracı Ekleme") || t.Title.Contains("Kiracı Ekle") || t.Title.Contains("Kiracı Atama")));

            if (assignRequest == null)
            {
                MessageBox.Show("Bu daire için ev sahibinden 'Kiracı Ekleme' talebi bulunamadı!\n\nKiracı atama işlemi için önce ev sahibinin talep oluşturması gerekmektedir.", "Talep Gerekli", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var tenants = await ApiClient.Instance.GetUsersByRoleAsync("Tenant");

            if (tenants == null || tenants.Count == 0)
            {
                MessageBox.Show("Kayıtlı kiracı bulunamadı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = $"Kiracı Ata - {assignRequest.Title}",
                Size = new Size(400, 200),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblTenant = new Label { Text = "Kiracı Seçin:", Location = new Point(20, 20), AutoSize = true };
            var cmbTenant = new ComboBox { Location = new Point(20, 45), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTenant.DisplayMember = "FullName";
            cmbTenant.ValueMember = "Id";
            cmbTenant.DataSource = tenants;

            var btnSave = new Button
            {
                Text = "Ata",
                Location = new Point(140, 100),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                var tenantId = (long)cmbTenant.SelectedValue!;
                var result = await ApiClient.Instance.AssignTenantToUnitAsync(unitId, tenantId);
                if (result)
                {
                    // İlgili talebi kapat
                    await ApiClient.Instance.UpdateTicketStatusAsync(assignRequest.Id, "Resolved"); // Resolved
                    MessageBox.Show("Kiracı atandı ve talep kapatıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadAssignment();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblTenant, cmbTenant, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAddContract_Click(object? sender, EventArgs e)
        {
            var allUnits = await ApiClient.Instance.GetUnitsAsync();

            // Sadece ev sahibi atanmış ve KİRACISI OLAN (Dolu) daireler
            var units = allUnits?.Where(u => u.OwnerId.HasValue && u.TenantId.HasValue).ToList();

            if (units == null || units.Count == 0)
            {
                MessageBox.Show("Sözleşme yapılacak uygun daire yok!\n(Sadece kiracısı olan dairelere sözleşme yapılabilir)", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = "Yeni Kira Sözleşmesi",
                Size = new Size(450, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblUnit = new Label { Text = "Daire (Kiracısı Olan):", Location = new Point(20, 20), AutoSize = true };
            var cmbUnit = new ComboBox { Location = new Point(20, 45), Size = new Size(390, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            
            foreach (var u in units)
                cmbUnit.Items.Add(new { Unit = u, Display = $"{u.ApartmentName} - {u.Block}/{u.Floor}/{u.DoorNo} (Kiracı: {u.TenantName})" });
            
            cmbUnit.DisplayMember = "Display";
            if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;

            var lblTenant = new Label { Text = "Kiracı:", Location = new Point(20, 80), AutoSize = true };
            var txtTenant = new TextBox { Location = new Point(20, 105), Size = new Size(390, 25), ReadOnly = true };

            // Daire değişince kiracı adını textbox a yaz
            cmbUnit.SelectedIndexChanged += (s, ev) => 
            {
                if (cmbUnit.SelectedItem != null)
                {
                    dynamic selected = cmbUnit.SelectedItem;
                    var u = (UnitDto)selected.Unit;
                    txtTenant.Text = u.TenantName ?? "Bilinmiyor";
                }
            };
            // İlk yükleme
            if (cmbUnit.Items.Count > 0)
            {
                dynamic selected = cmbUnit.SelectedItem;
                var u = (UnitDto)selected.Unit;
                txtTenant.Text = u.TenantName ?? "Bilinmiyor";
            }

            var lblStart = new Label { Text = "Başlangıç Tarihi:", Location = new Point(20, 140), AutoSize = true };
            var dtpStart = new DateTimePicker { Location = new Point(20, 165), Size = new Size(180, 25), Value = DateTime.Today };

            var lblEnd = new Label { Text = "Bitiş Tarihi:", Location = new Point(230, 140), AutoSize = true };
            var dtpEnd = new DateTimePicker { Location = new Point(230, 165), Size = new Size(180, 25), Value = DateTime.Today.AddYears(1) };

            var lblRent = new Label { Text = "Aylık Kira (₺):", Location = new Point(20, 200), AutoSize = true };
            var numRent = new NumericUpDown { Location = new Point(20, 225), Size = new Size(180, 25), Minimum = 0, Maximum = 100000, Value = 5000, DecimalPlaces = 2 };

            var lblDues = new Label { Text = "Aylık Aidat (₺):", Location = new Point(230, 200), AutoSize = true };
            var numDues = new NumericUpDown { Location = new Point(230, 225), Size = new Size(180, 25), Minimum = 0, Maximum = 10000, Value = 500, DecimalPlaces = 2 };

            var lblNotes = new Label { Text = "Notlar:", Location = new Point(20, 260), AutoSize = true };
            var txtNotes = new TextBox { Location = new Point(20, 285), Size = new Size(390, 60), Multiline = true };

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(310, 360),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (cmbUnit.SelectedItem == null) return;
                
                dynamic selected = cmbUnit.SelectedItem;
                var unit = (UnitDto)selected.Unit;
                
                if (unit.TenantId == null)
                {
                    MessageBox.Show("Seçilen dairenin kiracısı bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var result = await ApiClient.Instance.CreateContractAsync(new CreateContractRequest
                {
                    UnitId = unit.Id,
                    TenantId = unit.TenantId.Value,
                    StartDate = dtpStart.Value,
                    EndDate = dtpEnd.Value,
                    MonthlyRent = numRent.Value,
                    MonthlyDues = numDues.Value,
                    Deposit = 0,
                    Notes = txtNotes.Text,
                    IsApproved = true
                });
                if (result != null)
                {
                    MessageBox.Show("Sözleşme oluşturuldu! Kiracıya bildirim gönderildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadContracts();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblUnit, cmbUnit, lblTenant, txtTenant, lblStart, dtpStart, lblEnd, dtpEnd, lblRent, numRent, lblDues, numDues, lblNotes, txtNotes, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAddCharge_Click(object? sender, EventArgs e)
        {
            var allUnits = await ApiClient.Instance.GetUnitsAsync();
            var allContracts = await ApiClient.Instance.GetContractsAsync();
            
            // Sadece aktif sözleşmesi olan daireleri filtrele
            var activeContractUnitIds = allContracts?
                .Where(c => c.IsActive && c.Status == 2) // Status 2 = Active
                .Select(c => c.UnitId)
                .ToHashSet() ?? new HashSet<long>();

            var unitsWithActiveContracts = allUnits?.Where(u => activeContractUnitIds.Contains(u.Id)).ToList();
            
            if (unitsWithActiveContracts == null || unitsWithActiveContracts.Count == 0)
            {
                MessageBox.Show("Aktif sözleşmesi olan daire bulunamadı!\n\nAidat/Kira borcu eklemek için dairede aktif bir kira sözleşmesi olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = "Yeni Aidat/Borç Ekle",
                Size = new Size(400, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblType = new Label { Text = "Tür:", Location = new Point(20, 20), AutoSize = true };
            var cmbType = new ComboBox { Location = new Point(20, 45), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "Aidat", "Demirbaş/Ekstra", "Kira" });
            cmbType.SelectedIndex = 0;

            var lblUnit = new Label { Text = "Daire (Aktif Sözleşmeli):", Location = new Point(20, 80), AutoSize = true };
            var cmbUnit = new ComboBox { Location = new Point(20, 105), Size = new Size(340, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Daire listesini türe göre filtrele - sadece aktif sözleşmeli daireler
            void UpdateUnitList()
            {
                cmbUnit.Items.Clear();
                List<UnitDto> filteredUnits;

                if (cmbType.SelectedIndex == 2) // Kira
                {
                    // Kira için sadece aktif kiracısı olan daireler
                    filteredUnits = unitsWithActiveContracts.Where(u => u.TenantId.HasValue).ToList();
                }
                else
                {
                    // Aidat/Demirbaş için aktif sözleşmeli tüm daireler
                    filteredUnits = unitsWithActiveContracts;
                }

                foreach (var u in filteredUnits)
                {
                    var tenantInfo = !string.IsNullOrEmpty(u.TenantName) ? $" - Kiracı: {u.TenantName}" : "";
                    cmbUnit.Items.Add(new { Id = u.Id, Display = $"{u.ApartmentName} {u.Block}-{u.Floor}-{u.DoorNo}{tenantInfo}" });
                }
                cmbUnit.DisplayMember = "Display";
                if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;
            }

            // Tür değiştiğinde daire listesini güncelle
            cmbType.SelectedIndexChanged += (s, ev) => UpdateUnitList();
            UpdateUnitList(); // İlk yükleme

            var lblAmount = new Label { Text = "Tutar (₺):", Location = new Point(20, 140), AutoSize = true };
            var numAmount = new NumericUpDown { Location = new Point(20, 165), Size = new Size(150, 25), Minimum = 1, Maximum = 100000, Value = 500, DecimalPlaces = 2 };

            var lblDue = new Label { Text = "Son Ödeme Tarihi:", Location = new Point(20, 200), AutoSize = true };
            var dtpDue = new DateTimePicker { Location = new Point(20, 225), Size = new Size(200, 25), Value = DateTime.Now.AddDays(30) };

            var lblDesc = new Label { Text = "Açıklama:", Location = new Point(20, 260), AutoSize = true };
            var txtDesc = new TextBox { Location = new Point(20, 285), Size = new Size(340, 25), Text = "Aylık Aidat" };

            var btnSave = new Button
            {
                Text = "Kaydet",
                Location = new Point(260, 320),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (cmbUnit.Items.Count == 0)
                {
                    MessageBox.Show("Seçili türe uygun daire bulunamadı!\n\nKira borcu eklemek için dairede aktif kiracı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dynamic? selectedUnit = cmbUnit.SelectedItem;
                if (selectedUnit == null) return;

                var result = await ApiClient.Instance.CreateChargeAsync(new CreateChargeRequest
                {
                    UnitId = selectedUnit.Id,
                    Type = cmbType.SelectedIndex,
                    Amount = numAmount.Value,
                    DueDate = dtpDue.Value,
                    Description = txtDesc.Text
                });
                if (result != null)
                {
                    MessageBox.Show("Aidat eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadCharges();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblType, cmbType, lblUnit, cmbUnit, lblAmount, numAmount, lblDue, dtpDue, lblDesc, txtDesc, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnAddAnnouncement_Click(object? sender, EventArgs e)
        {
            using var dialog = new Form
            {
                Text = "Yeni Duyuru Ekle",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblTitle = new Label { Text = "Başlık:", Location = new Point(20, 20), AutoSize = true };
            var txtTitle = new TextBox { Location = new Point(20, 45), Size = new Size(440, 25) };

            var lblContent = new Label { Text = "İçerik:", Location = new Point(20, 80), AutoSize = true };
            var txtContent = new TextBox { Location = new Point(20, 105), Size = new Size(440, 180), Multiline = true };

            var btnSave = new Button
            {
                Text = "Yayınla",
                Location = new Point(360, 300),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSave.Click += async (s, ev) =>
            {
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Başlık boş olamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var result = await ApiClient.Instance.CreateAnnouncementAsync(new CreateAnnouncementRequest
                {
                    Title = txtTitle.Text,
                    Content = txtContent.Text
                });
                if (result != null)
                {
                    MessageBox.Show("Duyuru yayınlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadAnnouncements();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblTitle, txtTitle, lblContent, txtContent, btnSave });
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
            // Sadece logout değilse çıkış sorma
            if (!isLoggingOut && e.CloseReason == CloseReason.UserClosing)
            {
                System.Windows.Forms.Application.Exit();
            }
        }

        private async void LoadContractApprovals()
        {
            lblContentTitle.Text = "✅ Onay Bekleyen Sözleşmeler";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var allContracts = await ApiClient.Instance.GetContractsAsync();
            // Status 1: PendingManager (Kiracı kabul etti, yönetici onayı bekliyor)
            var pending = allContracts?.Where(c => c.Status == 1).OrderByDescending(c => c.Id).ToList();

            dgvData.DataSource = pending;
            FormatApprovalColumns();
            
            // CellFormatting olayını bağla
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;

            if (pending == null || pending.Count == 0)
            {
                 MessageBox.Show("Kiracı onayı almış, yönetici onayı bekleyen yeni bir sözleşme bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                 // Onay Butonu
                var btnApprove = CreateActionButton("✅ Onayla", Color.FromArgb(46, 204, 113), 0);
                btnApprove.Click += async (s, ev) =>
                {
                    if (dgvData.SelectedRows.Count == 0)
                    {
                        MessageBox.Show("Lütfen onaylanacak sözleşmeyi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    
                    var row = dgvData.SelectedRows[0];
                    ContractDto dto = (ContractDto)row.DataBoundItem; 
                    long contractId = dto.Id;

                    var result = await ApiClient.Instance.ApproveContractAsync(contractId);
                    if (result)
                    {
                        MessageBox.Show("Sözleşme onaylandı! Daire kiracıya atandı ve ilk kira borcu tahakkuk ettirildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadContractApprovals();
                    }
                };
                pnlActions.Controls.Add(btnApprove);
            }
        }

        private void FormatApprovalColumns()
        {
            if (dgvData.Columns["Id"] != null) dgvData.Columns["Id"].Visible = false;
            if (dgvData.Columns["UnitId"] != null) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns["OwnerId"] != null) dgvData.Columns["OwnerId"].Visible = false;
            if (dgvData.Columns["TenantId"] != null) dgvData.Columns["TenantId"].Visible = false;
            
            if (dgvData.Columns["UnitInfo"] != null) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns["OwnerName"] != null) dgvData.Columns["OwnerName"].HeaderText = "Ev Sahibi";
            if (dgvData.Columns["TenantName"] != null) dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            if (dgvData.Columns["MonthlyRent"] != null) dgvData.Columns["MonthlyRent"].HeaderText = "Kira";
            if (dgvData.Columns["Deposit"] != null) dgvData.Columns["Deposit"].HeaderText = "Depozito";
            if (dgvData.Columns["StartDate"] != null) dgvData.Columns["StartDate"].HeaderText = "Başlangıç";
            if (dgvData.Columns["Status"] != null) dgvData.Columns["Status"].HeaderText = "Durum";
            if (dgvData.Columns["CreatedByUserId"] != null) dgvData.Columns["CreatedByUserId"].Visible = false;
            if (dgvData.Columns["IsApproved"] != null) dgvData.Columns["IsApproved"].Visible = false;
            if (dgvData.Columns["IsActive"] != null) dgvData.Columns["IsActive"].Visible = false;
            if (dgvData.Columns["Notes"] != null) dgvData.Columns["Notes"].Visible = false;
            if (dgvData.Columns["EndDate"] != null) dgvData.Columns["EndDate"].Visible = false;
             if (dgvData.Columns["PaymentDay"] != null) dgvData.Columns["PaymentDay"].Visible = false;
        }
    }
}
