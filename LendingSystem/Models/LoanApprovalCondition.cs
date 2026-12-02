using System;

namespace LendingSystem.Models
{
    public class LoanApprovalCondition
    {
        public int ConditionId { get; set; }

        public int ApplicationId { get; set; }

        public string ConditionDescription { get; set; }

        public bool IsSatisfied { get; set; }

        public DateTime? SatisfiedAt { get; set; }
    }
}