using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Security;

namespace LendingSystem.Forms.Cashier
{
    public partial class CashierDailyReportForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly CashierDailyReportManager _reportManager =
            new CashierDailyReportManager();
        private CashierDailyReportSnapshot _currentReport;
        private bool _isLoading;

        public CashierDailyReportForm()
        {
            InitializeComponent();

            lblCashier.Values.Text = "Cashier: " +
                (UserSession.CurrentUser?.FullName ?? "Unavailable");

            Load += CashierDailyReportForm_Load;
            dtpReportDate.ValueChanged += dtpReportDate_ValueChanged;
            btnGenerateReport.Click += btnGenerateReport_Click;
            btnCalculate.Click += btnCalculate_Click;
            btnViewTransactions.Click += btnViewTransactions_Click;
            btnPrintReport.Click += btnPrintReport_Click;
        }

        private async void CashierDailyReportForm_Load(object sender, EventArgs e)
        {
            await GenerateReportAsync();
        }

        private async void btnGenerateReport_Click(object sender, EventArgs e)
        {
            await GenerateReportAsync();
        }

        private void dtpReportDate_ValueChanged(object sender, EventArgs e)
        {
            if (_isLoading || _currentReport == null ||
                _currentReport.ReportDate.Date == dtpReportDate.Value.Date)
            {
                return;
            }

            _currentReport = null;
            btnViewTransactions.Enabled = false;
            btnPrintReport.Enabled = false;
            lblTotalCollections.Values.Text = "—";
            lblTotalDisbursements.Values.Text = "—";
            lblPaymentCount.Values.Text = "—";
            lblReleasedLoanCount.Values.Text = "—";
            dgvPaymentMethodBreakdown.Rows.Clear();
            lblBreakdownTotal.Values.Text = "Generate a report for the selected date.";
            lblBreakdownDescription.Values.Text = "No report is currently loaded.";
            lblReportNotice.Values.Text = "Generate a report for the selected date.";
            lblCashCollections.Values.Text = "—";
            lblCashReleases.Values.Text = "—";
            SetReconciliationUnavailable("Generate a report before calculating cash variance.");
        }

        private async Task GenerateReportAsync()
        {
            if (_isLoading || IsDisposed)
                return;

            _isLoading = true;
            btnGenerateReport.Enabled = false;
            btnViewTransactions.Enabled = false;
            btnPrintReport.Enabled = false;
            SetLoadingState();

            try
            {
                DateTime reportDate = dtpReportDate.Value.Date;
                CashierDailyReportSnapshot report = await Task.Run(
                    () => _reportManager.GetReport(reportDate));

                if (!IsDisposed)
                {
                    _currentReport = report;
                    DisplayReport(report);
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    _currentReport = null;
                    DisplayUnavailableState();
                }
            }
            finally
            {
                _isLoading = false;
                if (!IsDisposed)
                    btnGenerateReport.Enabled = true;
            }
        }

        private void SetLoadingState()
        {
            lblTotalCollections.Values.Text = "Loading...";
            lblTotalDisbursements.Values.Text = "Loading...";
            lblPaymentCount.Values.Text = "Loading...";
            lblReleasedLoanCount.Values.Text = "Loading...";
            lblBreakdownTotal.Values.Text = "Loading report data...";
            dgvPaymentMethodBreakdown.Rows.Clear();
            lblReportNotice.Values.Text = "Loading report for the selected date...";
            lblCashCollections.Values.Text = "Loading...";
            lblCashReleases.Values.Text = "Loading...";
            SetReconciliationUnavailable("Report is loading.");
        }

        private void DisplayReport(CashierDailyReportSnapshot report)
        {
            lblCashier.Values.Text = "Cashier: " + report.CashierName;
            lblTotalCollections.Values.Text = FormatPeso(report.TotalCollections);
            lblTotalDisbursements.Values.Text = FormatPeso(report.TotalReleases);
            lblPaymentCount.Values.Text = report.PaymentCount.ToString(
                "N0", CultureInfo.CurrentCulture);
            lblReleasedLoanCount.Values.Text = report.ReleasedLoanCount.ToString(
                "N0", CultureInfo.CurrentCulture);

            dgvPaymentMethodBreakdown.Rows.Clear();
            foreach (CashierDailyReportMethodBreakdown item in report.MethodBreakdown)
            {
                dgvPaymentMethodBreakdown.Rows.Add(
                    item.Method,
                    item.PaymentCount.ToString("N0", CultureInfo.CurrentCulture),
                    FormatPeso(item.CollectionAmount),
                    item.ReleasedLoanCount.ToString("N0", CultureInfo.CurrentCulture),
                    FormatPeso(item.ReleaseAmount));
            }

            lblBreakdownTotal.Values.Text = "Report totals are shown above.";
            lblBreakdownDescription.Values.Text =
                report.MethodBreakdown.Count == 0
                    ? "No transactions were recorded for this cashier on this date."
                    : "Collections and loan releases are grouped by their recorded transaction methods.";
            ConfigureReconciliation(report);
            lblReportNotice.Values.Text = report.UnclassifiedReleaseCount > 0
                ? string.Format(
                    CultureInfo.CurrentCulture,
                    "Report for {0:MMM d, yyyy} generated. Cash variance is unavailable for {1} release(s) with an unknown method.",
                    report.ReportDate,
                    report.UnclassifiedReleaseCount)
                : string.Format(
                    CultureInfo.CurrentCulture,
                    "Report for {0:MMM d, yyyy} generated. Cash reconciliation values are temporary and are not saved.",
                    report.ReportDate);

            btnViewTransactions.Enabled = true;
            btnPrintReport.Enabled = true;
        }

        private void ConfigureReconciliation(CashierDailyReportSnapshot report)
        {
            decimal cashCollections = report.MethodBreakdown
                .Where(item => string.Equals(
                    item.Method, "Cash", StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.CollectionAmount);

            lblCashCollections.Values.Text = FormatPeso(cashCollections);
            lblCashReleases.Values.Text = report.UnclassifiedReleaseCount == 0
                ? FormatPeso(report.CashReleaseAmount)
                : "Incomplete · " + FormatPeso(report.CashReleaseAmount);

            bool canCalculate = report.UnclassifiedReleaseCount == 0;
            txtOpeningCash.Enabled = canCalculate;
            txtOtherCashMovements.Enabled = canCalculate;
            txtActualCash.Enabled = canCalculate;
            btnCalculate.Enabled = canCalculate;
            txtOpeningCash.Text = string.Empty;
            txtOtherCashMovements.Text = canCalculate ? "0" : "Not available";
            txtActualCash.Text = canCalculate ? string.Empty : "Not available";
            lblExpectedCash.Values.Text = "Not calculated";
            lblCashVariance.Values.Text = "Not calculated";
            lblReconciliationDescription.Values.Text = canCalculate
                ? "Enter drawer amounts to calculate variance. The result is not saved."
                : "One or more loan release methods are unknown, so cash variance cannot be calculated for this date.";
            lblReconciliationStatus.Values.Text = canCalculate
                ? "Other net cash movements default to ₱0.00. Enter a signed amount if needed."
                : "Cash reconciliation is unavailable while a release method is unknown.";
        }

        private void SetReconciliationUnavailable(string reason)
        {
            lblReconciliationDescription.Values.Text =
                "Enter drawer amounts to calculate variance. Values are not saved.";
            txtOpeningCash.Text = "Not recorded";
            txtOtherCashMovements.Text = "Not recorded";
            txtActualCash.Text = "Not recorded";
            txtOpeningCash.Enabled = false;
            txtOtherCashMovements.Enabled = false;
            txtActualCash.Enabled = false;
            lblExpectedCash.Values.Text = "Unavailable";
            lblCashVariance.Values.Text = "Unavailable";
            lblReconciliationStatus.Values.Text = reason;
            btnCalculate.Enabled = false;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (_currentReport == null)
                return;

            if (!TryParseAmount(txtOpeningCash.Text, out decimal openingCash) ||
                !TryParseAmount(txtActualCash.Text, out decimal actualCash))
            {
                lblReconciliationStatus.Values.Text =
                    "Enter valid opening and actual cash amounts.";
                return;
            }

            decimal otherMovements = 0m;
            if (!string.IsNullOrWhiteSpace(txtOtherCashMovements.Text) &&
                !TryParseAmount(txtOtherCashMovements.Text, out otherMovements))
            {
                lblReconciliationStatus.Values.Text =
                    "Enter a valid signed amount for other cash movements.";
                return;
            }

            try
            {
                CashierCashReconciliationResult result =
                    _reportManager.CalculateCashReconciliation(
                        _currentReport,
                        openingCash,
                        otherMovements,
                        actualCash);

                lblExpectedCash.Values.Text = FormatPeso(result.ExpectedCash);
                lblCashVariance.Values.Text = result.Variance < 0m
                    ? "−" + FormatPeso(Math.Abs(result.Variance))
                    : "+" + FormatPeso(result.Variance);
                lblReconciliationStatus.Values.Text = result.Variance == 0m
                    ? "Cash balances match. This calculation is not saved."
                    : result.Variance > 0m
                        ? "Cash is over by " + FormatPeso(result.Variance) + ". This calculation is not saved."
                        : "Cash is short by " + FormatPeso(Math.Abs(result.Variance)) + ". This calculation is not saved.";
            }
            catch (Exception ex)
            {
                lblReconciliationStatus.Values.Text = ex.Message;
            }
        }

        private void DisplayUnavailableState()
        {
            lblTotalCollections.Values.Text = "Unavailable";
            lblTotalDisbursements.Values.Text = "Unavailable";
            lblPaymentCount.Values.Text = "Unavailable";
            lblReleasedLoanCount.Values.Text = "Unavailable";
            lblBreakdownTotal.Values.Text = "Report data unavailable.";
            lblBreakdownDescription.Values.Text = "The payment and release breakdown could not be loaded.";
            dgvPaymentMethodBreakdown.Rows.Clear();
            lblReportNotice.Values.Text =
                "The report could not be loaded. Check the database connection and try again.";
            lblCashCollections.Values.Text = "Unavailable";
            lblCashReleases.Values.Text = "Unavailable";
            SetReconciliationUnavailable("Cash reconciliation is unavailable.");
        }

        private void btnViewTransactions_Click(object sender, EventArgs e)
        {
            if (_currentReport == null)
                return;

            using (CashierDailyReportTransactionsForm form =
                new CashierDailyReportTransactionsForm(_currentReport))
            {
                form.ShowDialog(this);
            }
        }

        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (_currentReport == null)
                return;

            using (CashierDailyReportPrintDocument document =
                new CashierDailyReportPrintDocument(_currentReport))
            using (PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 1100,
                Height = 800,
                StartPosition = FormStartPosition.CenterParent
            })
            {
                preview.ShowDialog(this);
            }
        }

        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }

        private static bool TryParseAmount(string value, out decimal amount)
        {
            return decimal.TryParse(
                value,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount);
        }
    }
}
