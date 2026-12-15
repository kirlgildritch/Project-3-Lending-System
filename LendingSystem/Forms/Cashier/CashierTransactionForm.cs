using System;
using LendingSystem.Managers;
using LendingSystem.Models;
using System.ComponentModel;
using System.Drawing.Printing;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LendingSystem.Forms.Cashier
{
    public partial class CashierTransactionForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly CashierTransactionManager _manager = new CashierTransactionManager();
        private bool? _isRelease;

        private CashierDashboardTransaction SelectedTransaction =>
            dgvTransactions.SelectedRows.Count == 1
                ? dgvTransactions.SelectedRows[0].DataBoundItem as CashierDashboardTransaction
                : null;

        public CashierTransactionForm()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            BindColumns();
            Load += async (sender, e) => await LoadHistoryAsync(today: true);
            btnRefresh.Click += async (sender, e) => await LoadHistoryAsync();
            btnToday.Click += async (sender, e) => await LoadHistoryAsync(today: true);
            btnApplyFilters.Click += async (sender, e) => await LoadHistoryAsync();
            btnClearFilters.Click += ClearFilters;
            btnAllTransactionsTab.Click += async (sender, e) => await SelectTabAsync(null);
            btnCollectionsTab.Click += async (sender, e) => await SelectTabAsync(false);
            btnDisbursementsTab.Click += async (sender, e) => await SelectTabAsync(true);
            txtSearch.KeyDown += SearchKeyDown;
            dgvTransactions.SelectionChanged += (sender, e) => UpdateSelection();
            btnClearSelection.Click += (sender, e) => ClearSelection();
            btnViewDetails.Click += async (sender, e) => await OpenTransactionAsync(reprint: false);
            btnReprint.Click += async (sender, e) => await OpenTransactionAsync(reprint: true);
        }

        private void BindColumns()
        {
            dgvTransactions.AutoGenerateColumns = false;
            colTransactionId.DataPropertyName = nameof(CashierDashboardTransaction.TransactionId);
            colTransactionDate.DataPropertyName = nameof(CashierDashboardTransaction.TransactionDate);
            colReferenceNumber.DataPropertyName = nameof(CashierDashboardTransaction.ReferenceNumber);
            colLoanId.DataPropertyName = nameof(CashierDashboardTransaction.LoanId);
            colCustomerName.DataPropertyName = nameof(CashierDashboardTransaction.BorrowerName);
            colTransactionType.DataPropertyName = nameof(CashierDashboardTransaction.TransactionType);
            colPaymentMethod.DataPropertyName = nameof(CashierDashboardTransaction.PaymentMethod);
            colAmount.DataPropertyName = nameof(CashierDashboardTransaction.SignedAmount);
        }

        private async void SearchKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            await LoadHistoryAsync();
        }

        private async void ClearFilters(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            cmbPaymentMethod.SelectedIndex = 0;
            await SelectTabAsync(null, today: true);
        }

        private Task SelectTabAsync(bool? isRelease, bool today = false)
        {
            _isRelease = isRelease;
            btnAllTransactionsTab.Checked = !isRelease.HasValue;
            btnCollectionsTab.Checked = isRelease == false;
            btnDisbursementsTab.Checked = isRelease == true;
            return LoadHistoryAsync(today);
        }

        private async Task LoadHistoryAsync(bool today = false)
        {
            DateTime? from = today ? (DateTime?)null : dtpFromDate.Value.Date;
            DateTime? to = today ? (DateTime?)null : dtpToDate.Value.Date;
            string method = cmbPaymentMethod.SelectedIndex > 0 ? cmbPaymentMethod.Text : null;
            string search = txtSearch.Text;

            if (from > to)
            {
                ResetHistory("From date must be on or before To date.");
                return;
            }

            ResetHistory("Loading transactions…");
            tableMain.Enabled = false;
            try
            {
                var history = await Task.Run(() => _manager.GetHistory(from, to, _isRelease, method, search));
                if (!IsDisposed && _manager.HasAccess)
                    ShowHistory(history, method);
            }
            catch (Exception)
            {
                if (!IsDisposed)
                    ResetHistory("Transactions are unavailable. Refresh to try again.");
            }
            finally
            {
                RestoreAccess();
            }
        }

        private void ShowHistory(CashierTransactionHistory history, string method)
        {
            dtpFromDate.Value = history.FromDate;
            dtpToDate.Value = history.ToDate;
            UpdateMethods(history.Methods, method);
            dgvTransactions.DataSource = history.Transactions;
            ClearSelection();

            var currency = CultureInfo.GetCultureInfo("en-PH");
            int count = history.Transactions.Count;
            lblTotalTransactions.Values.Text = count.ToString("N0");
            lblTotalCollections.Values.Text = history.Collections.ToString("C2", currency);
            lblTotalDisbursements.Values.Text = history.Releases.ToString("C2", currency);
            lblRecordCount.Values.Text = count == 0
                ? "No transactions match these filters."
                : $"Showing {count:N0} transaction{(count == 1 ? "" : "s")}.";
        }

        private void UpdateMethods(string[] methods, string selected)
        {
            object allMethods = cmbPaymentMethod.Items[0];
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.Add(allMethods);
            cmbPaymentMethod.Items.AddRange(methods);
            if (selected != null && cmbPaymentMethod.FindStringExact(selected) < 0)
                cmbPaymentMethod.Items.Add(selected);
            cmbPaymentMethod.SelectedIndex = selected == null ? 0 : cmbPaymentMethod.FindStringExact(selected);
        }

        private void ResetHistory(string message)
        {
            dgvTransactions.DataSource = null;
            ClearSelection();
            lblTotalTransactions.Values.Text = "—";
            lblTotalCollections.Values.Text = "—";
            lblTotalDisbursements.Values.Text = "—";
            lblRecordCount.Values.Text = message;
        }

        private void ClearSelection()
        {
            dgvTransactions.CurrentCell = null;
            dgvTransactions.ClearSelection();
            UpdateSelection();
        }

        private void UpdateSelection()
        {
            var row = SelectedTransaction;
            btnClearSelection.Enabled = row != null;
            btnViewDetails.Enabled = row != null;
            btnReprint.Enabled = row != null;
            lblSelectedTransaction.Values.Text = row == null
                ? "Select a transaction to view its details."
                : $"{row.TransactionId} · {row.BorrowerName}";
        }

        private void RestoreAccess()
        {
            if (IsDisposed)
                return;

            tableMain.Enabled = _manager.HasAccess;
            if (!_manager.HasAccess)
                ResetHistory("Sign in as a cashier to view your transactions.");
        }

        private async Task OpenTransactionAsync(bool reprint)
        {
            var row = SelectedTransaction;
            if (row == null)
                return;

            tableMain.Enabled = false;
            try
            {
                var details = await Task.Run(() => _manager.GetDetails(row, reprint));
                if (IsDisposed || !_manager.HasAccess)
                    return;

                if (reprint)
                    PreviewTransaction(details);
                else
                    ShowDetails(details);
            }
            catch (Exception)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, reprint
                        ? "Unable to prepare the document. Refresh the list and check your printer."
                        : "Unable to open this transaction. Refresh the list and try again.",
                        "Transaction History", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                RestoreAccess();
            }
        }

        private void ShowDetails(CashierTransactionDetails details)
        {
            using (Form form = details.Payment != null
                ? (Form)new PaymentDetailsForm(details.Payment)
                : new NewDisbursementDetailsForm(details.Loan, details.Customer,
                    details.Application, details.Cashier, details.Schedules))
            {
                form.ShowDialog(this);
            }
        }

        private void PreviewTransaction(CashierTransactionDetails details)
        {
            using (PrintDocument document = details.Payment != null
                ? (PrintDocument)new PaymentReceiptPrintDocument(details.Payment,
                    details.Loan, details.Customer, details.Cashier)
                : new LoanDisbursementVoucherPrintDocument(details.Loan, details.Customer,
                    details.Application, details.Cashier, details.Schedules))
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
}
