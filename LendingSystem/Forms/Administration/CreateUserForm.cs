using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace LendingSystem.Forms.Administration
{
    public partial class CreateUserForm : LendingSystem.Forms.Base.AppForm
    {
        public CreateUserForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            UserFormSupport.InitializeRoles(cmbRole, txtMaxApprovalAmount);
            btnAdd.Enabled = UserFormSupport.IsAdmin;
            btnAdd.Click += CreateAccount;
        }

        private void CreateAccount(object sender, EventArgs e)
        {
            UserFormSupport.Save(this, () =>
            {
                User account = UserFormSupport.ReadAccount(
                    txtFirstName.Text, txtMiddleName.Text, txtLastName.Text, txtUsername.Text,
                    cmbRole.SelectedItem as string, txtMaxApprovalAmount.Text, chkIsActive.Checked);
                UserFormSupport.ValidatePassword(txtPassword.Text, txtConfirmPassword.Text);

                var manager = new UserManager(new UserRepository());
                return manager.Add(account, txtPassword.Text, UserSession.CurrentUser.UserId) > 0;
            }, "User account created successfully!");
        }
    }
}
