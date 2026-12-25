using System;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class ManagePersonnelForm : Form
    {
        private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
        private readonly Color _panelDark = Color.FromArgb(25, 25, 45);
        private readonly Color _inputDark = Color.FromArgb(40, 40, 65);
        private readonly Color _accentCyan = Color.FromArgb(0, 200, 255);

        private TabControl tabControl;
        private Label lblStatus;

        // Tab 0: Register Person (Disjoint IS-A)
        private TextBox txtRegFullName;
        private TextBox txtRegNationalId;
        private TextBox txtRegContact;
        private DateTimePicker dtpRegDob;
        private RadioButton rbRegPlayer;
        private RadioButton rbRegCoach;
        private Panel pnlRegPlayer;
        private Panel pnlRegCoach;
        private ComboBox cmbRegTeam;
        private NumericUpDown numRegJersey;
        private ComboBox cmbRegPosition;
        private ComboBox cmbRegStickHand;
        private TextBox txtRegLicence;
        private CheckBox chkRegMedical;
        private ComboBox cmbRegCoachLevel;
        private TextBox txtRegSpecialisation;
        private DateTimePicker dtpRegContractStart;

        // Tab 1: Players & Medical Clearance
        private int? _selectedPlayerId = null;
        private TextBox txtPlayerSearch;
        private ComboBox cmbPlayerClearanceFilter;
        private DataGridView dgvPlayers;
        private Label lblPlayerNameVal;
        private Label lblPlayerNatIdVal;
        private Label lblPlayerAgeVal;
        private TextBox txtPlayerContact;
        private ComboBox cmbPlayerTeam;
        private NumericUpDown numPlayerJersey;
        private ComboBox cmbPlayerPosition;
        private ComboBox cmbPlayerStickHand;
        private TextBox txtPlayerLicence;
        private CheckBox chkPlayerMedical;

        // Tab 2: Coaches
        private int? _selectedCoachId = null;
        private TextBox txtCoachSearch;
        private DataGridView dgvCoaches;
        private Label lblCoachNameVal;
        private Label lblCoachNatIdVal;
        private TextBox txtCoachContact;
        private ComboBox cmbCoachLevel;
        private TextBox txtCoachSpecialisation;
        private DateTimePicker dtpCoachContractStart;

        public ManagePersonnelForm() : this(0)
        {
        }

        public ManagePersonnelForm(int initialTabIndex)
        {
            InitializeComponent();
            SelectTab(initialTabIndex);
        }

        public void SelectTab(int index)
        {
            if (index >= 0 && index < tabControl.TabCount)
                tabControl.SelectedIndex = index;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "PuckMaster - Manage Personnel (Players & Coaches)";
            this.Size = new Size(1220, 770);
            this.MinimumSize = new Size(1060, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = _bgDark;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            lblStatus = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 28,
                BackColor = Color.FromArgb(30, 30, 50),
                ForeColor = _accentCyan,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                Text = "Ready."
            };
            this.Controls.Add(lblStatus);

            tabControl = new TabControl
            {
                Dock = DockStyle.Fill,
                Padding = new Point(14, 6)
            };

            var tabRegister = new TabPage("Register Person (Disjoint IS-A)") { BackColor = _bgDark, ForeColor = Color.White };
            var tabPlayers = new TabPage("Players & Medical Clearance") { BackColor = _bgDark, ForeColor = Color.White };
            var tabCoaches = new TabPage("Coaches") { BackColor = _bgDark, ForeColor = Color.White };

            BuildRegisterTab(tabRegister);
            BuildPlayersTab(tabPlayers);
            BuildCoachesTab(tabCoaches);

            tabControl.TabPages.AddRange(new[] { tabRegister, tabPlayers, tabCoaches });
            tabControl.SelectedIndexChanged += (s, e) => LoadTeamDropdowns();
            this.Controls.Add(tabControl);
            tabControl.BringToFront();

            this.ResumeLayout(false);
        }

        private void BuildRegisterTab(TabPage tab)
        {
            var container = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(18),
                BackColor = Color.Transparent
            };
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            container.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            container.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Left: Person Superclass Details
            var pnlPerson = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0),
                BackColor = _panelDark,
                Padding = new Padding(20)
            };

            var lblPersonHdr = CreateHeaderLabel("1. Person Identity (Superclass)", 20, 16);
            pnlPerson.Controls.Add(lblPersonHdr);

            int y = 62;
            pnlPerson.Controls.Add(CreateFieldLabel("Full Name:", 20, y));
            txtRegFullName = CreateTextBox(165, y - 2, 310, 100);
            pnlPerson.Controls.Add(txtRegFullName);
            y += 46;

            pnlPerson.Controls.Add(CreateFieldLabel("National ID (11):", 20, y));
            txtRegNationalId = CreateTextBox(165, y - 2, 310, 11);
            pnlPerson.Controls.Add(txtRegNationalId);
            y += 46;

            pnlPerson.Controls.Add(CreateFieldLabel("Contact Details:", 20, y));
            txtRegContact = CreateTextBox(165, y - 2, 310, 150);
            pnlPerson.Controls.Add(txtRegContact);
            y += 46;

            pnlPerson.Controls.Add(CreateFieldLabel("Date of Birth:", 20, y));
            dtpRegDob = new DateTimePicker
            {
                Location = new Point(165, y - 2),
                Width = 310,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(2008, 1, 1),
                MaxDate = DateTime.Today
            };
            pnlPerson.Controls.Add(dtpRegDob);
            y += 56;

            pnlPerson.Controls.Add(CreateFieldLabel("Disjoint Role:", 20, y));
            rbRegPlayer = new RadioButton
            {
                Text = "Player",
                Location = new Point(165, y),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(0, 220, 140),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            rbRegCoach = new RadioButton
            {
                Text = "Coach",
                Location = new Point(275, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(255, 190, 70),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            rbRegPlayer.CheckedChanged += (s, e) => ToggleRegisterRolePanels();
            pnlPerson.Controls.Add(rbRegPlayer);
            pnlPerson.Controls.Add(rbRegCoach);
            y += 44;

            var lblDisjointNote = new Label
            {
                Text = "Disjoint IS-A Rule: A person can be registered as EITHER a Player OR a Coach, never both simultaneously (enforced by database triggers).",
                Location = new Point(20, y),
                Size = new Size(455, 68),
                BackColor = Color.FromArgb(32, 34, 58),
                ForeColor = Color.FromArgb(170, 205, 235),
                Font = new Font("Segoe UI", 9F),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlPerson.Controls.Add(lblDisjointNote);

            // Right: Role-Specific Panel + Submit
            var pnlRoleHost = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(12, 0, 0, 0),
                BackColor = _panelDark,
                Padding = new Padding(20)
            };

            // Player sub-panel
            pnlRegPlayer = new Panel { Location = new Point(20, 16), Size = new Size(520, 390), BackColor = Color.Transparent };
            pnlRegPlayer.Controls.Add(CreateHeaderLabel("2. Player Attributes (Plays_For Team)", 0, 0));

            int py = 46;
            pnlRegPlayer.Controls.Add(CreateFieldLabel("Team:", 0, py));
            cmbRegTeam = CreateComboBox(160, py - 2, 320, ComboBoxStyle.DropDownList);
            pnlRegPlayer.Controls.Add(cmbRegTeam);
            py += 44;

            pnlRegPlayer.Controls.Add(CreateFieldLabel("Jersey Number:", 0, py));
            numRegJersey = CreateNumeric(160, py - 2, 120, 1, 99, 10);
            pnlRegPlayer.Controls.Add(numRegJersey);
            py += 44;

            pnlRegPlayer.Controls.Add(CreateFieldLabel("Position:", 0, py));
            cmbRegPosition = CreateComboBox(160, py - 2, 320, ComboBoxStyle.DropDownList);
            cmbRegPosition.Items.AddRange(new object[] { "Goalie", "Defenseman", "Left Wing", "Right Wing", "Center" });
            cmbRegPosition.SelectedIndex = 4;
            pnlRegPlayer.Controls.Add(cmbRegPosition);
            py += 44;

            pnlRegPlayer.Controls.Add(CreateFieldLabel("Stick Hand:", 0, py));
            cmbRegStickHand = CreateComboBox(160, py - 2, 320, ComboBoxStyle.DropDownList);
            cmbRegStickHand.Items.AddRange(new object[] { "Left", "Right" });
            cmbRegStickHand.SelectedIndex = 0;
            pnlRegPlayer.Controls.Add(cmbRegStickHand);
            py += 44;

            pnlRegPlayer.Controls.Add(CreateFieldLabel("Licence Number:", 0, py));
            txtRegLicence = CreateTextBox(160, py - 2, 320, 30);
            pnlRegPlayer.Controls.Add(txtRegLicence);
            py += 44;

            chkRegMedical = new CheckBox
            {
                Text = "Medical Clearance Approved",
                Location = new Point(160, py),
                AutoSize = true,
                Checked = true,
                ForeColor = Color.FromArgb(0, 220, 140)
            };
            pnlRegPlayer.Controls.Add(chkRegMedical);
            pnlRoleHost.Controls.Add(pnlRegPlayer);

            // Coach sub-panel
            pnlRegCoach = new Panel { Location = new Point(20, 16), Size = new Size(520, 390), BackColor = Color.Transparent, Visible = false };
            pnlRegCoach.Controls.Add(CreateHeaderLabel("2. Coach Attributes", 0, 0));

            int cy = 46;
            pnlRegCoach.Controls.Add(CreateFieldLabel("Coaching Level:", 0, cy));
            cmbRegCoachLevel = CreateComboBox(160, cy - 2, 320, ComboBoxStyle.DropDown);
            cmbRegCoachLevel.Items.AddRange(new object[] { "Level-1", "Level-2", "Level-3", "Master" });
            cmbRegCoachLevel.Text = "Level-2";
            pnlRegCoach.Controls.Add(cmbRegCoachLevel);
            cy += 48;

            pnlRegCoach.Controls.Add(CreateFieldLabel("Specialisation:", 0, cy));
            txtRegSpecialisation = CreateTextBox(160, cy - 2, 320, 100);
            pnlRegCoach.Controls.Add(txtRegSpecialisation);
            cy += 48;

            pnlRegCoach.Controls.Add(CreateFieldLabel("Contract Start:", 0, cy));
            dtpRegContractStart = new DateTimePicker
            {
                Location = new Point(160, cy - 2),
                Width = 320,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            pnlRegCoach.Controls.Add(dtpRegContractStart);
            pnlRoleHost.Controls.Add(pnlRegCoach);

            var btnRegister = CreateButton("Register Person", 20, 430, 230, 42, Color.FromArgb(0, 175, 110));
            btnRegister.Click += BtnRegister_Click;
            pnlRoleHost.Controls.Add(btnRegister);

            var btnClearReg = CreateButton("Clear Form", 265, 430, 150, 42, Color.FromArgb(100, 100, 130));
            btnClearReg.Click += (s, e) => ClearRegisterFields();
            pnlRoleHost.Controls.Add(btnClearReg);

            container.Controls.Add(pnlPerson, 0, 0);
            container.Controls.Add(pnlRoleHost, 1, 0);
            tab.Controls.Add(container);
        }

        private void BuildPlayersTab(TabPage tab)
        {
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12),
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 425F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlEdit = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(16), Margin = new Padding(0, 0, 10, 0) };
            pnlEdit.Controls.Add(CreateHeaderLabel("Player Details & Clearance", 16, 12));

            int y = 52;
            lblPlayerNameVal = AddReadOnlyInfoRow(pnlEdit, "Full Name:", 16, y); y += 28;
            lblPlayerNatIdVal = AddReadOnlyInfoRow(pnlEdit, "National ID:", 16, y); y += 28;
            lblPlayerAgeVal = AddReadOnlyInfoRow(pnlEdit, "Age:", 16, y); y += 36;

            pnlEdit.Controls.Add(CreateFieldLabel("Contact:", 16, y));
            txtPlayerContact = CreateTextBox(145, y - 2, 245, 150);
            pnlEdit.Controls.Add(txtPlayerContact);
            y += 38;

            pnlEdit.Controls.Add(CreateFieldLabel("Team:", 16, y));
            cmbPlayerTeam = CreateComboBox(145, y - 2, 245, ComboBoxStyle.DropDownList);
            pnlEdit.Controls.Add(cmbPlayerTeam);
            y += 38;

            pnlEdit.Controls.Add(CreateFieldLabel("Jersey #:", 16, y));
            numPlayerJersey = CreateNumeric(145, y - 2, 110, 1, 99, 10);
            pnlEdit.Controls.Add(numPlayerJersey);
            y += 38;

            pnlEdit.Controls.Add(CreateFieldLabel("Position:", 16, y));
            cmbPlayerPosition = CreateComboBox(145, y - 2, 245, ComboBoxStyle.DropDownList);
            cmbPlayerPosition.Items.AddRange(new object[] { "Goalie", "Defenseman", "Left Wing", "Right Wing", "Center" });
            pnlEdit.Controls.Add(cmbPlayerPosition);
            y += 38;

            pnlEdit.Controls.Add(CreateFieldLabel("Stick Hand:", 16, y));
            cmbPlayerStickHand = CreateComboBox(145, y - 2, 245, ComboBoxStyle.DropDownList);
            cmbPlayerStickHand.Items.AddRange(new object[] { "Left", "Right" });
            pnlEdit.Controls.Add(cmbPlayerStickHand);
            y += 38;

            pnlEdit.Controls.Add(CreateFieldLabel("Licence #:", 16, y));
            txtPlayerLicence = CreateTextBox(145, y - 2, 245, 30);
            pnlEdit.Controls.Add(txtPlayerLicence);
            y += 38;

            chkPlayerMedical = new CheckBox
            {
                Text = "Medical Clearance Approved",
                Location = new Point(145, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(0, 220, 140)
            };
            pnlEdit.Controls.Add(chkPlayerMedical);
            y += 42;

            var btnUpdatePlayer = CreateButton("Update Player", 16, y, 180, 36, Color.FromArgb(0, 140, 220));
            btnUpdatePlayer.Click += BtnUpdatePlayer_Click;
            pnlEdit.Controls.Add(btnUpdatePlayer);

            var btnToggleMed = CreateButton("Toggle Clearance", 206, y, 184, 36, Color.FromArgb(200, 140, 0));
            btnToggleMed.Click += BtnToggleClearance_Click;
            pnlEdit.Controls.Add(btnToggleMed);
            y += 46;

            var btnDeletePlayer = CreateButton("Delete Player", 16, y, 180, 36, Color.FromArgb(215, 55, 55));
            btnDeletePlayer.Click += BtnDeletePlayer_Click;
            pnlEdit.Controls.Add(btnDeletePlayer);

            var btnClearPlayer = CreateButton("Clear", 206, y, 184, 36, Color.FromArgb(100, 100, 130));
            btnClearPlayer.Click += (s, e) => ClearPlayerSelection();
            pnlEdit.Controls.Add(btnClearPlayer);

            // Right: Filter + Grid
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(12) };
            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent };

            pnlFilter.Controls.Add(CreateFieldLabel("Search:", 4, 8));
            txtPlayerSearch = CreateTextBox(66, 5, 220, 100);
            txtPlayerSearch.TextChanged += (s, e) => LoadPlayersGrid();
            pnlFilter.Controls.Add(txtPlayerSearch);

            pnlFilter.Controls.Add(CreateFieldLabel("Medical Status:", 302, 8));
            cmbPlayerClearanceFilter = CreateComboBox(412, 5, 160, ComboBoxStyle.DropDownList);
            cmbPlayerClearanceFilter.Items.AddRange(new object[] { "All", "Cleared", "Pending" });
            cmbPlayerClearanceFilter.SelectedIndex = 0;
            cmbPlayerClearanceFilter.SelectedIndexChanged += (s, e) => LoadPlayersGrid();
            pnlFilter.Controls.Add(cmbPlayerClearanceFilter);

            dgvPlayers = CreateStyledGrid();
            dgvPlayers.CellClick += DgvPlayers_CellClick;

            pnlGrid.Controls.Add(dgvPlayers);
            pnlGrid.Controls.Add(pnlFilter);
            dgvPlayers.BringToFront();

            split.Controls.Add(pnlEdit, 0, 0);
            split.Controls.Add(pnlGrid, 1, 0);
            tab.Controls.Add(split);
        }

        private void BuildCoachesTab(TabPage tab)
        {
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12),
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 425F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlEdit = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(16), Margin = new Padding(0, 0, 10, 0) };
            pnlEdit.Controls.Add(CreateHeaderLabel("Coach Details", 16, 12));

            int y = 56;
            lblCoachNameVal = AddReadOnlyInfoRow(pnlEdit, "Full Name:", 16, y); y += 30;
            lblCoachNatIdVal = AddReadOnlyInfoRow(pnlEdit, "National ID:", 16, y); y += 42;

            pnlEdit.Controls.Add(CreateFieldLabel("Contact:", 16, y));
            txtCoachContact = CreateTextBox(145, y - 2, 245, 150);
            pnlEdit.Controls.Add(txtCoachContact);
            y += 44;

            pnlEdit.Controls.Add(CreateFieldLabel("Level:", 16, y));
            cmbCoachLevel = CreateComboBox(145, y - 2, 245, ComboBoxStyle.DropDown);
            cmbCoachLevel.Items.AddRange(new object[] { "Level-1", "Level-2", "Level-3", "Master" });
            pnlEdit.Controls.Add(cmbCoachLevel);
            y += 44;

            pnlEdit.Controls.Add(CreateFieldLabel("Specialisation:", 16, y));
            txtCoachSpecialisation = CreateTextBox(145, y - 2, 245, 100);
            pnlEdit.Controls.Add(txtCoachSpecialisation);
            y += 44;

            pnlEdit.Controls.Add(CreateFieldLabel("Contract Start:", 16, y));
            dtpCoachContractStart = new DateTimePicker
            {
                Location = new Point(145, y - 2),
                Width = 245,
                Format = DateTimePickerFormat.Short
            };
            pnlEdit.Controls.Add(dtpCoachContractStart);
            y += 56;

            var btnUpdateCoach = CreateButton("Update Coach", 16, y, 180, 38, Color.FromArgb(0, 140, 220));
            btnUpdateCoach.Click += BtnUpdateCoach_Click;
            pnlEdit.Controls.Add(btnUpdateCoach);

            var btnDeleteCoach = CreateButton("Delete Coach", 206, y, 184, 38, Color.FromArgb(215, 55, 55));
            btnDeleteCoach.Click += BtnDeleteCoach_Click;
            pnlEdit.Controls.Add(btnDeleteCoach);
            y += 48;

            var btnClearCoach = CreateButton("Clear", 16, y, 374, 36, Color.FromArgb(100, 100, 130));
            btnClearCoach.Click += (s, e) => ClearCoachSelection();
            pnlEdit.Controls.Add(btnClearCoach);

            // Right: Search + Grid
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(12) };
            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent };

            pnlFilter.Controls.Add(CreateFieldLabel("Search:", 4, 8));
            txtCoachSearch = CreateTextBox(66, 5, 270, 100);
            txtCoachSearch.TextChanged += (s, e) => LoadCoachesGrid();
            pnlFilter.Controls.Add(txtCoachSearch);

            dgvCoaches = CreateStyledGrid();
            dgvCoaches.CellClick += DgvCoaches_CellClick;

            pnlGrid.Controls.Add(dgvCoaches);
            pnlGrid.Controls.Add(pnlFilter);
            dgvCoaches.BringToFront();

            split.Controls.Add(pnlEdit, 0, 0);
            split.Controls.Add(pnlGrid, 1, 0);
            tab.Controls.Add(split);
        }

        private Label CreateHeaderLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = _accentCyan
            };
        }

        private Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(185, 190, 215),
                Font = new Font("Segoe UI", 9.5F)
            };
        }

        private Label AddReadOnlyInfoRow(Panel parent, string key, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = key,
                Location = new Point(x, y),
                Size = new Size(120, 22),
                ForeColor = Color.FromArgb(165, 175, 200),
                Font = new Font("Segoe UI", 9.5F)
            });

            var val = new Label
            {
                Text = "-",
                Location = new Point(x + 128, y),
                Size = new Size(255, 22),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            parent.Controls.Add(val);
            return val;
        }

        private TextBox CreateTextBox(int x, int y, int width, int maxLength)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                MaxLength = maxLength,
                BackColor = _inputDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private ComboBox CreateComboBox(int x, int y, int width, ComboBoxStyle style)
        {
            return new ComboBox
            {
                Location = new Point(x, y),
                Width = width,
                DropDownStyle = style,
                BackColor = _inputDark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private NumericUpDown CreateNumeric(int x, int y, int width, decimal min, decimal max, decimal value)
        {
            return new NumericUpDown
            {
                Location = new Point(x, y),
                Width = width,
                Minimum = min,
                Maximum = max,
                Value = value,
                BackColor = _inputDark,
                ForeColor = Color.White
            };
        }

        private Button CreateButton(string text, int x, int y, int w, int h, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private DataGridView CreateStyledGrid()
        {
            return new DataGridView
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
        }

        private void ToggleRegisterRolePanels()
        {
            bool isPlayer = rbRegPlayer.Checked;
            pnlRegPlayer.Visible = isPlayer;
            pnlRegCoach.Visible = !isPlayer;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadTeamDropdowns();
            LoadPlayersGrid();
            LoadCoachesGrid();
        }

        private void LoadTeamDropdowns()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var teams = db.Team
                        .OrderBy(t => t.Team_Name)
                        .Select(t => new ComboItem
                        {
                            Id = t.Team_ID,
                            DisplayText = t.Team_Name + " (" + t.Age_Group + ")"
                        })
                        .ToList();

                    var teamsCopy = teams.Select(t => new ComboItem { Id = t.Id, DisplayText = t.DisplayText }).ToList();

                    cmbRegTeam.DataSource = teams;
                    cmbRegTeam.DisplayMember = "DisplayText";
                    cmbRegTeam.ValueMember = "Id";

                    object prevPlayerTeam = cmbPlayerTeam.SelectedValue;
                    cmbPlayerTeam.DataSource = teamsCopy;
                    cmbPlayerTeam.DisplayMember = "DisplayText";
                    cmbPlayerTeam.ValueMember = "Id";
                    if (prevPlayerTeam != null)
                        cmbPlayerTeam.SelectedValue = prevPlayerTeam;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error loading teams: " + DbErrorHelper.FormatException(ex);
            }
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtRegFullName.Text.Trim();
            string nationalId = txtRegNationalId.Text.Trim();
            string contact = txtRegContact.Text.Trim();
            DateTime dob = dtpRegDob.Value.Date;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(nationalId) ||
                string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Full Name, National ID, and Contact Details are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nationalId.Length != 11 || !nationalId.All(char.IsDigit))
            {
                MessageBox.Show("National ID must be exactly 11 numeric digits.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRegNationalId.Focus();
                return;
            }

            bool isPlayer = rbRegPlayer.Checked;
            if (isPlayer)
            {
                if (cmbRegTeam.SelectedValue == null)
                {
                    MessageBox.Show("Please select a team for the player.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtRegLicence.Text))
                {
                    MessageBox.Show("Please enter a valid Licence Number.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtRegLicence.Focus();
                    return;
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(cmbRegCoachLevel.Text) ||
                    string.IsNullOrWhiteSpace(txtRegSpecialisation.Text))
                {
                    MessageBox.Show("Coaching Level and Specialisation are required for a Coach.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                using (var tx = db.Database.BeginTransaction())
                {
                    var person = new Person
                    {
                        Full_Name = fullName,
                        National_ID = nationalId,
                        Contact_Details = contact,
                        Date_of_Birth = dob,
                        Last_Modified = DateTime.Now
                    };
                    db.Person.Add(person);
                    db.SaveChanges();

                    if (isPlayer)
                    {
                        var player = new Player
                        {
                            Person_ID = person.Person_ID,
                            Team_ID = (int)cmbRegTeam.SelectedValue,
                            Jersey_Number = (int)numRegJersey.Value,
                            Position = cmbRegPosition.SelectedItem.ToString(),
                            Stick_Hand = cmbRegStickHand.SelectedItem.ToString(),
                            Licence_Number = txtRegLicence.Text.Trim(),
                            Medical_Clearance = chkRegMedical.Checked,
                            Last_Modified = DateTime.Now
                        };
                        db.Player.Add(player);
                    }
                    else
                    {
                        var coach = new Coach
                        {
                            Person_ID = person.Person_ID,
                            Coaching_Level = cmbRegCoachLevel.Text.Trim(),
                            Specialisation = txtRegSpecialisation.Text.Trim(),
                            Contract_Start_Date = dtpRegContractStart.Value.Date,
                            Last_Modified = DateTime.Now
                        };
                        db.Coach.Add(coach);
                    }

                    db.SaveChanges();
                    tx.Commit();

                    string roleLabel = isPlayer ? "Player" : "Coach";
                    MessageBox.Show($"{roleLabel} '{fullName}' registered successfully.",
                        "Registration Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    lblStatus.Text = $"Registered new {roleLabel}: {fullName}.";
                    ClearRegisterFields();
                    LoadPlayersGrid();
                    LoadCoachesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to register person:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearRegisterFields()
        {
            txtRegFullName.Clear();
            txtRegNationalId.Clear();
            txtRegContact.Clear();
            dtpRegDob.Value = new DateTime(2008, 1, 1);
            txtRegLicence.Clear();
            numRegJersey.Value = 10;
            chkRegMedical.Checked = true;
            txtRegSpecialisation.Clear();
            dtpRegContractStart.Value = DateTime.Today;
        }

        private void LoadPlayersGrid()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.vw_ActivePlayerRoster.AsQueryable();

                    string search = txtPlayerSearch.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(r =>
                            r.Full_Name.ToLower().Contains(search) ||
                            r.National_ID.ToLower().Contains(search) ||
                            r.Team_Name.ToLower().Contains(search) ||
                            r.Licence_Number.ToLower().Contains(search) ||
                            r.Position.ToLower().Contains(search));
                    }

                    string filter = cmbPlayerClearanceFilter.SelectedItem?.ToString() ?? "All";
                    if (filter == "Cleared")
                        query = query.Where(r => r.Medical_Clearance);
                    else if (filter == "Pending")
                        query = query.Where(r => !r.Medical_Clearance);

                    var list = query
                        .OrderBy(r => r.Full_Name)
                        .Select(r => new
                        {
                            r.Person_ID,
                            Name = r.Full_Name,
                            r.Age,
                            Team = r.Team_Name,
                            Group = r.Age_Group,
                            Jersey = r.Jersey_Number,
                            r.Position,
                            Hand = r.Stick_Hand,
                            Licence = r.Licence_Number,
                            Cleared = r.Medical_Clearance
                        })
                        .ToList();

                    dgvPlayers.DataSource = list;
                    if (dgvPlayers.Columns.Contains("Person_ID"))
                        dgvPlayers.Columns["Person_ID"].Visible = false;

                    lblStatus.Text = $"Loaded {list.Count} player(s).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load players:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvPlayers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int personId = Convert.ToInt32(dgvPlayers.Rows[e.RowIndex].Cells["Person_ID"].Value);
            _selectedPlayerId = personId;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var player = db.Player.Include(p => p.Person).FirstOrDefault(p => p.Person_ID == personId);
                    if (player == null) return;

                    lblPlayerNameVal.Text = player.Person.Full_Name;
                    lblPlayerNatIdVal.Text = player.Person.National_ID;
                    int age = DateTime.Today.Year - player.Person.Date_of_Birth.Year;
                    lblPlayerAgeVal.Text = age.ToString();

                    txtPlayerContact.Text = player.Person.Contact_Details;
                    cmbPlayerTeam.SelectedValue = player.Team_ID;
                    numPlayerJersey.Value = Math.Max(1, Math.Min(99, player.Jersey_Number));
                    cmbPlayerPosition.SelectedItem = player.Position;
                    cmbPlayerStickHand.SelectedItem = player.Stick_Hand;
                    txtPlayerLicence.Text = player.Licence_Number;
                    chkPlayerMedical.Checked = player.Medical_Clearance;

                    lblStatus.Text = $"Editing Player: {player.Person.Full_Name} (#{player.Jersey_Number}).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load player record:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdatePlayer_Click(object sender, EventArgs e)
        {
            if (!_selectedPlayerId.HasValue)
            {
                MessageBox.Show("Please select a player from the table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPlayerContact.Text) ||
                string.IsNullOrWhiteSpace(txtPlayerLicence.Text) ||
                cmbPlayerTeam.SelectedValue == null)
            {
                MessageBox.Show("Contact Details, Team, and Licence Number cannot be empty.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var player = db.Player.Include(p => p.Person).FirstOrDefault(p => p.Person_ID == _selectedPlayerId.Value);
                    if (player == null)
                    {
                        MessageBox.Show("Player record not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    player.Person.Contact_Details = txtPlayerContact.Text.Trim();
                    player.Person.Last_Modified = DateTime.Now;
                    player.Team_ID = (int)cmbPlayerTeam.SelectedValue;
                    player.Jersey_Number = (int)numPlayerJersey.Value;
                    player.Position = cmbPlayerPosition.SelectedItem.ToString();
                    player.Stick_Hand = cmbPlayerStickHand.SelectedItem.ToString();
                    player.Licence_Number = txtPlayerLicence.Text.Trim();
                    player.Medical_Clearance = chkPlayerMedical.Checked;
                    player.Last_Modified = DateTime.Now;

                    db.SaveChanges();

                    MessageBox.Show("Player record updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPlayersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update player:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnToggleClearance_Click(object sender, EventArgs e)
        {
            if (!_selectedPlayerId.HasValue)
            {
                MessageBox.Show("Please select a player from the table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var player = db.Player.Find(_selectedPlayerId.Value);
                    if (player == null) return;

                    player.Medical_Clearance = !player.Medical_Clearance;
                    player.Last_Modified = DateTime.Now;
                    db.SaveChanges();

                    chkPlayerMedical.Checked = player.Medical_Clearance;
                    string stateText = player.Medical_Clearance ? "CLEARED" : "PENDING";
                    lblStatus.Text = $"Medical Clearance updated to {stateText}.";
                    LoadPlayersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to toggle medical clearance:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeletePlayer_Click(object sender, EventArgs e)
        {
            if (!_selectedPlayerId.HasValue)
            {
                MessageBox.Show("Please select a player from the table to delete.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                "Are you sure you want to delete this player and their Person profile?\n\n" +
                "• If other dependent records reference this record, deletion will be blocked (ON DELETE NO ACTION).\n" +
                "• Any assigned equipment will be returned to storage (Player_ID = NULL).",
                "Confirm Delete Player",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var player = db.Player.Find(_selectedPlayerId.Value);
                    var person = db.Person.Find(_selectedPlayerId.Value);
                    if (player == null && person == null) return;

                    if (player != null) db.Player.Remove(player);
                    if (person != null) db.Person.Remove(person);
                    db.SaveChanges();

                    MessageBox.Show("Player deleted. Assigned equipment has been returned to storage.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearPlayerSelection();
                    LoadPlayersGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete player:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPlayerSelection()
        {
            _selectedPlayerId = null;
            lblPlayerNameVal.Text = "-";
            lblPlayerNatIdVal.Text = "-";
            lblPlayerAgeVal.Text = "-";
            txtPlayerContact.Clear();
            txtPlayerLicence.Clear();
            numPlayerJersey.Value = 10;
            chkPlayerMedical.Checked = false;
            lblStatus.Text = "Player selection cleared.";
        }

        private void LoadCoachesGrid()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.Coach.Include(c => c.Person).AsQueryable();

                    string search = txtCoachSearch.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(c =>
                            c.Person.Full_Name.ToLower().Contains(search) ||
                            c.Person.National_ID.ToLower().Contains(search) ||
                            c.Coaching_Level.ToLower().Contains(search) ||
                            c.Specialisation.ToLower().Contains(search));
                    }

                    var list = query
                        .OrderBy(c => c.Person.Full_Name)
                        .Select(c => new
                        {
                            c.Person_ID,
                            Name = c.Person.Full_Name,
                            National_ID = c.Person.National_ID,
                            Contact = c.Person.Contact_Details,
                            Level = c.Coaching_Level,
                            c.Specialisation,
                            Contract_Start = c.Contract_Start_Date,
                            c.Last_Modified
                        })
                        .ToList();

                    dgvCoaches.DataSource = list;
                    if (dgvCoaches.Columns.Contains("Person_ID"))
                        dgvCoaches.Columns["Person_ID"].Visible = false;

                    lblStatus.Text = $"Loaded {list.Count} coach(es).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load coaches:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCoaches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int personId = Convert.ToInt32(dgvCoaches.Rows[e.RowIndex].Cells["Person_ID"].Value);
            _selectedCoachId = personId;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var coach = db.Coach.Include(c => c.Person).FirstOrDefault(c => c.Person_ID == personId);
                    if (coach == null) return;

                    lblCoachNameVal.Text = coach.Person.Full_Name;
                    lblCoachNatIdVal.Text = coach.Person.National_ID;
                    txtCoachContact.Text = coach.Person.Contact_Details;
                    cmbCoachLevel.Text = coach.Coaching_Level;
                    txtCoachSpecialisation.Text = coach.Specialisation;
                    dtpCoachContractStart.Value = coach.Contract_Start_Date;

                    lblStatus.Text = $"Editing Coach: {coach.Person.Full_Name}.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load coach details:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateCoach_Click(object sender, EventArgs e)
        {
            if (!_selectedCoachId.HasValue)
            {
                MessageBox.Show("Please select a coach from the table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtCoachContact.Text) ||
                string.IsNullOrWhiteSpace(cmbCoachLevel.Text) ||
                string.IsNullOrWhiteSpace(txtCoachSpecialisation.Text))
            {
                MessageBox.Show("Contact, Coaching Level, and Specialisation cannot be empty.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var coach = db.Coach.Include(c => c.Person).FirstOrDefault(c => c.Person_ID == _selectedCoachId.Value);
                    if (coach == null) return;

                    coach.Person.Contact_Details = txtCoachContact.Text.Trim();
                    coach.Person.Last_Modified = DateTime.Now;
                    coach.Coaching_Level = cmbCoachLevel.Text.Trim();
                    coach.Specialisation = txtCoachSpecialisation.Text.Trim();
                    coach.Contract_Start_Date = dtpCoachContractStart.Value.Date;
                    coach.Last_Modified = DateTime.Now;

                    db.SaveChanges();

                    MessageBox.Show("Coach record updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadCoachesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update coach:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteCoach_Click(object sender, EventArgs e)
        {
            if (!_selectedCoachId.HasValue)
            {
                MessageBox.Show("Please select a coach from the table to delete.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    int sessionCount = db.Training_Session.Count(ts => ts.Coach_ID == _selectedCoachId.Value);
                    if (sessionCount > 0)
                    {
                        MessageBox.Show(
                            $"Deletion blocked (ON DELETE NO ACTION): Cannot delete this coach because they are assigned to {sessionCount} training session(s).\n\n" +
                            "Please reassign or delete those training sessions first.",
                            "Referential Integrity Guard",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    var confirm = MessageBox.Show(
                        "Are you sure you want to delete this coach and their Person record?\n\n" +
                        "If dependent records exist, deletion will be blocked (ON DELETE NO ACTION).",
                        "Confirm Delete Coach",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes) return;

                    var coach = db.Coach.Find(_selectedCoachId.Value);
                    var person = db.Person.Find(_selectedCoachId.Value);
                    if (coach == null && person == null) return;

                    if (coach != null) db.Coach.Remove(coach);
                    if (person != null) db.Person.Remove(person);
                    db.SaveChanges();

                    MessageBox.Show("Coach deleted successfully.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearCoachSelection();
                    LoadCoachesGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete coach:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearCoachSelection()
        {
            _selectedCoachId = null;
            lblCoachNameVal.Text = "-";
            lblCoachNatIdVal.Text = "-";
            txtCoachContact.Clear();
            cmbCoachLevel.Text = string.Empty;
            txtCoachSpecialisation.Clear();
            dtpCoachContractStart.Value = DateTime.Today;
            lblStatus.Text = "Coach selection cleared.";
        }
    }
}
