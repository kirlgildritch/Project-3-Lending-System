using System;
using System.Collections.Generic;
using System.Data;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;

namespace LendingSystem.Data
{
    internal sealed class CashierTransactionRepository
    {
        // Keep the same cashier scope, transaction identity and ordering in all three views.
        private const string Transactions = @"
            FROM (
                SELECT p.PaymentId AS RecordId, p.LoanId, 0 AS IsRelease,
                       p.PaymentDate AS TransactionDate, p.PaymentAmount AS Amount,
                       p.ReferenceNumber, p.PaymentMethod, l.CustomerId
                FROM dbo.Payments AS p
                LEFT JOIN dbo.Loans AS l ON l.LoanId = p.LoanId
                WHERE p.ProcessedBy = @CashierUserId

                UNION ALL

                SELECT l.LoanId, l.LoanId, 1, l.DisbursementDate, l.LoanAmount,
                       l.DisbursementReference, l.ReleaseMethod, l.CustomerId
                FROM dbo.Loans AS l
                WHERE l.DisbursedBy = @CashierUserId
                  AND l.DisbursementDate IS NOT NULL
                  AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
            ) AS t
            LEFT JOIN dbo.Customers AS c ON c.CustomerId = t.CustomerId";

        private const string Columns = @"
            t.RecordId, t.LoanId, t.IsRelease, t.TransactionDate, t.Amount,
            NULLIF(LTRIM(RTRIM(t.ReferenceNumber)), '') AS ReferenceNumber,
            COALESCE(NULLIF(LTRIM(RTRIM(t.PaymentMethod)), ''), 'Not recorded') AS PaymentMethod,
            COALESCE(c.Fullname, 'Customer unavailable') AS BorrowerName";

        private const string Order = @"
            ORDER BY t.TransactionDate DESC, t.RecordId DESC, t.IsRelease;";

        internal const string RecentQuery = "SELECT TOP (8) " + Columns + Transactions + Order;
        internal const string RangeQuery = "SELECT " + Columns + Transactions + @"
            WHERE t.TransactionDate >= @StartDate AND t.TransactionDate < @EndDate" + Order;

        public List<CashierDashboardTransaction> GetTransactions(
            int cashierUserId, DateTime startDate, DateTime endExclusive)
        {
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = new SqlCommand(RangeQuery, connection))
            {
                command.Parameters.Add("@CashierUserId", SqlDbType.Int).Value = cashierUserId;
                command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
                command.Parameters.Add("@EndDate", SqlDbType.Date).Value = endExclusive;
                connection.Open();
                using (var reader = command.ExecuteReader())
                    return ReadTransactions(reader);
            }
        }

        internal static List<CashierDashboardTransaction> ReadTransactions(SqlDataReader reader)
        {
            var rows = new List<CashierDashboardTransaction>();
            while (reader.Read())
            {
                rows.Add(new CashierDashboardTransaction
                {
                    RecordId = Convert.ToInt32(reader["RecordId"]),
                    LoanId = Convert.ToInt32(reader["LoanId"]),
                    IsRelease = Convert.ToBoolean(reader["IsRelease"]),
                    TransactionDate = Convert.ToDateTime(reader["TransactionDate"]),
                    BorrowerName = reader["BorrowerName"].ToString(),
                    ReferenceNumber = reader["ReferenceNumber"] as string,
                    PaymentMethod = reader["PaymentMethod"].ToString(),
                    Amount = Convert.ToDecimal(reader["Amount"])
                });
            }
            return rows;
        }
    }
}
