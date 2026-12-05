using System;

namespace LendingSystem.Models
{
    public class LoanApprovalDecision
    {
        public int ApprovalDecisionId { get; set; }
        public int ApplicationId { get; set; }
        public int ApprovalLevel { get; set; }
        public int ApproverId { get; set; }
        public string Decision { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public bool IsOverride { get; set; }
        public string Remarks { get; set; }
        public DateTime DecidedAt { get; set; }
    }
}