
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
                        lpt.TermMonths
                    FROM LoanApplications la
                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId
                    INNER JOIN LoanProductTerms lpt
                        ON la.LoanProductTermId = lpt.LoanProductTermId
                    INNER JOIN LoanProducts lp
                        ON lpt.LoanProductId = lp.LoanProductId
                    ORDER BY la.ApplicationDate DESC";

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
                        c.Fullname AS CustomerName,
                        lp.ProductName AS LoanProductName,
                        lpt.TermMonths
                    FROM LoanApplications la
                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId
                    INNER JOIN LoanProductTerms lpt
                        ON la.LoanProductTermId = lpt.LoanProductTermId
                    INNER JOIN LoanProducts lp
                        ON lpt.LoanProductId = lp.LoanProductId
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
                        }
                    }
                }
            }

            return application;
        }


        public int Add(LoanApplication application)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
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

                            applicationId = Convert.ToInt32(command.ExecuteScalar());
                        }

                        string insertDocumentsQuery = @"
                    INSERT INTO LoanApplicationDocuments
                    (
                        ApplicationId,
                        LoanProductDocumentId
                    )
                    SELECT
                        @ApplicationId,
                        lpd.LoanProductDocumentId
                    FROM LoanProductDocuments lpd
                    INNER JOIN LoanProductTerms lpt
                        ON lpd.LoanProductId = lpt.LoanProductId
                    WHERE lpt.LoanProductTermId = @LoanProductTermId";

                        using (SqlCommand command = new SqlCommand(
                            insertDocumentsQuery, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int)
                                .Value = applicationId;

                            command.Parameters.Add("@LoanProductTermId", SqlDbType.Int)
                                .Value = application.LoanProductTermId;

                            command.ExecuteNonQuery();
                        }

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


        public void Update(LoanApplication application)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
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
                    WHERE ApplicationId = @ApplicationId";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value =
                        application.ApplicationId;

                    AddApplicationParameters(command, application);

                    connection.Open();
                    command.ExecuteNonQuery();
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
                        lpt.TermMonths
                    FROM LoanApplications la
                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId
                    INNER JOIN LoanProductTerms lpt
                        ON la.LoanProductTermId = lpt.LoanProductTermId
                    INNER JOIN LoanProducts lp
                        ON lpt.LoanProductId = lp.LoanProductId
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
                        lpt.TermMonths
                    FROM LoanApplications la
                    INNER JOIN Customers c
                        ON la.CustomerId = c.CustomerId
                    INNER JOIN LoanProductTerms lpt
                        ON la.LoanProductTermId = lpt.LoanProductTermId
                    INNER JOIN LoanProducts lp
                        ON lpt.LoanProductId = lp.LoanProductId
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
       
public bool RecordEvaluation(int applicationId, int? evaluatedBy)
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

                    SELECT @PreviousStatus = ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId;

                    IF @PreviousStatus IS NULL
                       OR @PreviousStatus NOT IN ('Pending', 'Under Review')
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        UPDATE LoanApplications
                        SET
                            EvaluatedBy = @EvaluatedBy,
                            EvaluatedAt = SYSDATETIME(),
                            ApplicationStatus = 'Under Review'
                        WHERE ApplicationId = @ApplicationId;

                        IF @PreviousStatus = 'Pending'
                        BEGIN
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
                                'Under Review',
                                'Application submitted for evaluation.',
                                SYSDATETIME(),
                                @EvaluatedBy
                            );
                        END

                        SELECT 1;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value =
                        applicationId;

                    command.Parameters.Add("@EvaluatedBy", SqlDbType.Int).Value =
                        evaluatedBy.HasValue
                            ? (object)evaluatedBy.Value
                            : DBNull.Value;

                    int result = Convert.ToInt32(command.ExecuteScalar());

                    transaction.Commit();

                    return result == 1;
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

        public bool Approve(
    int applicationId,
    decimal approvedAmount,
    int approvedBy,
    string approvalRemarks)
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

                    SELECT @PreviousStatus = ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId;

                    IF @PreviousStatus IS NULL
                       OR @PreviousStatus <> 'Under Review'
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        UPDATE LoanApplications
                        SET
                            ApplicationStatus = 'Approved',
                            ApprovedAmount = @ApprovedAmount,
                            ApprovedAt = SYSDATETIME(),
                            ApprovedBy = @ApprovedBy,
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
                            @ApprovedBy
                        );

                        SELECT 1;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;

                    SqlParameter amountParameter =
                        command.Parameters.Add("@ApprovedAmount", SqlDbType.Decimal);
                    amountParameter.Precision = 18;
                    amountParameter.Scale = 2;
                    amountParameter.Value = approvedAmount;

                    command.Parameters.Add("@ApprovedBy", SqlDbType.Int).Value = approvedBy;

                    command.Parameters.Add("@ApprovalRemarks", SqlDbType.NVarChar, 500).Value =
                        string.IsNullOrWhiteSpace(approvalRemarks)
                            ? (object)DBNull.Value
                            : approvalRemarks;

                    int result = Convert.ToInt32(command.ExecuteScalar());

                    transaction.Commit();

                    return result == 1;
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

public bool Reject(
    int applicationId,
    int rejectedBy,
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

                    SELECT @PreviousStatus = ApplicationStatus
                    FROM LoanApplications WITH (UPDLOCK, HOLDLOCK)
                    WHERE ApplicationId = @ApplicationId;

                    IF @PreviousStatus IS NULL
                       OR @PreviousStatus <> 'Under Review'
                    BEGIN
                        SELECT 0;
                    END
                    ELSE
                    BEGIN
                        UPDATE LoanApplications
                        SET
                            ApplicationStatus = 'Rejected',
                            RejectedAt = SYSDATETIME(),
                            RejectedBy = @RejectedBy,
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
                            @RejectedBy
                        );

                        SELECT 1;
                    END";

                using (SqlCommand command = new SqlCommand(query, connection, transaction))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;
                    command.Parameters.Add("@RejectedBy", SqlDbType.Int).Value = rejectedBy;
                    command.Parameters.Add("@RejectionReason", SqlDbType.NVarChar, 500).Value =
                        rejectionReason;

                    int result = Convert.ToInt32(command.ExecuteScalar());

                    transaction.Commit();

                    return result == 1;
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
