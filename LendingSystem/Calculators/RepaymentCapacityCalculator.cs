using System;

namespace LendingSystem.Calculators
{
    public class RepaymentCapacityCalculator
    {
        public RepaymentCapacityResult Calculate(
            decimal monthlyIncome,
            decimal monthlyExpenses,
            decimal existingMonthlyObligations,
            decimal proposedMonthlyPayment)
        {
            if (monthlyIncome <= 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(monthlyIncome),
                    "Monthly income must be greater than zero to assess repayment capacity.");

            if (monthlyExpenses < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(monthlyExpenses),
                    "Monthly expenses cannot be negative.");

            if (existingMonthlyObligations < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(existingMonthlyObligations),
                    "Existing monthly obligations cannot be negative.");

            if (proposedMonthlyPayment < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(proposedMonthlyPayment),
                    "The proposed monthly payment cannot be negative.");

            decimal remainingIncome = decimal.Round(
                monthlyIncome - monthlyExpenses - existingMonthlyObligations - proposedMonthlyPayment,
                2,
                MidpointRounding.AwayFromZero);

            decimal debtToIncomeRatio = decimal.Round(
                ((existingMonthlyObligations + proposedMonthlyPayment) / monthlyIncome) * 100m,
                2,
                MidpointRounding.AwayFromZero);

            return new RepaymentCapacityResult(
                remainingIncome,
                debtToIncomeRatio);
        }
    }

    public sealed class RepaymentCapacityResult
    {
        public decimal RemainingMonthlyIncome { get; }

        public decimal DebtToIncomeRatio { get; }

        public RepaymentCapacityResult(
            decimal remainingMonthlyIncome,
            decimal debtToIncomeRatio)
        {
            RemainingMonthlyIncome = remainingMonthlyIncome;
            DebtToIncomeRatio = debtToIncomeRatio;
        }
    }
}
