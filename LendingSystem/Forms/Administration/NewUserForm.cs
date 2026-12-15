using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms.Administration
{
    public partial class NewUserForm : BufferedForm
    {
        private readonly UserManager _manager;
        private List<User> _users;

        public event EventHandler CurrentAccountUpdated;

        public NewUserForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _manager = new UserManager(new UserRepository());
            foreach (string role in UserManager.AllowedRoles)
                cmbRoleFilter.Items.Add(role);

            Load += (sender, args) => LoadUsers();
            btnAdd.Click += CreateUser;
            btnUpdate.Click += ManageUser;
            btnRefresh.Click += (sender, args) => LoadUsers();
            btnClear.Click += (sender, args) => ClearSelection();
            txtSearch.TextChanged += (sender, args) => FilterUsers();
            cmbRoleFilter.SelectedIndexChanged += (sender, args) => FilterUsers();
            cmbStatusFilter.SelectedIndexChanged += (sender, args) => FilterUsers();
            dgvUsers.SelectionChanged += (sender, args) => UpdateSelection();
            dgvUsers.CellFormatting += FormatStatus;
        }

        private User SelectedUser => dgvUsers.SelectedRows.Count == 0
            ? null : dgvUsers.SelectedRows[0].DataBoundItem as User;

        private void LoadUsers()
        {
            if (!UserFormSupport.IsAdmin)
            {
                Close();
                return;
            }

            try
            {
                _users = _manager.GetAll();
                foreach (User user in _users)
                    user.PasswordHash = null;

                int activeCount = _users.Count(user => user.IsActive);
                lblTotalUsersCount.Values.Text = _users.Count.ToString();
                lblActiveUsersCount.Values.Text = activeCount.ToString();
                lblInactiveUsersCount.Values.Text = (_users.Count - activeCount).ToString();
                btnAdd.Enabled = true;
            }
            catch (Exception)
            {
                _users = null;
                lblTotalUsersCount.Values.Text = "Unavailable";
                lblActiveUsersCount.Values.Text = "Unavailable";
                lblInactiveUsersCount.Values.Text = "Unavailable";
            }

            FilterUsers();
        }

        private void FilterUsers()
        {
            string search = txtSearch.Text.Trim();
            string role = cmbRoleFilter.SelectedItem as string;
            string status = cmbStatusFilter.SelectedItem as string;
            var rows = _users?.Where(user =>
                (cmbRoleFilter.SelectedIndex <= 0 || user.Role == role) &&
                (cmbStatusFilter.SelectedIndex <= 0 || user.IsActive == (status == "Active")) &&
                (user.UserId.ToString().IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 user.FullName.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 ||
                 user.Username.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)).ToList();

            dgvUsers.DataSource = rows;
            ClearSelection();
            lblRecordCount.Values.Text = rows == null
                ? "Accounts unavailable. Click Refresh to try again."
                : rows.Count == 1 ? "1 user shown" : $"{rows.Count} users shown";
        }

        private void FormatStatus(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == colIsActive.Index && e.Value is bool active)
            {
                e.Value = active ? "Active" : "Inactive";
                e.FormattingApplied = true;
            }
        }

        private void ClearSelection()
        {
            dgvUsers.ClearSelection();
            dgvUsers.CurrentCell = null;
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            User selected = SelectedUser;
            btnClear.Enabled = selected != null;
            btnUpdate.Enabled = selected != null && UserFormSupport.IsAdmin;
            lblSelectedUser.Values.Text = selected == null
                ? "Select a user to manage their account."
                : $"User #{selected.UserId} · {selected.FullName}";
        }

        private void CreateUser(object sender, EventArgs e)
        {
            if (!UserFormSupport.IsAdmin)
                return;

            using (var dialog = new CreateUserForm())
            {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    LoadUsers();
            }
        }

        private void ManageUser(object sender, EventArgs e)
        {
            User selected = SelectedUser;
            if (selected == null || !UserFormSupport.IsAdmin)
                return;

            User account;
            try
            {
                account = _manager.GetById(selected.UserId);
            }
            catch (Exception)
            {
                MessageBox.Show(this, "Unable to load the selected account. Refresh and try again.",
                    Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (account == null)
            {
                MessageBox.Show(this, "This account no longer exists.", Text);
                LoadUsers();
                return;
            }

            account.PasswordHash = null;
            using (var dialog = new ManageUserForm(account))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
            }

            if (account.UserId == UserSession.CurrentUser.UserId)
                CurrentAccountUpdated?.Invoke(this, EventArgs.Empty);

            if (!IsDisposed && UserFormSupport.IsAdmin)
                LoadUsers();
        }
    }
}
