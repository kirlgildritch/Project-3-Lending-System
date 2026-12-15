using System;
using System.Collections.Generic;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;

namespace LendingSystem.Managers
{
    public class PaymentManager
    {
        private readonly IPaymentProcessingRepository _paymentProcessingRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IPenaltyRepository _penaltyRepository;

        public PaymentManager()
            : this(
                new PaymentProcessingRepository(),
                new PaymentRepository(),
                new PenaltyRepository())
        {
        }

        public PaymentManager(IPaymentProcessingRepository paymentProcessingRepository)
            : this(
                paymentProcessingRepository,
                new PaymentRepository(),
                new PenaltyRepository())
        {
        }

        public PaymentManager(
            IPaymentProcessingRepository paymentProcessingRepository,
            IPaymentRepository paymentRepository)
            : this(
                paymentProcessingRepository,
                paymentRepository,
                new PenaltyRepository())
        {
        }

        public PaymentManager(
            IPaymentProcessingRepository paymentProcessingRepository,
            IPaymentRepository paymentRepository,
            IPenaltyRepository penaltyRepository)
        {
            _paymentProcessingRepository = paymentProcessingRepository
                ?? throw new ArgumentNullException(nameof(paymentProcessingRepository));
            _paymentRepository = paymentRepository
                ?? throw new ArgumentNullException(nameof(paymentRepository));
            _penaltyRepository = penaltyRepository
                ?? throw new ArgumentNullException(nameof(penaltyRepository));
        }

        public List<Payment> GetByLoanId(int loanId)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            return _paymentRepository.GetByLoanId(loanId);
        }

        public List<Payment> GetAll()
        {
            return _paymentRepository.GetAll();
        }

        public decimal GetTotalCollectedAmount()
        {
            return _paymentRepository.GetTotalCollectedAmount();
        }

        public Dictionary<int, decimal> GetOutstandingPenaltyBalances(DateTime asOfDate)
        {
            return _penaltyRepository.GetOutstandingBalances(asOfDate);
        }

        public decimal GetOutstandingPenaltyBalance(int loanId, DateTime asOfDate)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            return _penaltyRepository.GetOutstandingBalance(loanId, asOfDate);
        }

        public Dictionary<DateTime, decimal> GetMonthlyCollectionTotals(
            DateTime startDate,
            DateTime endDateExclusive)
        {
            return _paymentRepository.GetMonthlyCollectionTotals(
                startDate,
                endDateExclusive);
        }

        public int ProcessPayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            User currentUser = UserSession.RequireTransactionUser();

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

            if (payment.PaymentMethod != "Cash" &&
                payment.PaymentMethod != "Bank Transfer" &&
                payment.PaymentMethod != "GCash" &&
                payment.PaymentMethod != "Other")
            {
                throw new ArgumentException(
                    "Payment method must be Cash, Bank Transfer, GCash, or Other.",
                    nameof(payment));
            }

            if (payment.PaymentDate == default(DateTime))
                payment.PaymentDate = DateTime.Now;

            if (payment.PaymentDate > DateTime.Now)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(payment), "Payment date cannot be in the future.");
            }

            if (payment.ReferenceNumber != null && payment.ReferenceNumber.Length > 100)
            {
                throw new ArgumentException(
                    "Reference number cannot exceed 100 characters.",
                    nameof(payment));
            }

            if (payment.Remarks != null && payment.Remarks.Length > 255)
            {
                throw new ArgumentException(
                    "Remarks cannot exceed 255 characters.",
                    nameof(payment));
            }

            payment.ProcessedBy = currentUser.UserId;

            return _paymentProcessingRepository.ProcessPayment(payment);
        }
    }
}
