using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class UserRepository : IUserRepository
    {
        public User GetById(int userId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT *
                    FROM Users
                    WHERE UserId = @UserId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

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
                    SELECT *
                    FROM Users
                    WHERE Username = @Username;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", username);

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
                    SELECT *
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

                    command.Parameters.AddWithValue("@UserId", user.UserId);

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
                    command.Parameters.AddWithValue("@UserId", userId);

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        private void AddParameters(SqlCommand command, User user)
        {
            command.Parameters.AddWithValue("@FullName", user.FullName);
            command.Parameters.AddWithValue("@Username", user.Username);
            command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
            command.Parameters.AddWithValue("@Role", user.Role);
            command.Parameters.AddWithValue("@IsActive", user.IsActive);
            command.Parameters.AddWithValue("@MaxApprovalAmount", user.MaxApprovalAmount);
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
            SELECT *
            FROM Users
            WHERE IsActive = 1
              AND Role IN ('Loan Officer', 'Admin')
            ORDER BY MaxApprovalAmount ASC;";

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