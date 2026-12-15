using System;
using System.Collections.Generic;

namespace LendingSystem.Models
{
    internal sealed class CashierTransactionHistory
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public string[] Methods { get; set; }
        public List<CashierDashboardTransaction> Transactions { get; set; }
        public decimal Collections { get; set; }
        public decimal Releases { get; set; }
    }

    internal sealed class CashierTransactionDetails
    {
        public User Cashier { get; set; }
        public Payment Payment { get; set; }
        public Loan Loan { get; set; }
        public Customer Customer { get; set; }
        public LoanApplication Application { get; set; }
        public List<PaymentSchedule> Schedules { get; set; }
    }
}
