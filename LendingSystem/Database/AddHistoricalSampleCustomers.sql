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
        WHERE ContactNumber IN ('09990001001', '09990001002', '09990001003')
    )
        THROW 51000, 'The historical sample customer set already exists. No records were added.', 1;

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
        EmploymentStatus nvarchar(100) NOT NULL,
        EmploymentStartDate date NOT NULL,
        CreatedAt datetime2(7) NOT NULL,
        IdentificationNumber nvarchar(200) NOT NULL,
        EmployerName nvarchar(300) NOT NULL,
        Occupation nvarchar(200) NOT NULL,
        MonthlyIncome decimal(18, 2) NOT NULL
    );

    INSERT INTO @CustomerSeed
    VALUES
        ('HISTORY5', N'Rina', N'Mae', N'Navarro', '09990001001',
         N'Sample address, Davao City', N'Employed', '2018-05-01', '2021-01-01',
         N'SAMPLE-H5-001', N'Sample Cooperative', N'Store Supervisor', 45000),
        ('HISTORY2', N'Paolo', N'Luis', N'Mendoza', '09990001002',
         N'Sample address, Tagum City', N'Self-Employed', '2020-08-01', '2024-11-15',
         N'SAMPLE-H2-001', N'Sample Repair Shop', N'Owner', 35000),
        ('NEW', N'Teresa', N'Anne', N'Villanueva', '09990001003',
         N'Sample address, Panabo City', N'Employed', '2022-03-01', '2026-12-16',
         N'SAMPLE-NEW-001', N'Sample Medical Supply', N'Assistant', 30000);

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
        EmploymentStatus, EmploymentStartDate, 1, CreatedAt,
        N'Sample ID', IdentificationNumber, EmployerName, Occupation,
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
        MonthlyIncome decimal(18, 2) NOT NULL,
        MonthlyExpenses decimal(18, 2) NOT NULL,
        ExistingLoanCount int NOT NULL,
        CreditScore int NOT NULL,
        PRIMARY KEY (CustomerKey, ApplicationDate)
    );

    INSERT INTO @LoanSeed
    VALUES
        ('HISTORY5', '2020-12-20T09:00:00', '2021-01-15', 24000, 45000, 21000, 0, 78),
        ('HISTORY5', '2024-12-20T09:00:00', '2025-01-15', 36000, 50000, 24000, 1, 83),
        ('HISTORY2', '2024-11-20T09:00:00', '2024-12-15', 18000, 35000, 17000, 0, 80);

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
        N'Synthetic historical sample loan', seed.ReleaseDate, N'Released', seed.ApplicationDate,
        N'Synthetic historical sample record.', 2, DATEADD(day, 4, seed.ApplicationDate),
        seed.LoanAmount, DATEADD(day, 5, seed.ApplicationDate), 2,
        seed.MonthlyIncome, seed.MonthlyExpenses
    FROM @LoanSeed AS seed
    JOIN @CustomerMap AS customers ON customers.CustomerKey = seed.CustomerKey
    JOIN dbo.LoanProductTerms AS term
      ON term.LoanProductId = 1 AND term.TermMonths = 12;

    DECLARE @Applications TABLE
    (
        ApplicationId int NOT NULL PRIMARY KEY,
        CustomerId int NOT NULL,
        CustomerKey varchar(12) NOT NULL,
        ApplicationDate datetime2(7) NOT NULL,
        ReleaseDate date NOT NULL,
        LoanAmount decimal(18, 2) NOT NULL,
        MonthlyIncome decimal(18, 2) NOT NULL,
        MonthlyExpenses decimal(18, 2) NOT NULL,
        ExistingLoanCount int NOT NULL,
        CreditScore int NOT NULL
    );

    INSERT INTO @Applications
    SELECT
        inserted.ApplicationId, inserted.CustomerId, seed.CustomerKey,
        seed.ApplicationDate, seed.ReleaseDate, seed.LoanAmount,
        seed.MonthlyIncome, seed.MonthlyExpenses,
        seed.ExistingLoanCount, seed.CreditScore
    FROM @InsertedApplications AS inserted
    JOIN @LoanSeed AS seed
      ON seed.ApplicationDate = inserted.ApplicationDate
    JOIN @CustomerMap AS customers
      ON customers.CustomerId = inserted.CustomerId
     AND customers.CustomerKey = seed.CustomerKey;

    INSERT INTO dbo.LoanEvaluations
    (
        ApplicationId, CreditScore, ExistingLoanCount, EvaluationResult,
        EvaluationRemarks, EvaluatedAt, EvaluatedBy, MonthlyIncome,
        MonthlyExpenses, ExistingMonthlyObligations, ProposedMonthlyPayment,
        RemainingMonthlyIncome, DebtToIncomeRatio
    )
    SELECT
        ApplicationId, CreditScore, ExistingLoanCount, N'Eligible for Approval',
        N'Synthetic historical sample assessment.', DATEADD(day, 4, ApplicationDate), 2,
        MonthlyIncome, MonthlyExpenses, 0,
        (LoanAmount + (LoanAmount * 0.12) + 120) / 12,
        MonthlyIncome - MonthlyExpenses - ((LoanAmount + (LoanAmount * 0.12) + 120) / 12),
        ((LoanAmount + (LoanAmount * 0.12) + 120) / 12) / MonthlyIncome * 100
    FROM @Applications;

    INSERT INTO dbo.LoanApprovalDecisions
        (ApplicationId, ApprovalLevel, ApproverId, Decision, ApprovedAmount, Remarks, DecidedAt, IsOverride)
    SELECT
        ApplicationId, 1, 2, N'Approved', LoanAmount,
        N'Synthetic historical sample approval.', DATEADD(day, 5, ApplicationDate), 0
    FROM @Applications;

    INSERT INTO dbo.LoanApplicationDocuments
        (ApplicationId, LoanProductDocumentId, IsSubmitted, SubmittedAt,
         Remarks, DocumentNameSnapshot, IsRequiredSnapshot, ReviewStatus)
    SELECT
        apps.ApplicationId, documents.LoanProductDocumentId, 1, apps.ApplicationDate,
        N'Synthetic sample document record.', documents.DocumentName, documents.IsRequired, N'Accepted'
    FROM @Applications AS apps
    JOIN dbo.LoanProductDocuments AS documents ON documents.LoanProductId = 1;

    INSERT INTO dbo.LoanApplicationHistory
        (ApplicationId, PreviousStatus, NewStatus, Remarks, ChangedAt, ChangedBy)
    SELECT ApplicationId, NULL, N'Pending', N'Synthetic sample application received.', ApplicationDate, 2
    FROM @Applications
    UNION ALL
    SELECT ApplicationId, N'Pending', N'Under Review', N'Synthetic sample review started.', DATEADD(day, 1, ApplicationDate), 2
    FROM @Applications
    UNION ALL
    SELECT ApplicationId, N'Under Review', N'Approved', N'Synthetic sample loan approved.', DATEADD(day, 5, ApplicationDate), 2
    FROM @Applications
    UNION ALL
    SELECT ApplicationId, N'Approved', N'Released', N'Synthetic sample loan released.',
           DATEADD(hour, 10, CONVERT(datetime2(7), ReleaseDate)), 3
    FROM @Applications;

    DECLARE @InsertedLoans TABLE
    (
        LoanId int NOT NULL,
        ApplicationId int NOT NULL,
        CustomerId int NOT NULL,
        LoanAmount decimal(18, 2) NOT NULL,
        TotalInterest decimal(18, 2) NOT NULL,
        ServiceCharge decimal(18, 2) NOT NULL,
        ReleaseDate date NOT NULL,
        MonthlyAmortization decimal(18, 2) NOT NULL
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
           INSERTED.ReleaseDate, INSERTED.MonthlyAmortization
        INTO @InsertedLoans
            (LoanId, ApplicationId, CustomerId, LoanAmount, TotalInterest,
             ServiceCharge, ReleaseDate, MonthlyAmortization)
    SELECT
        apps.ApplicationId, apps.CustomerId, apps.LoanAmount, 12, N'Flat Rate',
        12, apps.ReleaseDate, DATEADD(month, 12, apps.ReleaseDate), N'Fully Paid',
        apps.LoanAmount * 0.12, apps.LoanAmount * 1.12 + 120,
        (apps.LoanAmount * 1.12 + 120) / 12, 0,
        DATEADD(hour, 10, CONVERT(datetime2(7), apps.ReleaseDate)),
        DATEADD(hour, 10, CONVERT(datetime2(7), DATEADD(month, 12, apps.ReleaseDate))),
        N'Synthetic historical sample loan.', 3, N'Fixed', 120, 7, 2,
        N'Cash', CONCAT(N'SAMPLE-REL-', apps.ApplicationId),
        N'Synthetic historical sample record.', apps.ReleaseDate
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
        loans.LoanAmount / 12 + loans.TotalInterest / 12 + loans.ServiceCharge / 12,
        N'Paid', DATEADD(month, installments.InstallmentNumber, loans.ReleaseDate),
        loans.ServiceCharge / 12
    FROM @InsertedLoans AS loans
    CROSS JOIN Installments AS installments;

    INSERT INTO dbo.AmortizationEntries
        (LoanId, InstallmentNumber, PaymentDate, BeginningBalance,
         PrincipalAmount, InterestAmount, EndingBalance)
    SELECT
        loans.LoanId, schedules.InstallmentNumber, schedules.DueDate,
        loans.LoanAmount - (loans.LoanAmount / 12) * (schedules.InstallmentNumber - 1),
        schedules.PrincipalDue, schedules.InterestDue,
        loans.LoanAmount - (loans.LoanAmount / 12) * schedules.InstallmentNumber
    FROM @InsertedLoans AS loans
    JOIN @Schedules AS schedules ON schedules.LoanId = loans.LoanId;

    DECLARE @PaymentSeed TABLE
    (
        ScheduleId int NOT NULL,
        LoanId int NOT NULL,
        InstallmentNumber int NOT NULL,
        DueDate date NOT NULL,
        PaymentAmount decimal(18, 2) NOT NULL,
        PrincipalPaid decimal(18, 2) NOT NULL,
        InterestPaid decimal(18, 2) NOT NULL,
        ChargesPaid decimal(18, 2) NOT NULL,
        ReferenceNumber nvarchar(200) NOT NULL
    );

    INSERT INTO @PaymentSeed
    SELECT
        schedules.ScheduleId, loans.LoanId, schedules.InstallmentNumber,
        schedules.DueDate, schedules.TotalDue, schedules.PrincipalDue,
        schedules.InterestDue, schedules.ServiceChargeDue,
        CONCAT(N'SAMPLE-PAY-', loans.LoanId, N'-', schedules.InstallmentNumber)
    FROM @Schedules AS schedules
    JOIN @InsertedLoans AS loans ON loans.LoanId = schedules.LoanId;

    DECLARE @InsertedPayments TABLE
    (
        PaymentId int NOT NULL,
        ReferenceNumber nvarchar(200) NOT NULL
    );

    INSERT INTO dbo.Payments
        (LoanId, PaymentAmount, PaymentDate, PaymentMethod, ReferenceNumber,
         Remarks, PrincipalPaid, InterestPaid, PenaltyPaid, ChargesPaid, ProcessedBy)
    OUTPUT INSERTED.PaymentId, INSERTED.ReferenceNumber
        INTO @InsertedPayments (PaymentId, ReferenceNumber)
    SELECT
        LoanId, PaymentAmount, DATEADD(hour, 10, CONVERT(datetime2(7), DueDate)),
        N'Cash', ReferenceNumber, N'Synthetic historical sample installment.',
        PrincipalPaid, InterestPaid, 0, ChargesPaid, 3
    FROM @PaymentSeed;

    INSERT INTO dbo.PaymentAllocations
        (PaymentId, ScheduleId, ServiceChargePaid, InterestPaid, PrincipalPaid, AllocationAmount)
    SELECT
        inserted.PaymentId, seed.ScheduleId, seed.ChargesPaid, seed.InterestPaid,
        seed.PrincipalPaid, seed.PaymentAmount
    FROM @PaymentSeed AS seed
    JOIN @InsertedPayments AS inserted
      ON inserted.ReferenceNumber = seed.ReferenceNumber;

    COMMIT TRANSACTION;

    SELECT
        customers.CustomerId, customers.FirstName, customers.LastName,
        customers.ContactNumber, customers.CreatedAt,
        COUNT(loans.LoanId) AS LoanCount,
        MIN(loans.ReleaseDate) AS FirstLoanDate,
        MAX(loans.MaturityDate) AS LastMaturityDate
    FROM dbo.Customers AS customers
    LEFT JOIN dbo.Loans AS loans ON loans.CustomerId = customers.CustomerId
    WHERE customers.ContactNumber IN ('09990001001', '09990001002', '09990001003')
    GROUP BY customers.CustomerId, customers.FirstName, customers.LastName,
             customers.ContactNumber, customers.CreatedAt
    ORDER BY customers.CustomerId;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
