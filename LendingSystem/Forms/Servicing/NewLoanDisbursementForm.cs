using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
namespace LendingSystem.Forms
{
    public partial class NewLoanDisbursementForm : BufferedForm
    {
        private readonly CustomerManager _customerManager;
        private readonly LoanManager _loanManager;
        private readonly LoanApplicationManager _applicationManager;
        private readonly UserManager _userManager;
        private readonly PaymentScheduleManager _paymentScheduleManager;
        private readonly Dictionary<int, Customer> _customersById =
            new Dictionary<int, Customer>();

        private List<Loan> _pendingLoans = new List<Loan>();
        private List<Loan> _disbursedLoans = new List<Loan>();
        private bool _showHistory;
        private bool _isLoading;

        public NewLoanDisbursementForm()
        {
            InitializeComponent();

            if (System.ComponentModel.LicenseManager.UsageMode ==
                System.ComponentModel.LicenseUsageMode.Designtime)
            {
                return;
            }

            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(_customerManager);
            _userManager = new UserManager(new UserRepository());
            _applicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                _userManager,
                new LoanApprovalDecisionRepository(),
                new LoanApprovalConditionManager(
                    new LoanApprovalConditionRepository()),
                new LoanProductRepository());
            _paymentScheduleManager = new PaymentScheduleManager();

            colLoanStatus.DataPropertyName = "StatusText";
            btnPendingLoansTab.Click += btnPendingLoansTab_Click;
            btnDisbursementHistoryTab.Click += btnDisbursementHistoryTab_Click;
            txtSearch.TextChanged += txtSearch_TextChanged;
            btnRefresh.Click += btnRefresh_Click;
            btnClearSelection.Click += btnClearSelection_Click;
            btnDisburseLoan.Click += btnDisburseLoan_Click;
            dgvPendingLoans.SelectionChanged += dgvPendingLoans_SelectionChanged;
            dgvPendingLoans.CellDoubleClick += dgvPendingLoans_CellDoubleClick;
            Load += NewLoanDisbursementForm_Load;
        }

        private void NewLoanDisbursementForm_Load(object sender, EventArgs e)
        {
            LoadDisbursementRecords();
        }

        private void LoadDisbursementRecords()
        {
            if (_isLoading)
            {
                return;
            }

            _isLoading = true;
            SetSummaryUnavailable();
            btnRefresh.Enabled = false;

            try
            {
                List<Loan> pendingLoans = _loanManager.GetPendingLoans();
                List<Loan> disbursedLoans = _loanManager.GetDisbursedLoans();
                List<Customer> customers = _customerManager.GetAllCustomers();
                DateTime databaseToday = _loanManager.GetDatabaseCurrentDateTime().Date;

                _pendingLoans = pendingLoans ?? new List<Loan>();
                _disbursedLoans = disbursedLoans ?? new List<Loan>();
                _customersById.Clear();

                if (customers != null)
                {
                    foreach (Customer customer in customers)
                    {
                        if (customer != null && customer.CustomerId > 0)
                        {
                            _customersById[customer.CustomerId] = customer;
                        }
                    }
                }

                List<Loan> releasedToday = _disbursedLoans
                    .Where(loan => loan.DisbursementDate.HasValue &&
                                   loan.DisbursementDate.Value.Date == databaseToday)
                    .ToList();

                lblPendingLoansCount.Values.Text =
                    _pendingLoans.Count.ToString(CultureInfo.CurrentCulture);
                lblReleasedTodayCount.Values.Text =
                    releasedToday.Count.ToString(CultureInfo.CurrentCulture);
                lblReleasedAmountToday.Values.Text = FormatMoney(
                    releasedToday.Sum(loan => loan.LoanAmount));

                DisplayCurrentTab();
            }
            catch (Exception ex)
            {
                _pendingLoans.Clear();
                _disbursedLoans.Clear();
                _customersById.Clear();
                dgvPendingLoans.DataSource = null;
                ClearSelectionState();

                lblPendingLoansCount.Values.Text = "Unavailable";
                lblReleasedTodayCount.Values.Text = "Unavailable";
                lblReleasedAmountToday.Values.Text = "Unavailable";
                lblRecordCount.Values.Text = "Disbursement records could not be loaded.";

                MessageBox.Show(
                    "Unable to load loan disbursement records.\n\n" + ex.Message,
                    "Load Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isLoading = false;
                btnRefresh.Enabled = true;
            }
        }

        private void DisplayCurrentTab()
        {
            btnPendingLoansTab.Checked = !_showHistory;
            btnDisbursementHistoryTab.Checked = _showHistory;
            btnDisburseLoan.Values.Text = _showHistory
                ? "View Details"
                : "Process Disbursement";
            lblSelectedLoan.Values.Text = _showHistory
                ? "Select a completed disbursement to view its details."
                : "Select a loan to process its release.";
            colLoanStatus.HeaderText = _showHistory
                ? "Disbursement date"
                : "Status";

            string search = txtSearch.Text.Trim();
            List<Loan> loans = _showHistory ? _disbursedLoans : _pendingLoans;
            List<LoanGridRow> rows = new List<LoanGridRow>();

            foreach (Loan loan in loans)
            {
                if (loan == null)
                {
                    continue;
                }

                Customer customer;
                string customerName = _customersById.TryGetValue(
                    loan.CustomerId, out customer)
                    ? customer.Fullname ?? string.Empty
                    : "Customer record not found";

                string loanId = loan.LoanId.ToString(CultureInfo.CurrentCulture);
                if (!string.IsNullOrWhiteSpace(search) &&
                    loanId.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) < 0 &&
                    customerName.IndexOf(search, StringComparison.CurrentCultureIgnoreCase) < 0)
                {
                    continue;
                }

                rows.Add(new LoanGridRow
                {
                    Loan = loan,
                    LoanId = loan.LoanId,
                    CustomerName = customerName,
                    LoanAmount = loan.LoanAmount,
                    TotalPayable = loan.TotalPayable,
                    StatusText = _showHistory
                        ? loan.DisbursementDate.HasValue
                            ? loan.DisbursementDate.Value.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture)
                            : "Unavailable"
                        : loan.LoanStatus
                });
            }

            dgvPendingLoans.DataSource = null;
            dgvPendingLoans.DataSource = rows;
            dgvPendingLoans.ClearSelection();
            dgvPendingLoans.CurrentCell = null;

            string emptyMessage = _showHistory
                ? "No completed disbursements match the current search."
                : "No loans awaiting release match the current search.";
            lblRecordCount.Values.Text = rows.Count == 0
                ? emptyMessage
                : rows.Count.ToString(CultureInfo.CurrentCulture) +
                  (rows.Count == 1 ? " loan shown" : " loans shown");

            ClearSelectionState();
        }

        private void btnPendingLoansTab_Click(object sender, EventArgs e)
        {
            _showHistory = false;
            DisplayCurrentTab();
        }

        private void btnDisbursementHistoryTab_Click(object sender, EventArgs e)
        {
            _showHistory = true;
            DisplayCurrentTab();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (!_isLoading)
            {
                DisplayCurrentTab();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDisbursementRecords();
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            dgvPendingLoans.ClearSelection();
            dgvPendingLoans.CurrentCell = null;
            ClearSelectionState();
        }

        private void dgvPendingLoans_SelectionChanged(object sender, EventArgs e)
        {
            LoanGridRow row = GetSelectedRow();
            if (row == null || !UserSession.CanProcessTransactions)
            {
                ClearSelectionState();
                return;
            }

            Customer customer;
            bool hasCustomer = _customersById.TryGetValue(
                row.Loan.CustomerId, out customer);

            lblSelectedLoan.Values.Text = _showHistory
                ? "Loan #" + row.LoanId + " · Disbursed " + row.StatusText
                : "Loan #" + row.LoanId + " · " + row.CustomerName + " · Awaiting release";

            btnClearSelection.Enabled = true;
            btnDisburseLoan.Enabled = _showHistory
                ? row.Loan.DisbursementDate.HasValue && row.Loan.DisbursedBy.HasValue
                : hasCustomer && row.Loan.LoanStatus == "Pending" &&
                  !row.Loan.DisbursementDate.HasValue &&
                  !row.Loan.DisbursedBy.HasValue &&
                  row.Loan.TotalPayable > 0m;
        }

        private void dgvPendingLoans_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && btnDisburseLoan.Enabled)
            {
                btnDisburseLoan_Click(sender, EventArgs.Empty);
            }
        }

        private void btnDisburseLoan_Click(object sender, EventArgs e)
        {
            if (!UserSession.CanProcessTransactions)
                return;

            LoanGridRow row = GetSelectedRow();
            if (row == null)
            {
                MessageBox.Show(
                    _showHistory
                        ? "Select a completed disbursement first."
                        : "Select a loan awaiting release first.",
                    "No Loan Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Loan loan = _loanManager.GetById(row.LoanId);
                if (loan == null)
                {
                    throw new InvalidOperationException("The selected loan no longer exists.");
                }

                Customer customer = _customerManager.GetCustomerById(loan.CustomerId);
                LoanApplication application = _applicationManager.GetById(loan.ApplicationId);

                if (_showHistory)
                {
                    User releasedBy = loan.DisbursedBy.HasValue
                        ? _userManager.GetById(loan.DisbursedBy.Value)
                        : null;
                    List<PaymentSchedule> schedules =
                        _paymentScheduleManager.GetByLoanId(loan.LoanId);

                    using (NewDisbursementDetailsForm detailsForm =
                        new NewDisbursementDetailsForm(
                            loan,
                            customer,
                            application,
                            releasedBy,
                            schedules))
                    {
                        detailsForm.ShowDialog(this);
                    }

                    return;
                }

                if (customer == null)
                {
                    throw new InvalidOperationException(
                        "The selected loan has no matching customer record. Disbursement cannot continue.");
                }

                using (NewProcessDisbursementForm processForm =
                    new NewProcessDisbursementForm(
                        loan,
                        customer,
                        application,
                        _loanManager))
                {
                    if (processForm.ShowDialog(this) == DialogResult.OK)
                    {
                        LoadDisbursementRecords();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the selected disbursement record.\n\n" + ex.Message,
                    "Disbursement Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private LoanGridRow GetSelectedRow()
        {
            if (dgvPendingLoans.SelectedRows.Count == 0)
            {
                return null;
            }

            return dgvPendingLoans.SelectedRows[0].DataBoundItem as LoanGridRow;
        }

        private void ClearSelectionState()
        {
            btnClearSelection.Enabled = false;
            btnDisburseLoan.Enabled = false;
            lblSelectedLoan.Values.Text = _showHistory
                ? "Select a completed disbursement to view its details."
                : "Select a loan to process its release.";
        }

        private void SetSummaryUnavailable()
        {
            lblPendingLoansCount.Values.Text = "Unavailable";
            lblReleasedTodayCount.Values.Text = "Unavailable";
            lblReleasedAmountToday.Values.Text = "Unavailable";
        }

        private static string FormatMoney(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private sealed class LoanGridRow
        {
            public Loan Loan { get; set; }
            public int LoanId { get; set; }
            public string CustomerName { get; set; }
            public decimal LoanAmount { get; set; }
            public decimal TotalPayable { get; set; }
            public string StatusText { get; set; }
        }
    }
}
