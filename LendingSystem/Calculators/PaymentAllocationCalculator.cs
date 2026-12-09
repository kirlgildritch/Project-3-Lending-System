using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Models;

namespace LendingSystem.Calculators
{
    public class PaymentAllocationCalculator
    {
        public AllocationResult Calculate(
            decimal paymentAmount,
            DateTime paymentDate,
            IReadOnlyList<PaymentSchedule> schedules,
            IReadOnlyList<PaymentAllocation> existingAllocations)
        {
            ValidateInputs(
                paymentAmount,
                schedules,
                existingAllocations);

            decimal amountToAllocate = RoundCurrency(paymentAmount);
            if (amountToAllocate <= 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(paymentAmount),
                    "Payment amount must be at least 0.01 after currency rounding.");
            }

            List<PaymentSchedule> orderedSchedules = schedules
                .OrderBy(schedule => schedule.DueDate)
                .ThenBy(schedule => schedule.InstallmentNumber)
                .ThenBy(schedule => schedule.ScheduleId)
                .ToList();

            Dictionary<int, ScheduleAllocationTotals> allocationsBySchedule =
                BuildExistingAllocationTotals(orderedSchedules, existingAllocations);

            decimal totalOutstanding = ValidateSchedulesAndGetOutstanding(
                orderedSchedules,
                allocationsBySchedule);

            if (amountToAllocate > totalOutstanding)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(paymentAmount),
                    "Payment amount exceeds the total outstanding scheduled balance.");
            }

            List<PaymentAllocation> newAllocations =
                new List<PaymentAllocation>();
            List<ScheduleProgressResult> scheduleProgress =
                new List<ScheduleProgressResult>();
            decimal remainingPayment = amountToAllocate;
            decimal totalAllocated = 0m;

            foreach (PaymentSchedule schedule in orderedSchedules)
            {
                if (schedule.AmountPaid == schedule.TotalDue)
                    continue;

                ScheduleAllocationTotals previousAllocations =
                    allocationsBySchedule[schedule.ScheduleId];

                decimal remainingServiceCharge =
                    schedule.ServiceChargeDue - previousAllocations.ServiceChargePaid;
                decimal remainingInterest =
                    schedule.InterestDue - previousAllocations.InterestPaid;
                decimal remainingPrincipal =
                    schedule.PrincipalDue - previousAllocations.PrincipalPaid;

                decimal scheduleOutstanding =
                    schedule.TotalDue - schedule.AmountPaid;
                decimal scheduleAllocationAmount = Math.Min(
                    remainingPayment,
                    scheduleOutstanding);

                decimal allocationRemaining = scheduleAllocationAmount;
                decimal serviceChargePaid = Math.Min(
                    allocationRemaining,
                    remainingServiceCharge);
                allocationRemaining -= serviceChargePaid;

                decimal interestPaid = Math.Min(
                    allocationRemaining,
                    remainingInterest);
                allocationRemaining -= interestPaid;

                decimal principalPaid = Math.Min(
                    allocationRemaining,
                    remainingPrincipal);

                decimal allocationAmount = serviceChargePaid +
                                           interestPaid +
                                           principalPaid;

                if (allocationAmount != scheduleAllocationAmount)
                {
                    throw new InvalidOperationException(
                        "The installment's remaining component balances do not match its outstanding amount.");
                }

                if (allocationAmount <= 0m)
                    continue;

                newAllocations.Add(new PaymentAllocation
                {
                    ScheduleId = schedule.ScheduleId,
                    ServiceChargePaid = serviceChargePaid,
                    InterestPaid = interestPaid,
                    PrincipalPaid = principalPaid,
                    AllocationAmount = allocationAmount
                });

                decimal updatedAmountPaid = RoundCurrency(
                    schedule.AmountPaid + allocationAmount);
                bool fullyPaid = updatedAmountPaid == schedule.TotalDue;
                string updatedPaymentStatus;
                DateTime? updatedPaidDate;

                if (fullyPaid)
                {
                    updatedPaymentStatus = "Paid";
                    updatedPaidDate = paymentDate.Date;
                }
                else if (string.Equals(
                             schedule.PaymentStatus,
                             "Overdue",
                             StringComparison.Ordinal))
                {
                    updatedPaymentStatus = "Overdue";
                    updatedPaidDate = null;
                }
                else
                {
                    updatedPaymentStatus = "Partially Paid";
                    updatedPaidDate = null;
                }

                scheduleProgress.Add(new ScheduleProgressResult(
                    schedule.ScheduleId,
                    updatedAmountPaid,
                    updatedPaymentStatus,
                    updatedPaidDate));

                remainingPayment -= allocationAmount;
                totalAllocated += allocationAmount;

                if (remainingPayment == 0m)
                    break;
            }

            if (remainingPayment != 0m || totalAllocated != amountToAllocate)
            {
                throw new InvalidOperationException(
                    "The payment could not be fully allocated to the outstanding schedules.");
            }

            return new AllocationResult(
                totalAllocated,
                newAllocations,
                scheduleProgress);
        }

        private static void ValidateInputs(
            decimal paymentAmount,
            IReadOnlyList<PaymentSchedule> schedules,
            IReadOnlyList<PaymentAllocation> existingAllocations)
        {
            if (paymentAmount <= 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(paymentAmount), "Payment amount must be greater than zero.");

            if (schedules == null)
                throw new ArgumentNullException(nameof(schedules));

            if (schedules.Count == 0)
                throw new ArgumentException(
                    "At least one payment schedule is required.",
                    nameof(schedules));

            if (existingAllocations == null)
                throw new ArgumentNullException(nameof(existingAllocations));

            for (int index = 0; index < schedules.Count; index++)
            {
                if (schedules[index] == null)
                {
                    throw new ArgumentException(
                        "The schedule list cannot contain null entries.",
                        nameof(schedules));
                }
            }
        }

        private static Dictionary<int, ScheduleAllocationTotals> BuildExistingAllocationTotals(
            IReadOnlyList<PaymentSchedule> schedules,
            IReadOnlyList<PaymentAllocation> existingAllocations)
        {
            Dictionary<int, PaymentSchedule> schedulesById =
                new Dictionary<int, PaymentSchedule>();

            foreach (PaymentSchedule schedule in schedules)
            {
                if (schedule.ScheduleId <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(schedules), "Schedule IDs must be greater than zero.");
                }

                if (schedulesById.ContainsKey(schedule.ScheduleId))
                {
                    throw new ArgumentException(
                        "The schedule list cannot contain duplicate schedule IDs.",
                        nameof(schedules));
                }

                schedulesById.Add(schedule.ScheduleId, schedule);
            }

            Dictionary<int, ScheduleAllocationTotals> totalsBySchedule =
                new Dictionary<int, ScheduleAllocationTotals>();
            HashSet<Tuple<int, int>> allocationKeys =
                new HashSet<Tuple<int, int>>();

            foreach (PaymentAllocation allocation in existingAllocations)
            {
                if (allocation == null)
                {
                    throw new ArgumentException(
                        "The existing allocation list cannot contain null entries.",
                        nameof(existingAllocations));
                }

                if (allocation.PaymentId <= 0 || allocation.ScheduleId <= 0)
                {
                    throw new InvalidOperationException(
                        "Existing allocations must have valid payment and schedule IDs.");
                }

                if (!allocationKeys.Add(Tuple.Create(
                        allocation.PaymentId,
                        allocation.ScheduleId)))
                {
                    throw new InvalidOperationException(
                        "Existing allocations cannot contain duplicate payment and schedule pairs.");
                }

                if (allocation.ServiceChargePaid < 0m ||
                    allocation.InterestPaid < 0m ||
                    allocation.PrincipalPaid < 0m ||
                    allocation.AllocationAmount <= 0m)
                {
                    throw new InvalidOperationException(
                        "Existing allocations cannot contain negative components or a nonpositive allocation amount.");
                }

                decimal componentTotal = allocation.ServiceChargePaid +
                                         allocation.InterestPaid +
                                         allocation.PrincipalPaid;
                if (allocation.AllocationAmount != componentTotal)
                {
                    throw new InvalidOperationException(
                        "An existing allocation amount does not equal the sum of its components.");
                }

                if (!schedulesById.ContainsKey(allocation.ScheduleId))
                {
                    throw new InvalidOperationException(
                        "An existing allocation refers to a schedule outside the supplied schedule list.");
                }

                ScheduleAllocationTotals totals;
                if (!totalsBySchedule.TryGetValue(allocation.ScheduleId, out totals))
                {
                    totals = new ScheduleAllocationTotals();
                    totalsBySchedule.Add(allocation.ScheduleId, totals);
                }

                totals.ServiceChargePaid += allocation.ServiceChargePaid;
                totals.InterestPaid += allocation.InterestPaid;
                totals.PrincipalPaid += allocation.PrincipalPaid;
                totals.AllocationAmount += allocation.AllocationAmount;
            }

            foreach (int scheduleId in schedulesById.Keys)
            {
                if (!totalsBySchedule.ContainsKey(scheduleId))
                    totalsBySchedule.Add(scheduleId, new ScheduleAllocationTotals());
            }

            return totalsBySchedule;
        }

        private static decimal ValidateSchedulesAndGetOutstanding(
            IReadOnlyList<PaymentSchedule> schedules,
            IReadOnlyDictionary<int, ScheduleAllocationTotals> allocationsBySchedule)
        {
            decimal totalOutstanding = 0m;
            int? expectedLoanId = null;

            foreach (PaymentSchedule schedule in schedules)
            {
                if (schedule.LoanId <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(schedules), "Loan IDs must be greater than zero.");
                }

                if (!expectedLoanId.HasValue)
                {
                    expectedLoanId = schedule.LoanId;
                }
                else if (schedule.LoanId != expectedLoanId.Value)
                {
                    throw new InvalidOperationException(
                        "All payment schedules must belong to the same loan.");
                }

                if (schedule.PrincipalDue < 0m ||
                    schedule.InterestDue < 0m ||
                    schedule.ServiceChargeDue < 0m ||
                    schedule.TotalDue < 0m ||
                    schedule.AmountPaid < 0m ||
                    schedule.AmountPaid > schedule.TotalDue)
                {
                    throw new InvalidOperationException(
                        "A payment schedule contains invalid or negative amounts.");
                }

                decimal expectedTotalDue = schedule.PrincipalDue +
                                           schedule.InterestDue +
                                           schedule.ServiceChargeDue;
                if (schedule.TotalDue != expectedTotalDue)
                {
                    throw new InvalidOperationException(
                        "A payment schedule total does not equal its principal, interest, and service charge amounts.");
                }

                string paymentStatus = schedule.PaymentStatus;
                bool validPaymentStatus =
                    string.Equals(paymentStatus, "Pending", StringComparison.Ordinal) ||
                    string.Equals(paymentStatus, "Partially Paid", StringComparison.Ordinal) ||
                    string.Equals(paymentStatus, "Paid", StringComparison.Ordinal) ||
                    string.Equals(paymentStatus, "Overdue", StringComparison.Ordinal);

                if (!validPaymentStatus)
                {
                    throw new InvalidOperationException(
                        "A payment schedule contains an unsupported payment status.");
                }

                if (string.Equals(paymentStatus, "Pending", StringComparison.Ordinal) &&
                    schedule.AmountPaid != 0m)
                {
                    throw new InvalidOperationException(
                        "A Pending schedule must have AmountPaid equal to zero.");
                }

                if (string.Equals(paymentStatus, "Partially Paid", StringComparison.Ordinal) &&
                    (schedule.AmountPaid <= 0m || schedule.AmountPaid >= schedule.TotalDue))
                {
                    throw new InvalidOperationException(
                        "A Partially Paid schedule must have AmountPaid greater than zero and less than TotalDue.");
                }

                if (string.Equals(paymentStatus, "Overdue", StringComparison.Ordinal) &&
                    schedule.AmountPaid >= schedule.TotalDue)
                {
                    throw new InvalidOperationException(
                        "An Overdue schedule must have AmountPaid less than TotalDue.");
                }

                if (string.Equals(paymentStatus, "Paid", StringComparison.Ordinal) &&
                    schedule.AmountPaid != schedule.TotalDue)
                {
                    throw new InvalidOperationException(
                        "A Paid schedule must have AmountPaid equal to TotalDue.");
                }

                if (schedule.AmountPaid == schedule.TotalDue &&
                    !string.Equals(paymentStatus, "Paid", StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "A fully paid schedule must have PaymentStatus set to Paid.");
                }

                ScheduleAllocationTotals allocationTotals =
                    allocationsBySchedule[schedule.ScheduleId];

                if (allocationTotals.ServiceChargePaid > schedule.ServiceChargeDue ||
                    allocationTotals.InterestPaid > schedule.InterestDue ||
                    allocationTotals.PrincipalPaid > schedule.PrincipalDue)
                {
                    throw new InvalidOperationException(
                        "Existing allocations exceed an installment component due.");
                }

                if (allocationTotals.AllocationAmount != schedule.AmountPaid)
                {
                    throw new InvalidOperationException(
                        "Existing allocation totals do not match the schedule's AmountPaid value.");
                }

                decimal componentOutstanding =
                    schedule.ServiceChargeDue - allocationTotals.ServiceChargePaid +
                    schedule.InterestDue - allocationTotals.InterestPaid +
                    schedule.PrincipalDue - allocationTotals.PrincipalPaid;
                decimal scheduleOutstanding = schedule.TotalDue - schedule.AmountPaid;

                if (componentOutstanding != scheduleOutstanding)
                {
                    throw new InvalidOperationException(
                        "Remaining component balances do not match the schedule's outstanding amount.");
                }

                totalOutstanding += scheduleOutstanding;
            }

            return totalOutstanding;
        }

        private static decimal RoundCurrency(decimal amount)
        {
            return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        private sealed class ScheduleAllocationTotals
        {
            public decimal ServiceChargePaid { get; set; }
            public decimal InterestPaid { get; set; }
            public decimal PrincipalPaid { get; set; }
            public decimal AllocationAmount { get; set; }
        }

        public sealed class AllocationResult
        {
            public decimal TotalAllocatedAmount { get; private set; }
            public IReadOnlyList<PaymentAllocation> Allocations { get; private set; }
            public IReadOnlyList<ScheduleProgressResult> ScheduleProgress { get; private set; }

            internal AllocationResult(
                decimal totalAllocatedAmount,
                List<PaymentAllocation> allocations,
                List<ScheduleProgressResult> scheduleProgress)
            {
                TotalAllocatedAmount = totalAllocatedAmount;
                Allocations = allocations.AsReadOnly();
                ScheduleProgress = scheduleProgress.AsReadOnly();
            }
        }

        public sealed class ScheduleProgressResult
        {
            public int ScheduleId { get; private set; }
            public decimal AmountPaid { get; private set; }
            public string PaymentStatus { get; private set; }
            public DateTime? PaidDate { get; private set; }

            internal ScheduleProgressResult(
                int scheduleId,
                decimal amountPaid,
                string paymentStatus,
                DateTime? paidDate)
            {
                ScheduleId = scheduleId;
                AmountPaid = amountPaid;
                PaymentStatus = paymentStatus;
                PaidDate = paidDate;
            }
        }
    }
}
