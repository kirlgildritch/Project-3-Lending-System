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
        public int GetTotalCustomerCount()
        {
            const string query = "SELECT COUNT(*) FROM dbo.Customers;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<Customer> GetAll()
        {
            List<Customer> customers = new List<Customer>();

            string query = @"
                SELECT
                    CustomerId,
                    FirstName, MiddleName, LastName,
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
                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                                MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName")) ? null : reader.GetString(reader.GetOrdinal("MiddleName")),
                                LastName = reader.GetString(reader.GetOrdinal("LastName")),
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
                        FirstName, MiddleName, LastName,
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
                                FirstName = reader["FirstName"].ToString(),
                                MiddleName = reader["MiddleName"] == DBNull.Value ? null : reader["MiddleName"].ToString(),
                                LastName = reader["LastName"].ToString(),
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
                    FirstName, MiddleName, LastName,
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
                            FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                            MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName")) ? null : reader.GetString(reader.GetOrdinal("MiddleName")),
                            LastName = reader.GetString(reader.GetOrdinal("LastName")),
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

                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    using (SqlCommand command = CreateCustomerInsertCommand(
                        connection, null, customer))
                    {
                        customer.CustomerId = AuditWriter.Customer.Insert(command, "Create customer");
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new ArgumentException(
                        "This contact number is already registered.",
                        nameof(Customer.ContactNumber));
                }

                throw new InvalidOperationException(
                    "Unable to save customer information due to a database error. Please try again.");
            }
        }

        public void AddFromPortalAccount(Customer customer, int borrowerAccountId)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));
            if (borrowerAccountId <= 0)
                throw new ArgumentException("Select a valid borrower portal account.", nameof(borrowerAccountId));

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();
                    using (SqlTransaction transaction =
                        connection.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            using (SqlCommand insertCommand = CreateCustomerInsertCommand(
                                connection, transaction, customer))
                            {
                                customer.CustomerId = Convert.ToInt32(
                                    insertCommand.ExecuteScalar());
                            }

                            using (var linkCommand = new SqlCommand(@"
                                UPDATE dbo.BorrowerAccounts WITH (UPDLOCK, HOLDLOCK)
                                SET CustomerId = @CustomerId
                                WHERE BorrowerAccountId = @BorrowerAccountId
                                  AND CustomerId IS NULL
                                  AND IsActive = 1
                                  AND EmailVerifiedAt IS NOT NULL;",
                                connection,
                                transaction))
                            {
                                linkCommand.Parameters.Add("@CustomerId", SqlDbType.Int).Value =
                                    customer.CustomerId;
                                linkCommand.Parameters.Add("@BorrowerAccountId", SqlDbType.Int).Value =
                                    borrowerAccountId;

                                if (linkCommand.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(
                                        "This portal account is already linked or is no longer eligible. Search again.");
                                }
                            }

                            AuditWriter.Customer.Record(
                                transaction,
                                "Create customer from borrower portal account",
                                customer.CustomerId);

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
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new ArgumentException(
                        "This contact number is already registered.",
                        nameof(Customer.ContactNumber));
                }

                throw new InvalidOperationException(
                    "Unable to create the customer and link the portal account. Please try again.");
            }
        }

        private static SqlCommand CreateCustomerInsertCommand(
            SqlConnection connection,
            SqlTransaction transaction,
            Customer customer)
        {
            const string query = @"
                INSERT INTO dbo.Customers
                (
                    FirstName, MiddleName, LastName,
                    Address, ContactNumber, EmploymentStatus,
                    EmploymentStartDate, IsActive, IdentificationType,
                    IdentificationNumber, EmployerName, Occupation,
                    MonthlyIncome, CustomerClassification
                )
                OUTPUT INSERTED.CustomerId
                VALUES
                (
                    @FirstName, @MiddleName, @LastName,
                    @Address, @ContactNumber, @EmploymentStatus,
                    @EmploymentStartDate, @IsActive, @IdentificationType,
                    @IdentificationNumber, @EmployerName, @Occupation,
                    @MonthlyIncome, @CustomerClassification
                );";

            var command = new SqlCommand(query, connection, transaction);
            AddNameParameters(command, customer);
            command.Parameters.Add("@Address", SqlDbType.NVarChar, 150).Value = customer.Address;
            command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = customer.ContactNumber;
            command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 50).Value =
                (object)customer.EmploymentStatus ?? DBNull.Value;
            command.Parameters.Add("@EmploymentStartDate", SqlDbType.Date).Value =
                (object)customer.EmploymentStartDate ?? DBNull.Value;
            command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = customer.IsActive;
            command.Parameters.Add("@IdentificationType", SqlDbType.NVarChar, 50).Value =
                (object)customer.IdentificationType ?? DBNull.Value;
            command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 100).Value =
                (object)customer.IdentificationNumber ?? DBNull.Value;
            command.Parameters.Add("@EmployerName", SqlDbType.NVarChar, 150).Value =
                (object)customer.EmployerName ?? DBNull.Value;
            command.Parameters.Add("@Occupation", SqlDbType.NVarChar, 100).Value =
                (object)customer.Occupation ?? DBNull.Value;

            SqlParameter income = command.Parameters.Add("@MonthlyIncome", SqlDbType.Decimal);
            income.Precision = 18;
            income.Scale = 2;
            income.Value = (object)customer.MonthlyIncome ?? DBNull.Value;

            command.Parameters.Add("@CustomerClassification", SqlDbType.NVarChar, 30).Value =
                customer.CustomerClassification;
            return command;
        }

        public void UpdatePersonalInformation(Customer customer)
        {
            ValidateCustomerUpdateTarget(customer);

            const string query = @"
                SET NOCOUNT ON;
                UPDATE dbo.Customers
                SET FirstName = @FirstName,
                    MiddleName = @MiddleName,
                    LastName = @LastName,
                    ContactNumber = @ContactNumber,
                    Address = @Address,
                    IdentificationType = @IdentificationType,
                    IdentificationNumber = @IdentificationNumber,
                    CustomerClassification = @CustomerClassification
                WHERE CustomerId = @CustomerId;
                SELECT @@ROWCOUNT;";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddNameParameters(command, customer);
                    command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = customer.ContactNumber;
                    command.Parameters.Add("@Address", SqlDbType.NVarChar, 150).Value = customer.Address;
                    command.Parameters.Add("@IdentificationType", SqlDbType.NVarChar, 50).Value =
                        (object)customer.IdentificationType ?? DBNull.Value;
                    command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 100).Value =
                        (object)customer.IdentificationNumber ?? DBNull.Value;
                    command.Parameters.Add("@CustomerClassification", SqlDbType.NVarChar, 30).Value =
                        customer.CustomerClassification;
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer.CustomerId;

                    connection.Open();
                    EnsureExactlyOneCustomerUpdated(command, customer.CustomerId, "Update personal information");
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new ArgumentException(
                        "This contact number is already registered to another customer.",
                        nameof(Customer.ContactNumber));
                }

                throw new InvalidOperationException(
                    "Unable to update personal information due to a database error. Please try again.");
            }
        }

        public void UpdateEmploymentInformation(Customer customer)
        {
            ValidateCustomerUpdateTarget(customer);

            const string query = @"
                SET NOCOUNT ON;
                UPDATE dbo.Customers
                SET EmploymentStatus = @EmploymentStatus,
                    EmployerName = @EmployerName,
                    Occupation = @Occupation,
                    MonthlyIncome = @MonthlyIncome,
                    EmploymentStartDate = @EmploymentStartDate
                WHERE CustomerId = @CustomerId;
                SELECT @@ROWCOUNT;";

            try
            {
                using (SqlConnection connection = DatabaseConnection.GetConnection())
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 50).Value =
                        customer.EmploymentStatus;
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

                    command.Parameters.Add("@EmploymentStartDate", SqlDbType.Date).Value =
                        (object)customer.EmploymentStartDate ?? DBNull.Value;
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer.CustomerId;

                    connection.Open();
                    EnsureExactlyOneCustomerUpdated(command, customer.CustomerId, "Update employment information");
                }
            }
            catch (SqlException)
            {
                throw new InvalidOperationException(
                    "Unable to update employment information due to a database error. Please try again.");
            }
        }

        public void UpdatePortalProfileFields(
            Customer customer,
            ICollection<CustomerPortalField> fields)
        {
            ValidateCustomerUpdateTarget(customer);
            if (fields == null || fields.Count == 0)
                throw new ArgumentException("Select at least one field to update.");

            var assignments = new List<string>();
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = connection.CreateCommand())
            {
                command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customer.CustomerId;
                foreach (CustomerPortalField field in fields)
                {
                    switch (field)
                    {
                        case CustomerPortalField.FirstName:
                            assignments.Add("FirstName = @FirstName");
                            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 75).Value = customer.FirstName;
                            break;
                        case CustomerPortalField.MiddleName:
                            assignments.Add("MiddleName = @MiddleName");
                            command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 75).Value = (object)customer.MiddleName ?? DBNull.Value;
                            break;
                        case CustomerPortalField.LastName:
                            assignments.Add("LastName = @LastName");
                            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 75).Value = customer.LastName;
                            break;
                        case CustomerPortalField.ContactNumber:
                            assignments.Add("ContactNumber = @ContactNumber");
                            command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = customer.ContactNumber;
                            break;
                        case CustomerPortalField.Address:
                            assignments.Add("Address = @Address");
                            command.Parameters.Add("@Address", SqlDbType.NVarChar, 150).Value = customer.Address;
                            break;
                        case CustomerPortalField.EmploymentStatus:
                            assignments.Add("EmploymentStatus = @EmploymentStatus");
                            command.Parameters.Add("@EmploymentStatus", SqlDbType.NVarChar, 30).Value = customer.EmploymentStatus;
                            break;
                        case CustomerPortalField.EmployerName:
                            assignments.Add("EmployerName = @EmployerName");
                            command.Parameters.Add("@EmployerName", SqlDbType.NVarChar, 150).Value = (object)customer.EmployerName ?? DBNull.Value;
                            break;
                        case CustomerPortalField.Occupation:
                            assignments.Add("Occupation = @Occupation");
                            command.Parameters.Add("@Occupation", SqlDbType.NVarChar, 100).Value = (object)customer.Occupation ?? DBNull.Value;
                            break;
                        case CustomerPortalField.MonthlyIncome:
                            assignments.Add("MonthlyIncome = @MonthlyIncome");
                            command.Parameters.Add("@MonthlyIncome", SqlDbType.Decimal).Value = (object)customer.MonthlyIncome ?? DBNull.Value;
                            break;
                        case CustomerPortalField.EmploymentStartDate:
                            assignments.Add("EmploymentStartDate = @EmploymentStartDate");
                            command.Parameters.Add("@EmploymentStartDate", SqlDbType.Date).Value = (object)customer.EmploymentStartDate ?? DBNull.Value;
                            break;
                        default:
                            throw new ArgumentException("A selected portal field cannot be updated.");
                    }
                }

                command.CommandText = "SET NOCOUNT ON; UPDATE dbo.Customers SET " +
                    string.Join(", ", assignments) +
                    " WHERE CustomerId = @CustomerId; SELECT @@ROWCOUNT;";
                connection.Open();
                try
                {
                    int updated = AuditWriter.Customer.Change(
                        command, "Accept portal profile changes", customer.CustomerId, scalarCount: true);
                    if (updated != 1)
                        throw new InvalidOperationException("Customer record was not updated.");
                }
                catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new ArgumentException(
                        "The selected portal information conflicts with another customer record.");
                }
                catch (SqlException)
                {
                    throw new InvalidOperationException(
                        "Unable to update customer information due to a database error. Please try again.");
                }
            }
        }

        private static void ValidateCustomerUpdateTarget(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (customer.CustomerId <= 0)
            {
                throw new ArgumentException("Invalid customer ID.", nameof(Customer.CustomerId));
            }
        }

        private static void EnsureExactlyOneCustomerUpdated(SqlCommand command, int id, string action)
        {
            int rowsAffected = AuditWriter.Customer.Change(command, action, id, scalarCount: true);
            if (rowsAffected != 1)
            {
                throw new InvalidOperationException(
                    rowsAffected == 0
                        ? "Customer does not exist."
                        : "The customer update affected an unexpected number of records.");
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
                    FirstName = @FirstName,
                    MiddleName = @MiddleName,
                    LastName = @LastName,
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
                        AddNameParameters(command, customer);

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

                        int rowsAffected = AuditWriter.Customer.Change(command, "Update customer", customer.CustomerId);

                        if (rowsAffected == 0)
                        {
                            throw new InvalidOperationException("Customer no longer exists.");
                        }
                    }
                }

            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    throw new ArgumentException(
                        "This contact number is already registered to another customer.",
                        nameof(Customer.ContactNumber));
                }

                throw new InvalidOperationException(
                    "Unable to update customer information due to a database error. Please try again.");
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

                    int rowsAffected = AuditWriter.Customer.Change(command, "Deactivate customer", customerId);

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

                        int rowsAffected = AuditWriter.Customer.Change(command, "Activate customer", customerId);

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
                    FirstName, MiddleName, LastName,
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
                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                                MiddleName = reader.IsDBNull(reader.GetOrdinal("MiddleName")) ? null : reader.GetString(reader.GetOrdinal("MiddleName")),
                                LastName = reader.GetString(reader.GetOrdinal("LastName")),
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

        private static void AddNameParameters(SqlCommand command, Customer customer)
        {
            command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 75).Value = customer.FirstName;
            command.Parameters.Add("@MiddleName", SqlDbType.NVarChar, 75).Value =
                (object)customer.MiddleName ?? DBNull.Value;
            command.Parameters.Add("@LastName", SqlDbType.NVarChar, 75).Value = customer.LastName;
        }

        public bool ContactNumberExists(string contactNumber)
        {
            return ContactNumberExists(contactNumber, null);
        }

        public bool ContactNumberExists(string contactNumber, int excludeCustomerId)
        {
            return ContactNumberExists(contactNumber, (int?)excludeCustomerId);
        }

        private bool ContactNumberExists(string contactNumber, int? excludeCustomerId)
        {
            const string query = @"
                SELECT TOP (1) 1
                FROM dbo.Customers c
                CROSS APPLY
                (
                    SELECT REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
                        LTRIM(RTRIM(c.ContactNumber)), ' ', ''), '-', ''),
                        CHAR(9), ''), CHAR(10), ''), CHAR(13), '') AS CompactNumber
                ) normalized
                CROSS APPLY
                (
                    SELECT CASE WHEN LEFT(normalized.CompactNumber, 3) = '+63'
                                THEN '0' + SUBSTRING(normalized.CompactNumber, 4, 20)
                                ELSE normalized.CompactNumber END AS CanonicalNumber
                ) canonical
                WHERE canonical.CanonicalNumber = @ContactNumber
                  AND (@ExcludeCustomerId IS NULL OR c.CustomerId <> @ExcludeCustomerId)";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ContactNumber", SqlDbType.VarChar, 20).Value = contactNumber;
                command.Parameters.Add("@ExcludeCustomerId", SqlDbType.Int).Value =
                    (object)excludeCustomerId ?? DBNull.Value;

                connection.Open();
                return command.ExecuteScalar() != null;
            }
        }

        public bool IdentificationExists(
            string identificationType,
            string normalizedIdentificationNumber,
            int? excludeCustomerId)
        {
            const string query = @"
                SELECT TOP (1) 1
                FROM dbo.Customers c
                CROSS APPLY
                (
                    SELECT UPPER(LTRIM(RTRIM(c.IdentificationType))) AS NormalizedType,
                           UPPER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(
                               LTRIM(RTRIM(c.IdentificationNumber)), ' ', ''), '-', ''), '/', ''), '.', ''),
                               NCHAR(9), ''), NCHAR(10), ''), NCHAR(13), '')) AS NormalizedNumber
                ) normalized
                WHERE normalized.NormalizedType = @IdentificationType
                  AND normalized.NormalizedNumber = @IdentificationNumber
                  AND (@ExcludeCustomerId IS NULL OR c.CustomerId <> @ExcludeCustomerId)";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@IdentificationType", SqlDbType.NVarChar, 50).Value =
                    identificationType;
                command.Parameters.Add("@IdentificationNumber", SqlDbType.NVarChar, 100).Value =
                    normalizedIdentificationNumber;
                command.Parameters.Add("@ExcludeCustomerId", SqlDbType.Int).Value =
                    (object)excludeCustomerId ?? DBNull.Value;

                connection.Open();
                return command.ExecuteScalar() != null;
            }
        }

    }
}
