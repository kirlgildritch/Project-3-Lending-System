using System.Collections.Generic;
using LendingSystem.Models;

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

        bool RecordEvaluation(int applicationId, int? evaluatedBy);

        bool Approve(int applicationId, decimal approvedAmount,
            int approvedBy, string approvalRemarks);

        bool Reject(int applicationId, int rejectedBy,
            string rejectionReason);
            
        int ApproveWithDecision(
            LoanApprovalDecision decision,
            string approvalRemarks);
            
        int RejectWithDecision(
            LoanApprovalDecision decision,
            string rejectionReason);

            int ConditionallyApproveWithConditions(
                LoanApprovalDecision decision,
                List<LoanApprovalCondition> conditions);
    }
}