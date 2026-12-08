using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PuckMaster
{
    public partial class TrainingSessionForm : Form
    {
        // ═══════════════════════════════════════════════════════════
        //  Alanlar (Bileşik PK: Rink_ID, Training_Date, Start_Time)
        // ═══════════════════════════════════════════════════════════
        private int? _selectedRinkId = null;
        private DateTime? _selectedTrainingDate = null;
        private TimeSpan? _selectedStartTime = null;

        // ── UI Kontrolleri ───────────────────────────────────────
        private DataGridView dgvSessions;
        private ComboBox cmbTeam;
        private ComboBox cmbCoach;
        private ComboBox cmbRink;
        private TextBox txtTitle;
        private DateTimePicker dtpDate;
        private DateTimePicker dtpStartTime;
        private DateTimePicker dtpEndTime;
        private ComboBox cmbFocusArea;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private TextBox txtSearch;
        private Label lblStatus;

        public TrainingSessionForm()
        {
            InitializeComponent();
        }

        // ═══════════════════════════════════════════════════════════
        //  Designer – Tüm kontroller elle oluşturuluyor
        // ═══════════════════════════════════════════════════════════
        private System.ComponentModel.IContainer components = null;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form ─────────────────────────────────────────────
            this.Text = "📋 Antrenman Planı Yönetimi";
            this.Size = new Size(1100, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            int y = 15;
            int labelW = 130;
            int inputW = 250;
            int leftMargin = 20;

            // ── Panel: Form Girişleri ────────────────────────────
            var pnlInput = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(420, 420),
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(10)
            };
            this.Controls.Add(pnlInput);

            // Başlık
            var lblHeader = new Label
            {
                Text = "🏒 Antrenman Bilgileri",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 255),
                Location = new Point(leftMargin, y),
                AutoSize = true
            };
            pnlInput.Controls.Add(lblHeader);
            y += 40;

            // Takım (ComboBox)
            pnlInput.Controls.Add(CreateLabel("Takım:", leftMargin, y));
            cmbTeam = CreateComboBox(leftMargin + labelW, y, inputW);
            pnlInput.Controls.Add(cmbTeam);
            y += 35;

            // Antrenör (ComboBox)
            pnlInput.Controls.Add(CreateLabel("Antrenör:", leftMargin, y));
            cmbCoach = CreateComboBox(leftMargin + labelW, y, inputW);
            pnlInput.Controls.Add(cmbCoach);
            y += 35;

            // Pist (ComboBox)
            pnlInput.Controls.Add(CreateLabel("Buz Pisti:", leftMargin, y));
            cmbRink = CreateComboBox(leftMargin + labelW, y, inputW);
            pnlInput.Controls.Add(cmbRink);
            y += 35;

            // Başlık (TextBox)
            pnlInput.Controls.Add(CreateLabel("Başlık:", leftMargin, y));
            txtTitle = CreateTextBox(leftMargin + labelW, y, inputW);
            pnlInput.Controls.Add(txtTitle);
            y += 35;

            // Tarih
            pnlInput.Controls.Add(CreateLabel("Tarih:", leftMargin, y));
            dtpDate = new DateTimePicker
            {
                Location = new Point(leftMargin + labelW, y),
                Width = inputW,
                Format = DateTimePickerFormat.Short,
                CalendarForeColor = Color.Black
            };
            pnlInput.Controls.Add(dtpDate);
            y += 35;

            // Başlangıç Saati
            pnlInput.Controls.Add(CreateLabel("Başlangıç:", leftMargin, y));
            dtpStartTime = new DateTimePicker
            {
                Location = new Point(leftMargin + labelW, y),
                Width = inputW,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(9)
            };
            pnlInput.Controls.Add(dtpStartTime);
            y += 35;

            // Bitiş Saati
            pnlInput.Controls.Add(CreateLabel("Bitiş:", leftMargin, y));
            dtpEndTime = new DateTimePicker
            {
                Location = new Point(leftMargin + labelW, y),
                Width = inputW,
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true,
                Value = DateTime.Today.AddHours(10).AddMinutes(30)
            };
            pnlInput.Controls.Add(dtpEndTime);
            y += 35;

            // Odak Alanı (ComboBox)
            pnlInput.Controls.Add(CreateLabel("Odak Alanı:", leftMargin, y));
            cmbFocusArea = CreateComboBox(leftMargin + labelW, y, inputW);
            cmbFocusArea.Items.AddRange(new object[]
            {
                "Skating", "Shooting", "Power Play", "Penalty Kill", "Scrimmage", "Goalkeeping", "Conditioning"
            });
            cmbFocusArea.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbFocusArea);
            y += 45;

            // ── Butonlar ─────────────────────────────────────────
            int btnY = y;
            int btnW = 90;

            btnAdd = CreateActionButton("➕ Ekle", leftMargin, btnY, btnW, Color.FromArgb(0, 180, 100));
            btnAdd.Click += BtnAdd_Click;
            pnlInput.Controls.Add(btnAdd);

            btnUpdate = CreateActionButton("✏️ Güncelle", leftMargin + btnW + 5, btnY, btnW + 10, Color.FromArgb(0, 140, 220));
            btnUpdate.Click += BtnUpdate_Click;
            pnlInput.Controls.Add(btnUpdate);

            btnDelete = CreateActionButton("🗑️ Sil", leftMargin + 2 * btnW + 15, btnY, btnW, Color.FromArgb(220, 50, 50));
            btnDelete.Click += BtnDelete_Click;
            pnlInput.Controls.Add(btnDelete);

            btnClear = CreateActionButton("🧹 Temizle", leftMargin + 3 * btnW + 20, btnY, btnW + 10, Color.FromArgb(100, 100, 130));
            btnClear.Click += (s, e) => ClearForm();
            pnlInput.Controls.Add(btnClear);

            // ── Sağ Panel: DataGridView ──────────────────────────
            var pnlGrid = new Panel
            {
                Location = new Point(440, 10),
                Size = new Size(640, 680),
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(10)
            };
            this.Controls.Add(pnlGrid);

            // Arama kutusu
            var lblSearch = new Label
            {
                Text = "🔍 Ara:",
                Location = new Point(10, 12),
                AutoSize = true,
                ForeColor = Color.White
            };
            pnlGrid.Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(70, 10),
                Width = 250,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => LoadSessions(txtSearch.Text.Trim());
            pnlGrid.Controls.Add(txtSearch);

            // DataGridView
            dgvSessions = new DataGridView
            {
                Location = new Point(10, 45),
                Size = new Size(615, 620),
                BackgroundColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(50, 50, 70),
                BorderStyle = BorderStyle.None,
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(35, 35, 60),
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(50, 50, 80)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(25, 25, 45),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(0, 120, 200),
                    SelectionForeColor = Color.White
                },
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false
            };
            dgvSessions.CellClick += DgvSessions_CellClick;
            pnlGrid.Controls.Add(dgvSessions);

            // ── Status Bar ───────────────────────────────────────
            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = Color.FromArgb(30, 30, 50),
                ForeColor = Color.FromArgb(0, 200, 255),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Text = "Hazır."
            };
            this.Controls.Add(lblStatus);

            // ── Resize handler ───────────────────────────────────
            this.Resize += (s, e) =>
            {
                pnlGrid.Width = this.ClientSize.Width - 450;
                pnlGrid.Height = this.ClientSize.Height - 50;
                dgvSessions.Width = pnlGrid.Width - 25;
                dgvSessions.Height = pnlGrid.Height - 55;
            };

            this.ResumeLayout(false);
        }

        // ═══════════════════════════════════════════════════════════
        //  UI Factory Helpers
        // ═══════════════════════════════════════════════════════════
        private Label CreateLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y + 2),
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 180, 200)
            };
        }

        private TextBox CreateTextBox(int x, int y, int w)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = w,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private ComboBox CreateComboBox(int x, int y, int w)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private Button CreateActionButton(string text, int x, int y, int w, Color bgColor)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = bgColor,
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ═══════════════════════════════════════════════════════════
        //  Form Load → ComboBox'ları ve DataGridView'i doldur
        // ═══════════════════════════════════════════════════════════
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadComboBoxes();
            LoadSessions();
        }

        // ═══════════════════════════════════════════════════════════
        //  ComboBox'ları DB'den dinamik doldurma (LINQ)
        // ═══════════════════════════════════════════════════════════
        private void LoadComboBoxes()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    // ── Takımlar ─────────────────────────────────
                    var teams = db.Team
                        .OrderBy(t => t.Team_Name)
                        .Select(t => new ComboItem
                        {
                            Id = t.Team_ID,
                            DisplayText = t.Team_Name + " (" + t.Age_Group + ")"
                        })
                        .ToList();

                    cmbTeam.DataSource = teams;
                    cmbTeam.DisplayMember = "DisplayText";
                    cmbTeam.ValueMember = "Id";

                    // ── Antrenörler (Coach → Person join) ────────
                    var coaches = db.Coach
                        .Include(c => c.Person)
                        .OrderBy(c => c.Person.Full_Name)
                        .Select(c => new ComboItem
                        {
                            Id = c.Person_ID,
                            DisplayText = c.Person.Full_Name + " [" + c.Coaching_Level + "]"
                        })
                        .ToList();

                    cmbCoach.DataSource = coaches;
                    cmbCoach.DisplayMember = "DisplayText";
                    cmbCoach.ValueMember = "Id";

                    // ── Buz Pistleri ─────────────────────────────
                    var rinks = db.Ice_Rink
                        .OrderBy(r => r.Arena_Name)
                        .Select(r => new ComboItem
                        {
                            Id = r.Rink_ID,
                            DisplayText = r.Arena_Name + " (" + r.Size_of_Rink + ")"
                        })
                        .ToList();

                    cmbRink.DataSource = rinks;
                    cmbRink.DisplayMember = "DisplayText";
                    cmbRink.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox verileri yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  DataGridView'e antrenman listesini yükle (LINQ)
        // ═══════════════════════════════════════════════════════════
        private void LoadSessions(string searchTerm = "")
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.Training_Session
                        .Include(ts => ts.Team)
                        .Include(ts => ts.Coach)
                        .Include(ts => ts.Coach.Person)
                        .Include(ts => ts.Ice_Rink)
                        .AsQueryable();

                    // Arama filtresi
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        string term = searchTerm.ToLower();
                        query = query.Where(ts =>
                            ts.Training_Title.ToLower().Contains(term) ||
                            ts.Team.Team_Name.ToLower().Contains(term) ||
                            ts.Coach.Person.Full_Name.ToLower().Contains(term) ||
                            ts.Ice_Rink.Arena_Name.ToLower().Contains(term) ||
                            ts.Training_Type.ToLower().Contains(term));
                    }

                    var sessions = query
                        .OrderByDescending(ts => ts.Training_Date)
                        .ThenBy(ts => ts.Start_Time)
                        .Select(ts => new
                        {
                            ts.Rink_ID,
                            Takım       = ts.Team.Team_Name,
                            Antrenör    = ts.Coach.Person.Full_Name,
                            Pist        = ts.Ice_Rink.Arena_Name,
                            Başlık      = ts.Training_Title,
                            Tarih       = ts.Training_Date,
                            Başlangıç   = ts.Start_Time,
                            Bitiş       = ts.End_Time,
                            OdakAlanı   = ts.Training_Type
                        })
                        .ToList();

                    dgvSessions.DataSource = sessions;

                    // Bileşik anahtarın gizli Rink_ID sütununu gizle
                    if (dgvSessions.Columns.Contains("Rink_ID"))
                        dgvSessions.Columns["Rink_ID"].Visible = false;

                    lblStatus.Text = $"Toplam {sessions.Count} antrenman kaydı listelendi.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  DataGridView satır tıklama → Formu doldur
        // ═══════════════════════════════════════════════════════════
        private void DgvSessions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvSessions.Rows[e.RowIndex];
            _selectedRinkId = Convert.ToInt32(row.Cells["Rink_ID"].Value);
            _selectedTrainingDate = Convert.ToDateTime(row.Cells["Tarih"].Value).Date;
            _selectedStartTime = (TimeSpan)row.Cells["Başlangıç"].Value;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var session = db.Training_Session.Find(
                        _selectedRinkId.Value,
                        _selectedTrainingDate.Value,
                        _selectedStartTime.Value);
                    if (session == null) return;

                    cmbTeam.SelectedValue  = session.Team_ID;
                    cmbCoach.SelectedValue = session.Coach_ID;
                    cmbRink.SelectedValue  = session.Rink_ID;
                    txtTitle.Text          = session.Training_Title;
                    dtpDate.Value          = session.Training_Date;
                    dtpStartTime.Value     = DateTime.Today.Add(session.Start_Time);
                    dtpEndTime.Value       = DateTime.Today.Add(session.End_Time);

                    if (!cmbFocusArea.Items.Contains(session.Training_Type))
                        cmbFocusArea.Items.Add(session.Training_Type);
                    cmbFocusArea.SelectedItem = session.Training_Type;

                    lblStatus.Text = $"Seçili kayıt: {session.Training_Date:dd.MM.yyyy} {session.Start_Time:hh\\:mm} düzenleme modunda.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  Validasyon
        // ═══════════════════════════════════════════════════════════
        private bool ValidateForm()
        {
            if (cmbTeam.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir takım seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbCoach.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir antrenör seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbRink.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir buz pisti seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Lütfen bir başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            var start = new TimeSpan(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0);
            var end = new TimeSpan(dtpEndTime.Value.Hour, dtpEndTime.Value.Minute, 0);
            if (end <= start)
            {
                MessageBox.Show("Bitiş saati, başlangıç saatinden sonra olmalıdır.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbFocusArea.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir odak alanı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // ═══════════════════════════════════════════════════════════
        //  Proposal İş Kuralları Kontrolü (Çakışma + Sağlık İzni)
        // ═══════════════════════════════════════════════════════════
        private bool CheckBusinessRules(
            PuckMasterDBEntities1 db,
            int? excludeRinkId,
            DateTime? excludeDate,
            TimeSpan? excludeStart)
        {
            int rinkId = (int)cmbRink.SelectedValue;
            int teamId = (int)cmbTeam.SelectedValue;
            DateTime sessionDate = dtpDate.Value.Date;
            var startTime = new TimeSpan(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0);
            var endTime = new TimeSpan(dtpEndTime.Value.Hour, dtpEndTime.Value.Minute, 0);
            string focusArea = cmbFocusArea.SelectedItem.ToString();

            // 1) Unique Time/Space Constraint: Aynı pistte çakışan antrenman kontrolü
            bool hasExclusion = excludeRinkId.HasValue && excludeDate.HasValue && excludeStart.HasValue;
            int exRink = excludeRinkId ?? 0;
            DateTime exDate = excludeDate ?? DateTime.MinValue;
            TimeSpan exStart = excludeStart ?? TimeSpan.Zero;

            bool hasOverlap = db.Training_Session.Any(ts =>
                ts.Rink_ID == rinkId &&
                ts.Training_Date == sessionDate &&
                (!hasExclusion || !(ts.Rink_ID == exRink && ts.Training_Date == exDate && ts.Start_Time == exStart)) &&
                startTime < ts.End_Time &&
                endTime > ts.Start_Time);

            if (hasOverlap)
            {
                MessageBox.Show(
                    "Seçilen buz pistinde bu tarih ve saat aralığında zaten başka bir antrenman planlanmış!",
                    "Zaman / Mekan Çakışması",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            // 2) Medical Clearance Constraint: Yüksek yoğunluklu antrenmanlarda sağlık izni uyarısı
            if (focusArea == "Power Play" || focusArea == "Scrimmage")
            {
                var unclearedPlayers = db.Player
                    .Include(p => p.Person)
                    .Where(p => p.Team_ID == teamId && !p.Medical_Clearance)
                    .Select(p => p.Person.Full_Name)
                    .ToList();

                if (unclearedPlayers.Any())
                {
                    var answer = MessageBox.Show(
                        $"Uyarı: Bu takımda sağlık izni (Medical Clearance) olmayan sporcu(lar) var:\n" +
                        $"• {string.Join("\n• ", unclearedPlayers)}\n\n" +
                        "Yüksek yoğunluklu antrenmana yine de devam edilsin mi?",
                        "Sağlık İzni Uyarısı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (answer != DialogResult.Yes)
                        return false;
                }
            }

            return true;
        }

        // ═══════════════════════════════════════════════════════════
        //  CRUD → EKLE (INSERT)
        // ═══════════════════════════════════════════════════════════
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    if (!CheckBusinessRules(db, null, null, null)) return;

                    var session = new Training_Session
                    {
                        Team_ID        = (int)cmbTeam.SelectedValue,
                        Coach_ID       = (int)cmbCoach.SelectedValue,
                        Rink_ID        = (int)cmbRink.SelectedValue,
                        Training_Title = txtTitle.Text.Trim(),
                        Training_Date  = dtpDate.Value.Date,
                        Start_Time     = new TimeSpan(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0),
                        End_Time       = new TimeSpan(dtpEndTime.Value.Hour, dtpEndTime.Value.Minute, 0),
                        Training_Type  = cmbFocusArea.SelectedItem.ToString(),
                        Last_Modified  = DateTime.Now
                    };

                    db.Training_Session.Add(session);
                    db.SaveChanges();

                    MessageBox.Show("Antrenman başarıyla eklendi! ✅",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    LoadSessions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatası:\n" + GetInnerMessage(ex),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  CRUD → GÜNCELLE (UPDATE)
        // ═══════════════════════════════════════════════════════════
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (!_selectedRinkId.HasValue || !_selectedTrainingDate.HasValue || !_selectedStartTime.HasValue)
            {
                MessageBox.Show("Lütfen güncellenecek bir kayıt seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateForm()) return;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var session = db.Training_Session.Find(
                        _selectedRinkId.Value,
                        _selectedTrainingDate.Value,
                        _selectedStartTime.Value);
                    if (session == null)
                    {
                        MessageBox.Show("Kayıt bulunamadı!", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!CheckBusinessRules(db, _selectedRinkId, _selectedTrainingDate, _selectedStartTime))
                        return;

                    int newRinkId = (int)cmbRink.SelectedValue;
                    DateTime newDate = dtpDate.Value.Date;
                    var newStart = new TimeSpan(dtpStartTime.Value.Hour, dtpStartTime.Value.Minute, 0);
                    var newEnd = new TimeSpan(dtpEndTime.Value.Hour, dtpEndTime.Value.Minute, 0);

                    bool keyChanged = newRinkId != _selectedRinkId.Value
                                   || newDate != _selectedTrainingDate.Value
                                   || newStart != _selectedStartTime.Value;

                    if (keyChanged)
                    {
                        // Bileşik PK alanları değiştiyse EF6'da silip yeniden eklemek gerekir
                        db.Training_Session.Remove(session);
                        db.Training_Session.Add(new Training_Session
                        {
                            Rink_ID        = newRinkId,
                            Training_Date  = newDate,
                            Start_Time     = newStart,
                            Training_Title = txtTitle.Text.Trim(),
                            End_Time       = newEnd,
                            Training_Type  = cmbFocusArea.SelectedItem.ToString(),
                            Team_ID        = (int)cmbTeam.SelectedValue,
                            Coach_ID       = (int)cmbCoach.SelectedValue,
                            Last_Modified  = DateTime.Now
                        });
                    }
                    else
                    {
                        session.Team_ID        = (int)cmbTeam.SelectedValue;
                        session.Coach_ID       = (int)cmbCoach.SelectedValue;
                        session.Training_Title = txtTitle.Text.Trim();
                        session.End_Time       = newEnd;
                        session.Training_Type  = cmbFocusArea.SelectedItem.ToString();
                        // Last_Modified trigger tarafından otomatik güncellenir
                    }

                    db.SaveChanges();

                    MessageBox.Show("Antrenman başarıyla güncellendi! ✏️",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    LoadSessions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası:\n" + GetInnerMessage(ex),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  CRUD → SİL (DELETE with confirmation)
        // ═══════════════════════════════════════════════════════════
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!_selectedRinkId.HasValue || !_selectedTrainingDate.HasValue || !_selectedStartTime.HasValue)
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                "Bu antrenman kaydını silmek istediğinize emin misiniz?\n\n" +
                "⚠️ Bu işlem geri alınamaz!",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes) return;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var session = db.Training_Session.Find(
                        _selectedRinkId.Value,
                        _selectedTrainingDate.Value,
                        _selectedStartTime.Value);
                    if (session == null)
                    {
                        MessageBox.Show("Kayıt bulunamadı!", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    db.Training_Session.Remove(session);
                    db.SaveChanges();

                    MessageBox.Show("Antrenman kaydı silindi. 🗑️",
                        "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearForm();
                    LoadSessions();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatası:\n" + GetInnerMessage(ex),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  Formu temizle
        // ═══════════════════════════════════════════════════════════
        private void ClearForm()
        {
            _selectedRinkId = null;
            _selectedTrainingDate = null;
            _selectedStartTime = null;
            txtTitle.Clear();
            dtpDate.Value = DateTime.Today;
            dtpStartTime.Value = DateTime.Today.AddHours(9);
            dtpEndTime.Value = DateTime.Today.AddHours(10).AddMinutes(30);
            cmbFocusArea.SelectedIndex = 0;

            if (cmbTeam.Items.Count > 0) cmbTeam.SelectedIndex = 0;
            if (cmbCoach.Items.Count > 0) cmbCoach.SelectedIndex = 0;
            if (cmbRink.Items.Count > 0) cmbRink.SelectedIndex = 0;

            lblStatus.Text = "Form temizlendi. Yeni kayıt ekleyebilirsiniz.";
        }

        // ═══════════════════════════════════════════════════════════
        //  Inner exception mesajını çöz
        // ═══════════════════════════════════════════════════════════
        private string GetInnerMessage(Exception ex)
        {
            var inner = ex;
            while (inner.InnerException != null)
                inner = inner.InnerException;
            return inner.Message;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
    }

    // ═══════════════════════════════════════════════════════════════
    //  ComboBox veri modeli (ID + Görüntüleme metni)
    // ═══════════════════════════════════════════════════════════════
    public class ComboItem
    {
        public int Id { get; set; }
        public string DisplayText { get; set; }

        public override string ToString() => DisplayText;
    }
}

