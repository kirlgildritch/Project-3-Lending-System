using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class CustomerCreditHistoryRepository : ICustomerCreditHistoryRepository
    {
       
        public List<CustomerCreditHistory> GetByCustomerId(int customerId)
        {
            List<CustomerCreditHistory> records =
                new List<CustomerCreditHistory>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        CreditHistoryId,
                        CustomerId,
                        CreditorName,
                        CreditType,
                        OriginalAmount,
                        OutstandingBalance,
                        CreditLimit,
                        PaymentStatus,
                        AccountStatus,
                        StartDate,
                        Remarks
                    FROM CustomerCreditHistory
                    WHERE CustomerId = @CustomerId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new CustomerCreditHistory
                            {
                                CreditHistoryId = Convert.ToInt32(reader["CreditHistoryId"]),
                                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                                CreditorName = reader["CreditorName"].ToString(),
                                CreditType = reader["CreditType"].ToString(),
                                OriginalAmount = Convert.ToDecimal(reader["OriginalAmount"]),
                                OutstandingBalance = Convert.ToDecimal(reader["OutstandingBalance"]),
                                CreditLimit = reader["CreditLimit"] == DBNull.Value
                                    ? (decimal?)null
                                    : Convert.ToDecimal(reader["CreditLimit"]),
                                PaymentStatus = reader["PaymentStatus"].ToString(),
                                AccountStatus = reader["AccountStatus"].ToString(),
                                StartDate = reader["StartDate"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["StartDate"]),
                                Remarks = reader["Remarks"] == DBNull.Value
                                    ? null
                                    : reader["Remarks"].ToString()
                            });
                        }
                    }
                }
            }

            return records;
        }
    }
}