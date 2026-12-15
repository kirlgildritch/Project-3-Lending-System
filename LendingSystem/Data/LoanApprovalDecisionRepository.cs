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

        public List<LoanApprovalHistoryItem> GetAllHistory()
        {
            List<LoanApprovalHistoryItem> history =
                new List<LoanApprovalHistoryItem>();

            const string query = @"
                SELECT
                    d.ApprovalDecisionId,
                    d.ApplicationId,
                    c.Fullname AS CustomerName,
                    lp.ProductName AS LoanProductName,
                    la.RequestedAmount,
                    d.ApprovalLevel,
                    d.Decision,
                    d.ApprovedAmount,
                    COALESCE(u.FullName, N'User #' + CONVERT(nvarchar(12), d.ApproverId)) AS ApproverName,
                    d.DecidedAt,
                    d.IsOverride
                FROM dbo.LoanApprovalDecisions d
                INNER JOIN dbo.LoanApplications la
                    ON la.ApplicationId = d.ApplicationId
                INNER JOIN dbo.Customers c
                    ON c.CustomerId = la.CustomerId
                INNER JOIN dbo.LoanProductTerms lpt
                    ON lpt.LoanProductTermId = la.LoanProductTermId
                INNER JOIN dbo.LoanProducts lp
                    ON lp.LoanProductId = lpt.LoanProductId
                LEFT JOIN dbo.Users u
                    ON u.UserId = d.ApproverId
                ORDER BY d.DecidedAt DESC, d.ApprovalDecisionId DESC;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        history.Add(new LoanApprovalHistoryItem
                        {
                            ApprovalDecisionId = reader.GetInt32(0),
                            ApplicationId = reader.GetInt32(1),
                            CustomerName = reader.GetString(2),
                            LoanProductName = reader.GetString(3),
                            RequestedAmount = reader.GetDecimal(4),
                            ApprovalLevel = reader.GetInt32(5),
                            Decision = reader.GetString(6),
                            ApprovedAmount = reader.IsDBNull(7)
                                ? (decimal?)null
                                : reader.GetDecimal(7),
                            ApproverName = reader.GetString(8),
                            DecidedAt = reader.GetDateTime(9),
                            IsOverride = reader.GetBoolean(10)
                        });
                    }
                }
            }

            return history;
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

                    return AuditWriter.Decision.Insert(command, "Record decision");
                }
            }
        }
    }
}
