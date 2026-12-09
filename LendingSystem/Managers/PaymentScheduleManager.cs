using System;
using System.Collections.Generic;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Managers
{
    public class PaymentScheduleManager
    {
        private readonly IPaymentScheduleRepository _paymentScheduleRepository;

        public PaymentScheduleManager()
            : this(new PaymentScheduleRepository())
        {
        }

        public PaymentScheduleManager(IPaymentScheduleRepository paymentScheduleRepository)
        {
            _paymentScheduleRepository = paymentScheduleRepository
                ?? throw new ArgumentNullException(nameof(paymentScheduleRepository));
        }

        public List<PaymentSchedule> GetByLoanId(int loanId)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            return _paymentScheduleRepository.GetByLoanId(loanId);
        }
    }
}
