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

            if (evaluation.CreditScore < 0)
                throw new ArgumentException("Credit score cannot be negative.");

            if (evaluation.ExistingLoanCount < 0)
                throw new ArgumentException("Existing loan count cannot be negative.");

            if (string.IsNullOrWhiteSpace(evaluation.EvaluationResult))
                throw new ArgumentException("Please enter an evaluation result.");

            if (evaluation.EvaluationResult.Length > 255)
                throw new ArgumentException("Evaluation result cannot exceed 255 characters.");

            if (!string.IsNullOrWhiteSpace(evaluation.EvaluationRemarks) &&
                evaluation.EvaluationRemarks.Length > 255)
            {
                throw new ArgumentException("Evaluation remarks cannot exceed 255 characters.");
            }

            if (evaluation.EvaluatedBy <= 0)
                throw new ArgumentException("Invalid evaluator ID.");
        }
    }
}