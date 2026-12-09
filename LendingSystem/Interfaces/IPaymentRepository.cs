using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IPaymentRepository
    {
        int Insert(
            SqlConnection connection,
            SqlTransaction transaction,
            Payment payment);

        Payment GetById(int paymentId);

        List<Payment> GetByLoanId(int loanId);
    }
}
