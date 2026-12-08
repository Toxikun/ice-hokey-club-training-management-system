using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class LoginForm : Form
    {
        private Button btnTabLogin;
        private Button btnTabSignup;
        private Panel pnlLogin;
        private Panel pnlSignup;

        // Login controls
        private TextBox txtLoginUsername;
        private TextBox txtLoginPassword;
        private CheckBox chkShowPassword;
        private Button btnLogin;

        // Signup controls
        private TextBox txtSignupFullName;
        private TextBox txtSignupNationalId;
        private TextBox txtSignupContact;
        private DateTimePicker dtpSignupDob;
        private TextBox txtSignupUsername;
        private TextBox txtSignupPassword;
        private TextBox txtSignupConfirmPassword;
        private ComboBox cmbSignupRole;
        private Button btnCreateAccount;

        private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
        private readonly Color _panelDark = Color.FromArgb(25, 25, 45);
        private readonly Color _inputDark = Color.FromArgb(40, 40, 65);
        private readonly Color _accentCyan = Color.FromArgb(0, 200, 255);

        public LoginForm()
        {
            InitializeComponent();
            SwitchTab(isLogin: true);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "PuckMaster - Login & Staff Registration";
            this.Size = new Size(540, 670);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = _bgDark;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            // Header
            var lblLogo = new Label
            {
                Text = "PuckMaster",
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                ForeColor = _accentCyan,
                Location = new Point(25, 18),
                Size = new Size(475, 42),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblLogo);

            var lblSubtitle = new Label
            {
                Text = "Professional Ice Hockey Club Management System",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(180, 185, 210),
                Location = new Point(25, 60),
                Size = new Size(475, 24),
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(lblSubtitle);

            // Tab Buttons
            btnTabLogin = new Button
            {
                Text = "Login",
                Location = new Point(35, 100),
                Size = new Size(225, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTabLogin.FlatAppearance.BorderSize = 0;
            btnTabLogin.Click += (s, e) => SwitchTab(isLogin: true);
            this.Controls.Add(btnTabLogin);

            btnTabSignup = new Button
            {
                Text = "Staff Account Signup",
                Location = new Point(265, 100),
                Size = new Size(225, 40),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTabSignup.FlatAppearance.BorderSize = 0;
            btnTabSignup.Click += (s, e) => SwitchTab(isLogin: false);
            this.Controls.Add(btnTabSignup);

            // Login Panel
            pnlLogin = new Panel
            {
                Location = new Point(35, 150),
                Size = new Size(455, 460),
                BackColor = _panelDark,
                Padding = new Padding(25)
            };
            BuildLoginPanel();
            this.Controls.Add(pnlLogin);

            // Signup Panel
            pnlSignup = new Panel
            {
                Location = new Point(35, 150),
                Size = new Size(455, 460),
                BackColor = _panelDark,
                Padding = new Padding(20)
            };
            BuildSignupPanel();
            this.Controls.Add(pnlSignup);

            this.ResumeLayout(false);
        }

        private void BuildLoginPanel()
        {
            var lblHeading = new Label
            {
                Text = "Sign In to Your Account",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.White,
                Location = new Point(30, 30),
                AutoSize = true
            };
            pnlLogin.Controls.Add(lblHeading);

            pnlLogin.Controls.Add(CreateFieldLabel("Username", 30, 82));
            txtLoginUsername = CreateFieldTextBox(30, 108, 395);
            txtLoginUsername.MaxLength = 50;
            pnlLogin.Controls.Add(txtLoginUsername);

            pnlLogin.Controls.Add(CreateFieldLabel("Password", 30, 155));
            txtLoginPassword = CreateFieldTextBox(30, 181, 395);
            txtLoginPassword.UseSystemPasswordChar = true;
            pnlLogin.Controls.Add(txtLoginPassword);

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                Location = new Point(30, 222),
                AutoSize = true,
                ForeColor = Color.FromArgb(180, 185, 210)
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtLoginPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };
            pnlLogin.Controls.Add(chkShowPassword);

            btnLogin = new Button
            {
                Text = "Login",
                Location = new Point(30, 268),
                Size = new Size(395, 44),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 140, 220),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += BtnLogin_Click;
            pnlLogin.Controls.Add(btnLogin);

            var lblDemoInfo = new Label
            {
                Text = "Test Accounts:\n• Admin:  admin / admin123\n• Coach:  coach1 / coach123  |  coach2 / coach123",
                Location = new Point(30, 340),
                Size = new Size(395, 75),
                BackColor = Color.FromArgb(32, 34, 58),
                ForeColor = Color.FromArgb(170, 210, 235),
                Font = new Font("Segoe UI", 9F),
                Padding = new Padding(10),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlLogin.Controls.Add(lblDemoInfo);
        }

        private void BuildSignupPanel()
        {
            int xLabel = 24;
            int xInput = 175;
            int wInput = 250;
            int y = 20;
            int step = 44;

            pnlSignup.Controls.Add(CreateFieldLabel("Full Name", xLabel, y + 4));
            txtSignupFullName = CreateFieldTextBox(xInput, y, wInput);
            txtSignupFullName.MaxLength = 100;
            pnlSignup.Controls.Add(txtSignupFullName);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("National ID (11)", xLabel, y + 4));
            txtSignupNationalId = CreateFieldTextBox(xInput, y, wInput);
            txtSignupNationalId.MaxLength = 11;
            pnlSignup.Controls.Add(txtSignupNationalId);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("Contact Details", xLabel, y + 4));
            txtSignupContact = CreateFieldTextBox(xInput, y, wInput);
            txtSignupContact.MaxLength = 150;
            pnlSignup.Controls.Add(txtSignupContact);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("Date of Birth", xLabel, y + 4));
            dtpSignupDob = new DateTimePicker
            {
                Location = new Point(xInput, y),
                Width = wInput,
                Format = DateTimePickerFormat.Short,
                Value = new DateTime(1992, 1, 1),
                MaxDate = DateTime.Today
            };
            pnlSignup.Controls.Add(dtpSignupDob);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("Username", xLabel, y + 4));
            txtSignupUsername = CreateFieldTextBox(xInput, y, wInput);
            txtSignupUsername.MaxLength = 50;
            pnlSignup.Controls.Add(txtSignupUsername);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("Password", xLabel, y + 4));
            txtSignupPassword = CreateFieldTextBox(xInput, y, wInput);
            txtSignupPassword.UseSystemPasswordChar = true;
            pnlSignup.Controls.Add(txtSignupPassword);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("Confirm Password", xLabel, y + 4));
            txtSignupConfirmPassword = CreateFieldTextBox(xInput, y, wInput);
            txtSignupConfirmPassword.UseSystemPasswordChar = true;
            pnlSignup.Controls.Add(txtSignupConfirmPassword);
            y += step;

            pnlSignup.Controls.Add(CreateFieldLabel("Role", xLabel, y + 4));
            cmbSignupRole = new ComboBox
            {
                Location = new Point(xInput, y),
                Width = wInput,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = _inputDark,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            cmbSignupRole.Items.AddRange(new object[] { "Coach", "Admin" });
            cmbSignupRole.SelectedIndex = 0;
            pnlSignup.Controls.Add(cmbSignupRole);
            y += 50;

            btnCreateAccount = new Button
            {
                Text = "Create Staff Account",
                Location = new Point(24, y),
                Size = new Size(401, 42),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 175, 110),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCreateAccount.FlatAppearance.BorderSize = 0;
            btnCreateAccount.Click += BtnCreateAccount_Click;
            pnlSignup.Controls.Add(btnCreateAccount);
        }

        private Label CreateFieldLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 195, 220),
                Font = new Font("Segoe UI", 9.5F)
            };
        }

        private TextBox CreateFieldTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Width = width,
                BackColor = _inputDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
        }

        private void SwitchTab(bool isLogin)
        {
            pnlLogin.Visible = isLogin;
            pnlSignup.Visible = !isLogin;

            btnTabLogin.BackColor = isLogin ? Color.FromArgb(0, 140, 220) : Color.FromArgb(35, 35, 60);
            btnTabLogin.ForeColor = Color.White;

            btnTabSignup.BackColor = !isLogin ? Color.FromArgb(0, 140, 220) : Color.FromArgb(35, 35, 60);
            btnTabSignup.ForeColor = Color.White;

            this.AcceptButton = isLogin ? btnLogin : btnCreateAccount;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string username = txtLoginUsername.Text.Trim();
            string password = txtLoginPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var user = db.App_User
                        .Include(u => u.Person)
                        .FirstOrDefault(u => u.Username == username);

                    if (user == null || !SecurityHelper.VerifyPassword(password, user.Password_Hash))
                    {
                        MessageBox.Show("Invalid username or password.",
                            "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtLoginPassword.Clear();
                        txtLoginPassword.Focus();
                        return;
                    }

                    string fullName = user.Person != null ? user.Person.Full_Name : user.Username;
                    SessionManager.Login(user, fullName);

                    Form nextForm = SessionManager.IsAdmin
                        ? (Form)new AdminDashboardForm()
                        : new MainDashboardForm();

                    nextForm.FormClosed += (s, args) =>
                    {
                        if (!SessionManager.IsLoggedIn)
                        {
                            txtLoginPassword.Clear();
                            this.Show();
                            txtLoginUsername.Focus();
                        }
                        else
                        {
                            this.Close();
                        }
                    };

                    this.Hide();
                    nextForm.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database connection failed during login:\n\n{ex.Message}",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCreateAccount_Click(object sender, EventArgs e)
        {
            string fullName = txtSignupFullName.Text.Trim();
            string nationalId = txtSignupNationalId.Text.Trim();
            string contact = txtSignupContact.Text.Trim();
            DateTime dob = dtpSignupDob.Value.Date;
            string username = txtSignupUsername.Text.Trim();
            string password = txtSignupPassword.Text;
            string confirm = txtSignupConfirmPassword.Text;
            string role = cmbSignupRole.SelectedItem?.ToString() ?? "Coach";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(nationalId) ||
                string.IsNullOrWhiteSpace(contact) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all required fields.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nationalId.Length != 11 || !nationalId.All(char.IsDigit))
            {
                MessageBox.Show("National ID must be exactly 11 numeric digits.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSignupNationalId.Focus();
                return;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSignupUsername.Focus();
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSignupPassword.Focus();
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSignupConfirmPassword.Focus();
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    if (db.Person.Any(p => p.National_ID == nationalId))
                    {
                        MessageBox.Show("A person with this National ID is already registered.",
                            "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (db.App_User.Any(u => u.Username == username))
                    {
                        MessageBox.Show("This username is already taken. Please choose another.",
                            "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    var newPerson = new Person
                    {
                        National_ID = nationalId,
                        Full_Name = fullName,
                        Contact_Details = contact,
                        Date_of_Birth = dob,
                        Last_Modified = DateTime.Now
                    };

                    var newUser = new App_User
                    {
                        Username = username,
                        Password_Hash = SecurityHelper.HashPassword(password),
                        Role = role,
                        Person = newPerson,
                        Last_Modified = DateTime.Now
                    };

                    db.Person.Add(newPerson);
                    db.App_User.Add(newUser);
                    db.SaveChanges();

                    MessageBox.Show(
                        $"Staff account '{username}' ({role}) created successfully! You can now log in.",
                        "Registration Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    ClearSignupFields();
                    SwitchTab(isLogin: true);
                    txtLoginUsername.Text = username;
                    txtLoginPassword.Clear();
                    txtLoginPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create staff account:\n\n{GetInnerMessage(ex)}",
                    "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearSignupFields()
        {
            txtSignupFullName.Clear();
            txtSignupNationalId.Clear();
            txtSignupContact.Clear();
            dtpSignupDob.Value = new DateTime(1992, 1, 1);
            txtSignupUsername.Clear();
            txtSignupPassword.Clear();
            txtSignupConfirmPassword.Clear();
            cmbSignupRole.SelectedIndex = 0;
        }

        private string GetInnerMessage(Exception ex)
        {
            var inner = ex;
            while (inner.InnerException != null)
                inner = inner.InnerException;
            return inner.Message;
        }
    }
}
