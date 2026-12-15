using LendingSystem.Calculators;
using LendingSystem.Data;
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
    public partial class RecordPaymentForm : BufferedForm
    {
        private LoanManager _loanManager;
        private CustomerManager _customerManager;
        private PaymentScheduleManager _scheduleManager;
        private PaymentAllocationManager _allocationManager;
        private PaymentAllocationCalculator _allocationCalculator;
        private PaymentManager _paymentManager;
        private Loan _loan;
        private Customer _customer;
        private List<PaymentSchedule> _schedules = new List<PaymentSchedule>();
        private decimal _outstandingPenaltyBalance;
        private bool _isProcessing;
        private bool _schedulesAreValid;

        public int? ProcessedPaymentId { get; private set; }

        public RecordPaymentForm()
        {
            InitializeComponent();

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            WireEvents();
        }

        public RecordPaymentForm(Loan loan, Customer customer)
            : this()
        {
            if (loan == null)
                throw new ArgumentNullException(nameof(loan));

            _loan = loan;
            _customer = customer;
            InitializeManagers();
            dtpPaymentDate.Value = DateTime.Now;
            Load += RecordPaymentForm_Load;
        }

        private void InitializeManagers()
        {
            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(_customerManager);
            _scheduleManager = new PaymentScheduleManager();
            _allocationManager = new PaymentAllocationManager();
            _allocationCalculator = new PaymentAllocationCalculator();
            _paymentManager = new PaymentManager();
        }

        private void WireEvents()
        {
            btnBack.Click += CloseView;
            btnCancel.Click += CloseView;
            btnPreviewAllocation.Click += btnPreviewAllocation_Click;
            btnProcessPayment.Click += btnProcessPayment_Click;
            numPaymentAmount.ValueChanged += ClearAllocationPreview;
            dtpPaymentDate.ValueChanged += ClearAllocationPreview;
        }

        private void RecordPaymentForm_Load(object sender, EventArgs e)
        {
            if (!UserSession.CanProcessTransactions)
            {
                Close();
                return;
            }

            if (_loan == null || _loanManager == null)
            {
                ShowMessage("The selected loan is unavailable.", "Loan Unavailable");
                Close();
                return;
            }

            try
            {
                LoadCurrentLoan();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to load loan information.\n\n" + ex.Message,
                    "Loan Load Error");
                Close();
            }
        }

        private void LoadCurrentLoan()
        {
            Loan currentLoan = _loanManager.GetById(_loan.LoanId);
            if (currentLoan == null)
                throw new InvalidOperationException("The selected loan could not be found.");

            _loan = currentLoan;
            if (_customer == null || _customer.CustomerId != _loan.CustomerId)
                _customer = _customerManager.GetCustomerById(_loan.CustomerId);

            LoadSchedules();
            _outstandingPenaltyBalance = _paymentManager.GetOutstandingPenaltyBalance(
                _loan.LoanId,
                dtpPaymentDate.Value);
            DisplayLoan();

            bool canProcess = CanReceivePayments() && _schedulesAreValid;
            SetPaymentInputsEnabled(canProcess);
            if (!canProcess)
            {
                lblPaymentNotice.Values.Text = GetPaymentUnavailableReason();
            }
        }

        private void DisplayLoan()
        {
            string customerName = _customer == null
                ? "Customer record unavailable"
                : _customer.Fullname ?? string.Empty;
            string contact = _customer == null
                ? "N/A"
                : _customer.ContactNumber ?? "N/A";

            lblLoanDescription.Values.Text = "Loan #" + _loan.LoanId + " · " + customerName;
            lblLoanStatus.Values.Text = _loan.LoanStatus ?? "Unknown";
            lblLoanAmount.Values.Text = FormatPeso(_loan.LoanAmount);
            lblOutstandingBalance.Values.Text = FormatPeso(_loan.OutstandingBalance);
            lblNextInstallment.Values.Text = GetNextInstallmentText();

            txtLoanId.Text = _loan.LoanId.ToString(CultureInfo.CurrentCulture);
            txtCustomerName.Text = customerName;
            txtCustomerContactNumber.Text = contact;
            txtLoanAmount.Text = FormatPeso(_loan.LoanAmount);
            txtOutstandingBalance.Text = FormatPeso(_loan.OutstandingBalance);
            txtOutstandingPenalties.Text = FormatPeso(_outstandingPenaltyBalance);
            txtLoanStatus.Text = _loan.LoanStatus ?? "Unknown";
        }

        private void LoadSchedules()
        {
            _schedulesAreValid = true;
            _schedules = _scheduleManager.GetByLoanId(_loan.LoanId)
                ?? new List<PaymentSchedule>();

            List<PaymentScheduleGridRow> rows = new List<PaymentScheduleGridRow>();
            List<int> invalidInstallments = new List<int>();
            foreach (PaymentSchedule schedule in _schedules)
            {
                if (schedule == null)
                {
                    _schedulesAreValid = false;
                    continue;
                }

                bool invalid = schedule.LoanId != _loan.LoanId ||
                    schedule.PrincipalDue < 0m || schedule.InterestDue < 0m ||
                    schedule.ServiceChargeDue < 0m || schedule.TotalDue < 0m ||
                    schedule.AmountPaid < 0m || schedule.AmountPaid > schedule.TotalDue ||
                    schedule.TotalDue != schedule.PrincipalDue + schedule.InterestDue +
                                         schedule.ServiceChargeDue;
                if (invalid)
                {
                    _schedulesAreValid = false;
                    invalidInstallments.Add(schedule.InstallmentNumber);
                }

                rows.Add(new PaymentScheduleGridRow
                {
                    InstallmentNumber = schedule.InstallmentNumber,
                    DueDate = schedule.DueDate,
                    PrincipalDue = schedule.PrincipalDue,
                    InterestDue = schedule.InterestDue,
                    ServiceChargeDue = schedule.ServiceChargeDue,
                    TotalDue = schedule.TotalDue,
                    AmountPaid = schedule.AmountPaid,
                    RemainingAmountDisplay = invalid
                        ? "INVALID"
                        : FormatPeso(schedule.TotalDue - schedule.AmountPaid),
                    PaymentStatus = schedule.PaymentStatus ?? string.Empty
                });
            }

            dgvPaymentSchedules.DataSource = rows;
            dgvPaymentSchedules.ClearSelection();
            dgvPaymentSchedules.CurrentCell = null;

            if (invalidInstallments.Count > 0)
            {
                SetPaymentInputsEnabled(false);
                ShowMessage(
                    "One or more repayment schedules contain inconsistent amounts. " +
                    "Payment entry is disabled until the schedule data is corrected. Installment(s): " +
                    string.Join(", ", invalidInstallments) + ".",
                    "Schedule Data Warning");
            }
            else if (_schedules.Count == 0)
            {
                lblScheduleDescription.Values.Text =
                    "No payment schedules were found for this loan.";
            }
        }

        private string GetNextInstallmentText()
        {
            if (!_schedulesAreValid)
                return "Check schedule";

            PaymentSchedule next = _schedules
                .Where(schedule => schedule.AmountPaid < schedule.TotalDue)
                .OrderBy(schedule => schedule.DueDate)
                .ThenBy(schedule => schedule.InstallmentNumber)
                .FirstOrDefault();

            if (next == null)
            {
                if (_outstandingPenaltyBalance > 0m)
                    return "Penalty balance only";
                return _loan.OutstandingBalance > 0m ? "Check balance" : "None due";
            }

            return "#" + next.InstallmentNumber + " · " +
                next.DueDate.ToString("MMM d, yyyy", CultureInfo.CurrentCulture);
        }

        private void btnPreviewAllocation_Click(object sender, EventArgs e)
        {
            ClearAllocationPreview(sender, e);
            if (!CanSubmitPayment())
                return;

            if (numPaymentAmount.Value <= 0m)
            {
                ShowMessage("Enter a payment amount greater than zero.", "Allocation Preview");
                return;
            }

            if (dtpPaymentDate.Value > DateTime.Now)
            {
                ShowMessage("Payment date cannot be in the future.", "Allocation Preview");
                return;
            }

            try
            {
                decimal penaltyBalance = _paymentManager.GetOutstandingPenaltyBalance(
                    _loan.LoanId,
                    dtpPaymentDate.Value);
                decimal penaltyPayment = Math.Min(numPaymentAmount.Value, penaltyBalance);
                decimal scheduledPayment = numPaymentAmount.Value - penaltyPayment;
                PaymentAllocationCalculator.AllocationResult result = null;

                if (scheduledPayment > 0m)
                {
                    List<PaymentAllocation> existingAllocations =
                        _allocationManager.GetByLoanId(_loan.LoanId) ??
                        new List<PaymentAllocation>();
                    result = _allocationCalculator.Calculate(
                        scheduledPayment,
                        dtpPaymentDate.Value,
                        _schedules,
                        existingAllocations);
                }

                Dictionary<int, PaymentSchedule> schedulesById = _schedules
                    .Where(schedule => schedule != null)
                    .ToDictionary(schedule => schedule.ScheduleId);
                List<AllocationPreviewGridRow> rows = new List<AllocationPreviewGridRow>();

                IReadOnlyList<PaymentAllocation> scheduleAllocations = result == null
                    ? (IReadOnlyList<PaymentAllocation>)new List<PaymentAllocation>()
                    : result.Allocations;
                foreach (PaymentAllocation allocation in scheduleAllocations)
                {
                    PaymentSchedule schedule;
                    if (!schedulesById.TryGetValue(allocation.ScheduleId, out schedule))
                    {
                        throw new InvalidOperationException(
                            "An allocation refers to a schedule not loaded for this loan.");
                    }

                    rows.Add(new AllocationPreviewGridRow
                    {
                        InstallmentNumber = schedule.InstallmentNumber,
                        DueDate = schedule.DueDate,
                        ServiceChargePaid = allocation.ServiceChargePaid,
                        InterestPaid = allocation.InterestPaid,
                        PrincipalPaid = allocation.PrincipalPaid,
                        AllocationAmount = allocation.AllocationAmount
                    });
                }

                dgvAllocationPreview.DataSource = rows;
                lblTotalAllocated.Values.Text =
                    "Total allocated: " + FormatPeso(penaltyPayment +
                        (result == null ? 0m : result.TotalAllocatedAmount));
                lblPenaltyAllocated.Values.Text =
                    "Penalties applied first: " + FormatPeso(penaltyPayment);
                lblProjectedBalance.Values.Text = "Projected outstanding balance: " +
                    FormatPeso(Math.Max(0m, _loan.OutstandingBalance -
                        (result == null ? 0m : result.TotalAllocatedAmount)));
                lblPreviewStatus.Values.Text = scheduledPayment == 0m
                    ? "Penalty-only payment; no installment allocation is needed."
                    : penaltyPayment > 0m
                        ? "Penalty portion is applied first, then the remainder follows the installment waterfall."
                        : "Payment allocation preview is ready.";
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to preview this payment allocation.\n\n" + ex.Message,
                    "Allocation Preview Error");
            }
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (_isProcessing || !UserSession.CanProcessTransactions || !CanSubmitPayment())
                return;

            decimal amount = numPaymentAmount.Value;
            if (amount <= 0m)
            {
                ShowMessage("Enter a payment amount greater than zero.", "Process Payment");
                return;
            }

            string method = cmbPaymentMethod.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(method))
            {
                ShowMessage("Select a payment method.", "Process Payment");
                return;
            }

            decimal penaltyPayment;
            try
            {
                penaltyPayment = Math.Min(
                    amount,
                    _paymentManager.GetOutstandingPenaltyBalance(
                        _loan.LoanId,
                        dtpPaymentDate.Value));
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to verify the outstanding penalty balance.\n\n" + ex.Message,
                    "Penalty Balance Error");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Process a payment for Loan ID " + _loan.LoanId + "?\n\n" +
                "Payment amount: " + FormatPeso(amount) + "\n" +
                "Penalty applied first: " + FormatPeso(penaltyPayment) + "\n" +
                "Scheduled payment: " + FormatPeso(amount - penaltyPayment) + "\n" +
                "Payment method: " + method,
                "Confirm Payment",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirm != DialogResult.Yes)
                return;

            _isProcessing = true;
            btnProcessPayment.Enabled = false;
            try
            {
                int paymentId = _paymentManager.ProcessPayment(new Payment
                {
                    LoanId = _loan.LoanId,
                    PaymentAmount = amount,
                    PaymentMethod = method,
                    PaymentDate = dtpPaymentDate.Value,
                    ReferenceNumber = txtReferenceNumber.Text,
                    Remarks = txtRemarks.Text
                });

                ProcessedPaymentId = paymentId;
                MessageBox.Show(
                    "Payment processed successfully. Payment ID: " + paymentId + ".",
                    "Payment Processed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ShowMessage("Unable to process the payment.\n\n" + ex.Message,
                    "Payment Error");
                _isProcessing = false;
                UpdateProcessButton();
            }
        }

        private bool CanSubmitPayment()
        {
            if (_loan == null || !CanReceivePayments())
            {
                ShowMessage(GetPaymentUnavailableReason(), "Process Payment");
                return false;
            }

            if (!_schedulesAreValid)
            {
                ShowMessage("The repayment schedule contains inconsistent data. " +
                    "Payment processing is disabled until it is corrected.",
                    "Process Payment");
                return false;
            }

            return true;
        }

        private void SetPaymentInputsEnabled(bool enabled)
        {
            numPaymentAmount.Enabled = enabled;
            cmbPaymentMethod.Enabled = enabled;
            dtpPaymentDate.Enabled = enabled;
            txtReferenceNumber.Enabled = enabled;
            txtRemarks.Enabled = enabled;
            btnPreviewAllocation.Enabled = enabled;
            btnProcessPayment.Enabled = enabled && !_isProcessing;
        }

        private void UpdateProcessButton()
        {
            btnProcessPayment.Enabled = !_isProcessing && UserSession.CanProcessTransactions &&
                _loan != null && CanReceivePayments() && _schedulesAreValid;
        }

        private void ClearAllocationPreview(object sender, EventArgs e)
        {
            dgvAllocationPreview.DataSource = null;
            dgvAllocationPreview.ClearSelection();
            dgvAllocationPreview.CurrentCell = null;
            lblTotalAllocated.Values.Text = "Total allocated: —";
            lblPenaltyAllocated.Values.Text = "Penalties applied first: —";
            lblProjectedBalance.Values.Text = "Projected scheduled balance: —";
            lblPreviewStatus.Values.Text = "Preview the allocation before confirming payment.";
        }

        private bool CanReceivePayments()
        {
            if (_loan == null)
                return false;

            decimal scheduledBalance = _schedules.Sum(schedule =>
                schedule == null ? 0m : schedule.TotalDue - schedule.AmountPaid);
            bool hasOutstanding = scheduledBalance > 0m || _outstandingPenaltyBalance > 0m;

            return hasOutstanding &&
                (_loan.LoanStatus == "Active" || _loan.LoanStatus == "Overdue" ||
                 (_loan.LoanStatus == "Fully Paid" && scheduledBalance == 0m &&
                  _outstandingPenaltyBalance > 0m));
        }

        private string GetPaymentUnavailableReason()
        {
            if (_loan == null)
                return "The selected loan is unavailable.";
            if (!_schedulesAreValid)
                return "The repayment schedule contains inconsistent data.";
            if (_loan.LoanStatus != "Active" && _loan.LoanStatus != "Overdue" &&
                _loan.LoanStatus != "Fully Paid")
                return "This loan status does not allow payment collection.";
            if (_schedules.Count == 0 && _outstandingPenaltyBalance == 0m)
                return "No unpaid installments or penalties are available to collect.";
            if (!CanReceivePayments())
                return "This loan has no collectible balance.";
            return string.Empty;
        }

        private void CloseView(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }

        private static void ShowMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class PaymentScheduleGridRow
        {
            public int InstallmentNumber { get; set; }
            public DateTime DueDate { get; set; }
            public decimal PrincipalDue { get; set; }
            public decimal InterestDue { get; set; }
            public decimal ServiceChargeDue { get; set; }
            public decimal TotalDue { get; set; }
            public decimal AmountPaid { get; set; }
            public string RemainingAmountDisplay { get; set; }
            public string PaymentStatus { get; set; }
        }

        private sealed class AllocationPreviewGridRow
        {
            public int InstallmentNumber { get; set; }
            public DateTime DueDate { get; set; }
            public decimal ServiceChargePaid { get; set; }
            public decimal InterestPaid { get; set; }
            public decimal PrincipalPaid { get; set; }
            public decimal AllocationAmount { get; set; }
        }
    }
}
