namespace LendingSystem.Models
{
    public class LoanApprovalQueueItem
    {
        public int ApplicationId { get; set; }
        public string CustomerName { get; set; }
        public string LoanProductName { get; set; }
        public decimal RequestedAmount { get; set; }
        public string EvaluationResult { get; set; }
        public string LatestDecision { get; set; }
        public int? LatestApprovalLevel { get; set; }
        public int CurrentApprovalLevel { get; set; }

        public bool IsConditionalApproval
        {
            get { return LatestDecision == "Conditional Approval"; }
        }
    }
}
