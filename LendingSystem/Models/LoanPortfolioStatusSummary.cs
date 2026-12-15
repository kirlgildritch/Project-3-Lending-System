namespace LendingSystem.Models
{
    public sealed class LoanPortfolioStatusSummary
    {
        public int TotalDisbursedLoanCount { get; set; }
        public int CurrentLoanCount { get; set; }
        public int OverdueLoanCount { get; set; }
        public int FullyPaidLoanCount { get; set; }
        public int DefaultedLoanCount { get; set; }
        public int UnclassifiedLoanCount { get; set; }
        public int IncompleteDisbursementMarkerCount { get; set; }
        public int UnsupportedDisbursementStatusCount { get; set; }
    }
}
