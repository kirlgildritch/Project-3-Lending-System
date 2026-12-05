using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ICustomerCreditHistoryRepository
    {
        List<CustomerCreditHistory> GetByCustomerId(int customerId);
    }
}