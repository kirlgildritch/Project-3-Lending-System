using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using LendingSystem.Managers;
using LendingSystem.Models;

namespace LendingSystem.Forms.Cashier
{
    public partial class CashierDashboardForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly CashierDashboardManager _dashboardManager =
            new CashierDashboardManager();
        private bool _isLoading;

        public event EventHandler ViewAllTransactionsRequested;

        public CashierDashboardForm()
        {
            InitializeComponent();

            Load += CashierDashboardForm_Load;
            btnRefresh.Click += btnRefresh_Click;
            btnViewAllTransactions.Click += (sender, e) =>
                ViewAllTransactionsRequested?.Invoke(this, e);
        }

        private async void CashierDashboardForm_Load(object sender, EventArgs e)
        {
            await LoadDashboardAsync();
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDashboardAsync();
        }

        private async Task LoadDashboardAsync()
        {
            if (_isLoading || IsDisposed)
            {
                return;
            }

            _isLoading = true;
            btnRefresh.Enabled = false;
            SetLoadingState();

            try
            {
                CashierDashboardSnapshot snapshot = await Task.Run(
                    () => _dashboardManager.GetDashboardSnapshot());

                if (!IsDisposed)
                {
                    DisplaySnapshot(snapshot);
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    DisplayUnavailableState();
                }
            }
            finally
            {
                _isLoading = false;
                if (!IsDisposed)
                {
                    btnRefresh.Enabled = true;
                }
            }
        }

        private void SetLoadingState()
        {
            lblBusinessDate.Values.Text = "Loading business date…";
            lblCollectionsToday.Values.Text = "Loading...";
            lblDisbursementsToday.Values.Text = "Loading...";
            lblPaymentsToday.Values.Text = "Loading...";
            lblPendingReleaseCount.Values.Text = "Loading...";
            dgvRecentTransactions.Rows.Clear();
            lblTransactionCount.Values.Text = "Loading recent transactions...";
        }

        private void DisplaySnapshot(CashierDashboardSnapshot snapshot)
        {
            lblBusinessDate.Values.Text = "Business date · " +
                snapshot.BusinessDateTime.ToString(
                    "dddd, MMMM d, yyyy",
                    CultureInfo.CurrentCulture);
            lblCollectionsToday.Values.Text = FormatPeso(snapshot.CollectionsToday);
            lblDisbursementsToday.Values.Text = FormatPeso(snapshot.ReleasesToday);
            lblPaymentsToday.Values.Text = snapshot.PaymentsTodayCount.ToString(
                "N0",
                CultureInfo.CurrentCulture);
            lblPendingReleaseCount.Values.Text = snapshot.LoansAwaitingReleaseCount.ToString(
                "N0",
                CultureInfo.CurrentCulture);

            dgvRecentTransactions.Rows.Clear();
            foreach (CashierDashboardTransaction transaction in snapshot.RecentTransactions)
            {
                dgvRecentTransactions.Rows.Add(
                    transaction.TransactionId,
                    transaction.TransactionDate,
                    transaction.BorrowerName,
                    transaction.TransactionType,
                    transaction.PaymentMethod,
                    transaction.SignedAmount);
            }

            lblTransactionCount.Values.Text = snapshot.RecentTransactions.Count == 0
                ? "No cashier transactions have been recorded yet."
                : snapshot.RecentTransactions.Count.ToString(
                    "N0",
                    CultureInfo.CurrentCulture) + " recent transaction(s) loaded.";
        }

        private void DisplayUnavailableState()
        {
            lblBusinessDate.Values.Text = "Business date unavailable";
            lblCollectionsToday.Values.Text = "Unavailable";
            lblDisbursementsToday.Values.Text = "Unavailable";
            lblPaymentsToday.Values.Text = "Unavailable";
            lblPendingReleaseCount.Values.Text = "Unavailable";
            dgvRecentTransactions.Rows.Clear();
            lblTransactionCount.Values.Text = "Recent transactions unavailable.";
        }

        private static string FormatPeso(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
