
using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    public class LoanApplicationRepository : ILoanApplicationRepository
    {
        public List<LoanApplication> GetAll()
        {
            List<LoanApplication> applications = new List<LoanApplication>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    
                            SELECT
                                la.*,
                                c.Fullname AS CustomerName,
                                lp.ProductName AS LoanProductName,
                                lpt.TermMonths,
                                latestEvaluation.CreditScore AS LatestCreditScore,
                                latestEvaluation.ExistingLoanCount AS LatestExistingLoanCount,
                                latestEvaluation.EvaluationResult AS LatestEvaluationResult
                            FROM LoanApplications la
                            INNER JOIN Customers c
                                ON la.CustomerId = c.CustomerId
                            INNER JOIN LoanProductTerms lpt
                                ON la.LoanProductTermId = lpt.LoanProductTermId
                            INNER JOIN LoanProducts lp
                                ON lpt.LoanProductId = lp.LoanProductId
                            OUTER APPLY
                            (
                                SELECT TOP 1
                                    le.CreditScore,
                                    le.ExistingLoanCount,
                                    le.EvaluationResult
                                FROM LoanEvaluations le
                                WHERE le.ApplicationId = la.ApplicationId
                                ORDER BY le.EvaluatedAt DESC, le.EvaluationId DESC
                            ) latestEvaluation
                            ORDER BY la.ApplicationDate DESC
                            ";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            applications.Add(MapApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }

        public LoanApplication GetById(int applicationId)
        {
            LoanApplication application = null;

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                        SELECT
                            la.*,
                            COALESCE(la.DeclaredMonthlyIncome, portalData.DeclaredMonthlyIncome)
                                AS EffectiveDeclaredMonthlyIncome,
                            COALESCE(la.DeclaredMonthlyExpenses, portalData.DeclaredMonthlyExpenses)
                                AS EffectiveDeclaredMonthlyExpenses,
                            portalData.PortalProfileIncome,
                            c.Fullname AS CustomerName,
                            lp.ProductName AS LoanProductName,
                            lpt.TermMonths,
                            latestEvaluation.CreditScore AS LatestCreditScore,
                            latestEvaluation.ExistingLoanCount AS LatestExistingLoanCount,
                            latestEvaluation.EvaluationResult AS LatestEvaluationResult
                        FROM LoanApplications la
                        INNER JOIN Customers c
                            ON la.CustomerId = c.CustomerId
                        INNER JOIN LoanProductTerms lpt
                            ON la.LoanProductTermId = lpt.LoanProductTermId
                        INNER JOIN LoanProducts lp
                            ON lpt.LoanProductId = lp.LoanProductId
                        OUTER APPLY
                        (
                            SELECT TOP 1
                                le.CreditScore,
                                le.ExistingLoanCount,
                                le.EvaluationResult
                            FROM LoanEvaluations le
                            WHERE le.ApplicationId = la.ApplicationId
                            ORDER BY le.EvaluatedAt DESC, le.EvaluationId DESC
                        ) latestEvaluation
                        OUTER APPLY (
                            SELECT TOP (1) s.DeclaredMonthlyIncome, s.DeclaredMonthlyExpenses,
                                bp.MonthlyIncome AS PortalProfileIncome
                            FROM dbo.OnlineLoanSubmissions s
                            JOIN dbo.BorrowerAccounts ba ON ba.BorrowerAccountId = s.BorrowerAccountId
                            LEFT JOIN dbo.BorrowerProfiles bp ON bp.BorrowerAccountId = ba.BorrowerAccountId
                            WHERE s.ApplicationId = la.ApplicationId AND ba.CustomerId = la.CustomerId
                                AND s.SubmissionStatus = 'Converted'
                            ORDER BY s.SubmissionId DESC
                        ) portalData
                        WHERE la.ApplicationId = @ApplicationId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            application = MapApplication(reader);
                            application.DeclaredMonthlyIncome = reader["EffectiveDeclaredMonthlyIncome"] as decimal?;
                            application.DeclaredMonthlyExpenses = reader["EffectiveDeclaredMonthlyExpenses"] as decimal?;
                            application.PortalProfileIncome = reader["PortalProfileIncome"] as decimal?;
                        }
                    }
                }
            }

            return application;
        }


        public int Add(LoanApplication application)
        {
            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        int applicationId = Add(
                            application, connection, transaction);

                        transaction.Commit();

                        return applicationId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public int Add(
            LoanApplication application,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            EnsureAmountWithinProductLimits(
                connection,
                transaction,
                application.LoanProductTermId,
                application.RequestedAmount,
                "Requested amount");

            string insertApplicationQuery = @"
        INSERT INTO LoanApplications
        (
            CustomerId,
            LoanProductTermId,
            RequestedAmount,
            LoanPurpose,
            DesiredReleaseDate,
            CoMakerCustomerId,
            CollateralDescription,
            CollateralEstimatedValue,
            CollateralOwner
        )
        OUTPUT INSERTED.ApplicationId
        VALUES
        (
            @CustomerId,
            @LoanProductTermId,
            @RequestedAmount,
            @LoanPurpose,
            @DesiredReleaseDate,
            @CoMakerCustomerId,
            @CollateralDescription,
            @CollateralEstimatedValue,
            @CollateralOwner
        )";

            int applicationId;

            using (SqlCommand command = new SqlCommand(
                insertApplicationQuery, connection, transaction))
            {
                AddApplicationParameters(command, application);

                applicationId =
                    Convert.ToInt32(command.ExecuteScalar());
            }

            string insertDocumentsQuery = @"
        INSERT INTO LoanApplicationDocuments
        (
            ApplicationId,
            LoanProductDocumentId,
            DocumentNameSnapshot,
            IsRequiredSnapshot,
            ReviewStatus,
            IsSubmitted
        )
        SELECT
            @ApplicationId,
            lpd.LoanProductDocumentId,
            lpd.DocumentName,
            lpd.IsRequired,
            N'Not Submitted',
            0
        FROM LoanProductDocuments lpd
        INNER JOIN LoanProductTerms lpt
            ON lpd.LoanProductId = lpt.LoanProductId
        WHERE lpt.LoanProductTermId = @LoanProductTermId";

            using (SqlCommand command = new SqlCommand(
                insertDocumentsQuery, connection, transaction))
            {
                command.Parameters.Add(
                    "@ApplicationId", SqlDbType.Int)
                    .Value = applicationId;

                command.Parameters.Add(
                    "@LoanProductTermId", SqlDbType.Int)
                    .Value = application.LoanProductTermId;

                command.ExecuteNonQuery();
            }

            AuditWriter.Application.Record(
                transaction,
                "Create application",
                applicationId);

            return applicationId;
        }




        public void Update(LoanApplication application)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        const string statusQuery = @"
                            SELECT ApplicationStatus
                            FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                            WHERE ApplicationId = @ApplicationId;";

                        object statusValue;
                        using (SqlCommand statusCommand = new SqlCommand(
                            statusQuery, connection, transaction))
                        {
                            statusCommand.Parameters.Add(
                                "@ApplicationId", SqlDbType.Int).Value = application.ApplicationId;
                            statusValue = statusCommand.ExecuteScalar();
                        }

                        if (statusValue == null || statusValue == DBNull.Value)
                        {
                            throw new InvalidOperationException(
                                "The loan application no longer exists and cannot be edited.");
                        }

                        string currentStatus = Convert.ToString(statusValue);
                        if (!string.Equals(
                            currentStatus,
                            "Pending",
                            StringComparison.Ordinal))
                        {
                            throw new InvalidOperationException(
                                "Only Pending loan applications can be edited. Current status: " +
                                currentStatus + ".");
                        }

                        EnsureAmountWithinProductLimits(
                            connection,
                            transaction,
                            application.LoanProductTermId,
                            application.RequestedAmount,
                            "Requested amount");

                        string before = AuditWriter.Application.Snapshot(transaction, application.ApplicationId);
                        string query = @"
                            UPDATE LoanApplications
                            SET
                                CustomerId = @CustomerId,
                                LoanProductTermId = @LoanProductTermId,
                                RequestedAmount = @RequestedAmount,
                                LoanPurpose = @LoanPurpose,
                                DesiredReleaseDate = @DesiredReleaseDate,
                                CoMakerCustomerId = @CoMakerCustomerId,
                                CollateralDescription = @CollateralDescription,
                                CollateralEstimatedValue = @CollateralEstimatedValue,
                                CollateralOwner = @CollateralOwner
                            WHERE ApplicationId = @ApplicationId
                              AND ApplicationStatus = 'Pending';";

                        using (SqlCommand command = new SqlCommand(
                            query, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value =
                                application.ApplicationId;

                            AddApplicationParameters(command, application);

                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "The application is no longer Pending and was not updated.");
                            }
                        }

                        AuditWriter.Application.Record(transaction, "Update application", application.ApplicationId, before);
                        transaction.Commit();
                    }
                    catch (Exception originalException)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception rollbackException)
                        {
                            originalException.Data["RollbackException"] = rollbackException;
                        }

                        throw;
                    }
                }
            }
        }

        public bool RequestRevision(int applicationId, int userId, string remarks)
        {
            const string query = @"
                DECLARE @PreviousStatus NVARCHAR(30);

                SELECT @PreviousStatus = ApplicationStatus
                FROM dbo.LoanApplications WITH (UPDLOCK, HOLDLOCK)
                WHERE ApplicationId = @ApplicationId;

                IF @PreviousStatus NOT IN (N'Pending', N'Under Review')
                   OR @PreviousStatus IS NULL
                   OR EXISTS (SELECT 1 FROM dbo.LoanEvaluations WHERE ApplicationId = @ApplicationId)
                   OR EXISTS (SELECT 1 FROM dbo.LoanApprovalDecisions WHERE ApplicationId = @ApplicationId)
                   OR EXISTS (SELECT 1 FROM dbo.Loans WHERE ApplicationId = @ApplicationId)
                BEGIN
                    SELECT CAST(0 AS BIT);
                    RETURN;
                END;

                UPDATE dbo.LoanApplications
                SET ApplicationStatus = N'Needs Revision',
                    BorrowerRevisionMessage = @Remarks
                WHERE ApplicationId = @ApplicationId
                  AND ApplicationStatus = @PreviousStatus;

                IF @@ROWCOUNT <> 1
                BEGIN
                    SELECT CAST(0 AS BIT);
                    RETURN;
                END;

                INSERT INTO dbo.LoanApplicationHistory
                    (ApplicationId, PreviousStatus, NewStatus, Remarks, ChangedAt, ChangedBy)
                VALUES
                    (@ApplicationId, @PreviousStatus, N'Needs Revision', @Remarks, SYSDATETIME(), @UserId);

                SELECT CAST(1 AS BIT);";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;
                    command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 500).Value = remarks;

                    try
                    {
                        string before = AuditWriter.Application.Snapshot(
                            transaction, applicationId);
                        bool updated = Convert.ToBoolean(command.ExecuteScalar());
                        if (updated)
                        {
                            AuditWriter.Application.Record(
                                transaction,
                                "Request borrower revision",
                                applicationId,
                                before,
                                userId);
                            transaction.Commit();
                        }
                        else
                            transaction.Rollback();

                        return updated;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<LoanApplication> GetByCustomerId(int customerId)
        {
            List<LoanApplication> applications = new List<LoanApplication>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        la.*,
                        c.Fullname AS CustomerName,
                        lp.ProductName AS LoanProductName,
                        lpt.TermMonths,
                        latestEvaluation.CreditScore AS LatestCreditScore,
                        latestEvaluation.ExistingLoanCount AS LatestExistingLoanCount,
                        latestEvaluation.EvaluationResult AS LatestEvaluationResult
                    FROM LoanApplications la
                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId
                    INNER JOIN LoanProductTerms lpt
                        ON la.LoanProductTermId = lpt.LoanProductTermId
                    INNER JOIN LoanProducts lp
                        ON lpt.LoanProductId = lp.LoanProductId
                    OUTER APPLY
                    (
                        SELECT TOP 1
                            le.CreditScore,
                            le.ExistingLoanCount,
                            le.EvaluationResult
                        FROM LoanEvaluations le
                        WHERE le.ApplicationId = la.ApplicationId
                        ORDER BY le.EvaluatedAt DESC, le.EvaluationId DESC
                    ) latestEvaluation
                    WHERE la.CustomerId = @CustomerId
                    ORDER BY la.ApplicationDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            applications.Add(MapApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }

        public int GetCountByStatus(string status)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.LoanApplications
                WHERE ApplicationStatus = @ApplicationStatus;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@ApplicationStatus", SqlDbType.NVarChar, 30).Value = status;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<LoanApprovalQueueItem> GetApprovalQueue()
        {
            List<LoanApprovalQueueItem> items =
                new List<LoanApprovalQueueItem>();

            const string query = @"
                SELECT
                    la.ApplicationId,
                    c.Fullname AS CustomerName,
                    lp.ProductName AS LoanProductName,
                    la.RequestedAmount,
                    latestEvaluation.EvaluationResult,
                    latestDecision.Decision AS LatestDecision,
                    latestDecision.ApprovalLevel AS LatestApprovalLevel,
                    CASE
                        WHEN latestDecision.Decision = 'Recommended for Next Level'
                            THEN latestDecision.ApprovalLevel + 1
                        ELSE ISNULL(latestDecision.ApprovalLevel, 1)
                    END AS CurrentApprovalLevel
                FROM dbo.LoanApplications la
                INNER JOIN dbo.Customers c
                    ON c.CustomerId = la.CustomerId
                INNER JOIN dbo.LoanProductTerms lpt
                    ON lpt.LoanProductTermId = la.LoanProductTermId
                INNER JOIN dbo.LoanProducts lp
                    ON lp.LoanProductId = lpt.LoanProductId
                OUTER APPLY
                (
                    SELECT TOP (1)
                        le.EvaluationResult
                    FROM dbo.LoanEvaluations le
                    WHERE le.ApplicationId = la.ApplicationId
                    ORDER BY le.EvaluatedAt DESC, le.EvaluationId DESC
                ) latestEvaluation
                OUTER APPLY
                (
                    SELECT TOP (1)
                        d.Decision,
                        d.ApprovalLevel
                    FROM dbo.LoanApprovalDecisions d
                    WHERE d.ApplicationId = la.ApplicationId
                    ORDER BY
                        d.ApprovalLevel DESC,
                        d.DecidedAt DESC,
                        d.ApprovalDecisionId DESC
                ) latestDecision
                WHERE la.ApplicationStatus = N'Under Review'
                ORDER BY la.ApplicationDate DESC, la.ApplicationId DESC;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        items.Add(new LoanApprovalQueueItem
                        {
                            ApplicationId = reader.GetInt32(0),
                            CustomerName = reader.GetString(1),
                            LoanProductName = reader.GetString(2),
                            RequestedAmount = reader.GetDecimal(3),
                            EvaluationResult = reader.IsDBNull(4)
                                ? null
                                : reader.GetString(4),
                            LatestDecision = reader.IsDBNull(5)
                                ? null
                                : reader.GetString(5),
                            LatestApprovalLevel = reader.IsDBNull(6)
                                ? (int?)null
                                : reader.GetInt32(6),
                            CurrentApprovalLevel = reader.GetInt32(7)
                        });
                    }
                }
            }

            return items;
        }

        public int GetApprovedCountOn(DateTime date)
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.LoanApplications
                WHERE ApplicationStatus = N'Approved'
                  AND ApprovedAt >= @StartOfDay
                  AND ApprovedAt < @StartOfNextDay;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@StartOfDay", SqlDbType.DateTime2).Value =
                    date.Date;
                command.Parameters.Add("@StartOfNextDay", SqlDbType.DateTime2).Value =
                    date.Date.AddDays(1);

                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<LoanApplication> GetByStatus(string status)
        {
            List<LoanApplication> applications = new List<LoanApplication>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        la.*,
                        c.Fullname AS CustomerName,
                        lp.ProductName AS LoanProductName,
                        lpt.TermMonths,
                        latestEvaluation.CreditScore AS LatestCreditScore,
                        latestEvaluation.ExistingLoanCount AS LatestExistingLoanCount,
                        latestEvaluation.EvaluationResult AS LatestEvaluationResult
                    FROM LoanApplications la
                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId
                    INNER JOIN LoanProductTerms lpt
                        ON la.LoanProductTermId = lpt.LoanProductTermId
                    INNER JOIN LoanProducts lp
                        ON lpt.LoanProductId = lp.LoanProductId
                    OUTER APPLY
                    (
                        SELECT TOP 1
                            le.CreditScore,
                            le.ExistingLoanCount,
                            le.EvaluationResult
                        FROM LoanEvaluations le
                        WHERE le.ApplicationId = la.ApplicationId
                        ORDER BY le.EvaluatedAt DESC, le.EvaluationId DESC
                    ) latestEvaluation
                    WHERE la.ApplicationStatus = @ApplicationStatus
                    ORDER BY la.ApplicationDate DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ApplicationStatus", SqlDbType.NVarChar, 30).Value = status;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            applications.Add(MapApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }




        private static void EnsureApplicationAmountWithinProductLimits(
            SqlConnection connection,
            SqlTransaction transaction,
            int applicationId,
            decimal amount,
            string amountName)
        {
            const string query = @"
                SELECT lp.MinimumAmount, lp.MaximumAmount
                FROM LoanApplications la WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN LoanProductTerms lpt WITH (UPDLOCK, HOLDLOCK)
                    ON lpt.LoanProductTermId = la.LoanProductTermId
                INNER JOIN LoanProducts lp WITH (UPDLOCK, HOLDLOCK)
                    ON lp.LoanProductId = lpt.LoanProductId
                WHERE la.ApplicationId = @ApplicationId;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "The application or its selected loan product term could not be found.");
                    }

                    EnsureAmountWithinProductLimits(
                        amount,
                        Convert.ToDecimal(reader["MinimumAmount"]),
                        Convert.ToDecimal(reader["MaximumAmount"]),
                        amountName);
                }
            }
        }

        private static void EnsureAmountWithinProductLimits(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanProductTermId,
            decimal amount,
            string amountName)
        {
            const string query = @"
                SELECT lp.MinimumAmount, lp.MaximumAmount
                FROM LoanProductTerms lpt WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN LoanProducts lp WITH (UPDLOCK, HOLDLOCK)
                    ON lp.LoanProductId = lpt.LoanProductId
                WHERE lpt.LoanProductTermId = @LoanProductTermId;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanProductTermId", SqlDbType.Int).Value =
                    loanProductTermId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "The selected loan product term or product could not be found.");
                    }

                    EnsureAmountWithinProductLimits(
                        amount,
                        Convert.ToDecimal(reader["MinimumAmount"]),
                        Convert.ToDecimal(reader["MaximumAmount"]),
                        amountName);
                }
            }
        }

        private static void EnsureAmountWithinProductLimits(
            decimal amount,
            decimal minimumAmount,
            decimal maximumAmount,
            string amountName)
        {
            if (minimumAmount <= 0m || maximumAmount < minimumAmount)
            {
                throw new InvalidOperationException(
                    "The selected loan product has invalid minimum and maximum amount limits.");
            }

            if (amount < minimumAmount || amount > maximumAmount)
            {
                throw new InvalidOperationException(
                    amountName + " must be between ₱" + minimumAmount.ToString("N2") +
                    " and ₱" + maximumAmount.ToString("N2") +
                    " for the selected loan product.");
            }
        }

        private void AddApplicationParameters(SqlCommand command, LoanApplication application)
        {
            command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = application.CustomerId;

            command.Parameters.Add("@LoanProductTermId", SqlDbType.Int).Value =
                application.LoanProductTermId;

            SqlParameter requestedAmount = command.Parameters.Add("@RequestedAmount", SqlDbType.Decimal);
            requestedAmount.Precision = 18;
            requestedAmount.Scale = 2;
            requestedAmount.Value = application.RequestedAmount;

            command.Parameters.Add("@LoanPurpose", SqlDbType.NVarChar, 255).Value =
                application.LoanPurpose;

            command.Parameters.Add("@DesiredReleaseDate", SqlDbType.Date).Value =
                application.DesiredReleaseDate.HasValue
                    ? (object)application.DesiredReleaseDate.Value
                    : DBNull.Value;

            command.Parameters.Add("@CoMakerCustomerId", SqlDbType.Int).Value =
                application.CoMakerCustomerId.HasValue
                    ? (object)application.CoMakerCustomerId.Value
                    : DBNull.Value;

            command.Parameters.Add("@CollateralDescription", SqlDbType.NVarChar, 255).Value =
                string.IsNullOrWhiteSpace(application.CollateralDescription)
                    ? (object)DBNull.Value
                    : application.CollateralDescription;

            SqlParameter collateralValue = command.Parameters.Add(
                "@CollateralEstimatedValue", SqlDbType.Decimal);

            collateralValue.Precision = 18;
            collateralValue.Scale = 2;
            collateralValue.Value = application.CollateralEstimatedValue.HasValue
                ? (object)application.CollateralEstimatedValue.Value
                : DBNull.Value;

            command.Parameters.Add("@CollateralOwner", SqlDbType.NVarChar, 150).Value =
                string.IsNullOrWhiteSpace(application.CollateralOwner)
                    ? (object)DBNull.Value
                    : application.CollateralOwner;
        }

        private LoanApplication MapApplication(SqlDataReader reader)
        {
            return new LoanApplication
            {
                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                LoanProductTermId = Convert.ToInt32(reader["LoanProductTermId"]),

                CustomerName = reader["CustomerName"].ToString(),
                LoanProductName = reader["LoanProductName"].ToString(),
                TermMonths = Convert.ToInt32(reader["TermMonths"]),


                RequestedAmount = Convert.ToDecimal(reader["RequestedAmount"]),
                LoanPurpose = reader["LoanPurpose"].ToString(),
                DeclaredMonthlyIncome = reader["DeclaredMonthlyIncome"] == DBNull.Value
                    ? (decimal?)null : Convert.ToDecimal(reader["DeclaredMonthlyIncome"]),
                DeclaredMonthlyExpenses = reader["DeclaredMonthlyExpenses"] == DBNull.Value
                    ? (decimal?)null : Convert.ToDecimal(reader["DeclaredMonthlyExpenses"]),
                BorrowerRevisionMessage = reader["BorrowerRevisionMessage"] == DBNull.Value
                    ? null : Convert.ToString(reader["BorrowerRevisionMessage"]),

                DesiredReleaseDate = reader["DesiredReleaseDate"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["DesiredReleaseDate"]),

                ApplicationStatus = reader["ApplicationStatus"].ToString(),
                ApplicationDate = Convert.ToDateTime(reader["ApplicationDate"]),

                CoMakerCustomerId = reader["CoMakerCustomerId"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["CoMakerCustomerId"]),

                CollateralDescription = reader["CollateralDescription"] == DBNull.Value
                    ? null
                    : reader["CollateralDescription"].ToString(),

                CollateralEstimatedValue = reader["CollateralEstimatedValue"] == DBNull.Value
                    ? (decimal?)null
                    : Convert.ToDecimal(reader["CollateralEstimatedValue"]),

                CollateralOwner = reader["CollateralOwner"] == DBNull.Value
                    ? null
                    : reader["CollateralOwner"].ToString(),

                ApprovalRemarks = reader["ApprovalRemarks"] == DBNull.Value
                    ? null
                    : reader["ApprovalRemarks"].ToString(),

                EvaluatedBy = reader["EvaluatedBy"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["EvaluatedBy"]),

                EvaluatedAt = reader["EvaluatedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["EvaluatedAt"]),

                CreditScore = reader["LatestCreditScore"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["LatestCreditScore"]),

                ExistingLoanCount = reader["LatestExistingLoanCount"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["LatestExistingLoanCount"]),

                EvaluationResult = reader["LatestEvaluationResult"] == DBNull.Value
                ? null
                : Convert.ToString(reader["LatestEvaluationResult"]),

                ApprovedAmount = reader["ApprovedAmount"] == DBNull.Value
                    ? (decimal?)null
                    : Convert.ToDecimal(reader["ApprovedAmount"]),

                ApprovedAt = reader["ApprovedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["ApprovedAt"]),

                ApprovedBy = reader["ApprovedBy"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["ApprovedBy"]),

                RejectedAt = reader["RejectedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["RejectedAt"]),

                RejectedBy = reader["RejectedBy"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["RejectedBy"])
            };
        }

        public int RecommendForNextLevel(
    LoanApprovalDecision decision)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                    DECLARE @CurrentStatus NVARCHAR(30);
                    DECLARE @NewDecisionId INT;

                    SELECT @CurrentStatus = ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId;

                    IF @CurrentStatus IS NULL
                       OR @CurrentStatus <> 'Under Review'
                    BEGIN
                        SELECT CAST(0 AS INT);
                    END
                    ELSE IF EXISTS
                    (
                        SELECT 1
                        FROM LoanApprovalDecisions
                        WHERE ApplicationId = @ApplicationId
                          AND ApprovalLevel = @ApprovalLevel
                          AND Decision = 'Recommended for Next Level'
                    )
                    BEGIN
                        SELECT CAST(0 AS INT);
                    END
                    ELSE
                    BEGIN
                                            INSERT INTO LoanApprovalDecisions
                        (
                            ApplicationId,
                            ApprovalLevel,
                            ApproverId,
                            Decision,
                            ApprovedAmount,
                            IsOverride,
                            Remarks
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @ApprovalLevel,
                            @ApproverId,
                            'Recommended for Next Level',
                            NULL,
                            0,
                            @Remarks
                        );

                        SET @NewDecisionId = SCOPE_IDENTITY();

                        INSERT INTO LoanApplicationHistory
                        (
                            ApplicationId,
                            PreviousStatus,
                            NewStatus,
                            Remarks,
                            ChangedAt,
                            ChangedBy
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @CurrentStatus,
                            @CurrentStatus,
                            'Recommended for next approval level.',
                            SYSDATETIME(),
                            @ApproverId
                        );

                        SELECT @NewDecisionId;
                    END";

                        using (SqlCommand command = new SqlCommand(
                            query, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int)
                                .Value = decision.ApplicationId;

                            command.Parameters.Add("@ApprovalLevel", SqlDbType.Int)
                                .Value = decision.ApprovalLevel;

                            command.Parameters.Add("@ApproverId", SqlDbType.Int)
                                .Value = decision.ApproverId;

                            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(decision.Remarks)
                                    ? (object)DBNull.Value
                                    : decision.Remarks;

                            int decisionId = Convert.ToInt32(
                                command.ExecuteScalar());

                            if (decisionId == 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            AuditWriter.Decision.Record(transaction, "Recommend for next level", decisionId);
                            transaction.Commit();

                            return decisionId;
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

        public int ApproveWithDecision(
    LoanApprovalDecision decision,
    string approvalRemarks)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        EnsureApplicationAmountWithinProductLimits(
                            connection,
                            transaction,
                            decision.ApplicationId,
                            decision.ApprovedAmount.Value,
                            "Approved amount");

                        string query = @"
                    DECLARE @PreviousStatus NVARCHAR(30);
                    DECLARE @NewDecisionId INT;

                    SELECT @PreviousStatus = ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId;

                   IF @PreviousStatus IS NULL
                       OR @PreviousStatus <> 'Under Review'
                    BEGIN
                        SELECT CAST(0 AS INT);
                    END
                    ELSE IF EXISTS
                    (
                        SELECT 1
                        FROM LoanApprovalDecisions
                        WHERE ApplicationId = @ApplicationId
                          AND Decision = 'Approved'
                    )
                    BEGIN
                        SELECT CAST(0 AS INT);
                    END
                    ELSE
                    BEGIN
                        INSERT INTO LoanApprovalDecisions
                        (
                            ApplicationId,
                            ApprovalLevel,
                            ApproverId,
                            Decision,
                            ApprovedAmount,
                            IsOverride,
                            Remarks
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @ApprovalLevel,
                            @ApproverId,
                            'Approved',
                            @ApprovedAmount,
                            @IsOverride,
                            @DecisionRemarks
                        );

                        SET @NewDecisionId = SCOPE_IDENTITY();

                        UPDATE LoanApplications
                        SET
                            ApplicationStatus = 'Approved',
                            ApprovedAmount = @ApprovedAmount,
                            ApprovedAt = SYSDATETIME(),
                            ApprovedBy = @ApproverId,
                            ApprovalRemarks = @ApprovalRemarks
                        WHERE ApplicationId = @ApplicationId;

                        INSERT INTO LoanApplicationHistory
                        (
                            ApplicationId,
                            PreviousStatus,
                            NewStatus,
                            Remarks,
                            ChangedAt,
                            ChangedBy
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @PreviousStatus,
                            'Approved',
                            LEFT(@ApprovalRemarks, 255),
                            SYSDATETIME(),
                            @ApproverId
                        );

                        SELECT @NewDecisionId;
                    END";

                        using (SqlCommand command = new SqlCommand(
                            query, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int)
                                .Value = decision.ApplicationId;

                            command.Parameters.Add("@ApprovalLevel", SqlDbType.Int)
                                .Value = decision.ApprovalLevel;

                            command.Parameters.Add("@ApproverId", SqlDbType.Int)
                                .Value = decision.ApproverId;

                            SqlParameter amountParameter =
                                command.Parameters.Add(
                                    "@ApprovedAmount", SqlDbType.Decimal);



                            amountParameter.Precision = 18;
                            amountParameter.Scale = 2;
                            amountParameter.Value = decision.ApprovedAmount.Value;

                            command.Parameters.Add("@IsOverride", SqlDbType.Bit)
           .Value = decision.IsOverride;

                            command.Parameters.Add(
                                "@DecisionRemarks", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(decision.Remarks)
                                    ? (object)DBNull.Value
                                    : decision.Remarks;

                            command.Parameters.Add(
                                "@ApprovalRemarks", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(approvalRemarks)
                                    ? (object)DBNull.Value
                                    : approvalRemarks;

                            int decisionId = Convert.ToInt32(
                                command.ExecuteScalar());

                            if (decisionId == 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            AuditWriter.Decision.Record(transaction, "Approve application", decisionId);
                            transaction.Commit();

                            return decisionId;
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

        public int RejectWithDecision(
            LoanApprovalDecision decision,
            string rejectionReason)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                    DECLARE @PreviousStatus NVARCHAR(30);
                    DECLARE @NewDecisionId INT;

                    SELECT @PreviousStatus = ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId;

                    IF @PreviousStatus IS NULL
                       OR @PreviousStatus <> 'Under Review'
                    BEGIN
                        SELECT CAST(0 AS INT);
                    END
                    ELSE IF EXISTS
                    (
                        SELECT 1
                        FROM LoanApprovalDecisions
                        WHERE ApplicationId = @ApplicationId
                          AND Decision = 'Rejected'
                    )
                    BEGIN
                        SELECT CAST(0 AS INT);
                    END
                    ELSE
                    BEGIN
                        INSERT INTO LoanApprovalDecisions
                        (
                            ApplicationId,
                            ApprovalLevel,
                            ApproverId,
                            Decision,
                            ApprovedAmount,
                            IsOverride,
                            Remarks
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @ApprovalLevel,
                            @ApproverId,
                            'Rejected',
                            NULL,
                            @IsOverride,
                            @DecisionRemarks
                        );

                        SET @NewDecisionId = SCOPE_IDENTITY();

                        UPDATE LoanApplications
                        SET
                            ApplicationStatus = 'Rejected',
                            RejectedAt = SYSDATETIME(),
                            RejectedBy = @ApproverId,
                            ApprovalRemarks = @RejectionReason
                        WHERE ApplicationId = @ApplicationId;

                        INSERT INTO LoanApplicationHistory
                        (
                            ApplicationId,
                            PreviousStatus,
                            NewStatus,
                            Remarks,
                            ChangedAt,
                            ChangedBy
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @PreviousStatus,
                            'Rejected',
                            LEFT(@RejectionReason, 255),
                            SYSDATETIME(),
                            @ApproverId
                        );

                        SELECT @NewDecisionId;
                    END";

                        using (SqlCommand command = new SqlCommand(
                            query, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int)
                                .Value = decision.ApplicationId;

                            command.Parameters.Add("@ApprovalLevel", SqlDbType.Int)
                                .Value = decision.ApprovalLevel;

                            command.Parameters.Add("@ApproverId", SqlDbType.Int)
                                .Value = decision.ApproverId;
                            command.Parameters.Add("@IsOverride", SqlDbType.Bit)
            .Value = decision.IsOverride;
                            command.Parameters.Add(
                                "@DecisionRemarks", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(decision.Remarks)
                                    ? (object)DBNull.Value
                                    : decision.Remarks;

                            command.Parameters.Add(
                                "@RejectionReason", SqlDbType.NVarChar, 1000)
                                .Value = rejectionReason;

                            int decisionId = Convert.ToInt32(
                                command.ExecuteScalar());

                            if (decisionId == 0)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            AuditWriter.Decision.Record(transaction, "Reject application", decisionId);
                            transaction.Commit();

                            return decisionId;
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

        public int ConditionallyApproveWithConditions(
            LoanApprovalDecision decision,
            List<LoanApprovalCondition> conditions)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        EnsureApplicationAmountWithinProductLimits(
                            connection,
                            transaction,
                            decision.ApplicationId,
                            decision.ApprovedAmount.Value,
                            "Approved amount");

                        string query = @"
                    
                            DECLARE @CurrentStatus NVARCHAR(30);
                            DECLARE @NewDecisionId INT;

                            SELECT @CurrentStatus = ApplicationStatus
                            FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                            WHERE ApplicationId = @ApplicationId;

                            IF @CurrentStatus IS NULL
                               OR @CurrentStatus <> 'Under Review'
                            BEGIN
                                SELECT CAST(0 AS INT);
                            END
                            ELSE IF EXISTS
                            (
                                SELECT 1
                                FROM LoanApprovalDecisions
                                WHERE ApplicationId = @ApplicationId
                                  AND Decision = 'Conditional Approval'
                            )
                            BEGIN
                                SELECT CAST(0 AS INT);
                            END
                            ELSE
                            BEGIN
                                INSERT INTO LoanApprovalDecisions
                                (
                                    ApplicationId,
                                    ApprovalLevel,
                                    ApproverId,
                                    Decision,
                                    ApprovedAmount,
                                    IsOverride,
                                    Remarks
                                )
                                VALUES
                                (
                                    @ApplicationId,
                                    @ApprovalLevel,
                                    @ApproverId,
                                    'Conditional Approval',
                                    @ApprovedAmount,
                                    @IsOverride,
                                    @Remarks
                                );

                                SET @NewDecisionId = SCOPE_IDENTITY();

                                SELECT @NewDecisionId;
                            END";

                        int decisionId;

                        using (SqlCommand command = new SqlCommand(
                            query, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int)
                                .Value = decision.ApplicationId;

                            command.Parameters.Add("@ApprovalLevel", SqlDbType.Int)
                                .Value = decision.ApprovalLevel;

                            command.Parameters.Add("@ApproverId", SqlDbType.Int)
                                .Value = decision.ApproverId;

                            SqlParameter amountParameter =
                                command.Parameters.Add(
                                    "@ApprovedAmount", SqlDbType.Decimal);

                            amountParameter.Precision = 18;
                            amountParameter.Scale = 2;
                            amountParameter.Value = decision.ApprovedAmount.Value;

                            command.Parameters.Add("@IsOverride", SqlDbType.Bit)
            .Value = decision.IsOverride;
                            command.Parameters.Add("@Remarks", SqlDbType.NVarChar, 1000)
                                .Value = string.IsNullOrWhiteSpace(decision.Remarks)
                                    ? (object)DBNull.Value
                                    : decision.Remarks;

                            decisionId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        if (decisionId == 0)
                        {
                            transaction.Rollback();
                            return 0;
                        }

                        foreach (LoanApprovalCondition condition in conditions)
                        {
                            string conditionQuery = @"
                        INSERT INTO LoanApprovalConditions
                        (
                            ApplicationId,
                            ConditionDescription,
                            IsSatisfied,
                            SatisfiedAt
                        )
                        VALUES
                        (
                            @ApplicationId,
                            @ConditionDescription,
                            0,
                            NULL
                        );";

                            using (SqlCommand command = new SqlCommand(
                                conditionQuery, connection, transaction))
                            {
                                command.Parameters.Add(
                                    "@ApplicationId", SqlDbType.Int)
                                    .Value = decision.ApplicationId;

                                command.Parameters.Add(
                                    "@ConditionDescription", SqlDbType.NVarChar, 255)
                                    .Value = condition.ConditionDescription;

                                command.ExecuteNonQuery();
                            }
                        }

                        AuditWriter.Decision.Record(transaction, "Conditional approval", decisionId);
                        transaction.Commit();

                        return decisionId;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

    }
}
