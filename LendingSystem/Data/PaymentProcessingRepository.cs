using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LendingSystem.Calculators;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class PaymentProcessingRepository : IPaymentProcessingRepository
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IPaymentAllocationRepository _paymentAllocationRepository;
        private readonly IPaymentScheduleRepository _paymentScheduleRepository;
        private readonly ILoanRepository _loanRepository;
        private readonly PaymentAllocationCalculator _paymentAllocationCalculator;
        private readonly IPenaltyRepository _penaltyRepository;
        private readonly PenaltyPaymentCalculator _penaltyPaymentCalculator;

        public PaymentProcessingRepository()
            : this(
                new PaymentRepository(),
                new PaymentAllocationRepository(),
                new PaymentScheduleRepository(),
                new LoanRepository(),
                new PaymentAllocationCalculator(),
                new PenaltyRepository(),
                new PenaltyPaymentCalculator())
        {
        }

        public PaymentProcessingRepository(
            IPaymentRepository paymentRepository,
            IPaymentAllocationRepository paymentAllocationRepository,
            IPaymentScheduleRepository paymentScheduleRepository,
            ILoanRepository loanRepository,
            PaymentAllocationCalculator paymentAllocationCalculator)
            : this(
                paymentRepository,
                paymentAllocationRepository,
                paymentScheduleRepository,
                loanRepository,
                paymentAllocationCalculator,
                new PenaltyRepository(),
                new PenaltyPaymentCalculator())
        {
        }

        public PaymentProcessingRepository(
            IPaymentRepository paymentRepository,
            IPaymentAllocationRepository paymentAllocationRepository,
            IPaymentScheduleRepository paymentScheduleRepository,
            ILoanRepository loanRepository,
            PaymentAllocationCalculator paymentAllocationCalculator,
            IPenaltyRepository penaltyRepository,
            PenaltyPaymentCalculator penaltyPaymentCalculator)
        {
            _paymentRepository = paymentRepository
                ?? throw new ArgumentNullException(nameof(paymentRepository));
            _paymentAllocationRepository = paymentAllocationRepository
                ?? throw new ArgumentNullException(nameof(paymentAllocationRepository));
            _paymentScheduleRepository = paymentScheduleRepository
                ?? throw new ArgumentNullException(nameof(paymentScheduleRepository));
            _loanRepository = loanRepository
                ?? throw new ArgumentNullException(nameof(loanRepository));
            _paymentAllocationCalculator = paymentAllocationCalculator
                ?? throw new ArgumentNullException(nameof(paymentAllocationCalculator));
            _penaltyRepository = penaltyRepository
                ?? throw new ArgumentNullException(nameof(penaltyRepository));
            _penaltyPaymentCalculator = penaltyPaymentCalculator
                ?? throw new ArgumentNullException(nameof(penaltyPaymentCalculator));
        }

        public int ProcessPayment(Payment payment)
        {
            ValidatePayment(payment);

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    bool transactionCompleted = false;

                    try
                    {
                        UserRepository.EnsureTransactionUser(transaction, payment.ProcessedBy);

                        Loan loan = _loanRepository.GetByIdForUpdate(
                            connection,
                            transaction,
                            payment.LoanId);

                        if (loan == null)
                            throw new InvalidOperationException("Loan does not exist.");

                        List<PaymentSchedule> schedules =
                            _paymentScheduleRepository.GetByLoanId(
                                connection,
                                transaction,
                                payment.LoanId);

                        List<PaymentAllocation> existingAllocations =
                            _paymentAllocationRepository.GetByLoanId(
                                connection,
                                transaction,
                                payment.LoanId);

                        decimal scheduledOutstanding = GetRemainingScheduledBalance(
                            schedules,
                            payment.LoanId,
                            "before payment");

                        List<Penalty> penalties = _penaltyRepository.GetByLoanId(
                            connection,
                            transaction,
                            payment.LoanId);

                        List<Payment> penaltyPaymentHistory =
                            _penaltyRepository.GetPenaltyPaymentHistoryByLoanId(
                                connection,
                                transaction,
                                payment.LoanId);

                        PenaltyPaymentCalculator.SettlementResult penaltiesAtPaymentDate =
                            _penaltyPaymentCalculator.Calculate(
                                penalties,
                                penaltyPaymentHistory,
                                payment.PaymentDate);

                        bool paidLoanWithPenalties =
                            string.Equals(loan.LoanStatus, "Fully Paid", StringComparison.Ordinal) &&
                            scheduledOutstanding == 0m &&
                            penaltiesAtPaymentDate.OutstandingAmount > 0m;

                        if (!string.Equals(loan.LoanStatus, "Active", StringComparison.Ordinal) &&
                            !string.Equals(loan.LoanStatus, "Overdue", StringComparison.Ordinal) &&
                            !paidLoanWithPenalties)
                        {
                            throw new InvalidOperationException(
                                "Only Active or Overdue loans, and Fully Paid loans with outstanding penalties, can receive payments. Current status: " +
                                loan.LoanStatus + ".");
                        }

                        if (loan.OutstandingBalance < 0m ||
                            loan.OutstandingBalance != scheduledOutstanding)
                        {
                            throw new InvalidOperationException(
                                "The loan outstanding balance does not match its remaining payment schedules.");
                        }

                        if (payment.PaymentAmount >
                            scheduledOutstanding + penaltiesAtPaymentDate.OutstandingAmount)
                        {
                            throw new ArgumentOutOfRangeException(
                                nameof(payment),
                                "Payment amount exceeds the scheduled balance and outstanding penalties.");
                        }

                        decimal penaltyPaid = Math.Min(
                            payment.PaymentAmount,
                            penaltiesAtPaymentDate.OutstandingAmount);
                        decimal scheduledPaymentAmount = payment.PaymentAmount - penaltyPaid;

                        List<PaymentAllocation> newAllocations =
                            new List<PaymentAllocation>();
                        IReadOnlyList<PaymentAllocationCalculator.ScheduleProgressResult> scheduleProgress =
                            new List<PaymentAllocationCalculator.ScheduleProgressResult>();

                        if (scheduledPaymentAmount > 0m)
                        {
                            PaymentAllocationCalculator.AllocationResult allocationResult =
                                _paymentAllocationCalculator.Calculate(
                                    scheduledPaymentAmount,
                                    payment.PaymentDate,
                                    schedules,
                                    existingAllocations);

                            if (allocationResult == null ||
                                allocationResult.Allocations == null ||
                                allocationResult.ScheduleProgress == null ||
                                allocationResult.TotalAllocatedAmount != scheduledPaymentAmount)
                            {
                                throw new InvalidOperationException(
                                    "The scheduled payment could not be allocated consistently.");
                            }

                            newAllocations.AddRange(allocationResult.Allocations);
                            scheduleProgress = allocationResult.ScheduleProgress;
                        }

                        decimal principalPaid = 0m;
                        decimal interestPaid = 0m;
                        decimal chargesPaid = 0m;

                        foreach (PaymentAllocation allocation in newAllocations)
                        {
                            if (allocation == null)
                            {
                                throw new InvalidOperationException(
                                    "The payment allocation calculator returned a null allocation.");
                            }

                            principalPaid += allocation.PrincipalPaid;
                            interestPaid += allocation.InterestPaid;
                            chargesPaid += allocation.ServiceChargePaid;
                        }

                        payment.PrincipalPaid = principalPaid;
                        payment.InterestPaid = interestPaid;
                        payment.ChargesPaid = chargesPaid;
                        payment.PenaltyPaid = penaltyPaid;

                        int paymentId = _paymentRepository.Insert(
                            connection,
                            transaction,
                            payment);

                        if (paymentId <= 0)
                        {
                            throw new InvalidOperationException(
                                "The payment repository returned an invalid PaymentId.");
                        }

                        foreach (PaymentAllocation allocation in newAllocations)
                        {
                            allocation.PaymentId = paymentId;
                        }

                        if (newAllocations.Count > 0)
                        {
                            _paymentAllocationRepository.InsertMany(
                                connection,
                                transaction,
                                newAllocations);
                        }

                        foreach (PaymentAllocationCalculator.ScheduleProgressResult progress
                            in scheduleProgress)
                        {
                            if (progress == null)
                            {
                                throw new InvalidOperationException(
                                    "The payment allocation calculator returned null schedule progress.");
                            }

                            int affectedRows = _paymentScheduleRepository.UpdatePaymentProgress(
                                connection,
                                transaction,
                                progress.ScheduleId,
                                progress.AmountPaid,
                                progress.PaymentStatus,
                                progress.PaidDate);

                            if (affectedRows != 1)
                            {
                                throw new InvalidOperationException(
                                    "A payment schedule could not be updated. The payment was cancelled.");
                            }
                        }

                        penaltyPaymentHistory.Add(new Payment
                        {
                            PaymentId = paymentId,
                            LoanId = payment.LoanId,
                            PaymentDate = payment.PaymentDate,
                            PenaltyPaid = payment.PenaltyPaid
                        });

                        PenaltyPaymentCalculator.SettlementResult finalPenaltySettlement =
                            _penaltyPaymentCalculator.Calculate(
                                penalties,
                                penaltyPaymentHistory,
                                DateTime.MaxValue);

                        Dictionary<int, Penalty> originalPenaltiesById = new Dictionary<int, Penalty>();
                        foreach (Penalty penalty in penalties)
                            originalPenaltiesById.Add(penalty.PenaltyId, penalty);

                        foreach (Penalty settledPenalty in finalPenaltySettlement.Penalties)
                        {
                            Penalty originalPenalty = originalPenaltiesById[settledPenalty.PenaltyId];
                            bool paidDateChanged = originalPenalty.PaidDate.HasValue != settledPenalty.PaidDate.HasValue ||
                                (originalPenalty.PaidDate.HasValue && settledPenalty.PaidDate.HasValue &&
                                 originalPenalty.PaidDate.Value.Date != settledPenalty.PaidDate.Value.Date);

                            if (originalPenalty.IsPaid != settledPenalty.IsPaid || paidDateChanged)
                            {
                                int updatedPenaltyRows = _penaltyRepository.UpdateSettlementStatus(
                                    connection,
                                    transaction,
                                    payment.LoanId,
                                    settledPenalty.PenaltyId,
                                    settledPenalty.IsPaid,
                                    settledPenalty.PaidDate);
                                if (updatedPenaltyRows != 1)
                                {
                                    throw new InvalidOperationException(
                                        "A penalty balance could not be updated. The payment was cancelled.");
                                }
                            }
                        }

                        int updatedLoanRows = _loanRepository.ApplyPaymentToOutstandingBalance(
                            connection,
                            transaction,
                            payment.LoanId,
                            scheduledPaymentAmount,
                            finalPenaltySettlement.OutstandingAmount);

                        if (updatedLoanRows != 1)
                        {
                            throw new InvalidOperationException(
                                "The loan outstanding balance could not be updated. The payment was cancelled.");
                        }

                        Loan finalLoan = _loanRepository.GetByIdForUpdate(
                            connection,
                            transaction,
                            payment.LoanId);

                        if (finalLoan == null)
                        {
                            throw new InvalidOperationException(
                                "The loan could not be retrieved after payment processing.");
                        }

                        List<PaymentSchedule> finalSchedules =
                            _paymentScheduleRepository.GetByLoanId(
                                connection,
                                transaction,
                                payment.LoanId);

                        decimal finalScheduledOutstanding = GetRemainingScheduledBalance(
                            finalSchedules,
                            payment.LoanId,
                            "after payment");

                        if (finalLoan.OutstandingBalance != finalScheduledOutstanding)
                        {
                            throw new InvalidOperationException(
                                "The updated loan balance does not match its remaining payment schedules.");
                        }

                        AuditWriter.Payment.Record(transaction, "Record payment", paymentId, actorId: payment.ProcessedBy);
                        transaction.Commit();
                        transactionCompleted = true;
                        return paymentId;
                    }
                    catch (Exception originalException)
                    {
                        if (!transactionCompleted)
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception rollbackException)
                            {
                                originalException.Data["RollbackException"] = rollbackException;
                            }
                        }

                        throw;
                    }
                }
            }
        }

        private static void ValidatePayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            if (payment.LoanId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(payment), "Loan ID must be greater than zero.");
            }

            if (payment.PaymentAmount <= 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(payment), "Payment amount must be greater than zero.");
            }

            int decimalScale = (decimal.GetBits(payment.PaymentAmount)[3] >> 16) & 0xFF;
            if (decimalScale > 2)
            {
                throw new ArgumentException(
                    "Payment amount cannot have more than two decimal places.",
                    nameof(payment));
            }

            if (payment.PaymentDate == default(DateTime))
            {
                throw new ArgumentException(
                    "Payment date is required.",
                    nameof(payment));
            }

            if (payment.PaymentDate > DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(payment), "Payment date cannot be in the future.");
            }

            if (payment.PaymentMethod != "Cash" &&
                payment.PaymentMethod != "Bank Transfer" &&
                payment.PaymentMethod != "GCash" &&
                payment.PaymentMethod != "Other")
            {
                throw new ArgumentException(
                    "Payment method must be Cash, Bank Transfer, GCash, or Other.",
                    nameof(payment));
            }
        }

        private static decimal GetRemainingScheduledBalance(
            IReadOnlyList<PaymentSchedule> schedules,
            int loanId,
            string stage)
        {
            if (schedules == null)
            {
                throw new InvalidOperationException(
                    "Payment schedules could not be retrieved " + stage + ".");
            }

            decimal remainingBalance = 0m;

            foreach (PaymentSchedule schedule in schedules)
            {
                if (schedule == null)
                {
                    throw new InvalidOperationException(
                        "A payment schedule is missing " + stage + ".");
                }

                if (schedule.LoanId != loanId)
                {
                    throw new InvalidOperationException(
                        "A payment schedule belongs to a different loan " + stage + ".");
                }

                if (schedule.PrincipalDue < 0m ||
                    schedule.InterestDue < 0m ||
                    schedule.ServiceChargeDue < 0m ||
                    schedule.TotalDue < 0m ||
                    schedule.AmountPaid < 0m ||
                    schedule.AmountPaid > schedule.TotalDue)
                {
                    throw new InvalidOperationException(
                        "A payment schedule contains invalid amounts " + stage + ".");
                }

                decimal componentTotal = schedule.PrincipalDue +
                                        schedule.InterestDue +
                                        schedule.ServiceChargeDue;
                if (schedule.TotalDue != componentTotal)
                {
                    throw new InvalidOperationException(
                        "A payment schedule total does not match its components " + stage + ".");
                }

                remainingBalance += schedule.TotalDue - schedule.AmountPaid;
            }

            return remainingBalance;
        }
    }
}
