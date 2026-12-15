using LendingSystem.Forms.Customers;
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class NewDisbursementDetailsForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly Loan _loan;
        private readonly Customer _customer;
        private readonly LoanApplication _application;
        private readonly User _releasedBy;
        private readonly List<PaymentSchedule> _schedules;

        public NewDisbursementDetailsForm()
        {
            InitializeComponent();
        }

        public NewDisbursementDetailsForm(
            Loan loan,
            Customer customer,
            LoanApplication application,
            User releasedBy,
            IEnumerable<PaymentSchedule> schedules)
            : this()
        {
            _loan = loan ?? throw new ArgumentNullException(nameof(loan));
            _customer = customer;
            _application = application;
            _releasedBy = releasedBy;
            _schedules = schedules == null
                ? new List<PaymentSchedule>()
                : schedules.OrderBy(schedule => schedule.DueDate)
                    .ThenBy(schedule => schedule.InstallmentNumber)
                    .ToList();

            if (!_loan.DisbursementDate.HasValue || !_loan.DisbursedBy.HasValue)
            {
                throw new ArgumentException(
                    "The selected loan does not have a completed disbursement record.",
                    nameof(loan));
            }

            btnBack.Click += btnBack_Click;
            btnClose.Click += btnBack_Click;
            btnViewLoan.Click += btnViewLoan_Click;
            btnViewSchedule.Click += btnViewSchedule_Click;
            btnPrintVoucher.Click += btnPrintVoucher_Click;

            StartPosition = FormStartPosition.CenterParent;
            LoadDisbursementDetails();
        }

        private void LoadDisbursementDetails()
        {
            string customerName = _customer == null ||
                                  string.IsNullOrWhiteSpace(_customer.Fullname)
                ? "Customer record unavailable"
                : _customer.Fullname;
            string productName = _application == null ||
                                 string.IsNullOrWhiteSpace(_application.LoanProductName)
                ? "Product name unavailable"
                : _application.LoanProductName;
            PaymentSchedule firstSchedule = _schedules.FirstOrDefault();
            PaymentSchedule finalSchedule = _schedules.LastOrDefault();

            lblLoanDescription.Values.Text =
                "Loan #" + _loan.LoanId.ToString(CultureInfo.CurrentCulture) +
                " · " + customerName;
            lblTransactionStatus.Values.Text = "Disbursed";

            lblPrincipal.Values.Text = FormatMoney(_loan.LoanAmount);
            lblNetReleasedTitle.Values.Text = "Gross principal recorded as released";
            lblNetReleased.Values.Text = FormatMoney(_loan.LoanAmount);
            lblTotalPayable.Values.Text = FormatMoney(_loan.TotalPayable);

            lblTransactionIdTitle.Values.Text = "Loan record ID";
            lblTransactionId.Values.Text = "Loan #" +
                _loan.LoanId.ToString(CultureInfo.CurrentCulture);
            lblReferenceNumber.Values.Text = _loan.DisbursementReference ?? "Not recorded";
            lblDisbursementDate.Values.Text = _loan.DisbursementDate.Value
                .ToString("MMM dd, yyyy · h:mm tt", CultureInfo.CurrentCulture);
            lblReleaseMethod.Values.Text = string.IsNullOrWhiteSpace(_loan.ReleaseMethod)
                ? "Not recorded (legacy release)"
                : _loan.ReleaseMethod;
            lblReleasedBy.Values.Text = _releasedBy == null
                ? "User record unavailable"
                : _releasedBy.FullName ?? "User name unavailable";
            lblTransactionState.Values.Text = "Disbursement recorded";
            lblRemarksTitle.Values.Text = "Disbursement remarks";
            txtRemarks.Text = _loan.DisbursementRemarks ?? "No disbursement remarks recorded.";
            if (!string.IsNullOrWhiteSpace(_loan.Remarks))
                txtRemarks.AppendText(Environment.NewLine + "Loan remarks: " + _loan.Remarks);
            txtRemarks.ReadOnly = true;

            lblCustomerName.Values.Text = customerName;
            lblContactNumber.Values.Text = _customer == null
                ? "Unavailable"
                : _customer.ContactNumber ?? "—";
            lblLoanProduct.Values.Text = productName;
            lblLoanTerm.Values.Text = _loan.TermMonths.ToString(CultureInfo.CurrentCulture) + " months";
            lblApplicationId.Values.Text = "Application #" +
                _loan.ApplicationId.ToString(CultureInfo.CurrentCulture);
            lblLoanStatus.Values.Text = _loan.LoanStatus ?? "Unavailable";

            lblLoanAmount.Values.Text = FormatMoney(_loan.LoanAmount);
            lblTotalInterest.Values.Text = FormatMoney(_loan.TotalInterest);
            lblServiceCharge.Values.Text = _loan.ServiceCharge.HasValue
                ? FormatMoney(_loan.ServiceCharge.Value)
                : "—";
            lblNetAmountTitle.Values.Text = "Gross principal recorded as released";
            lblNetAmount.Values.Text = FormatMoney(_loan.LoanAmount);
            lblTotalAmount.Values.Text = FormatMoney(_loan.TotalPayable);

            lblFirstPaymentDate.Values.Text = firstSchedule == null
                ? "No payment schedule found"
                : firstSchedule.DueDate.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture);
            lblMaturityDate.Values.Text = _loan.MaturityDate.HasValue
                ? _loan.MaturityDate.Value.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture)
                : finalSchedule == null
                    ? "Unavailable"
                    : finalSchedule.DueDate.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture);
            lblMonthlyAmortization.Values.Text = FormatMoney(_loan.MonthlyAmortization);
            lblRepaymentFrequency.Values.Text = "Monthly";

            lblReadOnlyNotice.Values.Text =
                "Completed disbursement · Read-only";

            btnViewLoan.Enabled = true;
            btnViewSchedule.Enabled = _schedules.Count > 0;
            btnPrintVoucher.Enabled = true;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnViewLoan_Click(object sender, EventArgs e)
        {
            using (CustomerLoanDetailsForm loanDetails =
                new CustomerLoanDetailsForm(_loan))
            {
                loanDetails.ShowDialog(this);
            }
        }

        private void btnViewSchedule_Click(object sender, EventArgs e)
        {
            if (_schedules.Count == 0)
            {
                MessageBox.Show(
                    this,
                    "No payment schedule is recorded for this loan.",
                    "Payment Schedule",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            using (RepaymentScheduleForm scheduleForm = new RepaymentScheduleForm(
                _loan.LoanId,
                _customer == null ? null : _customer.Fullname,
                _schedules,
                false))
            {
                scheduleForm.ShowDialog(this);
            }
        }

        private void btnPrintVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                using (var document = new LoanDisbursementVoucherPrintDocument(
                    _loan, _customer, _application, _releasedBy, _schedules))
                using (var printer = new PrintDialog
                {
                    Document = document,
                    UseEXDialog = true,
                    AllowSelection = false,
                    AllowSomePages = false,
                    PrintToFile = false
                })
                {
                    if (printer.ShowDialog(this) != DialogResult.OK)
                        return;

                    using (var preview = new PrintPreviewDialog
                    {
                        Document = document,
                        StartPosition = FormStartPosition.CenterParent,
                        Width = 1000,
                        Height = 750
                    })
                    {
                        preview.ShowDialog(this);
                    }
                }
            }
            catch (Exception)
            {
                MessageBox.Show(
                    this,
                    "Unable to prepare the disbursement voucher for printing.",
                    "Print Voucher",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static string FormatMoney(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

    }
}
