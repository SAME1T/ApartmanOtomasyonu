using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ApartmanOtomasyonu.WinForms
{
    public class OwnerDashboardForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblWelcome;
        private Label lblRole;
        private Button btnLogout;

        // Sidebar buttons
        private Button btnDashboard;
        private Button btnMyUnits;
        private Button btnMyCharges;
        private Button btnMyContracts;
        private Button btnMyPayments;
        private Button btnAnnouncements;
        private Button btnTenantRequest;
        private Button btnNewTicket;
        private Button btnMyTickets;

        // Content controls
        private Label lblContentTitle;
        private DataGridView dgvData;
        private bool isLoggingOut = false;
        private Panel pnlActions;

        public OwnerDashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 800);
            this.Text = "Ev Sahibi Paneli - Apartman Otomasyonu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header Panel
            pnlHeader = new Panel
            {
                Size = new Size(1200, 70),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(46, 204, 113)
            };
            this.Controls.Add(pnlHeader);

            lblWelcome = new Label
            {
                Text = $"🏠 Hoş geldin, {Session.FullName}",
                Location = new Point(220, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };
            pnlHeader.Controls.Add(lblWelcome);

            lblRole = new Label
            {
                Text = "Ev Sahibi",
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
                BackColor = Color.FromArgb(39, 174, 96)
            };
            this.Controls.Add(pnlSidebar);

            int btnY = 20;
            int btnHeight = 45;
            int gap = 5;

            btnDashboard = CreateSidebarButton("📊 Dashboard", btnY); btnY += btnHeight + gap;
            btnDashboard.Click += (s, e) => LoadDashboard();

            btnMyUnits = CreateSidebarButton("🏠 Dairelerim", btnY); btnY += btnHeight + gap;
            btnMyUnits.Click += (s, e) => LoadMyUnits();

            btnMyCharges = CreateSidebarButton("💰 Aidatlarım", btnY); btnY += btnHeight + gap;
            btnMyCharges.Click += (s, e) => LoadMyCharges();

            btnMyContracts = CreateSidebarButton("📝 Sözleşmelerim", btnY); btnY += btnHeight + gap;
            btnMyContracts.Click += (s, e) => LoadMyContracts();
            
            btnMyPayments = CreateSidebarButton("💳 Ödemelerim", btnY); btnY += btnHeight + gap;
            btnMyPayments.Click += (s, e) => LoadMyPayments();

            btnAnnouncements = CreateSidebarButton("📢 Duyurular", btnY); btnY += btnHeight + gap;
            btnAnnouncements.Click += (s, e) => LoadAnnouncements();

            btnTenantRequest = CreateSidebarButton("🔑 Kiracı Talebi", btnY); btnY += btnHeight + gap;
            btnTenantRequest.Click += (s, e) => ShowTenantRequestDialog();

            btnNewTicket = CreateSidebarButton("🎫 Arıza/İstek", btnY); btnY += btnHeight + gap;
            btnNewTicket.Click += (s, e) => ShowNewTicketDialog();

            btnMyTickets = CreateSidebarButton("📋 Taleplerim", btnY); btnY += btnHeight + gap;
            btnMyTickets.Click += (s, e) => LoadMyTickets();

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

            pnlActions = new Panel
            {
                Size = new Size(940, 50),
                Location = new Point(20, 55),
                BackColor = Color.Transparent
            };
            pnlContent.Controls.Add(pnlActions);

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
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(46, 204, 113);
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvData.ColumnHeadersHeight = 40;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 250, 248);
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
                BackColor = Color.FromArgb(39, 174, 96),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(46, 204, 113);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(39, 174, 96);
            pnlSidebar.Controls.Add(btn);
            return btn;
        }

        private void LoadDashboard()
        {
            lblContentTitle.Text = "📊 Ev Sahibi Dashboard - Mülk Özeti";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = false;

            var dashboardPanel = new Panel
            {
                Location = new Point(20, 115),
                Size = new Size(1040, 500),
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            // ====== BÖLÜM 1: İSTATİSTİK KARTLARI ======
            var lblStatsTitle = new Label
            {
                Text = "📈 Mülk İstatistikleri",
                Location = new Point(0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblStatsTitle);

            var cards = new[]
            {
                ("🏠", "Dairelerim", "0", Color.FromArgb(52, 152, 219)),
                ("💰", "Bekleyen Borç", "0 ₺", Color.FromArgb(231, 76, 60)),
                ("✅", "Ödenen", "0 ₺", Color.FromArgb(46, 204, 113)),
                ("🎫", "Açık Talepler", "0", Color.FromArgb(155, 89, 182))
            };

            for (int i = 0; i < cards.Length; i++)
            {
                var card = CreateStatCard(cards[i].Item1, cards[i].Item2, cards[i].Item3, cards[i].Item4, i * 250);
                card.Location = new Point(i * 250, 30);
                dashboardPanel.Controls.Add(card);
            }

            // ====== BÖLÜM 2: DAİRELERİM ======
            var lblUnitsTitle = new Label
            {
                Text = "🏠 Dairelerim",
                Location = new Point(0, 170),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblUnitsTitle);

            var unitsList = new ListBox
            {
                Location = new Point(0, 200),
                Size = new Size(480, 120),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "lstUnits"
            };
            dashboardPanel.Controls.Add(unitsList);

            // ====== BÖLÜM 3: SON DUYURULAR ======
            var lblAnnTitle = new Label
            {
                Text = "📢 Son Duyurular",
                Location = new Point(500, 170),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblAnnTitle);

            var annList = new ListBox
            {
                Location = new Point(500, 200),
                Size = new Size(480, 120),
                Font = new Font("Segoe UI", 9),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "lstAnnouncements"
            };
            dashboardPanel.Controls.Add(annList);

            // ====== BÖLÜM 4: HIZLI İŞLEMLER ======
            var lblQuickTitle = new Label
            {
                Text = "⚡ Hızlı İşlemler",
                Location = new Point(0, 340),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblQuickTitle);

            var quickPanel = new FlowLayoutPanel
            {
                Location = new Point(0, 370),
                Size = new Size(980, 50),
                FlowDirection = FlowDirection.LeftToRight
            };

            var quickBtns = new[]
            {
                ("🎫 Talep Oluştur", Color.FromArgb(155, 89, 182)),
                ("💳 Ödeme Yap", Color.FromArgb(46, 204, 113)),
                ("🔄 Yenile", Color.FromArgb(52, 152, 219))
            };

            foreach (var btn in quickBtns)
            {
                var quickBtn = new Button
                {
                    Text = btn.Item1,
                    Size = new Size(150, 40),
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
                var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
                var unitCount = units?.Count ?? 0;
                var announcements = await ApiClient.Instance.GetAnnouncementsAsync();

                decimal unpaid = 0;
                decimal paid = 0;
                int openTickets = 0;

                if (units != null)
                {
                    foreach (var unit in units)
                    {
                        var charges = await ApiClient.Instance.GetChargesByUnitAsync(unit.Id);
                        if (charges != null)
                        {
                            unpaid += charges.Where(c => !c.IsPaid).Sum(c => c.Amount);
                            paid += charges.Where(c => c.IsPaid).Sum(c => c.Amount);
                        }
                        var tickets = await ApiClient.Instance.GetTicketsByUnitAsync(unit.Id);
                        if (tickets != null)
                        {
                            openTickets += tickets.Count(t => t.Status == 0 || t.Status == 1);
                        }
                    }
                }

                // Kartları güncelle (index 1-4, 0 is title)
                int cardIdx = 1;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], unitCount.ToString());
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], $"{unpaid:N0} ₺");
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], $"{paid:N0} ₺");
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], openTickets.ToString());

                // Dairelerim listesi
                var unitsList = dashboardPanel.Controls.Find("lstUnits", true).FirstOrDefault() as ListBox;
                if (unitsList != null && units != null)
                {
                    unitsList.Items.Clear();
                    foreach (var u in units)
                    {
                        var tenant = !string.IsNullOrEmpty(u.TenantName) ? $"👤 {u.TenantName}" : "🔓 Boş";
                        unitsList.Items.Add($"🏠 {u.ApartmentName} {u.Block}-{u.Floor}-{u.DoorNo} | {tenant}");
                    }
                    if (unitsList.Items.Count == 0) unitsList.Items.Add("Henüz daireniz yok.");
                }

                // Son duyurular
                var annList = dashboardPanel.Controls.Find("lstAnnouncements", true).FirstOrDefault() as ListBox;
                if (annList != null && announcements != null)
                {
                    annList.Items.Clear();
                    var recentAnn = announcements.OrderByDescending(a => a.CreatedAt).Take(5).ToList();
                    foreach (var a in recentAnn)
                    {
                        var date = a.CreatedAt.ToString("dd.MM");
                        annList.Items.Add($"[{date}] {a.Title}");
                    }
                    if (annList.Items.Count == 0) annList.Items.Add("Henüz duyuru yok.");
                }
            }
            catch { }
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

        private async void LoadMyUnits()
        {
            lblContentTitle.Text = "🏠 Dairelerim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            dgvData.DataSource = units;
            FormatUnitColumns();
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void LoadMyCharges()
        {
            lblContentTitle.Text = "💰 Aidatlarım";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            var allCharges = new System.Collections.Generic.List<ChargeDto>();

            if (units != null)
            {
                foreach (var unit in units)
                {
                    // Ev sahibi SADECE BOŞ dairelerin aidatlarını görür ve öder
                    if (unit.IsEmpty || !unit.TenantId.HasValue)
                    {
                        var charges = await ApiClient.Instance.GetChargesByUnitAsync(unit.Id, "Dues");
                        if (charges != null) allCharges.AddRange(charges);
                    }
                }
            }

            dgvData.DataSource = allCharges;
            FormatChargeColumns();

            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;

            if (allCharges.Count == 0)
            {
                 MessageBox.Show("Ödenecek aidat borcunuz (boş daireler için) bulunmamaktadır.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Ödeme butonu
                var btnPay = new Button
                {
                    Text = "💳 Ödeme Yap",
                    Location = new Point(0, 5),
                    Size = new Size(150, 40),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnPay.FlatAppearance.BorderSize = 0;
                btnPay.Click += BtnPay_Click;
                pnlActions.Controls.Add(btnPay);
            }
        }

        private async void LoadMyContracts()
        {
            lblContentTitle.Text = "📝 Sözleşmelerim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var btnNewContract = CreateActionButton("➕ Yeni Sözleşme", Color.FromArgb(52, 152, 219), 0);
            btnNewContract.Click += BtnNewContract_Click;
            pnlActions.Controls.Add(btnNewContract);

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            var allContracts = new System.Collections.Generic.List<ContractDto>();

            if (units != null)
            {
                foreach (var unit in units)
                {
                    var contracts = await ApiClient.Instance.GetContractsByUnitAsync(unit.Id);
                    if (contracts != null) allContracts.AddRange(contracts);
                }
            }

            dgvData.DataSource = allContracts;
            FormatContractColumns();
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void BtnNewContract_Click(object? sender, EventArgs e)
        {
            // Kiracısı olmayan daireleri listele
            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            var emptyUnits = units?.Where(u => u.IsEmpty || !u.TenantId.HasValue).ToList();

            if (emptyUnits == null || emptyUnits.Count == 0)
            {
                MessageBox.Show("Sözleşme yapılabilecek boş daireniz yok!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var dialog = new Form
            {
                Text = "Yeni Kira Sözleşmesi Taslağı",
                Size = new Size(450, 500),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblUnit = new Label { Text = "Daire Seçin:", Location = new Point(20, 20), AutoSize = true };
            var cmbUnit = new ComboBox { Location = new Point(20, 45), Size = new Size(390, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var u in emptyUnits)
                cmbUnit.Items.Add(new { Id = u.Id, Display = $"{u.ApartmentName} - {u.Block}/{u.Floor}/{u.DoorNo}" });
            cmbUnit.DisplayMember = "Display";
            if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;

            // Kiracı seçimi (Sistemde kayıtlı kiracılardan mı? Yoksa yeni mi? 
            // Mevcut sistemde: Tenant rolündeki kullanıcıları listeleyelim.
            var allTenants = await ApiClient.Instance.GetUsersByRoleAsync("Tenant");
            
            var lblTenant = new Label { Text = "Kiracı Seçin (Sisteme Kayıtlı):", Location = new Point(20, 80), AutoSize = true };
            var cmbTenant = new ComboBox { Location = new Point(20, 105), Size = new Size(390, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            if (allTenants != null)
            {
                cmbTenant.DataSource = allTenants;
                cmbTenant.DisplayMember = "FullName";
                cmbTenant.ValueMember = "Id";
            }

            var lblStart = new Label { Text = "Başlangıç Tarihi:", Location = new Point(20, 140), AutoSize = true };
            var dtpStart = new DateTimePicker { Location = new Point(20, 165), Size = new Size(180, 25), Value = DateTime.Today };

            var lblEnd = new Label { Text = "Bitiş Tarihi:", Location = new Point(230, 140), AutoSize = true };
            var dtpEnd = new DateTimePicker { Location = new Point(230, 165), Size = new Size(180, 25), Value = DateTime.Today.AddYears(1) };

            var lblRent = new Label { Text = "Aylık Kira (₺):", Location = new Point(20, 200), AutoSize = true };
            var numRent = new NumericUpDown { Location = new Point(20, 225), Size = new Size(150, 25), Minimum = 100, Maximum = 100000, Value = 5000, DecimalPlaces = 2 };

            var lblDeposit = new Label { Text = "Depozito (₺):", Location = new Point(230, 200), AutoSize = true };
            var numDeposit = new NumericUpDown { Location = new Point(230, 225), Size = new Size(150, 25), Minimum = 0, Maximum = 100000, Value = 10000, DecimalPlaces = 2 };

            var lblNotes = new Label { Text = "Notlar:", Location = new Point(20, 260), AutoSize = true };
            var txtNotes = new TextBox { Location = new Point(20, 285), Size = new Size(390, 60), Multiline = true };
            
            var lblInfo = new Label { Text = "* Sözleşme yönetici onayına gidecektir.", Location = new Point(20, 360), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9, FontStyle.Italic) };

            var btnSave = new Button
            {
                Text = "Gönder",
                Location = new Point(310, 400),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnSave.Click += async (s, ev) =>
            {
                dynamic? selectedUnit = cmbUnit.SelectedItem;
                if (selectedUnit == null) return;
                if (cmbTenant.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen kiracı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var request = new CreateContractRequest
                {
                    UnitId = selectedUnit.Id,
                    TenantId = (long)cmbTenant.SelectedValue,
                    StartDate = dtpStart.Value,
                    EndDate = dtpEnd.Value,
                    MonthlyRent = numRent.Value,
                    Deposit = numDeposit.Value,
                    Notes = txtNotes.Text,
                    IsApproved = false // ONAY BEKLİYOR
                };

                var result = await ApiClient.Instance.CreateContractAsync(request);
                if (result != null)
                {
                    MessageBox.Show("Sözleşme taslağı yöneticiye gönderildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                    LoadMyContracts();
                }
            };

            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;

            dialog.Controls.AddRange(new Control[] { lblUnit, cmbUnit, lblTenant, cmbTenant, lblStart, dtpStart, lblEnd, dtpEnd, lblRent, numRent, lblDeposit, numDeposit, lblNotes, txtNotes, lblInfo, btnSave });
            dialog.ShowDialog();
        }

        private void FormatContractColumns()
        {
            dgvData.Columns["Id"].Visible = false;
            dgvData.Columns["UnitId"].Visible = false;
            dgvData.Columns["OwnerId"].Visible = false;
            dgvData.Columns["TenantId"].Visible = false;

            dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            dgvData.Columns["StartDate"].HeaderText = "Başlangıç";
            dgvData.Columns["EndDate"].HeaderText = "Bitiş";
            dgvData.Columns["MonthlyRent"].HeaderText = "Kira";
            dgvData.Columns["Deposit"].HeaderText = "Depozito";
            dgvData.Columns["IsApproved"].HeaderText = "Onay";
            dgvData.Columns["IsActive"].HeaderText = "Aktif";
        }

        private Button CreateActionButton(string text, Color color, int xPos)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(xPos, 0),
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

        private async void LoadMyPayments()
        {
            lblContentTitle.Text = "💳 Ödeme Geçmişim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            var allPayments = new System.Collections.Generic.List<PaymentDto>();

            if (units != null)
            {
                foreach (var unit in units)
                {
                    var payments = await ApiClient.Instance.GetPaymentsByUnitAsync(unit.Id);
                    if (payments != null) allPayments.AddRange(payments);
                }
            }

            dgvData.DataSource = allPayments.Where(p => p.PaidByUserId == Session.UserId).ToList();
            FormatPaymentColumns();
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void LoadAnnouncements()
        {
            lblContentTitle.Text = "📢 Duyurular";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var announcements = await ApiClient.Instance.GetAnnouncementsAsync();
            dgvData.DataSource = announcements;
            FormatAnnouncementColumns();
            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void LoadMyTickets()
        {
            lblContentTitle.Text = "📋 Taleplerim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var myTickets = await ApiClient.Instance.GetTicketsByUserAsync(Session.UserId);
            dgvData.DataSource = myTickets;
            FormatTicketColumns();

            // CellFormatting olayını bağla (Renk ve Türkçe durum için)
            dgvData.CellFormatting -= DgvData_CellFormatting; // Önce çıkar ki çoklu ekleme olmasın
            dgvData.CellFormatting += DgvData_CellFormatting;
        }



        private async void ShowTenantRequestDialog()
        {
            var allUnits = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            if (allUnits == null || allUnits.Count == 0)
            {
                MessageBox.Show("Henüz size atanmış daire bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Sistemdeki kiracıları getir (Ekleme işlemi için)
            var tenants = await ApiClient.Instance.GetUsersByRoleAsync("Tenant");

            using var dialog = new Form
            {
                Text = "Kiracı Ekleme/Çıkarma Talebi",
                Size = new Size(500, 480),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblType = new Label { Text = "Talep Türü:", Location = new Point(20, 20), AutoSize = true };
            var cmbType = new ComboBox { Location = new Point(20, 45), Size = new Size(440, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new[] { "🔑 Kiracı Ekleme Talebi", "🚪 Kiracı Çıkarma Talebi" });
            cmbType.SelectedIndex = 0;

            var lblUnit = new Label { Text = "Daire:", Location = new Point(20, 80), AutoSize = true };
            var cmbUnit = new ComboBox { Location = new Point(20, 105), Size = new Size(440, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Kiracı Seçimi (Ekleme için)
            var lblSelectTenant = new Label { Text = "Kiracı Seç:", Location = new Point(20, 140), AutoSize = true, Visible = false };
            var cmbTenants = new ComboBox { Location = new Point(20, 165), Size = new Size(440, 25), DropDownStyle = ComboBoxStyle.DropDownList, Visible = false };

            // Mevcut Kiracı Adı (Çıkarma için veya Bilgi)
            var lblTenantName = new Label { Text = "Kiracı Adı:", Location = new Point(20, 140), AutoSize = true };
            var txtTenantName = new TextBox { Location = new Point(20, 165), Size = new Size(440, 25), ReadOnly = true };

            var lblTenantPhone = new Label { Text = "Kiracı Telefon:", Location = new Point(20, 200), AutoSize = true };
            var txtTenantPhone = new TextBox { Location = new Point(20, 225), Size = new Size(200, 25), ReadOnly = true };

            var lblNotes = new Label { Text = "Açıklama/Notlar:", Location = new Point(20, 260), AutoSize = true };
            var txtNotes = new TextBox { Location = new Point(20, 285), Size = new Size(440, 80), Multiline = true };

            // Olay tanımlamaları
            cmbType.SelectedIndexChanged += (s, e) => UpdateUIForRequestType();
            cmbUnit.SelectedIndexChanged += (s, e) => UpdateTenantInfo();
            cmbTenants.SelectedIndexChanged += (s, e) =>
            {
                if (cmbTenants.SelectedItem != null)
                {
                    dynamic selectedTenant = cmbTenants.SelectedItem;
                    var t = (UserDto)selectedTenant.User;
                    txtTenantName.Text = t.FullName;
                    txtTenantPhone.Text = t.Phone ?? "";
                }
            };

            // Talep türüne göre daire listesini ve kiracı bilgilerini güncelle
            void UpdateUIForRequestType()
            {
                cmbUnit.Items.Clear();
                txtTenantName.Clear();
                txtTenantPhone.Clear();

                if (cmbType.SelectedIndex == 0) // Kiracı Ekleme
                {
                    lblSelectTenant.Visible = true;
                    cmbTenants.Visible = true;
                    lblTenantName.Visible = false;
                    txtTenantName.Visible = false;

                    // Kiracı combobox'ı doldur
                    cmbTenants.Items.Clear();
                    if (tenants != null)
                    {
                        foreach (var t in tenants)
                        {
                            cmbTenants.Items.Add(new { User = t, Display = $"{t.FullName} ({t.Phone ?? "-"})" });
                        }
                        cmbTenants.DisplayMember = "Display";
                        if (cmbTenants.Items.Count > 0) cmbTenants.SelectedIndex = 0;
                    }
                    
                    // Sadece kiracısı OLMAYAN daireleri göster
                    var availableUnits = allUnits.Where(u => string.IsNullOrEmpty(u.TenantName)).ToList();
                    foreach (var u in availableUnits)
                    {
                        cmbUnit.Items.Add(new { Unit = u, Display = $"{u.ApartmentName} - Blok {u.Block}, Kat {u.Floor}, Daire {u.DoorNo} (Boş)" });
                    }
                }
                else // Kiracı Çıkarma
                {
                    lblSelectTenant.Visible = false;
                    cmbTenants.Visible = false;
                    lblTenantName.Visible = true;
                    txtTenantName.Visible = true;
                    
                    lblTenantName.Text = "Mevcut Kiracı:";

                    // Sadece kiracısı OLAN daireleri göster
                    var occupiedUnits = allUnits.Where(u => !string.IsNullOrEmpty(u.TenantName)).ToList();
                    foreach (var u in occupiedUnits)
                    {
                        cmbUnit.Items.Add(new { Unit = u, Display = $"{u.ApartmentName} - Blok {u.Block}, Kat {u.Floor}, Daire {u.DoorNo} (Kiracı: {u.TenantName})" });
                    }
                }

                cmbUnit.DisplayMember = "Display";
                if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;
            }

            // Daire seçildiğinde kiracı bilgilerini doldur (çıkarma için)
            void UpdateTenantInfo()
            {
                if (cmbType.SelectedIndex == 1 && cmbUnit.SelectedItem != null) // Kiracı Çıkarma
                {
                    dynamic selected = cmbUnit.SelectedItem;
                    var unit = selected.Unit;
                    
                    txtTenantName.Text = unit.TenantName ?? "";
                    txtTenantPhone.Text = unit.TenantPhone ?? "";
                }
            }

            UpdateUIForRequestType(); // İlk yükleme

            var btnSend = new Button
            {
                Text = "Talebi Gönder",
                Location = new Point(340, 380),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSend.Click += async (s, ev) =>
            {
                if (cmbUnit.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen bir daire seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                dynamic selected = cmbUnit.SelectedItem;
                var unit = selected.Unit;

                var requestType = cmbType.SelectedIndex == 0 ? "Kiracı Ekleme" : "Kiracı Çıkarma";
                var description = $"📋 Talep Türü: {requestType}\n\n";
                description += $"🏢 Daire: {unit.ApartmentName} - Blok {unit.Block}, Kat {unit.Floor}, Daire {unit.DoorNo}\n\n";
                
                if (cmbType.SelectedIndex == 0) // Ekleme
                {
                     if (cmbTenants.SelectedItem == null)
                    {
                        MessageBox.Show("Lütfen bir kiracı seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dynamic selectedTenant = cmbTenants.SelectedItem;
                    var t = (UserDto)selectedTenant.User;

                    description += $"👤 Eklenecek Kiracı: {t.FullName}\n";
                    description += $"📞 Telefon: {t.Phone ?? "-"}\n";
                    description += $"✉️ Email: {t.Email}\n\n";
                }
                else // Çıkarma
                {
                    description += $"👤 Çıkarılacak Kiracı: {txtTenantName.Text}\n";
                    description += $"📞 Telefon: {txtTenantPhone.Text}\n\n";
                }
                
                description += $"📝 Notlar:\n{txtNotes.Text}";

                var result = await ApiClient.Instance.CreateTicketAsync(new CreateTicketRequest
                {
                    UnitId = unit.Id,
                    Title = $"{requestType} Talebi - {unit.ApartmentName}",
                    Description = description
                });
                
                if (result != null)
                {
                    MessageBox.Show("Talebiniz yöneticiye iletildi!\nOnay sonrası işlem yapılacaktır.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblType, cmbType, lblUnit, cmbUnit, lblSelectTenant, cmbTenants, lblTenantName, txtTenantName, lblTenantPhone, txtTenantPhone, lblNotes, txtNotes, btnSend });
            dialog.ShowDialog();
        }

        private async void ShowNewTicketDialog()
        {
            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Owner");
            if (units == null || units.Count == 0)
            {
                MessageBox.Show("Henüz size atanmış daire bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new Form
            {
                Text = "Yeni Talep Oluştur",
                Size = new Size(500, 450),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblUnit = new Label { Text = "Daire:", Location = new Point(20, 20), AutoSize = true };
            var cmbUnit = new ComboBox { Location = new Point(20, 45), Size = new Size(440, 25), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var u in units)
                cmbUnit.Items.Add(new { Id = u.Id, Display = $"{u.Block}-{u.Floor}-{u.DoorNo}" });
            cmbUnit.DisplayMember = "Display";
            if (cmbUnit.Items.Count > 0) cmbUnit.SelectedIndex = 0;

            var lblTitle = new Label { Text = "Başlık:", Location = new Point(20, 80), AutoSize = true };
            var txtTitle = new TextBox { Location = new Point(20, 105), Size = new Size(440, 25) };

            var lblDesc = new Label { Text = "Açıklama:", Location = new Point(20, 140), AutoSize = true };
            var txtDesc = new TextBox { Location = new Point(20, 165), Size = new Size(440, 180), Multiline = true };

            var btnSave = new Button
            {
                Text = "Gönder",
                Location = new Point(360, 360),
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
                dynamic? selectedUnit = cmbUnit.SelectedItem;
                if (selectedUnit == null) return;

                var result = await ApiClient.Instance.CreateTicketAsync(new CreateTicketRequest
                {
                    UnitId = selectedUnit.Id,
                    Title = txtTitle.Text,
                    Description = txtDesc.Text
                });
                if (result != null)
                {
                    MessageBox.Show("Talebiniz iletildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblUnit, cmbUnit, lblTitle, txtTitle, lblDesc, txtDesc, btnSave });
            dialog.ShowDialog();
        }

        private async void BtnPay_Click(object? sender, EventArgs e)
        {
            if (dgvData.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen ödemek istediğiniz aidatı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvData.SelectedRows[0];
            var chargeId = Convert.ToInt64(row.Cells["Id"].Value);
            var unitId = Convert.ToInt64(row.Cells["UnitId"].Value);
            var amount = Convert.ToDecimal(row.Cells["Amount"].Value);
            var isPaid = Convert.ToBoolean(row.Cells["IsPaid"].Value);

            if (isPaid)
            {
                MessageBox.Show("Bu aidat zaten ödenmiş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmResult = MessageBox.Show($"₺{amount:N2} tutarındaki aidatı ödemek istiyor musunuz?", "Ödeme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirmResult == DialogResult.Yes)
            {
                var result = await ApiClient.Instance.CreatePaymentAsync(new CreatePaymentRequest
                {
                    UnitId = unitId,
                    ChargeId = chargeId,
                    Amount = amount,
                    PaymentDate = DateTime.Now,
                    Method = "Online",
                    PaidByUserId = Session.UserId
                });

                if (result != null)
                {
                    MessageBox.Show("Ödeme başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMyCharges();
                }
            }
        }

        private void ClearExtraControls()
        {
            var toRemove = pnlContent.Controls.Cast<Control>()
                .Where(c => c != lblContentTitle && c != pnlActions && c != dgvData).ToList();
            foreach (var c in toRemove) { pnlContent.Controls.Remove(c); c.Dispose(); }
        }

        #region Format Columns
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
            if (dgvData.Columns.Contains("OwnerName")) dgvData.Columns["OwnerName"].Visible = false;
            if (dgvData.Columns.Contains("TenantId")) dgvData.Columns["TenantId"].Visible = false;
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].HeaderText = "Kiracı";
            if (dgvData.Columns.Contains("IsEmpty")) dgvData.Columns["IsEmpty"].HeaderText = "Boş?";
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
            if (dgvData.Columns.Contains("IsPaid")) dgvData.Columns["IsPaid"].HeaderText = "Ödendi?";
        }

        private void FormatPaymentColumns()
        {
            if (dgvData.Columns.Contains("Id")) dgvData.Columns["Id"].HeaderText = "ID";
            if (dgvData.Columns.Contains("UnitId")) dgvData.Columns["UnitId"].Visible = false;
            if (dgvData.Columns.Contains("UnitInfo")) dgvData.Columns["UnitInfo"].HeaderText = "Daire";
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].HeaderText = "Ödeyen / Kiracı";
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

        private void DgvData_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvData.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int status))
                {
                    if (dgvData.DataSource is List<TicketDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Açık"; e.CellStyle.ForeColor = Color.OrangeRed; break;
                            case 1: e.Value = "⚙️ İşlemde"; e.CellStyle.ForeColor = Color.Orange; break;
                            case 2: e.Value = "✅ Çözüldü"; e.CellStyle.ForeColor = Color.Green; break;
                            case 3: e.Value = "🔒 Kapatıldı"; e.CellStyle.ForeColor = Color.Gray; break;
                        }
                    }
                    else if (dgvData.DataSource is List<PaymentDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Beklemede"; e.CellStyle.ForeColor = Color.Orange; break;
                            case 1: e.Value = "✅ Onaylandı"; e.CellStyle.ForeColor = Color.Green; break;
                            case 2: e.Value = "❌ Reddedildi"; e.CellStyle.ForeColor = Color.Red; break;
                        }
                    }
                    else if (dgvData.DataSource is List<ContractDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Onay Bekliyor"; break;
                            case 1: e.Value = "👤 Kiracı Onayladı"; break;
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
                }
            }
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
