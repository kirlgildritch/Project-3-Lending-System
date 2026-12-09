using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Security;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace LendingSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserManager _userManager;
        public LoginForm()
        {
            InitializeComponent();

            ApplyRoundedCorners(panelLoginCard, 16);
            ApplyRoundedCorners(panelBrandIcon, 10);
            panelLoginCard.Resize += (sender, args) => ApplyRoundedCorners(panelLoginCard, 16);
            panelBrandIcon.Resize += (sender, args) => ApplyRoundedCorners(panelBrandIcon, 10);

            _userManager = new UserManager(new UserRepository());
        }

        private static void ApplyRoundedCorners(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            int diameter = System.Math.Min(radius * 2, System.Math.Min(control.Width, control.Height));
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

        private void btnLogin_Click(object sender, System.EventArgs e)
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
                    MessageBoxIcon.Warning
                );

                return;
            }

            var user = _userManager.Authenticate(username, password);

            if (user == null)
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                txtPassword.Clear();
                txtPassword.Focus();

                return;
            }

            UserSession.StartSession(user);
            this.Hide();

            using (MainForm mainForm = new MainForm())
            {
                mainForm.ShowDialog();
            }

            this.Close();


            MessageBox.Show(
                "Welcome, " + user.FullName + "!",
                "Login Successful",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
