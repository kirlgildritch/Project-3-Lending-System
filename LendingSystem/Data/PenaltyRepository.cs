using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class PenaltyRepository : IPenaltyRepository
    {
        public List<int> GetActiveLoanIds(SqlConnection connection)
        {
            ValidateOpenConnection(connection);

            const string query = @"
                SELECT LoanId
                FROM dbo.Loans
                WHERE LoanStatus = N'Active'
                ORDER BY LoanId ASC;";

            List<int> loanIds = new List<int>();
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    loanIds.Add(Convert.ToInt32(reader["LoanId"]));
            }

            return loanIds;
        }

        public List<int> GetEligibleActiveLoanIds(SqlConnection connection)
        {
            ValidateOpenConnection(connection);

            const string query = @"
                SELECT l.LoanId
                FROM dbo.Loans AS l
                WHERE l.LoanStatus = N'Active'
                  AND l.PenaltyRate IS NOT NULL
                  AND l.GracePeriodDays IS NOT NULL
                  AND EXISTS (
                      SELECT 1
                      FROM dbo.PaymentSchedules AS ps
                      WHERE ps.LoanId = l.LoanId
                  )
                ORDER BY l.LoanId ASC;";

            List<int> loanIds = new List<int>();
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                    loanIds.Add(Convert.ToInt32(reader["LoanId"]));
            }

            return loanIds;
        }

        public List<PaymentSchedule> GetSchedulesByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId)
        {
            ValidateTransaction(connection, transaction);
            ValidatePositiveId(loanId, nameof(loanId));

            const string query = @"
                SELECT
                    ScheduleId,
                    LoanId,
                    InstallmentNumber,
                    DueDate,
                    PrincipalDue,
                    InterestDue,
                    ServiceChargeDue,
                    TotalDue,
                    AmountPaid,
                    PaymentStatus,
                    PaidDate
                FROM dbo.PaymentSchedules WITH (UPDLOCK, HOLDLOCK)
                WHERE LoanId = @LoanId
                ORDER BY DueDate ASC, InstallmentNumber ASC, ScheduleId ASC;";

            List<PaymentSchedule> schedules = new List<PaymentSchedule>();
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        schedules.Add(new PaymentSchedule
                        {
                            ScheduleId = Convert.ToInt32(reader["ScheduleId"]),
                            LoanId = Convert.ToInt32(reader["LoanId"]),
                            InstallmentNumber = Convert.ToInt32(reader["InstallmentNumber"]),
                            DueDate = Convert.ToDateTime(reader["DueDate"]),
                            PrincipalDue = Convert.ToDecimal(reader["PrincipalDue"]),
                            InterestDue = Convert.ToDecimal(reader["InterestDue"]),
                            ServiceChargeDue = Convert.ToDecimal(reader["ServiceChargeDue"]),
                            TotalDue = Convert.ToDecimal(reader["TotalDue"]),
                            AmountPaid = Convert.ToDecimal(reader["AmountPaid"]),
                            PaymentStatus = Convert.ToString(reader["PaymentStatus"]),
                            PaidDate = reader["PaidDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["PaidDate"])
                        });
                    }
                }
            }

            return schedules;
        }

        public List<PenaltyAllocationHistoryItem> GetAllocationHistoryByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId)
        {
            ValidateTransaction(connection, transaction);
            ValidatePositiveId(loanId, nameof(loanId));

            const string query = @"
                SELECT
                    pa.PaymentId,
                    ps.LoanId AS ScheduleLoanId,
                    ps.ScheduleId,
                    p.PaymentDate,
                    pa.ServiceChargePaid,
                    pa.InterestPaid,
                    pa.PrincipalPaid,
                    pa.AllocationAmount,
                    p.LoanId AS PaymentLoanId
                FROM dbo.PaymentAllocations AS pa WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.Payments AS p WITH (UPDLOCK, HOLDLOCK)
                    ON p.PaymentId = pa.PaymentId
                INNER JOIN dbo.PaymentSchedules AS ps WITH (UPDLOCK, HOLDLOCK)
                    ON ps.ScheduleId = pa.ScheduleId
                WHERE p.LoanId = @LoanId OR ps.LoanId = @LoanId
                ORDER BY p.PaymentDate ASC, pa.PaymentId ASC, ps.ScheduleId ASC, pa.AllocationId ASC;";

            List<PenaltyAllocationHistoryItem> history =
                new List<PenaltyAllocationHistoryItem>();
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int scheduleLoanId = Convert.ToInt32(reader["ScheduleLoanId"]);

                        history.Add(new PenaltyAllocationHistoryItem
                        {
                            PaymentId = Convert.ToInt32(reader["PaymentId"]),
                            LoanId = scheduleLoanId,
                            PaymentLoanId = Convert.ToInt32(reader["PaymentLoanId"]),
                            ScheduleId = Convert.ToInt32(reader["ScheduleId"]),
                            PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                            ServiceChargePaid = Convert.ToDecimal(reader["ServiceChargePaid"]),
                            InterestPaid = Convert.ToDecimal(reader["InterestPaid"]),
                            PrincipalPaid = Convert.ToDecimal(reader["PrincipalPaid"]),
                            AllocationAmount = Convert.ToDecimal(reader["AllocationAmount"])
                        });
                    }
                }
            }

            return history;
        }

        // These interface members are intentionally unavailable until their implementation step.
        public List<Penalty> GetByScheduleId(
            SqlConnection connection,
            SqlTransaction transaction,
            int scheduleId)
        {
            ValidateTransaction(connection, transaction);
            ValidatePositiveId(scheduleId, nameof(scheduleId));

            const string query = @"
                SELECT
                    PenaltyId,
                    LoanId,
                    ScheduleId,
                    PenaltyAmount,
                    PenaltyDate,
                    IsPaid,
                    PaidDate,
                    Remarks
                FROM dbo.Penalties WITH (UPDLOCK, HOLDLOCK)
                WHERE ScheduleId = @ScheduleId
                ORDER BY PenaltyDate ASC, PenaltyId ASC;";

            List<Penalty> penalties = new List<Penalty>();
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@ScheduleId", SqlDbType.Int).Value = scheduleId;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        penalties.Add(new Penalty
                        {
                            PenaltyId = Convert.ToInt32(reader["PenaltyId"]),
                            LoanId = Convert.ToInt32(reader["LoanId"]),
                            ScheduleId = reader["ScheduleId"] == DBNull.Value
                                ? (int?)null
                                : Convert.ToInt32(reader["ScheduleId"]),
                            PenaltyAmount = Convert.ToDecimal(reader["PenaltyAmount"]),
                            PenaltyDate = Convert.ToDateTime(reader["PenaltyDate"]),
                            IsPaid = Convert.ToBoolean(reader["IsPaid"]),
                            PaidDate = reader["PaidDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["PaidDate"]),
                            Remarks = reader["Remarks"] == DBNull.Value
                                ? null
                                : Convert.ToString(reader["Remarks"])
                        });
                    }
                }
            }

            return penalties;
        }

        public int Insert(
            SqlConnection connection,
            SqlTransaction transaction,
            Penalty penalty)
        {
            ValidateTransaction(connection, transaction);

            if (penalty == null)
                throw new ArgumentNullException(nameof(penalty));
            if (penalty.LoanId <= 0)
                throw new ArgumentOutOfRangeException(nameof(penalty), "Loan ID must be greater than zero.");
            if (!penalty.ScheduleId.HasValue || penalty.ScheduleId.Value <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(penalty), "Schedule ID must be present and greater than zero.");
            }
            if (penalty.PenaltyAmount <= 0m ||
                penalty.PenaltyAmount != decimal.Round(penalty.PenaltyAmount, 2) ||
                penalty.PenaltyAmount > 9999999999999999.99m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(penalty),
                    "Penalty amount must be positive, have no more than two decimal places, and fit SQL decimal(18,2).");
            }
            if (penalty.PenaltyDate == DateTime.MinValue)
                throw new ArgumentOutOfRangeException(nameof(penalty), "Penalty date must be valid.");

            const string query = @"
                INSERT INTO dbo.Penalties
                (
                    LoanId,
                    ScheduleId,
                    PenaltyAmount,
                    PenaltyDate,
                    IsPaid,
                    PaidDate,
                    Remarks
                )
                OUTPUT INSERTED.PenaltyId
                VALUES
                (
                    @LoanId,
                    @ScheduleId,
                    @PenaltyAmount,
                    @PenaltyDate,
                    @IsPaid,
                    @PaidDate,
                    @Remarks
                );";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = penalty.LoanId;
                command.Parameters.Add("@ScheduleId", SqlDbType.Int).Value = penalty.ScheduleId.Value;

                SqlParameter amountParameter = command.Parameters.Add(
                    "@PenaltyAmount", SqlDbType.Decimal);
                amountParameter.Precision = 18;
                amountParameter.Scale = 2;
                amountParameter.Value = penalty.PenaltyAmount;

                command.Parameters.Add("@PenaltyDate", SqlDbType.Date).Value = penalty.PenaltyDate.Date;
                command.Parameters.Add("@IsPaid", SqlDbType.Bit).Value = penalty.IsPaid;
                command.Parameters.Add("@PaidDate", SqlDbType.DateTime2).Value =
                    (object)penalty.PaidDate ?? DBNull.Value;
                command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 255).Value =
                    (object)penalty.Remarks ?? DBNull.Value;

                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void ValidateTransaction(
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));
            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));
            ValidateOpenConnection(connection);
            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }
        }

        private static void ValidateOpenConnection(SqlConnection connection)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));
            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }
        }

        private static void ValidatePositiveId(int id, string parameterName)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(parameterName, "ID must be greater than zero.");
        }
    }
}
