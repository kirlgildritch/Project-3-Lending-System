using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanProductDocumentRepository
    {
        List<LoanProductDocument> GetByLoanProductId(int loanProductId);

        void Add(LoanProductDocument document);

        void Update(LoanProductDocument document);

        void Delete(int loanProductDocumentId);

        bool DocumentNameExists(int loanProductId, string documentName);

        bool DocumentNameExists(int loanProductId, string documentName, int excludeLoanProductDocumentId);
    }
}