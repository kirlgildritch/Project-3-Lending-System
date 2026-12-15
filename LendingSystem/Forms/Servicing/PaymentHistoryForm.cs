using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class PaymentHistoryForm : BufferedForm
    {
        private readonly int? _initialPaymentId;
        private readonly PaymentManager _paymentManager;
        private readonly LoanManager _loanManager;
        private readonly CustomerManager _customerManager;
        private readonly UserManager _userManager;
        private readonly Dictionary<int, string> _processorNamesById =
            new Dictionary<int, string>();

        private List<Payment> _payments = new List<Payment>();
        private List<PaymentHistoryRow> _historyRows =
            new List<PaymentHistoryRow>();
        private bool _isLoading;
        private bool _isPaymentHistoryAvailable;

        public PaymentHistoryForm()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            _paymentManager = new PaymentManager();
            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(_customerManager);
            _userManager = new UserManager(new UserRepository());

            txtSearch.TextChanged += (sender, args) => BindHistory();
            btnRefresh.Click += btnRefresh_Click;
            dgvPaymentHistory.SelectionChanged +=
                (sender, args) => UpdateActionState();
            dgvPaymentHistory.CellDoubleClick +=
                (sender, args) => ViewSelectedPayment();
            btnClearSelection.Click += btnClearSelection_Click;
            btnViewPaymentDetails.Click +=
                (sender, args) => ViewSelectedPayment();
            btnClose.Click += (sender, args) => Close();
            Load += PaymentHistoryForm_Load;
        }

        public PaymentHistoryForm(int? selectedPaymentId)
            : this()
        {
            _initialPaymentId = selectedPaymentId;
        }

        private void PaymentHistoryForm_Load(object sender, EventArgs e)
        {
            LoadPaymentHistory();
        }

        private void LoadPaymentHistory()
        {
            if (_isLoading)
                return;

            _isLoading = true;
            btnRefresh.Enabled = false;
            _processorNamesById.Clear();

            try
            {
                try
                {
                    _payments = _paymentManager.GetAll() ?? new List<Payment>();
                    _isPaymentHistoryAvailable = true;
                }
                catch (Exception ex)
                {
                    _payments.Clear();
                    _historyRows.Clear();
                    _isPaymentHistoryAvailable = false;
                    dgvPaymentHistory.DataSource = null;
                    lblRecordCount.Values.Text =
                        "Payment history is unavailable. Refresh to try again.";
                    lblSelectedPayment.Values.Text = "Payment history unavailable.";
                    ShowLoadError("Unable to load payment history.", ex);
                    return;
                }

                Dictionary<int, Loan> loansById = LoadLoans();
                Dictionary<int, Customer> customersById = LoadCustomers();
                _historyRows = BuildHistoryRows(loansById, customersById);
            }
            finally
            {
                _isLoading = false;
                btnRefresh.Enabled = true;
            }

            BindHistory();
            if (_initialPaymentId.HasValue)
                SelectPayment(_initialPaymentId.Value);
        }

        private Dictionary<int, Loan> LoadLoans()
        {
            try
            {
                return (_loanManager.GetAllLoans() ?? new List<Loan>())
                    .Where(loan => loan != null && loan.LoanId > 0)
                    .GroupBy(loan => loan.LoanId)
                    .ToDictionary(group => group.Key, group => group.First());
            }
            catch (Exception ex)
            {
                ShowLoadError(
                    "Loan information could not be loaded. Payment records will remain available.",
                    ex);
                return new Dictionary<int, Loan>();
            }
        }

        private Dictionary<int, Customer> LoadCustomers()
        {
            try
            {
                return (_customerManager.GetAllCustomers() ?? new List<Customer>())
                    .Where(customer => customer != null && customer.CustomerId > 0)
                    .GroupBy(customer => customer.CustomerId)
                    .ToDictionary(group => group.Key, group => group.First());
            }
            catch (Exception ex)
            {
                ShowLoadError(
                    "Borrower names could not be loaded. Payment records will remain available.",
                    ex);
                return new Dictionary<int, Customer>();
            }
        }

        private List<PaymentHistoryRow> BuildHistoryRows(
            IDictionary<int, Loan> loansById,
            IDictionary<int, Customer> customersById)
        {
            List<PaymentHistoryRow> rows = new List<PaymentHistoryRow>();

            foreach (Payment payment in _payments)
            {
                if (payment == null)
                    continue;

                Loan loan;
                bool loanFound = loansById.TryGetValue(payment.LoanId, out loan);
                Customer customer = null;
                bool customerFound = loanFound &&
                    customersById.TryGetValue(loan.CustomerId, out customer);

                rows.Add(new PaymentHistoryRow
                {
                    PaymentId = payment.PaymentId,
                    LoanId = payment.LoanId,
                    BorrowerName = customerFound
                        ? customer.Fullname ?? string.Empty
                        : loanFound
                            ? "Customer record unavailable"
                            : "Loan record unavailable",
                    PaymentDate = payment.PaymentDate,
                    PaymentAmount = payment.PaymentAmount,
                    PaymentMethod = payment.PaymentMethod ?? string.Empty,
                    ReferenceNumber = payment.ReferenceNumber ?? string.Empty,
                    ProcessedBy = GetProcessorName(payment.ProcessedBy)
                });
            }

            return rows;
        }

        private string GetProcessorName(int? userId)
        {
            if (!userId.HasValue || userId.Value <= 0)
                return "Unavailable";

            string name;
            if (_processorNamesById.TryGetValue(userId.Value, out name))
                return name;

            try
            {
                User user = _userManager.GetById(userId.Value);
                name = user == null || string.IsNullOrWhiteSpace(user.FullName)
                    ? "Unavailable"
                    : user.FullName;
            }
            catch
            {
                name = "Unavailable";
            }

            _processorNamesById[userId.Value] = name;
            return name;
        }

        private void BindHistory()
        {
            if (_isLoading)
                return;

            string search = txtSearch.Text.Trim();
            List<PaymentHistoryRow> visibleRows = _historyRows
                .Where(row => string.IsNullOrWhiteSpace(search) ||
                    Contains(row.PaymentId.ToString(CultureInfo.CurrentCulture), search) ||
                    Contains(row.LoanId.ToString(CultureInfo.CurrentCulture), search) ||
                    Contains(row.BorrowerName, search) ||
                    Contains(row.PaymentMethod, search) ||
                    Contains(row.ReferenceNumber, search))
                .ToList();

            dgvPaymentHistory.DataSource = null;
            dgvPaymentHistory.DataSource = visibleRows;
            dgvPaymentHistory.ClearSelection();
            dgvPaymentHistory.CurrentCell = null;

            lblRecordCount.Values.Text = !_isPaymentHistoryAvailable
                ? "Payment history is unavailable. Refresh to try again."
                : visibleRows.Count == 0
                    ? "No payments match the current search."
                    : visibleRows.Count + (visibleRows.Count == 1
                        ? " payment shown."
                        : " payments shown.");

            lblSelectedPayment.Values.Text = "Select a payment to view its details.";
            UpdateActionState();
        }

        private void UpdateActionState()
        {
            bool hasSelection = dgvPaymentHistory.SelectedRows.Count > 0;
            btnClearSelection.Enabled = hasSelection;
            btnViewPaymentDetails.Enabled = hasSelection;

            if (!hasSelection)
                return;

            PaymentHistoryRow row = dgvPaymentHistory.SelectedRows[0].DataBoundItem
                as PaymentHistoryRow;
            lblSelectedPayment.Values.Text = row == null
                ? "Selected payment is unavailable."
                : "Payment #" + row.PaymentId + "  ·  Loan #" + row.LoanId;
        }

        private void SelectPayment(int paymentId)
        {
            foreach (DataGridViewRow row in dgvPaymentHistory.Rows)
            {
                PaymentHistoryRow item = row.DataBoundItem as PaymentHistoryRow;
                if (item == null || item.PaymentId != paymentId)
                    continue;

                dgvPaymentHistory.ClearSelection();
                dgvPaymentHistory.CurrentCell = row.Cells[0];
                row.Selected = true;
                UpdateActionState();
                return;
            }
        }

        private void ViewSelectedPayment()
        {
            if (dgvPaymentHistory.SelectedRows.Count == 0)
                return;

            PaymentHistoryRow selectedRow = dgvPaymentHistory.SelectedRows[0]
                .DataBoundItem as PaymentHistoryRow;
            Payment payment = selectedRow == null
                ? null
                : _payments.FirstOrDefault(item => item != null &&
                    item.PaymentId == selectedRow.PaymentId);

            if (payment == null)
            {
                MessageBox.Show(
                    "The selected payment could not be found. Refresh payment history and try again.",
                    "Payment Unavailable",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (PaymentDetailsForm detailsForm =
                    new PaymentDetailsForm(payment))
                {
                    detailsForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open payment details.\n\n" + ex.Message,
                    "Payment Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            dgvPaymentHistory.ClearSelection();
            dgvPaymentHistory.CurrentCell = null;
            UpdateActionState();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadPaymentHistory();
        }

        private static bool Contains(string value, string search)
        {
            return !string.IsNullOrEmpty(value) &&
                value.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static void ShowLoadError(string message, Exception exception)
        {
            MessageBox.Show(
                message + "\n\n" + exception.Message,
                "Payment History Load Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private sealed class PaymentHistoryRow
        {
            public int PaymentId { get; set; }
            public int LoanId { get; set; }
            public string BorrowerName { get; set; }
            public DateTime PaymentDate { get; set; }
            public decimal PaymentAmount { get; set; }
            public string PaymentMethod { get; set; }
            public string ReferenceNumber { get; set; }
            public string ProcessedBy { get; set; }
        }
    }
}
