using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    public partial class ResetPasswordForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly int _targetUserId;

        public ResetPasswordForm()
        {
            InitializeComponent();
        }

        internal ResetPasswordForm(User account) : this()
        {
            _targetUserId = account.UserId;
            lblAccount.Values.Text = $"User #{account.UserId} · {account.Username}";
            btnSave.Enabled = UserFormSupport.IsAdmin && _targetUserId != UserSession.CurrentUser.UserId;
            btnSave.Click += ResetPassword;
        }

        private void ResetPassword(object sender, EventArgs e)
        {
            UserFormSupport.Save(this, () =>
            {
                if (!UserFormSupport.IsAdmin || _targetUserId == UserSession.CurrentUser.UserId)
                    throw new UnauthorizedAccessException("Only an administrator can reset another user's password.");

                UserFormSupport.ValidatePassword(txtNewPassword.Text, txtConfirmPassword.Text);
                var manager = new UserManager(new UserRepository());
                return manager.ResetPasswordByAdmin(UserSession.CurrentUser.UserId,
                    _targetUserId, txtNewPassword.Text);
            }, "User password reset successfully!");
        }
    }
}
