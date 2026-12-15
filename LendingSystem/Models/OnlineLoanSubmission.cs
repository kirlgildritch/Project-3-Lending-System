
using System;

namespace LendingSystem.Models
{
    public class OnlineLoanSubmission
    {
        public int SubmissionId { get; set; }

        public int BorrowerAccountId { get; set; }

        public int? CustomerId { get; set; }

        public string BorrowerName { get; set; }

        public string BorrowerFirstName { get; set; }

        public string BorrowerMiddleName { get; set; }

        public string BorrowerLastName { get; set; }

        public string Email { get; set; }

        public string ContactNumber { get; set; }

        public int LoanProductTermId { get; set; }

        public string ProductName { get; set; }

        public int TermMonths { get; set; }

        public decimal RequestedAmount { get; set; }

        public string LoanPurpose { get; set; }

        public DateTime? DesiredReleaseDate { get; set; }

        public string CollateralDescription { get; set; }

        public decimal? CollateralEstimatedValue { get; set; }

        public string CollateralOwner { get; set; }

        public string SubmissionStatus { get; set; }

        public DateTime SubmittedAt { get; set; }

        public int? ReviewedBy { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string ReviewRemarks { get; set; }

        public int? ApplicationId { get; set; }

        public string ReferenceNumber
        {
            get
            {
                return $"APP-{SubmissionId:D5}";
            }
        }

        public string Address { get; set; }

        public string EmploymentStatus { get; set; }

        public string EmployerName { get; set; }

        public string Occupation { get; set; }

        public decimal? MonthlyIncome { get; set; }
        public decimal? DeclaredMonthlyIncome { get; set; }
        public decimal? DeclaredMonthlyExpenses { get; set; }

        public DateTime? EmploymentStartDate { get; set; }
    }
}
