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
                    EmploymentStartDate,
                    IsActive,
                    CreatedAt,
                    IdentificationType,
                    IdentificationNumber,
                    EmployerName,
                    Occupation,
                    MonthlyIncome,
                    CustomerClassification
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
                                 EmploymentStartDate = reader["EmploymentStartDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["EmploymentStartDate"]),

                                                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),

                                                        IdentificationType = reader.IsDBNull(reader.GetOrdinal("IdentificationType"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("IdentificationType")),

                                                        IdentificationNumber = reader.IsDBNull(reader.GetOrdinal("IdentificationNumber"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("IdentificationNumber")),

                                                        EmployerName = reader.IsDBNull(reader.GetOrdinal("EmployerName"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("EmployerName")),

                                                        Occupation = reader.IsDBNull(reader.GetOrdinal("Occupation"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("Occupation")),

                                                        MonthlyIncome = reader.IsDBNull(reader.GetOrdinal("MonthlyIncome"))
                                 ? (decimal?)null
                                 : reader.GetDecimal(reader.GetOrdinal("MonthlyIncome")),

                                CustomerClassification = reader.GetString(reader.GetOrdinal("CustomerClassification"))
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
                        Fullname,
                        Address,
                        ContactNumber,
                        EmploymentStatus,
                        EmploymentStartDate,
                        IsActive,
                        CreatedAt,
                        IdentificationType,
                        IdentificationNumber,
                        EmployerName,
                        Occupation,
                        MonthlyIncome,
                        CustomerClassification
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
                                Fullname = reader["Fullname"].ToString(),
                                Address = reader["Address"].ToString(),
                                ContactNumber = reader["ContactNumber"].ToString(),

                                EmploymentStatus = reader["EmploymentStatus"] == DBNull.Value
                                ? null
                                : reader["EmploymentStatus"].ToString(),
                                EmploymentStartDate = reader["EmploymentStartDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["EmploymentStartDate"]),

                                                        IsActive = Convert.ToBoolean(reader["IsActive"]),
                                                        CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),

                                                        IdentificationType = reader["IdentificationType"] == DBNull.Value
                                ? null
                                : reader["IdentificationType"].ToString(),

                                                        IdentificationNumber = reader["IdentificationNumber"] == DBNull.Value
                                ? null
                                : reader["IdentificationNumber"].ToString(),

                                                        EmployerName = reader["EmployerName"] == DBNull.Value
                                ? null
                                : reader["EmployerName"].ToString(),

                                                        Occupation = reader["Occupation"] == DBNull.Value
                                ? null
                                : reader["Occupation"].ToString(),

                                                        MonthlyIncome = reader["MonthlyIncome"] == DBNull.Value
                                ? (decimal?)null
                                : Convert.ToDecimal(reader["MonthlyIncome"]),

                                                        CustomerClassification = reader["CustomerClassification"].ToString()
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
                    EmploymentStartDate,
                    IsActive,
                    CreatedAt,
                    IdentificationType,
                    IdentificationNumber,
                    EmployerName,
                    Occupation,
                    MonthlyIncome,
                    CustomerClassification
                FROM Customers
                WHERE CustomerId = @CustomerId;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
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
         EmploymentStartDate = reader["EmploymentStartDate"] == DBNull.Value
    ? (DateTime?)null
    : Convert.ToDateTime(reader["EmploymentStartDate"]),

                            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),

                            IdentificationType = reader.IsDBNull(reader.GetOrdinal("IdentificationType"))
         ? null
         : reader.GetString(reader.GetOrdinal("IdentificationType")),

                            IdentificationNumber = reader.IsDBNull(reader.GetOrdinal("IdentificationNumber"))
         ? null
         : reader.GetString(reader.GetOrdinal("IdentificationNumber")),

                            EmployerName = reader.IsDBNull(reader.GetOrdinal("EmployerName"))
         ? null
         : reader.GetString(reader.GetOrdinal("EmployerName")),

                            Occupation = reader.IsDBNull(reader.GetOrdinal("Occupation"))
         ? null
         : reader.GetString(reader.GetOrdinal("Occupation")),

                            MonthlyIncome = reader.IsDBNull(reader.GetOrdinal("MonthlyIncome"))
         ? (decimal?)null
         : reader.GetDecimal(reader.GetOrdinal("MonthlyIncome")),

                            CustomerClassification = reader.GetString(reader.GetOrdinal("CustomerClassification"))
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
                        EmploymentStartDate,
                        IsActive,
                        IdentificationType,
                        IdentificationNumber,
                        EmployerName,
                        Occupation,
                        MonthlyIncome,
                        CustomerClassification
                    )
                    OUTPUT INSERTED.CustomerId
                    VALUES
                    (
                        @Fullname,
                        @Address,
                        @ContactNumber,
                        @EmploymentStatus,
                        @EmploymentStartDate,
                        @IsActive,
                        @IdentificationType,
                        @IdentificationNumber,
                        @EmployerName,
                        @Occupation,
                        @MonthlyIncome,
                        @CustomerClassification
                    )";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Fullname", SqlDbType.NVarChar, 150).Value =
                         customer.Fullname;

                        command.Parameters.Add("@Address", SqlDbType.NVarChar, 150).Value =
                            customer.Address;

                        command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value =
                            customer.ContactNumber;

                        command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 50).Value =
                            (object)customer.EmploymentStatus ?? DBNull.Value;
                            command.Parameters.Add("@EmploymentStartDate", SqlDbType.Date).Value =
    (object)customer.EmploymentStartDate ?? DBNull.Value;

                        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value =
                            customer.IsActive;
                        command.Parameters.Add("@IdentificationType", SqlDbType.NVarChar, 50).Value =
                        (object)customer.IdentificationType ?? DBNull.Value;

                        command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 100).Value =
                            (object)customer.IdentificationNumber ?? DBNull.Value;

                        command.Parameters.Add("@EmployerName", SqlDbType.NVarChar, 150).Value =
                            (object)customer.EmployerName ?? DBNull.Value;

                        command.Parameters.Add("@Occupation", SqlDbType.NVarChar, 100).Value =
                            (object)customer.Occupation ?? DBNull.Value;

                        SqlParameter monthlyIncomeParameter =
                            command.Parameters.Add("@MonthlyIncome", SqlDbType.Decimal);

                        monthlyIncomeParameter.Precision = 18;
                        monthlyIncomeParameter.Scale = 2;
                        monthlyIncomeParameter.Value =
                            (object)customer.MonthlyIncome ?? DBNull.Value;

                        command.Parameters.Add("@CustomerClassification", SqlDbType.NVarChar, 30).Value =
                            customer.CustomerClassification;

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
                    Fullname = @Fullname,
                    Address = @Address,
                    ContactNumber = @ContactNumber,
                    EmploymentStatus = @EmploymentStatus,
                    EmploymentStartDate = @EmploymentStartDate,
                    IdentificationType = @IdentificationType,
                    IdentificationNumber = @IdentificationNumber,
                    EmployerName = @EmployerName,
                    Occupation = @Occupation,
                    MonthlyIncome = @MonthlyIncome,
                    CustomerClassification = @CustomerClassification
                WHERE CustomerId = @CustomerId";

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add("@Fullname", SqlDbType.NVarChar, 150).Value =
    customer.Fullname;

                        command.Parameters.Add("@Address", SqlDbType.NVarChar, 150).Value =
                            customer.Address;

                        command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value =
                            customer.ContactNumber;

                        command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 50).Value =
                            (object)customer.EmploymentStatus ?? DBNull.Value;

                        command.Parameters.Add("@EmploymentStartDate", SqlDbType.Date).Value =
    (object)customer.EmploymentStartDate ?? DBNull.Value;
    
                        command.Parameters.Add("@IdentificationType", SqlDbType.NVarChar, 50).Value =
                            (object)customer.IdentificationType ?? DBNull.Value;

                        command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 100).Value =
                            (object)customer.IdentificationNumber ?? DBNull.Value;

                        command.Parameters.Add("@EmployerName", SqlDbType.NVarChar, 150).Value =
                            (object)customer.EmployerName ?? DBNull.Value;

                        command.Parameters.Add("@Occupation", SqlDbType.NVarChar, 100).Value =
                            (object)customer.Occupation ?? DBNull.Value;

                        SqlParameter monthlyIncomeParameter =
                            command.Parameters.Add("@MonthlyIncome", SqlDbType.Decimal);

                        monthlyIncomeParameter.Precision = 18;
                        monthlyIncomeParameter.Scale = 2;
                        monthlyIncomeParameter.Value =
                            (object)customer.MonthlyIncome ?? DBNull.Value;

                        command.Parameters.Add("@CustomerClassification", SqlDbType.NVarChar, 30).Value =
                            customer.CustomerClassification;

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
                    Fullname,
                    Address,
                    ContactNumber,
                    EmploymentStatus,
                    EmploymentStartDate,
                    IsActive,
                    CreatedAt,
                    IdentificationType,
                    IdentificationNumber,
                    EmployerName,
                    Occupation,
                    MonthlyIncome,
                    CustomerClassification
                FROM Customers
                WHERE Fullname LIKE @Name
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
                                Fullname = reader.GetString(reader.GetOrdinal("Fullname")),
                                Address = reader.GetString(reader.GetOrdinal("Address")),
                                ContactNumber = reader.GetString(reader.GetOrdinal("ContactNumber")),

                                EmploymentStatus = reader.IsDBNull(reader.GetOrdinal("EmploymentStatus"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("EmploymentStatus")),
                                 EmploymentStartDate = reader["EmploymentStartDate"] == DBNull.Value
                                ? (DateTime?)null
                                : Convert.ToDateTime(reader["EmploymentStartDate"]),

                                                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),

                                                        IdentificationType = reader.IsDBNull(reader.GetOrdinal("IdentificationType"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("IdentificationType")),

                                                        IdentificationNumber = reader.IsDBNull(reader.GetOrdinal("IdentificationNumber"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("IdentificationNumber")),

                                                        EmployerName = reader.IsDBNull(reader.GetOrdinal("EmployerName"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("EmployerName")),

                                                        Occupation = reader.IsDBNull(reader.GetOrdinal("Occupation"))
                                 ? null
                                 : reader.GetString(reader.GetOrdinal("Occupation")),

                                                        MonthlyIncome = reader.IsDBNull(reader.GetOrdinal("MonthlyIncome"))
                                 ? (decimal?)null
                                 : reader.GetDecimal(reader.GetOrdinal("MonthlyIncome")),

                                                        CustomerClassification = reader.GetString(reader.GetOrdinal("CustomerClassification"))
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
                    command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = contactNumber;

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
                    command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = contactNumber;
                    command.Parameters.AddWithValue("@CustomerId", excludeCustomerId);

                    connection.Open();

                    int count = Convert.ToInt32(command.ExecuteScalar());

                    return count > 0;
                }
            }
        }

    }
}
