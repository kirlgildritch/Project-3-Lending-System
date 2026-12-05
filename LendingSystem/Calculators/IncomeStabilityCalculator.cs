using System;
using LendingSystem.Models;
using LendingSystem.Exceptions;
namespace LendingSystem.Calculators
{
    public class IncomeStabilityCalculator
    {
        public int CalculateScore(Customer customer, DateTime assessmentDate)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (!customer.EmploymentStartDate.HasValue)
                throw new NotAssessedException(
    "Income stability cannot be assessed because the employment start date is missing.");

            DateTime startDate = customer.EmploymentStartDate.Value;

            if (startDate.Date > assessmentDate.Date)
                throw new InvalidOperationException(
                    "Employment start date cannot be later than the assessment date.");

            int months =
                ((assessmentDate.Year - startDate.Year) * 12)
                + assessmentDate.Month - startDate.Month;

            if (assessmentDate.Day < startDate.Day)
                months--;

            if (months >= 60) return 100;
            if (months >= 48) return 90;
            if (months >= 36) return 80;
            if (months >= 24) return 70;
            if (months >= 12) return 60;
            if (months >= 6) return 50;
            if (months >= 3) return 40;

            return 30;
        }
    }
}