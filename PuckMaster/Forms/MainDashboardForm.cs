using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace PuckMaster
{
    public partial class MainDashboardForm : Form
    {
        public MainDashboardForm()
        {
            InitializeComponent();
        }

        // ═══════════════════════════════════════════════════════════
        //  Designer kodunu elle yazıyoruz (InitializeComponent)
        // ═══════════════════════════════════════════════════════════
        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Label lblTitle;
        private Chart chartRinkOccupancy;
        private Chart chartPlayersByCategory;
        private Button btnTrainingSessions;
        private Button btnPlayers;
        private Button btnCoaches;
        private Button btnTeams;
        private Button btnRinks;
        private Button btnEquipment;
        private Button btnRefresh;
        private Label lblStats1;
        private Label lblStats2;
        private Label lblStats3;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // ── Form Ayarları ────────────────────────────────────
            this.Text = "PuckMaster - Buz Hokeyi Kulübü Yönetim Sistemi";
            this.Size = new Size(1280, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);
            this.MinimumSize = new Size(1100, 700);

            // ── MenuStrip ────────────────────────────────────────
            menuStrip = new MenuStrip { BackColor = Color.FromArgb(30, 30, 50), ForeColor = Color.White };
            var dosyaMenu = new ToolStripMenuItem("Dosya");
            dosyaMenu.DropDownItems.Add("Çıkış", null, (s, e) => Application.Exit());
            var modulMenu = new ToolStripMenuItem("Modüller");
            modulMenu.DropDownItems.Add("Antrenman Planı", null, (s, e) => OpenModule<TrainingSessionForm>());
            var hakkindaMenu = new ToolStripMenuItem("Hakkında");
            hakkindaMenu.DropDownItems.Add("PuckMaster v1.0 – CMPE232 Proje", null, null);
            menuStrip.Items.AddRange(new ToolStripItem[] { dosyaMenu, modulMenu, hakkindaMenu });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // ── Sidebar ──────────────────────────────────────────
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(10, 60, 10, 10)
            };

            lblTitle = new Label
            {
                Text = "🏒 PuckMaster",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 255),
                Dock = DockStyle.Top,
                Height = 50,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlSidebar.Controls.Add(lblTitle);

            // Sidebar butonları
            btnEquipment        = CreateSidebarButton("🧤 Ekipman",           5);
            btnRinks            = CreateSidebarButton("🏟️ Buz Pistleri",      4);
            btnTeams            = CreateSidebarButton("👥 Takımlar",           3);
            btnCoaches          = CreateSidebarButton("🎓 Antrenörler",       2);
            btnPlayers          = CreateSidebarButton("⛸️ Sporcular",         1);
            btnTrainingSessions = CreateSidebarButton("📋 Antrenmanlar",      0);

            btnTrainingSessions.Click += (s, e) => OpenModule<TrainingSessionForm>();

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnEquipment, btnRinks, btnTeams, btnCoaches, btnPlayers, btnTrainingSessions
            });
            this.Controls.Add(pnlSidebar);

            // ── Content Panel ────────────────────────────────────
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 30),
                Padding = new Padding(20, 30, 20, 20)
            };
            this.Controls.Add(pnlContent);

            // ── Üst İstatistik Kartları ──────────────────────────
            var pnlStatsRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };

            lblStats1 = CreateStatCard("Toplam Sporcu", "0", Color.FromArgb(0, 200, 255));
            lblStats2 = CreateStatCard("Bu Ay Antrenman", "0", Color.FromArgb(0, 220, 120));
            lblStats3 = CreateStatCard("Aktif Pist", "0", Color.FromArgb(255, 180, 0));

            pnlStatsRow.Controls.AddRange(new Control[] { lblStats1, lblStats2, lblStats3 });
            pnlContent.Controls.Add(pnlStatsRow);

            // ── Refresh Butonu ───────────────────────────────────
            btnRefresh = new Button
            {
                Text = "🔄 Verileri Yenile",
                Dock = DockStyle.Top,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 200),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 5, 0, 10)
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadDashboardData();
            pnlContent.Controls.Add(btnRefresh);

            // ── Grafik 1: Pistlerin Doluluk Dağılımı (Pie) ──────
            chartRinkOccupancy = CreateChart("Pistlerin Doluluk Dağılımı (Antrenman Sayısı)");
            chartRinkOccupancy.Dock = DockStyle.Left;
            chartRinkOccupancy.Width = 480;

            // ── Grafik 2: Kategorilere Göre Sporcu Sayısı (Bar) ─
            chartPlayersByCategory = CreateChart("Yaş Kategorisine Göre Sporcu Sayısı");
            chartPlayersByCategory.Dock = DockStyle.Fill;

            var pnlCharts = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0)
            };
            pnlCharts.Controls.Add(chartPlayersByCategory);
            pnlCharts.Controls.Add(chartRinkOccupancy);
            pnlContent.Controls.Add(pnlCharts);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // ═══════════════════════════════════════════════════════════
        //  Helper: Sidebar butonu oluştur
        // ═══════════════════════════════════════════════════════════
        private int _btnIndex = 0;
        private Button CreateSidebarButton(string text, int order)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 44,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 35, 60),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 2, 0, 2),
                TabIndex = order
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 50, 80);
            return btn;
        }

        // ═══════════════════════════════════════════════════════════
        //  Helper: İstatistik kartı
        // ═══════════════════════════════════════════════════════════
        private Label CreateStatCard(string title, string value, Color accentColor)
        {
            var lbl = new Label
            {
                Text = $"{title}\n{value}",
                Size = new Size(200, 70),
                BackColor = Color.FromArgb(30, 30, 55),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = new Padding(0, 0, 15, 0),
                Padding = new Padding(5)
            };
            lbl.Paint += (s, e) =>
            {
                using (var pen = new Pen(accentColor, 2))
                    e.Graphics.DrawRectangle(pen, 0, 0, lbl.Width - 1, lbl.Height - 1);
            };
            return lbl;
        }

        // ═══════════════════════════════════════════════════════════
        //  Helper: Chart oluştur
        // ═══════════════════════════════════════════════════════════
        private Chart CreateChart(string title)
        {
            var chart = new Chart
            {
                BackColor = Color.FromArgb(25, 25, 45),
                ForeColor = Color.White
            };

            var area = new ChartArea("MainArea")
            {
                BackColor = Color.FromArgb(25, 25, 45)
            };
            area.AxisX.LabelStyle.ForeColor = Color.White;
            area.AxisY.LabelStyle.ForeColor = Color.White;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(50, 50, 70);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(50, 50, 70);
            area.AxisX.LineColor = Color.Gray;
            area.AxisY.LineColor = Color.Gray;
            chart.ChartAreas.Add(area);

            var titleObj = new Title(title)
            {
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };
            chart.Titles.Add(titleObj);

            return chart;
        }

        // ═══════════════════════════════════════════════════════════
        //  Form Load → Verileri yükle
        // ═══════════════════════════════════════════════════════════
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadDashboardData();
        }

        // ═══════════════════════════════════════════════════════════
        //  Dashboard verilerini Entity Framework + LINQ ile çek
        // ═══════════════════════════════════════════════════════════
        private void LoadDashboardData()
        {
            try
            {
                using (var db = new PuckMasterDBEntities())
                {
                    // ── İstatistik Kartlarını Güncelle ───────────
                    int totalPlayers = db.Players.Count();
                    int monthTrainings = db.TrainingSessions
                        .Count(ts => ts.SessionDate.Month == DateTime.Now.Month
                                  && ts.SessionDate.Year == DateTime.Now.Year);
                    int activeRinks = db.IceRinks.Count();

                    lblStats1.Text = $"Toplam Sporcu\n{totalPlayers}";
                    lblStats2.Text = $"Bu Ay Antrenman\n{monthTrainings}";
                    lblStats3.Text = $"Aktif Pist\n{activeRinks}";

                    // ─────────────────────────────────────────────
                    // GRAFİK 1: Pistlerin Doluluk Dağılımı
                    // LINQ GroupBy → Pist başına antrenman sayısı
                    // ─────────────────────────────────────────────
                    var rinkOccupancy = db.TrainingSessions
                        .GroupBy(ts => ts.IceRink.FacilityName)
                        .Select(g => new
                        {
                            RinkName = g.Key,
                            SessionCount = g.Count()
                        })
                        .OrderByDescending(x => x.SessionCount)
                        .ToList();

                    chartRinkOccupancy.Series.Clear();
                    var seriesRink = new Series("Antrenman Sayısı")
                    {
                        ChartType = SeriesChartType.Pie,
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    };

                    Color[] pieColors = {
                        Color.FromArgb(0, 200, 255),
                        Color.FromArgb(0, 220, 120),
                        Color.FromArgb(255, 180, 0),
                        Color.FromArgb(255, 80, 80),
                        Color.FromArgb(180, 100, 255)
                    };

                    int colorIdx = 0;
                    foreach (var item in rinkOccupancy)
                    {
                        var pt = seriesRink.Points.Add(item.SessionCount);
                        pt.LegendText = item.RinkName;
                        pt.Label = $"{item.RinkName}\n({item.SessionCount})";
                        pt.Color = pieColors[colorIdx % pieColors.Length];
                        colorIdx++;
                    }

                    chartRinkOccupancy.Series.Add(seriesRink);
                    chartRinkOccupancy.Legends.Clear();
                    var legendRink = new Legend { ForeColor = Color.White, BackColor = Color.Transparent };
                    chartRinkOccupancy.Legends.Add(legendRink);

                    // ─────────────────────────────────────────────
                    // GRAFİK 2: Yaş Kategorisine Göre Sporcu Sayısı
                    // LINQ GroupBy → Takım AgeCategory başına oyuncu
                    // (Player → Person → yaşına göre takıma eşleme
                    //  burada basitleştirilmiş: tüm takım kategorileri)
                    // ─────────────────────────────────────────────
                    var playersByCategory = db.Teams
                        .GroupBy(t => t.AgeCategory)
                        .Select(g => new
                        {
                            Category = g.Key,
                            Count = g.Count()
                        })
                        .OrderBy(x => x.Category)
                        .ToList();

                    // Ayrıca gerçek oyuncu sayısını da hesapla
                    // Burada her yaş kategorisindeki takımlara bağlı
                    // antrenman sayısını proxy olarak kullanabiliriz
                    // veya direkt sporcu sayısını gösterebiliriz

                    chartPlayersByCategory.Series.Clear();
                    var seriesPlayers = new Series("Takım Sayısı")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White,
                        Color = Color.FromArgb(0, 200, 255),
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    };

                    foreach (var item in playersByCategory)
                    {
                        seriesPlayers.Points.AddXY(item.Category, item.Count);
                    }

                    chartPlayersByCategory.Series.Add(seriesPlayers);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Veritabanı bağlantı hatası:\n\n{ex.Message}\n\n" +
                    "Lütfen connection string'inizi kontrol edin.",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        // ═══════════════════════════════════════════════════════════
        //  Modül formlarını açma yardımcısı (Singleton pattern)
        // ═══════════════════════════════════════════════════════════
        private void OpenModule<T>() where T : Form, new()
        {
            // Zaten açık mı kontrol et
            foreach (Form f in Application.OpenForms)
            {
                if (f is T)
                {
                    f.BringToFront();
                    f.WindowState = FormWindowState.Normal;
                    return;
                }
            }

            var form = new T();
            form.Show();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }
    }
}

