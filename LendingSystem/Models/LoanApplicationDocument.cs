using System;

namespace LendingSystem.Models
{
    public class LoanApplicationDocument
    {
        public int LoanApplicationDocumentId { get; set; }

        public int ApplicationId { get; set; }

        public int LoanProductDocumentId { get; set; }

        public bool IsSubmitted { get; set; }

        public bool? IsRequired { get; set; }

        public string ReviewStatus { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string Remarks { get; set; }

        public string DocumentName { get; set; }
    }
    public static class LoanApplicationDocumentReviewStatuses
    {
        public const string NotSubmitted = "Not Submitted";
        public const string Submitted = "Submitted";
        public const string UnderReview = "Under Review";
        public const string Accepted = "Accepted";
        public const string NeedsResubmission = "Needs Resubmission";

        public static bool IsValid(string status)
        {
            return status == NotSubmitted ||
                status == Submitted ||
                status == UnderReview ||
                status == Accepted ||
                status == NeedsResubmission;
        }
    }
}
