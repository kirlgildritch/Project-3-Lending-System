using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LendingSystem.Data;
using LendingSystem.Forms.Base;
using LendingSystem.Interfaces;
using LendingSystem.Managers;
using LendingSystem.Models;
using LendingSystem.Theme;

namespace LendingSystem.Forms.Dashboard
{
    public partial class DashboardForm : BufferedForm
    {
        public enum AttentionDestination
        {
            PendingApplications,
            AwaitingApproval,
            PendingDisbursement,
            PaymentsDueToday,
            OverdueLoans
        }

        private readonly CustomerManager _customerManager = new CustomerManager();
        private readonly LoanManager _loanManager = new LoanManager(new CustomerManager());
        private readonly PaymentManager _paymentManager = new PaymentManager();
        private readonly LoanApplicationManager _loanApplicationManager;

        public event Action<AttentionDestination> AttentionDestinationRequested;

        public DashboardForm()
        {
            InitializeComponent();

            WireAttentionNavigation();

            ILoanProductRepository loanProductRepository = new LoanProductRepository();
            _loanApplicationManager = new LoanApplicationManager(
                new LoanApplicationRepository(),
                new UserManager(new UserRepository()),
                new LoanApprovalDecisionRepository(),
                new LoanApprovalConditionManager(new LoanApprovalConditionRepository()),
                loanProductRepository);

            ChartTheme.ApplyDashboard(
                chartFinancialPerformance,
                chartPortfolioStatus);
            AppTheme.ApplyPesoColumnFormat(colOverdueAmount);

            Load += DashboardForm_Load;
            Load += DashboardForm_LoadActiveLoans;
            Load += DashboardForm_LoadOverdueLoans;
            Load += DashboardForm_LoadTotalDisbursed;
            Load += DashboardForm_LoadTotalCollected;
            Load += DashboardForm_LoadOutstandingPrincipal;
            Load += DashboardForm_LoadAttentionIndicators;
            Load += DashboardForm_LoadFinancialPerformance;
            Load += DashboardForm_LoadPortfolioStatus;
            Load += DashboardForm_LoadOverdueLoanRecords;
        }

        private void WireAttentionNavigation()
        {
            WireAttentionRow(
                tablePendingApplications,
                "Pending applications",
                AttentionDestination.PendingApplications);
            WireAttentionRow(
                tableAwaitingApproval,
                "Awaiting approval",
                AttentionDestination.AwaitingApproval);
            WireAttentionRow(
                tablePendingDisbursement,
                "Pending disbursement",
                AttentionDestination.PendingDisbursement);
            WireAttentionRow(
                tablePaymentsDueToday,
                "Payments due today",
                AttentionDestination.PaymentsDueToday);
            WireAttentionRow(
                tableAttentionOverdueLoans,
                "Overdue loans",
                AttentionDestination.OverdueLoans);
        }

        private void WireAttentionRow(
            Control row,
            string accessibleName,
            AttentionDestination destination)
        {
            row.Cursor = Cursors.Hand;
            row.AccessibleName = accessibleName;
            row.AccessibleRole = AccessibleRole.PushButton;
            row.TabStop = true;
            row.Click += (sender, args) => RequestAttentionDestination(destination);
            row.KeyDown += (sender, args) =>
            {
                if (args.KeyCode != Keys.Enter &&
                    args.KeyCode != Keys.Space)
                {
                    return;
                }

                args.Handled = true;
                args.SuppressKeyPress = true;
                RequestAttentionDestination(destination);
            };

            WireAttentionRowChildren(row, destination);
        }

        private void WireAttentionRowChildren(
            Control parent,
            AttentionDestination destination)
        {
            foreach (Control child in parent.Controls)
            {
                child.Cursor = Cursors.Hand;
                child.Click += (sender, args) => RequestAttentionDestination(destination);
                WireAttentionRowChildren(child, destination);
            }
        }

        private void RequestAttentionDestination(AttentionDestination destination)
        {
            AttentionDestinationRequested?.Invoke(destination);
        }

        private async void DashboardForm_Load(object sender, EventArgs e)
        {
            await LoadValueAsync(
                () => _customerManager.GetTotalCustomerCount(),
                value => lblTotalCustomersValue.Text = value,
                count => count.ToString("N0", CultureInfo.CurrentCulture));
        }

        private async void DashboardForm_LoadActiveLoans(object sender, EventArgs e)
        {
            await LoadValueAsync(
                () => _loanManager.GetActiveLoanCount(),
                value => lblActiveLoansValue.Text = value,
                count => count.ToString("N0", CultureInfo.CurrentCulture));
        }

        private async void DashboardForm_LoadOverdueLoans(object sender, EventArgs e)
        {
            await LoadCountAsync(
                () => _loanManager.GetOverdueLoanCount(),
                value =>
                {
                    lblOverdueLoansValue.Text = value;
                    lblAttentionOverdueLoansValue.Text = value;
                });
        }

        private async void DashboardForm_LoadOverdueLoanRecords(object sender, EventArgs e)
        {
            lblOverdueLoansTitle.Values.Text = "Loading...";

            try
            {
                List<OverdueLoanRecord> records = await Task.Run(
                    () => _loanManager.GetOverdueLoanPreview());

                if (IsDisposed)
                {
                    return;
                }

                dgvOverdueLoans.Rows.Clear();
                foreach (OverdueLoanRecord record in records)
                {
                    dgvOverdueLoans.Rows.Add(
                        record.BorrowerFullName,
                        record.OverdueAmount,
                        record.DaysLate);
                }

                lblOverdueLoansTitle.Values.Text = records.Count == 0
                    ? "No overdue"
                    : "Overdue Loans";
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    dgvOverdueLoans.Rows.Clear();
                    lblOverdueLoansTitle.Values.Text = "Unavailable";
                }
            }
        }

        private async void DashboardForm_LoadTotalDisbursed(object sender, EventArgs e)
        {
            await LoadValueAsync(
                () => _loanManager.GetTotalDisbursedAmount(),
                value => lblTotalDisbursedValue.Text = value,
                FormatPesoAmount);
        }

        private async void DashboardForm_LoadTotalCollected(object sender, EventArgs e)
        {
            await LoadValueAsync(
                () => _paymentManager.GetTotalCollectedAmount(),
                value => lblTotalCollectedValue.Text = value,
                FormatPesoAmount);
        }

        private async void DashboardForm_LoadOutstandingPrincipal(object sender, EventArgs e)
        {
            await LoadValueAsync(
                () => _loanManager.GetOutstandingPrincipal(),
                value => lblOutstandingPrincipalValue.Text = value,
                FormatPesoAmount);
        }

        private async void DashboardForm_LoadFinancialPerformance(object sender, EventArgs e)
        {
            DateTime currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DateTime startMonth = currentMonth.AddMonths(-5);
            DateTime endMonthExclusive = currentMonth.AddMonths(1);

            try
            {
                Task<Dictionary<DateTime, decimal>> disbursementTask = Task.Run(
                    () => _loanManager.GetMonthlyDisbursementTotals(
                        startMonth,
                        endMonthExclusive));
                Task<Dictionary<DateTime, decimal>> collectionTask = Task.Run(
                    () => _paymentManager.GetMonthlyCollectionTotals(
                        startMonth,
                        endMonthExclusive));

                await Task.WhenAll(disbursementTask, collectionTask);

                if (IsDisposed)
                {
                    return;
                }

                PopulateFinancialSeries(
                    chartFinancialPerformance.Series["Disbursements"],
                    startMonth,
                    disbursementTask.Result);
                PopulateFinancialSeries(
                    chartFinancialPerformance.Series["Collections"],
                    startMonth,
                    collectionTask.Result);
                ChartTheme.SetFinancialPerformanceAvailability(
                    chartFinancialPerformance,
                    true);
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    chartFinancialPerformance.Series["Disbursements"].Points.Clear();
                    chartFinancialPerformance.Series["Collections"].Points.Clear();
                    ChartTheme.SetFinancialPerformanceAvailability(
                        chartFinancialPerformance,
                        false);
                }
            }
        }

        private static void PopulateFinancialSeries(
            Series series,
            DateTime startMonth,
            Dictionary<DateTime, decimal> monthlyTotals)
        {
            series.Points.Clear();

            for (int monthOffset = 0; monthOffset < 6; monthOffset++)
            {
                DateTime month = startMonth.AddMonths(monthOffset);
                decimal amount = monthlyTotals.TryGetValue(month, out decimal total)
                    ? total
                    : 0m;

                ChartTheme.AddFinancialPerformancePoint(series, month, amount);
            }
        }

        private async void DashboardForm_LoadPortfolioStatus(object sender, EventArgs e)
        {
            try
            {
                LoanPortfolioStatusSummary summary = await Task.Run(
                    () => _loanManager.GetPortfolioStatusSummary());

                if (IsDisposed)
                {
                    return;
                }

                int categoryTotal = summary.CurrentLoanCount
                    + summary.OverdueLoanCount
                    + summary.FullyPaidLoanCount
                    + summary.DefaultedLoanCount
                    + summary.UnclassifiedLoanCount;

                if (categoryTotal != summary.TotalDisbursedLoanCount)
                {
                    throw new InvalidOperationException(
                        "Portfolio categories do not reconcile to the disbursed loan total.");
                }

                Series portfolioSeries = chartPortfolioStatus.Series["Portfolio"];
                portfolioSeries.Points.Clear();
                ChartTheme.AddPortfolioCategory(
                    portfolioSeries, "Current", summary.CurrentLoanCount);
                ChartTheme.AddPortfolioCategory(
                    portfolioSeries, "Overdue", summary.OverdueLoanCount);
                ChartTheme.AddPortfolioCategory(
                    portfolioSeries, "Fully Paid", summary.FullyPaidLoanCount);
                ChartTheme.AddPortfolioCategory(
                    portfolioSeries, "Defaulted", summary.DefaultedLoanCount);
                ChartTheme.AddPortfolioCategory(
                    portfolioSeries, "Unclassified", summary.UnclassifiedLoanCount);

                ChartTheme.SetPortfolioStatus(
                    chartPortfolioStatus,
                    true,
                    summary.TotalDisbursedLoanCount);
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    chartPortfolioStatus.Series["Portfolio"].Points.Clear();
                    ChartTheme.SetPortfolioStatus(chartPortfolioStatus, false, 0);
                }
            }
        }

        private async void DashboardForm_LoadAttentionIndicators(object sender, EventArgs e)
        {
            await Task.WhenAll(
                LoadCountAsync(
                    () => _loanApplicationManager.GetCountByStatus("Pending"),
                    value => lblPendingApplicationsValue.Text = value),
                LoadCountAsync(
                    () => _loanApplicationManager.GetCountByStatus("Under Review"),
                    value => lblAwaitingApprovalValue.Text = value),
                LoadCountAsync(
                    () => _loanManager.GetPendingLoanCount(),
                    value => lblPendingDisbursementValue.Text = value),
                LoadCountAsync(
                    () => _loanManager.GetPaymentsDueTodayLoanCount(),
                    value => lblPaymentsDueTodayValue.Text = value));
        }

        private Task LoadCountAsync(Func<int> getCount, Action<string> setValue)
        {
            return LoadValueAsync(
                getCount,
                setValue,
                count => count.ToString("N0", CultureInfo.CurrentCulture));
        }

        private async Task LoadValueAsync<T>(
            Func<T> loadValue,
            Action<string> setValue,
            Func<T, string> formatValue)
        {
            setValue("Loading...");

            try
            {
                T value = await Task.Run(loadValue);

                if (!IsDisposed)
                {
                    setValue(formatValue(value));
                }
            }
            catch (Exception)
            {
                if (!IsDisposed)
                {
                    setValue("Unavailable");
                }
            }
        }

        private static string FormatPesoAmount(decimal amount)
        {
            return "₱" + amount.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
