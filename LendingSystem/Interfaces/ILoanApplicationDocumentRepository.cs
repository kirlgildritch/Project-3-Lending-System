using LendingSystem.Models;
using System.Collections.Generic;

namespace LendingSystem.Interfaces
{
    public interface ILoanApplicationDocumentRepository
    {
        List<LoanApplicationDocument> GetByApplicationId(int applicationId);

        void Add(LoanApplicationDocument document);

        void Update(LoanApplicationDocument document);

        void Delete(int loanApplicationDocumentId);
    }
}