using System;
using LendingSystem.Models;
using LendingSystem.Calculators;

namespace LendingSystem.Managers
{
    public class IncomeStabilityManager
    {
        private readonly CustomerManager _customerManager;
        private readonly IncomeStabilityCalculator _calculator;

        public IncomeStabilityManager(
            CustomerManager customerManager,
            IncomeStabilityCalculator calculator)
        {
            _customerManager = customerManager;
            _calculator = calculator;
        }

        public int CalculateIncomeStabilityScore(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            Customer customer = _customerManager.GetCustomerById(customerId);

            if (customer == null)
                throw new InvalidOperationException("Customer does not exist.");

            return _calculator.CalculateScore(customer, DateTime.Today);
        }
    }
}