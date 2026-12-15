using LendingSystem.Data;
using LendingSystem.Forms.Authentication;
using LendingSystem.Managers;
using LendingSystem.Services;
using LendingSystem.Theme;
using System;
using System.Windows.Forms;
namespace LendingSystem
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args != null &&
                args.Length == 1 &&
                string.Equals(args[0], "--run-penalty-job", StringComparison.Ordinal))
            {
                try
                {
                    PenaltyJobRunner runner = new PenaltyJobRunner();
                    Environment.ExitCode = runner.Run();
                }
                catch
                {
                    Environment.ExitCode = 2;
                }

                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppTheme.Initialize();



            UserManager userManager =
                new UserManager(new UserRepository());

            if (userManager.GetAll().Count == 0)
            {
                using (InitialAdminSetupForm setupForm =
                    new InitialAdminSetupForm())
                {
                    if (setupForm.ShowDialog() != DialogResult.OK)
                        return;
                }
            }

            Application.Run(new LoginForm());
        }
    }
}
