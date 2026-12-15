using System;
using System.Collections.Generic;

namespace LendingSystem.Models
{
    public class CashierDashboardSnapshot
    {
        public DateTime BusinessDateTime { get; set; }
        public decimal CollectionsToday { get; set; }
        public decimal ReleasesToday { get; set; }
        public int PaymentsTodayCount { get; set; }
        public int LoansAwaitingReleaseCount { get; set; }
        public List<CashierDashboardTransaction> RecentTransactions { get; set; }
            = new List<CashierDashboardTransaction>();
    }

    public class CashierDashboardTransaction
    {
        public int RecordId { get; set; }
        public int LoanId { get; set; }
        public bool IsRelease { get; set; }
        public string ReferenceNumber { get; set; }
        public string TransactionId => (IsRelease ? "REL-" : "PAY-") + RecordId;
        public DateTime TransactionDate { get; set; }
        public string BorrowerName { get; set; }
        public string TransactionType => IsRelease ? "Loan release" : "Payment";
        public string PaymentMethod { get; set; }
        public decimal Amount { get; set; }
        public decimal SignedAmount => IsRelease ? -Amount : Amount;
    }
}
