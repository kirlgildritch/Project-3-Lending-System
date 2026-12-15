using System;

namespace LendingSystem.Models
{
    public class LoanApprovalHistoryItem
    {
        public int ApprovalDecisionId { get; set; }
        public int ApplicationId { get; set; }
        public string CustomerName { get; set; }
        public string LoanProductName { get; set; }
        public decimal RequestedAmount { get; set; }
        public int ApprovalLevel { get; set; }
        public string Decision { get; set; }
        public decimal? ApprovedAmount { get; set; }
        public string ApproverName { get; set; }
        public DateTime DecidedAt { get; set; }
        public bool IsOverride { get; set; }

        public decimal Amount
        {
            get { return ApprovedAmount ?? RequestedAmount; }
        }
    }
}
