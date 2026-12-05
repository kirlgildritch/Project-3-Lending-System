
using System;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class CreditScoreRepository : ICreditScoreRepository
    {
        public CreditScore GetByCustomerId(int customerId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT TOP 1 *
                    FROM CreditScores
                    WHERE CustomerId = @CustomerId
                    ORDER BY AssessmentDate DESC, CreditScoreId DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", customerId);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new CreditScore
                            {
                                CreditScoreId = Convert.ToInt32(reader["CreditScoreId"]),
                                CustomerId = Convert.ToInt32(reader["CustomerId"]),

                                CreditScoreValue = ReadNullableInt(reader, "CreditScore"),

                                AssessmentDate = Convert.ToDateTime(reader["AssessmentDate"]),

                                PaymentHistoryScore = ReadNullableInt(reader, "PaymentHistoryScore"),

                                CreditUtilizationScore = ReadNullableInt(reader, "CreditUtilizationScore"),

                                CreditHistoryLengthScore = ReadNullableInt(reader, "CreditHistoryLengthScore"),

                                IncomeStabilityScore = ReadNullableInt(reader, "IncomeStabilityScore"),

                                Remarks = reader["Remarks"] == DBNull.Value
                                    ? null
                                    : reader["Remarks"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        public int Add(CreditScore creditScore)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO CreditScores
                    (
                        CustomerId,
                        CreditScore,
                        AssessmentDate,
                        PaymentHistoryScore,
                        CreditUtilizationScore,
                        CreditHistoryLengthScore,
                        IncomeStabilityScore,
                        Remarks
                    )
                    VALUES
                    (
                        @CustomerId,
                        @CreditScore,
                        @AssessmentDate,
                        @PaymentHistoryScore,
                        @CreditUtilizationScore,
                        @CreditHistoryLengthScore,
                        @IncomeStabilityScore,
                        @Remarks
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CustomerId", creditScore.CustomerId);

                    command.Parameters.AddWithValue("@CreditScore",
                        (object)creditScore.CreditScoreValue ?? DBNull.Value);

                    command.Parameters.AddWithValue("@AssessmentDate", creditScore.AssessmentDate);

                    command.Parameters.AddWithValue("@PaymentHistoryScore",
                        (object)creditScore.PaymentHistoryScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@CreditUtilizationScore",
                        (object)creditScore.CreditUtilizationScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@CreditHistoryLengthScore",
                        (object)creditScore.CreditHistoryLengthScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@IncomeStabilityScore",
                        (object)creditScore.IncomeStabilityScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@Remarks",
                        (object)creditScore.Remarks ?? DBNull.Value);

                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public bool Update(CreditScore creditScore)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE CreditScores
                    SET
                        CustomerId = @CustomerId,
                        CreditScore = @CreditScore,
                        AssessmentDate = @AssessmentDate,
                        PaymentHistoryScore = @PaymentHistoryScore,
                        CreditUtilizationScore = @CreditUtilizationScore,
                        CreditHistoryLengthScore = @CreditHistoryLengthScore,
                        IncomeStabilityScore = @IncomeStabilityScore,
                        Remarks = @Remarks
                    WHERE CreditScoreId = @CreditScoreId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CreditScoreId", creditScore.CreditScoreId);

                    command.Parameters.AddWithValue("@CustomerId", creditScore.CustomerId);

                    command.Parameters.AddWithValue("@CreditScore",
                        (object)creditScore.CreditScoreValue ?? DBNull.Value);

                    command.Parameters.AddWithValue("@AssessmentDate", creditScore.AssessmentDate);

                    command.Parameters.AddWithValue("@PaymentHistoryScore",
                        (object)creditScore.PaymentHistoryScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@CreditUtilizationScore",
                        (object)creditScore.CreditUtilizationScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@CreditHistoryLengthScore",
                        (object)creditScore.CreditHistoryLengthScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@IncomeStabilityScore",
                        (object)creditScore.IncomeStabilityScore ?? DBNull.Value);

                    command.Parameters.AddWithValue("@Remarks",
                        (object)creditScore.Remarks ?? DBNull.Value);

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private static int? ReadNullableInt(SqlDataReader reader, string columnName)
        {
            return reader[columnName] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader[columnName]);
        }
    }
}
