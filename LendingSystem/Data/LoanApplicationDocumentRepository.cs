using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    public class LoanApplicationDocumentRepository : ILoanApplicationDocumentRepository
    {
        public List<LoanApplicationDocument> GetByApplicationId(int applicationId)
{
    List<LoanApplicationDocument> documents = new List<LoanApplicationDocument>();

    using (SqlConnection connection = DatabaseConnection.GetConnection())
    {
                string query = @"
                    SELECT
                        lad.LoanApplicationDocumentId,
                        lad.ApplicationId,
                        lad.LoanProductDocumentId,
                        lpd.DocumentName,
                        lad.IsSubmitted,
                        lad.SubmittedAt,
                        lad.Remarks
                    FROM LoanApplicationDocuments lad
                    INNER JOIN LoanProductDocuments lpd
                        ON lad.LoanProductDocumentId = lpd.LoanProductDocumentId
                    WHERE lad.ApplicationId = @ApplicationId
                    ORDER BY lpd.DocumentName";

                using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;

            connection.Open();

            using (SqlDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    LoanApplicationDocument document = new LoanApplicationDocument
                    {
                        LoanApplicationDocumentId = Convert.ToInt32(reader["LoanApplicationDocumentId"]),
                        ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                        LoanProductDocumentId = Convert.ToInt32(reader["LoanProductDocumentId"]),
                        DocumentName = reader["DocumentName"].ToString(),
                        IsSubmitted = Convert.ToBoolean(reader["IsSubmitted"]),
                        SubmittedAt = reader["SubmittedAt"] == DBNull.Value
                            ? (DateTime?)null
                            : Convert.ToDateTime(reader["SubmittedAt"]),
                        Remarks = reader["Remarks"] == DBNull.Value
                            ? null
                            : reader["Remarks"].ToString()
                    };

                    documents.Add(document);
                }
            }
        }
    }

    return documents;
}

public void Add(LoanApplicationDocument document)
{
    using (SqlConnection connection = DatabaseConnection.GetConnection())
    {
        string query = @"
            INSERT INTO LoanApplicationDocuments
                (ApplicationId, LoanProductDocumentId, IsSubmitted, SubmittedAt, Remarks)
            VALUES
                (@ApplicationId, @LoanProductDocumentId, @IsSubmitted, @SubmittedAt, @Remarks)";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = document.ApplicationId;
            command.Parameters.Add("@LoanProductDocumentId", SqlDbType.Int).Value = document.LoanProductDocumentId;
            command.Parameters.Add("@IsSubmitted", SqlDbType.Bit).Value = document.IsSubmitted;

            command.Parameters.Add("@SubmittedAt", SqlDbType.DateTime2).Value =
                (object)document.SubmittedAt ?? DBNull.Value;

            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 255).Value =
                (object)document.Remarks ?? DBNull.Value;

            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}
public void Update(LoanApplicationDocument document)
{
    using (SqlConnection connection = DatabaseConnection.GetConnection())
    {
        string query = @"
            UPDATE LoanApplicationDocuments
            SET
                IsSubmitted = @IsSubmitted,
                SubmittedAt = @SubmittedAt,
                Remarks = @Remarks
            WHERE LoanApplicationDocumentId = @LoanApplicationDocumentId";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@IsSubmitted", SqlDbType.Bit).Value = document.IsSubmitted;

            command.Parameters.Add("@SubmittedAt", SqlDbType.DateTime2).Value =
                (object)document.SubmittedAt ?? DBNull.Value;

            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 255).Value =
                (object)document.Remarks ?? DBNull.Value;

            command.Parameters.Add("@LoanApplicationDocumentId", SqlDbType.Int).Value =
                document.LoanApplicationDocumentId;

            connection.Open();
            command.ExecuteNonQuery();
        }
        
    }
}
public void Delete(int loanApplicationDocumentId)
{
    using (SqlConnection connection = DatabaseConnection.GetConnection())
    {
        string query = @"
            DELETE FROM LoanApplicationDocuments
            WHERE LoanApplicationDocumentId = @LoanApplicationDocumentId";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@LoanApplicationDocumentId", SqlDbType.Int).Value =
                loanApplicationDocumentId;

            connection.Open();
            command.ExecuteNonQuery();
        }
    }
}
    }
}