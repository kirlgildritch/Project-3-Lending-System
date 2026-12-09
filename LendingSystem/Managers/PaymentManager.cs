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

        public PaymentManager()
            : this(new PaymentProcessingRepository(), new PaymentRepository())
        {
        }

        public PaymentManager(IPaymentProcessingRepository paymentProcessingRepository)
            : this(paymentProcessingRepository, new PaymentRepository())
        {
        }

        public PaymentManager(
            IPaymentProcessingRepository paymentProcessingRepository,
            IPaymentRepository paymentRepository)
        {
            _paymentProcessingRepository = paymentProcessingRepository
                ?? throw new ArgumentNullException(nameof(paymentProcessingRepository));
            _paymentRepository = paymentRepository
                ?? throw new ArgumentNullException(nameof(paymentRepository));
        }

        public List<Payment> GetByLoanId(int loanId)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            return _paymentRepository.GetByLoanId(loanId);
        }

        public int ProcessPayment(Payment payment)
        {
            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

            User currentUser = UserSession.CurrentUser;
            if (!UserSession.IsAuthenticated || currentUser == null)
            {
                throw new UnauthorizedAccessException(
                    "An authenticated user is required to process payments.");
            }

            if (currentUser.Role != "Admin" && currentUser.Role != "Loan Officer")
            {
                throw new UnauthorizedAccessException(
                    "Only an Admin or Loan Officer can process payments.");
            }

            if (currentUser.UserId <= 0)
            {
                throw new InvalidOperationException(
                    "The authenticated user does not have a valid user ID.");
            }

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
