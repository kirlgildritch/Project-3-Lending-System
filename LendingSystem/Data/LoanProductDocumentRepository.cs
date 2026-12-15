using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    public class LoanProductDocumentRepository : ILoanProductDocumentRepository
    {
        public List<LoanProductDocument> GetByLoanProductId(int loanProductId)
        {
            List<LoanProductDocument> documents = new List<LoanProductDocument>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                LoanProductDocumentId,
                LoanProductId,
                DocumentName,
                IsRequired
            FROM LoanProductDocuments
            WHERE LoanProductId = @LoanProductId
            ORDER BY DocumentName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            LoanProductDocument document = new LoanProductDocument
                            {
                                LoanProductDocumentId = Convert.ToInt32(reader["LoanProductDocumentId"]),
                                LoanProductId = Convert.ToInt32(reader["LoanProductId"]),
                                DocumentName = reader["DocumentName"].ToString(),
                                IsRequired = Convert.ToBoolean(reader["IsRequired"])
                            };

                            documents.Add(document);
                        }
                    }
                }
            }

            return documents;
        }


        public void Add(LoanProductDocument document)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            INSERT INTO LoanProductDocuments
                (LoanProductId, DocumentName, IsRequired)
            OUTPUT INSERTED.LoanProductDocumentId
            VALUES
                (@LoanProductId, @DocumentName, @IsRequired)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = document.LoanProductId;
                    command.Parameters.Add("@DocumentName", SqlDbType.NVarChar, 150).Value = document.DocumentName;
                    command.Parameters.Add("@IsRequired", SqlDbType.Bit).Value = document.IsRequired;

                    connection.Open();
                    AuditWriter.Requirement.Insert(command, "Add requirement");
                }
            }
        }

        public void Update(LoanProductDocument document)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            UPDATE LoanProductDocuments
            SET
                DocumentName = @DocumentName,
                IsRequired = @IsRequired
            WHERE LoanProductDocumentId = @LoanProductDocumentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@DocumentName", SqlDbType.NVarChar, 150).Value = document.DocumentName;
                    command.Parameters.Add("@IsRequired", SqlDbType.Bit).Value = document.IsRequired;
                    command.Parameters.Add("@LoanProductDocumentId", SqlDbType.Int).Value = document.LoanProductDocumentId;

                    connection.Open();
                    AuditWriter.Requirement.Change(command, "Update requirement", document.LoanProductDocumentId);
                }
            }
        }
        public void Delete(int loanProductDocumentId)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    string query = @"
                DELETE FROM LoanProductDocuments
                WHERE LoanProductDocumentId = @LoanProductDocumentId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@LoanProductDocumentId", SqlDbType.Int)
                            .Value = loanProductDocumentId;

                        connection.Open();
                        AuditWriter.Requirement.Change(command, "Delete requirement", loanProductDocumentId);
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException(
                    "This document cannot be deleted because it is already in use.",
                    ex);
            }
        }
        public bool DocumentNameExists(int loanProductId, string documentName)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT COUNT(*)
            FROM LoanProductDocuments
            WHERE LoanProductId = @LoanProductId
              AND DocumentName = @DocumentName";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;
                    command.Parameters.Add("@DocumentName", SqlDbType.NVarChar, 150).Value = documentName;

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }
        public bool DocumentNameExists(
            int loanProductId,
            string documentName,
            int excludeLoanProductDocumentId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT COUNT(*)
            FROM LoanProductDocuments
            WHERE LoanProductId = @LoanProductId
              AND DocumentName = @DocumentName
              AND LoanProductDocumentId <> @ExcludeLoanProductDocumentId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanProductId", SqlDbType.Int).Value = loanProductId;
                    command.Parameters.Add("@DocumentName", SqlDbType.NVarChar, 150).Value = documentName;
                    command.Parameters.Add("@ExcludeLoanProductDocumentId", SqlDbType.Int).Value = excludeLoanProductDocumentId;

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

    }
}
