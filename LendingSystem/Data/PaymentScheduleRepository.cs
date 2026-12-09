using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class PaymentScheduleRepository : IPaymentScheduleRepository
    {
        public void InsertMany(
            SqlConnection connection,
            SqlTransaction transaction,
            IEnumerable<PaymentSchedule> schedules)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (schedules == null)
                throw new ArgumentNullException(nameof(schedules));

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }

            List<PaymentSchedule> scheduleList = new List<PaymentSchedule>();
            foreach (PaymentSchedule schedule in schedules)
            {
                if (schedule == null)
                {
                    throw new ArgumentException(
                        "The schedule collection cannot contain null entries.",
                        nameof(schedules));
                }

                if (schedule.PaymentStatus == null)
                {
                    throw new ArgumentException(
                        "Payment status cannot be null.",
                        nameof(schedules));
                }

                scheduleList.Add(schedule);
            }

            if (scheduleList.Count == 0)
                return;

            const string query = @"
                INSERT INTO PaymentSchedules
                (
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
                )
                VALUES
                (
                    @LoanId,
                    @InstallmentNumber,
                    @DueDate,
                    @PrincipalDue,
                    @InterestDue,
                    @ServiceChargeDue,
                    @TotalDue,
                    @AmountPaid,
                    @PaymentStatus,
                    @PaidDate
                );";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int);
                command.Parameters.Add("@InstallmentNumber", SqlDbType.Int);
                command.Parameters.Add("@DueDate", SqlDbType.Date);
                AddDecimalParameter(command, "@PrincipalDue");
                AddDecimalParameter(command, "@InterestDue");
                AddDecimalParameter(command, "@ServiceChargeDue");
                AddDecimalParameter(command, "@TotalDue");
                AddDecimalParameter(command, "@AmountPaid");
                command.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 20);
                command.Parameters.Add("@PaidDate", SqlDbType.Date);

                foreach (PaymentSchedule schedule in scheduleList)
                {
                    command.Parameters["@LoanId"].Value = schedule.LoanId;
                    command.Parameters["@InstallmentNumber"].Value = schedule.InstallmentNumber;
                    command.Parameters["@DueDate"].Value = schedule.DueDate.Date;
                    command.Parameters["@PrincipalDue"].Value = schedule.PrincipalDue;
                    command.Parameters["@InterestDue"].Value = schedule.InterestDue;
                    command.Parameters["@ServiceChargeDue"].Value = schedule.ServiceChargeDue;
                    command.Parameters["@TotalDue"].Value = schedule.TotalDue;
                    command.Parameters["@AmountPaid"].Value = schedule.AmountPaid;
                    command.Parameters["@PaymentStatus"].Value = schedule.PaymentStatus;
                    command.Parameters["@PaidDate"].Value = schedule.PaidDate.HasValue
                        ? (object)schedule.PaidDate.Value.Date
                        : DBNull.Value;

                    command.ExecuteNonQuery();
                }
            }
        }

        public int UpdatePaymentProgress(
            SqlConnection connection,
            SqlTransaction transaction,
            int scheduleId,
            decimal amountPaid,
            string paymentStatus,
            DateTime? paidDate)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }

            if (scheduleId <= 0)
                throw new ArgumentException("Invalid schedule ID.", nameof(scheduleId));

            if (paymentStatus == null)
                throw new ArgumentNullException(nameof(paymentStatus));

            const string query = @"
                UPDATE PaymentSchedules
                SET AmountPaid = @AmountPaid,
                    PaymentStatus = @PaymentStatus,
                    PaidDate = @PaidDate
                WHERE ScheduleId = @ScheduleId;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                SqlParameter amountPaidParameter =
                    command.Parameters.Add("@AmountPaid", SqlDbType.Decimal);
                amountPaidParameter.Precision = 18;
                amountPaidParameter.Scale = 2;
                amountPaidParameter.Value = amountPaid;

                command.Parameters.Add("@PaymentStatus", SqlDbType.NVarChar, 20).Value =
                    paymentStatus;
                command.Parameters.Add("@PaidDate", SqlDbType.Date).Value = paidDate.HasValue
                    ? (object)paidDate.Value.Date
                    : DBNull.Value;
                command.Parameters.Add("@ScheduleId", SqlDbType.Int).Value = scheduleId;

                return command.ExecuteNonQuery();
            }
        }

        public List<PaymentSchedule> GetByCustomerId(
            int customerId,
            DateTime startDate,
            DateTime endDate)
        {
            List<PaymentSchedule> schedules =
                new List<PaymentSchedule>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        ps.ScheduleId,
                        ps.LoanId,
                        ps.InstallmentNumber,
                        ps.DueDate,
                        ps.PrincipalDue,
                        ps.InterestDue,
                        ps.ServiceChargeDue,
                        ps.TotalDue,
                        ps.AmountPaid,
                        ps.PaymentStatus,
                        ps.PaidDate
                    FROM PaymentSchedules ps
                    INNER JOIN Loans l
                        ON ps.LoanId = l.LoanId
                    WHERE l.CustomerId = @CustomerId
                        AND ps.DueDate >= @StartDate
                        AND ps.DueDate < @EndDate
                    ORDER BY ps.DueDate ASC;";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@CustomerId", customerId);

                    command.Parameters.AddWithValue(
                        "@StartDate", startDate.Date);

                    command.Parameters.AddWithValue(
                        "@EndDate", endDate.Date);

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            schedules.Add(new PaymentSchedule
                            {
                                ScheduleId = Convert.ToInt32(
                                    reader["ScheduleId"]),

                                LoanId = Convert.ToInt32(
                                    reader["LoanId"]),

                                InstallmentNumber = Convert.ToInt32(
                                    reader["InstallmentNumber"]),

                                DueDate = Convert.ToDateTime(
                                    reader["DueDate"]),

                                PrincipalDue = Convert.ToDecimal(
                                    reader["PrincipalDue"]),

                                InterestDue = Convert.ToDecimal(
                                    reader["InterestDue"]),

                                ServiceChargeDue = Convert.ToDecimal(
                                    reader["ServiceChargeDue"]),

                                TotalDue = Convert.ToDecimal(
                                    reader["TotalDue"]),

                                AmountPaid = Convert.ToDecimal(
                                    reader["AmountPaid"]),

                                PaymentStatus = reader["PaymentStatus"].ToString(),

                                PaidDate = reader["PaidDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["PaidDate"])
                            });
                        }
                    }
                }
            }

            return schedules;
        }

        public List<PaymentSchedule> GetByLoanId(int loanId)
        {
            if (loanId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(loanId), "Loan ID must be greater than zero.");
            }

            List<PaymentSchedule> schedules = new List<PaymentSchedule>();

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
                FROM dbo.PaymentSchedules
                WHERE LoanId = @LoanId
                ORDER BY DueDate ASC, InstallmentNumber ASC, ScheduleId ASC;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                connection.Open();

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
                            PaymentStatus = reader["PaymentStatus"].ToString(),
                            PaidDate = reader["PaidDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["PaidDate"])
                        });
                    }
                }
            }

            return schedules;
        }

        public List<PaymentSchedule> GetByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }

            if (loanId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(loanId), "Loan ID must be greater than zero.");
            }

            List<PaymentSchedule> schedules = new List<PaymentSchedule>();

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
                            PaymentStatus = reader["PaymentStatus"].ToString(),
                            PaidDate = reader["PaidDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["PaidDate"])
                        });
                    }
                }
            }

            return schedules;
        }

        private static void AddDecimalParameter(
            SqlCommand command,
            string parameterName)
        {
            SqlParameter parameter = command.Parameters.Add(
                parameterName,
                SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
        }
    }
}
