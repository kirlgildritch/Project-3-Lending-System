SET NOCOUNT ON;
SET XACT_ABORT ON;

IF N'$(ConfirmReset)' <> N'YES'
    THROW 51000, 'Set ConfirmReset=YES to run this destructive demo-data reset.', 1;

IF DB_NAME() NOT IN (N'LendingSystemDB_DemoSeedTest', N'LendingSystemDB')
    THROW 51001, 'This script is restricted to the isolated test database and LendingSystemDB.', 1;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NOT NULL
        DISABLE TRIGGER TR_AuditLogs_AppendOnly ON dbo.AuditLogs;

    DECLARE @tableSchema sysname;
    DECLARE @tableName sysname;
    DECLARE @statement nvarchar(max);
    DECLARE constraintCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT s.name, t.name
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE t.is_ms_shipped = 0;
    DECLARE tableCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT s.name, t.name
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE t.is_ms_shipped = 0;

    OPEN tableCursor;
    FETCH NEXT FROM tableCursor INTO @tableSchema, @tableName;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @statement = N'ALTER TABLE ' + QUOTENAME(@tableSchema) + N'.' + QUOTENAME(@tableName)
            + N' NOCHECK CONSTRAINT ALL;';
        EXEC sys.sp_executesql @statement;
        FETCH NEXT FROM tableCursor INTO @tableSchema, @tableName;
    END;
    CLOSE tableCursor;
    DEALLOCATE tableCursor;

    DECLARE deleteCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT s.name, t.name
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE t.is_ms_shipped = 0;

    OPEN deleteCursor;
    FETCH NEXT FROM deleteCursor INTO @tableSchema, @tableName;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @statement = N'DELETE FROM ' + QUOTENAME(@tableSchema) + N'.' + QUOTENAME(@tableName) + N';';
        EXEC sys.sp_executesql @statement;
        FETCH NEXT FROM deleteCursor INTO @tableSchema, @tableName;
    END;
    CLOSE deleteCursor;
    DEALLOCATE deleteCursor;

    DECLARE identityCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT s.name, t.name
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE t.is_ms_shipped = 0
          AND OBJECTPROPERTY(t.object_id, 'TableHasIdentity') = 1;

    OPEN identityCursor;
    FETCH NEXT FROM identityCursor INTO @tableSchema, @tableName;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @statement = N'DBCC CHECKIDENT (N''' + QUOTENAME(@tableSchema) + N'.' + QUOTENAME(@tableName)
            + N''', RESEED, 0) WITH NO_INFOMSGS;';
        EXEC sys.sp_executesql @statement;
        FETCH NEXT FROM identityCursor INTO @tableSchema, @tableName;
    END;
    CLOSE identityCursor;
    DEALLOCATE identityCursor;

    IF COL_LENGTH(N'dbo.Customers', N'FirstName') IS NULL
    BEGIN
        ALTER TABLE dbo.Customers DROP COLUMN Fullname;
        ALTER TABLE dbo.Customers ADD
            FirstName nvarchar(75) NOT NULL,
            MiddleName nvarchar(75) NULL,
            LastName nvarchar(75) NOT NULL;
        ALTER TABLE dbo.Customers ADD Fullname AS CONVERT(nvarchar(150), CONCAT(
            LTRIM(RTRIM(FirstName)),
            CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL
                THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END,
            N' ', LTRIM(RTRIM(LastName))));
    END;

    IF COL_LENGTH(N'dbo.Users', N'FirstName') IS NULL
    BEGIN
        ALTER TABLE dbo.Users DROP COLUMN FullName;
        ALTER TABLE dbo.Users ADD
            FirstName nvarchar(75) NOT NULL,
            MiddleName nvarchar(75) NULL,
            LastName nvarchar(75) NOT NULL;
        ALTER TABLE dbo.Users ADD FullName AS CONVERT(nvarchar(150), CONCAT(
            LTRIM(RTRIM(FirstName)),
            CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL
                THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END,
            N' ', LTRIM(RTRIM(LastName))));
    END;

    IF COL_LENGTH(N'dbo.BorrowerAccounts', N'FirstName') IS NULL
    BEGIN
        ALTER TABLE dbo.BorrowerAccounts DROP COLUMN FullName;
        ALTER TABLE dbo.BorrowerAccounts ADD
            FirstName nvarchar(75) NOT NULL,
            MiddleName nvarchar(75) NULL,
            LastName nvarchar(75) NOT NULL;
        ALTER TABLE dbo.BorrowerAccounts ADD FullName AS CONVERT(nvarchar(150), CONCAT(
            LTRIM(RTRIM(FirstName)),
            CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL
                THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END,
            N' ', LTRIM(RTRIM(LastName))));
    END;

    IF COL_LENGTH(N'dbo.BorrowerRegistrationRequests', N'FirstName') IS NULL
    BEGIN
        ALTER TABLE dbo.BorrowerRegistrationRequests DROP COLUMN Fullname;
        ALTER TABLE dbo.BorrowerRegistrationRequests ADD
            FirstName nvarchar(75) NOT NULL,
            MiddleName nvarchar(75) NULL,
            LastName nvarchar(75) NOT NULL;
        ALTER TABLE dbo.BorrowerRegistrationRequests ADD Fullname AS CONVERT(nvarchar(150), CONCAT(
            LTRIM(RTRIM(FirstName)),
            CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL
                THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END,
            N' ', LTRIM(RTRIM(LastName))));
    END;

GO

DECLARE @tableSchema sysname;
DECLARE @tableName sysname;
DECLARE @statement nvarchar(max);
DECLARE constraintCursor CURSOR LOCAL FAST_FORWARD FOR
    SELECT s.name, t.name
    FROM sys.tables t
    JOIN sys.schemas s ON s.schema_id = t.schema_id
    WHERE t.is_ms_shipped = 0;

BEGIN TRY

    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Customers_NameParts')
        ALTER TABLE dbo.Customers ADD CONSTRAINT CK_Customers_NameParts
            CHECK (LEN(LTRIM(RTRIM(FirstName))) > 0 AND LEN(LTRIM(RTRIM(LastName))) > 0 AND
                LEN(CONCAT(LTRIM(RTRIM(FirstName)), CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END, N' ', LTRIM(RTRIM(LastName)))) <= 150);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Users_NameParts')
        ALTER TABLE dbo.Users ADD CONSTRAINT CK_Users_NameParts
            CHECK (LEN(LTRIM(RTRIM(FirstName))) > 0 AND LEN(LTRIM(RTRIM(LastName))) > 0 AND
                LEN(CONCAT(LTRIM(RTRIM(FirstName)), CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END, N' ', LTRIM(RTRIM(LastName)))) <= 150);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_BorrowerAccounts_NameParts')
        ALTER TABLE dbo.BorrowerAccounts ADD CONSTRAINT CK_BorrowerAccounts_NameParts
            CHECK (LEN(LTRIM(RTRIM(FirstName))) > 0 AND LEN(LTRIM(RTRIM(LastName))) > 0 AND
                LEN(CONCAT(LTRIM(RTRIM(FirstName)), CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END, N' ', LTRIM(RTRIM(LastName)))) <= 150);
    IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_BorrowerRegistration_NameParts')
        ALTER TABLE dbo.BorrowerRegistrationRequests ADD CONSTRAINT CK_BorrowerRegistration_NameParts
            CHECK (LEN(LTRIM(RTRIM(FirstName))) > 0 AND LEN(LTRIM(RTRIM(LastName))) > 0 AND
                LEN(CONCAT(LTRIM(RTRIM(FirstName)), CASE WHEN NULLIF(LTRIM(RTRIM(MiddleName)), N'') IS NULL THEN N'' ELSE N' ' + LTRIM(RTRIM(MiddleName)) END, N' ', LTRIM(RTRIM(LastName)))) <= 150);

    SET IDENTITY_INSERT dbo.Users ON;
    INSERT dbo.Users (UserId, FirstName, MiddleName, LastName, Username, PasswordHash, Role, IsActive, MaxApprovalAmount)
    VALUES
        (1, N'System', NULL, N'Administrator', N'admin', N'PBKDF2-SHA256$600000$AQIDBAUGBwgJCgsMDQ4PEA==$UuB33YY1PZc1AN/uQn7m+y7F9ug5zj3mevpAJzP9u4M=', N'Admin', 1, 0),
        (2, N'Maria', N'Loan', N'Officer', N'loanofficer', N'PBKDF2-SHA256$600000$AQIDBAUGBwgJCgsMDQ4PEA==$UuB33YY1PZc1AN/uQn7m+y7F9ug5zj3mevpAJzP9u4M=', N'Loan Officer', 1, 1000000),
        (3, N'Carlo', NULL, N'Cashier', N'cashier', N'PBKDF2-SHA256$600000$AQIDBAUGBwgJCgsMDQ4PEA==$UuB33YY1PZc1AN/uQn7m+y7F9ug5zj3mevpAJzP9u4M=', N'Cashier/Teller', 1, 0);
    SET IDENTITY_INSERT dbo.Users OFF;

    SET IDENTITY_INSERT dbo.Customers ON;
    INSERT dbo.Customers
        (CustomerId, FirstName, MiddleName, LastName, Address, ContactNumber, EmploymentStatus,
         IsActive, IdentificationType, IdentificationNumber, EmployerName, Occupation,
         MonthlyIncome, CustomerClassification, EmploymentStartDate)
    VALUES
        (1, N'Ana', N'Marie', N'Reyes', N'123 Demo Street, Davao City', '09170000001', N'Employed', 1,
         N'Philippine National ID', N'DEMO-ID-0001', N'Demo Trading', N'Sales Associate', 30000, N'Regular', '2020-01-15'),
        (2, N'Juan', NULL, N'Dela Cruz', N'45 Sample Road, Tagum City', '09170000002', N'Self-Employed', 1,
         N'Driver License', N'DEMO-ID-0002', N'Juan Repair Shop', N'Owner', 42000, N'Regular', '2019-06-01'),
        (3, N'Maria', N'Luisa', N'Santos', N'8 Example Avenue, Panabo City', '09170000003', N'Employed', 1,
         N'Philippine National ID', N'DEMO-ID-0003', N'Example Clinic', N'Assistant', 28000, N'Regular', '2021-03-01');
    SET IDENTITY_INSERT dbo.Customers OFF;

    SET IDENTITY_INSERT dbo.BorrowerAccounts ON;
    INSERT dbo.BorrowerAccounts
        (BorrowerAccountId, CustomerId, FirstName, MiddleName, LastName, Email, PasswordHash,
         IsActive, EmailVerifiedAt, ContactNumber)
    VALUES
        (1, 1, N'Ana', N'Marie', N'Reyes', N'ana.demo@example.test',
         N'$2y$10$HKI/6ANwrR8uYuaxfZmss.RxgTsiwwFB6LN0Fni86fIf13/wSc76C', 1,
         '2026-12-01T09:00:00', '09170000001');
    SET IDENTITY_INSERT dbo.BorrowerAccounts OFF;

    INSERT dbo.BorrowerProfiles
        (BorrowerAccountId, Address, EmploymentStatus, EmployerName, Occupation, MonthlyIncome, EmploymentStartDate)
    VALUES
        (1, N'123 Demo Street, Davao City', N'Employed', N'Demo Trading', N'Sales Associate', 30000, '2020-01-15');

    SET IDENTITY_INSERT dbo.LoanProducts ON;
    INSERT dbo.LoanProducts
        (LoanProductId, ProductName, InterestRate, InterestType, InterestMethod, ServiceCharge,
         MinimumAmount, MaximumAmount, GracePeriodDays, PenaltyRate, IsActive, RequiresCollateral)
    VALUES
        (1, N'Demo Personal Loan', 12, N'Fixed', N'Flat Rate', 120, 1000, 100000, 7, 2, 1, 0),
        (2, N'Emergency Loan', 18, N'Fixed', N'Flat Rate', 100, 1000, 30000, 5, 2, 1, 0),
        (3, N'Education Loan', 10, N'Fixed', N'Flat Rate', 150, 5000, 80000, 7, 2, 1, 0),
        (4, N'Small Business Loan', 14, N'Fixed', N'Flat Rate', 300, 10000, 200000, 7, 2, 1, 0);
    SET IDENTITY_INSERT dbo.LoanProducts OFF;

    SET IDENTITY_INSERT dbo.LoanProductTerms ON;
    INSERT dbo.LoanProductTerms (LoanProductTermId, LoanProductId, TermMonths)
    VALUES
        (1, 1, 3), (2, 1, 6), (3, 1, 12),
        (4, 2, 3), (5, 2, 6),
        (6, 3, 6), (7, 3, 12), (8, 3, 18),
        (9, 4, 6), (10, 4, 12), (11, 4, 24);
    SET IDENTITY_INSERT dbo.LoanProductTerms OFF;

    SET IDENTITY_INSERT dbo.LoanProductDocuments ON;
    INSERT dbo.LoanProductDocuments (LoanProductDocumentId, LoanProductId, DocumentName, IsRequired)
    VALUES
        (1, 1, N'Government-issued ID', 1), (2, 1, N'Proof of income', 1),
        (3, 2, N'Government-issued ID', 1), (4, 2, N'Proof of income', 1),
        (5, 3, N'Government-issued ID', 1), (6, 3, N'Proof of enrollment', 1),
        (7, 3, N'Proof of income', 1),
        (8, 4, N'Government-issued ID', 1), (9, 4, N'Business permit', 1),
        (10, 4, N'Proof of income', 1);
    SET IDENTITY_INSERT dbo.LoanProductDocuments OFF;

    SET IDENTITY_INSERT dbo.LoanApplications ON;
    INSERT dbo.LoanApplications
        (ApplicationId, CustomerId, LoanProductTermId, RequestedAmount, LoanPurpose, DesiredReleaseDate,
         ApplicationStatus, ApplicationDate, ApprovalRemarks, EvaluatedBy, EvaluatedAt,
         ApprovedAmount, ApprovedAt, ApprovedBy, DeclaredMonthlyIncome, DeclaredMonthlyExpenses)
    VALUES
        (1, 1, 3, 12000, N'Household and small business expenses', '2026-08-10', N'Released', '2026-08-10T09:00:00', N'Demo approval', 2, '2026-08-11T09:00:00', 12000, '2026-08-12T09:00:00', 2, 30000, 12000),
        (2, 2, 2, 6000, N'Business supplies', '2026-11-10', N'Released', '2026-11-10T09:00:00', N'Demo approval', 2, '2026-11-11T09:00:00', 6000, '2026-11-12T09:00:00', 2, 42000, 17000),
        (3, 3, 2, 6000, N'Medical and family expenses', '2026-01-10', N'Released', '2026-01-10T09:00:00', N'Demo approval', 2, '2026-01-11T09:00:00', 6000, '2026-01-12T09:00:00', 2, 28000, 13000);
    SET IDENTITY_INSERT dbo.LoanApplications OFF;

    SET IDENTITY_INSERT dbo.LoanEvaluations ON;
    INSERT dbo.LoanEvaluations
        (EvaluationId, ApplicationId, CreditScore, ExistingLoanCount, EvaluationResult, EvaluationRemarks,
         EvaluatedAt, EvaluatedBy, MonthlyIncome, MonthlyExpenses, ExistingMonthlyObligations,
         ProposedMonthlyPayment, RemainingMonthlyIncome, DebtToIncomeRatio)
    VALUES
        (1, 1, 75, 0, N'Eligible for Approval', N'Demo evaluation', '2026-08-11T09:00:00', 2, 30000, 12000, 0, 1130, 16870, 4.52),
        (2, 2, 78, 0, N'Eligible for Approval', N'Demo evaluation', '2026-11-11T09:00:00', 2, 42000, 17000, 0, 1080, 23920, 2.57),
        (3, 3, 80, 0, N'Eligible for Approval', N'Demo evaluation', '2026-01-11T09:00:00', 2, 28000, 13000, 0, 1080, 13920, 3.86);
    SET IDENTITY_INSERT dbo.LoanEvaluations OFF;

    SET IDENTITY_INSERT dbo.LoanApprovalDecisions ON;
    INSERT dbo.LoanApprovalDecisions
        (ApprovalDecisionId, ApplicationId, ApprovalLevel, ApproverId, Decision, ApprovedAmount, Remarks, DecidedAt, IsOverride)
    VALUES
        (1, 1, 1, 2, N'Approved', 12000, N'Demo approval', '2026-08-12T09:00:00', 0),
        (2, 2, 1, 2, N'Approved', 6000, N'Demo approval', '2026-11-12T09:00:00', 0),
        (3, 3, 1, 2, N'Approved', 6000, N'Demo approval', '2026-01-12T09:00:00', 0);
    SET IDENTITY_INSERT dbo.LoanApprovalDecisions OFF;

    SET IDENTITY_INSERT dbo.LoanApplicationDocuments ON;
    INSERT dbo.LoanApplicationDocuments
        (LoanApplicationDocumentId, ApplicationId, LoanProductDocumentId, IsSubmitted, SubmittedAt,
         Remarks, DocumentNameSnapshot, IsRequiredSnapshot, ReviewStatus)
    VALUES
        (1, 1, 1, 1, '2026-08-10T10:00:00', NULL, N'Government-issued ID', 1, N'Accepted'),
        (2, 1, 2, 1, '2026-08-10T10:00:00', NULL, N'Proof of income', 1, N'Accepted'),
        (3, 2, 1, 1, '2026-11-10T10:00:00', NULL, N'Government-issued ID', 1, N'Accepted'),
        (4, 2, 2, 1, '2026-11-10T10:00:00', NULL, N'Proof of income', 1, N'Accepted'),
        (5, 3, 1, 1, '2026-01-10T10:00:00', NULL, N'Government-issued ID', 1, N'Accepted'),
        (6, 3, 2, 1, '2026-01-10T10:00:00', NULL, N'Proof of income', 1, N'Accepted');
    SET IDENTITY_INSERT dbo.LoanApplicationDocuments OFF;

    SET IDENTITY_INSERT dbo.LoanApplicationHistory ON;
    INSERT dbo.LoanApplicationHistory (HistoryId, ApplicationId, PreviousStatus, NewStatus, Remarks, ChangedAt, ChangedBy)
    VALUES
        (1, 1, NULL, N'Pending', N'Demo application created', '2026-08-10T09:00:00', 2),
        (2, 1, N'Pending', N'Under Review', N'Review started', '2026-08-11T08:00:00', 2),
        (3, 1, N'Under Review', N'Approved', N'Demo approval', '2026-08-12T09:00:00', 2),
        (4, 1, N'Approved', N'Released', N'Demo disbursement', '2026-08-15T09:00:00', 3),
        (5, 2, NULL, N'Pending', N'Demo application created', '2026-11-10T09:00:00', 2),
        (6, 2, N'Pending', N'Under Review', N'Review started', '2026-11-11T08:00:00', 2),
        (7, 2, N'Under Review', N'Approved', N'Demo approval', '2026-11-12T09:00:00', 2),
        (8, 2, N'Approved', N'Released', N'Demo disbursement', '2026-11-15T09:00:00', 3),
        (9, 3, NULL, N'Pending', N'Demo application created', '2026-01-10T09:00:00', 2),
        (10, 3, N'Pending', N'Under Review', N'Review started', '2026-01-11T08:00:00', 2),
        (11, 3, N'Under Review', N'Approved', N'Demo approval', '2026-01-12T09:00:00', 2),
        (12, 3, N'Approved', N'Released', N'Demo disbursement', '2026-01-15T09:00:00', 3);
    SET IDENTITY_INSERT dbo.LoanApplicationHistory OFF;

    SET IDENTITY_INSERT dbo.Loans ON;
    INSERT dbo.Loans
        (LoanId, ApplicationId, CustomerId, LoanAmount, InterestRate, InterestMethod, TermMonths,
         ReleaseDate, MaturityDate, LoanStatus, TotalInterest, TotalPayable, MonthlyAmortization,
         OutstandingBalance, DisbursementDate, DisbursedBy, InterestType, ServiceCharge,
         GracePeriodDays, PenaltyRate, ReleaseMethod, DisbursementReference, DisbursementRemarks)
    VALUES
        (1, 1, 1, 12000, 12, N'Flat Rate', 12, '2026-08-15', '2027-08-15', N'Overdue', 1440, 13560, 1130, 13260, '2026-08-15T09:00:00', 3, N'Fixed', 120, 7, 2, N'Cash', N'DEMO-REL-0001', N'Demo overdue loan with a partial payment.'),
        (2, 2, 2, 6000, 12, N'Flat Rate', 6, '2026-11-15', '2027-05-15', N'Active', 360, 6480, 1080, 6480, '2026-11-15T09:00:00', 3, N'Fixed', 120, 7, 2, N'Bank transfer', N'DEMO-REL-0002', N'Demo current loan.'),
        (3, 3, 3, 6000, 12, N'Flat Rate', 6, '2026-01-15', '2026-07-15', N'Fully Paid', 360, 6480, 1080, 0, '2026-01-15T09:00:00', 3, N'Fixed', 120, 7, 2, N'Cash', N'DEMO-REL-0003', N'Demo fully paid loan.');
    SET IDENTITY_INSERT dbo.Loans OFF;

    SET IDENTITY_INSERT dbo.PaymentSchedules ON;
    ;WITH Numbers AS
    (
        SELECT TOP (12) CONVERT(int, ROW_NUMBER() OVER (ORDER BY (SELECT NULL))) AS InstallmentNumber
        FROM sys.all_objects
    ),
    LoanTerms AS
    (
        SELECT LoanId, LoanAmount, TotalInterest, ServiceCharge, TermMonths, ReleaseDate
        FROM dbo.Loans
        WHERE LoanId IN (1, 2, 3)
    )
    INSERT dbo.PaymentSchedules
        (ScheduleId, LoanId, InstallmentNumber, DueDate, PrincipalDue, InterestDue, TotalDue,
         AmountPaid, PaymentStatus, PaidDate, ServiceChargeDue)
    SELECT CASE l.LoanId WHEN 1 THEN 0 WHEN 2 THEN 12 ELSE 18 END + n.InstallmentNumber,
        l.LoanId, n.InstallmentNumber,
        DATEADD(MONTH, n.InstallmentNumber, l.ReleaseDate),
        l.LoanAmount / l.TermMonths,
        l.TotalInterest / l.TermMonths,
        (l.LoanAmount / l.TermMonths) + (l.TotalInterest / l.TermMonths) + (l.ServiceCharge / l.TermMonths),
        CASE WHEN l.LoanId = 1 AND n.InstallmentNumber = 1 THEN 300
             WHEN l.LoanId = 3 THEN l.LoanAmount / l.TermMonths + l.TotalInterest / l.TermMonths + l.ServiceCharge / l.TermMonths
             ELSE 0 END,
        CASE WHEN l.LoanId = 1 AND n.InstallmentNumber = 1 THEN N'Partially Paid'
             WHEN l.LoanId = 1 AND DATEADD(MONTH, n.InstallmentNumber, l.ReleaseDate) < '2026-12-15' THEN N'Overdue'
             WHEN l.LoanId = 3 THEN N'Paid' ELSE N'Pending' END,
        CASE WHEN l.LoanId = 3 THEN DATEADD(MONTH, n.InstallmentNumber, l.ReleaseDate) ELSE NULL END,
        l.ServiceCharge / l.TermMonths
    FROM LoanTerms l
    JOIN Numbers n ON n.InstallmentNumber <= l.TermMonths;
    SET IDENTITY_INSERT dbo.PaymentSchedules OFF;

    ;WITH Numbers AS
    (
        SELECT TOP (12) CONVERT(int, ROW_NUMBER() OVER (ORDER BY (SELECT NULL))) AS InstallmentNumber
        FROM sys.all_objects
    )
    INSERT dbo.AmortizationEntries
        (LoanId, InstallmentNumber, PaymentDate, BeginningBalance, PrincipalAmount, InterestAmount, EndingBalance)
    SELECT l.LoanId, n.InstallmentNumber,
        DATEADD(MONTH, n.InstallmentNumber, l.ReleaseDate),
        l.LoanAmount - (l.LoanAmount / l.TermMonths) * (n.InstallmentNumber - 1),
        l.LoanAmount / l.TermMonths,
        l.TotalInterest / l.TermMonths,
        l.LoanAmount - (l.LoanAmount / l.TermMonths) * n.InstallmentNumber
    FROM dbo.Loans l
    JOIN Numbers n ON n.InstallmentNumber <= l.TermMonths
    WHERE l.LoanId IN (1, 2, 3);

    SET IDENTITY_INSERT dbo.Payments ON;
    INSERT dbo.Payments
        (PaymentId, LoanId, PaymentAmount, PaymentDate, PaymentMethod, ReferenceNumber, Remarks,
         PrincipalPaid, InterestPaid, PenaltyPaid, ChargesPaid, ProcessedBy)
    VALUES
        (1, 1, 300, '2026-10-01T10:00:00', N'Cash', N'DEMO-PAY-0001', N'Partial installment payment.', 170, 120, 0, 10, 3),
        (2, 3, 1080, '2026-02-15T10:00:00', N'Cash', N'DEMO-PAY-0002', N'Installment paid in full.', 1000, 60, 0, 20, 3),
        (3, 3, 1080, '2026-03-15T10:00:00', N'Cash', N'DEMO-PAY-0003', N'Installment paid in full.', 1000, 60, 0, 20, 3),
        (4, 3, 1080, '2026-04-15T10:00:00', N'Cash', N'DEMO-PAY-0004', N'Installment paid in full.', 1000, 60, 0, 20, 3),
        (5, 3, 1080, '2026-05-15T10:00:00', N'Cash', N'DEMO-PAY-0005', N'Installment paid in full.', 1000, 60, 0, 20, 3),
        (6, 3, 1080, '2026-06-15T10:00:00', N'Cash', N'DEMO-PAY-0006', N'Installment paid in full.', 1000, 60, 0, 20, 3),
        (7, 3, 1080, '2026-07-15T10:00:00', N'Cash', N'DEMO-PAY-0007', N'Installment paid in full.', 1000, 60, 0, 20, 3);
    SET IDENTITY_INSERT dbo.Payments OFF;

    INSERT dbo.PaymentAllocations
        (PaymentId, ScheduleId, ServiceChargePaid, InterestPaid, PrincipalPaid, AllocationAmount)
    VALUES
        (1, 1, 10, 120, 170, 300),
        (2, 19, 20, 60, 1000, 1080),
        (3, 20, 20, 60, 1000, 1080),
        (4, 21, 20, 60, 1000, 1080),
        (5, 22, 20, 60, 1000, 1080),
        (6, 23, 20, 60, 1000, 1080),
        (7, 24, 20, 60, 1000, 1080);

    DECLARE emptyIdentityCursor CURSOR LOCAL FAST_FORWARD FOR
        SELECT s.name, t.name
        FROM sys.tables t
        JOIN sys.schemas s ON s.schema_id = t.schema_id
        WHERE t.is_ms_shipped = 0
          AND OBJECTPROPERTY(t.object_id, 'TableHasIdentity') = 1;

    OPEN emptyIdentityCursor;
    FETCH NEXT FROM emptyIdentityCursor INTO @tableSchema, @tableName;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @statement = N'IF NOT EXISTS (SELECT 1 FROM ' + QUOTENAME(@tableSchema) + N'.' + QUOTENAME(@tableName)
            + N') DBCC CHECKIDENT (N''' + QUOTENAME(@tableSchema) + N'.' + QUOTENAME(@tableName)
            + N''', RESEED, 1) WITH NO_INFOMSGS;';
        EXEC sys.sp_executesql @statement;
        FETCH NEXT FROM emptyIdentityCursor INTO @tableSchema, @tableName;
    END;
    CLOSE emptyIdentityCursor;
    DEALLOCATE emptyIdentityCursor;

    OPEN constraintCursor;
    FETCH NEXT FROM constraintCursor INTO @tableSchema, @tableName;
    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @statement = N'ALTER TABLE ' + QUOTENAME(@tableSchema) + N'.' + QUOTENAME(@tableName)
            + N' WITH CHECK CHECK CONSTRAINT ALL;';
        EXEC sys.sp_executesql @statement;
        FETCH NEXT FROM constraintCursor INTO @tableSchema, @tableName;
    END;
    CLOSE constraintCursor;
    DEALLOCATE constraintCursor;

    IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NOT NULL
        ENABLE TRIGGER TR_AuditLogs_AppendOnly ON dbo.AuditLogs;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF CURSOR_STATUS('local', 'constraintCursor') >= 0
    BEGIN
        CLOSE constraintCursor;
        DEALLOCATE constraintCursor;
    END;
    IF CURSOR_STATUS('local', 'emptyIdentityCursor') >= 0
    BEGIN
        CLOSE emptyIdentityCursor;
        DEALLOCATE emptyIdentityCursor;
    END;
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

-- Demo user passwords are all Demo123!. Borrower account: ana.demo@example.test.
