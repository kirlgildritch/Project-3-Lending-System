using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IPaymentAllocationRepository
    {
        void InsertMany(
            SqlConnection connection,
            SqlTransaction transaction,
            IReadOnlyList<PaymentAllocation> allocations);

        List<PaymentAllocation> GetByPaymentId(int paymentId);

        List<PaymentAllocation> GetByLoanId(int loanId);

        List<PaymentAllocation> GetByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);
    }
}
