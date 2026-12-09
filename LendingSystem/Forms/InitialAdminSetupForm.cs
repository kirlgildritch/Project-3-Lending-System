using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class InitialAdminSetupForm : Form
    {
        private readonly UserManager _userManager;
        public InitialAdminSetupForm()
        {
            InitializeComponent();

            ApplyRoundedCorners(panelSetupCard, 16);
            ApplyRoundedCorners(panelBrandIcon, 10);
            panelSetupCard.Resize += (sender, args) => ApplyRoundedCorners(panelSetupCard, 16);
            panelBrandIcon.Resize += (sender, args) => ApplyRoundedCorners(panelBrandIcon, 10);

            _userManager = new UserManager(new UserRepository());
        }

        private static void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            int diameter = Math.Min(radius * 2, Math.Min(control.Width, control.Height));
            Rectangle bounds = new Rectangle(0, 0, control.Width, control.Height);

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();

                Region previousRegion = control.Region;
                control.Region = new Region(path);
                if (previousRegion != null)
                    previousRegion.Dispose();
            }
        }

        private void btnCreateAdmin_Click(object sender, System.EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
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
                    FullName = fullName,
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
    }

}
