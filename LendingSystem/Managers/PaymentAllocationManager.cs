using System;
using System.Collections.Generic;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class PaymentAllocationManager
    {
        private readonly IPaymentAllocationRepository _paymentAllocationRepository;

        public PaymentAllocationManager()
            : this(new PaymentAllocationRepository())
        {
        }

        public PaymentAllocationManager(
            IPaymentAllocationRepository paymentAllocationRepository)
        {
            _paymentAllocationRepository = paymentAllocationRepository
                ?? throw new ArgumentNullException(nameof(paymentAllocationRepository));
        }

        public List<PaymentAllocation> GetByPaymentId(int paymentId)
        {
            if (paymentId <= 0)
                throw new ArgumentException("Invalid payment ID.", nameof(paymentId));

            return _paymentAllocationRepository.GetByPaymentId(paymentId);
        }

        public List<PaymentAllocation> GetByLoanId(int loanId)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            return _paymentAllocationRepository.GetByLoanId(loanId);
        }
    }
}
