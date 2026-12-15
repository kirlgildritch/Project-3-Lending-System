using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class LoanApprovalConditionRepository : ILoanApprovalConditionRepository
    {
        public List<LoanApprovalCondition> GetByApplicationId(int applicationId)
        {
            List<LoanApprovalCondition> conditions = new List<LoanApprovalCondition>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM LoanApprovalConditions
                    WHERE ApplicationId = @ApplicationId
                    ORDER BY ConditionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", applicationId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            conditions.Add(MapCondition(reader));
                        }
                    }
                }
            }

            return conditions;
        }

        public int Add(LoanApprovalCondition condition)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO LoanApprovalConditions
                    (
                        ApplicationId,
                        ConditionDescription,
                        IsSatisfied,
                        SatisfiedAt
                    )
                    VALUES
                    (
                        @ApplicationId,
                        @ConditionDescription,
                        @IsSatisfied,
                        @SatisfiedAt
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, condition);

                    connection.Open();

                    return AuditWriter.Condition.Insert(command, "Add condition");
                }
            }
        }

        public bool Update(LoanApprovalCondition condition)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE LoanApprovalConditions
                    SET
                        ApplicationId = @ApplicationId,
                        ConditionDescription = @ConditionDescription,
                        IsSatisfied = @IsSatisfied,
                        SatisfiedAt = @SatisfiedAt
                    WHERE ConditionId = @ConditionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, condition);

                    command.Parameters.AddWithValue(
                        "@ConditionId", condition.ConditionId);

                    connection.Open();

                    return AuditWriter.Condition.Change(command, "Update condition", condition.ConditionId) > 0;
                }
            }
        }

        public bool Delete(int conditionId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    DELETE FROM LoanApprovalConditions
                    WHERE ConditionId = @ConditionId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ConditionId", conditionId);

                    connection.Open();

                    return AuditWriter.Condition.Change(command, "Delete condition", conditionId) > 0;
                }
            }
        }

        private void AddParameters(SqlCommand command, LoanApprovalCondition condition)
        {
            command.Parameters.AddWithValue("@ApplicationId", condition.ApplicationId);
            command.Parameters.AddWithValue(
                "@ConditionDescription", condition.ConditionDescription);
            command.Parameters.AddWithValue("@IsSatisfied", condition.IsSatisfied);
            command.Parameters.AddWithValue(
                "@SatisfiedAt",
                (object)condition.SatisfiedAt ?? DBNull.Value);
        }

        private LoanApprovalCondition MapCondition(SqlDataReader reader)
        {
            return new LoanApprovalCondition
            {
                ConditionId = Convert.ToInt32(reader["ConditionId"]),
                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                ConditionDescription = Convert.ToString(reader["ConditionDescription"]),
                IsSatisfied = Convert.ToBoolean(reader["IsSatisfied"]),
                SatisfiedAt = reader["SatisfiedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["SatisfiedAt"])
            };
        }
    }
}
