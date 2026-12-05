
using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanApplicationHistoryRepository
    {
        List<LoanApplicationHistory> GetByApplicationId(int applicationId);

        int Add(LoanApplicationHistory history);
    }
}
