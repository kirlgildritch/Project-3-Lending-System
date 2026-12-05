using System;

namespace LendingSystem.Calculators
{
    public class CreditScoreCalculator
    {
        public int Calculate(
            int? paymentHistoryScore,
            int? creditUtilizationScore,
            int? creditHistoryLengthScore,
            int? incomeStabilityScore)
        {
            if (!paymentHistoryScore.HasValue ||
                !creditUtilizationScore.HasValue ||
                !creditHistoryLengthScore.HasValue ||
                !incomeStabilityScore.HasValue)
            {
                throw new InvalidOperationException(
                    "Overall credit score cannot be calculated because one or more components have not been assessed.");
            }

            int[] scores =
            {
                paymentHistoryScore.Value,
                creditUtilizationScore.Value,
                creditHistoryLengthScore.Value,
                incomeStabilityScore.Value
            };

            foreach (int score in scores)
            {
                if (score < 0 || score > 100)
                {
                    throw new ArgumentException(
                        "All component scores must be between 0 and 100.");
                }
            }

            decimal totalScore =
                (paymentHistoryScore.Value * 0.35m) +
                (creditUtilizationScore.Value * 0.30m) +
                (creditHistoryLengthScore.Value * 0.15m) +
                (incomeStabilityScore.Value * 0.20m);

            return (int)Math.Round(
                totalScore,
                System.MidpointRounding.AwayFromZero);
        }
        public void TestCalculation()
        {
            int result = Calculate(80, 90, 70, 85);

            System.Diagnostics.Debug.WriteLine(
                "Calculated Credit Score: " + result);
        }

    }
}