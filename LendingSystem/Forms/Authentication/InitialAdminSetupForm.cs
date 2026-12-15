using Krypton.Toolkit;
using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Windows.Forms;
namespace LendingSystem.Forms.Authentication
{
    public partial class InitialAdminSetupForm : BufferedForm
    {
        private readonly UserManager _userManager;
        public InitialAdminSetupForm()
        {
            InitializeComponent();
            _userManager = new UserManager(new UserRepository());
        }



        private void TogglePassword(KryptonTextBox textBox, ButtonSpecAny button)
        {
            bool isHidden = !textBox.UseSystemPasswordChar;

            textBox.UseSystemPasswordChar = isHidden;
            textBox.PasswordChar = '\0';

            button.Image = isHidden
                ? Properties.Resources.eye
                : Properties.Resources.eye_off;

            button.ToolTipTitle = isHidden
                ? "Show password"
                : "Hide password";
        }

        private void btnToggleConfirmPassword_Click(object sender, EventArgs e)
        {
            TogglePassword(txtConfirmPassword, btnToggleConfirmPassword);
        }

        private void btnCreateAdmin_Click(object sender, EventArgs e)
        {
            string firstName = txtFirstName.Text.Trim();
            string middleName = string.IsNullOrWhiteSpace(txtMiddleName.Text)
                ? null
                : txtMiddleName.Text.Trim();
            string lastName = txtLastName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please complete all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtConfirmPassword.Clear();
                txtConfirmPassword.Focus();

                return;
            }

            try
            {
                User admin = new User
                {
                    FirstName = firstName,
                    MiddleName = middleName,
                    LastName = lastName,
                    Username = username,
                    Role = "Admin",
                    IsActive = true,
                    MaxApprovalAmount = 0
                };

                int userId = _userManager.CreateInitialAdmin(admin, password);

                MessageBox.Show(
                    "Initial administrator account created successfully!",
                    "Setup Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Administrator Setup Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnTogglPassword_Click(object sender, EventArgs e)
        {
            TogglePassword(txtPassword, btnTogglPassword);
        }
    }
}
