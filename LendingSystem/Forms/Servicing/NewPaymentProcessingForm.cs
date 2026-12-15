using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class NewPaymentProcessingForm : BufferedForm
    {
        private readonly CustomerManager _customerManager;
        private readonly LoanManager _loanManager;
        private readonly PaymentManager _paymentManager;

        private readonly Dictionary<int, Loan> _loansById =
            new Dictionary<int, Loan>();
        private readonly Dictionary<int, Customer> _customersById =
            new Dictionary<int, Customer>();

        private List<Loan> _loans = new List<Loan>();
        private List<Payment> _payments = new List<Payment>();
        private List<LoanPaymentRow> _collectibleLoanRows =
            new List<LoanPaymentRow>();
        private bool _isLoading;
        private bool _isLoadingLoansAvailable;
        private bool _isLoadingPenaltyBalancesAvailable;
        private bool _isLoadingPaymentsAvailable;

        public NewPaymentProcessingForm()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(_customerManager);
            _paymentManager = new PaymentManager();

            WireEvents();
            Load += NewPaymentProcessingForm_Load;
        }

        private void WireEvents()
        {
            txtSearch.TextChanged += (sender, args) => BindLoans();
            cmbStatus.SelectedIndexChanged += (sender, args) => BindLoans();
            btnRefresh.Click += btnRefresh_Click;
            dgvCollectibleLoans.SelectionChanged +=
                (sender, args) => UpdateActionState();
            btnClearSelection.Click += btnClearSelection_Click;
            btnViewPaymentHistory.Click += btnViewPaymentHistory_Click;
            btnRecordPayment.Click += btnRecordPayment_Click;
        }

        private void NewPaymentProcessingForm_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                LoadModuleData();
        }

        private void LoadModuleData()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            btnRefresh.Enabled = false;

            try
            {
                LoadLoans();
                LoadPayments();
                UpdateSummaryCards();
            }
            finally
            {
                _isLoading = false;
                btnRefresh.Enabled = true;
            }

            BindLoans();
        }

        private void LoadLoans()
        {
            _loansById.Clear();
            _customersById.Clear();
            _collectibleLoanRows.Clear();
            _isLoadingPenaltyBalancesAvailable = false;

            try
            {
                _loans = _loanManager.GetAllLoans() ?? new List<Loan>();
                foreach (Loan loan in _loans)
                {
                    if (loan != null && loan.LoanId > 0)
                        _loansById[loan.LoanId] = loan;
                }

                _isLoadingLoansAvailable = true;
            }
            catch (Exception ex)
            {
                _loans.Clear();
                _isLoadingLoansAvailable = false;
                ShowLoadError("Unable to load collectible loans.", ex);
            }

            try
            {
                List<Customer> customers =
                    _customerManager.GetAllCustomers() ?? new List<Customer>();
                foreach (Customer customer in customers)
                {
                    if (customer != null && customer.CustomerId > 0)
                        _customersById[customer.CustomerId] = customer;
                }
            }
            catch (Exception ex)
            {
                ShowLoadError(
                    "Customer names could not be loaded. Loan records will remain available.",
                    ex);
            }

            Dictionary<int, decimal> penaltyBalances = null;
            try
            {
                penaltyBalances = _paymentManager.GetOutstandingPenaltyBalances(DateTime.Now);
                _isLoadingPenaltyBalancesAvailable = true;
            }
            catch (Exception ex)
            {
                ShowLoadError("Unable to load outstanding penalty balances.", ex);
            }

            foreach (Loan loan in _loans.Where(item => item != null))
            {
                decimal outstandingPenalties = 0m;
                if (_isLoadingPenaltyBalancesAvailable)
                    penaltyBalances.TryGetValue(loan.LoanId, out outstandingPenalties);

                bool hasScheduleBalance = loan.OutstandingBalance > 0m;
                bool isPenaltyOnlyLoan = loan.LoanStatus == "Fully Paid" &&
                    loan.OutstandingBalance == 0m && outstandingPenalties > 0m;
                bool hasCollectibleStatus = loan.LoanStatus == "Active" ||
                    loan.LoanStatus == "Overdue" || isPenaltyOnlyLoan;
                if (!hasCollectibleStatus)
                    continue;

                Customer customer;
                bool customerFound = _customersById.TryGetValue(
                    loan.CustomerId, out customer);

                _collectibleLoanRows.Add(new LoanPaymentRow
                {
                    LoanId = loan.LoanId,
                    BorrowerName = customerFound
                        ? customer.Fullname ?? string.Empty
                        : "Customer record unavailable",
                    LoanAmount = loan.LoanAmount,
                    OutstandingBalance = loan.OutstandingBalance,
                    OutstandingPenalties = _isLoadingPenaltyBalancesAvailable
                        ? FormatPeso(outstandingPenalties)
                        : "Unavailable",
                    LoanStatus = loan.LoanStatus,
                    CanReceivePayment = _isLoadingPenaltyBalancesAvailable &&
                        (hasScheduleBalance || outstandingPenalties > 0m)
                });
            }
        }

        private void LoadPayments()
        {
            try
            {
                _payments = _paymentManager.GetAll() ?? new List<Payment>();
                _isLoadingPaymentsAvailable = true;
            }
            catch (Exception ex)
            {
                _payments = new List<Payment>();
                _isLoadingPaymentsAvailable = false;
                ShowLoadError("Unable to load payment totals.", ex);
            }
        }

        private void UpdateSummaryCards()
        {
            lblCollectibleLoansValue.Values.Text = _isLoadingLoansAvailable &&
                _isLoadingPenaltyBalancesAvailable
                ? _collectibleLoanRows.Count(row => row.CanReceivePayment)
                    .ToString(CultureInfo.CurrentCulture)
                : "Unavailable";

            if (!_isLoadingPaymentsAvailable)
            {
                lblPaymentsTodayValue.Values.Text = "Unavailable";
                lblCollectedTodayValue.Values.Text = "Unavailable";
                return;
            }

            List<Payment> paymentsToday = _payments
                .Where(payment => payment != null &&
                    payment.PaymentDate.Date == DateTime.Today)
                .ToList();

            lblPaymentsTodayValue.Values.Text =
                paymentsToday.Count.ToString(CultureInfo.CurrentCulture);
            lblCollectedTodayValue.Values.Text = FormatPeso(
                paymentsToday.Sum(payment => payment.PaymentAmount));
        }

        private void BindLoans()
        {
            if (_isLoading)
                return;

            string search = txtSearch.Text.Trim();
            string selectedStatus = cmbStatus.SelectedItem == null
                ? "All Statuses"
                : cmbStatus.SelectedItem.ToString();

            List<LoanPaymentRow> visibleRows = _collectibleLoanRows
                .Where(row => selectedStatus == "All Statuses" ||
                              row.LoanStatus == selectedStatus)
                .Where(row => string.IsNullOrWhiteSpace(search) ||
                    Contains(row.LoanId.ToString(CultureInfo.CurrentCulture), search) ||
                    Contains(row.BorrowerName, search))
                .ToList();

            dgvCollectibleLoans.DataSource = null;
            dgvCollectibleLoans.DataSource = visibleRows;
            dgvCollectibleLoans.ClearSelection();
            dgvCollectibleLoans.CurrentCell = null;

            lblRecordCount.Values.Text = !_isLoadingLoansAvailable
                ? "Collectible loans are unavailable. Refresh to try again."
                : visibleRows.Count == 0
                    ? "No loans match the current search or status filter."
                    : visibleRows.Count + (visibleRows.Count == 1
                        ? " loan shown."
                        : " loans shown.");

            lblSelectedLoan.Values.Text = "Select a loan to record a payment.";
            UpdateActionState();
        }

        private void UpdateActionState()
        {
            bool hasSelection = dgvCollectibleLoans.SelectedRows.Count > 0;
            btnClearSelection.Enabled = hasSelection;
            btnRecordPayment.Enabled = false;

            if (!hasSelection)
            {
                lblSelectedLoan.Values.Text =
                    "Select a loan to record a payment.";
                return;
            }

            LoanPaymentRow row = dgvCollectibleLoans.SelectedRows[0].DataBoundItem
                as LoanPaymentRow;
            btnRecordPayment.Enabled = row != null && row.CanReceivePayment &&
                UserSession.CanProcessTransactions;
            lblSelectedLoan.Values.Text = row == null
                ? "Selected loan is unavailable."
                : "Loan #" + row.LoanId + "  ·  " + row.BorrowerName;
            if (row != null && !row.CanReceivePayment)
                lblSelectedLoan.Values.Text += "  ·  Penalty balance unavailable; refresh before recording payment.";
            else if (row?.LoanStatus == "Overdue")
                lblSelectedLoan.Values.Text += "  ·  Overdue payments are applied to penalties first.";
            else if (row?.LoanStatus == "Fully Paid")
                lblSelectedLoan.Values.Text += "  ·  Collect outstanding penalties only.";
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            dgvCollectibleLoans.ClearSelection();
            dgvCollectibleLoans.CurrentCell = null;
            UpdateActionState();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadModuleData();
        }

        private void btnViewPaymentHistory_Click(object sender, EventArgs e)
        {
            OpenPaymentHistory(null);
        }

        private void btnRecordPayment_Click(object sender, EventArgs e)
        {
            if (!UserSession.CanProcessTransactions)
            {
                MessageBox.Show(
                    "Only an active Admin or Cashier/Teller can process payments.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (dgvCollectibleLoans.SelectedRows.Count == 0)
                return;

            LoanPaymentRow selectedRow = dgvCollectibleLoans.SelectedRows[0]
                .DataBoundItem as LoanPaymentRow;
            Loan loan;
            if (selectedRow == null ||
                !_loansById.TryGetValue(selectedRow.LoanId, out loan))
            {
                MessageBox.Show(
                    "The selected loan could not be identified. Refresh the list and try again.",
                    "Loan Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            Customer customer;
            _customersById.TryGetValue(loan.CustomerId, out customer);

            try
            {
                using (RecordPaymentForm paymentForm =
                    new RecordPaymentForm(loan, customer))
                {
                    if (paymentForm.ShowDialog(this) == DialogResult.OK &&
                        paymentForm.ProcessedPaymentId.HasValue)
                    {
                        LoadModuleData();
                        OpenPaymentHistory(paymentForm.ProcessedPaymentId.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open the payment form.\n\n" + ex.Message,
                    "Payment Form Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void OpenPaymentHistory(int? selectedPaymentId)
        {
            try
            {
                using (PaymentHistoryForm historyForm =
                    new PaymentHistoryForm(selectedPaymentId))
                {
                    historyForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open payment history.\n\n" + ex.Message,
                    "Payment History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private static bool Contains(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }

        private static void ShowLoadError(string message, Exception exception)
        {
            MessageBox.Show(
                message + "\n\n" + exception.Message,
                "Payment Processing Load Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private sealed class LoanPaymentRow
        {
            public int LoanId { get; set; }
            public string BorrowerName { get; set; }
            public decimal LoanAmount { get; set; }
            public decimal OutstandingBalance { get; set; }
            public string OutstandingPenalties { get; set; }
            public string LoanStatus { get; set; }
            public bool CanReceivePayment { get; set; }
        }
    }
}
