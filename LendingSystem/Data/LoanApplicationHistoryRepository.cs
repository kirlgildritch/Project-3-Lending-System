
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class LoanApplicationHistoryRepository : ILoanApplicationHistoryRepository
    {
        public List<LoanApplicationHistory> GetByApplicationId(int applicationId)
        {
            var historyList = new List<LoanApplicationHistory>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT HistoryId, ApplicationId, PreviousStatus,
                           NewStatus, Remarks, ChangedAt, ChangedBy
                    FROM LoanApplicationHistory
                    WHERE ApplicationId = @ApplicationId
                    ORDER BY ChangedAt ASC, HistoryId ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", applicationId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            historyList.Add(new LoanApplicationHistory
                            {
                                HistoryId = Convert.ToInt32(reader["HistoryId"]),
                                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                                PreviousStatus = reader["PreviousStatus"] == DBNull.Value
                                    ? null : reader["PreviousStatus"].ToString(),
                                NewStatus = reader["NewStatus"].ToString(),
                                Remarks = reader["Remarks"] == DBNull.Value
                                    ? null : reader["Remarks"].ToString(),
                                ChangedAt = Convert.ToDateTime(reader["ChangedAt"]),
                                ChangedBy = reader["ChangedBy"] == DBNull.Value
                                    ? (int?)null : Convert.ToInt32(reader["ChangedBy"])
                            });
                        }
                    }
                }
            }

            return historyList;
        }

        public int Add(LoanApplicationHistory history)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO LoanApplicationHistory
                    (
                        ApplicationId,
                        PreviousStatus,
                        NewStatus,
                        Remarks,
                        ChangedBy
                    )
                    OUTPUT INSERTED.HistoryId, INSERTED.ChangedAt
                    VALUES
                    (
                        @ApplicationId,
                        @PreviousStatus,
                        @NewStatus,
                        @Remarks,
                        @ChangedBy
                    )";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", history.ApplicationId);

                    command.Parameters.AddWithValue(
                        "@PreviousStatus",
                        (object)history.PreviousStatus ?? DBNull.Value);

                    command.Parameters.AddWithValue("@NewStatus", history.NewStatus);

                    command.Parameters.AddWithValue(
                        "@Remarks",
                        (object)history.Remarks ?? DBNull.Value);

                    command.Parameters.AddWithValue(
                        "@ChangedBy",
                        (object)history.ChangedBy ?? DBNull.Value);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            history.HistoryId = Convert.ToInt32(reader["HistoryId"]);
                            history.ChangedAt = Convert.ToDateTime(reader["ChangedAt"]);

                            return history.HistoryId;
                        }
                    }
                }
            }

            throw new InvalidOperationException(
                "Failed to record loan application history.");
        }
    }
}
