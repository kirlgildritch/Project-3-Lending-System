using LendingSystem.Models;
using System.Collections.Generic;

namespace LendingSystem.Interfaces
{
    public interface ILoanApplicationRepository
    {
        List<LoanApplication> GetAll();

        LoanApplication GetById(int applicationId);

        int Add(LoanApplication application);

        void Update(LoanApplication application);

        bool RequestRevision(int applicationId, int userId, string remarks);

        List<LoanApplication> GetByCustomerId(int customerId);

        List<LoanApplication> GetByStatus(string status);

        int GetCountByStatus(string status);

        List<LoanApprovalQueueItem> GetApprovalQueue();

        int GetApprovedCountOn(System.DateTime date);




        int ApproveWithDecision(
            LoanApprovalDecision decision,
            string approvalRemarks);

        int RejectWithDecision(
            LoanApprovalDecision decision,
            string rejectionReason);

        int ConditionallyApproveWithConditions(
            LoanApprovalDecision decision,
            List<LoanApprovalCondition> conditions);

        int RecommendForNextLevel(
            LoanApprovalDecision decision);

    }
}
