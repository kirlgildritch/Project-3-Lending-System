
using Krypton.Toolkit;
using LendingSystem.Forms.Administration;
using LendingSystem.Forms.Cashier;
using LendingSystem.Forms.Customers;
using LendingSystem.Forms.Dashboard;
using LendingSystem.Forms.LoanApplications;
using LendingSystem.Forms.LoanProducts;
using LendingSystem.Managers;
using LendingSystem.Security;
using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace LendingSystem.Forms.Shell
{
    public partial class NewMainForm : LendingSystem.Forms.Base.AppForm
    {
        private const string CashierRole = "Cashier/Teller";

        private Form _currentModule;
        public NewMainForm()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            btnAuditLogs.Visible = false;

            if (!UserSession.IsAuthenticated)
            {
                Shown += (s, e) => Close();
                return;
            }

            if (!HasRole("Admin", "Loan Officer", CashierRole))
            {
                Shown += (s, e) =>
                {
                    MessageBox.Show(
                        this,
                        "Your account does not have an authorized role.",
                        "Access Denied",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    UserSession.EndSession();
                    Close();
                };

                return;
            }

            btnReports.Click += btnReports_Click;
            btnAuditLogs.Click += btnAuditLogs_Click;

            ApplyRoleBasedAccess();

            OpenDashboard();
        }

        #region Role and Access Control

        private bool HasRole(params string[] allowedRoles)
        {
            if (!UserSession.IsAuthenticated ||
                UserSession.CurrentUser == null)
            {
                return false;
            }

            string currentRole = UserSession.CurrentUser.Role;

            foreach (string role in allowedRoles)
            {
                if (string.Equals(
                    currentRole,
                    role,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }

        private bool RequireRole(params string[] allowedRoles)
        {
            return RequireAccess(HasRole(allowedRoles));
        }

        private bool RequireAccess(bool allowed)
        {
            if (allowed)
                return true;

            MessageBox.Show(
                this,
                "You are not authorized to access this module.",
                "Access Denied",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            return false;
        }

        private void ApplyRoleBasedAccess()
        {
            if (!UserSession.IsAuthenticated)
                return;

            var user = UserSession.CurrentUser;

            btnAccount.SetAccount(
                user.FullName,
                user.Role,
                UserFormSupport.GetInitials(user.FullName));

            bool isAdmin = HasRole("Admin");
            bool isLoanOfficer = HasRole("Loan Officer");
            bool isCashier = HasRole(CashierRole);

            bool canAccessOrigination =
                isAdmin || isLoanOfficer;

            bool canAccessTransactions = UserSession.CanProcessTransactions;

            // Dashboard
            btnDashboard.Visible =
                isAdmin || isLoanOfficer || isCashier;

            // Origination
            lblOrigination.Visible = canAccessOrigination;

            btnCustomers.Visible = canAccessOrigination;

            btnLoanApplications.Visible =
                canAccessOrigination;

            btnLoanApprovals.Visible =
                canAccessOrigination;

            // Servicing
            lblServicing.Visible = canAccessTransactions;

            btnLoanDisbursement.Visible =
                canAccessTransactions;

            btnPaymentProcessing.Visible =
                canAccessTransactions;

            btnCashierTransactions.Visible = isCashier;

            // Loan Accounts
            // Enable after completing the module.
            btnLoanAccounts.Visible = false;

            // Monitoring
            lblMonitoring.Visible = isCashier;

            btnReports.Visible = isCashier;

            btnReports.Values.Text =
                isCashier ? "Daily Reports" : "Reports";

            // Administration
            lblAdministration.Visible = isAdmin;

            btnLoanProducts.Visible = isAdmin;
            btnUsers.Visible = isAdmin;
            btnAuditLogs.Visible = UserFormSupport.IsAdmin;
        }

        #endregion

        #region Cashier Navigation

        private void OpenCashierTransactions(object sender, EventArgs e)
        {
            if (!RequireRole(CashierRole))
                return;

            checkSetNavigation.CheckedButton = btnCashierTransactions;
            OpenModule(
                new CashierTransactionForm(),
                "Transaction History");
        }

        private void btnReports_Click(
            object sender, EventArgs e)
        {
            OpenCashierDailyReport(sender, e);
        }

        private void OpenCashierDailyReport(object sender, EventArgs e)
        {
            if (!RequireRole(CashierRole))
                return;

            OpenModule(
                new CashierDailyReportForm(),
                "Daily Cashier Report");
        }

        #endregion

        #region Dashboard

        private void OpenDashboard()
        {
            if (!RequireRole("Admin", "Loan Officer", CashierRole))
                return;

            checkSetNavigation.CheckedButton =
                btnDashboard;

            if (HasRole(CashierRole))
            {
                var dashboard = new CashierDashboardForm();
                dashboard.ViewAllTransactionsRequested += OpenCashierTransactions;
                OpenModule(dashboard, "Cashier Dashboard");

                return;
            }

            var loanDashboard = new DashboardForm();
            loanDashboard.AttentionDestinationRequested +=
                Dashboard_AttentionDestinationRequested;
            OpenModule(loanDashboard, "Dashboard");
        }

        private void btnDashboard_Click(
            object sender, EventArgs e)
        {
            OpenDashboard();
        }

        #endregion

        #region Module Navigation

        private void OpenModule(Form module, string title)
        {
            if (!UserSession.IsAuthenticated)
            {
                module.Dispose();
                return;
            }

            if (_currentModule != null &&
                !_currentModule.IsDisposed)
            {
                _currentModule.Close();

                if (!_currentModule.IsDisposed)
                {
                    module.Dispose();
                    return;
                }
            }

            _currentModule = module;

            module.TopLevel = false;

            module.FormBorderStyle =
                FormBorderStyle.None;

            module.Dock = DockStyle.Fill;

            panelContent.Controls.Add(module);

            lblHeaderTitle.Values.Text = title;

            module.Show();
            module.BringToFront();
        }

        private void btnCustomers_Click(
            object sender, EventArgs e)
        {
            if (!RequireRole("Admin", "Loan Officer"))
                return;

            OpenModule(
                new NewCustomerForm(),
                "Customers");
        }

        private void btnLoanApplications_Click(
            object sender, EventArgs e)
        {
            OpenLoanApplications();
        }

        private void OpenLoanApplications()
        {
            if (!RequireRole("Admin", "Loan Officer"))
                return;

            checkSetNavigation.CheckedButton = btnLoanApplications;
            OpenModule(
                new LoanApplicationForm(),
                "Loan Applications");
        }

        private void btnLoanApprovals_Click(
            object sender, EventArgs e)
        {
            OpenLoanApprovals();
        }

        private void OpenLoanApprovals()
        {
            if (!RequireRole("Admin", "Loan Officer"))
                return;

            checkSetNavigation.CheckedButton = btnLoanApprovals;
            OpenModule(
                new LoanApprovalForm(),
                "Loan Approvals");
        }

        private void btnLoanDisbursement_Click(
            object sender, EventArgs e)
        {
            OpenLoanDisbursement();
        }

        private void OpenLoanDisbursement()
        {
            if (!RequireAccess(UserSession.CanProcessTransactions))
                return;

            checkSetNavigation.CheckedButton = btnLoanDisbursement;
            OpenModule(
                new NewLoanDisbursementForm(),
                "Loan Disbursement");
        }

        private void btnPaymentProcessing_Click(
            object sender, EventArgs e)
        {
            OpenPaymentProcessing();
        }

        private void OpenPaymentProcessing()
        {
            if (!RequireAccess(UserSession.CanProcessTransactions))
                return;

            checkSetNavigation.CheckedButton = btnPaymentProcessing;
            OpenModule(
                new NewPaymentProcessingForm(),
                "Payment Processing");
        }

        private void Dashboard_AttentionDestinationRequested(
            DashboardForm.AttentionDestination destination)
        {
            switch (destination)
            {
                case DashboardForm.AttentionDestination.PendingApplications:
                    OpenLoanApplications();
                    break;
                case DashboardForm.AttentionDestination.AwaitingApproval:
                    OpenLoanApprovals();
                    break;
                case DashboardForm.AttentionDestination.PendingDisbursement:
                    OpenLoanDisbursement();
                    break;
                case DashboardForm.AttentionDestination.PaymentsDueToday:
                case DashboardForm.AttentionDestination.OverdueLoans:
                    OpenPaymentProcessing();
                    break;
            }
        }

        private void btnLoanProducts_Click(
            object sender, EventArgs e)
        {
            if (!RequireRole("Admin"))
                return;

            OpenModule(
                new NewLoanProductForm(),
                "Loan Products");
        }

        private void btnUsers_Click(
            object sender, EventArgs e)
        {
            if (!RequireRole("Admin") ||
                !UserFormSupport.IsAdmin)
            {
                return;
            }

            var users = new NewUserForm();

            users.CurrentAccountUpdated +=
                CurrentAccountUpdated;

            OpenModule(
                users,
                "User Management");
        }

        private void btnAuditLogs_Click(object sender, EventArgs e)
        {
            if (!RequireRole("Admin") || !UserFormSupport.IsAdmin)
                return;

            OpenModule(new AuditLogForm(), "Audit Logs");
        }

        #endregion

        #region Account Management

        private void CurrentAccountUpdated(
            object sender, EventArgs e)
        {
            if (!HasRole("Admin", "Loan Officer", CashierRole))
            {
                UserSession.EndSession();
                Close();
                return;
            }

            ApplyRoleBasedAccess();

            if (!UserFormSupport.IsAdmin)
            {
                OpenDashboard();
            }
        }

        private void ChangePassword(
            object sender, EventArgs e)
        {
            if (!UserSession.IsAuthenticated)
                return;

            using (var dialog = new ChangePasswordForm())
            {
                dialog.ShowDialog(this);
            }
        }

        private void SignOut(
            object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                this,
                "Are you sure you want to sign out?",
                "Confirm Sign Out",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                UserSession.EndSession();
                Close();
            }
        }

        #endregion

    }
}
