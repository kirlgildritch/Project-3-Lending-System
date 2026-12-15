
using LendingSystem.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace LendingSystem.Repositories
{
    public class BorrowerRegistrationRepository
    {
        private readonly Func<DbConnection> _connectionFactory;

        public BorrowerRegistrationRepository(
            Func<DbConnection> connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public List<BorrowerRegistrationRequest> GetAll(
            string status = null)
        {
            var requests = new List<BorrowerRegistrationRequest>();

            using (var conn = _connectionFactory())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                string query = @"
                    SELECT
                        RequestId,
                        FirstName,
                        MiddleName,
                        LastName,
                        ContactNumber,
                        Email,
                        Status,
                        CreatedAt,
                        ReviewedAt,
                        Remarks
                    FROM dbo.BorrowerRegistrationRequests
                    WHERE (@Status IS NULL OR Status = @Status)
                    ORDER BY CreatedAt DESC, RequestId DESC";

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = query;

                    var parameter = cmd.CreateParameter();
                    parameter.ParameterName = "@Status";
                    parameter.DbType = DbType.String;
                    parameter.Size = 20;
                    parameter.Value = (object)status ?? DBNull.Value;

                    cmd.Parameters.Add(parameter);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            requests.Add(MapRequest(reader));
                        }
                    }
                }
            }

            return requests;
        }

        public List<BorrowerRegistrationRequest> GetPending()
        {
            return GetAll("Pending");
        }

        private BorrowerRegistrationRequest MapRequest(
            DbDataReader reader)
        {
            return new BorrowerRegistrationRequest
            {
                RequestId = Convert.ToInt32(reader["RequestId"]),
                FirstName = reader["FirstName"].ToString(),
                MiddleName = reader["MiddleName"] == DBNull.Value ? null : reader["MiddleName"].ToString(),
                LastName = reader["LastName"].ToString(),
                ContactNumber = reader["ContactNumber"].ToString(),
                Email = reader["Email"].ToString(),
                Status = reader["Status"].ToString(),

                CreatedAt = Convert.ToDateTime(
                    reader["CreatedAt"]),

                ReviewedAt = reader["ReviewedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["ReviewedAt"]),

                Remarks = reader["Remarks"] == DBNull.Value
                    ? null
                    : reader["Remarks"].ToString()
            };
        }
    }
}
