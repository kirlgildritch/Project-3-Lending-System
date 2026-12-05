using System;
using System.Collections.Generic;

using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Calculators;

namespace LendingSystem.Managers
{
    public class PaymentHistoryManager
    {
        private readonly IPaymentScheduleRepository _repository;
        private readonly PaymentHistoryCalculator _calculator;

        public PaymentHistoryManager(
            IPaymentScheduleRepository repository,
            PaymentHistoryCalculator calculator)
        {
            _repository = repository;
            _calculator = calculator;
        }

        public int CalculatePaymentHistoryScore(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            DateTime assessmentDate = DateTime.Today;
            DateTime startDate = assessmentDate.AddMonths(-12);

            List<PaymentSchedule> schedules =
                _repository.GetByCustomerId(
                    customerId,
                    startDate,
                    assessmentDate.AddDays(1));

            return _calculator.CalculateScore(
                schedules,
                assessmentDate);
        }
    }
}