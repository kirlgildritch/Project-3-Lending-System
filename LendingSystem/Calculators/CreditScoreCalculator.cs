namespace LendingSystem.Calculators
{
    public class CreditScoreCalculator
    {
        public int Calculate(
            int paymentHistoryScore,
            int creditUtilizationScore,
            int creditHistoryLengthScore,
            int incomeStabilityScore)
        {
            if (paymentHistoryScore < 0 || paymentHistoryScore > 100 ||
                creditUtilizationScore < 0 || creditUtilizationScore > 100 ||
                creditHistoryLengthScore < 0 || creditHistoryLengthScore > 100 ||
                incomeStabilityScore < 0 || incomeStabilityScore > 100)
            {
                throw new System.ArgumentException(
                    "All component scores must be between 0 and 100.");
            }
            decimal totalScore =
                (paymentHistoryScore * 0.35m) +
                (creditUtilizationScore * 0.30m) +
                (creditHistoryLengthScore * 0.15m) +
                (incomeStabilityScore * 0.20m);

            return (int)System.Math.Round(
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