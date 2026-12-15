using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class UserForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly UserManager _userManager;
        private int _selectedUserId = 0;

        public UserForm()
        {
            InitializeComponent();

            dgvUsers.ColumnHeadersHeightSizeMode =
  DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvUsers.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;
            _userManager = new UserManager(
             new UserRepository());

            InitializeRoleOptions();

            LoadUsers();
        }
        private void InitializeRoleOptions()
        {
            cmbRole.Items.Clear();

            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("Loan Officer");
            cmbRole.Items.Add("Cashier/Teller");
            cmbRole.Items.Add("Borrower");

            cmbRole.SelectedIndex = -1;
        }
        private void LoadUsers()
        {
            try
            {
                List<User> users = _userManager.GetAll();

                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;

                if (dgvUsers.Columns["PasswordHash"] != null)
                    dgvUsers.Columns["PasswordHash"].Visible = false;

                if (dgvUsers.Columns["UserId"] != null)
                    dgvUsers.Columns["UserId"].HeaderText = "User ID";

                if (dgvUsers.Columns["FullName"] != null)
                    dgvUsers.Columns["FullName"].Visible = false;

                if (dgvUsers.Columns["FirstName"] != null)
                    dgvUsers.Columns["FirstName"].HeaderText = "First Name";

                if (dgvUsers.Columns["MiddleName"] != null)
                    dgvUsers.Columns["MiddleName"].HeaderText = "Middle Name";

                if (dgvUsers.Columns["LastName"] != null)
                    dgvUsers.Columns["LastName"].HeaderText = "Last Name";

                if (dgvUsers.Columns["Username"] != null)
                    dgvUsers.Columns["Username"].HeaderText = "Username";

                if (dgvUsers.Columns["MaxApprovalAmount"] != null)
                    dgvUsers.Columns["MaxApprovalAmount"].HeaderText =
                        "Maximum Approval Amount";

                if (dgvUsers.Columns["IsActive"] != null)
                    dgvUsers.Columns["IsActive"].HeaderText = "Active";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading users: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadUsers();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            _selectedUserId = 0;

            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtLastName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            txtMaxApprovalAmount.Clear();

            cmbRole.SelectedIndex = -1;
            chkIsActive.Checked = true;

            dgvUsers.ClearSelection();

            txtCurrentPassword.Clear();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvUsers.Rows[e.RowIndex];

            _selectedUserId = Convert.ToInt32(
                row.Cells["UserId"].Value);

            txtFirstName.Text = Convert.ToString(row.Cells["FirstName"].Value);
            txtMiddleName.Text = Convert.ToString(row.Cells["MiddleName"].Value);
            txtLastName.Text = Convert.ToString(row.Cells["LastName"].Value);

            txtUsername.Text = Convert.ToString(
                row.Cells["Username"].Value);

            cmbRole.SelectedItem = Convert.ToString(
                row.Cells["Role"].Value);

            txtMaxApprovalAmount.Text = Convert.ToDecimal(
                row.Cells["MaxApprovalAmount"].Value).ToString("N2");

            chkIsActive.Checked = Convert.ToBoolean(
                row.Cells["IsActive"].Value);

            // Password fields remain empty for security.
            txtCurrentPassword.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();


        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            try
            {
                List<User> users = _userManager.GetAll();

                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    users = users.FindAll(user =>
                        user.FullName.IndexOf(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) >= 0
                        ||
                        user.Username.IndexOf(
                            keyword,
                            StringComparison.OrdinalIgnoreCase) >= 0
                    );
                }

                dgvUsers.DataSource = null;
                dgvUsers.DataSource = users;

                if (dgvUsers.Columns["PasswordHash"] != null)
                    dgvUsers.Columns["PasswordHash"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching users: " + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
       string.IsNullOrWhiteSpace(txtLastName.Text) ||
       string.IsNullOrWhiteSpace(txtUsername.Text) ||
       string.IsNullOrWhiteSpace(txtPassword.Text) ||
       string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
       cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal maxApprovalAmount;
            if (!decimal.TryParse(
                txtMaxApprovalAmount.Text,
                out maxApprovalAmount) ||
                maxApprovalAmount < 0)
            {
                MessageBox.Show(
                    "Please enter a valid non-negative maximum approval amount.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaxApprovalAmount.Focus();
                return;
            }

            string selectedRole = cmbRole.SelectedItem.ToString();

            if ((selectedRole == "Admin" ||
                 selectedRole == "Cashier/Teller" ||
                 selectedRole == "Borrower") &&
                maxApprovalAmount != 0)
            {
                MessageBox.Show(
                    "Only Loan Officers can have a maximum approval amount greater than zero.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaxApprovalAmount.Focus();
                return;
            }

            try
            {
                User user = new User
                {
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString(),
                    IsActive = chkIsActive.Checked,
                    MaxApprovalAmount = maxApprovalAmount
                };

                _userManager.Add(user, txtPassword.Text, UserSession.CurrentUser.UserId);

                MessageBox.Show(
                    "User account created successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                btnClear_Click(sender, e);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error creating user: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show(
                    "Please select a user first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text) ||
                string.IsNullOrWhiteSpace(txtUsername.Text) ||
                cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please complete all required fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }


            decimal maxApprovalAmount;

            if (!decimal.TryParse(
                txtMaxApprovalAmount.Text,
                out maxApprovalAmount) ||
                maxApprovalAmount < 0)
            {
                MessageBox.Show(
                    "Please enter a valid non-negative maximum approval amount.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaxApprovalAmount.Focus();
                return;
            }

            string selectedRole = cmbRole.SelectedItem.ToString();

            if ((selectedRole == "Admin" ||
                 selectedRole == "Cashier/Teller" ||
                 selectedRole == "Borrower") &&
                maxApprovalAmount != 0)
            {
                MessageBox.Show(
                    "Only Loan Officers can have a maximum approval amount greater than zero.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMaxApprovalAmount.Focus();
                return;
            }

            try
            {
                User user = new User
                {
                    UserId = _selectedUserId,
                    FirstName = txtFirstName.Text.Trim(),
                    MiddleName = txtMiddleName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Username = txtUsername.Text.Trim(),
                    Role = cmbRole.SelectedItem.ToString(),
                    MaxApprovalAmount = maxApprovalAmount,
                    IsActive = chkIsActive.Checked
                };

                _userManager.Update(user, UserSession.CurrentUser.UserId);

                MessageBox.Show(
                    "User account updated successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                btnClear_Click(sender, e);
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error updating user: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show(
                    "Please select a user first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show(
                    "Please complete all password fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "New passwords do not match.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool changed = _userManager.ChangePassword(
                    _selectedUserId,
                    txtCurrentPassword.Text,
                    txtPassword.Text);

                if (changed)
                {
                    MessageBox.Show(
                        "Password changed successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    txtCurrentPassword.Clear();
                    txtPassword.Clear();
                    txtConfirmPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error changing password: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Please select a user first.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text))
            {
                MessageBox.Show("Please enter and confirm the new password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _userManager.ResetPasswordByAdmin(
                    UserSession.CurrentUser.UserId,
                    _selectedUserId,
                    txtPassword.Text);

                MessageBox.Show("User password reset successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCurrentPassword.Clear();
                txtPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error resetting password: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
