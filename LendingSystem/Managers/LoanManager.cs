using System;
using LendingSystem.Interfaces;

namespace LendingSystem.Managers
{
    public class LoanManager
    {
        private readonly ILoanRepository _loanRepository;
        private readonly CustomerManager _customerManager;

        public LoanManager(
            ILoanRepository loanRepository,
            CustomerManager customerManager)
        {
            _loanRepository = loanRepository;
            _customerManager = customerManager;
        }

        public int GetExistingLoanCount(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (_customerManager.GetCustomerById(customerId) == null)
                throw new InvalidOperationException("Customer does not exist.");

            return _loanRepository.GetExistingLoanCount(customerId);
        }
        public bool HasLoanWithStatus(int customerId, string loanStatus)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (string.IsNullOrWhiteSpace(loanStatus))
                throw new ArgumentException("Loan status is required.");

            if (_customerManager.GetCustomerById(customerId) == null)
                throw new InvalidOperationException("Customer does not exist.");

            return _loanRepository.HasLoanWithStatus(customerId, loanStatus);
        }
    }
}