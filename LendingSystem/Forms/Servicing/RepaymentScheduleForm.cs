using LendingSystem.Models;
using LendingSystem.Theme;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LendingSystem.Forms
{
    public partial class RepaymentScheduleForm : LendingSystem.Forms.Base.AppForm
    {
        private readonly List<PaymentSchedule> _schedules = new List<PaymentSchedule>();

        public RepaymentScheduleForm()
        {
            InitializeComponent();
            ApplyCurrencyFormats();
        }

        public RepaymentScheduleForm(
            int loanId,
            string borrowerName,
            IEnumerable<PaymentSchedule> schedules,
            bool isPreview)
            : this()
        {
            if (loanId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(loanId));
            }

            _schedules = schedules == null
                ? new List<PaymentSchedule>()
                : schedules.OrderBy(schedule => schedule.DueDate)
                    .ThenBy(schedule => schedule.InstallmentNumber)
                    .ToList();

            lblLoanContext.Values.Text =
                "Loan #" + loanId.ToString(CultureInfo.CurrentCulture) +
                " · " + (string.IsNullOrWhiteSpace(borrowerName)
                    ? "Borrower unavailable"
                    : borrowerName);

            lblDescription.Values.Text = isPreview
                ? "Preview only. The schedule is generated again when the disbursement is confirmed."
                : "Persisted repayment schedule · read-only.";

            LoadScheduleRows();
        }

        private void ApplyCurrencyFormats()
        {
            AppTheme.ApplyPesoColumnFormat(colPrincipal);
            AppTheme.ApplyPesoColumnFormat(colInterest);
            AppTheme.ApplyPesoColumnFormat(colServiceCharge);
            AppTheme.ApplyPesoColumnFormat(colTotalDue);
            AppTheme.ApplyPesoColumnFormat(colAmountPaid);
        }

        private void LoadScheduleRows()
        {
            dgvSchedule.Rows.Clear();

            foreach (PaymentSchedule schedule in _schedules)
            {
                dgvSchedule.Rows.Add(
                    schedule.InstallmentNumber,
                    schedule.DueDate,
                    schedule.PrincipalDue,
                    schedule.InterestDue,
                    schedule.ServiceChargeDue,
                    schedule.TotalDue,
                    schedule.AmountPaid,
                    string.IsNullOrWhiteSpace(schedule.PaymentStatus)
                        ? "—"
                        : schedule.PaymentStatus,
                    schedule.PaidDate.HasValue
                        ? (object)schedule.PaidDate.Value
                        : DBNull.Value);
            }

            lblInstallmentCount.Values.Text = _schedules.Count.ToString(
                "N0",
                CultureInfo.CurrentCulture) +
                (_schedules.Count == 1 ? " installment" : " installments");

            lblEmptyState.Visible = _schedules.Count == 0;
            if (lblEmptyState.Visible)
            {
                lblEmptyState.BringToFront();
            }
        }

    }
}
