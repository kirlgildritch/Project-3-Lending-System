using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value =
    applicationId;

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
                                IsOverride = reader.GetBoolean(6),
                                Remarks = reader.IsDBNull(7)
                                    ? null
                                    : reader.GetString(7),
                                DecidedAt = reader.GetDateTime(8)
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
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value =
    decision.ApplicationId;

                    command.Parameters.Add("@ApprovalLevel", SqlDbType.Int).Value =
                        decision.ApprovalLevel;

                    command.Parameters.Add("@ApproverId", SqlDbType.Int).Value =
                        decision.ApproverId;

                    command.Parameters.Add("@Decision", SqlDbType.NVarChar, 30).Value =
                        decision.Decision;

                    SqlParameter amountParameter =
                        command.Parameters.Add("@ApprovedAmount", SqlDbType.Decimal);

                    amountParameter.Precision = 18;
                    amountParameter.Scale = 2;
                    amountParameter.Value = decision.ApprovedAmount.HasValue
                        ? (object)decision.ApprovedAmount.Value
                        : DBNull.Value;

                    command.Parameters.Add("@IsOverride", SqlDbType.Bit).Value =
                        decision.IsOverride;

                    command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 1000).Value =
                        string.IsNullOrWhiteSpace(decision.Remarks)
                            ? (object)DBNull.Value
                            : decision.Remarks;

                    connection.Open();

                    return (int)command.ExecuteScalar();
                }
            }
        }
    }
}