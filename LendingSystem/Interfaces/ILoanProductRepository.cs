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
    }
}