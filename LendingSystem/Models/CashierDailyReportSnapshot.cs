using System;
using System.Collections.Generic;

namespace LendingSystem.Models
{
    public class CashierDailyReportSnapshot
    {
        public DateTime ReportDate { get; set; }
        public string CashierName { get; set; }
        public decimal TotalCollections { get; set; }
        public int PaymentCount { get; set; }
        public decimal TotalReleases { get; set; }
        public int ReleasedLoanCount { get; set; }
        public decimal CashReleaseAmount { get; set; }
        public int UnclassifiedReleaseCount { get; set; }
        public decimal UnclassifiedReleaseAmount { get; set; }
        public List<CashierDailyReportMethodBreakdown> MethodBreakdown { get; set; }
            = new List<CashierDailyReportMethodBreakdown>();
        public List<CashierDashboardTransaction> Transactions { get; set; }
            = new List<CashierDashboardTransaction>();
    }

    public class CashierDailyReportMethodBreakdown
    {
        public string Method { get; set; }
        public int PaymentCount { get; set; }
        public decimal CollectionAmount { get; set; }
        public int ReleasedLoanCount { get; set; }
        public decimal ReleaseAmount { get; set; }
    }

    public class CashierCashReconciliationResult
    {
        public decimal ExpectedCash { get; set; }
        public decimal Variance { get; set; }
    }
}
