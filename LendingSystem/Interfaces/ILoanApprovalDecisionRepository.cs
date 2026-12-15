using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanApprovalDecisionRepository
    {
        List<LoanApprovalDecision> GetByApplicationId(int applicationId);

        List<LoanApprovalHistoryItem> GetAllHistory();

        int Add(LoanApprovalDecision decision);
    }
}
