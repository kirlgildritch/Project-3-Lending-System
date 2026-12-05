using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanApprovalDecisionRepository
    {
        List<LoanApprovalDecision> GetByApplicationId(int applicationId);

        int Add(LoanApprovalDecision decision);
    }
}