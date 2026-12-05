using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Models;
using LendingSystem.Exceptions;

namespace LendingSystem.Calculators
{
    public class PaymentHistoryCalculator
    {
        public int CalculateScore(
            List<PaymentSchedule> schedules,
            DateTime assessmentDate)
        {
            if (schedules == null)
                throw new ArgumentNullException(nameof(schedules));

            DateTime endDate = assessmentDate.Date;
            DateTime startDate = endDate.AddMonths(-12);

            var eligibleSchedules = schedules
                .Where(x =>
                    x.DueDate.Date >= startDate &&
                    x.DueDate.Date <= endDate)
                .ToList();

            if (!eligibleSchedules.Any())
                tthrow new NotAssessedException(
    "Payment history cannot be assessed because no eligible installments were found within the last 12 months.");

            int latePayments = 0;

            foreach (PaymentSchedule schedule in eligibleSchedules)
            {
                if (schedule.TotalDue <= 0 ||
                    schedule.AmountPaid < 0 ||
                    schedule.AmountPaid > schedule.TotalDue)
                {
                    throw new InvalidOperationException(
                        "A payment schedule contains invalid payment amounts.");
                }

                bool fullyPaid = schedule.AmountPaid == schedule.TotalDue;

                if (fullyPaid)
                {
                    if (!schedule.PaidDate.HasValue)
                        throw new InvalidOperationException(
                            "A fully paid installment is missing its paid date.");

                    if (schedule.PaidDate.Value.Date > schedule.DueDate.Date)
                        latePayments++;
                }
                else
                {
                      // Partially paid or unpaid installments
                        // are late only after their due date.
                        if (assessmentDate.Date > schedule.DueDate.Date)
                        {
                            latePayments++;
                        }
                }
            }

            decimal latePaymentRate =
                (decimal)latePayments / eligibleSchedules.Count * 100m;

            if (latePaymentRate == 0) return 100;
            if (latePaymentRate <= 5) return 90;
            if (latePaymentRate <= 10) return 80;
            if (latePaymentRate <= 20) return 70;
            if (latePaymentRate <= 30) return 60;
            if (latePaymentRate <= 40) return 50;
            if (latePaymentRate <= 50) return 40;

            return 30;
        }
    }
}