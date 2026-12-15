
using LendingSystem.Managers;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace LendingSystem.Data
{
    public class OnlineLoanSubmissionRepository
    {
        private readonly Func<DbConnection> connectionFactory;

        public OnlineLoanSubmissionRepository(
            Func<DbConnection> connectionFactory)
        {
            this.connectionFactory = connectionFactory;
        }

        public List<OnlineLoanSubmission> GetAll(
            string status = null)
        {
            var submissions = new List<OnlineLoanSubmission>();

            using (var connection = connectionFactory())
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                        SELECT
                            s.SubmissionId,
                            s.BorrowerAccountId,
                            ba.CustomerId,
                            COALESCE(c.Fullname, ba.FullName)
                                AS BorrowerName,
                            COALESCE(c.FirstName, ba.FirstName) AS BorrowerFirstName,
                            COALESCE(c.MiddleName, ba.MiddleName) AS BorrowerMiddleName,
                            COALESCE(c.LastName, ba.LastName) AS BorrowerLastName,
                            ba.Email,
                            bp.Address,
                            bp.EmploymentStatus,
                            bp.EmployerName,
                            bp.Occupation,
                            bp.MonthlyIncome,
                            s.DeclaredMonthlyIncome,
                            s.DeclaredMonthlyExpenses,
                            bp.EmploymentStartDate,
                            COALESCE(c.ContactNumber, ba.ContactNumber)
                                AS ContactNumber,
                            s.LoanProductTermId,
                            p.ProductName,
                            t.TermMonths,
                            s.RequestedAmount,
                            s.LoanPurpose,
                            s.DesiredReleaseDate,
                            s.CollateralDescription,
                            s.CollateralEstimatedValue,
                            s.CollateralOwner,
                            s.SubmissionStatus,
                            s.SubmittedAt,
                            s.ReviewedBy,
                            s.ReviewedAt,
                            s.ReviewRemarks,
                            s.ApplicationId
                        FROM dbo.OnlineLoanSubmissions s

                        INNER JOIN dbo.BorrowerAccounts ba
                            ON s.BorrowerAccountId =
                               ba.BorrowerAccountId

                        LEFT JOIN dbo.BorrowerProfiles bp
                                ON s.BorrowerAccountId = 
                                   bp.BorrowerAccountId

                        LEFT JOIN dbo.Customers c
                            ON ba.CustomerId = c.CustomerId

                        INNER JOIN dbo.LoanProductTerms t
                            ON s.LoanProductTermId =
                               t.LoanProductTermId

                        INNER JOIN dbo.LoanProducts p
                            ON t.LoanProductId =
                               p.LoanProductId

                        WHERE (@Status IS NULL
                            OR s.SubmissionStatus = @Status)

                        ORDER BY s.SubmittedAt DESC,
                                 s.SubmissionId DESC";

                    var parameter = command.CreateParameter();

                    parameter.ParameterName = "@Status";
                    parameter.DbType = System.Data.DbType.String;
                    parameter.Size = 30;
                    parameter.Value =
                        string.IsNullOrWhiteSpace(status) ||
                        status == "All Statuses"
                            ? (object)DBNull.Value
                            : status;

                    command.Parameters.Add(parameter);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            submissions.Add(MapSubmission(reader));
                        }
                    }
                }
            }

            return submissions;
        }

        private OnlineLoanSubmission MapSubmission(
            DbDataReader reader)
        {
            return new OnlineLoanSubmission
            {
                SubmissionId =
                    Convert.ToInt32(reader["SubmissionId"]),

                BorrowerAccountId =
                    Convert.ToInt32(reader["BorrowerAccountId"]),

                CustomerId =
                    GetNullableInt(reader["CustomerId"]),

                BorrowerName =
                    Convert.ToString(reader["BorrowerName"]),
                BorrowerFirstName = Convert.ToString(reader["BorrowerFirstName"]),
                BorrowerMiddleName = reader["BorrowerMiddleName"] == DBNull.Value
                    ? null : Convert.ToString(reader["BorrowerMiddleName"]),
                BorrowerLastName = Convert.ToString(reader["BorrowerLastName"]),

                Email =
                    Convert.ToString(reader["Email"]),
                Address =
                    Convert.ToString(reader["Address"]),

                EmploymentStatus =
                    Convert.ToString(reader["EmploymentStatus"]),

                EmployerName =
                    Convert.ToString(reader["EmployerName"]),

                Occupation =
                    Convert.ToString(reader["Occupation"]),

                DeclaredMonthlyIncome = reader["DeclaredMonthlyIncome"] as decimal?,
                DeclaredMonthlyExpenses = reader["DeclaredMonthlyExpenses"] as decimal?,
                MonthlyIncome =
                    reader["MonthlyIncome"] == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(reader["MonthlyIncome"]),

                EmploymentStartDate =
                    GetNullableDate(reader["EmploymentStartDate"]),

                ContactNumber =
                    Convert.ToString(reader["ContactNumber"]),

                LoanProductTermId =
                    Convert.ToInt32(reader["LoanProductTermId"]),

                ProductName =
                    Convert.ToString(reader["ProductName"]),

                TermMonths =
                    Convert.ToInt32(reader["TermMonths"]),

                RequestedAmount =
                    Convert.ToDecimal(reader["RequestedAmount"]),

                LoanPurpose =
                    Convert.ToString(reader["LoanPurpose"]),

                DesiredReleaseDate =
                    GetNullableDate(reader["DesiredReleaseDate"]),

                CollateralDescription =
                    Convert.ToString(reader["CollateralDescription"]),

                CollateralEstimatedValue =
                    reader["CollateralEstimatedValue"] == DBNull.Value
                        ? (decimal?)null
                        : Convert.ToDecimal(
                            reader["CollateralEstimatedValue"]),

                CollateralOwner =
                    Convert.ToString(reader["CollateralOwner"]),

                SubmissionStatus =
                    Convert.ToString(reader["SubmissionStatus"]),

                SubmittedAt =
                    Convert.ToDateTime(reader["SubmittedAt"]),

                ReviewedBy =
                    GetNullableInt(reader["ReviewedBy"]),

                ReviewedAt =
                    GetNullableDate(reader["ReviewedAt"]),

                ReviewRemarks =
                    Convert.ToString(reader["ReviewRemarks"]),

                ApplicationId =
                    GetNullableInt(reader["ApplicationId"])


            };
        }

        private int? GetNullableInt(object value)
        {
            return value == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(value);
        }

        private DateTime? GetNullableDate(object value)
        {
            return value == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(value);
        }



        public bool StartReview(int submissionId, int userId)
        {
            return UpdateReviewStatus(
                submissionId,
                userId,
                "Submitted",
                "Under Review",
                "Review started.");
        }


        private const string IdentityFields = @"
                    ba.CustomerId AS LinkedId,
                    ba.FullName AS AccountName,
                    ba.FirstName AS AccountFirstName,
                    ba.MiddleName AS AccountMiddleName,
                    ba.LastName AS AccountLastName,
                    ba.ContactNumber AS AccountPhone,
                    c.Fullname AS CustomerName,
                    c.FirstName AS CustomerFirstName,
                    c.MiddleName AS CustomerMiddleName,
                    c.LastName AS CustomerLastName,
                    c.ContactNumber AS CustomerPhone";

        private static bool CheckIdentity(DbDataReader reader)
        {
            bool matches = OnlineLoanSubmissionManager.MatchesIdentity(
                PersonNameFormatter.Format(
                    Convert.ToString(reader["AccountFirstName"]),
                    Convert.ToString(reader["AccountMiddleName"]),
                    Convert.ToString(reader["AccountLastName"])),
                Convert.ToString(reader["AccountPhone"]),
                PersonNameFormatter.Format(
                    Convert.ToString(reader["CustomerFirstName"]),
                    Convert.ToString(reader["CustomerMiddleName"]),
                    Convert.ToString(reader["CustomerLastName"])),
                Convert.ToString(reader["CustomerPhone"]));
            if (!matches && reader["LinkedId"] == DBNull.Value)
                throw new InvalidOperationException(
                    "Name and mobile number must both match before linking. Verify the borrower's records first.");

            return matches;
        }

        private const string EligibleCustomerSource = @"
                FROM dbo.Customers c

                INNER JOIN dbo.OnlineLoanSubmissions s
                    ON s.SubmissionId = @SubmissionId

                INNER JOIN dbo.BorrowerAccounts ba
                    ON s.BorrowerAccountId = ba.BorrowerAccountId";

        private const string EligibilityFilter = @"
                WHERE c.IsActive = 1
                    AND s.ApplicationId IS NULL
                    AND s.SubmissionStatus = 'Under Review'
                    AND ba.IsActive = 1
                    AND ba.EmailVerifiedAt IS NOT NULL
                    AND (
                        ba.CustomerId IS NULL
                        OR ba.CustomerId = c.CustomerId
                    )
                    AND NOT EXISTS (
                        SELECT 1
                        FROM dbo.BorrowerAccounts other
                        WHERE other.CustomerId = c.CustomerId
                            AND other.BorrowerAccountId
                                <> ba.BorrowerAccountId
                    )";

        internal List<Customer> FindCustomers(int submissionId, string search)
        {
            var customers = new List<Customer>();
            using (var connection = connectionFactory())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT TOP (25) c.CustomerId, c.Address, c.IdentificationType,"
                    + IdentityFields + EligibleCustomerSource + EligibilityFilter + @"
                    AND (
                        (@Search = '' AND (
                            ba.CustomerId = c.CustomerId
                            OR c.Fullname = ba.FullName
                            OR (NULLIF(ba.ContactNumber, '') IS NOT NULL AND
                                c.ContactNumber = REPLACE(REPLACE(REPLACE(ba.ContactNumber, '+63', '0'), ' ', ''), '-', ''))
                        ))
                        OR (@Search <> '' AND (
                            CHARINDEX(@Search, c.Fullname) > 0
                            OR CHARINDEX(@Search, c.ContactNumber) > 0
                        ))
                    )
                    ORDER BY c.Fullname, c.CustomerId";

                var submission = command.CreateParameter();
                submission.ParameterName = "@SubmissionId";
                submission.Value = submissionId;
                command.Parameters.Add(submission);
                var term = command.CreateParameter();
                term.ParameterName = "@Search";
                term.Value = search;
                command.Parameters.Add(term);
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        customers.Add(new Customer
                        {
                            CustomerId = Convert.ToInt32(reader["CustomerId"]),
                            FirstName = Convert.ToString(reader["CustomerFirstName"]),
                            MiddleName = reader["CustomerMiddleName"] == DBNull.Value
                                ? null : Convert.ToString(reader["CustomerMiddleName"]),
                            LastName = Convert.ToString(reader["CustomerLastName"]),
                            ContactNumber = Convert.ToString(reader["CustomerPhone"])
                        });
                }
            }
            return customers;
        }

        public CustomerComparison FindCustomer(int submissionId, int customerId)
        {
            using (var connection = connectionFactory())
            using (var command = connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT c.CustomerId, c.IdentificationType,
                        c.Address, c.EmploymentStatus, c.EmployerName, c.Occupation,
                        c.MonthlyIncome, c.EmploymentStartDate,
                        bp.Address AS PortalAddress, bp.EmploymentStatus AS PortalEmploymentStatus,
                        bp.EmployerName AS PortalEmployerName, bp.Occupation AS PortalOccupation,
                        bp.MonthlyIncome AS PortalMonthlyIncome, bp.EmploymentStartDate AS PortalEmploymentStartDate,"
                    + IdentityFields + EligibleCustomerSource + @"
                    LEFT JOIN dbo.BorrowerProfiles bp ON bp.BorrowerAccountId = ba.BorrowerAccountId"
                    + EligibilityFilter + " AND c.CustomerId = @CustomerId";
                var submission = command.CreateParameter();
                submission.ParameterName = "@SubmissionId";
                submission.Value = submissionId;
                command.Parameters.Add(submission);

                var customer = command.CreateParameter();
                customer.ParameterName = "@CustomerId";
                customer.Value = customerId;
                command.Parameters.Add(customer);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new CustomerComparison
                    {
                        LinkedMismatch = !CheckIdentity(reader),
                        Portal = ReadProfile(reader, "Portal", "AccountFirstName", "AccountMiddleName", "AccountLastName", "AccountPhone"),
                        Record = ReadProfile(reader, "", "CustomerFirstName", "CustomerMiddleName", "CustomerLastName", "CustomerPhone")
                    };
                }
            }
        }

        private Customer ReadProfile(
            DbDataReader reader,
            string prefix,
            string firstName,
            string middleName,
            string lastName,
            string phone)
        {
            return new Customer
            {
                FirstName = Convert.ToString(reader[firstName]),
                MiddleName = reader[middleName] == DBNull.Value
                    ? null : Convert.ToString(reader[middleName]),
                LastName = Convert.ToString(reader[lastName]),
                ContactNumber = Convert.ToString(reader[phone]),
                Address = Convert.ToString(reader[prefix + "Address"]),
                EmploymentStatus = Convert.ToString(reader[prefix + "EmploymentStatus"]),
                EmployerName = Convert.ToString(reader[prefix + "EmployerName"]),
                Occupation = Convert.ToString(reader[prefix + "Occupation"]),
                MonthlyIncome = reader[prefix + "MonthlyIncome"] == DBNull.Value
                    ? (decimal?)null : Convert.ToDecimal(reader[prefix + "MonthlyIncome"]),
                EmploymentStartDate = GetNullableDate(reader[prefix + "EmploymentStartDate"]),
                IdentificationType = prefix == "" ? Convert.ToString(reader["IdentificationType"]) : null
            };
        }

        internal int ConvertToApplication(
            int submissionId,
            int customerId,
            int userId,
            string remarks)
        {
            if (submissionId <= 0 || customerId <= 0 || userId <= 0)
                throw new ArgumentException("Invalid conversion details.");

            remarks = (remarks ?? string.Empty).Trim();

            if (remarks.Length == 0 || remarks.Length > 500)
                throw new ArgumentException(
                    "Provide verification remarks of up to 500 characters.");

            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction(
                    IsolationLevel.Serializable))
                {
                    LoanApplication application;
                    int borrowerAccountId;

                    // Validate submission and customer eligibility

                    string query = @"
                SELECT
                    s.*,
                    CASE WHEN EXISTS (
                        SELECT 1
                        FROM dbo.OnlineLoanSubmissions prior
                        JOIN dbo.LoanApplications a ON a.ApplicationId = prior.ApplicationId
                        WHERE prior.BorrowerAccountId = s.BorrowerAccountId
                          AND prior.SubmissionStatus = 'Converted'
                          AND prior.LoanProductTermId = s.LoanProductTermId
                          AND prior.RequestedAmount = s.RequestedAmount
                          AND prior.LoanPurpose = s.LoanPurpose
                          AND (prior.DesiredReleaseDate = s.DesiredReleaseDate OR
                              (prior.DesiredReleaseDate IS NULL AND s.DesiredReleaseDate IS NULL))
                          AND a.ApplicationStatus IN ('Pending', 'Under Review', 'Approved')
                          AND NOT EXISTS (
                              SELECT 1 FROM dbo.Loans l WHERE l.ApplicationId = a.ApplicationId
                              AND l.DisbursementDate IS NOT NULL AND l.DisbursedBy IS NOT NULL
                          )
                    ) THEN 1 ELSE 0 END AS AlreadyConverted,
                    p.RequiresCollateral," + IdentityFields + @"
                FROM dbo.OnlineLoanSubmissions s
                    WITH (UPDLOCK, HOLDLOCK)

                INNER JOIN dbo.BorrowerAccounts ba
                    WITH (UPDLOCK, HOLDLOCK)
                    ON s.BorrowerAccountId = ba.BorrowerAccountId

                INNER JOIN dbo.BorrowerProfiles bp
                    ON ba.BorrowerAccountId = bp.BorrowerAccountId

                INNER JOIN dbo.LoanProductTerms t
                    ON s.LoanProductTermId = t.LoanProductTermId

                INNER JOIN dbo.LoanProducts p
                    ON t.LoanProductId = p.LoanProductId

                INNER JOIN dbo.Customers c
                    WITH (UPDLOCK, HOLDLOCK)
                    ON c.CustomerId = @CustomerId

                WHERE s.SubmissionId = @SubmissionId
                    AND s.SubmissionStatus = 'Under Review'
                    AND s.ApplicationId IS NULL
                    AND ba.IsActive = 1
                    AND ba.EmailVerifiedAt IS NOT NULL
                    AND c.IsActive = 1
                    AND p.IsActive = 1
                    AND (
                        ba.CustomerId IS NULL
                        OR ba.CustomerId = @CustomerId
                    )
                    AND NOT EXISTS (
                        SELECT 1
                        FROM dbo.BorrowerAccounts other
                        WHERE other.CustomerId = @CustomerId
                            AND other.BorrowerAccountId
                                <> ba.BorrowerAccountId
                    )";

                    using (var command = new SqlCommand(
                        query, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@SubmissionId", SqlDbType.Int)
                            .Value = submissionId;

                        command.Parameters.Add(
                            "@CustomerId", SqlDbType.Int)
                            .Value = customerId;

                        using (var reader = command.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new InvalidOperationException(
                                    "Submission or customer is no longer eligible for conversion.");
                            }

                            CheckIdentity(reader);
                            if (Convert.ToBoolean(reader["AlreadyConverted"]))
                                throw new InvalidOperationException(
                                    "A matching request already has an application in progress. Review it before proceeding.");

                            borrowerAccountId =
                                Convert.ToInt32(reader["BorrowerAccountId"]);

                            application = new LoanApplication
                            {
                                CustomerId = customerId,

                                LoanProductTermId = Convert.ToInt32(
                                    reader["LoanProductTermId"]),

                                RequestedAmount = Convert.ToDecimal(
                                    reader["RequestedAmount"]),

                                LoanPurpose = Convert.ToString(
                                    reader["LoanPurpose"]),

                                DesiredReleaseDate = GetNullableDate(
                                    reader["DesiredReleaseDate"]),

                                CollateralDescription = Convert.ToString(
                                    reader["CollateralDescription"]),

                                CollateralEstimatedValue =
                                    reader["CollateralEstimatedValue"] == DBNull.Value
                                        ? (decimal?)null
                                        : Convert.ToDecimal(
                                            reader["CollateralEstimatedValue"]),

                                CollateralOwner = Convert.ToString(
                                    reader["CollateralOwner"]),

                                ApplicationStatus = "Pending"
                            };

                            if (Convert.ToBoolean(
                                reader["RequiresCollateral"]))
                            {
                                if (string.IsNullOrWhiteSpace(
                                        application.CollateralDescription) ||
                                    string.IsNullOrWhiteSpace(
                                        application.CollateralOwner) ||
                                    !application.CollateralEstimatedValue.HasValue ||
                                    application.CollateralEstimatedValue.Value <= 0)
                                {
                                    throw new InvalidOperationException(
                                        "Required collateral information is incomplete.");
                                }
                            }
                        }
                    }

                    // Reuse existing application validation

                    LoanApplicationManager.ValidateApplication(
                        application);

                    // Create official application using existing repository

                    var applicationRepository =
                        new LoanApplicationRepository();

                    int applicationId = applicationRepository.Add(
                        application,
                        connection,
                        transaction);

                    // Link account, update submission and record history

                    string updateQuery = @"
                UPDATE dbo.BorrowerAccounts
                SET CustomerId = @CustomerId
                WHERE BorrowerAccountId = @BorrowerAccountId
                    AND CustomerId IS NULL;

                IF @@ROWCOUNT <> 1 AND NOT EXISTS (
                    SELECT 1
                    FROM dbo.BorrowerAccounts
                    WHERE BorrowerAccountId = @BorrowerAccountId
                        AND CustomerId = @CustomerId
                )
                    THROW 50001, 'Customer linking failed.', 1;

                UPDATE dbo.OnlineLoanSubmissions
                SET SubmissionStatus = 'Converted',
                    ApplicationId = @ApplicationId,
                    ReviewedBy = @UserId,
                    ReviewedAt = SYSDATETIME(),
                    ReviewRemarks = @Remarks
                WHERE SubmissionId = @SubmissionId
                    AND SubmissionStatus = 'Under Review'
                    AND ApplicationId IS NULL;

                IF @@ROWCOUNT <> 1
                    THROW 50002, 'Submission conversion failed.', 1;
                INSERT INTO dbo.OnlineLoanSubmissionHistory
                    (
                        SubmissionId,
                        PreviousStatus,
                        NewStatus,
                        Remarks,
                        ChangedByUserId
                    )
                    VALUES
                    (
                        @SubmissionId,
                        'Under Review',
                        'Converted',
                        @Remarks,
                        @UserId
                    );

                INSERT INTO dbo.LoanApplicationHistory
                (
                    ApplicationId,
                    PreviousStatus,
                    NewStatus,
                    Remarks,
                    ChangedBy
                )
                VALUES
                (
                    @ApplicationId,
                    NULL,
                    'Pending',
                    CONCAT(
                        'Converted from online submission #',
                        @SubmissionId,
                        '. Customer ID: ',
                        @CustomerId
                    ),
                    @UserId
                );";

                    using (var command = new SqlCommand(
                        updateQuery, connection, transaction))
                    {
                        command.Parameters.Add(
                            "@CustomerId", SqlDbType.Int)
                            .Value = customerId;

                        command.Parameters.Add(
                            "@BorrowerAccountId", SqlDbType.Int)
                            .Value = borrowerAccountId;

                        command.Parameters.Add(
                            "@ApplicationId", SqlDbType.Int)
                            .Value = applicationId;

                        command.Parameters.Add(
                            "@SubmissionId", SqlDbType.Int)
                            .Value = submissionId;

                        command.Parameters.Add(
                            "@UserId", SqlDbType.Int)
                            .Value = userId;

                        command.Parameters.Add(
                            "@Remarks", SqlDbType.NVarChar, 500)
                            .Value = remarks;

                        command.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    return applicationId;
                }
            }
        }


        public bool RejectSubmission(
    int submissionId,
    int userId,
    string remarks)
        {
            return UpdateReviewStatus(
                submissionId,
                userId,
                "Under Review",
                "Rejected",
                remarks);
        }

        public bool RequestRevision(
      int submissionId,
      int userId,
      string remarks)
        {
            return UpdateReviewStatus(
                submissionId,
                userId,
                "Under Review",
                "Needs Revision",
                remarks);
        }

        private bool UpdateReviewStatus(
            int submissionId,
            int userId,
            string previousStatus,
            string newStatus,
            string remarks)
        {
            using (var connection = connectionFactory())
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                using (var command = connection.CreateCommand())
                {
                    command.Transaction = transaction;

                    command.CommandText = @"
                SET NOCOUNT ON;

                UPDATE dbo.OnlineLoanSubmissions
                SET SubmissionStatus = @NewStatus,
                    ReviewedBy = @UserId,
                    ReviewedAt = SYSDATETIME(),
                    ReviewRemarks = @Remarks,
                    BorrowerRevisionMessage =
                        CASE
                            WHEN @NewStatus = 'Needs Revision'
                            THEN @Remarks
                            ELSE NULL
                        END
                WHERE SubmissionId = @SubmissionId
                    AND SubmissionStatus = @PreviousStatus
                    AND ApplicationId IS NULL;

                IF @@ROWCOUNT = 1
                BEGIN

                    INSERT INTO dbo.OnlineLoanSubmissionHistory
                    (
                        SubmissionId,
                        PreviousStatus,
                        NewStatus,
                        Remarks,
                        ChangedByUserId
                    )
                    VALUES
                    (
                        @SubmissionId,
                        @PreviousStatus,
                        @NewStatus,
                        @Remarks,
                        @UserId
                    );

                    SELECT CAST(1 AS BIT);
                END
                ELSE
                    SELECT CAST(0 AS BIT);";

                    void AddParameter(string name, object value)
                    {
                        var parameter = command.CreateParameter();
                        parameter.ParameterName = name;
                        parameter.Value = value ?? DBNull.Value;
                        command.Parameters.Add(parameter);
                    }

                    AddParameter("@SubmissionId", submissionId);
                    AddParameter("@UserId", userId);
                    AddParameter("@PreviousStatus", previousStatus);
                    AddParameter("@NewStatus", newStatus);

                    var reason = command.CreateParameter();
                    reason.ParameterName = "@Remarks";
                    reason.DbType = System.Data.DbType.String;
                    reason.Size = 500;
                    reason.Value = (object)remarks ?? DBNull.Value;
                    command.Parameters.Add(reason);

                    bool updated = Convert.ToBoolean(
                        command.ExecuteScalar());

                    transaction.Commit();

                    return updated;
                }
            }
        }

        public System.Data.DataTable GetHistory(int submissionId)
        {
            using (var connection = connectionFactory())
            {
                connection.Open();

                using (var command = connection.CreateCommand())
                {
                    command.CommandText = @"
                SELECT
                    h.ChangedAt AS [Date and Time],
                    h.PreviousStatus AS [Previous Status],
                    h.NewStatus AS [New Status],
                    CASE
                        WHEN h.ChangedByUserId IS NOT NULL THEN
                            COALESCE(NULLIF(LTRIM(RTRIM(u.FullName)), ''), CONCAT('Staff #', h.ChangedByUserId))
                        WHEN h.ChangedByBorrowerId IS NOT NULL THEN
                            COALESCE(NULLIF(LTRIM(RTRIM(ba.FullName)), ''), CONCAT('Borrower #', h.ChangedByBorrowerId))
                        ELSE 'Unknown'
                    END AS [Performed By],
                    h.Remarks
                FROM dbo.OnlineLoanSubmissionHistory h
                LEFT JOIN dbo.Users u ON u.UserId = h.ChangedByUserId
                LEFT JOIN dbo.BorrowerAccounts ba ON ba.BorrowerAccountId = h.ChangedByBorrowerId
                WHERE h.SubmissionId = @SubmissionId
                ORDER BY h.HistoryId DESC";

                    var parameter = command.CreateParameter();
                    parameter.ParameterName = "@SubmissionId";
                    parameter.Value = submissionId;
                    command.Parameters.Add(parameter);

                    using (var reader = command.ExecuteReader())
                    {
                        var table = new System.Data.DataTable();
                        table.Load(reader);

                        return table;
                    }
                }
            }
        }


    }
}
