using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanApprovalConditionRepository
    {
        List<LoanApprovalCondition> GetByApplicationId(int applicationId);

        int Add(LoanApprovalCondition condition);

        bool Update(LoanApprovalCondition condition);

        bool Delete(int conditionId);
    }
}