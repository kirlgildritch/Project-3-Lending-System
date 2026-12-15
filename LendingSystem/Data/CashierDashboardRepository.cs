using System;
using System.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;

namespace LendingSystem.Data
{
    public class CashierDashboardRepository : ICashierDashboardRepository
    {
        private const string DashboardQuery = @"
            DECLARE @BusinessDateTime datetime2 = SYSDATETIME();
            DECLARE @Today date = CONVERT(date, @BusinessDateTime);
            DECLARE @Tomorrow date = DATEADD(day, 1, @Today);

            SELECT
                @BusinessDateTime AS BusinessDateTime,
                COALESCE(
                    (
                        SELECT SUM(CONVERT(decimal(38, 2), p.PaymentAmount))
                        FROM dbo.Payments AS p
                        WHERE p.ProcessedBy = @CashierUserId
                          AND p.PaymentDate >= @Today
                          AND p.PaymentDate < @Tomorrow
                    ),
                    CONVERT(decimal(38, 2), 0)) AS CollectionsToday,
                (
                    SELECT COUNT(*)
                    FROM dbo.Payments AS p
                    WHERE p.ProcessedBy = @CashierUserId
                      AND p.PaymentDate >= @Today
                      AND p.PaymentDate < @Tomorrow
                ) AS PaymentsTodayCount,
                COALESCE(
                    (
                        SELECT SUM(CONVERT(decimal(38, 2), l.LoanAmount))
                        FROM dbo.Loans AS l
                        WHERE l.DisbursementDate >= @Today
                          AND l.DisbursementDate < @Tomorrow
                          AND l.DisbursedBy = @CashierUserId
                          AND l.DisbursementDate IS NOT NULL
                          AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                    ),
                    CONVERT(decimal(38, 2), 0)) AS ReleasesToday;
            " + CashierTransactionRepository.RecentQuery;

        public CashierDashboardSnapshot GetDashboardSnapshot(int cashierUserId)
        {
            if (cashierUserId <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cashierUserId));
            }

            CashierDashboardSnapshot snapshot = new CashierDashboardSnapshot();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(DashboardQuery, connection))
            {
                command.Parameters.Add("@CashierUserId", SqlDbType.Int).Value = cashierUserId;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "The cashier dashboard summary could not be loaded.");
                    }

                    snapshot.BusinessDateTime = Convert.ToDateTime(reader["BusinessDateTime"]);
                    snapshot.CollectionsToday = Convert.ToDecimal(reader["CollectionsToday"]);
                    snapshot.PaymentsTodayCount = Convert.ToInt32(reader["PaymentsTodayCount"]);
                    snapshot.ReleasesToday = Convert.ToDecimal(reader["ReleasesToday"]);

                    if (!reader.NextResult())
                    {
                        return snapshot;
                    }

                    snapshot.RecentTransactions = CashierTransactionRepository.ReadTransactions(reader);
                }
            }

            return snapshot;
        }
    }
}
