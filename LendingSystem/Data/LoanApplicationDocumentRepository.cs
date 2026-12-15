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
                        CASE
                            WHEN lad.DocumentNameSnapshot IS NULL
                                THEN N'Legacy (current product name): ' + lpd.DocumentName
                            ELSE lad.DocumentNameSnapshot
                        END AS DocumentName,
                        lad.IsRequiredSnapshot AS IsRequired,
                        lad.ReviewStatus,
                        lad.IsSubmitted,
                        lad.SubmittedAt,
                        lad.Remarks
                    FROM LoanApplicationDocuments lad
                    INNER JOIN LoanProductDocuments lpd
                        ON lad.LoanProductDocumentId = lpd.LoanProductDocumentId
                    WHERE lad.ApplicationId = @ApplicationId
                    ORDER BY COALESCE(lad.DocumentNameSnapshot, lpd.DocumentName),
                             lad.LoanApplicationDocumentId";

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
                        IsRequired = reader["IsRequired"] == DBNull.Value
                            ? (bool?)null
                            : Convert.ToBoolean(reader["IsRequired"]),
                        ReviewStatus = reader["ReviewStatus"] == DBNull.Value
                            ? (Convert.ToBoolean(reader["IsSubmitted"])
                                ? LoanApplicationDocumentReviewStatuses.Submitted
                                : LoanApplicationDocumentReviewStatuses.NotSubmitted)
                            : reader["ReviewStatus"].ToString(),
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
            INSERT INTO dbo.LoanApplicationDocuments
                (ApplicationId, LoanProductDocumentId, DocumentNameSnapshot,
                 IsRequiredSnapshot, ReviewStatus, IsSubmitted, SubmittedAt, Remarks)
            OUTPUT INSERTED.LoanApplicationDocumentId
            SELECT
                @ApplicationId,
                lpd.LoanProductDocumentId,
                lpd.DocumentName,
                lpd.IsRequired,
                @ReviewStatus,
                @IsSubmitted,
                @SubmittedAt,
                @Remarks
            FROM dbo.LoanProductDocuments lpd
            WHERE lpd.LoanProductDocumentId = @LoanProductDocumentId";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = document.ApplicationId;
            command.Parameters.Add("@LoanProductDocumentId", SqlDbType.Int).Value = document.LoanProductDocumentId;
            command.Parameters.Add("@ReviewStatus", SqlDbType.NVarChar, 30).Value = document.ReviewStatus;
            command.Parameters.Add("@IsSubmitted", SqlDbType.Bit).Value = document.IsSubmitted;

            command.Parameters.Add("@SubmittedAt", SqlDbType.DateTime2).Value =
                (object)document.SubmittedAt ?? DBNull.Value;

            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 255).Value =
                (object)document.Remarks ?? DBNull.Value;

            connection.Open();
            if (AuditWriter.Document.Insert(command, "Add application document") <= 0)
            {
                throw new InvalidOperationException("The loan product document was not found.");
            }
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
                ReviewStatus = @ReviewStatus,
                IsSubmitted = @IsSubmitted,
                SubmittedAt = @SubmittedAt,
                Remarks = @Remarks
            WHERE LoanApplicationDocumentId = @LoanApplicationDocumentId";

        using (SqlCommand command = new SqlCommand(query, connection))
        {
            command.Parameters.Add("@ReviewStatus", SqlDbType.NVarChar, 30).Value = document.ReviewStatus;
            command.Parameters.Add("@IsSubmitted", SqlDbType.Bit).Value = document.IsSubmitted;

            command.Parameters.Add("@SubmittedAt", SqlDbType.DateTime2).Value =
                (object)document.SubmittedAt ?? DBNull.Value;

            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 255).Value =
                (object)document.Remarks ?? DBNull.Value;

            command.Parameters.Add("@LoanApplicationDocumentId", SqlDbType.Int).Value =
                document.LoanApplicationDocumentId;

            connection.Open();
            AuditWriter.Document.Change(command, "Review document", document.LoanApplicationDocumentId);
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
            AuditWriter.Document.Change(command, "Delete application document", loanApplicationDocumentId);
        }
    }
}
    }
}
