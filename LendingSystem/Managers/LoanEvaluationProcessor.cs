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
        private readonly CustomerManager _customerManager;
        private readonly LoanProductManager _loanProductManager;
        private readonly LoanFinancialCalculator _loanFinancialCalculator;
        private readonly RepaymentCapacityCalculator _repaymentCapacityCalculator;

        public LoanEvaluationProcessor(
            LoanApplicationManager loanApplicationManager,
            CreditScoreManager creditScoreManager,
            LoanManager loanManager,
            LoanEvaluator loanEvaluator,
            LoanEvaluationManager loanEvaluationManager,
            CustomerManager customerManager,
            LoanProductManager loanProductManager,
            LoanFinancialCalculator loanFinancialCalculator,
            RepaymentCapacityCalculator repaymentCapacityCalculator)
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

            _customerManager = customerManager
                ?? throw new ArgumentNullException(nameof(customerManager));

            _loanProductManager = loanProductManager
                ?? throw new ArgumentNullException(nameof(loanProductManager));

            _loanFinancialCalculator = loanFinancialCalculator
                ?? throw new ArgumentNullException(nameof(loanFinancialCalculator));

            _repaymentCapacityCalculator = repaymentCapacityCalculator
                ?? throw new ArgumentNullException(nameof(repaymentCapacityCalculator));
        }

        internal static decimal? ResolveMonthlyIncome(LoanApplication application, Customer borrower)
        {
            if (application == null || borrower == null)
                return null;

            if (application.DeclaredMonthlyIncome.HasValue)
                return application.DeclaredMonthlyIncome;

            return borrower.MonthlyIncome > 0m
                ? borrower.MonthlyIncome
                : application.PortalProfileIncome;
        }

        internal static bool IsValidPortalIncome(decimal? income) =>
            income >= CustomerManager.MinimumPositiveMonthlyIncome &&
            income <= CustomerManager.MaximumMonthlyIncome;

        public LoanEvaluation EvaluateApplication(
            int applicationId,
            int? evaluatedBy,
            decimal monthlyExpenses)
        {
            if (applicationId <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (monthlyExpenses < 0m || decimal.Round(monthlyExpenses, 2) != monthlyExpenses)
                throw new ArgumentException(
                    "Monthly expenses must be a non-negative amount with no more than two decimal places.",
                    nameof(monthlyExpenses));

            LoanApplication application =
                _loanApplicationManager.GetById(applicationId);

            if (application == null)
                throw new ArgumentException("Loan application not found.");

            int customerId = application.CustomerId;

            Customer borrower = _customerManager.GetCustomerById(customerId);
            if (borrower == null)
                throw new InvalidOperationException("The application customer could not be found.");

            decimal? income = ResolveMonthlyIncome(application, borrower);
            if ((application.DeclaredMonthlyIncome.HasValue ||
                !(borrower.MonthlyIncome > 0m)) && !IsValidPortalIncome(income))
                throw new InvalidOperationException(
                    "Monthly income must be between ₱1,000 and ₱10,000,000. Verify the borrower's customer profile or online declaration before evaluating repayment capacity.");

            if (evaluatedBy.HasValue && evaluatedBy.Value <= 0)
                throw new ArgumentException("Invalid evaluator ID.");

            decimal existingMonthlyObligations =
                _loanManager.GetMonthlyObligations(customerId);

            LoanProductTerm term =
                _loanProductManager.GetTermById(application.LoanProductTermId);

            if (term == null || term.TermMonths <= 0 || term.TermMonths != application.TermMonths)
                throw new InvalidOperationException(
                    "The application's selected loan term is unavailable or invalid.");

            LoanProduct product = _loanProductManager.GetById(term.LoanProductId);
            if (product == null)
                throw new InvalidOperationException(
                    "The application's loan product is unavailable.");

            LoanFinancialCalculator.CalculationResult paymentCalculation =
                _loanFinancialCalculator.Calculate(
                    application.RequestedAmount,
                    product.InterestRate,
                    product.InterestMethod,
                    product.InterestType,
                    term.TermMonths,
                    product.ServiceCharge);

            RepaymentCapacityResult capacity = _repaymentCapacityCalculator.Calculate(
                income.Value,
                monthlyExpenses,
                existingMonthlyObligations,
                paymentCalculation.MonthlyAmortization);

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
                EvaluationRemarks = "Automated screening uses credit score and loan history. Repayment capacity figures are saved for officer review; no automatic capacity threshold is applied.",
                EvaluatedAt = DateTime.Now,
                EvaluatedBy = evaluatedBy,
                MonthlyIncome = income.Value,
                MonthlyExpenses = monthlyExpenses,
                ExistingMonthlyObligations = existingMonthlyObligations,
                ProposedMonthlyPayment = paymentCalculation.MonthlyAmortization,
                RemainingMonthlyIncome = capacity.RemainingMonthlyIncome,
                DebtToIncomeRatio = capacity.DebtToIncomeRatio
            };

            evaluation.EvaluationId =
                _loanEvaluationManager.AddAndRecordEvaluation(evaluation);

            if (evaluation.EvaluationId == 0)
            {
                throw new InvalidOperationException(
                    "The application cannot be evaluated because its current status is not eligible.");
            }

            return evaluation;
        }
    }
}
