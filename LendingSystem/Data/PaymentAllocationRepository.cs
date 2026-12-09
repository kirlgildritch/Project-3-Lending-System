using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class PaymentAllocationRepository : IPaymentAllocationRepository
    {
        public void InsertMany(
            SqlConnection connection,
            SqlTransaction transaction,
            IReadOnlyList<PaymentAllocation> allocations)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (allocations == null)
                throw new ArgumentNullException(nameof(allocations));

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

            if (allocations.Count == 0)
                return;

            for (int index = 0; index < allocations.Count; index++)
            {
                if (allocations[index] == null)
                {
                    throw new ArgumentException(
                        "The allocation list cannot contain null entries.",
                        nameof(allocations));
                }
            }

            const string query = @"
                INSERT INTO dbo.PaymentAllocations
                (
                    PaymentId,
                    ScheduleId,
                    ServiceChargePaid,
                    InterestPaid,
                    PrincipalPaid,
                    AllocationAmount
                )
                VALUES
                (
                    @PaymentId,
                    @ScheduleId,
                    @ServiceChargePaid,
                    @InterestPaid,
                    @PrincipalPaid,
                    @AllocationAmount
                );";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@PaymentId", SqlDbType.Int);
                command.Parameters.Add("@ScheduleId", SqlDbType.Int);
                AddDecimalParameter(command, "@ServiceChargePaid");
                AddDecimalParameter(command, "@InterestPaid");
                AddDecimalParameter(command, "@PrincipalPaid");
                AddDecimalParameter(command, "@AllocationAmount");

                for (int index = 0; index < allocations.Count; index++)
                {
                    PaymentAllocation allocation = allocations[index];

                    command.Parameters["@PaymentId"].Value = allocation.PaymentId;
                    command.Parameters["@ScheduleId"].Value = allocation.ScheduleId;
                    command.Parameters["@ServiceChargePaid"].Value = allocation.ServiceChargePaid;
                    command.Parameters["@InterestPaid"].Value = allocation.InterestPaid;
                    command.Parameters["@PrincipalPaid"].Value = allocation.PrincipalPaid;
                    command.Parameters["@AllocationAmount"].Value = allocation.AllocationAmount;

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<PaymentAllocation> GetByPaymentId(int paymentId)
        {
            List<PaymentAllocation> allocations = new List<PaymentAllocation>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                const string query = @"
                    SELECT
                        AllocationId,
                        PaymentId,
                        ScheduleId,
                        ServiceChargePaid,
                        InterestPaid,
                        PrincipalPaid,
                        AllocationAmount
                    FROM dbo.PaymentAllocations
                    WHERE PaymentId = @PaymentId
                    ORDER BY AllocationId ASC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@PaymentId", SqlDbType.Int).Value = paymentId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            allocations.Add(new PaymentAllocation
                            {
                                AllocationId = Convert.ToInt32(reader["AllocationId"]),
                                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                                ScheduleId = Convert.ToInt32(reader["ScheduleId"]),
                                ServiceChargePaid = Convert.ToDecimal(reader["ServiceChargePaid"]),
                                InterestPaid = Convert.ToDecimal(reader["InterestPaid"]),
                                PrincipalPaid = Convert.ToDecimal(reader["PrincipalPaid"]),
                                AllocationAmount = Convert.ToDecimal(reader["AllocationAmount"])
                            });
                        }
                    }
                }
            }

            return allocations;
        }

        public List<PaymentAllocation> GetByLoanId(int loanId)
        {
            if (loanId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(loanId), "Loan ID must be greater than zero.");
            }

            List<PaymentAllocation> allocations = new List<PaymentAllocation>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                const string query = @"
                    SELECT
                        pa.AllocationId,
                        pa.PaymentId,
                        pa.ScheduleId,
                        pa.ServiceChargePaid,
                        pa.InterestPaid,
                        pa.PrincipalPaid,
                        pa.AllocationAmount,
                        p.LoanId AS PaymentLoanId,
                        ps.LoanId AS ScheduleLoanId
                    FROM dbo.PaymentAllocations AS pa
                    INNER JOIN dbo.PaymentSchedules AS ps
                        ON ps.ScheduleId = pa.ScheduleId
                    INNER JOIN dbo.Payments AS p
                        ON p.PaymentId = pa.PaymentId
                    WHERE ps.LoanId = @LoanId
                    ORDER BY pa.ScheduleId ASC, pa.AllocationId ASC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int paymentLoanId = Convert.ToInt32(reader["PaymentLoanId"]);
                            int scheduleLoanId = Convert.ToInt32(reader["ScheduleLoanId"]);

                            if (paymentLoanId != scheduleLoanId)
                            {
                                throw new InvalidOperationException(
                                    "A payment allocation links a payment and schedule from different loans.");
                            }

                            allocations.Add(new PaymentAllocation
                            {
                                AllocationId = Convert.ToInt32(reader["AllocationId"]),
                                PaymentId = Convert.ToInt32(reader["PaymentId"]),
                                ScheduleId = Convert.ToInt32(reader["ScheduleId"]),
                                ServiceChargePaid = Convert.ToDecimal(reader["ServiceChargePaid"]),
                                InterestPaid = Convert.ToDecimal(reader["InterestPaid"]),
                                PrincipalPaid = Convert.ToDecimal(reader["PrincipalPaid"]),
                                AllocationAmount = Convert.ToDecimal(reader["AllocationAmount"])
                            });
                        }
                    }
                }
            }

            return allocations;
        }

        public List<PaymentAllocation> GetByLoanId(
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

            List<PaymentAllocation> allocations = new List<PaymentAllocation>();

            const string query = @"
                SELECT
                    pa.AllocationId,
                    pa.PaymentId,
                    pa.ScheduleId,
                    pa.ServiceChargePaid,
                    pa.InterestPaid,
                    pa.PrincipalPaid,
                    pa.AllocationAmount,
                    p.LoanId AS PaymentLoanId,
                    ps.LoanId AS ScheduleLoanId
                FROM dbo.PaymentAllocations AS pa WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.PaymentSchedules AS ps
                    ON ps.ScheduleId = pa.ScheduleId
                INNER JOIN dbo.Payments AS p
                    ON p.PaymentId = pa.PaymentId
                WHERE ps.LoanId = @LoanId
                ORDER BY pa.ScheduleId ASC, pa.AllocationId ASC;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int paymentLoanId = Convert.ToInt32(reader["PaymentLoanId"]);
                        int scheduleLoanId = Convert.ToInt32(reader["ScheduleLoanId"]);

                        if (paymentLoanId != scheduleLoanId)
                        {
                            throw new InvalidOperationException(
                                "A payment allocation links a payment and schedule from different loans.");
                        }

                        allocations.Add(new PaymentAllocation
                        {
                            AllocationId = Convert.ToInt32(reader["AllocationId"]),
                            PaymentId = Convert.ToInt32(reader["PaymentId"]),
                            ScheduleId = Convert.ToInt32(reader["ScheduleId"]),
                            ServiceChargePaid = Convert.ToDecimal(reader["ServiceChargePaid"]),
                            InterestPaid = Convert.ToDecimal(reader["InterestPaid"]),
                            PrincipalPaid = Convert.ToDecimal(reader["PrincipalPaid"]),
                            AllocationAmount = Convert.ToDecimal(reader["AllocationAmount"])
                        });
                    }
                }
            }

            return allocations;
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
