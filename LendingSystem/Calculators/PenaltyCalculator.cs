using System;
using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Calculators
{
    public class PenaltyCalculator
    {
        public IReadOnlyList<PenaltyAssessment> Calculate(
            Loan loan,
            PaymentSchedule schedule,
            IReadOnlyList<PenaltyAllocationHistoryItem> historicalAllocations,
            DateTime assessmentThroughDate)
        {
            ValidateInputs(loan, schedule, historicalAllocations);

            List<PenaltyAssessment> assessments = new List<PenaltyAssessment>();
            if (assessmentThroughDate == DateTime.MinValue)
                throw new ArgumentOutOfRangeException(nameof(assessmentThroughDate));

            DateTime firstAssessmentDate;
            try
            {
                firstAssessmentDate = schedule.DueDate.Date
                    .AddDays(loan.GracePeriodDays.Value)
                    .AddDays(1);
            }
            catch (ArgumentOutOfRangeException)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(schedule), "The first penalty assessment date is outside the supported date range.");
            }

            DateTime throughDate = assessmentThroughDate.Date;
            if (firstAssessmentDate > throughDate)
                return assessments.AsReadOnly();

            for (int monthOffset = 0; ; monthOffset++)
            {
                DateTime assessmentDate;
                try
                {
                    // AddMonths from the original anchor provides calendar-month clamping
                    // without drifting the anchor after a short month.
                    assessmentDate = firstAssessmentDate.AddMonths(monthOffset);
                }
                catch (ArgumentOutOfRangeException)
                {
                    break;
                }

                if (assessmentDate > throughDate)
                    break;

                decimal amountPaidBeforeAssessment = 0m;
                foreach (PenaltyAllocationHistoryItem allocation in historicalAllocations)
                {
                    if (allocation.PaymentDate.Date < assessmentDate)
                        amountPaidBeforeAssessment += allocation.AllocationAmount;
                }

                decimal remainingBalance = schedule.TotalDue - amountPaidBeforeAssessment;
                if (remainingBalance < 0m)
                {
                    throw new InvalidOperationException(
                        "Historical payments make the schedule balance negative on " +
                        assessmentDate.ToString("yyyy-MM-dd") + ".");
                }

                if (remainingBalance == 0m)
                    continue;

                decimal penaltyAmount = decimal.Round(
                    remainingBalance * loan.PenaltyRate.Value / 100m,
                    2,
                    MidpointRounding.AwayFromZero);

                if (penaltyAmount < 0m)
                {
                    throw new InvalidOperationException(
                        "Penalty calculations cannot produce a negative amount.");
                }

                if (penaltyAmount == 0m)
                    continue;

                assessments.Add(new PenaltyAssessment(
                    loan.LoanId,
                    schedule.ScheduleId,
                    assessmentDate,
                    remainingBalance,
                    penaltyAmount));

                if (monthOffset == int.MaxValue)
                    break;
            }

            return assessments.AsReadOnly();
        }

        private static void ValidateInputs(
            Loan loan,
            PaymentSchedule schedule,
            IReadOnlyList<PenaltyAllocationHistoryItem> historicalAllocations)
        {
            if (loan == null)
                throw new ArgumentNullException(nameof(loan));
            if (schedule == null)
                throw new ArgumentNullException(nameof(schedule));
            if (historicalAllocations == null)
                throw new ArgumentNullException(nameof(historicalAllocations));

            if (loan.LoanId <= 0)
                throw new ArgumentOutOfRangeException(nameof(loan), "Loan ID must be positive.");
            if (schedule.ScheduleId <= 0 || schedule.LoanId <= 0)
                throw new ArgumentOutOfRangeException(nameof(schedule), "Schedule and loan IDs must be positive.");
            if (schedule.LoanId != loan.LoanId)
                throw new InvalidOperationException("The payment schedule does not belong to the supplied loan.");
            if (!IsPenaltyEligible(loan.LoanStatus))
            {
                throw new InvalidOperationException(
                    "Only Active or Overdue loans can be assessed for penalties.");
            }
            if (!loan.PenaltyRate.HasValue || loan.PenaltyRate.Value < 0m)
                throw new InvalidOperationException("The loan must have a nonnegative penalty rate.");
            if (!loan.GracePeriodDays.HasValue || loan.GracePeriodDays.Value < 0)
                throw new InvalidOperationException("The loan must have a nonnegative grace period.");
            if (schedule.DueDate == DateTime.MinValue)
                throw new InvalidOperationException("The payment schedule must have a valid due date.");

            if (schedule.PrincipalDue < 0m || schedule.InterestDue < 0m ||
                schedule.ServiceChargeDue < 0m || schedule.TotalDue < 0m ||
                schedule.AmountPaid < 0m || schedule.AmountPaid > schedule.TotalDue)
            {
                throw new InvalidOperationException("The payment schedule contains invalid monetary values.");
            }

            decimal componentTotal = schedule.PrincipalDue +
                                    schedule.InterestDue +
                                    schedule.ServiceChargeDue;
            if (schedule.TotalDue != componentTotal)
            {
                throw new InvalidOperationException(
                    "Schedule TotalDue must equal principal, interest, and service charge due.");
            }

            bool validPaymentStatus;
            switch (schedule.PaymentStatus)
            {
                case "Pending":
                    validPaymentStatus = schedule.AmountPaid == 0m;
                    break;
                case "Partially Paid":
                    validPaymentStatus = schedule.AmountPaid > 0m &&
                                         schedule.AmountPaid < schedule.TotalDue;
                    break;
                case "Paid":
                    validPaymentStatus = schedule.AmountPaid == schedule.TotalDue;
                    break;
                case "Overdue":
                    validPaymentStatus = schedule.AmountPaid < schedule.TotalDue;
                    break;
                default:
                    throw new InvalidOperationException(
                        "The payment schedule has an unsupported PaymentStatus.");
            }

            if (!validPaymentStatus)
            {
                throw new InvalidOperationException(
                    "The payment schedule's PaymentStatus is inconsistent with AmountPaid.");
            }

            decimal allocationTotal = 0m;
            decimal allocatedServiceCharge = 0m;
            decimal allocatedInterest = 0m;
            decimal allocatedPrincipal = 0m;
            foreach (PenaltyAllocationHistoryItem allocation in historicalAllocations)
            {
                if (allocation == null)
                    throw new InvalidOperationException("Historical allocation data contains a null record.");
                if (allocation.PaymentId <= 0 || allocation.LoanId <= 0 ||
                    allocation.PaymentLoanId <= 0 || allocation.ScheduleId <= 0)
                    throw new InvalidOperationException("Historical allocation IDs must be positive.");
                if (allocation.PaymentLoanId != allocation.LoanId)
                {
                    throw new InvalidOperationException(
                        "Historical allocation validation failed: payment and schedule loan IDs do not match.");
                }
                if (allocation.PaymentLoanId != loan.LoanId || allocation.LoanId != loan.LoanId)
                {
                    throw new InvalidOperationException(
                        "Historical allocation validation failed: allocation loan ID does not match the supplied loan.");
                }
                if (allocation.LoanId != loan.LoanId || allocation.ScheduleId != schedule.ScheduleId)
                {
                    throw new InvalidOperationException(
                        "A historical allocation does not belong to the supplied loan and schedule.");
                }
                if (allocation.PaymentDate == DateTime.MinValue)
                    throw new InvalidOperationException("A historical allocation must have a valid payment date.");
                if (allocation.ServiceChargePaid < 0m || allocation.InterestPaid < 0m ||
                    allocation.PrincipalPaid < 0m || allocation.AllocationAmount <= 0m)
                {
                    throw new InvalidOperationException("Historical allocation amounts must be nonnegative and nonzero in total.");
                }

                decimal components = allocation.ServiceChargePaid +
                                     allocation.InterestPaid +
                                     allocation.PrincipalPaid;
                if (components != allocation.AllocationAmount)
                {
                    throw new InvalidOperationException(
                        "Each historical allocation amount must equal its service charge, interest, and principal components.");
                }

                allocationTotal += allocation.AllocationAmount;
                allocatedServiceCharge += allocation.ServiceChargePaid;
                allocatedInterest += allocation.InterestPaid;
                allocatedPrincipal += allocation.PrincipalPaid;
            }

            if (allocatedServiceCharge > schedule.ServiceChargeDue ||
                allocatedInterest > schedule.InterestDue ||
                allocatedPrincipal > schedule.PrincipalDue)
            {
                throw new InvalidOperationException(
                    "Historical allocation components exceed the amounts due for this schedule.");
            }

            if (allocationTotal != schedule.AmountPaid)
            {
                throw new InvalidOperationException(
                    "Historical allocation totals do not match the schedule's recorded AmountPaid.");
            }
        }

        private static bool IsPenaltyEligible(string loanStatus)
        {
            return string.Equals(loanStatus, "Active", StringComparison.Ordinal) ||
                   string.Equals(loanStatus, "Overdue", StringComparison.Ordinal);
        }
    }
}
