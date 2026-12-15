using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
namespace LendingSystem.Data
{
    public class UserRepository : IUserRepository
    {
        // Recheck the signed-in account inside the posting transaction in case
        // its role or active status changed while the form was open.
        internal static void EnsureTransactionUser(SqlTransaction transaction, int? userId)
        {
            User user = UserSession.RequireTransactionUser();
            if (userId != user.UserId)
                throw new UnauthorizedAccessException("The transaction user does not match the signed-in account.");

            const string sql = @"
                SELECT 1 FROM dbo.Users
                WHERE UserId = @UserId AND IsActive = 1 AND [Role] = @Role;";

            using (var command = new SqlCommand(sql, transaction.Connection, transaction))
            {
                command.Parameters.Add("@UserId", SqlDbType.Int).Value = user.UserId;
                command.Parameters.Add("@Role", SqlDbType.NVarChar, 30).Value = user.Role;
                if (command.ExecuteScalar() == null)
                    throw new UnauthorizedAccessException(
                        "Your account permissions have changed. Sign in again to continue.");
            }
        }

        public User GetById(int userId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        UserId,
                        FirstName, MiddleName, LastName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        CreatedAt,
                        LastLoginAt,
                        MaxApprovalAmount
                    FROM Users
                    WHERE UserId = @UserId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@UserId", System.Data.SqlDbType.Int)
    .Value = userId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapUser(reader);
                    }
                }
            }

            return null;
        }

        public User GetByUsername(string username)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        UserId,
                        FirstName, MiddleName, LastName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        CreatedAt,
                        LastLoginAt,
                        MaxApprovalAmount
                    FROM Users
                    WHERE Username = @Username;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 50)
     .Value = username;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                            return MapUser(reader);
                    }
                }
            }

            return null;
        }

        public List<User> GetAll()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        UserId,
                        FirstName, MiddleName, LastName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        CreatedAt,
                        LastLoginAt,
                        MaxApprovalAmount
                    FROM Users
                    ORDER BY FullName ASC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            users.Add(MapUser(reader));
                    }
                }
            }

            return users;
        }

        public int Add(User user)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO Users
                    (
                        FirstName, MiddleName, LastName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        MaxApprovalAmount
                    )
                    OUTPUT INSERTED.UserId
                    VALUES
                    (
                        @FirstName, @MiddleName, @LastName,
                        @Username,
                        @PasswordHash,
                        @Role,
                        @IsActive,
                        @MaxApprovalAmount
                    );";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, user);

                    connection.Open();

                    return AuditWriter.Account.Insert(command, "Create account");
                }
            }
        }
        public int CreateInitialAdmin(User user)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string checkQuery = @"
                    SELECT COUNT(*)
                    FROM Users WITH (TABLOCKX, HOLDLOCK);";

                        using (SqlCommand checkCommand =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            int userCount = (int)checkCommand.ExecuteScalar();

                            if (userCount > 0)
                            {
                                throw new InvalidOperationException(
                                    "Initial administrator has already been created.");
                            }
                        }

                        string insertQuery = @"
                    INSERT INTO Users
                    (
                        FirstName, MiddleName, LastName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        MaxApprovalAmount
                    )
                    OUTPUT INSERTED.UserId
                    VALUES
                    (
                        @FirstName, @MiddleName, @LastName,
                        @Username,
                        @PasswordHash,
                        @Role,
                        @IsActive,
                        @MaxApprovalAmount
                    );";

                        using (SqlCommand command =
                            new SqlCommand(insertQuery, connection, transaction))
                        {
                            AddParameters(command, user);

                            int userId = (int)command.ExecuteScalar();

                            AuditWriter.Account.Record(transaction, "Create initial administrator", userId, actorId: userId);
                            transaction.Commit();

                            return userId;
                        }
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        public bool Update(User user)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE Users
                    SET FirstName = @FirstName,
                        MiddleName = @MiddleName,
                        LastName = @LastName,
                        Username = @Username,
                        Role = @Role,
                        IsActive = @IsActive,
                        MaxApprovalAmount = @MaxApprovalAmount
                    WHERE UserId = @UserId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, user, includePassword: false);

                    command.Parameters.Add("@UserId", System.Data.SqlDbType.Int)
                        .Value = user.UserId;

                    connection.Open();

                    return AuditWriter.Account.Change(command, "Update account", user.UserId) > 0;
                }
            }
        }

        public bool UpdatePassword(int userId, string passwordHash, int changedBy)
        {
            const string sql = "UPDATE dbo.Users SET PasswordHash = @Hash WHERE UserId = @Id;";
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@Id", System.Data.SqlDbType.Int).Value = userId;
                command.Parameters.Add("@Hash", System.Data.SqlDbType.NVarChar, 255).Value = passwordHash;
                connection.Open();
                return AuditWriter.Credential.Change(command,
                    changedBy == userId ? "Change password" : "Reset password", userId, actorId: changedBy) == 1;
            }
        }

        public void RecordFailedLogin() => AuditWriter.RecordAuthentication(null);

        public void RecordSignOut(int userId) => AuditWriter.RecordAuthentication(userId);

        public bool UpdateLastLogin(int userId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE Users
                    SET LastLoginAt = SYSDATETIME()
                    WHERE UserId = @UserId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@UserId", System.Data.SqlDbType.Int)
                        .Value = userId;

                    connection.Open();

                    return AuditWriter.Authentication.Change(command, "Sign in", userId, actorId: userId) > 0;
                }
            }
        }


        private void AddParameters(SqlCommand command, User user, bool includePassword = true)
        {
            command.Parameters.Add("@FirstName", System.Data.SqlDbType.NVarChar, 75)
                .Value = user.FirstName;
            command.Parameters.Add("@MiddleName", System.Data.SqlDbType.NVarChar, 75)
                .Value = (object)user.MiddleName ?? DBNull.Value;
            command.Parameters.Add("@LastName", System.Data.SqlDbType.NVarChar, 75)
                .Value = user.LastName;

            command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 50)
                .Value = user.Username;

            if (includePassword)
                command.Parameters.Add("@PasswordHash", System.Data.SqlDbType.NVarChar, 255)
                    .Value = user.PasswordHash;

            command.Parameters.Add("@Role", System.Data.SqlDbType.NVarChar, 30)
                .Value = user.Role;

            command.Parameters.Add("@IsActive", System.Data.SqlDbType.Bit)
                .Value = user.IsActive;

            command.Parameters.Add("@MaxApprovalAmount", System.Data.SqlDbType.Decimal)
                .Value = user.MaxApprovalAmount;

            command.Parameters["@MaxApprovalAmount"].Precision = 18;
            command.Parameters["@MaxApprovalAmount"].Scale = 2;
        }


        private User MapUser(SqlDataReader reader)
        {
            return new User
            {
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName")) ? null : reader.GetString(reader.GetOrdinal("MiddleName")),
                LastName = reader.GetString(reader.GetOrdinal("LastName")),
                Username = reader.GetString(reader.GetOrdinal("Username")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Role = reader.GetString(reader.GetOrdinal("Role")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                LastLoginAt = reader.IsDBNull(reader.GetOrdinal("LastLoginAt"))
                    ? (DateTime?)null
                    : reader.GetDateTime(reader.GetOrdinal("LastLoginAt")),
                MaxApprovalAmount = reader.GetDecimal(
                    reader.GetOrdinal("MaxApprovalAmount"))
            };
        }
        public List<User> GetActiveApprovers()
        {
            List<User> approvers = new List<User>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                UserId,
                FirstName, MiddleName, LastName,
                Username,
                PasswordHash,
                Role,
                IsActive,
                CreatedAt,
                LastLoginAt,
                MaxApprovalAmount
            FROM Users
            WHERE IsActive = 1
              AND Role IN ('Loan Officer', 'Admin')
            ORDER BY MaxApprovalAmount ASC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            approvers.Add(MapUser(reader));
                        }
                    }
                }
            }

            return approvers;
        }

    }
}
