using System;
using System.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;

namespace LendingSystem.Data
{
    public class CashierDailyReportRepository : ICashierDailyReportRepository
    {
        private const string ReportQuery = @"
            SET NOCOUNT ON;
            DECLARE @StartDate datetime2(7) = CONVERT(datetime2(7), @ReportDate);
            DECLARE @EndDate datetime2(7) = DATEADD(day, 1, @StartDate);

            SELECT
                COALESCE((
                    SELECT SUM(CONVERT(decimal(38, 2), p.PaymentAmount))
                    FROM dbo.Payments AS p
                    WHERE p.ProcessedBy = @CashierUserId
                      AND p.PaymentDate >= @StartDate
                      AND p.PaymentDate < @EndDate
                ), CONVERT(decimal(38, 2), 0)) AS TotalCollections,
                (
                    SELECT COUNT(*)
                    FROM dbo.Payments AS p
                    WHERE p.ProcessedBy = @CashierUserId
                      AND p.PaymentDate >= @StartDate
                      AND p.PaymentDate < @EndDate
                ) AS PaymentCount,
                COALESCE((
                    SELECT SUM(CONVERT(decimal(38, 2), l.LoanAmount))
                    FROM dbo.Loans AS l
                    WHERE l.DisbursedBy = @CashierUserId
                      AND l.DisbursementDate >= @StartDate
                      AND l.DisbursementDate < @EndDate
                      AND l.DisbursementDate IS NOT NULL
                      AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                ), CONVERT(decimal(38, 2), 0)) AS TotalReleases,
                (
                    SELECT COUNT(*)
                    FROM dbo.Loans AS l
                    WHERE l.DisbursedBy = @CashierUserId
                      AND l.DisbursementDate >= @StartDate
                      AND l.DisbursementDate < @EndDate
                      AND l.DisbursementDate IS NOT NULL
                      AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                ) AS ReleasedLoanCount,
                COALESCE((
                    SELECT SUM(CONVERT(decimal(38, 2), l.LoanAmount))
                    FROM dbo.Loans AS l
                    WHERE l.DisbursedBy = @CashierUserId
                      AND l.DisbursementDate >= @StartDate
                      AND l.DisbursementDate < @EndDate
                      AND l.DisbursementDate IS NOT NULL
                      AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                      AND l.ReleaseMethod = 'Cash'
                ), CONVERT(decimal(38, 2), 0)) AS CashReleaseAmount,
                (
                    SELECT COUNT(*)
                    FROM dbo.Loans AS l
                    WHERE l.DisbursedBy = @CashierUserId
                      AND l.DisbursementDate >= @StartDate
                      AND l.DisbursementDate < @EndDate
                      AND l.DisbursementDate IS NOT NULL
                      AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                      AND (l.ReleaseMethod IS NULL OR LTRIM(RTRIM(l.ReleaseMethod)) = '')
                ) AS UnclassifiedReleaseCount,
                COALESCE((
                    SELECT SUM(CONVERT(decimal(38, 2), l.LoanAmount))
                    FROM dbo.Loans AS l
                    WHERE l.DisbursedBy = @CashierUserId
                      AND l.DisbursementDate >= @StartDate
                      AND l.DisbursementDate < @EndDate
                      AND l.DisbursementDate IS NOT NULL
                      AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                      AND (l.ReleaseMethod IS NULL OR LTRIM(RTRIM(l.ReleaseMethod)) = '')
                ), CONVERT(decimal(38, 2), 0)) AS UnclassifiedReleaseAmount;

            SELECT
                COALESCE(NULLIF(LTRIM(RTRIM(p.PaymentMethod)), ''), 'Not recorded') AS Method,
                COUNT(*) AS PaymentCount,
                SUM(CONVERT(decimal(38, 2), p.PaymentAmount)) AS CollectionAmount
            FROM dbo.Payments AS p
            WHERE p.ProcessedBy = @CashierUserId
              AND p.PaymentDate >= @StartDate
              AND p.PaymentDate < @EndDate
            GROUP BY COALESCE(NULLIF(LTRIM(RTRIM(p.PaymentMethod)), ''), 'Not recorded')
            ORDER BY Method;

            SELECT
                COALESCE(NULLIF(LTRIM(RTRIM(l.ReleaseMethod)), ''), 'Loan release method not recorded') AS Method,
                COUNT(*) AS ReleasedLoanCount,
                COALESCE(SUM(CONVERT(decimal(38, 2), l.LoanAmount)),
                    CONVERT(decimal(38, 2), 0)) AS ReleaseAmount
            FROM dbo.Loans AS l
            WHERE l.DisbursedBy = @CashierUserId
              AND l.DisbursementDate >= @StartDate
              AND l.DisbursementDate < @EndDate
              AND l.DisbursementDate IS NOT NULL
              AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
            GROUP BY COALESCE(NULLIF(LTRIM(RTRIM(l.ReleaseMethod)), ''), 'Loan release method not recorded');
            " + CashierTransactionRepository.RangeQuery;

        public CashierDailyReportSnapshot GetReport(
            int cashierUserId,
            DateTime reportDate)
        {
            if (cashierUserId <= 0)
                throw new ArgumentOutOfRangeException(nameof(cashierUserId));

            CashierDailyReportSnapshot report = new CashierDailyReportSnapshot
            {
                ReportDate = reportDate.Date
            };

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(ReportQuery, connection))
            {
                command.Parameters.Add("@CashierUserId", SqlDbType.Int).Value =
                    cashierUserId;
                command.Parameters.Add("@ReportDate", SqlDbType.Date).Value =
                    reportDate.Date;

                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "The daily cashier report could not be loaded.");
                    }

                    report.TotalCollections = Convert.ToDecimal(reader["TotalCollections"]);
                    report.PaymentCount = Convert.ToInt32(reader["PaymentCount"]);
                    report.TotalReleases = Convert.ToDecimal(reader["TotalReleases"]);
                    report.ReleasedLoanCount = Convert.ToInt32(reader["ReleasedLoanCount"]);
                    report.CashReleaseAmount = Convert.ToDecimal(reader["CashReleaseAmount"]);
                    report.UnclassifiedReleaseCount = Convert.ToInt32(reader["UnclassifiedReleaseCount"]);
                    report.UnclassifiedReleaseAmount = Convert.ToDecimal(reader["UnclassifiedReleaseAmount"]);

                    if (!reader.NextResult())
                        throw new InvalidOperationException("The payment breakdown is unavailable.");

                    while (reader.Read())
                    {
                        report.MethodBreakdown.Add(new CashierDailyReportMethodBreakdown
                        {
                            Method = Convert.ToString(reader["Method"]),
                            PaymentCount = Convert.ToInt32(reader["PaymentCount"]),
                            CollectionAmount = Convert.ToDecimal(reader["CollectionAmount"])
                        });
                    }

                    if (!reader.NextResult())
                        throw new InvalidOperationException("The release breakdown is unavailable.");

                    while (reader.Read())
                    {
                        report.MethodBreakdown.Add(new CashierDailyReportMethodBreakdown
                        {
                            Method = Convert.ToString(reader["Method"]),
                            ReleasedLoanCount = Convert.ToInt32(reader["ReleasedLoanCount"]),
                            ReleaseAmount = Convert.ToDecimal(reader["ReleaseAmount"])
                        });
                    }

                    if (!reader.NextResult())
                        throw new InvalidOperationException("The transaction list is unavailable.");

                    report.Transactions = CashierTransactionRepository.ReadTransactions(reader);
                }
            }

            return report;
        }
    }
}
