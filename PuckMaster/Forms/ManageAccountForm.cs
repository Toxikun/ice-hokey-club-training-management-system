using System;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PuckMaster.Security;

namespace PuckMaster
{
    public partial class ManageAccountForm : Form
    {
        private Label lblUsernameVal;
        private Label lblRoleVal;
        private Label lblFullNameVal;
        private Label lblNationalIdVal;

        private TextBox txtContactDetails;
        private Button btnUpdateContact;
        private Label lblContactNote;

        private TextBox txtCurrentPassword;
        private TextBox txtNewPassword;
        private TextBox txtConfirmPassword;
        private Button btnUpdatePassword;

        private readonly Color _bgDark = Color.FromArgb(18, 18, 30);
        private readonly Color _panelDark = Color.FromArgb(25, 25, 45);
        private readonly Color _inputDark = Color.FromArgb(40, 40, 65);
        private readonly Color _accentCyan = Color.FromArgb(0, 200, 255);

        public ManageAccountForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();

            this.Text = "PuckMaster - Manage Account";
            this.Size = new Size(540, 575);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = _bgDark;
            this.ForeColor = Color.White;
            this.Font = new Font("Segoe UI", 10F);

            // Section 1: Account Summary
            var pnlSummary = new Panel
            {
                Location = new Point(22, 18),
                Size = new Size(480, 145),
                BackColor = _panelDark,
                Padding = new Padding(15)
            };

            var lblSumTitle = new Label
            {
                Text = "Account Profile",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = _accentCyan,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlSummary.Controls.Add(lblSumTitle);

            lblUsernameVal = AddSummaryRow(pnlSummary, "Username:", 40);
            lblRoleVal = AddSummaryRow(pnlSummary, "Role:", 65);
            lblFullNameVal = AddSummaryRow(pnlSummary, "Full Name:", 90);
            lblNationalIdVal = AddSummaryRow(pnlSummary, "National ID:", 115);
            this.Controls.Add(pnlSummary);

            // Section 2: Update Contact Details
            var pnlContact = new Panel
            {
                Location = new Point(22, 175),
                Size = new Size(480, 130),
                BackColor = _panelDark
            };

            var lblContactTitle = new Label
            {
                Text = "Contact Information",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = _accentCyan,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlContact.Controls.Add(lblContactTitle);

            var lblContactField = new Label
            {
                Text = "Contact Details",
                Location = new Point(15, 42),
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 195, 220),
                Font = new Font("Segoe UI", 9.5F)
            };
            pnlContact.Controls.Add(lblContactField);

            txtContactDetails = new TextBox
            {
                Location = new Point(145, 39),
                Width = 315,
                MaxLength = 150,
                BackColor = _inputDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pnlContact.Controls.Add(txtContactDetails);

            lblContactNote = new Label
            {
                Text = "",
                Location = new Point(15, 72),
                Size = new Size(250, 42),
                ForeColor = Color.FromArgb(255, 190, 90),
                Font = new Font("Segoe UI", 8.5F)
            };
            pnlContact.Controls.Add(lblContactNote);

            btnUpdateContact = new Button
            {
                Text = "Update Contact Details",
                Location = new Point(275, 78),
                Size = new Size(185, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 140, 220),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdateContact.FlatAppearance.BorderSize = 0;
            btnUpdateContact.Click += BtnUpdateContact_Click;
            pnlContact.Controls.Add(btnUpdateContact);
            this.Controls.Add(pnlContact);

            // Section 3: Change Password
            var pnlPassword = new Panel
            {
                Location = new Point(22, 318),
                Size = new Size(480, 200),
                BackColor = _panelDark
            };

            var lblPassTitle = new Label
            {
                Text = "Change Password",
                Font = new Font("Segoe UI", 11.5F, FontStyle.Bold),
                ForeColor = _accentCyan,
                Location = new Point(15, 10),
                AutoSize = true
            };
            pnlPassword.Controls.Add(lblPassTitle);

            txtCurrentPassword = AddPasswordRow(pnlPassword, "Current Password", 45);
            txtNewPassword = AddPasswordRow(pnlPassword, "New Password", 82);
            txtConfirmPassword = AddPasswordRow(pnlPassword, "Confirm Password", 119);

            btnUpdatePassword = new Button
            {
                Text = "Update Password",
                Location = new Point(275, 154),
                Size = new Size(185, 36),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 175, 110),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnUpdatePassword.FlatAppearance.BorderSize = 0;
            btnUpdatePassword.Click += BtnUpdatePassword_Click;
            pnlPassword.Controls.Add(btnUpdatePassword);
            this.Controls.Add(pnlPassword);

            this.ResumeLayout(false);
        }

        private Label AddSummaryRow(Panel parent, string labelText, int y)
        {
            var lblKey = new Label
            {
                Text = labelText,
                Location = new Point(15, y),
                Size = new Size(115, 22),
                ForeColor = Color.FromArgb(175, 185, 210),
                Font = new Font("Segoe UI", 9.5F)
            };
            parent.Controls.Add(lblKey);

            var lblVal = new Label
            {
                Text = "-",
                Location = new Point(135, y),
                Size = new Size(330, 22),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            parent.Controls.Add(lblVal);
            return lblVal;
        }

        private TextBox AddPasswordRow(Panel parent, string labelText, int y)
        {
            var lbl = new Label
            {
                Text = labelText,
                Location = new Point(15, y + 3),
                AutoSize = true,
                ForeColor = Color.FromArgb(190, 195, 220),
                Font = new Font("Segoe UI", 9.5F)
            };
            parent.Controls.Add(lbl);

            var txt = new TextBox
            {
                Location = new Point(160, y),
                Width = 300,
                UseSystemPasswordChar = true,
                BackColor = _inputDark,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            parent.Controls.Add(txt);
            return txt;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            LoadAccountDetails();
        }

        private void LoadAccountDetails()
        {
            if (!SessionManager.IsLoggedIn)
            {
                MessageBox.Show("No active user session found.",
                    "Session Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var user = db.App_User
                        .Include(u => u.Person)
                        .FirstOrDefault(u => u.User_ID == SessionManager.CurrentUserId);

                    if (user == null)
                    {
                        MessageBox.Show("Account record could not be found.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                        return;
                    }

                    lblUsernameVal.Text = user.Username;
                    lblRoleVal.Text = user.Role;

                    if (user.Person != null)
                    {
                        lblFullNameVal.Text = user.Person.Full_Name;
                        lblNationalIdVal.Text = user.Person.National_ID;
                        txtContactDetails.Text = user.Person.Contact_Details;
                        txtContactDetails.Enabled = true;
                        btnUpdateContact.Enabled = true;
                        lblContactNote.Text = string.Empty;
                    }
                    else
                    {
                        lblFullNameVal.Text = "(No linked Person profile)";
                        lblNationalIdVal.Text = "-";
                        txtContactDetails.Clear();
                        txtContactDetails.Enabled = false;
                        btnUpdateContact.Enabled = false;
                        lblContactNote.Text = "This account is not linked to a Person record.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load account details:\n\n{ex.Message}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateContact_Click(object sender, EventArgs e)
        {
            string contact = txtContactDetails.Text.Trim();
            if (string.IsNullOrWhiteSpace(contact))
            {
                MessageBox.Show("Contact Details cannot be empty.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContactDetails.Focus();
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var user = db.App_User
                        .Include(u => u.Person)
                        .FirstOrDefault(u => u.User_ID == SessionManager.CurrentUserId);

                    if (user?.Person == null)
                    {
                        MessageBox.Show("No linked Person record found for this account.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    user.Person.Contact_Details = contact;
                    user.Person.Last_Modified = DateTime.Now;
                    user.Last_Modified = DateTime.Now;
                    db.SaveChanges();

                    MessageBox.Show("Contact details updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update contact details:\n\n{ex.Message}",
                    "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdatePassword_Click(object sender, EventArgs e)
        {
            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(currentPassword) ||
                string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show("Please fill in all password fields.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (newPassword.Length < 6)
            {
                MessageBox.Show("New password must be at least 6 characters long.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNewPassword.Focus();
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("New password and confirmation do not match.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPassword.Focus();
                return;
            }

            try
            {
                using (var db = new PuckMasterDBEntities1())
                {
                    var user = db.App_User.Find(SessionManager.CurrentUserId);
                    if (user == null)
                    {
                        MessageBox.Show("User account not found.",
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (!SecurityHelper.VerifyPassword(currentPassword, user.Password_Hash))
                    {
                        MessageBox.Show("Current password is incorrect.",
                            "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtCurrentPassword.Clear();
                        txtCurrentPassword.Focus();
                        return;
                    }

                    user.Password_Hash = SecurityHelper.HashPassword(newPassword);
                    user.Last_Modified = DateTime.Now;
                    db.SaveChanges();

                    txtCurrentPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmPassword.Clear();

                    MessageBox.Show("Password updated successfully.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not update password:\n\n{ex.Message}",
                    "Update Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
