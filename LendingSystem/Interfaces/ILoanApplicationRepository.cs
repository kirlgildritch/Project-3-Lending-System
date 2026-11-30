
using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanApplicationRepository
    {
        List<LoanApplication> GetAll();

        LoanApplication GetById(int applicationId);

        void Add(LoanApplication application);

        void Update(LoanApplication application);

        List<LoanApplication> GetByCustomerId(int customerId);

        List<LoanApplication> GetByStatus(string status);
    }
}
