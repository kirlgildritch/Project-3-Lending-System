using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Security;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    public partial class ChangePasswordForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly int _userId;

        public ChangePasswordForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
                UserSession.CurrentUser?.IsActive != true)
                return;

            _userId = UserSession.CurrentUser.UserId;
            lblAccount.Values.Text = $"Signed in as {UserSession.CurrentUser.Username}";
            btnSave.Enabled = true;
            btnSave.Click += ChangePassword;
        }

        private void ChangePassword(object sender, EventArgs e)
        {
            UserFormSupport.Save(this, () =>
            {
                if (UserSession.CurrentUser?.UserId != _userId)
                    throw new UnauthorizedAccessException("Please sign in again.");

                if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text))
                    throw new ArgumentException("Enter your current password.");

                UserFormSupport.ValidatePassword(txtNewPassword.Text, txtConfirmPassword.Text);
                var manager = new UserManager(new UserRepository());
                return manager.ChangePassword(_userId, txtCurrentPassword.Text, txtNewPassword.Text);
            }, "Password changed successfully!");
        }
    }
}
