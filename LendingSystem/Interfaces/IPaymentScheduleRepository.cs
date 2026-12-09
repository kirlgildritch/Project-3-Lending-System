using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IPaymentScheduleRepository
    {
        void InsertMany(
            SqlConnection connection,
            SqlTransaction transaction,
            IEnumerable<PaymentSchedule> schedules);

        int UpdatePaymentProgress(
            SqlConnection connection,
            SqlTransaction transaction,
            int scheduleId,
            decimal amountPaid,
            string paymentStatus,
            DateTime? paidDate);

        List<PaymentSchedule> GetByLoanId(int loanId);

        List<PaymentSchedule> GetByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);

        List<PaymentSchedule> GetByCustomerId(int customerId, DateTime startDate, DateTime endDate);
    }
}
