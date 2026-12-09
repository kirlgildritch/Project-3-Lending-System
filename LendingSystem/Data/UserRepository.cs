using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
namespace LendingSystem.Data
{
    public class UserRepository : IUserRepository
    {
        public User GetById(int userId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        UserId,
                        FullName,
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
                        FullName,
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
                        FullName,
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
                        FullName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        MaxApprovalAmount
                    )
                    OUTPUT INSERTED.UserId
                    VALUES
                    (
                        @FullName,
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

                    return (int)command.ExecuteScalar();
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
                        FullName,
                        Username,
                        PasswordHash,
                        Role,
                        IsActive,
                        MaxApprovalAmount
                    )
                    OUTPUT INSERTED.UserId
                    VALUES
                    (
                        @FullName,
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
                    SET FullName = @FullName,
                        Username = @Username,
                        PasswordHash = @PasswordHash,
                        Role = @Role,
                        IsActive = @IsActive,
                        MaxApprovalAmount = @MaxApprovalAmount
                    WHERE UserId = @UserId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command, user);

                    command.Parameters.Add("@UserId", System.Data.SqlDbType.Int)
     .Value = user.UserId;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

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

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }


        private void AddParameters(SqlCommand command, User user)
        {
            command.Parameters.Add("@FullName", System.Data.SqlDbType.NVarChar, 150)
                .Value = user.FullName;

            command.Parameters.Add("@Username", System.Data.SqlDbType.NVarChar, 50)
                .Value = user.Username;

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
                FullName = reader.GetString(reader.GetOrdinal("FullName")),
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
                FullName,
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