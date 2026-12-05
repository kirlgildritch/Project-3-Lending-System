using System;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;

namespace LendingSystem.Data
{
    public class LoanRepository : ILoanRepository
    {
        public int GetExistingLoanCount(int customerId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM Loans
                    WHERE CustomerId = @CustomerId
                      AND LoanStatus IN ('Active', 'Overdue', 'Defaulted');";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);

                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
        public bool HasLoanWithStatus(int customerId, string loanStatus)
{
    using (SqlConnection connection = DatabaseConnection.GetConnection())
    {
        string query = @"
            SELECT CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM Loans
                    WHERE CustomerId = @CustomerId
                      AND LoanStatus = @LoanStatus
                )
                THEN 1
                ELSE 0
            END;";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.AddWithValue("@CustomerId", customerId);
            command.Parameters.AddWithValue("@LoanStatus", loanStatus);

            connection.Open();

            return Convert.ToInt32(command.ExecuteScalar()) == 1;
        }
    }
}
    }
}