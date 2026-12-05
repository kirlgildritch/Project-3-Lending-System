using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Models;
using LendingSystem.Exceptions;
namespace LendingSystem.Calculators
{
    public class CreditUtilizationCalculator
    {
        public decimal CalculateUtilization(
            List<CustomerCreditHistory> creditHistory)
        {
            if (creditHistory == null)
                throw new ArgumentNullException(nameof(creditHistory));

            var revolvingAccounts = creditHistory
                .Where(x =>
                    x.AccountStatus == "Open" &&
                    (x.CreditType == "Credit Card" ||
                     x.CreditType == "Credit Line"))
                .ToList();

            if (!revolvingAccounts.Any())
                throw new NotAssessedException(
    "Credit utilization cannot be assessed because no open revolving accounts were found.");

            if (revolvingAccounts.Any(x =>
                !x.CreditLimit.HasValue || x.CreditLimit.Value <= 0))
            {
                throw new NotAssessedException(
    "Credit utilization cannot be assessed because an open revolving account has no valid credit limit.");
            }

            decimal totalOutstandingBalance =
                revolvingAccounts.Sum(x => x.OutstandingBalance);

            decimal totalCreditLimit =
                revolvingAccounts.Sum(x => x.CreditLimit.Value);

            return (totalOutstandingBalance / totalCreditLimit) * 100m;
        }

        public int CalculateScore(decimal utilizationPercentage)
        {
            if (utilizationPercentage < 0)
                throw new ArgumentException(
                    "Utilization percentage cannot be negative.");

            if (utilizationPercentage <= 10) return 100;
            if (utilizationPercentage <= 20) return 90;
            if (utilizationPercentage <= 30) return 80;
            if (utilizationPercentage <= 40) return 70;
            if (utilizationPercentage <= 50) return 60;
            if (utilizationPercentage <= 60) return 50;
            if (utilizationPercentage <= 70) return 40;
            if (utilizationPercentage <= 80) return 30;
            if (utilizationPercentage <= 90) return 20;
            if (utilizationPercentage <= 100) return 10;

            return 0;
        }
    }
}