using System;
using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IPaymentScheduleRepository
    {
        List<PaymentSchedule> GetByCustomerId(int customerId, DateTime startDate, DateTime endDate);
    }
}