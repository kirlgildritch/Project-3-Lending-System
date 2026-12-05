using System;

namespace LendingSystem.Models
{
    public class CreditScore
    {
        public int CreditScoreId { get; set; }
        public int CustomerId { get; set; }
        public int? CreditScoreValue { get; set; }
        public DateTime AssessmentDate { get; set; }

        public int? PaymentHistoryScore { get; set; }
        public int? CreditUtilizationScore { get; set; }
        public int? CreditHistoryLengthScore { get; set; }
        public int? IncomeStabilityScore { get; set; }

        public string Remarks { get; set; }
    }
}