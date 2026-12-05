using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class PaymentScheduleRepository : IPaymentScheduleRepository
    {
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
    }
}