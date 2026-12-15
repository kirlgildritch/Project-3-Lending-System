
using System;
using System.Collections.Generic;
using System.Data;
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
                string query = @"
                    SELECT *
                    FROM LoanEvaluations
                    ORDER BY EvaluatedAt DESC";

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
                        MonthlyIncome,
                        MonthlyExpenses,
                        ExistingMonthlyObligations,
                        ProposedMonthlyPayment,
                        RemainingMonthlyIncome,
                        DebtToIncomeRatio,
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
                        @MonthlyIncome,
                        @MonthlyExpenses,
                        @ExistingMonthlyObligations,
                        @ProposedMonthlyPayment,
                        @RemainingMonthlyIncome,
                        @DebtToIncomeRatio,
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

                    return AuditWriter.Evaluation.Insert(command, "Add evaluation");
                }
            }
        }

        public int AddAndRecordEvaluation(LoanEvaluation evaluation)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string statusQuery = @"
                    SELECT ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId";

                        string previousStatus;

                        using (SqlCommand command = new SqlCommand(
                            statusQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ApplicationId", evaluation.ApplicationId);

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            previousStatus = Convert.ToString(result);
                        }

                        if (previousStatus != "Pending" &&
                            previousStatus != "Under Review")
                        {
                            transaction.Rollback();
                            return 0;
                        }

                        string existingEvaluationQuery = @"
                    SELECT CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM LoanEvaluations
                        WHERE ApplicationId = @ApplicationId
                    )
                    THEN 1 ELSE 0 END";

                        using (SqlCommand command = new SqlCommand(
                            existingEvaluationQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ApplicationId", evaluation.ApplicationId);

                            if (Convert.ToInt32(command.ExecuteScalar()) != 0)
                            {
                                throw new InvalidOperationException(
                                    "This application has already been evaluated.");
                            }
                        }

                        int evaluationId;

                        string insertEvaluationQuery = @"
                    INSERT INTO LoanEvaluations
                    (
                        ApplicationId,
                        CreditScore,
                        ExistingLoanCount,
                        MonthlyIncome,
                        MonthlyExpenses,
                        ExistingMonthlyObligations,
                        ProposedMonthlyPayment,
                        RemainingMonthlyIncome,
                        DebtToIncomeRatio,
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
                        @MonthlyIncome,
                        @MonthlyExpenses,
                        @ExistingMonthlyObligations,
                        @ProposedMonthlyPayment,
                        @RemainingMonthlyIncome,
                        @DebtToIncomeRatio,
                        @EvaluationResult,
                        @EvaluationRemarks,
                        @EvaluatedAt,
                        @EvaluatedBy
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand command = new SqlCommand(
                            insertEvaluationQuery, connection, transaction))
                        {
                            AddParameters(command, evaluation);

                            evaluationId = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        string updateApplicationQuery = @"
                    UPDATE LoanApplications
                    SET
                        ApplicationStatus = 'Under Review',
                        EvaluatedBy = @EvaluatedBy,
                        EvaluatedAt = @EvaluatedAt
                    WHERE ApplicationId = @ApplicationId";

                        using (SqlCommand command = new SqlCommand(
                            updateApplicationQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue(
                                "@ApplicationId", evaluation.ApplicationId);

                            command.Parameters.AddWithValue(
                                "@EvaluatedBy",
                                (object)evaluation.EvaluatedBy ?? DBNull.Value);

                            command.Parameters.AddWithValue(
                                "@EvaluatedAt", evaluation.EvaluatedAt);

                            command.ExecuteNonQuery();
                        }

                        if (previousStatus == "Pending")
                        {
                            string historyQuery = @"
                        INSERT INTO LoanApplicationHistory
                        (
                            ApplicationId,
                            PreviousStatus,
                            NewStatus,
                            Remarks,
                            ChangedAt,
                            ChangedBy
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @PreviousStatus,
                            'Under Review',
                            @Remarks,
                            @ChangedAt,
                            @ChangedBy
                        )";

                            using (SqlCommand command = new SqlCommand(
                                historyQuery, connection, transaction))
                            {
                                command.Parameters.AddWithValue(
                                    "@ApplicationId", evaluation.ApplicationId);

                                command.Parameters.AddWithValue(
                                    "@PreviousStatus", previousStatus);

                                command.Parameters.AddWithValue(
                                    "@Remarks",
                                    "Application evaluated.");

                                command.Parameters.AddWithValue(
                                    "@ChangedAt", evaluation.EvaluatedAt);

                                command.Parameters.AddWithValue(
                                    "@ChangedBy",
                                    (object)evaluation.EvaluatedBy ?? DBNull.Value);

                                command.ExecuteNonQuery();
                            }
                        }

                        AuditWriter.Evaluation.Record(transaction, "Evaluate application", evaluationId);
                        transaction.Commit();

                        return evaluationId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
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
                        MonthlyIncome = @MonthlyIncome,
                        MonthlyExpenses = @MonthlyExpenses,
                        ExistingMonthlyObligations = @ExistingMonthlyObligations,
                        ProposedMonthlyPayment = @ProposedMonthlyPayment,
                        RemainingMonthlyIncome = @RemainingMonthlyIncome,
                        DebtToIncomeRatio = @DebtToIncomeRatio,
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

                    return AuditWriter.Evaluation.Change(command, "Update evaluation", evaluation.EvaluationId) > 0;
                }
            }
        }

        private void AddParameters(SqlCommand command, LoanEvaluation evaluation)
        {
            command.Parameters.AddWithValue(
                "@ApplicationId", evaluation.ApplicationId);

            command.Parameters.AddWithValue(
                "@CreditScore",
                (object)evaluation.CreditScore ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@ExistingLoanCount", evaluation.ExistingLoanCount);

            AddDecimalParameter(command, "@MonthlyIncome", evaluation.MonthlyIncome);
            AddDecimalParameter(command, "@MonthlyExpenses", evaluation.MonthlyExpenses);
            AddDecimalParameter(
                command,
                "@ExistingMonthlyObligations",
                evaluation.ExistingMonthlyObligations);
            AddDecimalParameter(
                command,
                "@ProposedMonthlyPayment",
                evaluation.ProposedMonthlyPayment);
            AddDecimalParameter(
                command,
                "@RemainingMonthlyIncome",
                evaluation.RemainingMonthlyIncome);
            AddDecimalParameter(
                command,
                "@DebtToIncomeRatio",
                evaluation.DebtToIncomeRatio);

            command.Parameters.AddWithValue(
                "@EvaluationResult", evaluation.EvaluationResult);

            command.Parameters.AddWithValue(
                "@EvaluationRemarks",
                (object)evaluation.EvaluationRemarks ?? DBNull.Value);

            command.Parameters.AddWithValue(
                "@EvaluatedAt", evaluation.EvaluatedAt);

            command.Parameters.AddWithValue(
                "@EvaluatedBy",
                (object)evaluation.EvaluatedBy ?? DBNull.Value);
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

                MonthlyIncome = ReadNullableDecimal(reader, "MonthlyIncome"),
                MonthlyExpenses = ReadNullableDecimal(reader, "MonthlyExpenses"),
                ExistingMonthlyObligations = ReadNullableDecimal(
                    reader, "ExistingMonthlyObligations"),
                ProposedMonthlyPayment = ReadNullableDecimal(
                    reader, "ProposedMonthlyPayment"),
                RemainingMonthlyIncome = ReadNullableDecimal(
                    reader, "RemainingMonthlyIncome"),
                DebtToIncomeRatio = ReadNullableDecimal(reader, "DebtToIncomeRatio"),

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

        private static void AddDecimalParameter(
            SqlCommand command,
            string name,
            decimal? value)
        {
            SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value.HasValue ? (object)value.Value : DBNull.Value;
        }

        private static decimal? ReadNullableDecimal(
            SqlDataReader reader,
            string columnName)
        {
            int ordinal;
            try
            {
                ordinal = reader.GetOrdinal(columnName);
            }
            catch (IndexOutOfRangeException)
            {
                return null;
            }

            return reader.IsDBNull(ordinal)
                ? (decimal?)null
                : Convert.ToDecimal(reader.GetValue(ordinal));
        }
    }
}
