using System;

namespace LendingSystem.Calculators
{
    public class LoanEvaluator
    {
        public string Evaluate(
            int? creditScore,
            int existingLoanCount,
            bool hasOverdueLoan,
            bool hasDefaultedLoan)
        {
            if (existingLoanCount < 0)
                throw new ArgumentException("Existing loan count cannot be negative.");

            if (!creditScore.HasValue)
                return "Requires Further Assessment";

            if (creditScore.Value < 0 || creditScore.Value > 100)
                throw new ArgumentException("Credit score must be between 0 and 100.");

            if (hasOverdueLoan || hasDefaultedLoan)
                return "Requires Further Review";

            if (creditScore.Value < 40)
                return "Rejected";

            if (creditScore.Value < 60)
                return "Conditional Approval";

            return "Eligible for Approval";
        }
    }
}