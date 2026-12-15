using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    public partial class ManageUserForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly User _account;

        public ManageUserForm()
        {
            InitializeComponent();
        }

        internal ManageUserForm(User account) : this()
        {
            _account = account ?? throw new ArgumentNullException(nameof(account));
            if (!UserFormSupport.IsAdmin)
                return;

            bool isOwnAccount = account.UserId == UserSession.CurrentUser.UserId;
            lblUserDescription.Values.Text = $"User #{account.UserId} · {account.FullName}";
            lblAccountStatus.Values.Text = account.IsActive ? "Active" : "Inactive";
            lblProfileName.Values.Text = account.FullName;
            lblProfileDescription.Values.Text = $"{account.Username} · {account.Role}";
            lblInitials.Values.Text = UserFormSupport.GetInitials(account.FullName);

            UserFormSupport.InitializeRoles(cmbRole, txtMaxApprovalAmount);
            txtFirstName.Text = account.FirstName;
            txtMiddleName.Text = account.MiddleName;
            txtLastName.Text = account.LastName;
            txtUsername.Text = account.Username;
            cmbRole.SelectedItem = account.Role;
            txtMaxApprovalAmount.Text = account.MaxApprovalAmount.ToString("N2");
            chkIsActive.Checked = account.IsActive;
            txtFirstName.Enabled = true;
            txtMiddleName.Enabled = true;
            txtLastName.Enabled = true;
            txtUsername.Enabled = true;
            cmbRole.Enabled = true;
            chkIsActive.Enabled = !isOwnAccount;
            btnUpdate.Enabled = true;
            btnResetPassword.Enabled = true;
            if (isOwnAccount)
            {
                btnResetPassword.Values.Text = "Change Password";
                lblPasswordDescription.Values.Text = "Enter your current password to change it.";
            }

            btnResetPassword.Click += ManagePassword;
            btnUpdate.Click += SaveChanges;
        }

        private void ManagePassword(object sender, EventArgs e)
        {
            if (!UserFormSupport.IsAdmin)
                return;

            using (Form dialog = _account.UserId == UserSession.CurrentUser.UserId
                ? (Form)new ChangePasswordForm()
                : new ResetPasswordForm(_account))
            {
                dialog.ShowDialog(this);
            }
        }

        private void SaveChanges(object sender, EventArgs e)
        {
            UserFormSupport.Save(this, () =>
            {
                User changes = UserFormSupport.ReadAccount(
                    txtFirstName.Text, txtMiddleName.Text, txtLastName.Text, txtUsername.Text,
                    cmbRole.SelectedItem as string, txtMaxApprovalAmount.Text, chkIsActive.Checked);
                changes.UserId = _account.UserId;
                var manager = new UserManager(new UserRepository());
                User current = UserSession.CurrentUser;
                if (!manager.Update(changes, current.UserId))
                    return false;

                if (current.UserId == changes.UserId)
                {
                    current.FirstName = changes.FirstName;
                    current.MiddleName = changes.MiddleName;
                    current.LastName = changes.LastName;
                    current.Username = changes.Username;
                    current.Role = changes.Role;
                    current.MaxApprovalAmount = changes.MaxApprovalAmount;
                }

                return true;
            }, "User account updated successfully!");
        }
    }
}
