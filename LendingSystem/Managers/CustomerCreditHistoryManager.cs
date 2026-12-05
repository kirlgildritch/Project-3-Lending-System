using System;
using System.Collections.Generic;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Calculators;

namespace LendingSystem.Managers
{
    public class CustomerCreditHistoryManager
    {
        private readonly ICustomerCreditHistoryRepository _repository;
        private readonly CreditUtilizationCalculator _utilizationCalculator;
        private readonly CreditHistoryLengthCalculator _historyLengthCalculator;

        public CustomerCreditHistoryManager(
        ICustomerCreditHistoryRepository repository,
        CreditUtilizationCalculator utilizationCalculator,
        CreditHistoryLengthCalculator historyLengthCalculator)
        {
            _repository = repository;
            _utilizationCalculator = utilizationCalculator;
            _historyLengthCalculator = historyLengthCalculator;
        }
        public List<CustomerCreditHistory> GetByCustomerId(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            return _repository.GetByCustomerId(customerId);
        }
        public int CalculateCreditUtilizationScore(int customerId)
        {
            List<CustomerCreditHistory> creditHistory =
                GetByCustomerId(customerId);

            decimal utilizationPercentage =
                _utilizationCalculator.CalculateUtilization(creditHistory);

            return _utilizationCalculator.CalculateScore(
                utilizationPercentage);
        }
        public int CalculateCreditHistoryLengthScore(int customerId)
        {
            List<CustomerCreditHistory> creditHistory =
                GetByCustomerId(customerId);

            return _historyLengthCalculator.CalculateScore(
                creditHistory,
                DateTime.Today);
        }
    }
}