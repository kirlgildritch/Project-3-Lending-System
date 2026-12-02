using System;

namespace LendingSystem.Models
{
    public class LoanApplicationDocument
    {
        public int LoanApplicationDocumentId { get; set; }

        public int ApplicationId { get; set; }

        public int LoanProductDocumentId { get; set; }

        public bool IsSubmitted { get; set; }

        public DateTime? SubmittedAt { get; set; }

        public string Remarks { get; set; }

        public string DocumentName { get; set; }
    }
}