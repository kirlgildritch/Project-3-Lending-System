using System;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Calculators;
namespace LendingSystem.Managers
{
    public class CreditScoreManager
    {
        private readonly ICreditScoreRepository _creditScoreRepository;
        private readonly CreditScoreCalculator _creditScoreCalculator;
        public CreditScoreManager(
            ICreditScoreRepository creditScoreRepository,
            CreditScoreCalculator creditScoreCalculator)
        {
            _creditScoreRepository = creditScoreRepository;
            _creditScoreCalculator = creditScoreCalculator;
        }
        public CreditScore GetByCustomerId(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            return _creditScoreRepository.GetByCustomerId(customerId);
        }
        public int CalculateCreditScore(CreditScore creditScore)
        {
            if (creditScore == null)
                throw new ArgumentNullException(nameof(creditScore));

            return _creditScoreCalculator.Calculate(
                creditScore.PaymentHistoryScore,
                creditScore.CreditUtilizationScore,
                creditScore.CreditHistoryLengthScore,
                creditScore.IncomeStabilityScore);
        }

        public int Add(CreditScore creditScore)
        {
            ValidateCreditScore(creditScore);

            creditScore.CreditScoreValue = CalculateCreditScore(creditScore);

            return _creditScoreRepository.Add(creditScore);
        }

       public bool Update(CreditScore creditScore)
        {
            if (creditScore == null)
                throw new ArgumentNullException(nameof(creditScore));

            if (creditScore.CreditScoreId <= 0)
                throw new ArgumentException("Invalid credit score ID.");

            ValidateCreditScore(creditScore);

            creditScore.CreditScoreValue = CalculateCreditScore(creditScore);

            return _creditScoreRepository.Update(creditScore);
        }

        private void ValidateCreditScore(CreditScore creditScore)
        {
            if (creditScore == null)
                throw new ArgumentNullException(nameof(creditScore));

            if (creditScore.CustomerId <= 0)
                throw new ArgumentException("Please select a valid customer.");

            if (creditScore.CreditScoreValue < 0 || creditScore.CreditScoreValue > 100)
                throw new ArgumentException("Credit score must be between 0 and 100.");

            if (creditScore.PaymentHistoryScore < 0 ||
                creditScore.PaymentHistoryScore > 100 ||
                creditScore.CreditUtilizationScore < 0 ||
                creditScore.CreditUtilizationScore > 100 ||
                creditScore.CreditHistoryLengthScore < 0 ||
                creditScore.CreditHistoryLengthScore > 100 ||
                creditScore.IncomeStabilityScore < 0 ||
                creditScore.IncomeStabilityScore > 100)
            {
                throw new ArgumentException(
                    "Individual scores must be between 0 and 100.");
            }

            if (string.IsNullOrWhiteSpace(creditScore.Remarks) == false &&
                creditScore.Remarks.Length > 255)
            {
                throw new ArgumentException("Remarks cannot exceed 255 characters.");
            }
        }
    }
}