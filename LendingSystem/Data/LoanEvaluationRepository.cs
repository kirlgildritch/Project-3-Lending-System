using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class LoanEvaluationRepository : ILoanEvaluationRepository
    {
        public LoanEvaluation GetByApplicationId(int applicationId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                SELECT TOP 1 *
                FROM LoanEvaluations
                WHERE ApplicationId = @ApplicationId
                ORDER BY EvaluatedAt DESC, EvaluationId DESC";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", applicationId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapEvaluation(reader);
                        }
                    }
                }
            }

            return null;
        }

        public List<LoanEvaluation> GetAll()
        {
            List<LoanEvaluation> evaluations = new List<LoanEvaluation>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT * FROM LoanEvaluations ORDER BY EvaluatedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            evaluations.Add(MapEvaluation(reader));
                        }
                    }
                }
            }

            return evaluations;
        }

        public int Add(LoanEvaluation evaluation)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO LoanEvaluations
                    (
                        ApplicationId,
                        CreditScore,
                        ExistingLoanCount,
                        EvaluationResult,
                        EvaluationRemarks,
                        EvaluatedAt,
                        EvaluatedBy
                    )
                    VALUES
                    (
                        @ApplicationId,
                        @CreditScore,
                        @ExistingLoanCount,
                        @EvaluationResult,
                        @EvaluationRemarks,
                        @EvaluatedAt,
                        @EvaluatedBy
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, evaluation);

                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public bool Update(LoanEvaluation evaluation)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE LoanEvaluations
                    SET
                        ApplicationId = @ApplicationId,
                        CreditScore = @CreditScore,
                        ExistingLoanCount = @ExistingLoanCount,
                        EvaluationResult = @EvaluationResult,
                        EvaluationRemarks = @EvaluationRemarks,
                        EvaluatedAt = @EvaluatedAt,
                        EvaluatedBy = @EvaluatedBy
                    WHERE EvaluationId = @EvaluationId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, evaluation);

                    command.Parameters.AddWithValue(
                        "@EvaluationId", evaluation.EvaluationId);

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class LoanEvaluationRepository : ILoanEvaluationRepository
    {
        public LoanEvaluation GetByApplicationId(int applicationId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                SELECT TOP 1 *
                FROM LoanEvaluations
                WHERE ApplicationId = @ApplicationId
                ORDER BY EvaluatedAt DESC, EvaluationId DESC";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ApplicationId", applicationId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return MapEvaluation(reader);
                        }
                    }
                }
            }

            return null;
        }

        public List<LoanEvaluation> GetAll()
        {
            List<LoanEvaluation> evaluations = new List<LoanEvaluation>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT * FROM LoanEvaluations ORDER BY EvaluatedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            evaluations.Add(MapEvaluation(reader));
                        }
                    }
                }
            }

            return evaluations;
        }

        public int Add(LoanEvaluation evaluation)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO LoanEvaluations
                    (
                        ApplicationId,
                        CreditScore,
                        ExistingLoanCount,
                        EvaluationResult,
                        EvaluationRemarks,
                        EvaluatedAt,
                        EvaluatedBy
                    )
                    VALUES
                    (
                        @ApplicationId,
                        @CreditScore,
                        @ExistingLoanCount,
                        @EvaluationResult,
                        @EvaluationRemarks,
                        @EvaluatedAt,
                        @EvaluatedBy
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, evaluation);

                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public bool Update(LoanEvaluation evaluation)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE LoanEvaluations
                    SET
                        ApplicationId = @ApplicationId,
                        CreditScore = @CreditScore,
                        ExistingLoanCount = @ExistingLoanCount,
                        EvaluationResult = @EvaluationResult,
                        EvaluationRemarks = @EvaluationRemarks,
                        EvaluatedAt = @EvaluatedAt,
                        EvaluatedBy = @EvaluatedBy
                    WHERE EvaluationId = @EvaluationId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, evaluation);

                    command.Parameters.AddWithValue(
                        "@EvaluationId", evaluation.EvaluationId);

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private void AddParameters(SqlCommand command, LoanEvaluation evaluation)
        {
            command.Parameters.AddWithValue("@ApplicationId", evaluation.ApplicationId);
            command.Parameters.AddWithValue("@CreditScore", evaluation.CreditScore);
            command.Parameters.AddWithValue("@ExistingLoanCount", evaluation.ExistingLoanCount);
            command.Parameters.AddWithValue("@EvaluationResult", evaluation.EvaluationResult);
            command.Parameters.AddWithValue(
                "@EvaluationRemarks",
                (object)evaluation.EvaluationRemarks ?? DBNull.Value);
            command.Parameters.AddWithValue("@EvaluatedAt", evaluation.EvaluatedAt);
            command.Parameters.AddWithValue("@EvaluatedBy", evaluation.EvaluatedBy);
        }

        private LoanEvaluation MapEvaluation(SqlDataReader reader)
        {
            return new LoanEvaluation
            {
                EvaluationId = Convert.ToInt32(reader["EvaluationId"]),
                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                CreditScore = Convert.ToInt32(reader["CreditScore"]),
                ExistingLoanCount = Convert.ToInt32(reader["ExistingLoanCount"]),
                EvaluationResult = Convert.ToString(reader["EvaluationResult"]),
                EvaluationRemarks = reader["EvaluationRemarks"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["EvaluationRemarks"]),
                EvaluatedAt = Convert.ToDateTime(reader["EvaluatedAt"]),
                EvaluatedBy = Convert.ToInt32(reader["EvaluatedBy"])
            };
        }
    }
}

        private LoanEvaluation MapEvaluation(SqlDataReader reader)
        {
            return new LoanEvaluation
            {
                EvaluationId = Convert.ToInt32(reader["EvaluationId"]),
                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                CreditScore = reader["CreditScore"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["CreditScore"]),
                ExistingLoanCount = Convert.ToInt32(reader["ExistingLoanCount"]),
                EvaluationResult = Convert.ToString(reader["EvaluationResult"]),
                EvaluationRemarks = reader["EvaluationRemarks"] == DBNull.Value
                    ? null
                    : Convert.ToString(reader["EvaluationRemarks"]),
                EvaluatedAt = Convert.ToDateTime(reader["EvaluatedAt"]),
                EvaluatedBy = reader["EvaluatedBy"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["EvaluatedBy"])
            };
        }
    }
}