using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    public class BorrowerPortalAccountRepository
    {
        public void CreateInvitation(int customerId, string email, string tokenHash, string passwordHash)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        int accountId;
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = @"
                                INSERT INTO dbo.BorrowerAccounts
                                    (CustomerId, FirstName, MiddleName, LastName, ContactNumber, Email, PasswordHash, IsActive, EmailVerifiedAt)
                                OUTPUT INSERTED.BorrowerAccountId
                                SELECT c.CustomerId, c.FirstName, c.MiddleName, c.LastName,
                                       c.ContactNumber, @Email, @PasswordHash, 1, NULL
                                FROM dbo.Customers c WITH (UPDLOCK, HOLDLOCK)
                                WHERE c.CustomerId = @CustomerId AND c.IsActive = 1
                                  AND NOT EXISTS (SELECT 1 FROM dbo.BorrowerAccounts ba WITH (UPDLOCK, HOLDLOCK)
                                                  WHERE ba.CustomerId = c.CustomerId)
                                  AND NOT EXISTS (SELECT 1 FROM dbo.BorrowerAccounts ba WITH (UPDLOCK, HOLDLOCK)
                                                  WHERE ba.Email = @Email);";
                            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                            command.Parameters.Add("@Email", SqlDbType.NVarChar, 254).Value = email;
                            command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
                            object result = command.ExecuteScalar();
                            if (result == null || result == DBNull.Value)
                                throw new InvalidOperationException("Customer already has a portal account or the email is already in use.");
                            accountId = Convert.ToInt32(result);
                        }

                        InsertInvitationToken(connection, transaction, accountId, tokenHash);
                        transaction.Commit();
                    }
                    catch (SqlException ex)
                    {
                        transaction.Rollback();
                        if (ex.Number == 2601 || ex.Number == 2627)
                            throw new InvalidOperationException(
                                "That email already has a portal account. Search for and link the existing account instead.");
                        throw;
                    }
                }
            }
        }

        public void AddInvitationToken(int accountId, string tokenHash)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        using (var command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText = @"IF NOT EXISTS (SELECT 1 FROM dbo.BorrowerAccounts WITH (UPDLOCK, HOLDLOCK)
                                WHERE BorrowerAccountId = @AccountId AND IsActive = 1 AND EmailVerifiedAt IS NULL)
                                THROW 50003, 'Portal account is no longer awaiting email verification.', 1;
                                UPDATE dbo.BorrowerEmailVerificationTokens
                                SET UsedAt = SYSUTCDATETIME()
                                WHERE BorrowerAccountId = @AccountId AND UsedAt IS NULL;";
                            command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                            command.ExecuteNonQuery();
                        }
                        InsertInvitationToken(connection, transaction, accountId, tokenHash);
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private static void InsertInvitationToken(SqlConnection connection, SqlTransaction transaction, int accountId, string tokenHash)
        {
            using (var command = new SqlCommand(@"INSERT INTO dbo.BorrowerEmailVerificationTokens
                (BorrowerAccountId, TokenHash, ExpiresAt)
                VALUES (@AccountId, @TokenHash, DATEADD(MINUTE, 30, SYSUTCDATETIME()));", connection, transaction))
            {
                command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                command.Parameters.Add("@TokenHash", SqlDbType.Char, 64).Value = tokenHash;
                command.ExecuteNonQuery();
            }
        }

        public BorrowerPortalAccount GetProfile(int accountId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT ba.BorrowerAccountId, ba.CustomerId,
                        ba.FirstName, ba.MiddleName, ba.LastName,
                        ba.Email, ba.ContactNumber, ba.IsActive, ba.EmailVerifiedAt,
                        bp.Address, bp.EmploymentStatus, bp.EmployerName,
                        bp.Occupation, bp.MonthlyIncome, bp.EmploymentStartDate
                    FROM dbo.BorrowerAccounts ba
                    LEFT JOIN dbo.BorrowerProfiles bp
                        ON bp.BorrowerAccountId = ba.BorrowerAccountId
                    WHERE ba.BorrowerAccountId = @AccountId;";
                command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new BorrowerPortalAccount
                    {
                        BorrowerAccountId = reader.GetInt32(0),
                        CustomerId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                        FirstName = reader.GetString(2),
                        MiddleName = GetNullableString(reader, 3),
                        LastName = reader.GetString(4),
                        Email = reader.IsDBNull(5) ? string.Empty : reader.GetString(5),
                        ContactNumber = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                        IsActive = reader.GetBoolean(7),
                        EmailVerifiedAt = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8),
                        Address = GetNullableString(reader, 9),
                        EmploymentStatus = GetNullableString(reader, 10),
                        EmployerName = GetNullableString(reader, 11),
                        Occupation = GetNullableString(reader, 12),
                        MonthlyIncome = reader.IsDBNull(13) ? (decimal?)null : reader.GetDecimal(13),
                        EmploymentStartDate = reader.IsDBNull(14) ? (DateTime?)null : reader.GetDateTime(14)
                    };
                }
            }
        }

        public BorrowerPortalAccount GetLinkedAccount(int customerId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"SELECT BorrowerAccountId, CustomerId,
                    FirstName, MiddleName, LastName,
                    Email, ContactNumber, IsActive, EmailVerifiedAt
                    FROM dbo.BorrowerAccounts WHERE CustomerId = @CustomerId;";
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new BorrowerPortalAccount
                    {
                        BorrowerAccountId = reader.GetInt32(0), CustomerId = reader.GetInt32(1),
                        FirstName = reader.GetString(2), MiddleName = GetNullableString(reader, 3),
                        LastName = reader.GetString(4), Email = reader.GetString(5),
                        ContactNumber = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                        IsActive = reader.GetBoolean(7),
                        EmailVerifiedAt = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8)
                    };
                }
            }
        }

        public List<BorrowerPortalAccount> Search(int customerId, string search)
        {
            var accounts = new List<BorrowerPortalAccount>();
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT TOP (50)
                        BorrowerAccountId, CustomerId, FirstName, MiddleName, LastName, Email,
                        ContactNumber, IsActive, EmailVerifiedAt
                    FROM dbo.BorrowerAccounts
                    WHERE IsActive = 1
                      AND EmailVerifiedAt IS NOT NULL
                      AND (CustomerId IS NULL OR CustomerId = @CustomerId)
                      AND (FullName LIKE @Search OR Email LIKE @Search
                           OR ContactNumber LIKE @Search)
                    ORDER BY CASE WHEN CustomerId = @CustomerId THEN 0 ELSE 1 END,
                             FullName, BorrowerAccountId;";
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 202).Value = "%" + search + "%";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accounts.Add(new BorrowerPortalAccount
                        {
                            BorrowerAccountId = reader.GetInt32(0),
                            CustomerId = reader.IsDBNull(1) ? (int?)null : reader.GetInt32(1),
                            FirstName = reader.GetString(2),
                            MiddleName = GetNullableString(reader, 3),
                            LastName = reader.GetString(4),
                            Email = reader.GetString(5),
                            ContactNumber = reader.IsDBNull(6) ? string.Empty : reader.GetString(6),
                            IsActive = reader.GetBoolean(7),
                            EmailVerifiedAt = reader.IsDBNull(8) ? (DateTime?)null : reader.GetDateTime(8)
                        });
                    }
                }
            }
            return accounts;
        }

        public List<BorrowerPortalAccount> SearchUnlinked(string search)
        {
            var accounts = new List<BorrowerPortalAccount>();
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT TOP (50)
                        ba.BorrowerAccountId, ba.FirstName, ba.MiddleName,
                        ba.LastName, ba.Email, ba.ContactNumber,
                        ba.IsActive, ba.EmailVerifiedAt,
                        bp.Address, bp.EmploymentStatus, bp.EmployerName,
                        bp.Occupation, bp.MonthlyIncome, bp.EmploymentStartDate
                    FROM dbo.BorrowerAccounts ba
                    LEFT JOIN dbo.BorrowerProfiles bp
                        ON bp.BorrowerAccountId = ba.BorrowerAccountId
                    WHERE ba.IsActive = 1
                      AND ba.EmailVerifiedAt IS NOT NULL
                      AND ba.CustomerId IS NULL
                      AND (ba.FullName LIKE @Search
                           OR ba.Email LIKE @Search
                           OR ba.ContactNumber LIKE @Search)
                    ORDER BY ba.FullName, ba.BorrowerAccountId;";
                command.Parameters.Add("@Search", SqlDbType.NVarChar, 202).Value =
                    "%" + search + "%";
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        accounts.Add(new BorrowerPortalAccount
                        {
                            BorrowerAccountId = reader.GetInt32(0),
                            CustomerId = null,
                            FirstName = GetNullableString(reader, 1),
                            MiddleName = GetNullableString(reader, 2),
                            LastName = GetNullableString(reader, 3),
                            Email = GetNullableString(reader, 4),
                            ContactNumber = GetNullableString(reader, 5),
                            IsActive = reader.GetBoolean(6),
                            EmailVerifiedAt = reader.IsDBNull(7)
                                ? (DateTime?)null
                                : reader.GetDateTime(7),
                            Address = GetNullableString(reader, 8),
                            EmploymentStatus = GetNullableString(reader, 9),
                            EmployerName = GetNullableString(reader, 10),
                            Occupation = GetNullableString(reader, 11),
                            MonthlyIncome = reader.IsDBNull(12)
                                ? (decimal?)null
                                : reader.GetDecimal(12),
                            EmploymentStartDate = reader.IsDBNull(13)
                                ? (DateTime?)null
                                : reader.GetDateTime(13)
                        });
                    }
                }
            }

            return accounts;
        }

        public void Link(int accountId, int customerId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;
                    command.CommandText = @"
                        IF NOT EXISTS (
                            SELECT 1 FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK)
                            WHERE CustomerId = @CustomerId AND IsActive = 1
                        )
                            THROW 50001, 'Customer is unavailable or inactive.', 1;

                        UPDATE dbo.BorrowerAccounts WITH (UPDLOCK, HOLDLOCK)
                        SET CustomerId = @CustomerId
                        WHERE BorrowerAccountId = @AccountId
                          AND IsActive = 1 AND EmailVerifiedAt IS NOT NULL
                          AND CustomerId IS NULL;

                        IF @@ROWCOUNT <> 1
                            THROW 50002, 'Portal account is no longer eligible to link.', 1;";
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                    command.Parameters.Add("@AccountId", SqlDbType.Int).Value = accountId;
                    try { command.ExecuteNonQuery(); transaction.Commit(); }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private static string GetNullableString(System.Data.IDataRecord reader, int ordinal)
        {
            return reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader.GetValue(ordinal));
        }
    }
}
