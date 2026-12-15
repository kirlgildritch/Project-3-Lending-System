using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Forms.Shell;
using LendingSystem.Managers;
using LendingSystem.Security;
using System;
using System.Windows.Forms;
namespace LendingSystem.Forms.Authentication
{
    public partial class LoginForm : BufferedForm
    {

        private readonly UserManager _userManager;
        public LoginForm()
        {
            InitializeComponent();

            _userManager = new UserManager(new UserRepository());
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your username and password.",
                    "Login Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Models.User user;
            try
            {
                user = _userManager.Authenticate(username, password);
            }
            catch (Microsoft.Data.SqlClient.SqlException)
            {
                txtPassword.Clear();
                MessageBox.Show(this, "Sign in is unavailable. Please contact your administrator.",
                    "Sign In", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (user == null)
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();

                return;
            }

            UserSession.StartSession(user);
            Hide();
            txtUsername.Clear();
            txtPassword.Clear();
            SetPasswordHidden(true);

            try
            {
                using (var mainForm = new NewMainForm())
                    mainForm.ShowDialog();
            }
            finally
            {
                try
                {
                    _userManager.RecordSignOut(user.UserId);
                }
                catch (Microsoft.Data.SqlClient.SqlException)
                {
                    MessageBox.Show("Sign-out could not be recorded. Please notify your administrator.",
                        "Audit Logs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            // Sign Out ends the session. Closing the workspace directly exits the app.
            if (UserSession.IsAuthenticated)
            {
                UserSession.EndSession();
                Close();
                return;
            }

            Show();
            txtUsername.Focus();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            SetPasswordHidden(!txtPassword.UseSystemPasswordChar);
        }

        private void SetPasswordHidden(bool isHidden)
        {
            txtPassword.UseSystemPasswordChar = isHidden;
            txtPassword.PasswordChar = '\0';

            btnTogglePassword.Image = isHidden
                ? Properties.Resources.eye
                : Properties.Resources.eye_off;

            btnTogglePassword.ToolTipTitle = isHidden
                ? "Show password"
                : "Hide password";
        }
    }
}
