using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class ManageEquipmentForm : Form
    {
        private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
        private readonly Color _panelDark = Color.FromArgb(25, 25, 45);
        private readonly Color _inputDark = Color.FromArgb(40, 40, 65);
        private readonly Color _accentCyan = Color.FromArgb(0, 200, 255);

        private string _selectedSerialNumber = null;

        private TextBox txtSerialNumber;
        private ComboBox cmbEquipType;
        private DateTimePicker dtpPurchaseDate;
        private ComboBox cmbCondition;
        private ComboBox cmbPlayer;

        private TextBox txtSearch;
        private ComboBox cmbAllocationFilter;
        private ComboBox cmbConditionFilter;
        private DataGridView dgvEquipment;
        private Label lblStatus;

        public ManageEquipmentForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "PuckMaster - Manage Equipment Inventory";
            this.Size = new Size(1180, 730);
            this.MinimumSize = new Size(1020, 640);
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

            var split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(14),
                BackColor = Color.Transparent
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 420F));
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // Left: Input & Quick Actions
            var pnlInput = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(18), Margin = new Padding(0, 0, 12, 0) };
            pnlInput.Controls.Add(new Label
            {
                Text = "Equipment Item Details",
                Location = new Point(18, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 12.5F, FontStyle.Bold),
                ForeColor = _accentCyan
            });

            int y = 64;
            pnlInput.Controls.Add(CreateFieldLabel("Serial Number:", 18, y));
            txtSerialNumber = CreateTextBox(150, y - 2, 235, 50);
            pnlInput.Controls.Add(txtSerialNumber);
            y += 44;

            pnlInput.Controls.Add(CreateFieldLabel("Equipment Type:", 18, y));
            cmbEquipType = CreateComboBox(150, y - 2, 235, ComboBoxStyle.DropDown);
            cmbEquipType.Items.AddRange(new object[] { "Helmet", "Stick", "Skates", "Pads", "Gloves", "Jersey" });
            cmbEquipType.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbEquipType);
            y += 44;

            pnlInput.Controls.Add(CreateFieldLabel("Purchase Date:", 18, y));
            dtpPurchaseDate = new DateTimePicker
            {
                Location = new Point(150, y - 2),
                Width = 235,
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };
            pnlInput.Controls.Add(dtpPurchaseDate);
            y += 44;

            pnlInput.Controls.Add(CreateFieldLabel("Condition:", 18, y));
            cmbCondition = CreateComboBox(150, y - 2, 235, ComboBoxStyle.DropDownList);
            cmbCondition.Items.AddRange(new object[] { "New", "Good", "Worn", "Damaged" });
            cmbCondition.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbCondition);
            y += 44;

            pnlInput.Controls.Add(CreateFieldLabel("Assigned Player:", 18, y));
            cmbPlayer = CreateComboBox(150, y - 2, 235, ComboBoxStyle.DropDownList);
            pnlInput.Controls.Add(cmbPlayer);
            y += 54;

            // CRUD Buttons
            var btnAdd = CreateButton("Add Item", 18, y, 178, 38, Color.FromArgb(0, 180, 100));
            btnAdd.Click += BtnAdd_Click;
            pnlInput.Controls.Add(btnAdd);

            var btnUpdate = CreateButton("Update Item", 206, y, 179, 38, Color.FromArgb(0, 140, 220));
            btnUpdate.Click += BtnUpdate_Click;
            pnlInput.Controls.Add(btnUpdate);
            y += 48;

            var btnDelete = CreateButton("Delete Item", 18, y, 178, 38, Color.FromArgb(215, 55, 55));
            btnDelete.Click += BtnDelete_Click;
            pnlInput.Controls.Add(btnDelete);

            var btnClear = CreateButton("Clear", 206, y, 179, 38, Color.FromArgb(100, 100, 130));
            btnClear.Click += (s, e) => ClearForm();
            pnlInput.Controls.Add(btnClear);
            y += 62;

            // Quick Allocation Actions
            pnlInput.Controls.Add(new Label
            {
                Text = "Quick Allocation Actions",
                Location = new Point(18, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(200, 210, 230)
            });
            y += 32;

            var btnAssign = CreateButton("Assign to Player", 18, y, 178, 38, Color.FromArgb(0, 160, 175));
            btnAssign.Click += BtnQuickAssign_Click;
            pnlInput.Controls.Add(btnAssign);

            var btnReturn = CreateButton("Return to Storage", 206, y, 179, 38, Color.FromArgb(210, 135, 0));
            btnReturn.Click += BtnQuickReturn_Click;
            pnlInput.Controls.Add(btnReturn);

            // Right: Filters + Grid
            var pnlGrid = new Panel { Dock = DockStyle.Fill, BackColor = _panelDark, Padding = new Padding(12) };
            var pnlFilter = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.Transparent };

            pnlFilter.Controls.Add(CreateFieldLabel("Search:", 4, 10));
            txtSearch = CreateTextBox(64, 7, 190, 60);
            txtSearch.TextChanged += (s, e) => LoadEquipmentGrid();
            pnlFilter.Controls.Add(txtSearch);

            pnlFilter.Controls.Add(CreateFieldLabel("Allocation:", 268, 10));
            cmbAllocationFilter = CreateComboBox(342, 7, 125, ComboBoxStyle.DropDownList);
            cmbAllocationFilter.Items.AddRange(new object[] { "All", "Assigned", "In Storage" });
            cmbAllocationFilter.SelectedIndex = 0;
            cmbAllocationFilter.SelectedIndexChanged += (s, e) => LoadEquipmentGrid();
            pnlFilter.Controls.Add(cmbAllocationFilter);

            pnlFilter.Controls.Add(CreateFieldLabel("Condition:", 480, 10));
            cmbConditionFilter = CreateComboBox(554, 7, 120, ComboBoxStyle.DropDownList);
            cmbConditionFilter.Items.AddRange(new object[] { "All", "New", "Good", "Worn", "Damaged" });
            cmbConditionFilter.SelectedIndex = 0;
            cmbConditionFilter.SelectedIndexChanged += (s, e) => LoadEquipmentGrid();
            pnlFilter.Controls.Add(cmbConditionFilter);

            dgvEquipment = new DataGridView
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
            dgvEquipment.CellClick += DgvEquipment_CellClick;

            pnlGrid.Controls.Add(dgvEquipment);
            pnlGrid.Controls.Add(pnlFilter);
            dgvEquipment.BringToFront();

            split.Controls.Add(pnlInput, 0, 0);
            split.Controls.Add(pnlGrid, 1, 0);
            this.Controls.Add(split);
            split.BringToFront();

            this.ResumeLayout(false);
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadPlayersDropdown();
            LoadEquipmentGrid();
        }

        private void LoadPlayersDropdown()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var items = new List<ComboItem>
                    {
                        new ComboItem { Id = 0, DisplayText = "In Storage (Unassigned)" }
                    };

                    var players = db.Player
                        .Include(p => p.Person)
                        .Include(p => p.Team)
                        .OrderBy(p => p.Person.Full_Name)
                        .Select(p => new ComboItem
                        {
                            Id = p.Person_ID,
                            DisplayText = p.Person.Full_Name + " (#" + p.Jersey_Number + " - " + p.Team.Team_Name + ")"
                        })
                        .ToList();

                    items.AddRange(players);
                    cmbPlayer.DataSource = items;
                    cmbPlayer.DisplayMember = "DisplayText";
                    cmbPlayer.ValueMember = "Id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load player dropdown:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEquipmentGrid()
        {
            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var query = db.Equipment
                        .Include(eq => eq.Player)
                        .Include(eq => eq.Player.Person)
                        .AsQueryable();

                    string search = txtSearch.Text.Trim().ToLower();
                    if (!string.IsNullOrEmpty(search))
                    {
                        query = query.Where(eq =>
                            eq.Serial_Number.ToLower().Contains(search) ||
                            eq.Equipment_Type.ToLower().Contains(search) ||
                            eq.Condition.ToLower().Contains(search) ||
                            (eq.Player != null && eq.Player.Person.Full_Name.ToLower().Contains(search)));
                    }

                    string allocFilter = cmbAllocationFilter.SelectedItem?.ToString() ?? "All";
                    if (allocFilter == "Assigned")
                        query = query.Where(eq => eq.Player_ID != null);
                    else if (allocFilter == "In Storage")
                        query = query.Where(eq => eq.Player_ID == null);

                    string condFilter = cmbConditionFilter.SelectedItem?.ToString() ?? "All";
                    if (condFilter != "All")
                        query = query.Where(eq => eq.Condition == condFilter);

                    var list = query
                        .OrderBy(eq => eq.Serial_Number)
                        .Select(eq => new
                        {
                            eq.Serial_Number,
                            Type = eq.Equipment_Type,
                            Purchased = eq.Purchase_Date,
                            eq.Condition,
                            Assigned_Player = eq.Player != null ? eq.Player.Person.Full_Name : "In Storage",
                            eq.Last_Modified
                        })
                        .ToList();

                    dgvEquipment.DataSource = list;
                    lblStatus.Text = $"Loaded {list.Count} equipment item(s).";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load equipment inventory:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvEquipment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string serial = dgvEquipment.Rows[e.RowIndex].Cells["Serial_Number"].Value.ToString();
            _selectedSerialNumber = serial;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var item = db.Equipment.Find(serial);
                    if (item == null) return;

                    txtSerialNumber.Text = item.Serial_Number;
                    txtSerialNumber.ReadOnly = true;
                    cmbEquipType.Text = item.Equipment_Type;
                    dtpPurchaseDate.Value = item.Purchase_Date;
                    cmbCondition.SelectedItem = item.Condition;
                    cmbPlayer.SelectedValue = item.Player_ID ?? 0;

                    lblStatus.Text = $"Selected equipment: {item.Serial_Number}.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load equipment details:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int? GetSelectedPlayerId()
        {
            if (cmbPlayer.SelectedValue == null) return null;
            int id = (int)cmbPlayer.SelectedValue;
            return id == 0 ? (int?)null : id;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string serial = txtSerialNumber.Text.Trim();
            string eqType = cmbEquipType.Text.Trim();
            if (string.IsNullOrWhiteSpace(serial) || string.IsNullOrWhiteSpace(eqType) || cmbCondition.SelectedItem == null)
            {
                MessageBox.Show("Serial Number, Equipment Type, and Condition are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var item = new Equipment
                    {
                        Serial_Number = serial,
                        Equipment_Type = eqType,
                        Purchase_Date = dtpPurchaseDate.Value.Date,
                        Condition = cmbCondition.SelectedItem.ToString(),
                        Player_ID = GetSelectedPlayerId(),
                        Last_Modified = DateTime.Now
                    };
                    db.Equipment.Add(item);
                    db.SaveChanges();

                    MessageBox.Show("Equipment item added successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEquipmentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to add equipment item:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedSerialNumber))
            {
                MessageBox.Show("Please select an equipment item from the table to update.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(cmbEquipType.Text) || cmbCondition.SelectedItem == null)
            {
                MessageBox.Show("Equipment Type and Condition are required.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var item = db.Equipment.Find(_selectedSerialNumber);
                    if (item == null) return;

                    item.Equipment_Type = cmbEquipType.Text.Trim();
                    item.Purchase_Date = dtpPurchaseDate.Value.Date;
                    item.Condition = cmbCondition.SelectedItem.ToString();
                    item.Player_ID = GetSelectedPlayerId();
                    item.Last_Modified = DateTime.Now;

                    db.SaveChanges();

                    MessageBox.Show("Equipment item updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEquipmentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to update equipment item:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedSerialNumber))
            {
                MessageBox.Show("Please select an equipment item from the table to delete.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                $"Are you sure you want to permanently delete equipment '{_selectedSerialNumber}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var item = db.Equipment.Find(_selectedSerialNumber);
                    if (item == null) return;

                    db.Equipment.Remove(item);
                    db.SaveChanges();

                    MessageBox.Show("Equipment item deleted.",
                        "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadEquipmentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to delete equipment item:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnQuickAssign_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedSerialNumber))
            {
                MessageBox.Show("Please select an equipment item from the table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? playerId = GetSelectedPlayerId();
            if (!playerId.HasValue)
            {
                MessageBox.Show("Please select a specific player in the 'Assigned Player' dropdown first.",
                    "Player Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var item = db.Equipment.Find(_selectedSerialNumber);
                    if (item == null) return;

                    item.Player_ID = playerId.Value;
                    item.Last_Modified = DateTime.Now;
                    db.SaveChanges();

                    lblStatus.Text = $"Assigned '{_selectedSerialNumber}' to selected player.";
                    LoadEquipmentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to assign equipment:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnQuickReturn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedSerialNumber))
            {
                MessageBox.Show("Please select an equipment item from the table first.",
                    "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var item = db.Equipment.Find(_selectedSerialNumber);
                    if (item == null) return;

                    item.Player_ID = null;
                    item.Last_Modified = DateTime.Now;
                    db.SaveChanges();

                    cmbPlayer.SelectedValue = 0;
                    lblStatus.Text = $"Returned '{_selectedSerialNumber}' to club storage (NULL).";
                    LoadEquipmentGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to return equipment to storage:\n\n" + DbErrorHelper.FormatException(ex),
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            _selectedSerialNumber = null;
            txtSerialNumber.Clear();
            txtSerialNumber.ReadOnly = false;
            if (cmbEquipType.Items.Count > 0) cmbEquipType.SelectedIndex = 0;
            dtpPurchaseDate.Value = DateTime.Today;
            cmbCondition.SelectedIndex = 0;
            if (cmbPlayer.Items.Count > 0) cmbPlayer.SelectedValue = 0;
            lblStatus.Text = "Form cleared. Ready to add a new equipment item.";
        }
    }
}
