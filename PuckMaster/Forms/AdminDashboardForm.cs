using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class AdminDashboardForm : Form
    {
        private Label lblUserBadge;
        private Label lblStatusStrip;

        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "PuckMaster - Admin Control Panel";
            this.Size = new Size(1120, 720);
            this.MinimumSize = new Size(960, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 30);
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            // Top Header Bar
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(20, 12, 20, 12)
            };

            var lblTitle = new Label
            {
                Text = "PuckMaster Admin Panel",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 200, 255),
                Location = new Point(22, 14),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblTitle);

            var lblSubtitle = new Label
            {
                Text = "System & Master Data Control",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.FromArgb(170, 180, 205),
                Location = new Point(24, 43),
                AutoSize = true
            };
            pnlHeader.Controls.Add(lblSubtitle);

            var pnlTopActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 600,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };

            var btnLogout = CreateHeaderButton("Logout", Color.FromArgb(200, 60, 60));
            btnLogout.Click += BtnLogout_Click;

            var btnManageAccount = CreateHeaderButton("Manage Account", Color.FromArgb(55, 65, 100));
            btnManageAccount.Click += (s, e) => OpenManageAccount();

            var btnRegularDashboard = CreateHeaderButton("Regular Dashboard", Color.FromArgb(0, 130, 210));
            btnRegularDashboard.Click += (s, e) => OpenRegularDashboard();

            lblUserBadge = new Label
            {
                Text = $"{SessionManager.CurrentFullName} ({SessionManager.CurrentRole})",
                AutoSize = false,
                Size = new Size(195, 34),
                ForeColor = Color.FromArgb(0, 220, 150),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(0, 0, 12, 0)
            };

            pnlTopActions.Controls.AddRange(new Control[]
            {
                btnLogout, btnManageAccount, btnRegularDashboard, lblUserBadge
            });
            pnlHeader.Controls.Add(pnlTopActions);
            this.Controls.Add(pnlHeader);

            // Bottom Live Status Strip
            lblStatusStrip = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 32,
                BackColor = Color.FromArgb(25, 25, 45),
                ForeColor = Color.FromArgb(175, 200, 225),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0),
                Font = new Font("Segoe UI", 9F),
                Text = "Loading database summary..."
            };
            this.Controls.Add(lblStatusStrip);

            // Central 2x3 Module Hub
            var tblModules = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                Padding = new Padding(28),
                BackColor = Color.Transparent
            };
            for (int c = 0; c < 3; c++)
                tblModules.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            for (int r = 0; r < 2; r++)
                tblModules.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            tblModules.Controls.Add(CreateModuleCard(
                "Manage Training Sessions",
                "Schedule sessions with Team, Coach, and Ice Rink dropdowns plus conflict and medical clearance checks.",
                "Open Module",
                Color.FromArgb(0, 200, 255),
                (s, e) => OpenModule<TrainingSessionForm>()), 0, 0);

            tblModules.Controls.Add(CreateModuleCard(
                "Manage Personnel (Players & Coaches)",
                "Register Person records, assign disjoint Player or Coach roles, update medical clearance flags, and filter rosters.",
                "Open Module",
                Color.FromArgb(0, 220, 140),
                (s, e) => OpenModule<ManagePersonnelForm>()), 1, 0);

            tblModules.Controls.Add(CreateModuleCard(
                "Manage Teams & Ice Rinks",
                "Full CRUD for club squads (Age Group, Division) and ice rinks (Capacity, Cost Per Hour) with referential integrity checks.",
                "Open Module",
                Color.FromArgb(255, 180, 0),
                (s, e) => OpenModule<ManageTeamsRinksForm>()), 2, 0);

            tblModules.Controls.Add(CreateModuleCard(
                "Manage Equipment Inventory",
                "Track club gear by Serial Number and Condition, assign to players or return items to storage (NULL).",
                "Open Module",
                Color.FromArgb(180, 120, 255),
                (s, e) => OpenModule<ManageEquipmentForm>()), 0, 1);

            tblModules.Controls.Add(CreateDualActionModuleCard(
                "Preset Queries & SQL Console",
                "Run preset club reports (Medical Clearance, Rink Cost, Roster Views) or execute admin SQL commands.",
                "Preset Reports",
                (s, e) => OpenPresetQueriesTab(0),
                "SQL Console",
                (s, e) => OpenPresetQueriesTab(1),
                Color.FromArgb(255, 110, 110)), 1, 1);

            tblModules.Controls.Add(CreateModuleCard(
                "Manage Account",
                "View signed-in profile summary, update Contact Details, and change account password securely.",
                "Open Settings",
                Color.FromArgb(90, 175, 255),
                (s, e) => OpenManageAccount()), 2, 1);

            this.Controls.Add(tblModules);
            tblModules.BringToFront();

            this.ResumeLayout(false);
        }

        private Button CreateHeaderButton(string text, Color bgColor)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(140, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = bgColor,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(8, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Panel CreateModuleCard(string title, string description, string buttonText, Color accent, EventHandler onClick)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(18)
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(accent, 2))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var lblCardTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 52,
                ForeColor = accent,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblCardDesc = new Label
            {
                Text = description,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(200, 205, 225),
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(0, 6, 0, 10)
            };

            var btnOpen = new Button
            {
                Text = buttonText,
                Dock = DockStyle.Bottom,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 44, 75),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnOpen.FlatAppearance.BorderSize = 0;
            btnOpen.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 62, 105);
            btnOpen.Click += onClick;

            card.Controls.Add(lblCardDesc);
            card.Controls.Add(lblCardTitle);
            card.Controls.Add(btnOpen);
            return card;
        }

        private Panel CreateDualActionModuleCard(
            string title,
            string description,
            string leftBtnText,
            EventHandler onLeftClick,
            string rightBtnText,
            EventHandler onRightClick,
            Color accent)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12),
                BackColor = Color.FromArgb(25, 25, 45),
                Padding = new Padding(18)
            };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(accent, 2))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };

            var lblCardTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 52,
                ForeColor = accent,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblCardDesc = new Label
            {
                Text = description,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(200, 205, 225),
                Font = new Font("Segoe UI", 9.5F),
                Padding = new Padding(0, 6, 0, 10)
            };

            var pnlButtons = new TableLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 38,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            pnlButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            pnlButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            var btnLeft = new Button
            {
                Text = leftBtnText,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(40, 44, 75),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLeft.FlatAppearance.BorderSize = 0;
            btnLeft.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 62, 105);
            btnLeft.Click += onLeftClick;

            var btnRight = new Button
            {
                Text = rightBtnText,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(75, 45, 55),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRight.FlatAppearance.BorderSize = 0;
            btnRight.FlatAppearance.MouseOverBackColor = Color.FromArgb(105, 60, 75);
            btnRight.Click += onRightClick;

            pnlButtons.Controls.Add(btnLeft, 0, 0);
            pnlButtons.Controls.Add(btnRight, 1, 0);

            card.Controls.Add(lblCardDesc);
            card.Controls.Add(lblCardTitle);
            card.Controls.Add(pnlButtons);
            return card;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadSummaryCounts();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            LoadSummaryCounts();
        }

        private void LoadSummaryCounts()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    int persons = db.Person.Count();
                    int players = db.Player.Count();
                    int coaches = db.Coach.Count();
                    int teams = db.Team.Count();
                    int rinks = db.Ice_Rink.Count();
                    int sessions = db.Training_Session.Count();
                    int users = db.App_User.Count();

                    lblStatusStrip.Text =
                        $"Live Database Summary  |  Persons: {persons}  •  Players: {players}  •  Coaches: {coaches}  •  " +
                        $"Teams: {teams}  •  Ice Rinks: {rinks}  •  Sessions: {sessions}  •  Users: {users}";
                }
            }
            catch (Exception ex)
            {
                lblStatusStrip.Text = $"Could not load database summary: {ex.Message}";
            }
        }

        private void OpenManageAccount()
        {
            using (var form = new ManageAccountForm())
            {
                form.ShowDialog(this);
            }
            lblUserBadge.Text = $"{SessionManager.CurrentFullName} ({SessionManager.CurrentRole})";
        }

        private void OpenRegularDashboard()
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is MainDashboardForm)
                {
                    f.BringToFront();
                    f.WindowState = FormWindowState.Normal;
                    return;
                }
            }

            var dashboard = new MainDashboardForm(openedFromAdmin: true);
            dashboard.Show();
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

        private void OpenPresetQueriesTab(int tabIndex)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is PresetQueriesSqlForm existing)
                {
                    existing.SelectTab(tabIndex);
                    existing.BringToFront();
                    existing.WindowState = FormWindowState.Normal;
                    return;
                }
            }

            var form = new PresetQueriesSqlForm(tabIndex);
            form.Show();
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            SessionManager.Logout();

            var toClose = new List<Form>();
            foreach (Form f in Application.OpenForms)
            {
                if (f != this && !(f is LoginForm))
                    toClose.Add(f);
            }
            foreach (Form f in toClose)
                f.Close();

            this.Close();
        }
    }
}
