using System;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class LoanEvaluationManager
    {
        private readonly ILoanEvaluationRepository _loanEvaluationRepository;

        public LoanEvaluationManager(
            ILoanEvaluationRepository loanEvaluationRepository)
        {
            _loanEvaluationRepository = loanEvaluationRepository;
        }

        public LoanEvaluation GetByApplicationId(int applicationId)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            return _loanEvaluationRepository.GetByApplicationId(applicationId);
        }

        public int Add(LoanEvaluation evaluation)
        {
            ValidateEvaluation(evaluation);

            return _loanEvaluationRepository.Add(evaluation);
        }

        public bool Update(LoanEvaluation evaluation)
        {
            if (evaluation == null)
                throw new ArgumentNullException(nameof(evaluation));

            if (evaluation.EvaluationId <= 0)
                throw new ArgumentException("Invalid evaluation ID.");

            ValidateEvaluation(evaluation);

            return _loanEvaluationRepository.Update(evaluation);
        }

        private void ValidateEvaluation(LoanEvaluation evaluation)
        {
            if (evaluation == null)
                throw new ArgumentNullException(nameof(evaluation));

            if (evaluation.ApplicationId <= 0)
                throw new ArgumentException("Please select a valid loan application.");

            if (evaluation.CreditScore.HasValue &&
                (evaluation.CreditScore.Value < 0 ||
                evaluation.CreditScore.Value > 100))
            {
                throw new ArgumentException(
                    "Credit score must be between 0 and 100.");
            }

            if (evaluation.ExistingLoanCount < 0)
                throw new ArgumentException("Existing loan count cannot be negative.");

            ValidateRepaymentCapacity(evaluation);

            if (string.IsNullOrWhiteSpace(evaluation.EvaluationResult))
                throw new ArgumentException("Please enter an evaluation result.");

          if (evaluation.EvaluationResult.Length > 60)
                throw new ArgumentException("Evaluation result cannot exceed 60 characters.");

            if (!string.IsNullOrWhiteSpace(evaluation.EvaluationRemarks) &&
                evaluation.EvaluationRemarks.Length > 1000)
            {
                throw new ArgumentException("Evaluation remarks cannot exceed 1000 characters.");
            }

           if (evaluation.EvaluatedBy.HasValue &&
                evaluation.EvaluatedBy.Value <= 0)
            {
                throw new ArgumentException("Invalid evaluator ID.");
            }
        }

        private static void ValidateRepaymentCapacity(LoanEvaluation evaluation)
        {
            bool hasAnyCapacityValue =
                evaluation.MonthlyIncome.HasValue ||
                evaluation.MonthlyExpenses.HasValue ||
                evaluation.ExistingMonthlyObligations.HasValue ||
                evaluation.ProposedMonthlyPayment.HasValue ||
                evaluation.RemainingMonthlyIncome.HasValue ||
                evaluation.DebtToIncomeRatio.HasValue;

            if (!hasAnyCapacityValue)
                return;

            if (!evaluation.MonthlyIncome.HasValue || evaluation.MonthlyIncome.Value <= 0m ||
                !evaluation.MonthlyExpenses.HasValue ||
                !evaluation.ExistingMonthlyObligations.HasValue ||
                !evaluation.ProposedMonthlyPayment.HasValue ||
                !evaluation.RemainingMonthlyIncome.HasValue ||
                !evaluation.DebtToIncomeRatio.HasValue)
            {
                throw new ArgumentException(
                    "Repayment capacity must include all calculated financial values.");
            }

            if (evaluation.MonthlyExpenses.Value < 0m ||
                evaluation.ExistingMonthlyObligations.Value < 0m ||
                evaluation.ProposedMonthlyPayment.Value < 0m ||
                evaluation.DebtToIncomeRatio.Value < 0m)
            {
                throw new ArgumentException(
                    "Repayment capacity amounts and ratio cannot be negative.");
            }

            decimal?[] monetaryValues =
            {
                evaluation.MonthlyIncome,
                evaluation.MonthlyExpenses,
                evaluation.ExistingMonthlyObligations,
                evaluation.ProposedMonthlyPayment,
                evaluation.RemainingMonthlyIncome,
                evaluation.DebtToIncomeRatio
            };

            foreach (decimal? value in monetaryValues)
            {
                if (value.HasValue && decimal.Round(value.Value, 2) != value.Value)
                {
                    throw new ArgumentException(
                        "Repayment capacity values cannot exceed two decimal places.");
                }
            }
        }

        public int AddAndRecordEvaluation(LoanEvaluation evaluation)
        {
            ValidateEvaluation(evaluation);

            return _loanEvaluationRepository.AddAndRecordEvaluation(evaluation);
        }

    }
}
