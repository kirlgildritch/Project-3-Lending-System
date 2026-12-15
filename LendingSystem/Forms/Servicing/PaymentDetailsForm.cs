using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Forms.Customers;
using LendingSystem.Managers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class PaymentDetailsForm : BufferedForm
    {
        private CustomerManager _customerManager;
        private LoanManager _loanManager;
        private PaymentAllocationManager _allocationManager;
        private PaymentScheduleManager _scheduleManager;
        private UserManager _userManager;
        private Payment _payment;
        private Loan _relatedLoan;
        private Customer _relatedCustomer;
        private User _paymentProcessor;

        public PaymentDetailsForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            btnBack.Click += CloseView;
            btnClose.Click += CloseView;
            btnViewLoan.Click += btnViewLoan_Click;
            btnPrintReceipt.Click += btnPrintReceipt_Click;
        }

        public PaymentDetailsForm(Payment payment)
            : this()
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            _payment = payment;
            _customerManager = new CustomerManager();
            _loanManager = new LoanManager(_customerManager);
            _allocationManager = new PaymentAllocationManager();
            _scheduleManager = new PaymentScheduleManager();
            _userManager = new UserManager(new UserRepository());
            Load += PaymentDetailsForm_Load;
        }

        private void PaymentDetailsForm_Load(object sender, EventArgs e)
        {
            if (_payment == null)
            {
                ShowMessage("The selected payment is unavailable.", "Payment Unavailable");
                Close();
                return;
            }

            DisplayPayment();
            btnPrintReceipt.Enabled = true;
            LoadRelatedLoanInformation();
            LoadProcessorName();
            LoadAllocationDetails();
        }

        private void DisplayPayment()
        {
            lblTitle.Values.Text = "Payment Details";
            lblPaymentStatus.Values.Text = "Recorded";
            lblPaymentAmount.Values.Text = FormatPeso(_payment.PaymentAmount);
            lblPaymentDateSummary.Values.Text = _payment.PaymentDate.ToString(
                "MMM d, yyyy · h:mm tt", CultureInfo.CurrentCulture);

            lblPaymentId.Values.Text = _payment.PaymentId.ToString(CultureInfo.CurrentCulture);
            lblLoanId.Values.Text = _payment.LoanId.ToString(CultureInfo.CurrentCulture);
            lblPaymentMethod.Values.Text = DisplayOrUnavailable(_payment.PaymentMethod);
            lblReferenceNumber.Values.Text = DisplayOrUnavailable(_payment.ReferenceNumber);

            lblPrincipalPaid.Values.Text = FormatPeso(_payment.PrincipalPaid);
            lblInterestPaid.Values.Text = FormatPeso(_payment.InterestPaid);
            lblPenaltyPaid.Values.Text = FormatPeso(_payment.PenaltyPaid);
            lblChargesPaid.Values.Text = FormatPeso(_payment.ChargesPaid);
            txtRemarks.Text = string.IsNullOrWhiteSpace(_payment.Remarks)
                ? "No remarks recorded."
                : _payment.Remarks;
        }

        private void LoadRelatedLoanInformation()
        {
            try
            {
                Loan loan = _loanManager.GetById(_payment.LoanId);
                if (loan == null)
                {
                    _relatedLoan = null;
                    _relatedCustomer = null;
                    btnViewLoan.Enabled = false;
                    lblLoanDescription.Values.Text = "Loan #" + _payment.LoanId +
                        " · Loan record unavailable";
                    lblCustomerName.Values.Text = "Unavailable";
                    return;
                }

                _relatedLoan = loan;
                Customer customer = _customerManager.GetCustomerById(loan.CustomerId);
                _relatedCustomer = customer;
                string customerName = customer == null
                    ? "Customer record unavailable"
                    : customer.Fullname ?? string.Empty;

                lblLoanDescription.Values.Text = "Loan #" + loan.LoanId + " · " + customerName;
                lblCustomerName.Values.Text = customerName;
                btnViewLoan.Enabled = true;
            }
            catch (Exception ex)
            {
                _relatedLoan = null;
                _relatedCustomer = null;
                btnViewLoan.Enabled = false;
                lblLoanDescription.Values.Text = "Loan #" + _payment.LoanId +
                    " · Loan information unavailable";
                lblCustomerName.Values.Text = "Unavailable";
                ShowMessage("Loan or borrower information could not be loaded.\n\n" +
                    ex.Message, "Related Information Unavailable");
            }
        }

        private void LoadProcessorName()
        {
            if (!_payment.ProcessedBy.HasValue || _payment.ProcessedBy.Value <= 0)
            {
                _paymentProcessor = null;
                lblProcessedBy.Values.Text = "Unavailable";
                return;
            }

            try
            {
                User user = _userManager.GetById(_payment.ProcessedBy.Value);
                _paymentProcessor = user;
                lblProcessedBy.Values.Text = user == null ||
                    string.IsNullOrWhiteSpace(user.FullName)
                    ? "Unavailable"
                    : user.FullName;
            }
            catch (Exception ex)
            {
                lblProcessedBy.Values.Text = "Unavailable";
                _paymentProcessor = null;
                ShowMessage("The processor name could not be loaded.\n\n" + ex.Message,
                    "Processor Information Unavailable");
            }
        }

        private void LoadAllocationDetails()
        {
            try
            {
                List<PaymentAllocation> allocations =
                    _allocationManager.GetByPaymentId(_payment.PaymentId) ??
                    new List<PaymentAllocation>();
                List<PaymentSchedule> schedules =
                    _scheduleManager.GetByLoanId(_payment.LoanId) ??
                    new List<PaymentSchedule>();

                Dictionary<int, PaymentSchedule> schedulesById = schedules
                    .Where(schedule => schedule != null && schedule.LoanId == _payment.LoanId)
                    .GroupBy(schedule => schedule.ScheduleId)
                    .ToDictionary(group => group.Key, group => group.First());

                List<PaymentAllocationDetailRow> rows = new List<PaymentAllocationDetailRow>();
                int missingSchedules = 0;
                foreach (PaymentAllocation allocation in allocations)
                {
                    if (allocation == null)
                        continue;

                    PaymentSchedule schedule;
                    bool found = schedulesById.TryGetValue(allocation.ScheduleId, out schedule);
                    if (!found)
                        missingSchedules++;

                    rows.Add(new PaymentAllocationDetailRow
                    {
                        InstallmentNumber = found ? (int?)schedule.InstallmentNumber : null,
                        DueDate = found ? (DateTime?)schedule.DueDate : null,
                        ServiceChargePaid = allocation.ServiceChargePaid,
                        InterestPaid = allocation.InterestPaid,
                        PrincipalPaid = allocation.PrincipalPaid,
                        AllocationAmount = allocation.AllocationAmount
                    });
                }

                dgvPaymentAllocationDetails.DataSource = rows;
                dgvPaymentAllocationDetails.ClearSelection();
                dgvPaymentAllocationDetails.CurrentCell = null;
                lblAllocationCount.Values.Text = rows.Count == 0
                    ? "No payment allocation records were found."
                    : rows.Count + " installment allocation(s).";
                lblTotalAllocated.Values.Text = "Total allocated: " +
                    FormatPeso(rows.Sum(row => row.AllocationAmount));

                if (missingSchedules > 0)
                {
                    lblAllocationDescription.Values.Text = missingSchedules +
                        " allocation(s) refer to a schedule that is unavailable; installment details are omitted.";
                }
            }
            catch (Exception ex)
            {
                dgvPaymentAllocationDetails.DataSource = null;
                lblAllocationCount.Values.Text = "Allocation details unavailable.";
                lblTotalAllocated.Values.Text = "Total allocated: Unavailable";
                ShowMessage("Payment allocation details could not be loaded.\n\n" +
                    ex.Message, "Allocation Details Unavailable");
            }
        }

        private void CloseView(object sender, EventArgs e)
        {
            Close();
        }

        private void btnViewLoan_Click(object sender, EventArgs e)
        {
            if (_relatedLoan == null)
                return;

            using (CustomerLoanDetailsForm form =
                new CustomerLoanDetailsForm(_relatedLoan))
            {
                form.ShowDialog(this);
            }
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            if (_payment == null)
                return;

            try
            {
                using (PaymentReceiptPrintDocument document =
                    new PaymentReceiptPrintDocument(
                        _payment,
                        _relatedLoan,
                        _relatedCustomer,
                        _paymentProcessor))
                using (PrintPreviewDialog preview = new PrintPreviewDialog
                {
                    Document = document,
                    StartPosition = FormStartPosition.CenterParent,
                    Width = 900,
                    Height = 700
                })
                {
                    preview.ShowDialog(this);
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    this,
                    "Unable to prepare this payment receipt for printing.",
                    "Print Receipt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string DisplayOrUnavailable(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? "Not recorded" : value;
        }

        private static string FormatPeso(decimal amount)
        {
            return amount.ToString("C2", CultureInfo.GetCultureInfo("en-PH"));
        }

        private static void ShowMessage(string message, string title)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private sealed class PaymentAllocationDetailRow
        {
            public int? InstallmentNumber { get; set; }
            public DateTime? DueDate { get; set; }
            public decimal ServiceChargePaid { get; set; }
            public decimal InterestPaid { get; set; }
            public decimal PrincipalPaid { get; set; }
            public decimal AllocationAmount { get; set; }
        }
    }
}
