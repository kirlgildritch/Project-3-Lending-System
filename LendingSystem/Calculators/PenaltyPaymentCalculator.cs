using System;
using System.Collections.Generic;
using System.Linq;
using LendingSystem.Models;

namespace LendingSystem.Calculators
{
    public class PenaltyPaymentCalculator
    {
        public SettlementResult Calculate(
            IReadOnlyList<Penalty> penalties,
            IReadOnlyList<Payment> payments,
            DateTime throughDate)
        {
            if (penalties == null)
                throw new ArgumentNullException(nameof(penalties));
            if (payments == null)
                throw new ArgumentNullException(nameof(payments));
            if (throughDate == DateTime.MinValue)
                throw new ArgumentOutOfRangeException(nameof(throughDate));

            Dictionary<int, PenaltyBalance> balances = new Dictionary<int, PenaltyBalance>();
            List<SettlementEvent> events = new List<SettlementEvent>();
            int? loanId = null;

            foreach (Penalty penalty in penalties)
            {
                if (penalty == null || penalty.PenaltyId <= 0 || penalty.LoanId <= 0 ||
                    !penalty.ScheduleId.HasValue || penalty.ScheduleId.Value <= 0 ||
                    penalty.PenaltyDate == DateTime.MinValue || penalty.PenaltyAmount <= 0m ||
                    penalty.PenaltyAmount != decimal.Round(penalty.PenaltyAmount, 2))
                {
                    throw new InvalidOperationException("Penalty data contains an invalid record.");
                }

                if (loanId.HasValue && loanId.Value != penalty.LoanId)
                    throw new InvalidOperationException("Penalty records must belong to one loan.");
                loanId = penalty.LoanId;

                if (balances.ContainsKey(penalty.PenaltyId))
                    throw new InvalidOperationException("Penalty data contains a duplicate ID.");

                PenaltyBalance balance = new PenaltyBalance(penalty);
                balances.Add(penalty.PenaltyId, balance);

                if (penalty.PenaltyDate.Date <= throughDate)
                {
                    events.Add(SettlementEvent.ForPenalty(
                        penalty.PenaltyDate.Date,
                        penalty.PenaltyId));
                }
            }

            foreach (Payment payment in payments)
            {
                if (payment == null || payment.PaymentId <= 0 || payment.LoanId <= 0 ||
                    payment.PaymentDate == DateTime.MinValue || payment.PenaltyPaid < 0m ||
                    payment.PenaltyPaid != decimal.Round(payment.PenaltyPaid, 2))
                {
                    throw new InvalidOperationException("Penalty payment history contains an invalid record.");
                }

                if (loanId.HasValue && loanId.Value != payment.LoanId)
                    throw new InvalidOperationException("Penalty payments must belong to the same loan.");
                loanId = payment.LoanId;

                if (payment.PenaltyPaid > 0m && payment.PaymentDate <= throughDate)
                {
                    events.Add(SettlementEvent.ForPayment(
                        payment.PaymentDate,
                        payment.PaymentId,
                        payment.PenaltyPaid));
                }
            }

            events.Sort(SettlementEvent.Compare);

            List<PenaltyBalance> assessed = new List<PenaltyBalance>();
            foreach (SettlementEvent settlementEvent in events)
            {
                if (settlementEvent.PenaltyId.HasValue)
                {
                    PenaltyBalance balance = balances[settlementEvent.PenaltyId.Value];
                    balance.RemainingAmount = balance.Penalty.PenaltyAmount;
                    assessed.Add(balance);
                    continue;
                }

                decimal remainingPayment = settlementEvent.Amount;
                foreach (PenaltyBalance balance in assessed)
                {
                    if (remainingPayment == 0m)
                        break;
                    if (balance.RemainingAmount == 0m)
                        continue;

                    decimal applied = Math.Min(balance.RemainingAmount, remainingPayment);
                    balance.RemainingAmount -= applied;
                    remainingPayment -= applied;
                    if (balance.RemainingAmount == 0m)
                        balance.PaidDate = settlementEvent.EventDate.Date;
                }

                if (remainingPayment != 0m)
                {
                    throw new InvalidOperationException(
                        "Recorded penalty payments exceed the penalties assessed by their payment dates.");
                }
            }

            List<Penalty> settlementStates = new List<Penalty>(penalties.Count);
            decimal outstandingAmount = 0m;
            foreach (Penalty penalty in penalties.OrderBy(item => item.PenaltyDate)
                                                  .ThenBy(item => item.PenaltyId))
            {
                PenaltyBalance balance = balances[penalty.PenaltyId];
                bool isPaid = balance.RemainingAmount == 0m &&
                              penalty.PenaltyDate.Date <= throughDate;
                if (!isPaid)
                    outstandingAmount += balance.RemainingAmount;

                settlementStates.Add(new Penalty
                {
                    PenaltyId = penalty.PenaltyId,
                    LoanId = penalty.LoanId,
                    ScheduleId = penalty.ScheduleId,
                    PenaltyAmount = penalty.PenaltyAmount,
                    PenaltyDate = penalty.PenaltyDate,
                    IsPaid = isPaid,
                    PaidDate = isPaid ? balance.PaidDate : null,
                    Remarks = penalty.Remarks
                });
            }

            return new SettlementResult(outstandingAmount, settlementStates.AsReadOnly());
        }

        public sealed class SettlementResult
        {
            public decimal OutstandingAmount { get; private set; }
            public IReadOnlyList<Penalty> Penalties { get; private set; }

            internal SettlementResult(
                decimal outstandingAmount,
                IReadOnlyList<Penalty> penalties)
            {
                OutstandingAmount = outstandingAmount;
                Penalties = penalties;
            }
        }

        private sealed class PenaltyBalance
        {
            public Penalty Penalty { get; private set; }
            public decimal RemainingAmount { get; set; }
            public DateTime? PaidDate { get; set; }

            public PenaltyBalance(Penalty penalty)
            {
                Penalty = penalty;
            }
        }

        private sealed class SettlementEvent
        {
            public DateTime EventDate { get; private set; }
            public int Priority { get; private set; }
            public int Id { get; private set; }
            public int? PenaltyId { get; private set; }
            public decimal Amount { get; private set; }

            private SettlementEvent(
                DateTime eventDate,
                int priority,
                int id,
                int? penaltyId,
                decimal amount)
            {
                EventDate = eventDate;
                Priority = priority;
                Id = id;
                PenaltyId = penaltyId;
                Amount = amount;
            }

            public static SettlementEvent ForPenalty(DateTime date, int penaltyId)
            {
                return new SettlementEvent(date, 0, penaltyId, penaltyId, 0m);
            }

            public static SettlementEvent ForPayment(DateTime date, int paymentId, decimal amount)
            {
                return new SettlementEvent(date, 1, paymentId, null, amount);
            }

            public static int Compare(SettlementEvent left, SettlementEvent right)
            {
                int dateOrder = left.EventDate.CompareTo(right.EventDate);
                if (dateOrder != 0)
                    return dateOrder;

                int priorityOrder = left.Priority.CompareTo(right.Priority);
                return priorityOrder != 0 ? priorityOrder : left.Id.CompareTo(right.Id);
            }
        }
    }
}
