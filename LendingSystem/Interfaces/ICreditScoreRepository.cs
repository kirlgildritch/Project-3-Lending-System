using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ICreditScoreRepository
    {
        CreditScore GetByCustomerId(int customerId);

        int Add(CreditScore creditScore);

        bool Update(CreditScore creditScore);
    }
}