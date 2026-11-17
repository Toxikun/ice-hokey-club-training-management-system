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
        //  Alanlar
        // ═══════════════════════════════════════════════════════════
        private int? _selectedSessionId = null;  // Düzenleme modundaki kayıt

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
                "Skating", "Shooting", "Power Play", "Penalty Kill", "Scrimmage"
            });
            cmbFocusArea.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbFocusArea);
            y += 45;

            // ── Butonlar ─────────────────────────────────────────
            int btnY = y;
            int btnW = 90;
            int btnH = 36;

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
                using (var db = new PuckMasterDBEntities())
                {
                    // ── Takımlar ─────────────────────────────────
                    var teams = db.Teams
                        .OrderBy(t => t.TeamName)
                        .Select(t => new ComboItem
                        {
                            Id = t.Id,
                            DisplayText = t.TeamName + " (" + t.AgeCategory + ")"
                        })
                        .ToList();

                    cmbTeam.DataSource = teams;
                    cmbTeam.DisplayMember = "DisplayText";
                    cmbTeam.ValueMember = "Id";

                    // ── Antrenörler (Coach → Person join) ────────
                    var coaches = db.Coaches
                        .Include(c => c.Person)
                        .OrderBy(c => c.Person.FullName)
                        .Select(c => new ComboItem
                        {
                            Id = c.Id,
                            DisplayText = c.Person.FullName + " [" + c.CertificationLevel + "]"
                        })
                        .ToList();

                    cmbCoach.DataSource = coaches;
                    cmbCoach.DisplayMember = "DisplayText";
                    cmbCoach.ValueMember = "Id";

                    // ── Buz Pistleri ─────────────────────────────
                    var rinks = db.IceRinks
                        .OrderBy(r => r.FacilityName)
                        .Select(r => new ComboItem
                        {
                            Id = r.Id,
                            DisplayText = r.FacilityName + " [" + r.RinkCode + "]"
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
                using (var db = new PuckMasterDBEntities())
                {
                    var query = db.TrainingSessions
                        .Include(ts => ts.Team)
                        .Include(ts => ts.Coach)
                        .Include(ts => ts.Coach.Person)
                        .Include(ts => ts.IceRink)
                        .AsQueryable();

                    // Arama filtresi
                    if (!string.IsNullOrWhiteSpace(searchTerm))
                    {
                        string term = searchTerm.ToLower();
                        query = query.Where(ts =>
                            ts.SessionTitle.ToLower().Contains(term) ||
                            ts.Team.TeamName.ToLower().Contains(term) ||
                            ts.Coach.Person.FullName.ToLower().Contains(term) ||
                            ts.IceRink.FacilityName.ToLower().Contains(term) ||
                            ts.FocusArea.ToLower().Contains(term));
                    }

                    var sessions = query
                        .OrderByDescending(ts => ts.SessionDate)
                        .ThenBy(ts => ts.StartTime)
                        .Select(ts => new
                        {
                            ts.Id,
                            Takım       = ts.Team.TeamName,
                            Antrenör    = ts.Coach.Person.FullName,
                            Pist        = ts.IceRink.FacilityName,
                            Başlık      = ts.SessionTitle,
                            Tarih       = ts.SessionDate,
                            Başlangıç   = ts.StartTime,
                            Bitiş       = ts.EndTime,
                            OdakAlanı   = ts.FocusArea
                        })
                        .ToList();

                    dgvSessions.DataSource = sessions;

                    // Id sütununu gizle
                    if (dgvSessions.Columns.Contains("Id"))
                        dgvSessions.Columns["Id"].Visible = false;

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
            _selectedSessionId = Convert.ToInt32(row.Cells["Id"].Value);

            try
            {
                using (var db = new PuckMasterDBEntities())
                {
                    var session = db.TrainingSessions.Find(_selectedSessionId);
                    if (session == null) return;

                    cmbTeam.SelectedValue  = session.TeamId;
                    cmbCoach.SelectedValue = session.CoachId;
                    cmbRink.SelectedValue  = session.RinkId;
                    txtTitle.Text          = session.SessionTitle;
                    dtpDate.Value          = session.SessionDate;
                    dtpStartTime.Value     = DateTime.Today.Add(session.StartTime);
                    dtpEndTime.Value       = DateTime.Today.Add(session.EndTime);
                    cmbFocusArea.SelectedItem = session.FocusArea;

                    lblStatus.Text = $"Kayıt #{_selectedSessionId} düzenleme modunda.";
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
            if (dtpEndTime.Value <= dtpStartTime.Value)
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
        private bool CheckBusinessRules(PuckMasterDBEntities db, int? excludeSessionId)
        {
            int rinkId = (int)cmbRink.SelectedValue;
            int teamId = (int)cmbTeam.SelectedValue;
            DateTime sessionDate = dtpDate.Value.Date;
            TimeSpan startTime = dtpStartTime.Value.TimeOfDay;
            TimeSpan endTime = dtpEndTime.Value.TimeOfDay;
            string focusArea = cmbFocusArea.SelectedItem.ToString();

            // 1) Unique Time/Space Constraint: Aynı pistte çakışan antrenman kontrolü
            bool hasOverlap = db.TrainingSessions.Any(ts =>
                ts.RinkId == rinkId &&
                ts.SessionDate == sessionDate &&
                (!excludeSessionId.HasValue || ts.Id != excludeSessionId.Value) &&
                startTime < ts.EndTime &&
                endTime > ts.StartTime);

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
                var unclearedPlayers = db.Players
                    .Include(p => p.Person)
                    .Where(p => p.TeamId == teamId && !p.MedicalClearance)
                    .Select(p => p.Person.FullName)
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
                using (var db = new PuckMasterDBEntities())
                {
                    if (!CheckBusinessRules(db, null)) return;

                    var session = new TrainingSession
                    {
                        TeamId       = (int)cmbTeam.SelectedValue,
                        CoachId      = (int)cmbCoach.SelectedValue,
                        RinkId       = (int)cmbRink.SelectedValue,
                        SessionTitle = txtTitle.Text.Trim(),
                        SessionDate  = dtpDate.Value.Date,
                        StartTime    = dtpStartTime.Value.TimeOfDay,
                        EndTime      = dtpEndTime.Value.TimeOfDay,
                        FocusArea    = cmbFocusArea.SelectedItem.ToString(),
                        LastModifiedDate = DateTime.Now
                    };

                    db.TrainingSessions.Add(session);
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
            if (_selectedSessionId == null)
            {
                MessageBox.Show("Lütfen güncellenecek bir kayıt seçin.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!ValidateForm()) return;

            try
            {
                using (var db = new PuckMasterDBEntities())
                {
                    var session = db.TrainingSessions.Find(_selectedSessionId.Value);
                    if (session == null)
                    {
                        MessageBox.Show("Kayıt bulunamadı!", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!CheckBusinessRules(db, _selectedSessionId.Value)) return;

                    session.TeamId       = (int)cmbTeam.SelectedValue;
                    session.CoachId      = (int)cmbCoach.SelectedValue;
                    session.RinkId       = (int)cmbRink.SelectedValue;
                    session.SessionTitle = txtTitle.Text.Trim();
                    session.SessionDate  = dtpDate.Value.Date;
                    session.StartTime    = dtpStartTime.Value.TimeOfDay;
                    session.EndTime      = dtpEndTime.Value.TimeOfDay;
                    session.FocusArea    = cmbFocusArea.SelectedItem.ToString();
                    // LastModifiedDate trigger tarafından otomatik güncellenir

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
            if (_selectedSessionId == null)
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
                using (var db = new PuckMasterDBEntities())
                {
                    var session = db.TrainingSessions.Find(_selectedSessionId.Value);
                    if (session == null)
                    {
                        MessageBox.Show("Kayıt bulunamadı!", "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!CheckBusinessRules(db, _selectedSessionId.Value)) return;

                    db.TrainingSessions.Remove(session);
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
            _selectedSessionId = null;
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

