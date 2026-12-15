using System;

namespace LendingSystem.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public int ApplicationId { get; set; }
        public int CustomerId { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal InterestRate { get; set; }
        public string InterestType { get; set; }
        public string InterestMethod { get; set; }
        public decimal? ServiceCharge { get; set; }
        public int? GracePeriodDays { get; set; }
        public decimal? PenaltyRate { get; set; }
        public int TermMonths { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public DateTime? MaturityDate { get; set; }
        public string LoanStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalInterest { get; set; }
        public decimal TotalPayable { get; set; }
        public decimal MonthlyAmortization { get; set; }
        public decimal OutstandingBalance { get; set; }
        public DateTime? DisbursementDate { get; set; }
        public DateTime? FullyPaidDate { get; set; }
        public string Remarks { get; set; }
        public int? DisbursedBy { get; set; }
        public string ReleaseMethod { get; set; }
        public string DisbursementReference { get; set; }
        public string DisbursementRemarks { get; set; }
    }
}
