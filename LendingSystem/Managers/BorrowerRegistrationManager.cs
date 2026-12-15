
using LendingSystem.Models;
using LendingSystem.Repositories;
using LendingSystem.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace LendingSystem.Managers
{
    public class BorrowerRegistrationManager
    {
        private readonly Func<DbConnection> _connectionFactory;
        private readonly BorrowerRegistrationRepository _repository;

        public BorrowerRegistrationManager(
            Func<DbConnection> connectionFactory)
        {
            _connectionFactory = connectionFactory;

            _repository = new BorrowerRegistrationRepository(
                connectionFactory);
        }

        private void EnsureAdmin()
        {
            if (!UserSession.IsAuthenticated ||
                UserSession.CurrentUser == null ||
                !string.Equals(
                    UserSession.CurrentUser.Role?.Trim(),
                    "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new UnauthorizedAccessException(
                    "Administrator access is required.");
            }
        }

        public List<BorrowerRegistrationRequest> GetAll(
            string status = null)
        {
            EnsureAdmin();

            return _repository.GetAll(status);
        }

        public void Approve(
            int requestId,
            int customerId,
            bool identityVerified)
        {
            EnsureAdmin();

            if (!identityVerified)
                throw new InvalidOperationException(
                    "Borrower identity must be verified first.");

            if (requestId <= 0 || customerId <= 0)
                throw new ArgumentException(
                    "Select a valid request and customer.");

            using (var conn = _connectionFactory())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (var transaction = conn.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    try
                    {
                        // Create and activate borrower account
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = transaction;

                            cmd.CommandText = @"
                                INSERT INTO dbo.BorrowerAccounts
                                (
                                    CustomerId,
                                    Email,
                                    PasswordHash,
                                    IsActive
                                )
                                SELECT
                                    c.CustomerId,
                                    r.Email,
                                    r.PasswordHash,
                                    1
                                FROM dbo.BorrowerRegistrationRequests r
                                    WITH (UPDLOCK, HOLDLOCK)
                                INNER JOIN dbo.Customers c
                                    ON c.CustomerId = @CustomerId
                                WHERE r.RequestId = @RequestId
                                    AND r.Status = 'Pending'
                                    AND c.IsActive = 1
                                    AND c.ContactNumber = r.ContactNumber
                                    AND NOT EXISTS (
                                        SELECT 1
                                        FROM dbo.BorrowerAccounts ba
                                        WHERE ba.CustomerId = c.CustomerId
                                           OR ba.Email = r.Email
                                    )";

                            AddParameter(
                                cmd, "@RequestId",
                                DbType.Int32, requestId);

                            AddParameter(
                                cmd, "@CustomerId",
                                DbType.Int32, customerId);

                            if (cmd.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "Approval failed. Check the request, " +
                                    "customer status, contact number " +
                                    "and existing borrower accounts.");
                            }
                        }

                        // Mark registration as approved
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = transaction;

                            cmd.CommandText = @"
                                UPDATE dbo.BorrowerRegistrationRequests
                                SET Status = 'Approved',
                                    ReviewedAt = SYSDATETIME(),
                                    Remarks = 'Identity verified.',
                                    PasswordHash = N''
                                WHERE RequestId = @RequestId
                                    AND Status = 'Pending'";

                            AddParameter(
                                cmd, "@RequestId",
                                DbType.Int32, requestId);

                            if (cmd.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException(
                                    "Request is no longer pending.");
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void Reject(int requestId, string remarks)
        {
            EnsureAdmin();

            remarks = remarks?.Trim();

            if (requestId <= 0)
                throw new ArgumentException(
                    "Select a valid registration request.");

            if (string.IsNullOrWhiteSpace(remarks) ||
                remarks.Length > 500)
            {
                throw new ArgumentException(
                    "Enter a rejection reason up to 500 characters.");
            }

            using (var conn = _connectionFactory())
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE dbo.BorrowerRegistrationRequests
                        SET Status = 'Rejected',
                            ReviewedAt = SYSDATETIME(),
                            Remarks = @Remarks,
                            PasswordHash = N''
                        WHERE RequestId = @RequestId
                            AND Status = 'Pending'";

                    AddParameter(
                        cmd, "@RequestId",
                        DbType.Int32, requestId);

                    AddParameter(
                        cmd, "@Remarks",
                        DbType.String, remarks, 500);

                    if (cmd.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException(
                            "Request is no longer pending.");
                }
            }
        }

        private static void AddParameter(
            DbCommand cmd,
            string name,
            DbType type,
            object value,
            int size = 0)
        {
            var parameter = cmd.CreateParameter();

            parameter.ParameterName = name;
            parameter.DbType = type;
            parameter.Value = value ?? DBNull.Value;

            if (size > 0)
                parameter.Size = size;

            cmd.Parameters.Add(parameter);
        }
    }
}
