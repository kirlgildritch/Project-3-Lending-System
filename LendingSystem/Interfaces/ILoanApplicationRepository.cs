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

        List<LoanApplication> GetByCustomerId(int customerId);

        List<LoanApplication> GetByStatus(string status);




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