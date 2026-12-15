using LendingSystem.Calculators;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class NewProcessDisbursementForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly Loan _loan;
        private readonly Customer _customer;
        private readonly LoanApplication _application;
        private readonly LoanManager _loanManager;
        private bool _isProcessing;
        private List<PaymentSchedule> _schedulePreview =
            new List<PaymentSchedule>();

        public NewProcessDisbursementForm()
        {
            InitializeComponent();
        }

        public NewProcessDisbursementForm(
            Loan loan,
            Customer customer,
            LoanApplication application,
            LoanManager loanManager)
            : this()
        {
            _loan = loan ?? throw new ArgumentNullException(nameof(loan));
            _customer = customer ?? throw new ArgumentNullException(nameof(customer));
            _application = application;
            _loanManager = loanManager ?? throw new ArgumentNullException(nameof(loanManager));

            btnBack.Click += CloseWithoutProcessing;
            btnCancel.Click += CloseWithoutProcessing;
            btnPreviewSchedule.Click += btnPreviewSchedule_Click;
            btnConfirmDisbursement.Click += btnConfirmDisbursement_Click;

            CancelButton = btnCancel;
            StartPosition = FormStartPosition.CenterParent;

            LoadLoanDetails();
        }

        private void LoadLoanDetails()
        {
            string customerName = _customer.Fullname ?? "Customer name unavailable";
            string productName = _application == null ||
                                 string.IsNullOrWhiteSpace(_application.LoanProductName)
                ? "Product name unavailable"
                : _application.LoanProductName;

            lblLoanDescription.Values.Text =
                "Loan #" + _loan.LoanId.ToString(CultureInfo.CurrentCulture) +
                " · " + customerName + " · " + productName;
            lblLoanStatus.Values.Text = "Awaiting release";

            txtCustomerFullName.Text = customerName;
            txtCustomerContactNumber.Text = _customer.ContactNumber ?? "—";
            txtCustomerFullName.ReadOnly = true;
            txtCustomerContactNumber.ReadOnly = true;

            txtLoanProduct.Text = productName;
            txtTermMonths.Text = _loan.TermMonths.ToString(CultureInfo.CurrentCulture) + " months";
            txtInterestRate.Text = _loan.InterestRate.ToString("0.####", CultureInfo.CurrentCulture) + "% per annum";
            txtInterestType.Text = _loan.InterestType ?? "—";
            txtInterestMethod.Text = _loan.InterestMethod ?? "—";
            txtRepaymentFrequency.Text = "Monthly";

            txtLoanAmount.Text = FormatMoney(_loan.LoanAmount);
            txtTotalInterest.Text = FormatMoney(_loan.TotalInterest);
            txtServiceCharge.Text = FormatMoney(_loan.ServiceCharge ?? 0m);
            txtTotalPayable.Text = FormatMoney(_loan.TotalPayable);

            lblNetReleaseTitle.Values.Text = "Gross principal to release";
            lblNetRelease.Values.Text = FormatMoney(_loan.LoanAmount);

            lblDisbursementDate.Values.Text =
                "Current database date (actual timestamp assigned on confirm)";
            dtpDisbursementDate.ShowCheckBox = false;
            dtpDisbursementDate.Enabled = false;
            cmbReleaseMethod.Items.Clear();
            cmbReleaseMethod.Items.AddRange(new object[] { "Cash", "Bank transfer" });
            cmbReleaseMethod.SelectedIndex = -1;
            cmbReleaseMethod.Enabled = true;
            lblReleaseMethod.Values.Text = "Release method (required)";

            txtReleasedBy.Text = UserSession.CurrentUser == null
                ? "Signed-in user unavailable"
                : UserSession.CurrentUser.FullName;
            txtReleasedBy.ReadOnly = true;

            txtMonthlyAmortization.Text = FormatMoney(_loan.MonthlyAmortization);
            txtFirstPaymentDate.Text = "Preview not loaded";
            lblFirstPaymentDate.Values.Text = "Estimated first payment date";
            txtMonthlyAmortization.ReadOnly = true;
            txtFirstPaymentDate.ReadOnly = true;

            lblApprovalCheck.Values.Text = _application != null &&
                                          _application.ApplicationStatus == "Approved"
                ? "✓ Application status: Approved"
                : "Application approval status is unavailable or not Approved.";
            lblDocumentsCheck.Values.Text =
                "Required-document submission is not rechecked during disbursement.";
            lblConditionsCheck.Values.Text =
                "Approval conditions are managed in the Loan Approvals workflow.";
            lblDisbursementCheck.Values.Text = IsEligibleForDisbursement()
                ? "✓ No previous disbursement is recorded"
                : "This loan is not in a processable pending state.";

            btnConfirmDisbursement.Enabled = UserSession.CanProcessTransactions && IsEligibleForDisbursement();
            btnPreviewSchedule.Enabled = btnConfirmDisbursement.Enabled;

            try
            {
                RefreshSchedulePreview();
            }
            catch (Exception)
            {
                txtFirstPaymentDate.Text = "Unavailable";
                btnPreviewSchedule.Enabled = false;
            }
        }

        private bool IsEligibleForDisbursement()
        {
            return _loan.LoanId > 0 &&
                   _loan.LoanStatus == "Pending" &&
                   !_loan.DisbursementDate.HasValue &&
                   !_loan.DisbursedBy.HasValue &&
                   _loan.TotalPayable > 0m;
        }

        private void RefreshSchedulePreview()
        {
            LoanFinancialCalculator.CalculationResult calculation =
                new LoanFinancialCalculator().Calculate(
                    _loan.LoanAmount,
                    _loan.InterestRate,
                    _loan.InterestMethod,
                    _loan.InterestType,
                    _loan.TermMonths,
                    _loan.ServiceCharge ?? 0m);

            DateTime databaseTimestamp = _loanManager.GetDatabaseCurrentDateTime();
            PaymentScheduleCalculator.GenerationResult generated =
                new PaymentScheduleCalculator().Generate(
                    _loan,
                    calculation.Installments,
                    databaseTimestamp);

            _schedulePreview = new List<PaymentSchedule>(generated.PaymentSchedules);
            txtFirstPaymentDate.Text = _schedulePreview.Count == 0
                ? "Unavailable"
                : _schedulePreview[0].DueDate.ToString("MMM dd, yyyy", CultureInfo.CurrentCulture);
            dtpDisbursementDate.Value = databaseTimestamp;
        }

        private void btnPreviewSchedule_Click(object sender, EventArgs e)
        {
            try
            {
                RefreshSchedulePreview();
                using (RepaymentScheduleForm scheduleForm = new RepaymentScheduleForm(
                    _loan.LoanId,
                    _customer.Fullname,
                    _schedulePreview,
                    true))
                {
                    scheduleForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Unable to preview the repayment schedule.\n\n" + ex.Message,
                    "Schedule Preview Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnConfirmDisbursement_Click(object sender, EventArgs e)
        {
            if (_isProcessing || !UserSession.CanProcessTransactions || !IsEligibleForDisbursement())
            {
                return;
            }

            string releaseMethod = cmbReleaseMethod.SelectedItem as string;
            if (string.IsNullOrWhiteSpace(releaseMethod))
            {
                MessageBox.Show(this, "Select how the loan will be released.",
                    "Release Method Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbReleaseMethod.Focus();
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                this,
                "Confirm disbursement of Loan #" + _loan.LoanId +
                " to " + (_customer.Fullname ?? "the selected customer") +
                " for gross principal of " + FormatMoney(_loan.LoanAmount) + "?",
                "Confirm Disbursement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmation != DialogResult.Yes)
            {
                return;
            }

            _isProcessing = true;
            btnConfirmDisbursement.Enabled = false;

            try
            {
                _loanManager.DisburseLoan(_loan.LoanId, releaseMethod,
                    txtTransactionReference.Text, txtRemarks.Text);

                MessageBox.Show(
                    this,
                    "Loan #" + _loan.LoanId + " was disbursed successfully.",
                    "Disbursement Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Unable to disburse Loan #" + _loan.LoanId + ".\n\n" + ex.Message,
                    "Disbursement Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                _isProcessing = false;
                if (!IsDisposed && DialogResult != DialogResult.OK)
                {
                    btnConfirmDisbursement.Enabled = UserSession.CanProcessTransactions && IsEligibleForDisbursement();
                }
            }
        }

        private void CloseWithoutProcessing(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static string FormatMoney(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
