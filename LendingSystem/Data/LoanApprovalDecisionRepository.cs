using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using System;
namespace LendingSystem.Data
{
    public class LoanApprovalDecisionRepository : ILoanApprovalDecisionRepository
    {
        public List<LoanApprovalDecision> GetByApplicationId(int applicationId)
        {
            List<LoanApprovalDecision> decisions = new List<LoanApprovalDecision>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                   SELECT
                    ApprovalDecisionId,
                    ApplicationId,
                    ApprovalLevel,
                    ApproverId,
                    Decision,
                    ApprovedAmount,
                    IsOverride,
                    Remarks,
                    DecidedAt
                FROM LoanApprovalDecisions
                    WHERE ApplicationId = @ApplicationId
                    ORDER BY
                    ApprovalLevel ASC,
                    DecidedAt ASC,
                    ApprovalDecisionId ASC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", applicationId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            decisions.Add(new LoanApprovalDecision
                            {
                                ApprovalDecisionId = reader.GetInt32(0),
                                ApplicationId = reader.GetInt32(1),
                                ApprovalLevel = reader.GetInt32(2),
                                ApproverId = reader.GetInt32(3),
                                Decision = reader.GetString(4),
                                ApprovedAmount = reader.IsDBNull(5)
                                    ? (decimal?)null
                                    : reader.GetDecimal(5),
                                IsOverride = Convert.ToBoolean(reader["IsOverride"]),
                                Remarks = reader.IsDBNull(6)
                                    ? null
                                    : reader.GetString(6),
                                DecidedAt = reader.GetDateTime(7)
                            });
                        }
                    }
                }
            }

            return decisions;
        }

        public int Add(LoanApprovalDecision decision)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO LoanApprovalDecisions
                    (
                        ApplicationId,
                        ApprovalLevel,
                        ApproverId,
                        Decision,
                        ApprovedAmount,
                        IsOverride,
                        Remarks
                    )
                    OUTPUT INSERTED.ApprovalDecisionId
                    VALUES
                    (
                        @ApplicationId,
                        @ApprovalLevel,
                        @ApproverId,
                        @Decision,
                        @ApprovedAmount,
                        @IsOverride,
                        @Remarks
                    );";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", decision.ApplicationId);
                    command.Parameters.AddWithValue("@ApprovalLevel", decision.ApprovalLevel);
                    command.Parameters.AddWithValue("@ApproverId", decision.ApproverId);
                    command.Parameters.AddWithValue("@Decision", decision.Decision);

                    command.Parameters.AddWithValue(
                        "@ApprovedAmount",
                        decision.ApprovedAmount.HasValue
                            ? (object)decision.ApprovedAmount.Value
                            : DBNull.Value);

                    command.Parameters.Add("@IsOverride", SqlDbType.Bit).Value = decision.IsOverride;
      

                    command.Parameters.AddWithValue(
                        "@Remarks",
                        string.IsNullOrWhiteSpace(decision.Remarks)
                            ? (object)DBNull.Value
                            : decision.Remarks);

                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }
    }
}