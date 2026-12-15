
using System;

namespace LendingSystem.Models
{
    public class LoanApplication
    {
        public int ApplicationId { get; set; }
        public decimal? DeclaredMonthlyIncome { get; set; }
        public decimal? DeclaredMonthlyExpenses { get; set; }
        public decimal? PortalProfileIncome { get; set; }
        public string BorrowerRevisionMessage { get; set; }

        public int CustomerId { get; set; }

        public int LoanProductTermId { get; set; }
        public string CustomerName { get; set; }
        public string LoanProductName { get; set; }
        public int TermMonths { get; set; }

        public decimal RequestedAmount { get; set; }

        public string LoanPurpose { get; set; }

        public DateTime? DesiredReleaseDate { get; set; }

        public string ApplicationStatus { get; set; }

        public DateTime ApplicationDate { get; set; }

        public int? CoMakerCustomerId { get; set; }

        public string CollateralDescription { get; set; }

        public decimal? CollateralEstimatedValue { get; set; }

        public string CollateralOwner { get; set; }

        public string ApprovalRemarks { get; set; }

        public int? EvaluatedBy { get; set; }

        public int? CreditScore { get; set; }

        public int? ExistingLoanCount { get; set; }

        public string EvaluationResult { get; set; }

        public DateTime? EvaluatedAt { get; set; }

        public decimal? ApprovedAmount { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public int? ApprovedBy { get; set; }

        public DateTime? RejectedAt { get; set; }

        public int? RejectedBy { get; set; }
    }
}
