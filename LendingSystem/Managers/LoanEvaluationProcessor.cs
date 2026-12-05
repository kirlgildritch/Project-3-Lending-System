using System;
using LendingSystem.Calculators;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class LoanEvaluationProcessor
    {
        private readonly CreditScoreManager _creditScoreManager;
        private readonly LoanManager _loanManager;
        private readonly LoanEvaluator _loanEvaluator;
        private readonly LoanEvaluationManager _loanEvaluationManager;
        private readonly LoanApplicationManager _loanApplicationManager;
        public LoanEvaluationProcessor(
            LoanApplicationManager loanApplicationManager,
            CreditScoreManager creditScoreManager,
            LoanManager loanManager,
            LoanEvaluator loanEvaluator,
            LoanEvaluationManager loanEvaluationManager)
        {
            _loanApplicationManager = loanApplicationManager
                ?? throw new ArgumentNullException(nameof(loanApplicationManager));

            _creditScoreManager = creditScoreManager
                ?? throw new ArgumentNullException(nameof(creditScoreManager));

            _loanManager = loanManager
                ?? throw new ArgumentNullException(nameof(loanManager));

            _loanEvaluator = loanEvaluator
                ?? throw new ArgumentNullException(nameof(loanEvaluator));

            _loanEvaluationManager = loanEvaluationManager
                ?? throw new ArgumentNullException(nameof(loanEvaluationManager));
        }

        public LoanEvaluation EvaluateApplication(
            int applicationId,
            int? evaluatedBy)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            LoanApplication application =
                _loanApplicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            int customerId = application.CustomerId;

            if (evaluatedBy.HasValue && evaluatedBy.Value <= 0)
                throw new ArgumentException("Invalid evaluator ID.");

            CreditScore creditScore =
                _creditScoreManager.GetByCustomerId(customerId);

            int existingLoanCount =
                _loanManager.GetExistingLoanCount(customerId);

            bool hasOverdueLoan =
                _loanManager.HasLoanWithStatus(customerId, "Overdue");

            bool hasDefaultedLoan =
                _loanManager.HasLoanWithStatus(customerId, "Defaulted");

            string evaluationResult = _loanEvaluator.Evaluate(
                creditScore?.CreditScoreValue,
                existingLoanCount,
                hasOverdueLoan,
                hasDefaultedLoan);

            LoanEvaluation evaluation = new LoanEvaluation
            {
                ApplicationId = applicationId,
                CreditScore = creditScore?.CreditScoreValue,
                ExistingLoanCount = existingLoanCount,
                EvaluationResult = evaluationResult,
                EvaluationRemarks = "Automated evaluation based on credit score and existing loan records.",
                EvaluatedAt = DateTime.Now,
                EvaluatedBy = evaluatedBy
            };

                            
                evaluation.EvaluationId = _loanEvaluationManager.Add(evaluation);

                bool statusUpdated = _loanApplicationManager.RecordEvaluation(
                    applicationId,
                    evaluatedBy);

                if (!statusUpdated)
                {
                    throw new InvalidOperationException(
                        "The application status could not be updated for evaluation.");
                }

                return evaluation;

        }
    }
}