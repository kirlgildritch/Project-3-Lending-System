using System;
using System.Globalization;
using System.Windows.Forms;
using LendingSystem.Models;

namespace LendingSystem.Forms.Cashier
{
    public partial class CashierDailyReportTransactionsForm : LendingSystem.Forms.Base.AppForm
    {
        public CashierDailyReportTransactionsForm(CashierDailyReportSnapshot report)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            InitializeComponent();
            btnClose.Click += (sender, e) => Close();

            lblDescription.Values.Text = string.Format(
                CultureInfo.CurrentCulture,
                "{0}  •  {1:MMMM d, yyyy}",
                report.CashierName,
                report.ReportDate);

            foreach (CashierDashboardTransaction transaction in report.Transactions)
            {
                dgvTransactions.Rows.Add(
                    transaction.TransactionId,
                    transaction.TransactionDate.ToString(
                        "MMM d, yyyy h:mm tt", CultureInfo.CurrentCulture),
                    transaction.BorrowerName,
                    transaction.TransactionType,
                    transaction.PaymentMethod,
                    "₱" + transaction.Amount.ToString("N2", CultureInfo.CurrentCulture));
            }

            lblRecordCount.Values.Text = report.Transactions.Count == 0
                ? "No transactions were recorded for this cashier on this date."
                : report.Transactions.Count.ToString("N0", CultureInfo.CurrentCulture) +
                  " transaction(s).";
        }
    }
}
