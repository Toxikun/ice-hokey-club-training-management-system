using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class MainDashboardForm : Form
    {
        private readonly bool _openedFromAdmin;
        private bool _isInitializingFilters = false;

        public MainDashboardForm() : this(false)
        {
        }

        public MainDashboardForm(bool openedFromAdmin)
        {
            _openedFromAdmin = openedFromAdmin;
            InitializeComponent();
        }

        private System.ComponentModel.IContainer components = null;
        private MenuStrip menuStrip;
        private Panel pnlSidebar;
        private Panel pnlContent;
        private Panel pnlDashboardView;
        private Form _activeEmbeddedForm = null;
        private Label lblTitle;
        private Label lblUserInfo;
        private Chart chartRinkOccupancy;
        private Chart chartPlayersByCategory;
        private Chart chartMedicalStatus;
        private Button btnDashboard;
        private Button btnTrainingSessions;
        private Button btnPlayers;
        private Button btnCoaches;
        private Button btnTeams;
        private Button btnRinks;
        private Button btnEquipment;
        private Button btnPresetReports;
        private Button[] _navButtons;
        private Button btnManageAccount;
        private Button btnLogout;
        private Button btnRefresh;
        private Label lblStats1;
        private Label lblStats2;
        private Label lblStats3;
        private Label lblStats4;

        // Quick Roster Search & Division Filter controls
        private TextBox txtRosterSearch;
        private ComboBox cmbAgeGroupFilter;
        private ComboBox cmbDivisionFilter;
        private Label lblRosterCount;
        private DataGridView dgvRoster;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "PuckMaster - Ice Hockey Club Dashboard";
            this.Size = new Size(1280, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);
            this.MinimumSize = new Size(1024, 660);

            // MenuStrip
            menuStrip = new MenuStrip { BackColor = Color.FromArgb(30, 30, 50), ForeColor = Color.White };
            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());

            var modulesMenu = new ToolStripMenuItem("Modules");
            modulesMenu.DropDownItems.Add("Dashboard", null, (s, e) => ShowDashboardView());
            modulesMenu.DropDownItems.Add(new ToolStripSeparator());
            modulesMenu.DropDownItems.Add("Training Sessions", null, (s, e) => ShowEmbeddedForm(new TrainingSessionForm(), btnTrainingSessions));
            modulesMenu.DropDownItems.Add("Players & Medical Clearance", null, (s, e) => OpenPersonnelTab(1));
            modulesMenu.DropDownItems.Add("Coaches", null, (s, e) => OpenPersonnelTab(2));
            modulesMenu.DropDownItems.Add("Teams", null, (s, e) => OpenTeamsRinksTab(0));
            modulesMenu.DropDownItems.Add("Ice Rinks", null, (s, e) => OpenTeamsRinksTab(1));
            modulesMenu.DropDownItems.Add("Equipment Inventory", null, (s, e) => ShowEmbeddedForm(new ManageEquipmentForm(), btnEquipment));
            modulesMenu.DropDownItems.Add("Preset Reports", null, (s, e) => ShowEmbeddedForm(new PresetQueriesSqlForm(), btnPresetReports));

            var accountMenu = new ToolStripMenuItem("Account");
            accountMenu.DropDownItems.Add("Manage Account", null, (s, e) => OpenManageAccount());
            accountMenu.DropDownItems.Add("Logout", null, (s, e) => PerformLogout());

            var aboutMenu = new ToolStripMenuItem("About");
            aboutMenu.DropDownItems.Add("PuckMaster v2.0 - CMPE232 Term Project", null, (s, e) =>
                MessageBox.Show(
                    "PuckMaster v2.0\n" +
                    "Ice Hockey Club Training Management System\n\n" +
                    "Course: CMPE 232 - Database Management Systems (Group 8)\n" +
                    "Stack: C# .NET Framework 4.8 (WinForms), Entity Framework 6 (.edmx), MS SQL Server",
                    "About PuckMaster",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information));

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, modulesMenu, accountMenu, aboutMenu });
            this.MainMenuStrip = menuStrip;

            // Sidebar
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(10, 14, 10, 12)
            };

            lblTitle = new Label
            {
                Text = "PuckMaster",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 255),
                Dock = DockStyle.Top,
                Height = 44,
                TextAlign = ContentAlignment.MiddleCenter
            };

            string userLabelText = SessionManager.IsLoggedIn
                ? $"{SessionManager.CurrentFullName} ({SessionManager.CurrentRole})"
                : "Guest Session";

            lblUserInfo = new Label
            {
                Text = userLabelText,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 220, 150),
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Sidebar navigation buttons
            btnPresetReports    = CreateSidebarButton("Preset Reports",      7);
            btnEquipment        = CreateSidebarButton("Equipment Inventory", 6);
            btnRinks            = CreateSidebarButton("Ice Rinks",           5);
            btnTeams            = CreateSidebarButton("Teams",               4);
            btnCoaches          = CreateSidebarButton("Coaches",             3);
            btnPlayers          = CreateSidebarButton("Players",             2);
            btnTrainingSessions = CreateSidebarButton("Training Sessions",   1);
            btnDashboard        = CreateSidebarButton("Dashboard",           0);

            _navButtons = new[]
            {
                btnDashboard, btnTrainingSessions, btnPlayers, btnCoaches,
                btnTeams, btnRinks, btnEquipment, btnPresetReports
            };

            btnDashboard.Click        += (s, e) => ShowDashboardView();
            btnTrainingSessions.Click += (s, e) => ShowEmbeddedForm(new TrainingSessionForm(), btnTrainingSessions);
            btnPlayers.Click          += (s, e) => OpenPersonnelTab(1);
            btnCoaches.Click          += (s, e) => OpenPersonnelTab(2);
            btnTeams.Click            += (s, e) => OpenTeamsRinksTab(0);
            btnRinks.Click            += (s, e) => OpenTeamsRinksTab(1);
            btnEquipment.Click        += (s, e) => ShowEmbeddedForm(new ManageEquipmentForm(), btnEquipment);
            btnPresetReports.Click    += (s, e) => ShowEmbeddedForm(new PresetQueriesSqlForm(), btnPresetReports);

            // Bottom account actions
            btnLogout = CreateSidebarButton("Logout", 9);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.BackColor = Color.FromArgb(165, 45, 55);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 55, 65);
            btnLogout.Click += (s, e) => PerformLogout();

            btnManageAccount = CreateSidebarButton("Manage Account", 8);
            btnManageAccount.Dock = DockStyle.Bottom;
            btnManageAccount.BackColor = Color.FromArgb(45, 55, 90);
            btnManageAccount.Click += (s, e) => OpenManageAccount();

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnPresetReports, btnEquipment, btnRinks, btnTeams, btnCoaches, btnPlayers, btnTrainingSessions, btnDashboard,
                lblUserInfo, lblTitle, btnManageAccount, btnLogout
            });

            // Content Host Panel + Embedded Dashboard View
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 30),
                Padding = Padding.Empty
            };

            pnlDashboardView = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 30),
                Padding = new Padding(16, 12, 16, 14)
            };

            // Top Stat Cards (4 equal responsive columns)
            var pnlStatsRow = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 76,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 6)
            };
            for (int c = 0; c < 4; c++)
                pnlStatsRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblStats1 = CreateStatCard("Total Players", "0", Color.FromArgb(0, 200, 255), true);
            lblStats2 = CreateStatCard("Scheduled Sessions", "0", Color.FromArgb(0, 220, 120), true);
            lblStats3 = CreateStatCard("Active Ice Rinks", "0", Color.FromArgb(255, 180, 0), true);
            lblStats4 = CreateStatCard("Cleared Players", "0 / 0", Color.FromArgb(130, 230, 160), false);

            pnlStatsRow.Controls.Add(lblStats1, 0, 0);
            pnlStatsRow.Controls.Add(lblStats2, 1, 0);
            pnlStatsRow.Controls.Add(lblStats3, 2, 0);
            pnlStatsRow.Controls.Add(lblStats4, 3, 0);

            // Refresh Button
            btnRefresh = new Button
            {
                Text = "Refresh Data",
                Dock = DockStyle.Top,
                Height = 32,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 120, 200),
                ForeColor = Color.White,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 6, 0, 8)
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadDashboardData();

            // Main Dashboard Body: Top = 3 Charts (54%), Bottom = Quick Roster Search & Filter (46%)
            var tblMainArea = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1000, 560),
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };
            tblMainArea.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMainArea.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tblMainArea.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));

            // Row 0: 3 Charts
            chartRinkOccupancy = CreateChart("Rink Occupancy (Sessions)");
            chartRinkOccupancy.Dock = DockStyle.Fill;

            chartPlayersByCategory = CreateChart("Players by Age Group");
            chartPlayersByCategory.Dock = DockStyle.Fill;

            chartMedicalStatus = CreateChart("Medical Clearance Status");
            chartMedicalStatus.Dock = DockStyle.Fill;

            var pnlCharts = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1000, 300),
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 10)
            };
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            pnlCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlCharts.Controls.Add(chartRinkOccupancy, 0, 0);
            pnlCharts.Controls.Add(chartPlayersByCategory, 1, 0);
            pnlCharts.Controls.Add(chartMedicalStatus, 2, 0);

            // Row 1: Quick Roster Search & Division Filter (Responsive Flow Header)
            var pnlRoster = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(12)
            };

            var pnlRosterHeader = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                WrapContents = true,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 0, 0, 8)
            };

            pnlRosterHeader.Controls.Add(new Label
            {
                Text = "Quick Roster Search:",
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 255),
                Margin = new Padding(0, 6, 8, 4)
            });

            txtRosterSearch = new TextBox
            {
                Width = 200,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 3, 16, 4)
            };
            txtRosterSearch.TextChanged += (s, e) =>
            {
                if (!_isInitializingFilters) LoadQuickRoster();
            };
            pnlRosterHeader.Controls.Add(txtRosterSearch);

            pnlRosterHeader.Controls.Add(new Label
            {
                Text = "Age Group:",
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 195, 220),
                Margin = new Padding(0, 6, 6, 4)
            });

            cmbAgeGroupFilter = new ComboBox
            {
                Width = 105,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 3, 16, 4)
            };
            cmbAgeGroupFilter.Items.AddRange(new object[] { "All", "U12", "U14", "U16", "U18", "Senior" });
            cmbAgeGroupFilter.SelectedIndex = 0;
            cmbAgeGroupFilter.SelectedIndexChanged += (s, e) =>
            {
                if (!_isInitializingFilters) LoadQuickRoster();
            };
            pnlRosterHeader.Controls.Add(cmbAgeGroupFilter);

            pnlRosterHeader.Controls.Add(new Label
            {
                Text = "Division:",
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 195, 220),
                Margin = new Padding(0, 6, 6, 4)
            });

            cmbDivisionFilter = new ComboBox
            {
                Width = 135,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.FromArgb(40, 40, 65),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Margin = new Padding(0, 3, 16, 4)
            };
            cmbDivisionFilter.Items.Add("All");
            cmbDivisionFilter.SelectedIndex = 0;
            cmbDivisionFilter.SelectedIndexChanged += (s, e) =>
            {
                if (!_isInitializingFilters) LoadQuickRoster();
            };
            pnlRosterHeader.Controls.Add(cmbDivisionFilter);

            lblRosterCount = new Label
            {
                Text = "0 players",
                AutoSize = true,
                ForeColor = Color.FromArgb(0, 220, 150),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Margin = new Padding(0, 6, 0, 4)
            };
            pnlRosterHeader.Controls.Add(lblRosterCount);

            dgvRoster = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.White,
                GridColor = Color.FromArgb(50, 50, 70),
                BorderStyle = BorderStyle.None,
                EnableHeadersVisualStyles = false,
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

            pnlRoster.Controls.Add(dgvRoster);
            pnlRoster.Controls.Add(pnlRosterHeader);

            tblMainArea.Controls.Add(pnlCharts, 0, 0);
            tblMainArea.Controls.Add(pnlRoster, 0, 1);

            // Reverse dock order inside pnlDashboardView: Fill -> Top (btnRefresh) -> Top (pnlStatsRow)
            pnlDashboardView.Controls.Add(tblMainArea);
            pnlDashboardView.Controls.Add(btnRefresh);
            pnlDashboardView.Controls.Add(pnlStatsRow);
            pnlContent.Controls.Add(pnlDashboardView);

            // Reverse dock order on Form: Fill (pnlContent) -> Left (pnlSidebar) -> Top (menuStrip)
            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
            this.Controls.Add(menuStrip);

            HighlightNavButton(btnDashboard);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Button CreateSidebarButton(string text, int order)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Top,
                Height = 42,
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

        private Label CreateStatCard(string title, string value, Color accentColor, bool addRightMargin)
        {
            var lbl = new Label
            {
                Text = $"{title}\n{value}",
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(30, 30, 55),
                ForeColor = accentColor,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Margin = addRightMargin ? new Padding(0, 0, 10, 0) : new Padding(0),
                Padding = new Padding(4)
            };
            lbl.Paint += (s, e) =>
            {
                using (var pen = new Pen(accentColor, 2))
                    e.Graphics.DrawRectangle(pen, 0, 0, lbl.Width - 1, lbl.Height - 1);
            };
            return lbl;
        }

        private Chart CreateChart(string title)
        {
            var chart = new Chart
            {
                BackColor = Color.FromArgb(25, 25, 45),
                ForeColor = Color.White,
                Margin = new Padding(4)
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
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
            };
            chart.Titles.Add(titleObj);

            return chart;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    int totalPlayers = db.Player.Count();
                    int scheduledSessions = db.Training_Session.Count();
                    int activeRinks = db.Ice_Rink.Count();
                    int clearedPlayers = db.Player.Count(p => p.Medical_Clearance);
                    int pendingPlayers = totalPlayers - clearedPlayers;

                    lblStats1.Text = $"Total Players\n{totalPlayers}";
                    lblStats2.Text = $"Scheduled Sessions\n{scheduledSessions}";
                    lblStats3.Text = $"Active Ice Rinks\n{activeRinks}";
                    lblStats4.Text = $"Cleared Players\n{clearedPlayers} / {totalPlayers}";

                    // Chart 1: Rink Occupancy Distribution (Pie)
                    var rinkOccupancy = db.Training_Session
                        .GroupBy(ts => ts.Ice_Rink.Arena_Name)
                        .Select(g => new
                        {
                            RinkName = g.Key,
                            SessionCount = g.Count()
                        })
                        .OrderByDescending(x => x.SessionCount)
                        .ToList();

                    chartRinkOccupancy.Series.Clear();
                    var seriesRink = new Series("Sessions")
                    {
                        ChartType = SeriesChartType.Pie,
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White,
                        Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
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
                        pt.Label = $"{item.SessionCount}";
                        pt.Color = pieColors[colorIdx % pieColors.Length];
                        colorIdx++;
                    }

                    chartRinkOccupancy.Series.Add(seriesRink);
                    chartRinkOccupancy.Legends.Clear();
                    chartRinkOccupancy.Legends.Add(new Legend
                    {
                        Docking = Docking.Bottom,
                        ForeColor = Color.White,
                        BackColor = Color.Transparent
                    });

                    // Chart 2: Players by Age Group (Column)
                    var playersByCategory = db.Player
                        .GroupBy(p => p.Team.Age_Group)
                        .Select(g => new
                        {
                            Category = g.Key,
                            Count = g.Count()
                        })
                        .OrderBy(x => x.Category)
                        .ToList();

                    chartPlayersByCategory.Series.Clear();
                    var seriesPlayers = new Series("Players")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White,
                        Color = Color.FromArgb(0, 200, 255),
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    };

                    foreach (var item in playersByCategory)
                        seriesPlayers.Points.AddXY(item.Category, item.Count);

                    chartPlayersByCategory.ChartAreas[0].AxisY.Interval = 1;
                    chartPlayersByCategory.Series.Add(seriesPlayers);

                    // Chart 3: Medical Clearance Status (Doughnut)
                    chartMedicalStatus.Series.Clear();
                    var seriesMedical = new Series("Medical")
                    {
                        ChartType = SeriesChartType.Doughnut,
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold)
                    };

                    var ptCleared = seriesMedical.Points.Add(clearedPlayers);
                    ptCleared.LegendText = "Cleared";
                    ptCleared.Label = $"Cleared ({clearedPlayers})";
                    ptCleared.Color = Color.FromArgb(0, 200, 120);

                    var ptPending = seriesMedical.Points.Add(pendingPlayers);
                    ptPending.LegendText = "Pending Clearance";
                    ptPending.Label = $"Pending ({pendingPlayers})";
                    ptPending.Color = Color.FromArgb(235, 80, 80);

                    chartMedicalStatus.Series.Add(seriesMedical);
                    chartMedicalStatus.Legends.Clear();
                    chartMedicalStatus.Legends.Add(new Legend
                    {
                        Docking = Docking.Bottom,
                        ForeColor = Color.White,
                        BackColor = Color.Transparent
                    });

                    // Refresh Age Group and Division Filter dropdowns safely
                    _isInitializingFilters = true;
                    try
                    {
                        string currentAgeGroup = cmbAgeGroupFilter.SelectedItem?.ToString() ?? "All";
                        var ageGroups = db.Team
                            .Select(t => t.Age_Group)
                            .Distinct()
                            .ToList()
                            .OrderBy(a => a.Equals("Senior", StringComparison.OrdinalIgnoreCase) ? "ZZZ" : a)
                            .ToList();

                        cmbAgeGroupFilter.Items.Clear();
                        cmbAgeGroupFilter.Items.Add("All");
                        foreach (var ag in ageGroups)
                            cmbAgeGroupFilter.Items.Add(ag);

                        int agIdx = cmbAgeGroupFilter.Items.IndexOf(currentAgeGroup);
                        cmbAgeGroupFilter.SelectedIndex = agIdx >= 0 ? agIdx : 0;

                        string currentDiv = cmbDivisionFilter.SelectedItem?.ToString() ?? "All";
                        var divisions = db.Team
                            .Select(t => t.Division)
                            .Distinct()
                            .OrderBy(d => d)
                            .ToList();

                        cmbDivisionFilter.Items.Clear();
                        cmbDivisionFilter.Items.Add("All");
                        foreach (var div in divisions)
                            cmbDivisionFilter.Items.Add(div);

                        int idx = cmbDivisionFilter.Items.IndexOf(currentDiv);
                        cmbDivisionFilter.SelectedIndex = idx >= 0 ? idx : 0;
                    }
                    finally
                    {
                        _isInitializingFilters = false;
                    }
                }

                LoadQuickRoster();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database connection error:\n\n{DbErrorHelper.FormatException(ex)}\n\n" +
                    "Please check your connection string in App.config.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void LoadQuickRoster()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.vw_ActivePlayerRoster.AsQueryable();

                    string search = txtRosterSearch.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(r =>
                            r.Full_Name.ToLower().Contains(search) ||
                            r.Team_Name.ToLower().Contains(search) ||
                            r.Position.ToLower().Contains(search) ||
                            r.Licence_Number.ToLower().Contains(search));
                    }

                    string ageGroup = cmbAgeGroupFilter.SelectedItem?.ToString() ?? "All";
                    if (ageGroup != "All")
                        query = query.Where(r => r.Age_Group == ageGroup);

                    string division = cmbDivisionFilter.SelectedItem?.ToString() ?? "All";
                    if (division != "All")
                        query = query.Where(r => r.Division == division);

                    var roster = query
                        .OrderBy(r => r.Team_Name)
                        .ThenBy(r => r.Jersey_Number)
                        .Select(r => new
                        {
                            Name = r.Full_Name,
                            r.Age,
                            Team = r.Team_Name,
                            Age_Group = r.Age_Group,
                            r.Division,
                            Jersey = r.Jersey_Number,
                            r.Position,
                            Hand = r.Stick_Hand,
                            Licence = r.Licence_Number,
                            Medical_Cleared = r.Medical_Clearance
                        })
                        .ToList();

                    dgvRoster.DataSource = roster;
                    lblRosterCount.Text = $"{roster.Count} player(s) shown";
                }
            }
            catch (Exception ex)
            {
                lblRosterCount.Text = "Filter error: " + DbErrorHelper.FormatException(ex);
            }
        }

        private void OpenManageAccount()
        {
            using (var form = new ManageAccountForm())
            {
                form.ShowDialog(this);
            }
            if (SessionManager.IsLoggedIn)
                lblUserInfo.Text = $"{SessionManager.CurrentFullName} ({SessionManager.CurrentRole})";
        }

        private void HighlightNavButton(Button activeBtn)
        {
            if (_navButtons == null) return;

            foreach (var btn in _navButtons)
            {
                bool isActive = btn == activeBtn;
                btn.BackColor = isActive ? Color.FromArgb(0, 120, 200) : Color.FromArgb(35, 35, 60);
                btn.FlatAppearance.MouseOverBackColor = isActive ? Color.FromArgb(0, 140, 230) : Color.FromArgb(50, 50, 80);
                btn.Font = new Font("Segoe UI", 10F, isActive ? FontStyle.Bold : FontStyle.Regular);
            }
        }

        private void CloseEmbeddedForm()
        {
            if (_activeEmbeddedForm != null)
            {
                pnlContent.Controls.Remove(_activeEmbeddedForm);
                _activeEmbeddedForm.Close();
                _activeEmbeddedForm.Dispose();
                _activeEmbeddedForm = null;
            }
        }

        private void ShowDashboardView()
        {
            CloseEmbeddedForm();
            pnlDashboardView.Visible = true;
            pnlDashboardView.BringToFront();
            HighlightNavButton(btnDashboard);
            LoadDashboardData();
        }

        private void ShowEmbeddedForm(Form childForm, Button activeButton)
        {
            CloseEmbeddedForm();
            pnlDashboardView.Visible = false;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.MinimumSize = Size.Empty;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();

            _activeEmbeddedForm = childForm;
            HighlightNavButton(activeButton);
        }

        private void PerformLogout()
        {
            CloseEmbeddedForm();
            SessionManager.Logout();

            var toClose = new List<Form>();
            foreach (Form f in Application.OpenForms)
            {
                if (f != this && !(f is LoginForm))
                {
                    if (_openedFromAdmin || !(f is AdminDashboardForm))
                        toClose.Add(f);
                }
            }
            foreach (Form f in toClose)
                f.Close();

            this.Close();
        }

        private void OpenPersonnelTab(int tabIndex)
        {
            Button targetBtn = tabIndex == 2 ? btnCoaches : btnPlayers;
            if (_activeEmbeddedForm is ManagePersonnelForm existing)
            {
                existing.SelectTab(tabIndex);
                HighlightNavButton(targetBtn);
                return;
            }

            ShowEmbeddedForm(new ManagePersonnelForm(tabIndex), targetBtn);
        }

        private void OpenTeamsRinksTab(int tabIndex)
        {
            Button targetBtn = tabIndex == 1 ? btnRinks : btnTeams;
            if (_activeEmbeddedForm is ManageTeamsRinksForm existing)
            {
                existing.SelectTab(tabIndex);
                HighlightNavButton(targetBtn);
                return;
            }

            ShowEmbeddedForm(new ManageTeamsRinksForm(tabIndex), targetBtn);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                CloseEmbeddedForm();
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
