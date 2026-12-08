using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class PresetQueriesSqlForm : Form
    {
        private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
        private readonly Color _panelDark = Color.FromArgb(25, 25, 45);
        private readonly Color _inputDark = Color.FromArgb(40, 40, 65);
        private readonly Color _accentCyan = Color.FromArgb(0, 200, 255);

        private readonly string _presetsFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "preset_queries.json");

        private List<PresetQueryItem> _presets = new List<PresetQueryItem>();

        private TabControl tabControl;
        private TabPage tabPresets;
        private TabPage tabSqlConsole;
        private Label lblStatus;

        // Tab 1: Preset Reports
        private ListBox lstPresets;
        private TextBox txtPresetName;
        private TextBox txtPresetDesc;
        private TextBox txtPresetSql;
        private DataGridView dgvPresetResults;

        // Tab 2: Admin Run SQL Commands
        private RichTextBox rtbSqlCommand;
        private TextBox txtQuickPresetName;
        private DataGridView dgvSqlResults;

        public int VisibleTabCount => tabControl.TabCount;

        public PresetQueriesSqlForm() : this(0)
        {
        }

        public PresetQueriesSqlForm(int initialTabIndex)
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

            this.Text = SessionManager.IsAdmin
                ? "PuckMaster - Preset Reports & Admin SQL Console"
                : "PuckMaster - Preset Reports";
            this.Size = new Size(1240, 790);
            this.MinimumSize = new Size(1040, 660);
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

            tabPresets = new TabPage("Preset Reports") { BackColor = _bgDark, ForeColor = Color.White };
            BuildPresetsTab(tabPresets);
            tabControl.TabPages.Add(tabPresets);

            if (SessionManager.IsAdmin)
            {
                tabSqlConsole = new TabPage("Run SQL Commands (Admin)") { BackColor = _bgDark, ForeColor = Color.White };
                BuildSqlConsoleTab(tabSqlConsole);
                tabControl.TabPages.Add(tabSqlConsole);
            }

            this.Controls.Add(tabControl);
            tabControl.BringToFront();

            this.ResumeLayout(false);
        }

        private void BuildPresetsTab(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12),
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 305F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Top: Left list + Right editor
            var topSplit = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 10),
                BackColor = Color.Transparent
            };
            topSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            topSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            topSplit.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Left: Preset List + Action Buttons
            var pnlList = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(12), Margin = new Padding(0, 0, 10, 0) };
            var lblListTitle = new Label
            {
                Text = "Saved & Built-in Reports",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _accentCyan
            };

            lstPresets = new ListBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5F),
                IntegralHeight = false
            };
            lstPresets.SelectedIndexChanged += LstPresets_SelectedIndexChanged;
            lstPresets.DoubleClick += (s, e) => RunSelectedPreset();

            var pnlListButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 44,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 6, 0, 0)
            };

            var btnRunPreset = CreateFlowButton("Run Report", 125, Color.FromArgb(0, 175, 110));
            btnRunPreset.Click += (s, e) => RunSelectedPreset();

            var btnDeletePreset = CreateFlowButton("Delete Selected", 145, Color.FromArgb(215, 55, 55));
            btnDeletePreset.Click += BtnDeletePreset_Click;

            var btnResetPresets = CreateFlowButton("Reset Defaults", 130, Color.FromArgb(95, 100, 130));
            btnResetPresets.Click += BtnResetPresets_Click;

            pnlListButtons.Controls.AddRange(new Control[] { btnRunPreset, btnDeletePreset, btnResetPresets });
            pnlList.Controls.Add(lstPresets);
            pnlList.Controls.Add(pnlListButtons);
            pnlList.Controls.Add(lblListTitle);
            lstPresets.BringToFront();

            // Right: Preset Definition / Add Editor
            var pnlEditor = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(14) };
            pnlEditor.Controls.Add(new Label
            {
                Text = "View / Add Preset Report (Read-Only SELECT)",
                Location = new Point(14, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = _accentCyan
            });

            pnlEditor.Controls.Add(CreateLabel("Name:", 14, 44));
            txtPresetName = CreateTextBox(98, 41, 240, 80);
            pnlEditor.Controls.Add(txtPresetName);

            pnlEditor.Controls.Add(CreateLabel("Description:", 352, 44));
            txtPresetDesc = CreateTextBox(436, 41, 230, 160);
            pnlEditor.Controls.Add(txtPresetDesc);

            pnlEditor.Controls.Add(CreateLabel("SQL Query:", 14, 78));
            txtPresetSql = new TextBox
            {
                Location = new Point(14, 102),
                Size = new Size(652, 135),
                Multiline = true,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                Font = new Font("Consolas", 9.5F),
                BackColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.FromArgb(220, 240, 255),
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlEditor.Controls.Add(txtPresetSql);

            var btnSavePreset = CreateButton("Add / Save Preset", 14, 246, 175, 34, Color.FromArgb(0, 140, 220));
            btnSavePreset.Click += BtnSavePreset_Click;
            pnlEditor.Controls.Add(btnSavePreset);

            var btnClearEditor = CreateButton("Clear Editor", 198, 246, 130, 34, Color.FromArgb(100, 100, 130));
            btnClearEditor.Click += (s, e) => ClearPresetEditor();
            pnlEditor.Controls.Add(btnClearEditor);

            topSplit.Controls.Add(pnlList, 0, 0);
            topSplit.Controls.Add(pnlEditor, 1, 0);

            // Bottom: Results Grid
            var pnlResults = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(10) };
            dgvPresetResults = CreateStyledGrid();
            pnlResults.Controls.Add(dgvPresetResults);

            layout.Controls.Add(topSplit, 0, 0);
            layout.Controls.Add(pnlResults, 0, 1);
            tab.Controls.Add(layout);
        }

        private void BuildSqlConsoleTab(TabPage tab)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(12),
                BackColor = Color.Transparent
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 275F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var pnlConsole = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(14), Margin = new Padding(0, 0, 0, 10) };

            var lblConsoleTitle = new Label
            {
                Text = "Administrator SQL Command Console (SELECT / INSERT / UPDATE / DELETE)",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 180, 0)
            };

            rtbSqlCommand = new RichTextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Consolas", 10.5F),
                BackColor = Color.FromArgb(20, 20, 38),
                ForeColor = Color.FromArgb(220, 245, 255),
                BorderStyle = BorderStyle.FixedSingle,
                AcceptsTab = true,
                WordWrap = false,
                Text = "-- Enter a SQL query or DML command below\r\nSELECT TOP 20 * FROM vw_ActivePlayerRoster ORDER BY Team_Name, Jersey_Number;"
            };

            var pnlActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };

            var btnExecute = CreateFlowButton("Execute SQL", 145, Color.FromArgb(0, 175, 110));
            btnExecute.Click += BtnExecuteSql_Click;

            var btnClearSql = CreateFlowButton("Clear", 95, Color.FromArgb(100, 100, 130));
            btnClearSql.Click += (s, e) => rtbSqlCommand.Clear();

            var lblQuickName = new Label
            {
                Text = "Preset Name:",
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 195, 220),
                Margin = new Padding(20, 8, 6, 0)
            };

            txtQuickPresetName = new TextBox
            {
                Width = 220,
                MaxLength = 80,
                BackColor = _inputDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 5, 8, 0)
            };

            var btnSaveAsPreset = CreateFlowButton("Save as Preset Report", 190, Color.FromArgb(0, 140, 220));
            btnSaveAsPreset.Click += BtnSaveAsPreset_Click;

            pnlActions.Controls.AddRange(new Control[]
            {
                btnExecute, btnClearSql, lblQuickName, txtQuickPresetName, btnSaveAsPreset
            });

            pnlConsole.Controls.Add(rtbSqlCommand);
            pnlConsole.Controls.Add(pnlActions);
            pnlConsole.Controls.Add(lblConsoleTitle);
            rtbSqlCommand.BringToFront();

            var pnlResults = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(10) };
            dgvSqlResults = CreateStyledGrid();
            pnlResults.Controls.Add(dgvSqlResults);

            layout.Controls.Add(pnlConsole, 0, 0);
            layout.Controls.Add(pnlResults, 0, 1);
            tab.Controls.Add(layout);
        }

        private Label CreateLabel(string text, int x, int y)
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

        private Button CreateFlowButton(string text, int width, Color bg)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 34),
                FlatStyle = FlatStyle.Flat,
                BackColor = bg,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 8, 0)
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
            LoadPresetsFromStorage();
            BindPresetList();
            if (lstPresets.Items.Count > 0)
            {
                lstPresets.SelectedIndex = 0;
                RunSelectedPreset();
            }
        }

        public static List<PresetQueryItem> GetBuiltInPresets()
        {
            return new List<PresetQueryItem>
            {
                new PresetQueryItem
                {
                    Name = "Active Player Roster",
                    Description = "Queries vw_ActivePlayerRoster with dynamically calculated player Age.",
                    IsBuiltIn = true,
                    SqlQuery =
                        "SELECT Person_ID, National_ID, Full_Name, Age, Jersey_Number, Position, Stick_Hand, Licence_Number, Medical_Clearance, Team_Name, Age_Group, Division\r\n" +
                        "FROM vw_ActivePlayerRoster\r\n" +
                        "ORDER BY Team_Name, Jersey_Number;"
                },
                new PresetQueryItem
                {
                    Name = "Full Training Schedule",
                    Description = "Queries vw_TrainingScheduleDetails joining Ice_Rink, Team, Coach, and Person.",
                    IsBuiltIn = true,
                    SqlQuery =
                        "SELECT Training_Date, Start_Time, End_Time, Training_Title, Training_Type, Arena_Name, Cost_Per_Hour, Team_Name, Coach_Name, Coaching_Level\r\n" +
                        "FROM vw_TrainingScheduleDetails\r\n" +
                        "ORDER BY Training_Date, Start_Time;"
                },
                new PresetQueryItem
                {
                    Name = "Players Without Medical Clearance",
                    Description = "Lists all athletes currently lacking valid Medical Clearance (Medical_Clearance = 0).",
                    IsBuiltIn = true,
                    SqlQuery =
                        "SELECT p.Person_ID, p.Full_Name, p.Contact_Details, pl.Jersey_Number, pl.Position, pl.Licence_Number, t.Team_Name, t.Age_Group, t.Division\r\n" +
                        "FROM Player pl\r\n" +
                        "INNER JOIN Person p ON pl.Person_ID = p.Person_ID\r\n" +
                        "INNER JOIN Team t ON pl.Team_ID = t.Team_ID\r\n" +
                        "WHERE pl.Medical_Clearance = 0\r\n" +
                        "ORDER BY t.Team_Name, p.Full_Name;"
                },
                new PresetQueryItem
                {
                    Name = "Rink Utilization & Cost Summary",
                    Description = "Aggregates total scheduled sessions, hours, and hourly facility cost per ice rink.",
                    IsBuiltIn = true,
                    SqlQuery =
                        "SELECT\r\n" +
                        "    ir.Rink_ID,\r\n" +
                        "    ir.Arena_Name,\r\n" +
                        "    ir.Size_of_Rink,\r\n" +
                        "    ir.Cost_Per_Hour,\r\n" +
                        "    COUNT(ts.Start_Time) AS Total_Sessions,\r\n" +
                        "    CAST(ISNULL(SUM(DATEDIFF(MINUTE, ts.Start_Time, ts.End_Time)) / 60.0, 0) AS DECIMAL(10,2)) AS Total_Hours,\r\n" +
                        "    CAST(ISNULL(SUM(DATEDIFF(MINUTE, ts.Start_Time, ts.End_Time)) / 60.0 * ir.Cost_Per_Hour, 0) AS DECIMAL(12,2)) AS Total_Cost\r\n" +
                        "FROM Ice_Rink ir\r\n" +
                        "LEFT JOIN Training_Session ts ON ir.Rink_ID = ts.Rink_ID\r\n" +
                        "GROUP BY ir.Rink_ID, ir.Arena_Name, ir.Size_of_Rink, ir.Cost_Per_Hour\r\n" +
                        "ORDER BY Total_Cost DESC;"
                },
                new PresetQueryItem
                {
                    Name = "Equipment Assignment & Condition Summary",
                    Description = "Joins Equipment, Player, Person, and Team to display gear condition and checkout status.",
                    IsBuiltIn = true,
                    SqlQuery =
                        "SELECT\r\n" +
                        "    e.Serial_Number,\r\n" +
                        "    e.Equipment_Type,\r\n" +
                        "    e.Condition,\r\n" +
                        "    e.Purchase_Date,\r\n" +
                        "    CASE WHEN e.Player_ID IS NULL THEN 'In Storage' ELSE 'Assigned' END AS Status,\r\n" +
                        "    ISNULL(p.Full_Name, 'Unassigned (Storage)') AS Assigned_Player,\r\n" +
                        "    ISNULL(t.Team_Name, '-') AS Team_Name\r\n" +
                        "FROM Equipment e\r\n" +
                        "LEFT JOIN Player pl ON e.Player_ID = pl.Person_ID\r\n" +
                        "LEFT JOIN Person p ON pl.Person_ID = p.Person_ID\r\n" +
                        "LEFT JOIN Team t ON pl.Team_ID = t.Team_ID\r\n" +
                        "ORDER BY Status, e.Equipment_Type, e.Serial_Number;"
                }
            };
        }

        private void LoadPresetsFromStorage()
        {
            try
            {
                if (File.Exists(_presetsFilePath))
                {
                    var serializer = new DataContractJsonSerializer(typeof(List<PresetQueryItem>));
                    using (var fs = File.OpenRead(_presetsFilePath))
                    {
                        var loaded = serializer.ReadObject(fs) as List<PresetQueryItem>;
                        if (loaded != null && loaded.Count > 0)
                        {
                            _presets = loaded;
                            return;
                        }
                    }
                }
            }
            catch
            {
                // Fall back to built-in defaults if JSON file is corrupted
            }

            _presets = GetBuiltInPresets();
            SavePresetsToStorage();
        }

        private void SavePresetsToStorage()
        {
            try
            {
                var serializer = new DataContractJsonSerializer(typeof(List<PresetQueryItem>));
                using (var fs = File.Create(_presetsFilePath))
                {
                    serializer.WriteObject(fs, _presets);
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Warning: Could not persist preset_queries.json: " + ex.Message;
            }
        }

        private void BindPresetList()
        {
            int prevIdx = lstPresets.SelectedIndex;
            lstPresets.DataSource = null;
            lstPresets.DataSource = _presets;
            if (prevIdx >= 0 && prevIdx < lstPresets.Items.Count)
                lstPresets.SelectedIndex = prevIdx;
        }

        private void LstPresets_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstPresets.SelectedItem is PresetQueryItem item)
            {
                txtPresetName.Text = item.Name;
                txtPresetDesc.Text = item.Description;
                txtPresetSql.Text = item.SqlQuery;
                lblStatus.Text = $"Selected preset: {item.Name}";
            }
        }

        private void RunSelectedPreset()
        {
            if (!(lstPresets.SelectedItem is PresetQueryItem item))
            {
                MessageBox.Show("Please select a preset report from the list.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsSelectQuery(item.SqlQuery))
            {
                MessageBox.Show("Preset reports must be read-only SELECT or WITH queries.",
                    "Security Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var table = ExecuteSelectToTable(item.SqlQuery);
                dgvPresetResults.DataSource = table;
                lblStatus.Text = $"Report '{item.Name}' executed successfully — {table.Rows.Count} row(s) returned.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to run preset report:\n\n" + DbErrorHelper.FormatException(ex),
                    "Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Error running report.";
            }
        }

        private void BtnSavePreset_Click(object sender, EventArgs e)
        {
            string name = txtPresetName.Text.Trim();
            string desc = txtPresetDesc.Text.Trim();
            string sql = txtPresetSql.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("Both Report Name and SQL Query are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsSelectQuery(sql))
            {
                MessageBox.Show(
                    "Preset Reports only allow read-only SELECT (or WITH) queries.\n" +
                    "Administrators can execute INSERT/UPDATE/DELETE statements in the 'Run SQL Commands' tab.",
                    "Read-Only Restriction",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var existing = _presets.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            if (existing != null)
            {
                existing.Description = desc;
                existing.SqlQuery = sql;
            }
            else
            {
                _presets.Add(new PresetQueryItem
                {
                    Name = name,
                    Description = string.IsNullOrWhiteSpace(desc) ? "Custom report" : desc,
                    SqlQuery = sql,
                    IsBuiltIn = false
                });
            }

            SavePresetsToStorage();
            BindPresetList();
            lstPresets.SelectedIndex = _presets.FindIndex(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
            lblStatus.Text = $"Saved preset report '{name}' to preset_queries.json.";
        }

        private void BtnDeletePreset_Click(object sender, EventArgs e)
        {
            if (!(lstPresets.SelectedItem is PresetQueryItem item))
            {
                MessageBox.Show("Please select a preset report to delete.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Delete preset report '{item.Name}' from the list?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _presets.Remove(item);
            SavePresetsToStorage();
            BindPresetList();
            ClearPresetEditor();
            lblStatus.Text = $"Deleted preset '{item.Name}'.";
        }

        private void BtnResetPresets_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Restore the 5 built-in default preset reports? Any custom presets will be replaced.",
                "Confirm Reset",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            _presets = GetBuiltInPresets();
            SavePresetsToStorage();
            BindPresetList();
            if (lstPresets.Items.Count > 0)
                lstPresets.SelectedIndex = 0;
            lblStatus.Text = "Built-in preset reports restored.";
        }

        private void ClearPresetEditor()
        {
            txtPresetName.Clear();
            txtPresetDesc.Clear();
            txtPresetSql.Clear();
            txtPresetName.Focus();
        }

        private void BtnExecuteSql_Click(object sender, EventArgs e)
        {
            if (!SessionManager.IsAdmin)
            {
                MessageBox.Show("Only Administrators may execute raw SQL commands.",
                    "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string sql = rtbSqlCommand.Text.Trim();
            if (string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("Please enter a SQL command to execute.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (IsSelectQuery(sql))
                {
                    var table = ExecuteSelectToTable(sql);
                    dgvSqlResults.DataSource = table;
                    lblStatus.Text = $"Query executed successfully — {table.Rows.Count} row(s) returned.";
                }
                else
                {
                    int affected = ExecuteNonQueryCommand(sql);
                    var summary = new DataTable();
                    summary.Columns.Add("Command_Status", typeof(string));
                    summary.Columns.Add("Rows_Affected", typeof(int));
                    summary.Rows.Add("Executed Successfully", affected);

                    dgvSqlResults.DataSource = summary;
                    lblStatus.Text = $"Command executed successfully — {affected} row(s) affected.";
                }
            }
            catch (Exception ex)
            {
                string msg = DbErrorHelper.FormatException(ex);
                MessageBox.Show("SQL Execution Error:\n\n" + msg,
                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "SQL execution failed.";
            }
        }

        private void BtnSaveAsPreset_Click(object sender, EventArgs e)
        {
            string sql = rtbSqlCommand.Text.Trim();
            if (string.IsNullOrWhiteSpace(sql))
            {
                MessageBox.Show("SQL editor is empty.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsSelectQuery(sql))
            {
                MessageBox.Show("Only SELECT / WITH queries can be saved as Preset Reports.",
                    "Read-Only Restriction", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string quickName = txtQuickPresetName.Text.Trim();
            if (string.IsNullOrWhiteSpace(quickName))
            {
                txtPresetName.Clear();
                txtPresetDesc.Text = "Saved from Admin SQL Console";
                txtPresetSql.Text = sql;
                tabControl.SelectedTab = tabPresets;
                txtPresetName.Focus();
                lblStatus.Text = "Enter a report name and click 'Add / Save Preset'.";
                return;
            }

            txtPresetName.Text = quickName;
            txtPresetDesc.Text = "Saved from Admin SQL Console";
            txtPresetSql.Text = sql;
            BtnSavePreset_Click(sender, e);
            txtQuickPresetName.Clear();
            tabControl.SelectedTab = tabPresets;
        }

        private static string GetRawSqlConnectionString()
        {
            using (var db = new PuckMasterDBEntities1())
            {
                return db.Database.Connection.ConnectionString;
            }
        }

        private static DataTable ExecuteSelectToTable(string sql)
        {
            var table = new DataTable();
            using (var conn = new SqlConnection(GetRawSqlConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }
            return table;
        }

        private static int ExecuteNonQueryCommand(string sql)
        {
            using (var conn = new SqlConnection(GetRawSqlConnectionString()))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static bool IsSelectQuery(string sql)
        {
            string cleaned = StripLeadingCommentsAndWhitespace(sql ?? string.Empty);
            if (string.IsNullOrEmpty(cleaned)) return false;

            string upper = cleaned.ToUpperInvariant();
            return upper.StartsWith("SELECT ") ||
                   upper.StartsWith("SELECT\r") ||
                   upper.StartsWith("SELECT\n") ||
                   upper.StartsWith("SELECT\t") ||
                   upper == "SELECT" ||
                   upper.StartsWith("WITH ") ||
                   upper.StartsWith("WITH\r") ||
                   upper.StartsWith("WITH\n") ||
                   upper.StartsWith("WITH\t");
        }

        private static string StripLeadingCommentsAndWhitespace(string sql)
        {
            int i = 0;
            int len = sql.Length;
            while (i < len)
            {
                if (char.IsWhiteSpace(sql[i]))
                {
                    i++;
                    continue;
                }

                if (i + 1 < len && sql[i] == '-' && sql[i + 1] == '-')
                {
                    i += 2;
                    while (i < len && sql[i] != '\n') i++;
                    continue;
                }

                if (i + 1 < len && sql[i] == '/' && sql[i + 1] == '*')
                {
                    i += 2;
                    while (i + 1 < len && !(sql[i] == '*' && sql[i + 1] == '/')) i++;
                    i += 2;
                    continue;
                }

                break;
            }

            return i < len ? sql.Substring(i).TrimStart() : string.Empty;
        }
    }

    [DataContract]
    public class PresetQueryItem
    {
        [DataMember]
        public string Name { get; set; }

        [DataMember]
        public string Description { get; set; }

        [DataMember]
        public string SqlQuery { get; set; }

        [DataMember]
        public bool IsBuiltIn { get; set; }

        public override string ToString() => IsBuiltIn ? $"[Built-in] {Name}" : $"[Custom] {Name}";
    }
}
