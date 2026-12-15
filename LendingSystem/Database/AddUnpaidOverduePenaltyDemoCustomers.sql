SET NOCOUNT ON;
SET XACT_ABORT ON;
SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS
    (
        SELECT 1
        FROM dbo.Customers
        WHERE ContactNumber IN ('09990001004', '09990001005')
    )
        THROW 51000, 'The unpaid overdue penalty demo customers already exist. No records were added.', 1;

    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.LoanProductTerms
        WHERE LoanProductId = 1 AND TermMonths = 12
    )
        THROW 51001, 'The sample personal loan product with a 12-month term is unavailable.', 1;

    IF NOT EXISTS
    (
        SELECT 1 FROM dbo.Users
        WHERE UserId = 2 AND IsActive = 1 AND Role = N'Loan Officer'
    ) OR NOT EXISTS
    (
        SELECT 1 FROM dbo.Users
        WHERE UserId = 3 AND IsActive = 1 AND Role = N'Cashier/Teller'
    )
        THROW 51002, 'The sample loan officer or cashier account is unavailable.', 1;

    DECLARE @CustomerSeed TABLE
    (
        CustomerKey varchar(12) NOT NULL PRIMARY KEY,
        FirstName nvarchar(75) NOT NULL,
        MiddleName nvarchar(75) NULL,
        LastName nvarchar(75) NOT NULL,
        ContactNumber varchar(20) NOT NULL,
        Address nvarchar(300) NOT NULL,
        EmploymentStartDate date NOT NULL,
        EmployerName nvarchar(300) NOT NULL,
        Occupation nvarchar(200) NOT NULL,
        MonthlyIncome decimal(18, 2) NOT NULL,
        MonthlyExpenses decimal(18, 2) NOT NULL
    );

    INSERT INTO @CustomerSeed
    VALUES
        ('PENALTY-A', N'Adrian', N'Mark', N'Flores', '09990001004',
         N'Sample address, Davao City', '2019-04-01',
         N'Sample Hardware Supply', N'Store Supervisor', 40000, 20000),
        ('PENALTY-B', N'Bea', N'Nicole', N'Cruz', '09990001005',
         N'Sample address, Tagum City', '2020-09-01',
         N'Sample Catering Services', N'Operations Assistant', 46000, 23000);

    DECLARE @InsertedCustomers TABLE
    (
        ContactNumber varchar(20) NOT NULL,
        CustomerId int NOT NULL
    );

    INSERT INTO dbo.Customers
    (
        FirstName, MiddleName, LastName, Address, ContactNumber,
        EmploymentStatus, EmploymentStartDate, IsActive, CreatedAt,
        IdentificationType, IdentificationNumber, EmployerName, Occupation,
        MonthlyIncome, CustomerClassification
    )
    OUTPUT INSERTED.ContactNumber, INSERTED.CustomerId
        INTO @InsertedCustomers (ContactNumber, CustomerId)
    SELECT
        FirstName, MiddleName, LastName, Address, ContactNumber,
        N'Employed', EmploymentStartDate, 1, '2026-04-01',
        N'Sample ID', CONCAT(N'SAMPLE-PEN-', CustomerKey), EmployerName, Occupation,
        MonthlyIncome, N'Regular'
    FROM @CustomerSeed;

    DECLARE @CustomerMap TABLE
    (
        CustomerKey varchar(12) NOT NULL PRIMARY KEY,
        CustomerId int NOT NULL UNIQUE
    );

    INSERT INTO @CustomerMap (CustomerKey, CustomerId)
    SELECT seed.CustomerKey, inserted.CustomerId
    FROM @CustomerSeed AS seed
    JOIN @InsertedCustomers AS inserted
      ON inserted.ContactNumber = seed.ContactNumber;

    DECLARE @LoanSeed TABLE
    (
        CustomerKey varchar(12) NOT NULL,
        ApplicationDate datetime2(7) NOT NULL,
        ReleaseDate date NOT NULL,
        LoanAmount decimal(18, 2) NOT NULL,
        PRIMARY KEY (CustomerKey, ApplicationDate)
    );

    INSERT INTO @LoanSeed
    VALUES
        ('PENALTY-A', '2026-04-20T09:00:00', '2026-05-15', 12000),
        ('PENALTY-B', '2026-04-20T09:00:00', '2026-05-15', 18000);

    DECLARE @InsertedApplications TABLE
    (
        ApplicationId int NOT NULL,
        CustomerId int NOT NULL,
        ApplicationDate datetime2(7) NOT NULL
    );

    INSERT INTO dbo.LoanApplications
    (
        CustomerId, LoanProductTermId, RequestedAmount, LoanPurpose,
        DesiredReleaseDate, ApplicationStatus, ApplicationDate,
        ApprovalRemarks, EvaluatedBy, EvaluatedAt, ApprovedAmount,
        ApprovedAt, ApprovedBy, DeclaredMonthlyIncome, DeclaredMonthlyExpenses
    )
    OUTPUT INSERTED.ApplicationId, INSERTED.CustomerId, INSERTED.ApplicationDate
        INTO @InsertedApplications (ApplicationId, CustomerId, ApplicationDate)
    SELECT
        customers.CustomerId, term.LoanProductTermId, seed.LoanAmount,
        N'Synthetic overdue penalty demonstration loan', seed.ReleaseDate, N'Released', seed.ApplicationDate,
        N'Synthetic demonstration record.', 2, DATEADD(day, 4, seed.ApplicationDate),
        seed.LoanAmount, DATEADD(day, 5, seed.ApplicationDate), 2,
        customersSeed.MonthlyIncome, customersSeed.MonthlyExpenses
    FROM @LoanSeed AS seed
    JOIN @CustomerMap AS customers ON customers.CustomerKey = seed.CustomerKey
    JOIN @CustomerSeed AS customersSeed ON customersSeed.CustomerKey = seed.CustomerKey
    JOIN dbo.LoanProductTerms AS term
      ON term.LoanProductId = 1 AND term.TermMonths = 12;

    DECLARE @Applications TABLE
    (
        ApplicationId int NOT NULL PRIMARY KEY,
        CustomerId int NOT NULL,
        ApplicationDate datetime2(7) NOT NULL,
        ReleaseDate date NOT NULL,
        LoanAmount decimal(18, 2) NOT NULL,
        MonthlyIncome decimal(18, 2) NOT NULL,
        MonthlyExpenses decimal(18, 2) NOT NULL
    );

    INSERT INTO @Applications
    SELECT
        inserted.ApplicationId, inserted.CustomerId, seed.ApplicationDate,
        seed.ReleaseDate, seed.LoanAmount, customersSeed.MonthlyIncome,
        customersSeed.MonthlyExpenses
    FROM @InsertedApplications AS inserted
    JOIN @LoanSeed AS seed ON seed.ApplicationDate = inserted.ApplicationDate
    JOIN @CustomerMap AS customers
      ON customers.CustomerId = inserted.CustomerId
     AND customers.CustomerKey = seed.CustomerKey
    JOIN @CustomerSeed AS customersSeed ON customersSeed.CustomerKey = seed.CustomerKey;

    INSERT INTO dbo.LoanEvaluations
    (
        ApplicationId, CreditScore, ExistingLoanCount, EvaluationResult,
        EvaluationRemarks, EvaluatedAt, EvaluatedBy, MonthlyIncome,
        MonthlyExpenses, ExistingMonthlyObligations, ProposedMonthlyPayment,
        RemainingMonthlyIncome, DebtToIncomeRatio
    )
    SELECT
        ApplicationId, 78, 0, N'Eligible for Approval',
        N'Synthetic demonstration assessment.', DATEADD(day, 4, ApplicationDate), 2,
        MonthlyIncome, MonthlyExpenses, 0,
        (LoanAmount * 1.12 + 120) / 12,
        MonthlyIncome - MonthlyExpenses - ((LoanAmount * 1.12 + 120) / 12),
        ((LoanAmount * 1.12 + 120) / 12) / MonthlyIncome * 100
    FROM @Applications;

    INSERT INTO dbo.LoanApprovalDecisions
        (ApplicationId, ApprovalLevel, ApproverId, Decision, ApprovedAmount, Remarks, DecidedAt, IsOverride)
    SELECT
        ApplicationId, 1, 2, N'Approved', LoanAmount,
        N'Synthetic demonstration approval.', DATEADD(day, 5, ApplicationDate), 0
    FROM @Applications;

    INSERT INTO dbo.LoanApplicationDocuments
        (ApplicationId, LoanProductDocumentId, IsSubmitted, SubmittedAt,
         Remarks, DocumentNameSnapshot, IsRequiredSnapshot, ReviewStatus)
    SELECT
        apps.ApplicationId, documents.LoanProductDocumentId, 1, apps.ApplicationDate,
        N'Synthetic demonstration document record.', documents.DocumentName,
        documents.IsRequired, N'Accepted'
    FROM @Applications AS apps
    JOIN dbo.LoanProductDocuments AS documents ON documents.LoanProductId = 1;

    INSERT INTO dbo.LoanApplicationHistory
        (ApplicationId, PreviousStatus, NewStatus, Remarks, ChangedAt, ChangedBy)
    SELECT ApplicationId, NULL, N'Pending', N'Synthetic demonstration application received.', ApplicationDate, 2
    FROM @Applications
    UNION ALL
    SELECT ApplicationId, N'Pending', N'Under Review', N'Synthetic demonstration review started.', DATEADD(day, 1, ApplicationDate), 2
    FROM @Applications
    UNION ALL
    SELECT ApplicationId, N'Under Review', N'Approved', N'Synthetic demonstration loan approved.', DATEADD(day, 5, ApplicationDate), 2
    FROM @Applications
    UNION ALL
    SELECT ApplicationId, N'Approved', N'Released', N'Synthetic demonstration loan released.',
           DATEADD(hour, 10, CONVERT(datetime2(7), ReleaseDate)), 3
    FROM @Applications;

    DECLARE @Loans TABLE
    (
        LoanId int NOT NULL,
        ApplicationId int NOT NULL,
        CustomerId int NOT NULL,
        LoanAmount decimal(18, 2) NOT NULL,
        TotalInterest decimal(18, 2) NOT NULL,
        ServiceCharge decimal(18, 2) NOT NULL,
        ReleaseDate date NOT NULL,
        GracePeriodDays int NOT NULL
    );

    INSERT INTO dbo.Loans
    (
        ApplicationId, CustomerId, LoanAmount, InterestRate, InterestMethod,
        TermMonths, ReleaseDate, MaturityDate, LoanStatus, TotalInterest,
        TotalPayable, MonthlyAmortization, OutstandingBalance,
        DisbursementDate, FullyPaidDate, Remarks, DisbursedBy,
        InterestType, ServiceCharge, GracePeriodDays, PenaltyRate,
        ReleaseMethod, DisbursementReference, DisbursementRemarks, CreatedAt
    )
    OUTPUT INSERTED.LoanId, INSERTED.ApplicationId, INSERTED.CustomerId,
           INSERTED.LoanAmount, INSERTED.TotalInterest, INSERTED.ServiceCharge,
           INSERTED.ReleaseDate, INSERTED.GracePeriodDays
        INTO @Loans
            (LoanId, ApplicationId, CustomerId, LoanAmount, TotalInterest,
             ServiceCharge, ReleaseDate, GracePeriodDays)
    SELECT
        apps.ApplicationId, apps.CustomerId, apps.LoanAmount, 12, N'Flat Rate',
        12, apps.ReleaseDate, DATEADD(month, 12, apps.ReleaseDate), N'Overdue',
        apps.LoanAmount * 0.12, apps.LoanAmount * 1.12 + 120,
        (apps.LoanAmount * 1.12 + 120) / 12, apps.LoanAmount,
        DATEADD(hour, 10, CONVERT(datetime2(7), apps.ReleaseDate)), NULL,
        N'Synthetic sample loan with unpaid installments for penalty demonstration.', 3,
        N'Fixed', 120, 7, 2, N'Cash',
        CONCAT(N'SAMPLE-PEN-REL-', apps.ApplicationId),
        N'Synthetic demonstration record; no payments or penalties have been paid.',
        apps.ReleaseDate
    FROM @Applications AS apps;

    DECLARE @Schedules TABLE
    (
        ScheduleId int NOT NULL,
        LoanId int NOT NULL,
        InstallmentNumber int NOT NULL,
        DueDate date NOT NULL,
        PrincipalDue decimal(18, 2) NOT NULL,
        InterestDue decimal(18, 2) NOT NULL,
        ServiceChargeDue decimal(18, 2) NOT NULL,
        TotalDue decimal(18, 2) NOT NULL
    );

    ;WITH Installments AS
    (
        SELECT number AS InstallmentNumber
        FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12)) AS numbers(number)
    )
    INSERT INTO dbo.PaymentSchedules
        (LoanId, InstallmentNumber, DueDate, PrincipalDue, InterestDue,
         TotalDue, AmountPaid, PaymentStatus, PaidDate, ServiceChargeDue)
    OUTPUT INSERTED.ScheduleId, INSERTED.LoanId, INSERTED.InstallmentNumber,
           INSERTED.DueDate, INSERTED.PrincipalDue, INSERTED.InterestDue,
           INSERTED.ServiceChargeDue, INSERTED.TotalDue
        INTO @Schedules
            (ScheduleId, LoanId, InstallmentNumber, DueDate, PrincipalDue,
             InterestDue, ServiceChargeDue, TotalDue)
    SELECT
        loans.LoanId, installments.InstallmentNumber,
        DATEADD(month, installments.InstallmentNumber, loans.ReleaseDate),
        loans.LoanAmount / 12, loans.TotalInterest / 12,
        loans.LoanAmount / 12 + loans.TotalInterest / 12 + loans.ServiceCharge / 12,
        0,
        CASE WHEN DATEADD(day, loans.GracePeriodDays + 1,
                          DATEADD(month, installments.InstallmentNumber, loans.ReleaseDate)) <= CAST(GETDATE() AS date)
             THEN N'Overdue' ELSE N'Pending' END,
        NULL, loans.ServiceCharge / 12
    FROM @Loans AS loans
    CROSS JOIN Installments AS installments;

    INSERT INTO dbo.AmortizationEntries
        (LoanId, InstallmentNumber, PaymentDate, BeginningBalance,
         PrincipalAmount, InterestAmount, EndingBalance)
    SELECT
        loans.LoanId, schedules.InstallmentNumber, schedules.DueDate,
        loans.LoanAmount - (loans.LoanAmount / 12) * (schedules.InstallmentNumber - 1),
        schedules.PrincipalDue, schedules.InterestDue,
        loans.LoanAmount - (loans.LoanAmount / 12) * schedules.InstallmentNumber
    FROM @Loans AS loans
    JOIN @Schedules AS schedules ON schedules.LoanId = loans.LoanId;

    COMMIT TRANSACTION;

    SELECT
        customers.CustomerId, customers.FirstName, customers.LastName,
        customers.ContactNumber, loans.LoanId, loans.LoanStatus,
        loans.ReleaseDate, MIN(schedules.DueDate) AS FirstInstallmentDue,
        COUNT(schedules.ScheduleId) AS ScheduleCount,
        SUM(CASE WHEN schedules.PaymentStatus = N'Overdue' THEN 1 ELSE 0 END) AS OverdueScheduleCount
    FROM dbo.Customers AS customers
    JOIN @Loans AS insertedLoans ON insertedLoans.CustomerId = customers.CustomerId
    JOIN dbo.Loans AS loans ON loans.LoanId = insertedLoans.LoanId
    JOIN dbo.PaymentSchedules AS schedules ON schedules.LoanId = loans.LoanId
    WHERE customers.ContactNumber IN ('09990001004', '09990001005')
    GROUP BY customers.CustomerId, customers.FirstName, customers.LastName,
             customers.ContactNumber, loans.LoanId, loans.LoanStatus, loans.ReleaseDate
    ORDER BY customers.CustomerId;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
