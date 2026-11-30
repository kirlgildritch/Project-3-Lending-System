using LendingSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace LendingSystem.Data
{
    public class CustomerRepository : ICustomerRepository
    {
        public List<Customer> GetAll()
        {
            List<Customer> customers = new List<Customer>();
             
            string query = @"
                SELECT
                    CustomerId, 
                    Fullname, 
                    Address, 
                    ContactNumber,
                    EmploymentStatus,
                    IsActive,
                    CreatedAt
                FROM Customers
                WHERE IsActive = 1";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer
                            {
                                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                                Fullname = reader.GetString(reader.GetOrdinal("Fullname")),
                                Address = reader.GetString(reader.GetOrdinal("Address")),
                                ContactNumber = reader.GetString(reader.GetOrdinal("ContactNumber")),

                                EmploymentStatus = reader.IsDBNull(reader.GetOrdinal("EmploymentStatus"))
                                ? null
                                : reader.GetString(reader.GetOrdinal("EmploymentStatus")),

                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                            };
                            customers.Add(customer);
                        }
                    }
                }
            }
            return customers;
        }

        public List<Customer> GetByStatus(bool isActive)
        {
            List<Customer> customers = new List<Customer>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT
                CustomerId,
                FullName,
                Address,
                ContactNumber,
                EmploymentStatus,
                IsActive,
                CreatedAt
            FROM Customers
            WHERE IsActive = @IsActive";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@IsActive", isActive);

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer
                            {
                                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                                Fullname = reader["FullName"].ToString(),
                                Address = reader["Address"].ToString(),
                                ContactNumber = reader["ContactNumber"].ToString(),
                                EmploymentStatus = reader["EmploymentStatus"] == DBNull.Value
                                    ? null
                                    : reader["EmploymentStatus"].ToString(),
                                IsActive = Convert.ToBoolean(reader["IsActive"]),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                            };

                            customers.Add(customer);
                        }
                    }
                }
            }

            return customers;
        }
        public Customer GetById(int customerId)
        {
            string query = @"
                    SELECT 
                        CustomerId,
                        Fullname,
                        Address,
                        ContactNumber,
                        EmploymentStatus,
                        IsActive,
                        CreatedAt
                    FROM Customers
                    WHERE CustomerId = @CustomerId;
            ";

            using(SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using(SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Customer customer = new Customer()
                            {
                                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                                Fullname = reader.GetString(reader.GetOrdinal("Fullname")),
                                Address = reader.GetString(reader.GetOrdinal("Address")),
                                ContactNumber = reader.GetString(reader.GetOrdinal("ContactNumber")),

                                EmploymentStatus = reader.IsDBNull(reader.GetOrdinal("EmploymentStatus"))
                                ? null
                                : reader.GetString(reader.GetOrdinal("EmploymentStatus")),

                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                            };
                            return customer;
                        }
                    }

                }
            }
            return null;
        }
        public void Add(Customer customer)
        {
            try
            {


                if (customer == null)
                {
                    throw new ArgumentNullException(nameof(customer));
                }
                string query = @"
                INSERT INTO Customers 
                    (
                        Fullname,
                        Address, 
                        ContactNumber,
                        EmploymentStatus,
                        IsActive
                    )
                OUTPUT INSERTED.CustomerId
                        VALUES
                        (
                            @Fullname,
                            @Address,
                            @ContactNumber,
                            @EmploymentStatus,
                            @IsActive
                        )";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Fullname", SqlDbType.NVarChar, 150).Value =
                            customer.Fullname;

                        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value =
                        customer.Address;

                        command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value =
                        customer.ContactNumber;


                        command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 50).Value =
                        (object)customer.EmploymentStatus ?? DBNull.Value;

                        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value =
                            customer.IsActive;

                        object newId = command.ExecuteScalar();

                        customer.CustomerId = Convert.ToInt32(newId);

                    }
                }

            }
            catch(SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new Exception("This contact number is already registered.");
                }

                throw;
            }
        }
        public void Update(Customer customer)
        {

            try
            {
                if (customer == null)
                {
                    throw new ArgumentNullException(nameof(customer));
                }

                string query = @"
        UPDATE Customers
        SET
            FullName = @FullName,
            Address = @Address,
            ContactNumber = @ContactNumber,
            EmploymentStatus = @EmploymentStatus
        WHERE CustomerId = @CustomerId";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150).Value =
                            customer.Fullname;

                        command.Parameters.Add("@Address", SqlDbType.NVarChar, 255).Value =
                            customer.Address;

                        command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value =
                            customer.ContactNumber;

                        command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 50).Value =
                            (object)customer.EmploymentStatus ?? DBNull.Value;

                        command.Parameters.Add("@CustomerId", SqlDbType.Int).Value =
                            customer.CustomerId;

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("Customer not found.");
                        }
                    }
                }

            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new Exception("This contact number is already registered to another customer.");
                }

                throw;
            }
        }
        public void Deactivate(int customerId)
        {
            string query = @"
        UPDATE Customers
        SET IsActive = 0
        WHERE CustomerId = @CustomerId";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value =
                        customerId;

                    int rowsAffected = command.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception("Customer not found.");
                    }
                }
            }
        }

        public void Activate(int customerId)
        {
            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"
                UPDATE Customers
                SET IsActive = 1
                WHERE CustomerId = @CustomerId";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CustomerId", customerId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected == 0)
                        {
                            throw new Exception("Customer not found.");
                        }
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new Exception(
                    "Unable to activate this customer because another active customer already uses this contact number."
                );
            }
        }

        public List<Customer> SearchByName(string name, bool isActive)
        {
            List<Customer> customers = new List<Customer>();

            string query = @"
        SELECT
            CustomerId,
            FullName,
            Address,
            ContactNumber,
            EmploymentStatus,
            IsActive,
            CreatedAt
        FROM Customers
        WHERE FullName LIKE @Name
        AND IsActive = @IsActive";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Name", "%" + name + "%");
                    command.Parameters.AddWithValue("@IsActive", isActive);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Customer customer = new Customer
                            {
                                CustomerId = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                                Fullname = reader.GetString(reader.GetOrdinal("FullName")),
                                Address = reader.GetString(reader.GetOrdinal("Address")),
                                ContactNumber = reader.GetString(reader.GetOrdinal("ContactNumber")),
                                EmploymentStatus = reader.IsDBNull(reader.GetOrdinal("EmploymentStatus"))
                                    ? null
                                    : reader.GetString(reader.GetOrdinal("EmploymentStatus")),
                                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                            };

                            customers.Add(customer);
                        }
                    }
                }
            }

            return customers;
        }

        public bool ContactNumberExists(string contactNumber)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                SELECT COUNT(*)
                FROM Customers
                WHERE ContactNumber = @ContactNumber
                AND IsActive = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ContactNumber", contactNumber);

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

        public bool ContactNumberExists(string contactNumber, int excludeCustomerId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                SELECT COUNT(*)
                FROM Customers
                WHERE ContactNumber = @ContactNumber
                AND CustomerId != @CustomerId
                AND IsActive = 1";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@ContactNumber", contactNumber);
                    command.Parameters.AddWithValue("@CustomerId", excludeCustomerId);

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

    }
}
