using System;
using System.Linq;
using LendingSystem.Data;
using LendingSystem.Models;
using LendingSystem.Security;

namespace LendingSystem.Managers
{
    internal sealed class CashierTransactionManager
    {
        private readonly User _cashier = UserSession.CurrentUser;
        private readonly CashierTransactionRepository _transactions = new CashierTransactionRepository();
        private readonly LoanRepository _loans = new LoanRepository();

        public bool HasAccess => UserSession.CanProcessTransactions &&
            UserSession.CurrentUser == _cashier && _cashier.Role == "Cashier/Teller";

        public CashierTransactionHistory GetHistory(
            DateTime? fromDate, DateTime? toDate, bool? isRelease, string method, string search)
        {
            RequireCashier();
            DateTime start = fromDate?.Date ?? _loans.GetDatabaseCurrentDateTime().Date;
            DateTime end = toDate?.Date ?? start;
            if (start > end || end == DateTime.MaxValue.Date)
                throw new ArgumentException("Select a valid date range.");

            var rows = _transactions.GetTransactions(_cashier.UserId, start, end.AddDays(1));
            string term = search?.Trim();
            var filtered = rows.Where(row =>
                (!isRelease.HasValue || row.IsRelease == isRelease.Value) &&
                (method == null || string.Equals(row.PaymentMethod, method, StringComparison.OrdinalIgnoreCase)) &&
                MatchesSearch(row, term)).ToList();

            return new CashierTransactionHistory
            {
                FromDate = start,
                ToDate = end,
                Methods = rows.Select(row => row.PaymentMethod)
                    .Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(value => value).ToArray(),
                Transactions = filtered,
                Collections = filtered.Where(row => !row.IsRelease).Sum(row => row.Amount),
                Releases = filtered.Where(row => row.IsRelease).Sum(row => row.Amount)
            };
        }

        private static bool MatchesSearch(CashierDashboardTransaction row, string term)
        {
            return string.IsNullOrEmpty(term) ||
                row.TransactionId.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                row.LoanId.ToString().Contains(term) ||
                row.BorrowerName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                row.ReferenceNumber?.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public CashierTransactionDetails GetDetails(CashierDashboardTransaction row, bool forPrinting)
        {
            RequireCashier();
            if (row == null)
                throw new ArgumentNullException(nameof(row));

            var details = new CashierTransactionDetails { Cashier = _cashier };
            if (!row.IsRelease)
            {
                Payment payment = new PaymentRepository().GetById(row.RecordId);
                if (payment == null || payment.ProcessedBy != _cashier.UserId || payment.LoanId != row.LoanId)
                    throw new UnauthorizedAccessException();

                details.Payment = payment;
                // PaymentDetailsForm loads its own related records.
                if (!forPrinting)
                    return details;
            }

            Loan loan = _loans.GetById(row.LoanId);
            if (row.IsRelease)
            {
                if (loan == null || loan.LoanId != row.RecordId || loan.DisbursedBy != _cashier.UserId ||
                    !loan.DisbursementDate.HasValue || !IsReleasedStatus(loan.LoanStatus))
                    throw new UnauthorizedAccessException();

                details.Application = new LoanApplicationRepository().GetById(loan.ApplicationId);
                details.Schedules = new PaymentScheduleRepository().GetByLoanId(loan.LoanId);
            }

            details.Loan = loan;
            if (loan != null)
                details.Customer = new CustomerRepository().GetById(loan.CustomerId);
            return details;
        }

        private static bool IsReleasedStatus(string status)
        {
            return status == "Active" || status == "Overdue" ||
                status == "Defaulted" || status == "Fully Paid";
        }

        private void RequireCashier()
        {
            if (!HasAccess)
                throw new UnauthorizedAccessException();
        }
    }
}
