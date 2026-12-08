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
        private Label lblTitle;
        private Label lblUserInfo;
        private Chart chartRinkOccupancy;
        private Chart chartPlayersByCategory;
        private Button btnTrainingSessions;
        private Button btnPlayers;
        private Button btnCoaches;
        private Button btnTeams;
        private Button btnRinks;
        private Button btnEquipment;
        private Button btnManageAccount;
        private Button btnLogout;
        private Button btnRefresh;
        private Label lblStats1;
        private Label lblStats2;
        private Label lblStats3;

        private void InitializeComponent()
        {
            this.SuspendLayout();

            // Form Settings
            this.Text = "PuckMaster - Ice Hockey Club Dashboard";
            this.Size = new Size(1280, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);
            this.MinimumSize = new Size(1100, 700);

            // MenuStrip
            menuStrip = new MenuStrip { BackColor = Color.FromArgb(30, 30, 50), ForeColor = Color.White };
            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Application.Exit());

            var modulesMenu = new ToolStripMenuItem("Modules");
            modulesMenu.DropDownItems.Add("Training Sessions", null, (s, e) => OpenModule<TrainingSessionForm>());

            var accountMenu = new ToolStripMenuItem("Account");
            accountMenu.DropDownItems.Add("Manage Account", null, (s, e) => OpenManageAccount());
            accountMenu.DropDownItems.Add("Logout", null, (s, e) => PerformLogout());

            var aboutMenu = new ToolStripMenuItem("About");
            aboutMenu.DropDownItems.Add("PuckMaster v1.0 - CMPE232 Term Project", null, null);

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, modulesMenu, accountMenu, aboutMenu });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);

            // Sidebar
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 230,
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(10, 42, 10, 12)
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
            btnEquipment        = CreateSidebarButton("Equipment Inventory", 5);
            btnRinks            = CreateSidebarButton("Ice Rinks",           4);
            btnTeams            = CreateSidebarButton("Teams",               3);
            btnCoaches          = CreateSidebarButton("Coaches",             2);
            btnPlayers          = CreateSidebarButton("Players",             1);
            btnTrainingSessions = CreateSidebarButton("Training Sessions",   0);

            btnTrainingSessions.Click += (s, e) => OpenModule<TrainingSessionForm>();
            btnPlayers.Click          += (s, e) => ShowUpcomingModule("Players Management");
            btnCoaches.Click          += (s, e) => ShowUpcomingModule("Coaches Management");
            btnTeams.Click            += (s, e) => ShowUpcomingModule("Teams Management");
            btnRinks.Click            += (s, e) => ShowUpcomingModule("Ice Rinks Management");
            btnEquipment.Click        += (s, e) => ShowUpcomingModule("Equipment Inventory");

            // Bottom account actions
            btnLogout = CreateSidebarButton("Logout", 7);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.BackColor = Color.FromArgb(165, 45, 55);
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 55, 65);
            btnLogout.Click += (s, e) => PerformLogout();

            btnManageAccount = CreateSidebarButton("Manage Account", 6);
            btnManageAccount.Dock = DockStyle.Bottom;
            btnManageAccount.BackColor = Color.FromArgb(45, 55, 90);
            btnManageAccount.Click += (s, e) => OpenManageAccount();

            pnlSidebar.Controls.AddRange(new Control[]
            {
                btnEquipment, btnRinks, btnTeams, btnCoaches, btnPlayers, btnTrainingSessions,
                lblUserInfo, lblTitle, btnManageAccount, btnLogout
            });
            this.Controls.Add(pnlSidebar);

            // Content Panel
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 18, 30),
                Padding = new Padding(20, 34, 20, 20)
            };
            this.Controls.Add(pnlContent);

            // Top Stat Cards
            var pnlStatsRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };

            lblStats1 = CreateStatCard("Total Players", "0", Color.FromArgb(0, 200, 255));
            lblStats2 = CreateStatCard("Monthly Sessions", "0", Color.FromArgb(0, 220, 120));
            lblStats3 = CreateStatCard("Active Ice Rinks", "0", Color.FromArgb(255, 180, 0));

            pnlStatsRow.Controls.AddRange(new Control[] { lblStats1, lblStats2, lblStats3 });
            pnlContent.Controls.Add(pnlStatsRow);

            // Refresh Button
            btnRefresh = new Button
            {
                Text = "Refresh Data",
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

            // Chart 1: Rink Occupancy Distribution (Pie)
            chartRinkOccupancy = CreateChart("Rink Occupancy Distribution (Sessions)");
            chartRinkOccupancy.Dock = DockStyle.Fill;

            // Chart 2: Players by Age Group (Bar)
            chartPlayersByCategory = CreateChart("Players by Age Group");
            chartPlayersByCategory.Dock = DockStyle.Fill;

            var pnlCharts = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Size = new Size(1000, 500),
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Color.Transparent
            };
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            pnlCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            pnlCharts.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlCharts.Controls.Add(chartRinkOccupancy, 0, 0);
            pnlCharts.Controls.Add(chartPlayersByCategory, 1, 0);
            pnlContent.Controls.Add(pnlCharts);
            pnlCharts.BringToFront();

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
                    int monthTrainings = db.Training_Session
                        .Count(ts => ts.Training_Date.Month == DateTime.Now.Month
                                  && ts.Training_Date.Year == DateTime.Now.Year);
                    int activeRinks = db.Ice_Rink.Count();

                    lblStats1.Text = $"Total Players\n{totalPlayers}";
                    lblStats2.Text = $"Monthly Sessions\n{monthTrainings}";
                    lblStats3.Text = $"Active Ice Rinks\n{activeRinks}";

                    // Chart 1: Rink Occupancy Distribution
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

                    // Chart 2: Players by Age Group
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
                    {
                        seriesPlayers.Points.AddXY(item.Category, item.Count);
                    }

                    chartPlayersByCategory.Series.Add(seriesPlayers);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Database connection error:\n\n{ex.Message}\n\n" +
                    "Please check your connection string in App.config.",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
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

        private void PerformLogout()
        {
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

        private void ShowUpcomingModule(string moduleName)
        {
            MessageBox.Show(
                $"{moduleName} will be available in Phase 2.",
                "Upcoming Module",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void OpenModule<T>() where T : Form, new()
        {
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
