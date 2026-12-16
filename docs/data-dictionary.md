# SQL Server Data Dictionary

This dictionary lists the tables and columns in the local `LendingSystemDB` database, including SQL types, nullability, keys, identity settings, defaults, computed expressions, and foreign-key references. Generated on 2026-12-16.

Use this document with the [entity relationship diagram](entity-relationship-diagram.md): the ERD shows how the main records relate, while this dictionary lists their SQL Server column definitions.

## dbo.AmortizationEntries

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `EntryId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `LoanId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Loans]([LoanId]) |
| `InstallmentNumber` | `int` | NOT NULL | — | `—` | `—` | `—` |  |
| `PaymentDate` | `date` | NOT NULL | — | `—` | `—` | `—` |  |
| `BeginningBalance` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `PrincipalAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `EndingBalance` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |

## dbo.AuditLogs

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `AuditLogId` | `bigint` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `OccurredAt` | `datetime2(3)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `UserId` | `int` | NULL | — | `—` | `—` | `—` |  |
| `Username` | `nvarchar(50)` | NULL | — | `—` | `—` | `—` |  |
| `Role` | `nvarchar(30)` | NULL | — | `—` | `—` | `—` |  |
| `Module` | `nvarchar(40)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Action` | `nvarchar(60)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Result` | `varchar(10)` | NOT NULL | — | `—` | `—` | `—` |  |
| `RecordType` | `nvarchar(40)` | NOT NULL | — | `—` | `—` | `—` |  |
| `RecordId` | `int` | NULL | — | `—` | `—` | `—` |  |
| `BeforeState` | `nvarchar(2000)` | NULL | — | `—` | `—` | `—` |  |
| `AfterState` | `nvarchar(2000)` | NULL | — | `—` | `—` | `—` |  |

## dbo.BorrowerAccounts

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `BorrowerAccountId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `CustomerId` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `Email` | `nvarchar(254)` | NOT NULL | — | `—` | `—` | `—` |  |
| `PasswordHash` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `IsActive` | `bit` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `LastLoginAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `EmailVerifiedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `ContactNumber` | `varchar(20)` | NULL | — | `—` | `—` | `—` |  |
| `FirstName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `MiddleName` | `nvarchar(75)` | NULL | — | `—` | `—` | `—` |  |
| `LastName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `FullName` | `nvarchar(150)` | NULL | — | `—` | `—` | `(CONVERT([nvarchar](150),concat(ltrim(rtrim([FirstName])),case when nullif(ltrim(rtrim([MiddleName])),N'') IS NULL then N'' else N' '+ltrim(rtrim([MiddleName])) end,N' ',ltrim(rtrim([LastName])))))` |  |

## dbo.BorrowerEmailVerificationTokens

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `TokenId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `BorrowerAccountId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[BorrowerAccounts]([BorrowerAccountId]) |
| `TokenHash` | `char(64)` | NOT NULL | — | `—` | `—` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysutcdatetime())` | `—` |  |
| `ExpiresAt` | `datetime2(7)` | NOT NULL | — | `—` | `—` | `—` |  |
| `UsedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |

## dbo.BorrowerPasswordResetTokens

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `TokenId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `BorrowerAccountId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[BorrowerAccounts]([BorrowerAccountId]) |
| `TokenHash` | `char(64)` | NOT NULL | — | `—` | `—` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysutcdatetime())` | `—` |  |
| `ExpiresAt` | `datetime2(7)` | NOT NULL | — | `—` | `—` | `—` |  |
| `UsedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |

## dbo.BorrowerProfiles

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `BorrowerAccountId` | `int` | NOT NULL | PK, FK | `—` | `—` | `—` | [dbo].[BorrowerAccounts]([BorrowerAccountId]) |
| `Address` | `nvarchar(150)` | NOT NULL | — | `—` | `—` | `—` |  |
| `EmploymentStatus` | `nvarchar(50)` | NOT NULL | — | `—` | `—` | `—` |  |
| `EmployerName` | `nvarchar(150)` | NULL | — | `—` | `—` | `—` |  |
| `Occupation` | `nvarchar(100)` | NULL | — | `—` | `—` | `—` |  |
| `MonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `EmploymentStartDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `UpdatedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |

## dbo.BorrowerRegistrationRequests

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `RequestId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ContactNumber` | `varchar(20)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Email` | `nvarchar(254)` | NOT NULL | — | `—` | `—` | `—` |  |
| `PasswordHash` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Status` | `nvarchar(20)` | NOT NULL | — | `—` | `('Pending')` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `ReviewedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `FirstName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `MiddleName` | `nvarchar(75)` | NULL | — | `—` | `—` | `—` |  |
| `LastName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Fullname` | `nvarchar(150)` | NULL | — | `—` | `—` | `(CONVERT([nvarchar](150),concat(ltrim(rtrim([FirstName])),case when nullif(ltrim(rtrim([MiddleName])),N'') IS NULL then N'' else N' '+ltrim(rtrim([MiddleName])) end,N' ',ltrim(rtrim([LastName])))))` |  |

## dbo.Collaterals

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `CollateralId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `CollateralType` | `nvarchar(100)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Description` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `EstimatedValue` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `OwnerName` | `nvarchar(150)` | NOT NULL | — | `—` | `—` | `—` |  |
| `CollateralStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `('Submitted')` | `—` |  |
| `Remarks` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |

## dbo.CreditScores

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `CreditScoreId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `CustomerId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `CreditScore` | `int` | NULL | — | `—` | `—` | `—` |  |
| `AssessmentDate` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `PaymentHistoryScore` | `int` | NULL | — | `—` | `—` | `—` |  |
| `ExistingDebtScore` | `int` | NULL | — | `—` | `—` | `—` |  |
| `IncomeStabilityScore` | `int` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `CreditUtilizationScore` | `int` | NULL | — | `—` | `—` | `—` |  |
| `CreditHistoryLengthScore` | `int` | NULL | — | `—` | `—` | `—` |  |

## dbo.CustomerCreditHistory

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `CreditHistoryId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `CustomerId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `CreditorName` | `nvarchar(150)` | NOT NULL | — | `—` | `—` | `—` |  |
| `CreditType` | `nvarchar(100)` | NOT NULL | — | `—` | `—` | `—` |  |
| `OriginalAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `OutstandingBalance` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `PaymentStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `StartDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `CreditLimit` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `AccountStatus` | `nvarchar(20)` | NOT NULL | — | `—` | `('Open')` | `—` |  |

## dbo.Customers

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `CustomerId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `Address` | `nvarchar(150)` | NOT NULL | — | `—` | `—` | `—` |  |
| `ContactNumber` | `varchar(20)` | NOT NULL | — | `—` | `—` | `—` |  |
| `EmploymentStatus` | `nvarchar(50)` | NULL | — | `—` | `—` | `—` |  |
| `IsActive` | `bit` | NOT NULL | — | `—` | `((1))` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `IdentificationType` | `nvarchar(50)` | NULL | — | `—` | `—` | `—` |  |
| `IdentificationNumber` | `nvarchar(100)` | NULL | — | `—` | `—` | `—` |  |
| `EmployerName` | `nvarchar(150)` | NULL | — | `—` | `—` | `—` |  |
| `Occupation` | `nvarchar(100)` | NULL | — | `—` | `—` | `—` |  |
| `MonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `CustomerClassification` | `nvarchar(30)` | NOT NULL | — | `—` | `('Regular')` | `—` |  |
| `EmploymentStartDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `FirstName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `MiddleName` | `nvarchar(75)` | NULL | — | `—` | `—` | `—` |  |
| `LastName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Fullname` | `nvarchar(150)` | NULL | — | `—` | `—` | `(CONVERT([nvarchar](150),concat(ltrim(rtrim([FirstName])),case when nullif(ltrim(rtrim([MiddleName])),N'') IS NULL then N'' else N' '+ltrim(rtrim([MiddleName])) end,N' ',ltrim(rtrim([LastName])))))` |  |

## dbo.Guarantors

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `GuarantorId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `CustomerId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `RelationshipToBorrower` | `nvarchar(50)` | NULL | — | `—` | `—` | `—` |  |
| `MonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `EmployerName` | `nvarchar(150)` | NULL | — | `—` | `—` | `—` |  |
| `ContactNumber` | `nvarchar(20)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |

## dbo.LoanApplicationDocuments

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `LoanApplicationDocumentId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `LoanProductDocumentId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanProductDocuments]([LoanProductDocumentId]) |
| `IsSubmitted` | `bit` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `SubmittedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |
| `DocumentNameSnapshot` | `nvarchar(150)` | NULL | — | `—` | `—` | `—` |  |
| `IsRequiredSnapshot` | `bit` | NULL | — | `—` | `—` | `—` |  |
| `ReviewStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `(N'Not Submitted')` | `—` |  |

## dbo.LoanApplicationHistory

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `HistoryId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `PreviousStatus` | `nvarchar(30)` | NULL | — | `—` | `—` | `—` |  |
| `NewStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |
| `ChangedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `ChangedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |

## dbo.LoanApplications

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ApplicationId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `CustomerId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `LoanProductTermId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanProductTerms]([LoanProductTermId]) |
| `RequestedAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `LoanPurpose` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `DesiredReleaseDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `ApplicationStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `('Pending')` | `—` |  |
| `ApplicationDate` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `CoMakerCustomerId` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `CollateralDescription` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |
| `CollateralEstimatedValue` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `CollateralOwner` | `nvarchar(150)` | NULL | — | `—` | `—` | `—` |  |
| `ApprovalRemarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `EvaluatedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `EvaluatedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `ApprovedAmount` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `ApprovedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `ApprovedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `RejectedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `RejectedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `DeclaredMonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `DeclaredMonthlyExpenses` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `BorrowerRevisionMessage` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |

## dbo.LoanApprovalConditions

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ConditionId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `ConditionDescription` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `IsSatisfied` | `bit` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `SatisfiedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |

## dbo.LoanApprovalDecisions

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ApprovalDecisionId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `ApprovalLevel` | `int` | NOT NULL | — | `—` | `—` | `—` |  |
| `ApproverId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `Decision` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `ApprovedAmount` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(1000)` | NULL | — | `—` | `—` | `—` |  |
| `DecidedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `IsOverride` | `bit` | NOT NULL | — | `—` | `((0))` | `—` |  |

## dbo.LoanEvaluations

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `EvaluationId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `CreditScore` | `int` | NULL | — | `—` | `—` | `—` |  |
| `ExistingLoanCount` | `int` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `EvaluationResult` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `EvaluationRemarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `EvaluatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `EvaluatedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `MonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `MonthlyExpenses` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `ExistingMonthlyObligations` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `ProposedMonthlyPayment` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `RemainingMonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `DebtToIncomeRatio` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |

## dbo.LoanProductDocuments

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `LoanProductDocumentId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `LoanProductId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanProducts]([LoanProductId]) |
| `DocumentName` | `nvarchar(150)` | NOT NULL | — | `—` | `—` | `—` |  |
| `IsRequired` | `bit` | NOT NULL | — | `—` | `((1))` | `—` |  |

## dbo.LoanProducts

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `LoanProductId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ProductName` | `nvarchar(100)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestRate` | `decimal(9,4)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestType` | `nvarchar(20)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestMethod` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `ServiceCharge` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `MinimumAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `MaximumAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `GracePeriodDays` | `int` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `PenaltyRate` | `decimal(9,4)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `IsActive` | `bit` | NOT NULL | — | `—` | `((1))` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `RequiresCollateral` | `bit` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `CollateralDescription` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |

## dbo.LoanProductTerms

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `LoanProductTermId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `LoanProductId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanProducts]([LoanProductId]) |
| `TermMonths` | `int` | NOT NULL | — | `—` | `—` | `—` |  |

## dbo.Loans

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `LoanId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `ApplicationId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `CustomerId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Customers]([CustomerId]) |
| `LoanAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestRate` | `decimal(9,4)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestMethod` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `TermMonths` | `int` | NOT NULL | — | `—` | `—` | `—` |  |
| `ReleaseDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `MaturityDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `LoanStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `('Pending')` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `TotalInterest` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `TotalPayable` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `MonthlyAmortization` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `OutstandingBalance` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `DisbursementDate` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `FullyPaidDate` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `DisbursedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `InterestType` | `nvarchar(20)` | NULL | — | `—` | `—` | `—` |  |
| `ServiceCharge` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `GracePeriodDays` | `int` | NULL | — | `—` | `—` | `—` |  |
| `PenaltyRate` | `decimal(9,4)` | NULL | — | `—` | `—` | `—` |  |
| `ReleaseMethod` | `nvarchar(30)` | NULL | — | `—` | `—` | `—` |  |
| `DisbursementReference` | `nvarchar(100)` | NULL | — | `—` | `—` | `—` |  |
| `DisbursementRemarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |

## dbo.OnlineLoanSubmissionHistory

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `HistoryId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `SubmissionId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[OnlineLoanSubmissions]([SubmissionId]) |
| `PreviousStatus` | `nvarchar(30)` | NULL | — | `—` | `—` | `—` |  |
| `NewStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `ChangedByUserId` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `ChangedByBorrowerId` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[BorrowerAccounts]([BorrowerAccountId]) |
| `ChangedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |

## dbo.OnlineLoanSubmissions

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `SubmissionId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `BorrowerAccountId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[BorrowerAccounts]([BorrowerAccountId]) |
| `LoanProductTermId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[LoanProductTerms]([LoanProductTermId]) |
| `RequestedAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `LoanPurpose` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `DesiredReleaseDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `CollateralDescription` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |
| `CollateralEstimatedValue` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `CollateralOwner` | `nvarchar(150)` | NULL | — | `—` | `—` | `—` |  |
| `SubmissionStatus` | `nvarchar(30)` | NOT NULL | — | `—` | `('Submitted')` | `—` |  |
| `SubmittedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `ReviewedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |
| `ReviewedAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `ReviewRemarks` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `ApplicationId` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[LoanApplications]([ApplicationId]) |
| `BorrowerRevisionMessage` | `nvarchar(500)` | NULL | — | `—` | `—` | `—` |  |
| `DeclaredMonthlyIncome` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |
| `DeclaredMonthlyExpenses` | `decimal(18,2)` | NULL | — | `—` | `—` | `—` |  |

## dbo.PaymentAllocations

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `AllocationId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `PaymentId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Payments]([PaymentId]) |
| `ScheduleId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[PaymentSchedules]([ScheduleId]) |
| `ServiceChargePaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `InterestPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `PrincipalPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `AllocationAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |

## dbo.Payments

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `PaymentId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `LoanId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Loans]([LoanId]) |
| `PaymentAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `PaymentDate` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `PaymentMethod` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `ReferenceNumber` | `nvarchar(100)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |
| `PrincipalPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `InterestPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `PenaltyPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `ChargesPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `ProcessedBy` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[Users]([UserId]) |

## dbo.PaymentSchedules

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `ScheduleId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `LoanId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Loans]([LoanId]) |
| `InstallmentNumber` | `int` | NOT NULL | — | `—` | `—` | `—` |  |
| `DueDate` | `date` | NOT NULL | — | `—` | `—` | `—` |  |
| `PrincipalDue` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `InterestDue` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `TotalDue` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `AmountPaid` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `PaymentStatus` | `nvarchar(20)` | NOT NULL | — | `—` | `('Pending')` | `—` |  |
| `PaidDate` | `date` | NULL | — | `—` | `—` | `—` |  |
| `ServiceChargeDue` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |

## dbo.Penalties

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `PenaltyId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `LoanId` | `int` | NOT NULL | FK | `—` | `—` | `—` | [dbo].[Loans]([LoanId]) |
| `ScheduleId` | `int` | NULL | FK | `—` | `—` | `—` | [dbo].[PaymentSchedules]([ScheduleId]) |
| `PenaltyAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `—` | `—` |  |
| `PenaltyDate` | `date` | NOT NULL | — | `—` | `—` | `—` |  |
| `IsPaid` | `bit` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `PaidDate` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `Remarks` | `nvarchar(255)` | NULL | — | `—` | `—` | `—` |  |

## dbo.Users

| Column | SQL type | Nullability | Key | Identity | Default | Computed expression | References |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `UserId` | `int` | NOT NULL | PK | `IDENTITY(1,1)` | `—` | `—` |  |
| `Username` | `nvarchar(50)` | NOT NULL | — | `—` | `—` | `—` |  |
| `PasswordHash` | `nvarchar(255)` | NOT NULL | — | `—` | `—` | `—` |  |
| `Role` | `nvarchar(30)` | NOT NULL | — | `—` | `—` | `—` |  |
| `IsActive` | `bit` | NOT NULL | — | `—` | `((1))` | `—` |  |
| `CreatedAt` | `datetime2(7)` | NOT NULL | — | `—` | `(sysdatetime())` | `—` |  |
| `LastLoginAt` | `datetime2(7)` | NULL | — | `—` | `—` | `—` |  |
| `MaxApprovalAmount` | `decimal(18,2)` | NOT NULL | — | `—` | `((0))` | `—` |  |
| `FirstName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `MiddleName` | `nvarchar(75)` | NULL | — | `—` | `—` | `—` |  |
| `LastName` | `nvarchar(75)` | NOT NULL | — | `—` | `—` | `—` |  |
| `FullName` | `nvarchar(150)` | NULL | — | `—` | `—` | `(CONVERT([nvarchar](150),concat(ltrim(rtrim([FirstName])),case when nullif(ltrim(rtrim([MiddleName])),N'') IS NULL then N'' else N' '+ltrim(rtrim([MiddleName])) end,N' ',ltrim(rtrim([LastName])))))` |  |
