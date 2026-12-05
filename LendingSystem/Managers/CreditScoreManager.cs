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

        public int? CalculateCreditScore(CreditScore creditScore)
        {
            if (creditScore == null)
                throw new ArgumentNullException(nameof(creditScore));

            ValidateComponentScores(creditScore);

            if (!creditScore.PaymentHistoryScore.HasValue ||
                !creditScore.CreditUtilizationScore.HasValue ||
                !creditScore.CreditHistoryLengthScore.HasValue ||
                !creditScore.IncomeStabilityScore.HasValue)
            {
                return null;
            }

            return _creditScoreCalculator.Calculate(
                creditScore.PaymentHistoryScore,
                creditScore.CreditUtilizationScore,
                creditScore.CreditHistoryLengthScore,
                creditScore.IncomeStabilityScore);
        }

        public int Add(CreditScore creditScore)
        {
            ValidateCreditScore(creditScore);

            creditScore.CreditScoreValue =
                CalculateCreditScore(creditScore);

            return _creditScoreRepository.Add(creditScore);
        }

        public bool Update(CreditScore creditScore)
        {
            ValidateCreditScore(creditScore);

            if (creditScore.CreditScoreId <= 0)
                throw new ArgumentException("Invalid credit score ID.");

            creditScore.CreditScoreValue =
                CalculateCreditScore(creditScore);

            return _creditScoreRepository.Update(creditScore);
        }

        private void ValidateCreditScore(CreditScore creditScore)
        {
            if (creditScore == null)
                throw new ArgumentNullException(nameof(creditScore));

            if (creditScore.CustomerId <= 0)
                throw new ArgumentException("Please select a valid customer.");

            ValidateComponentScores(creditScore);

            if (!string.IsNullOrWhiteSpace(creditScore.Remarks) &&
                creditScore.Remarks.Length > 255)
            {
                throw new ArgumentException(
                    "Remarks cannot exceed 255 characters.");
            }
        }

        private void ValidateComponentScores(CreditScore creditScore)
        {
            ValidateScore(creditScore.PaymentHistoryScore, "Payment History");
            ValidateScore(creditScore.CreditUtilizationScore, "Credit Utilization");
            ValidateScore(creditScore.CreditHistoryLengthScore, "Credit History Length");
            ValidateScore(creditScore.IncomeStabilityScore, "Income Stability");
        }

        private void ValidateScore(int? score, string componentName)
        {
            if (score.HasValue && (score.Value < 0 || score.Value > 100))
            {
                throw new ArgumentException(
                    componentName + " score must be between 0 and 100.");
            }
        }
    }
}