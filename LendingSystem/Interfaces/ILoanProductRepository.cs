using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ILoanProductRepository
    {
        List<LoanProduct> GetAll();

        LoanProduct GetById(int loanProductId);

        void Add(LoanProduct loanProduct);

        void Update(LoanProduct loanProduct);

        void Deactivate(int loanProductId);

        void Activate(int loanProductId);

        List<LoanProduct> SearchByName(string name, bool isActive);

        bool ProductNameExists(string productName);

        bool ProductNameExists(string productName, int excludeLoanProductId);

        List<LoanProduct> GetByStatus(bool isActive);
        List<LoanProductTerm> GetTermsByProductId(int loanProductId);
        LoanProductTerm GetTermById(int loanProductTermId);

        void AddTerm(LoanProductTerm term);

        void UpdateTerm(LoanProductTerm term);

        void DeleteTerm(int loanProductTermId);

        bool TermExists(int loanProductId, int termMonths);
        bool TermExists(int loanProductId, int termMonths, int excludeLoanProductTermId);
    }
}
