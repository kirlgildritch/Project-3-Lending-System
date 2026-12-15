using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class PaymentRepository : IPaymentRepository
    {
        private const string PaymentSelectColumns = @"
            PaymentId,
            LoanId,
            PaymentAmount,
            PaymentDate,
            PaymentMethod,
            ReferenceNumber,
            Remarks,
            PrincipalPaid,
            InterestPaid,
            PenaltyPaid,
            ChargesPaid,
            ProcessedBy";

        public int Insert(
            SqlConnection connection,
            SqlTransaction transaction,
            Payment payment)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (payment == null)
                throw new ArgumentNullException(nameof(payment));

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

            const string query = @"
                INSERT INTO Payments
                (
                    LoanId,
                    PaymentAmount,
                    PaymentDate,
                    PaymentMethod,
                    ReferenceNumber,
                    Remarks,
                    PrincipalPaid,
                    InterestPaid,
                    PenaltyPaid,
                    ChargesPaid,
                    ProcessedBy
                )
                OUTPUT INSERTED.PaymentId
                VALUES
                (
                    @LoanId,
                    @PaymentAmount,
                    @PaymentDate,
                    @PaymentMethod,
                    @ReferenceNumber,
                    @Remarks,
                    @PrincipalPaid,
                    @InterestPaid,
                    @PenaltyPaid,
                    @ChargesPaid,
                    @ProcessedBy
                );";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = payment.LoanId;
                AddDecimalParameter(command, "@PaymentAmount", payment.PaymentAmount);

                SqlParameter paymentDateParameter =
                    command.Parameters.Add("@PaymentDate", SqlDbType.DateTime2);
                paymentDateParameter.Scale = 7;
                paymentDateParameter.Value = payment.PaymentDate;

                command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 30).Value =
                    (object)payment.PaymentMethod ?? DBNull.Value;
                command.Parameters.Add("@ReferenceNumber", SqlDbType.NVarChar, 100).Value =
                    (object)payment.ReferenceNumber ?? DBNull.Value;
                command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 255).Value =
                    (object)payment.Remarks ?? DBNull.Value;

                AddDecimalParameter(command, "@PrincipalPaid", payment.PrincipalPaid);
                AddDecimalParameter(command, "@InterestPaid", payment.InterestPaid);
                AddDecimalParameter(command, "@PenaltyPaid", payment.PenaltyPaid);
                AddDecimalParameter(command, "@ChargesPaid", payment.ChargesPaid);

                command.Parameters.Add("@ProcessedBy", SqlDbType.Int).Value =
                    (object)payment.ProcessedBy ?? DBNull.Value;

                object result = command.ExecuteScalar();
                if (result == null || result == DBNull.Value)
                {
                    throw new InvalidOperationException(
                        "The payment record could not be inserted.");
                }

                return Convert.ToInt32(result);
            }
        }

        public Payment GetById(int paymentId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + PaymentSelectColumns + @"
                    FROM Payments
                    WHERE PaymentId = @PaymentId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PaymentId", SqlDbType.Int).Value = paymentId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? ReadPayment(reader) : null;
                    }
                }
            }
        }

        public List<Payment> GetByLoanId(int loanId)
        {
            List<Payment> payments = new List<Payment>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + PaymentSelectColumns + @"
                    FROM Payments
                    WHERE LoanId = @LoanId
                    ORDER BY PaymentDate DESC, PaymentId DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            payments.Add(ReadPayment(reader));
                        }
                    }
                }
            }

            return payments;
        }

        public List<Payment> GetAll()
        {
            List<Payment> payments = new List<Payment>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + PaymentSelectColumns + @"
                    FROM Payments
                    ORDER BY PaymentDate DESC, PaymentId DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            payments.Add(ReadPayment(reader));
                    }
                }
            }

            return payments;
        }

        public decimal GetTotalCollectedAmount()
        {
            const string query = @"
                SELECT COALESCE(
                    SUM(CAST(PaymentAmount AS decimal(38, 2))),
                    CAST(0 AS decimal(38, 2)))
                FROM dbo.Payments;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        public Dictionary<DateTime, decimal> GetMonthlyCollectionTotals(
            DateTime startDate,
            DateTime endDateExclusive)
        {
            if (startDate.Date >= endDateExclusive.Date)
            {
                throw new ArgumentException(
                    "The end date must be later than the start date.",
                    nameof(endDateExclusive));
            }

            const string query = @"
                SELECT
                    YEAR(PaymentDate) AS ReportYear,
                    MONTH(PaymentDate) AS ReportMonth,
                    SUM(CAST(PaymentAmount AS decimal(38, 2))) AS Amount
                FROM dbo.Payments
                WHERE PaymentDate >= @StartDate
                  AND PaymentDate < @EndDateExclusive
                GROUP BY YEAR(PaymentDate), MONTH(PaymentDate)
                ORDER BY ReportYear, ReportMonth;";

            Dictionary<DateTime, decimal> totals = new Dictionary<DateTime, decimal>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date;
                command.Parameters.Add("@EndDateExclusive", SqlDbType.Date).Value = endDateExclusive.Date;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime month = new DateTime(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            1);
                        totals.Add(month, reader.GetDecimal(2));
                    }
                }
            }

            return totals;
        }

        private static Payment ReadPayment(SqlDataReader reader)
        {
            return new Payment
            {
                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                LoanId = Convert.ToInt32(reader["LoanId"]),
                PaymentAmount = Convert.ToDecimal(reader["PaymentAmount"]),
                PaymentDate = Convert.ToDateTime(reader["PaymentDate"]),
                PaymentMethod = reader["PaymentMethod"].ToString(),
                ReferenceNumber = reader["ReferenceNumber"] == DBNull.Value
                    ? null
                    : reader["ReferenceNumber"].ToString(),
                Remarks = reader["Remarks"] == DBNull.Value
                    ? null
                    : reader["Remarks"].ToString(),
                PrincipalPaid = Convert.ToDecimal(reader["PrincipalPaid"]),
                InterestPaid = Convert.ToDecimal(reader["InterestPaid"]),
                PenaltyPaid = Convert.ToDecimal(reader["PenaltyPaid"]),
                ChargesPaid = Convert.ToDecimal(reader["ChargesPaid"]),
                ProcessedBy = reader["ProcessedBy"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["ProcessedBy"])
            };
        }

        private static void AddDecimalParameter(
            SqlCommand command,
            string parameterName,
            decimal value)
        {
            SqlParameter parameter = command.Parameters.Add(
                parameterName,
                SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value;
        }
    }
}
