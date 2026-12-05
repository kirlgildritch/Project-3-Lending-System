using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Models;
using LendingSystem.Exceptions;

namespace LendingSystem.Calculators
{
    public class CreditHistoryLengthCalculator
    {
        public int CalculateScore(
            List<CustomerCreditHistory> creditHistory,
            DateTime assessmentDate)
        {
            if (creditHistory == null)
                throw new ArgumentNullException(nameof(creditHistory));

            DateTime? earliestStartDate = creditHistory
                .Where(x => x.StartDate.HasValue)
                .Select(x => x.StartDate.Value)
                .DefaultIfEmpty()
                .Min();

            if (!earliestStartDate.HasValue ||
                earliestStartDate.Value == DateTime.MinValue)
            {
                throw new NotAssessedException(
    "Credit history length cannot be assessed because no valid start date was found.");
            }

            if (earliestStartDate.Value.Date > assessmentDate.Date)
            {
                throw new InvalidOperationException(
                    "Credit history start date cannot be later than the assessment date.");
            }

            int months = ((assessmentDate.Year - earliestStartDate.Value.Year) * 12)
                         + assessmentDate.Month - earliestStartDate.Value.Month;

            if (assessmentDate.Day < earliestStartDate.Value.Day)
                months--;

            if (months >= 96) return 100;
            if (months >= 72) return 90;
            if (months >= 48) return 80;
            if (months >= 36) return 70;
            if (months >= 24) return 60;
            if (months >= 12) return 50;
            if (months >= 6) return 40;
            if (months >= 3) return 30;

            return 20;
        }
    }
}