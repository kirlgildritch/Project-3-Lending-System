using System;
using System.Collections.Generic;
using LendingSystem.Calculators;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class PenaltyManager
    {
        private readonly PenaltyCalculator _penaltyCalculator;

        public PenaltyManager()
            : this(new PenaltyCalculator())
        {
        }

        public PenaltyManager(PenaltyCalculator penaltyCalculator)
        {
            _penaltyCalculator = penaltyCalculator
                ?? throw new ArgumentNullException(nameof(penaltyCalculator));
        }

        public IReadOnlyList<PenaltyAssessment> GetNewAssessments(
            Loan loan,
            PaymentSchedule schedule,
            IReadOnlyList<PenaltyAllocationHistoryItem> historicalAllocations,
            IReadOnlyList<Penalty> existingPenalties,
            DateTime assessmentThroughDate)
        {
            if (loan == null)
                throw new ArgumentNullException(nameof(loan));
            if (schedule == null)
                throw new ArgumentNullException(nameof(schedule));
            if (historicalAllocations == null)
                throw new ArgumentNullException(nameof(historicalAllocations));
            if (existingPenalties == null)
                throw new ArgumentNullException(nameof(existingPenalties));
            if (assessmentThroughDate == DateTime.MinValue)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(assessmentThroughDate), "Assessment-through date must be valid.");
            }

            if (loan.LoanId <= 0)
                throw new ArgumentOutOfRangeException(nameof(loan), "Loan ID must be positive.");
            if (schedule.ScheduleId <= 0 || schedule.LoanId != loan.LoanId)
            {
                throw new InvalidOperationException(
                    "The payment schedule must have a positive ID and belong to the supplied loan.");
            }
            if (!IsPenaltyEligible(loan.LoanStatus))
                throw new InvalidOperationException(
                    "Only Active or Overdue loans are eligible for penalty assessments.");
            if (!loan.PenaltyRate.HasValue || loan.PenaltyRate.Value < 0m)
                throw new InvalidOperationException("The loan must have a nonnegative penalty rate.");
            if (!loan.GracePeriodDays.HasValue || loan.GracePeriodDays.Value < 0)
                throw new InvalidOperationException("The loan must have a nonnegative grace period.");

            IReadOnlyList<PenaltyAssessment> calculatedAssessments =
                _penaltyCalculator.Calculate(
                    loan,
                    schedule,
                    historicalAllocations,
                    assessmentThroughDate);

            if (calculatedAssessments == null)
            {
                throw new InvalidOperationException(
                    "The penalty calculator returned no assessment result.");
            }

            HashSet<DateTime> existingDates = new HashSet<DateTime>();
            foreach (Penalty penalty in existingPenalties)
            {
                if (penalty == null)
                    throw new InvalidOperationException("Existing penalty data contains a null record.");

                if (penalty.ScheduleId == schedule.ScheduleId)
                    existingDates.Add(penalty.PenaltyDate.Date);
            }

            List<PenaltyAssessment> newAssessments =
                new List<PenaltyAssessment>(calculatedAssessments.Count);
            foreach (PenaltyAssessment assessment in calculatedAssessments)
            {
                if (assessment == null)
                    throw new InvalidOperationException("The penalty calculator returned a null assessment.");

                if (assessment.ScheduleId == schedule.ScheduleId &&
                    !existingDates.Contains(assessment.PenaltyDate.Date))
                {
                    newAssessments.Add(assessment);
                }
            }

            return newAssessments.AsReadOnly();
        }

        private static bool IsPenaltyEligible(string loanStatus)
        {
            return string.Equals(loanStatus, "Active", StringComparison.Ordinal) ||
                   string.Equals(loanStatus, "Overdue", StringComparison.Ordinal);
        }
    }
}
