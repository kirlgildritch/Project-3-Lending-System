using System;

namespace LendingSystem.Models
{
    public class LoanEvaluation
    {
        public int EvaluationId { get; set; }

        public int ApplicationId { get; set; }

        public int? CreditScore { get; set; }

        public int ExistingLoanCount { get; set; }

        public string EvaluationResult { get; set; }

        public string EvaluationRemarks { get; set; }

        public DateTime EvaluatedAt { get; set; }

        public int? EvaluatedBy { get; set; }
    }
}