using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class ManageTeamsRinksForm : Form
    {
        private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
        private readonly Color _panelDark = Color.FromArgb(25, 25, 45);
        private readonly Color _inputDark = Color.FromArgb(40, 40, 65);
        private readonly Color _accentCyan = Color.FromArgb(0, 200, 255);

        private TabControl tabControl;
        private Label lblStatus;

        // Tab 0: Teams
        private int? _selectedTeamId = null;
        private TextBox txtTeamName;
        private ComboBox cmbAgeGroup;
        private ComboBox cmbDivision;
        private TextBox txtTeamSearch;
        private DataGridView dgvTeams;

        // Tab 1: Ice Rinks
        private int? _selectedRinkId = null;
        private TextBox txtArenaName;
        private TextBox txtRinkSize;
        private NumericUpDown numCapacity;
        private NumericUpDown numHourlyCost;
        private TextBox txtRinkSearch;
        private DataGridView dgvRinks;

        public ManageTeamsRinksForm() : this(0)
        {
        }

        public ManageTeamsRinksForm(int initialTabIndex)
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

            this.Text = "PuckMaster - Manage Teams & Ice Rinks";
            this.Size = new Size(1140, 720);
            this.MinimumSize = new Size(980, 640);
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
                Padding = new Point(16, 6)
            };

            var tabTeams = new TabPage("Teams") { BackColor = _bgDark, ForeColor = Color.White };
            var tabRinks = new TabPage("Ice Rinks") { BackColor = _bgDark, ForeColor = Color.White };

            BuildTeamsTab(tabTeams);
            BuildRinksTab(tabRinks);

            tabControl.TabPages.AddRange(new[] { tabTeams, tabRinks });
            this.Controls.Add(tabControl);
            tabControl.BringToFront();

            this.ResumeLayout(false);
        }

        private void BuildTeamsTab(TabPage tab)
        {
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14),
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 405F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlInput = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(18), Margin = new Padding(0, 0, 12, 0) };
            pnlInput.Controls.Add(CreateHeaderLabel("Team Details", 18, 16));

            int y = 66;
            pnlInput.Controls.Add(CreateFieldLabel("Team Name:", 18, y));
            txtTeamName = CreateTextBox(135, y - 2, 235, 100);
            pnlInput.Controls.Add(txtTeamName);
            y += 46;

            pnlInput.Controls.Add(CreateFieldLabel("Age Group:", 18, y));
            cmbAgeGroup = CreateComboBox(135, y - 2, 235, ComboBoxStyle.DropDownList);
            cmbAgeGroup.Items.AddRange(new object[] { "U12", "U14", "U16", "U18", "Senior" });
            cmbAgeGroup.SelectedIndex = 1;
            pnlInput.Controls.Add(cmbAgeGroup);
            y += 46;

            pnlInput.Controls.Add(CreateFieldLabel("Division:", 18, y));
            cmbDivision = CreateComboBox(135, y - 2, 235, ComboBoxStyle.DropDown);
            cmbDivision.Items.AddRange(new object[] { "1. Lig", "2. Lig", "Süper Lig" });
            cmbDivision.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbDivision);
            y += 56;

            var btnAddTeam = CreateButton("Add Team", 18, y, 170, 38, Color.FromArgb(0, 180, 100));
            btnAddTeam.Click += BtnAddTeam_Click;
            pnlInput.Controls.Add(btnAddTeam);

            var btnUpdateTeam = CreateButton("Update Team", 198, y, 172, 38, Color.FromArgb(0, 140, 220));
            btnUpdateTeam.Click += BtnUpdateTeam_Click;
            pnlInput.Controls.Add(btnUpdateTeam);
            y += 48;

            var btnDeleteTeam = CreateButton("Delete Team", 18, y, 170, 38, Color.FromArgb(215, 55, 55));
            btnDeleteTeam.Click += BtnDeleteTeam_Click;
            pnlInput.Controls.Add(btnDeleteTeam);

            var btnClearTeam = CreateButton("Clear", 198, y, 172, 38, Color.FromArgb(100, 100, 130));
            btnClearTeam.Click += (s, e) => ClearTeamForm();
            pnlInput.Controls.Add(btnClearTeam);
            y += 60;

            pnlInput.Controls.Add(new Label
            {
                Text = "Referential Integrity (NO ACTION): A team cannot be deleted while it still has assigned players or scheduled training sessions.",
                Location = new Point(18, y),
                Size = new Size(352, 68),
                BackColor = Color.FromArgb(45, 32, 42),
                ForeColor = Color.FromArgb(255, 190, 180),
                Font = new Font("Segoe UI", 8.8F),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(12) };
            var pnlSearch = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent };
            pnlSearch.Controls.Add(CreateFieldLabel("Search:", 4, 8));
            txtTeamSearch = CreateTextBox(68, 5, 250, 100);
            txtTeamSearch.TextChanged += (s, e) => LoadTeamsGrid();
            pnlSearch.Controls.Add(txtTeamSearch);

            dgvTeams = CreateStyledGrid();
            dgvTeams.CellClick += DgvTeams_CellClick;

            pnlGrid.Controls.Add(dgvTeams);
            pnlGrid.Controls.Add(pnlSearch);
            dgvTeams.BringToFront();

            split.Controls.Add(pnlInput, 0, 0);
            split.Controls.Add(pnlGrid, 1, 0);
            tab.Controls.Add(split);
        }

        private void BuildRinksTab(TabPage tab)
        {
            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14),
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 405F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlInput = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(18), Margin = new Padding(0, 0, 12, 0) };
            pnlInput.Controls.Add(CreateHeaderLabel("Ice Rink Details", 18, 16));

            int y = 66;
            pnlInput.Controls.Add(CreateFieldLabel("Arena Name:", 18, y));
            txtArenaName = CreateTextBox(145, y - 2, 225, 100);
            pnlInput.Controls.Add(txtArenaName);
            y += 46;

            pnlInput.Controls.Add(CreateFieldLabel("Size of Rink:", 18, y));
            txtRinkSize = CreateTextBox(145, y - 2, 225, 30);
            txtRinkSize.Text = "60x30m";
            pnlInput.Controls.Add(txtRinkSize);
            y += 46;

            pnlInput.Controls.Add(CreateFieldLabel("Capacity (> 0):", 18, y));
            numCapacity = new NumericUpDown
            {
                Location = new Point(145, y - 2),
                Width = 140,
                Minimum = 1,
                Maximum = 50000,
                Value = 2000,
                BackColor = _inputDark,
                ForeColor = Color.White
            };
            pnlInput.Controls.Add(numCapacity);
            y += 46;

            pnlInput.Controls.Add(CreateFieldLabel("Cost / Hour:", 18, y));
            numHourlyCost = new NumericUpDown
            {
                Location = new Point(145, y - 2),
                Width = 140,
                Minimum = 0,
                Maximum = 100000,
                DecimalPlaces = 2,
                Increment = 50,
                Value = 1500,
                BackColor = _inputDark,
                ForeColor = Color.White
            };
            pnlInput.Controls.Add(numHourlyCost);
            y += 56;

            var btnAddRink = CreateButton("Add Rink", 18, y, 170, 38, Color.FromArgb(0, 180, 100));
            btnAddRink.Click += BtnAddRink_Click;
            pnlInput.Controls.Add(btnAddRink);

            var btnUpdateRink = CreateButton("Update Rink", 198, y, 172, 38, Color.FromArgb(0, 140, 220));
            btnUpdateRink.Click += BtnUpdateRink_Click;
            pnlInput.Controls.Add(btnUpdateRink);
            y += 48;

            var btnDeleteRink = CreateButton("Delete Rink", 18, y, 170, 38, Color.FromArgb(215, 55, 55));
            btnDeleteRink.Click += BtnDeleteRink_Click;
            pnlInput.Controls.Add(btnDeleteRink);

            var btnClearRink = CreateButton("Clear", 198, y, 172, 38, Color.FromArgb(100, 100, 130));
            btnClearRink.Click += (s, e) => ClearRinkForm();
            pnlInput.Controls.Add(btnClearRink);
            y += 60;

            pnlInput.Controls.Add(new Label
            {
                Text = "Referential Integrity (NO ACTION): An ice rink cannot be deleted while it still has scheduled training sessions.",
                Location = new Point(18, y),
                Size = new Size(352, 68),
                BackColor = Color.FromArgb(45, 32, 42),
                ForeColor = Color.FromArgb(255, 190, 180),
                Font = new Font("Segoe UI", 8.8F),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.MiddleLeft
            });

            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(12) };
            var pnlSearch = new Panel { Dock = DockStyle.Top, Height = 42, BackColor = Color.Transparent };
            pnlSearch.Controls.Add(CreateFieldLabel("Search:", 4, 8));
            txtRinkSearch = CreateTextBox(68, 5, 250, 100);
            txtRinkSearch.TextChanged += (s, e) => LoadRinksGrid();
            pnlSearch.Controls.Add(txtRinkSearch);

            dgvRinks = CreateStyledGrid();
            dgvRinks.CellClick += DgvRinks_CellClick;

            pnlGrid.Controls.Add(dgvRinks);
            pnlGrid.Controls.Add(pnlSearch);
            dgvRinks.BringToFront();

            split.Controls.Add(pnlInput, 0, 0);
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadTeamsGrid();
            LoadRinksGrid();
        }

        private void LoadTeamsGrid()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.Team.AsQueryable();
                    string search = txtTeamSearch.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(t =>
                            t.Team_Name.ToLower().Contains(search) ||
                            t.Age_Group.ToLower().Contains(search) ||
                            t.Division.ToLower().Contains(search));
                    }

                    var list = query
                        .OrderBy(t => t.Team_Name)
                        .Select(t => new
                        {
                            t.Team_ID,
                            Team_Name = t.Team_Name,
                            Age_Group = t.Age_Group,
                            t.Division,
                            Players = t.Player.Count(),
                            Sessions = t.Training_Session.Count(),
                            t.Last_Modified
                        })
                        .ToList();

                    dgvTeams.DataSource = list;
                    if (dgvTeams.Columns.Contains("Team_ID"))
                        dgvTeams.Columns["Team_ID"].Visible = false;

                    lblStatus.Text = $"Loaded {list.Count} team(s).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load teams:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTeams_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int teamId = Convert.ToInt32(dgvTeams.Rows[e.RowIndex].Cells["Team_ID"].Value);
            _selectedTeamId = teamId;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var team = db.Team.Find(teamId);
                    if (team == null) return;

                    txtTeamName.Text = team.Team_Name;
                    cmbAgeGroup.SelectedItem = team.Age_Group;
                    cmbDivision.Text = team.Division;
                    lblStatus.Text = $"Editing Team: {team.Team_Name}.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load selected team:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddTeam_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTeamName.Text) ||
                cmbAgeGroup.SelectedItem == null ||
                string.IsNullOrWhiteSpace(cmbDivision.Text))
            {
                MessageBox.Show("Team Name, Age Group, and Division are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var team = new Team
                    {
                        Team_Name = txtTeamName.Text.Trim(),
                        Age_Group = cmbAgeGroup.SelectedItem.ToString(),
                        Division = cmbDivision.Text.Trim(),
                        Last_Modified = DateTime.Now
                    };
                    db.Team.Add(team);
                    db.SaveChanges();

                    MessageBox.Show("Team added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTeamForm();
                    LoadTeamsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add team:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateTeam_Click(object sender, EventArgs e)
        {
            if (!_selectedTeamId.HasValue)
            {
                MessageBox.Show("Please select a team from the table to update.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTeamName.Text) ||
                cmbAgeGroup.SelectedItem == null ||
                string.IsNullOrWhiteSpace(cmbDivision.Text))
            {
                MessageBox.Show("Team Name, Age Group, and Division are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var team = db.Team.Find(_selectedTeamId.Value);
                    if (team == null) return;

                    team.Team_Name = txtTeamName.Text.Trim();
                    team.Age_Group = cmbAgeGroup.SelectedItem.ToString();
                    team.Division = cmbDivision.Text.Trim();
                    team.Last_Modified = DateTime.Now;

                    db.SaveChanges();

                    MessageBox.Show("Team updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTeamForm();
                    LoadTeamsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update team:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteTeam_Click(object sender, EventArgs e)
        {
            if (!_selectedTeamId.HasValue)
            {
                MessageBox.Show("Please select a team from the table to delete.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var team = db.Team.Find(_selectedTeamId.Value);
                    if (team == null) return;

                    int playerCount = db.Player.Count(p => p.Team_ID == team.Team_ID);
                    int sessionCount = db.Training_Session.Count(ts => ts.Team_ID == team.Team_ID);

                    if (playerCount > 0 || sessionCount > 0)
                    {
                        MessageBox.Show(
                            $"Deletion blocked (ON DELETE NO ACTION): Team '{team.Team_Name}' still has " +
                            $"{playerCount} player(s) and {sessionCount} training session(s).\n\n" +
                            "Please reassign or remove all dependent records first.",
                            "Referential Integrity Guard",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    var confirm = MessageBox.Show(
                        $"Are you sure you want to delete team '{team.Team_Name}'?\n\n" +
                        "If dependent records exist, deletion will be blocked (ON DELETE NO ACTION).",
                        "Confirm Delete Team",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes) return;

                    db.Team.Remove(team);
                    db.SaveChanges();

                    MessageBox.Show("Team deleted successfully.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearTeamForm();
                    LoadTeamsGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete team:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearTeamForm()
        {
            _selectedTeamId = null;
            txtTeamName.Clear();
            cmbAgeGroup.SelectedIndex = 1;
            if (cmbDivision.Items.Count > 0) cmbDivision.SelectedIndex = 0;
            lblStatus.Text = "Team form cleared.";
        }

        private void LoadRinksGrid()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.Ice_Rink.AsQueryable();
                    string search = txtRinkSearch.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(r =>
                            r.Arena_Name.ToLower().Contains(search) ||
                            r.Size_of_Rink.ToLower().Contains(search));
                    }

                    var list = query
                        .OrderBy(r => r.Arena_Name)
                        .Select(r => new
                        {
                            r.Rink_ID,
                            Arena = r.Arena_Name,
                            Dimensions = r.Size_of_Rink,
                            r.Capacity,
                            Cost_Per_Hour = r.Cost_Per_Hour,
                            Sessions = r.Training_Session.Count(),
                            r.Last_Modified
                        })
                        .ToList();

                    dgvRinks.DataSource = list;
                    if (dgvRinks.Columns.Contains("Rink_ID"))
                        dgvRinks.Columns["Rink_ID"].Visible = false;

                    lblStatus.Text = $"Loaded {list.Count} ice rink(s).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load ice rinks:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvRinks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int rinkId = Convert.ToInt32(dgvRinks.Rows[e.RowIndex].Cells["Rink_ID"].Value);
            _selectedRinkId = rinkId;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var rink = db.Ice_Rink.Find(rinkId);
                    if (rink == null) return;

                    txtArenaName.Text = rink.Arena_Name;
                    txtRinkSize.Text = rink.Size_of_Rink;
                    numCapacity.Value = Math.Max(1, Math.Min(numCapacity.Maximum, rink.Capacity));
                    numHourlyCost.Value = Math.Max(0, Math.Min(numHourlyCost.Maximum, rink.Cost_Per_Hour));

                    lblStatus.Text = $"Editing Ice Rink: {rink.Arena_Name}.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load selected rink:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddRink_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArenaName.Text) || string.IsNullOrWhiteSpace(txtRinkSize.Text))
            {
                MessageBox.Show("Arena Name and Size of Rink are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var rink = new Ice_Rink
                    {
                        Arena_Name = txtArenaName.Text.Trim(),
                        Size_of_Rink = txtRinkSize.Text.Trim(),
                        Capacity = (int)numCapacity.Value,
                        Cost_Per_Hour = numHourlyCost.Value,
                        Last_Modified = DateTime.Now
                    };
                    db.Ice_Rink.Add(rink);
                    db.SaveChanges();

                    MessageBox.Show("Ice rink added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearRinkForm();
                    LoadRinksGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add ice rink:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateRink_Click(object sender, EventArgs e)
        {
            if (!_selectedRinkId.HasValue)
            {
                MessageBox.Show("Please select an ice rink from the table to update.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtArenaName.Text) || string.IsNullOrWhiteSpace(txtRinkSize.Text))
            {
                MessageBox.Show("Arena Name and Size of Rink are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var rink = db.Ice_Rink.Find(_selectedRinkId.Value);
                    if (rink == null) return;

                    rink.Arena_Name = txtArenaName.Text.Trim();
                    rink.Size_of_Rink = txtRinkSize.Text.Trim();
                    rink.Capacity = (int)numCapacity.Value;
                    rink.Cost_Per_Hour = numHourlyCost.Value;
                    rink.Last_Modified = DateTime.Now;

                    db.SaveChanges();

                    MessageBox.Show("Ice rink updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearRinkForm();
                    LoadRinksGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update ice rink:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteRink_Click(object sender, EventArgs e)
        {
            if (!_selectedRinkId.HasValue)
            {
                MessageBox.Show("Please select an ice rink from the table to delete.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var rink = db.Ice_Rink.Find(_selectedRinkId.Value);
                    if (rink == null) return;

                    int sessionCount = db.Training_Session.Count(ts => ts.Rink_ID == rink.Rink_ID);

                    if (sessionCount > 0)
                    {
                        MessageBox.Show(
                            $"Deletion blocked (ON DELETE NO ACTION): Ice rink '{rink.Arena_Name}' still has " +
                            $"{sessionCount} scheduled training session(s).\n\n" +
                            "Please remove or move those sessions first.",
                            "Referential Integrity Guard",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                        return;
                    }

                    var confirm = MessageBox.Show(
                        $"Are you sure you want to delete ice rink '{rink.Arena_Name}'?\n\n" +
                        "If dependent records exist, deletion will be blocked (ON DELETE NO ACTION).",
                        "Confirm Delete Ice Rink",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (confirm != DialogResult.Yes) return;

                    db.Ice_Rink.Remove(rink);
                    db.SaveChanges();

                    MessageBox.Show("Ice rink deleted successfully.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearRinkForm();
                    LoadRinksGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete ice rink:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearRinkForm()
        {
            _selectedRinkId = null;
            txtArenaName.Clear();
            txtRinkSize.Text = "60x30m";
            numCapacity.Value = 2000;
            numHourlyCost.Value = 1500;
            lblStatus.Text = "Ice rink form cleared.";
        }
    }
}
