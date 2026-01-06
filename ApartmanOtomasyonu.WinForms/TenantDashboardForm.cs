using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace ApartmanOtomasyonu.WinForms
{
    public class TenantDashboardForm : Form
    {
        private Panel pnlHeader;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblWelcome;
        private Label lblRole;
        private Button btnLogout;

        // Sidebar buttons
        private Button btnDashboard;
        private Button btnMyUnit;
        private Button btnMyInvites; // Davetler
        
        private Button btnMyBills; // Borçlar ve Ödeme
        private Button btnPaymentHistory; // Geçmiş Ödemeler
        private Button btnAnnouncements;
        private Button btnNewTicket;
        private Button btnMyTickets;
        private Button btnMyContract;

        // Content controls
        private Label lblContentTitle;
        private DataGridView dgvData;
        private Panel pnlActions;
        private bool isLoggingOut = false;

        public TenantDashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void InitializeComponent()
        {
            this.Size = new Size(1200, 800);
            this.Text = "Kiracı Paneli - Apartman Otomasyonu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Header Panel
            pnlHeader = new Panel
            {
                Size = new Size(1200, 70),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(230, 126, 34)
            };
            this.Controls.Add(pnlHeader);

            lblWelcome = new Label
            {
                Text = $"🔑 Hoş geldin, {Session.FullName}",
                Location = new Point(220, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White
            };
            pnlHeader.Controls.Add(lblWelcome);

            lblRole = new Label
            {
                Text = "Kiracı",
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
                BackColor = Color.FromArgb(192, 57, 43),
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
                BackColor = Color.FromArgb(211, 84, 0)
            };
            this.Controls.Add(pnlSidebar);

            int btnY = 20;
            int btnHeight = 45;
            int gap = 5;

            btnDashboard = CreateSidebarButton("📊 Dashboard", btnY); btnY += btnHeight + gap;
            btnDashboard.Click += (s, e) => LoadDashboard();

            btnMyUnit = CreateSidebarButton("🏠 Dairem", btnY); btnY += btnHeight + gap;
            btnMyUnit.Click += (s, e) => LoadMyUnit();

            btnMyInvites = CreateSidebarButton("📩 Davetler", btnY); btnY += btnHeight + gap;
            btnMyInvites.Click += (s, e) => LoadMyInvites();

            btnMyBills = CreateSidebarButton("💰 Borçlarım / Ödeme", btnY); btnY += btnHeight + gap;
            btnMyBills.Click += (s, e) => LoadMyBills();

            btnPaymentHistory = CreateSidebarButton("💳 Ödeme Geçmişi", btnY); btnY += btnHeight + gap;
            btnPaymentHistory.Click += (s, e) => LoadPaymentHistory();

            btnAnnouncements = CreateSidebarButton("📢 Duyurular", btnY); btnY += btnHeight + gap;
            btnAnnouncements.Click += (s, e) => LoadAnnouncements();

            btnNewTicket = CreateSidebarButton("🎫 Talep Oluştur", btnY); btnY += btnHeight + gap;
            btnNewTicket.Click += (s, e) => ShowNewTicketDialog();

            btnMyTickets = CreateSidebarButton("📋 Taleplerim", btnY); btnY += btnHeight + gap;
            btnMyTickets.Click += (s, e) => LoadMyTickets();

            btnMyContract = CreateSidebarButton("📄 Sözleşmem", btnY); btnY += btnHeight + gap;
            btnMyContract.Click += (s, e) => LoadMyContractInfo();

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
            dgvData.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(230, 126, 34);
            dgvData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvData.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvData.ColumnHeadersHeight = 40;
            dgvData.EnableHeadersVisualStyles = false;
            dgvData.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 248, 240);
            dgvData.CellFormatting += DgvData_CellFormatting; // Eklendi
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
                BackColor = Color.FromArgb(211, 84, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(15, 0, 0, 0),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(230, 126, 34);
            btn.MouseLeave += (s, e) => btn.BackColor = Color.FromArgb(211, 84, 0);
            pnlSidebar.Controls.Add(btn);
            return btn;
        }

        private void LoadDashboard()
        {
            lblContentTitle.Text = "📊 Kiracı Dashboard - Özet Bilgiler";
            ClearExtraControls();
            pnlActions.Controls.Clear();
            dgvData.Visible = false;

            var dashboardPanel = new Panel
            {
                Location = new Point(20, 115),
                Size = new Size(1040, 480),
                BackColor = Color.Transparent,
                AutoScroll = true
            };

            // ====== BÖLÜM 1: İSTATİSTİK KARTLARI ======
            var lblStatsTitle = new Label
            {
                Text = "📈 Özet Bilgiler",
                Location = new Point(0, 0),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblStatsTitle);

            var cards = new[]
            {
                ("🏠", "Dairem", "-", Color.FromArgb(52, 152, 219)),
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

            // ====== BÖLÜM 2: YAKLAŞAN ÖDEMELER ======
            var lblPaymentTitle = new Label
            {
                Text = "💳 Yaklaşan Ödemeler",
                Location = new Point(0, 170),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true
            };
            dashboardPanel.Controls.Add(lblPaymentTitle);

            var paymentList = new ListBox
            {
                Location = new Point(0, 200),
                Size = new Size(480, 120),
                Font = new Font("Segoe UI", 10),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Name = "lstPayments"
            };
            dashboardPanel.Controls.Add(paymentList);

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
                ("💳 Ödeme Yap", Color.FromArgb(46, 204, 113)),
                ("🎫 Talep Oluştur", Color.FromArgb(155, 89, 182)),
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
                var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Tenant");
                var unit = units?.FirstOrDefault();
                var announcements = await ApiClient.Instance.GetAnnouncementsAsync();

                decimal unpaid = 0;
                decimal paid = 0;
                int openTickets = 0;
                string unitInfo = "Atanmamış";
                System.Collections.Generic.List<ChargeDto>? charges = null;

                if (unit != null)
                {
                    unitInfo = $"{unit.ApartmentName} {unit.Block}-{unit.Floor}-{unit.DoorNo}";
                    charges = await ApiClient.Instance.GetChargesByUnitAsync(unit.Id);
                    if (charges != null)
                    {
                        unpaid = charges.Where(c => !c.IsPaid).Sum(c => c.Amount);
                        paid = charges.Where(c => c.IsPaid).Sum(c => c.Amount);
                    }
                    var tickets = await ApiClient.Instance.GetTicketsByUnitAsync(unit.Id);
                    if (tickets != null)
                    {
                        openTickets = tickets.Count(t => t.Status == 0 || t.Status == 1);
                    }
                }

                // Kartları güncelle (index 1-4, 0 is title)
                int cardIdx = 1;
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], unitInfo);
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], $"{unpaid:N0} ₺");
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], $"{paid:N0} ₺");
                UpdateStatCard(dashboardPanel.Controls[cardIdx++], openTickets.ToString());

                // Yaklaşan ödemeler listesi
                var paymentList = dashboardPanel.Controls.Find("lstPayments", true).FirstOrDefault() as ListBox;
                if (paymentList != null)
                {
                    paymentList.Items.Clear();
                    if (charges != null)
                    {
                        var unpaidCharges = charges.Where(c => !c.IsPaid).OrderBy(c => c.DueDate).Take(5).ToList();
                        foreach (var c in unpaidCharges)
                        {
                            var daysLeft = (c.DueDate - DateTime.Now).Days;
                            var urgency = daysLeft < 0 ? "🔴 Gecikmiş" : daysLeft <= 7 ? "🟠 Yakında" : "🟢";
                            paymentList.Items.Add($"{urgency} {c.Amount:N0} ₺ - {c.Description} (Son: {c.DueDate:dd.MM})");
                        }
                    }
                    if (paymentList.Items.Count == 0) paymentList.Items.Add("✅ Bekleyen ödemeniz yok!");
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

        private async void LoadMyUnit()
        {
            lblContentTitle.Text = "🏠 Dairem";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Tenant");
            dgvData.DataSource = units;
            FormatUnitColumns();
        }

        private async void LoadMyCharges()
        {
            lblContentTitle.Text = "💰 Aidat/Borçlarım";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Tenant");
            var allCharges = new System.Collections.Generic.List<ChargeDto>();

            if (units != null)
            {
                foreach (var unit in units)
                {
                    var charges = await ApiClient.Instance.GetChargesByUnitAsync(unit.Id);
                    if (charges != null) allCharges.AddRange(charges);
                }
            }

            dgvData.DataSource = allCharges;
            FormatChargeColumns();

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

        private async void LoadMyBills()
        {
            lblContentTitle.Text = "💰 Bekleyen Borçlarım (Kira + Aidat)";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Tenant");
            if (units == null || units.Count == 0)
            {
                MessageBox.Show("Atanmış daireniz bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var allCharges = new System.Collections.Generic.List<ChargeDto>();
            foreach (var unit in units)
            {
                // Hem kira hem aidat borçlarını çek (filtreleme yapmadan hepsini getirip gridde gösterebiliriz veya sadece ödenmemişleri)
                var charges = await ApiClient.Instance.GetChargesByUnitAsync(unit.Id, null); // null query = hepsi
                if (charges != null) 
                {
                    // Şimdilik sadece ödenmemişleri ödeme butonuna ekleyelim, ama hepsini gridde görelim
                    allCharges.AddRange(charges);
                }
            }

            dgvData.DataSource = allCharges.OrderByDescending(c => c.DueDate).ToList();
            FormatChargeColumns();

            if (allCharges.Any(c => !c.IsPaid)) 
                AddPayButton();
        }

        private async void LoadPaymentHistory()
        {
            lblContentTitle.Text = "💳 Ödeme Geçmişim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            // Kiracı çıkartılsa bile kendi yaptığı ödemeleri görebilir
            var payments = await ApiClient.Instance.GetPaymentsByUserAsync(Session.UserId);

            dgvData.DataSource = payments ?? new System.Collections.Generic.List<PaymentDto>();
            FormatPaymentColumns();

            dgvData.CellFormatting -= DgvData_CellFormatting;
            dgvData.CellFormatting += DgvData_CellFormatting;
        }

        private async void LoadMyInvites()
        {
            lblContentTitle.Text = "📩 Sözleşme Davetleri";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var invites = await ApiClient.Instance.GetMyInvitesAsync();
            dgvData.DataSource = invites;
            
            // Format Columns manually
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = false;
            
            dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitInfo", HeaderText = "Daire" });
            dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "OwnerName", HeaderText = "Ev Sahibi" });
            dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "MonthlyRent", HeaderText = "Kira", DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } });
            dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StartDate", HeaderText = "Başlangıç" });
            dgvData.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "EndDate", HeaderText = "Bitiş" });

            if (invites != null && invites.Count > 0)
            {
                var btnAccept = new Button
                {
                    Text = "✅ Kabul Et",
                    Location = new Point(0, 5),
                    Size = new Size(150, 40),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    BackColor = Color.FromArgb(46, 204, 113),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btnAccept.FlatAppearance.BorderSize = 0;
                btnAccept.Click += async (s, e) =>
                {
                    if (dgvData.SelectedRows.Count > 0)
                    {
                        var row = dgvData.SelectedRows[0];
                        if (row.DataBoundItem is ContractDto invite)
                        {
                            bool success = await ApiClient.Instance.AcceptContractInviteAsync(invite.Id);
                            if (success)
                            {
                                MessageBox.Show("Davet kabul edildi. Yönetici onayı bekleniyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                LoadMyInvites(); // Refresh
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show("Lütfen bir davet seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                };
                pnlActions.Controls.Add(btnAccept);
            }
        }

        private void AddPayButton()
        {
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

        private async void LoadAnnouncements()
        {
            lblContentTitle.Text = "📢 Duyurular";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var announcements = await ApiClient.Instance.GetAnnouncementsAsync();
            dgvData.DataSource = announcements;
            FormatAnnouncementColumns();
        }

        private async void LoadMyTickets()
        {
            lblContentTitle.Text = "📋 Taleplerim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            // Sadece birim üzerinden değil, kullanıcının oluşturduğu tüm talepleri getirelim
            var tickets = await ApiClient.Instance.GetTicketsByUserAsync(Session.UserId);
            dgvData.DataSource = tickets;
            FormatTicketColumns();
        }

        private async void ShowNewTicketDialog()
        {
            var units = await ApiClient.Instance.GetUnitsByUserIdAsync(Session.UserId, "Tenant");
            if (units == null || units.Count == 0)
            {
                MessageBox.Show("Henüz size atanmış daire bulunmuyor.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var unit = units.First();

            using var dialog = new Form
            {
                Text = "Yeni Talep Oluştur",
                Size = new Size(500, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblUnit = new Label { Text = $"Daire: {unit.Block}-{unit.Floor}-{unit.DoorNo}", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) };

            var lblTitle = new Label { Text = "Başlık:", Location = new Point(20, 60), AutoSize = true };
            var txtTitle = new TextBox { Location = new Point(20, 85), Size = new Size(440, 25) };

            var lblDesc = new Label { Text = "Açıklama:", Location = new Point(20, 120), AutoSize = true };
            var txtDesc = new TextBox { Location = new Point(20, 145), Size = new Size(440, 150), Multiline = true };

            var btnSave = new Button
            {
                Text = "Gönder",
                Location = new Point(360, 310),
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

                var result = await ApiClient.Instance.CreateTicketAsync(new CreateTicketRequest
                {
                    UnitId = unit.Id,
                    Title = txtTitle.Text,
                    Description = txtDesc.Text
                });
                if (result != null)
                {
                    MessageBox.Show("Talebiniz iletildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dialog.Close();
                }
            };

            dialog.Controls.AddRange(new Control[] { lblUnit, lblTitle, txtTitle, lblDesc, txtDesc, btnSave });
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
                    MessageBox.Show("Ödeme talebiniz yöneticinin onayına gönderildi. Onaylandıktan sonra borcunuz kapalı görünecektir.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMyBills();
                }
            }
        }

        private void DgvData_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvData.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int status))
                {
                    // TicketStatus or PaymentStatus mapping
                    if (dgvData.DataSource is System.Collections.Generic.List<TicketDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Açık"; e.CellStyle.ForeColor = Color.Orange; break;
                            case 1: e.Value = "🏃 Devam Ediyor"; e.CellStyle.ForeColor = Color.Blue; break;
                            case 2: e.Value = "✅ Çözüldü"; e.CellStyle.ForeColor = Color.Green; break;
                            case 3: e.Value = "🔒 Kapalı"; e.CellStyle.ForeColor = Color.Gray; break;
                        }
                    }
                    else if (dgvData.DataSource is System.Collections.Generic.List<PaymentDto>)
                    {
                        switch (status)
                        {
                            case 0: e.Value = "⏳ Beklemede"; break;
                            case 1: e.Value = "✅ Ödendi"; break;
                            case 3: e.Value = "❌ İptal"; break;
                        }
                    }
                }
            }
            else if (dgvData.Columns[e.ColumnIndex].Name == "Type" && e.Value != null)
            {
                if (int.TryParse(e.Value.ToString(), out int type))
                {
                    // ChargeType mapping
                    switch (type)
                    {
                        case 0: e.Value = "💰 Aidat"; break;
                        case 1: e.Value = "⚒️ Demirbaş"; break;
                        case 2: e.Value = "🏠 Kira"; break;
                    }
                }
            }
        }

        private async void LoadMyContractInfo()
        {
            lblContentTitle.Text = "📄 Sözleşme Bilgilerim";
            ClearExtraControls();
            pnlActions.Controls.Clear();

            var contracts = await ApiClient.Instance.GetContractsAsync();
            var myContract = contracts?.FirstOrDefault(c => c.TenantId == Session.UserId && c.IsActive);

            if (myContract == null)
            {
                MessageBox.Show("Aktif konratınız bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var pnlInfo = new Panel { Location = new Point(20, 115), Size = new Size(600, 400), BackColor = Color.White };
            pnlInfo.Controls.Add(new Label { Text = "🏠 Daire:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 12, FontStyle.Bold) });
            pnlInfo.Controls.Add(new Label { Text = myContract.UnitInfo, Location = new Point(150, 20), AutoSize = true, Font = new Font("Segoe UI", 12) });

            pnlInfo.Controls.Add(new Label { Text = "👤 Ev Sahibi:", Location = new Point(20, 60), AutoSize = true, Font = new Font("Segoe UI", 11) });
            pnlInfo.Controls.Add(new Label { Text = myContract.OwnerName, Location = new Point(150, 60), AutoSize = true, Font = new Font("Segoe UI", 11) });

            pnlInfo.Controls.Add(new Label { Text = "📅 Başlangıç:", Location = new Point(20, 100), AutoSize = true, Font = new Font("Segoe UI", 11) });
            pnlInfo.Controls.Add(new Label { Text = myContract.StartDate.ToShortDateString(), Location = new Point(150, 100), AutoSize = true, Font = new Font("Segoe UI", 11) });

            pnlInfo.Controls.Add(new Label { Text = "📅 Bitiş:", Location = new Point(20, 140), AutoSize = true, Font = new Font("Segoe UI", 11) });
            pnlInfo.Controls.Add(new Label { Text = myContract.EndDate.ToShortDateString(), Location = new Point(150, 140), AutoSize = true, Font = new Font("Segoe UI", 11) });

            pnlInfo.Controls.Add(new Label { Text = "💰 Aylık Kira:", Location = new Point(20, 180), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold) });
            pnlInfo.Controls.Add(new Label { Text = $"{myContract.MonthlyRent:N2} ₺", Location = new Point(180, 180), AutoSize = true, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80) });

            pnlInfo.Controls.Add(new Label { Text = "📝 Aylık Aidat:", Location = new Point(20, 215), AutoSize = true, Font = new Font("Segoe UI", 11) });
            pnlInfo.Controls.Add(new Label { Text = $"{myContract.MonthlyDues:N2} ₺", Location = new Point(180, 215), AutoSize = true, Font = new Font("Segoe UI", 11) });

            pnlInfo.Controls.Add(new Label { Text = "📊 TOPLAM:", Location = new Point(20, 250), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(192, 57, 43) });
            pnlInfo.Controls.Add(new Label { Text = $"{(myContract.MonthlyRent + myContract.MonthlyDues):N2} ₺", Location = new Point(180, 250), AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.FromArgb(192, 57, 43) });

            pnlInfo.Controls.Add(new Label { Text = "📝 Notlar:", Location = new Point(20, 280), AutoSize = true, Font = new Font("Segoe UI", 11) });
            pnlInfo.Controls.Add(new Label { Text = string.IsNullOrEmpty(myContract.Notes) ? "-" : myContract.Notes, Location = new Point(20, 310), Size = new Size(540, 60), Font = new Font("Segoe UI", 10) });

            pnlContent.Controls.Add(pnlInfo);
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
            if (dgvData.Columns.Contains("OwnerName")) dgvData.Columns["OwnerName"].HeaderText = "Ev Sahibi";
            if (dgvData.Columns.Contains("TenantId")) dgvData.Columns["TenantId"].Visible = false;
            if (dgvData.Columns.Contains("TenantName")) dgvData.Columns["TenantName"].Visible = false;
            if (dgvData.Columns.Contains("IsEmpty")) dgvData.Columns["IsEmpty"].Visible = false;
            
            if (dgvData.Columns.Contains("MonthlyRent")) dgvData.Columns["MonthlyRent"].HeaderText = "Kira (₺)";
            if (dgvData.Columns.Contains("ContractStartDate"))
            {
                dgvData.Columns["ContractStartDate"].HeaderText = "Başlangıç";
                dgvData.Columns["ContractStartDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
            if (dgvData.Columns.Contains("ContractEndDate"))
            {
                dgvData.Columns["ContractEndDate"].HeaderText = "Bitiş";
                dgvData.Columns["ContractEndDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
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
            if (dgvData.Columns.Contains("ChargeId")) dgvData.Columns["ChargeId"].HeaderText = "Aidat ID";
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
