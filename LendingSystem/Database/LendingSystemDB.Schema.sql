-- Reconstructed from the existing LendingSystemDB schema on the local SQL Server instance.
-- Schema only; existing database data is not included.
IF DB_ID(N'LendingSystemDB') IS NULL CREATE DATABASE [LendingSystemDB];
GO
USE [LendingSystemDB];
GO

CREATE TABLE [dbo].[AmortizationEntries] (
    [EntryId] int IDENTITY(1,1) NOT NULL,
    [LoanId] int NOT NULL,
    [InstallmentNumber] int NOT NULL,
    [PaymentDate] date NOT NULL,
    [BeginningBalance] decimal(18,2) NOT NULL,
    [PrincipalAmount] decimal(18,2) NOT NULL,
    [InterestAmount] decimal(18,2) NOT NULL,
    [EndingBalance] decimal(18,2) NOT NULL
);
GO

CREATE TABLE [dbo].[Collaterals] (
    [CollateralId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [CollateralType] nvarchar(100) NOT NULL,
    [Description] nvarchar(255) NOT NULL,
    [EstimatedValue] decimal(18,2) NOT NULL,
    [OwnerName] nvarchar(150) NOT NULL,
    [CollateralStatus] nvarchar(30) CONSTRAINT [DF__Collatera__Colla__46B27FE2] DEFAULT ('Submitted') NOT NULL,
    [Remarks] nvarchar(255) NULL
);
GO

CREATE TABLE [dbo].[CreditScores] (
    [CreditScoreId] int IDENTITY(1,1) NOT NULL,
    [CustomerId] int NOT NULL,
    [CreditScore] int NOT NULL,
    [AssessmentDate] datetime2(7) CONSTRAINT [DF__CreditSco__Asses__5F7E2DAC] DEFAULT (sysdatetime()) NOT NULL,
    [PaymentHistoryScore] int NULL,
    [ExistingDebtScore] int NULL,
    [IncomeStabilityScore] int NULL,
    [Remarks] nvarchar(500) NULL
);
GO

CREATE TABLE [dbo].[CustomerCreditHistory] (
    [CreditHistoryId] int IDENTITY(1,1) NOT NULL,
    [CustomerId] int NOT NULL,
    [CreditorName] nvarchar(150) NOT NULL,
    [CreditType] nvarchar(100) NOT NULL,
    [OriginalAmount] decimal(18,2) NOT NULL,
    [OutstandingBalance] decimal(18,2) CONSTRAINT [DF__CustomerC__Outst__69FBBC1F] DEFAULT ((0)) NOT NULL,
    [PaymentStatus] nvarchar(30) NOT NULL,
    [StartDate] date NULL,
    [Remarks] nvarchar(500) NULL
);
GO

CREATE TABLE [dbo].[Customers] (
    [CustomerId] int IDENTITY(1,1) NOT NULL,
    [Fullname] nvarchar(150) NOT NULL,
    [Address] nvarchar(150) NOT NULL,
    [ContactNumber] varchar(20) NOT NULL,
    [EmploymentStatus] nvarchar(50) NULL,
    [IsActive] bit CONSTRAINT [DF__Customers__IsAct__4AB81AF0] DEFAULT ((1)) NOT NULL,
    [CreatedAt] datetime2(7) CONSTRAINT [DF__Customers__Creat__4BAC3F29] DEFAULT (sysdatetime()) NOT NULL,
    [IdentificationType] nvarchar(50) NULL,
    [IdentificationNumber] nvarchar(100) NULL,
    [EmployerName] nvarchar(150) NULL,
    [Occupation] nvarchar(100) NULL,
    [MonthlyIncome] decimal(18,2) NULL,
    [CustomerClassification] nvarchar(30) CONSTRAINT [DF_Customers_Classification] DEFAULT ('Regular') NOT NULL
);
GO

CREATE TABLE [dbo].[Guarantors] (
    [GuarantorId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [RelationshipToBorrower] nvarchar(50) NULL,
    [MonthlyIncome] decimal(18,2) NULL,
    [EmployerName] nvarchar(150) NULL,
    [ContactNumber] nvarchar(20) NULL,
    [Remarks] nvarchar(255) NULL
);
GO

CREATE TABLE [dbo].[LoanApplicationDocuments] (
    [LoanApplicationDocumentId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [LoanProductDocumentId] int NOT NULL,
    [IsSubmitted] bit CONSTRAINT [DF__LoanAppli__IsSub__70DDC3D8] DEFAULT ((0)) NOT NULL,
    [SubmittedAt] datetime2(7) NULL,
    [Remarks] nvarchar(255) NULL
);
GO

CREATE TABLE [dbo].[LoanApplicationHistory] (
    [HistoryId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [PreviousStatus] nvarchar(30) NULL,
    [NewStatus] nvarchar(30) NOT NULL,
    [Remarks] nvarchar(255) NULL,
    [ChangedAt] datetime2(7) CONSTRAINT [DF__LoanAppli__Chang__76969D2E] DEFAULT (sysdatetime()) NOT NULL,
    [ChangedBy] int NULL
);
GO

CREATE TABLE [dbo].[LoanApplications] (
    [ApplicationId] int IDENTITY(1,1) NOT NULL,
    [CustomerId] int NOT NULL,
    [LoanProductTermId] int NOT NULL,
    [RequestedAmount] decimal(18,2) NOT NULL,
    [LoanPurpose] nvarchar(255) NOT NULL,
    [DesiredReleaseDate] date NULL,
    [ApplicationStatus] nvarchar(30) CONSTRAINT [DF__LoanAppli__Appli__6754599E] DEFAULT ('Pending') NOT NULL,
    [ApplicationDate] datetime2(7) CONSTRAINT [DF__LoanAppli__Appli__68487DD7] DEFAULT (sysdatetime()) NOT NULL,
    [CoMakerCustomerId] int NULL,
    [CollateralDescription] nvarchar(255) NULL,
    [CollateralEstimatedValue] decimal(18,2) NULL,
    [CollateralOwner] nvarchar(150) NULL,
    [ApprovalRemarks] nvarchar(500) NULL,
    [EvaluatedBy] int NULL,
    [EvaluatedAt] datetime2(7) NULL,
    [ApprovedAmount] decimal(18,2) NULL,
    [ApprovedAt] datetime2(7) NULL,
    [ApprovedBy] int NULL,
    [RejectedAt] datetime2(7) NULL,
    [RejectedBy] int NULL
);
GO

CREATE TABLE [dbo].[LoanApprovalConditions] (
    [ConditionId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [ConditionDescription] nvarchar(255) NOT NULL,
    [IsSatisfied] bit CONSTRAINT [DF__LoanAppro__IsSat__7C4F7684] DEFAULT ((0)) NOT NULL,
    [SatisfiedAt] datetime2(7) NULL
);
GO

CREATE TABLE [dbo].[LoanEvaluations] (
    [EvaluationId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [CreditScore] int NULL,
    [ExistingLoanCount] int CONSTRAINT [DF__LoanEvalu__Exist__00200768] DEFAULT ((0)) NOT NULL,
    [EvaluationResult] nvarchar(30) NOT NULL,
    [EvaluationRemarks] nvarchar(500) NULL,
    [EvaluatedAt] datetime2(7) CONSTRAINT [DF__LoanEvalu__Evalu__01142BA1] DEFAULT (sysdatetime()) NOT NULL,
    [EvaluatedBy] int NULL
);
GO

CREATE TABLE [dbo].[LoanProductDocuments] (
    [LoanProductDocumentId] int IDENTITY(1,1) NOT NULL,
    [LoanProductId] int NOT NULL,
    [DocumentName] nvarchar(150) NOT NULL,
    [IsRequired] bit CONSTRAINT [DF__LoanProdu__IsReq__628FA481] DEFAULT ((1)) NOT NULL
);
GO

CREATE TABLE [dbo].[LoanProducts] (
    [LoanProductId] int IDENTITY(1,1) NOT NULL,
    [ProductName] nvarchar(100) NOT NULL,
    [InterestRate] decimal(9,4) NOT NULL,
    [InterestType] nvarchar(20) NOT NULL,
    [InterestMethod] nvarchar(30) NOT NULL,
    [ServiceCharge] decimal(18,2) CONSTRAINT [DF__LoanProdu__Servi__4F7CD00D] DEFAULT ((0)) NOT NULL,
    [MinimumAmount] decimal(18,2) NOT NULL,
    [MaximumAmount] decimal(18,2) NOT NULL,
    [GracePeriodDays] int CONSTRAINT [DF__LoanProdu__Grace__5070F446] DEFAULT ((0)) NOT NULL,
    [PenaltyRate] decimal(9,4) CONSTRAINT [DF__LoanProdu__Penal__5165187F] DEFAULT ((0)) NOT NULL,
    [IsActive] bit CONSTRAINT [DF__LoanProdu__IsAct__52593CB8] DEFAULT ((1)) NOT NULL,
    [CreatedAt] datetime2(7) CONSTRAINT [DF__LoanProdu__Creat__534D60F1] DEFAULT (sysdatetime()) NOT NULL,
    [RequiresCollateral] bit CONSTRAINT [DF__LoanProdu__Requi__6477ECF3] DEFAULT ((0)) NOT NULL,
    [CollateralDescription] nvarchar(255) NULL
);
GO

CREATE TABLE [dbo].[LoanProductTerms] (
    [LoanProductTermId] int IDENTITY(1,1) NOT NULL,
    [LoanProductId] int NOT NULL,
    [TermMonths] int NOT NULL
);
GO

CREATE TABLE [dbo].[Loans] (
    [LoanId] int IDENTITY(1,1) NOT NULL,
    [ApplicationId] int NOT NULL,
    [CustomerId] int NOT NULL,
    [LoanAmount] decimal(18,2) NOT NULL,
    [InterestRate] decimal(9,4) NOT NULL,
    [InterestMethod] nvarchar(30) NOT NULL,
    [TermMonths] int NOT NULL,
    [ReleaseDate] date NULL,
    [MaturityDate] date NULL,
    [LoanStatus] nvarchar(30) CONSTRAINT [DF__Loans__LoanStatu__08B54D69] DEFAULT ('Pending') NOT NULL,
    [CreatedAt] datetime2(7) CONSTRAINT [DF__Loans__CreatedAt__09A971A2] DEFAULT (sysdatetime()) NOT NULL,
    [TotalInterest] decimal(18,2) CONSTRAINT [DF__Loans__TotalInte__114A936A] DEFAULT ((0)) NOT NULL,
    [TotalPayable] decimal(18,2) CONSTRAINT [DF__Loans__TotalPaya__123EB7A3] DEFAULT ((0)) NOT NULL,
    [MonthlyAmortization] decimal(18,2) CONSTRAINT [DF__Loans__MonthlyAm__1332DBDC] DEFAULT ((0)) NOT NULL,
    [OutstandingBalance] decimal(18,2) CONSTRAINT [DF__Loans__Outstandi__14270015] DEFAULT ((0)) NOT NULL,
    [DisbursementDate] datetime2(7) NULL,
    [FullyPaidDate] datetime2(7) NULL,
    [Remarks] nvarchar(500) NULL,
    [DisbursedBy] int NULL
);
GO

CREATE TABLE [dbo].[Payments] (
    [PaymentId] int IDENTITY(1,1) NOT NULL,
    [LoanId] int NOT NULL,
    [PaymentAmount] decimal(18,2) NOT NULL,
    [PaymentDate] datetime2(7) CONSTRAINT [DF__Payments__Paymen__1AD3FDA4] DEFAULT (sysdatetime()) NOT NULL,
    [PaymentMethod] nvarchar(30) NOT NULL,
    [ReferenceNumber] nvarchar(100) NULL,
    [Remarks] nvarchar(255) NULL,
    [PrincipalPaid] decimal(18,2) CONSTRAINT [DF__Payments__Princi__1EA48E88] DEFAULT ((0)) NOT NULL,
    [InterestPaid] decimal(18,2) CONSTRAINT [DF__Payments__Intere__1F98B2C1] DEFAULT ((0)) NOT NULL,
    [PenaltyPaid] decimal(18,2) CONSTRAINT [DF__Payments__Penalt__208CD6FA] DEFAULT ((0)) NOT NULL,
    [ChargesPaid] decimal(18,2) CONSTRAINT [DF__Payments__Charge__2180FB33] DEFAULT ((0)) NOT NULL,
    [ProcessedBy] int NULL
);
GO

CREATE TABLE [dbo].[PaymentSchedules] (
    [ScheduleId] int IDENTITY(1,1) NOT NULL,
    [LoanId] int NOT NULL,
    [InstallmentNumber] int NOT NULL,
    [DueDate] date NOT NULL,
    [PrincipalDue] decimal(18,2) NOT NULL,
    [InterestDue] decimal(18,2) NOT NULL,
    [TotalDue] decimal(18,2) NOT NULL,
    [AmountPaid] decimal(18,2) CONSTRAINT [DF__PaymentSc__Amoun__2A164134] DEFAULT ((0)) NOT NULL,
    [PaymentStatus] nvarchar(20) CONSTRAINT [DF__PaymentSc__Payme__2B0A656D] DEFAULT ('Pending') NOT NULL
);
GO

CREATE TABLE [dbo].[Penalties] (
    [PenaltyId] int IDENTITY(1,1) NOT NULL,
    [LoanId] int NOT NULL,
    [ScheduleId] int NULL,
    [PenaltyAmount] decimal(18,2) NOT NULL,
    [PenaltyDate] date NOT NULL,
    [IsPaid] bit CONSTRAINT [DF__Penalties__IsPai__40058253] DEFAULT ((0)) NOT NULL,
    [PaidDate] datetime2(7) NULL,
    [Remarks] nvarchar(255) NULL
);
GO

CREATE TABLE [dbo].[Users] (
    [UserId] int IDENTITY(1,1) NOT NULL,
    [FullName] nvarchar(150) NOT NULL,
    [Username] nvarchar(50) NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [Role] nvarchar(30) NOT NULL,
    [IsActive] bit CONSTRAINT [DF__Users__IsActive__4E53A1AA] DEFAULT ((1)) NOT NULL,
    [CreatedAt] datetime2(7) CONSTRAINT [DF__Users__CreatedAt__4F47C5E3] DEFAULT (sysdatetime()) NOT NULL,
    [LastLoginAt] datetime2(7) NULL
);
GO

ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [PK__Amortiza__F57BD2F7F1D9D15A] PRIMARY KEY CLUSTERED ([EntryId]);
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [UQ_AmortizationEntries_Installment] UNIQUE NONCLUSTERED ([LoanId], [InstallmentNumber]);
GO
ALTER TABLE [dbo].[Collaterals] ADD CONSTRAINT [PK__Collater__BB1A1FDCDB7051E9] PRIMARY KEY CLUSTERED ([CollateralId]);
GO
ALTER TABLE [dbo].[CreditScores] ADD CONSTRAINT [PK__CreditSc__145DEC856B108FF4] PRIMARY KEY CLUSTERED ([CreditScoreId]);
GO
ALTER TABLE [dbo].[CustomerCreditHistory] ADD CONSTRAINT [PK__Customer__BC7D9D18A0FD9F98] PRIMARY KEY CLUSTERED ([CreditHistoryId]);
GO
ALTER TABLE [dbo].[Customers] ADD CONSTRAINT [PK__Customer__A4AE64D870B0928B] PRIMARY KEY CLUSTERED ([CustomerId]);
GO
ALTER TABLE [dbo].[Guarantors] ADD CONSTRAINT [PK__Guaranto__92D362E8F67B62B5] PRIMARY KEY CLUSTERED ([GuarantorId]);
GO
ALTER TABLE [dbo].[Guarantors] ADD CONSTRAINT [UQ_Guarantors_Application_Customer] UNIQUE NONCLUSTERED ([ApplicationId], [CustomerId]);
GO
ALTER TABLE [dbo].[LoanApplicationDocuments] ADD CONSTRAINT [PK__LoanAppl__62944F3E92D45ED1] PRIMARY KEY CLUSTERED ([LoanApplicationDocumentId]);
GO
ALTER TABLE [dbo].[LoanApplicationDocuments] ADD CONSTRAINT [UQ_LoanApplicationDocuments] UNIQUE NONCLUSTERED ([ApplicationId], [LoanProductDocumentId]);
GO
ALTER TABLE [dbo].[LoanApplicationHistory] ADD CONSTRAINT [PK__LoanAppl__4D7B4ABD402AF49D] PRIMARY KEY CLUSTERED ([HistoryId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [PK__LoanAppl__C93A4C9930B31A84] PRIMARY KEY CLUSTERED ([ApplicationId]);
GO
ALTER TABLE [dbo].[LoanApprovalConditions] ADD CONSTRAINT [PK__LoanAppr__37F5C0CFA6F3A7D2] PRIMARY KEY CLUSTERED ([ConditionId]);
GO
ALTER TABLE [dbo].[LoanEvaluations] ADD CONSTRAINT [PK__LoanEval__36AE68F397BEA1CA] PRIMARY KEY CLUSTERED ([EvaluationId]);
GO
ALTER TABLE [dbo].[LoanProductDocuments] ADD CONSTRAINT [PK__LoanProd__D85B694F6A89D30A] PRIMARY KEY CLUSTERED ([LoanProductDocumentId]);
GO
ALTER TABLE [dbo].[LoanProductDocuments] ADD CONSTRAINT [UQ_LoanProductDocuments] UNIQUE NONCLUSTERED ([LoanProductId], [DocumentName]);
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [PK__LoanProd__0D22CCC2812132D7] PRIMARY KEY CLUSTERED ([LoanProductId]);
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [UQ__LoanProd__DD5A978AC14D7253] UNIQUE NONCLUSTERED ([ProductName]);
GO
ALTER TABLE [dbo].[LoanProductTerms] ADD CONSTRAINT [PK__LoanProd__7BB292D17D902A4A] PRIMARY KEY CLUSTERED ([LoanProductTermId]);
GO
ALTER TABLE [dbo].[LoanProductTerms] ADD CONSTRAINT [UQ_LoanProductTerms] UNIQUE NONCLUSTERED ([LoanProductId], [TermMonths]);
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [PK__Loans__4F5AD457CE9E4C16] PRIMARY KEY CLUSTERED ([LoanId]);
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [UQ_Loans_ApplicationId] UNIQUE NONCLUSTERED ([ApplicationId]);
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [PK__Payments__9B556A38D12808A8] PRIMARY KEY CLUSTERED ([PaymentId]);
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [PK__PaymentS__9C8A5B49A255F9E1] PRIMARY KEY CLUSTERED ([ScheduleId]);
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [UQ_PaymentSchedules_Installment] UNIQUE NONCLUSTERED ([LoanId], [InstallmentNumber]);
GO
ALTER TABLE [dbo].[Penalties] ADD CONSTRAINT [PK__Penaltie__567E06C7E348420B] PRIMARY KEY CLUSTERED ([PenaltyId]);
GO
ALTER TABLE [dbo].[Users] ADD CONSTRAINT [PK__Users__1788CC4CA9DD37A8] PRIMARY KEY CLUSTERED ([UserId]);
GO
ALTER TABLE [dbo].[Users] ADD CONSTRAINT [UQ__Users__536C85E4A786D34F] UNIQUE NONCLUSTERED ([Username]);
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [CK_AmortizationEntries_BalanceCalculation] CHECK ([EndingBalance]=([BeginningBalance]-[PrincipalAmount]));
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [CK_AmortizationEntries_BeginningBalance] CHECK ([BeginningBalance]>=(0));
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [CK_AmortizationEntries_EndingBalance] CHECK ([EndingBalance]>=(0));
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [CK_AmortizationEntries_InstallmentNumber] CHECK ([InstallmentNumber]>(0));
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [CK_AmortizationEntries_Interest] CHECK ([InterestAmount]>=(0));
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [CK_AmortizationEntries_Principal] CHECK ([PrincipalAmount]>=(0));
GO
ALTER TABLE [dbo].[Collaterals] ADD CONSTRAINT [CK_Collaterals_EstimatedValue] CHECK ([EstimatedValue]>=(0));
GO
ALTER TABLE [dbo].[Collaterals] ADD CONSTRAINT [CK_Collaterals_ReleasedStatus] CHECK ([CollateralStatus]<>'Released' OR [CollateralStatus]='Accepted');
GO
ALTER TABLE [dbo].[Collaterals] ADD CONSTRAINT [CK_Collaterals_Status] CHECK ([CollateralStatus]='Released' OR [CollateralStatus]='Rejected' OR [CollateralStatus]='Accepted' OR [CollateralStatus]='Under Review' OR [CollateralStatus]='Submitted');
GO
ALTER TABLE [dbo].[CreditScores] ADD CONSTRAINT [CK_CreditScores_CreditScore] CHECK ([CreditScore]>=(0) AND [CreditScore]<=(100));
GO
ALTER TABLE [dbo].[CreditScores] ADD CONSTRAINT [CK_CreditScores_ExistingDebt] CHECK ([ExistingDebtScore] IS NULL OR [ExistingDebtScore]>=(0) AND [ExistingDebtScore]<=(100));
GO
ALTER TABLE [dbo].[CreditScores] ADD CONSTRAINT [CK_CreditScores_IncomeStability] CHECK ([IncomeStabilityScore] IS NULL OR [IncomeStabilityScore]>=(0) AND [IncomeStabilityScore]<=(100));
GO
ALTER TABLE [dbo].[CreditScores] ADD CONSTRAINT [CK_CreditScores_PaymentHistory] CHECK ([PaymentHistoryScore] IS NULL OR [PaymentHistoryScore]>=(0) AND [PaymentHistoryScore]<=(100));
GO
ALTER TABLE [dbo].[CustomerCreditHistory] ADD CONSTRAINT [CK_CustomerCreditHistory_OriginalAmount] CHECK ([OriginalAmount]>=(0));
GO
ALTER TABLE [dbo].[CustomerCreditHistory] ADD CONSTRAINT [CK_CustomerCreditHistory_OutstandingBalance] CHECK ([OutstandingBalance]>=(0));
GO
ALTER TABLE [dbo].[CustomerCreditHistory] ADD CONSTRAINT [CK_CustomerCreditHistory_PaymentStatus] CHECK ([PaymentStatus]='Paid' OR [PaymentStatus]='Defaulted' OR [PaymentStatus]='Late' OR [PaymentStatus]='Current');
GO
ALTER TABLE [dbo].[Customers] ADD CONSTRAINT [CK_Customers_Classification] CHECK ([CustomerClassification]='Blacklisted' OR [CustomerClassification]='VIP' OR [CustomerClassification]='Regular');
GO
ALTER TABLE [dbo].[Customers] ADD CONSTRAINT [CK_Customers_MonthlyIncome] CHECK ([MonthlyIncome] IS NULL OR [MonthlyIncome]>=(0));
GO
ALTER TABLE [dbo].[Guarantors] ADD CONSTRAINT [CK_Guarantors_MonthlyIncome] CHECK ([MonthlyIncome] IS NULL OR [MonthlyIncome]>=(0));
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [CK_LoanApplications_ApprovedAmount] CHECK ([ApprovedAmount] IS NULL OR [ApprovedAmount]>=(0));
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [CK_LoanApplications_CollateralValue] CHECK ([CollateralEstimatedValue] IS NULL OR [CollateralEstimatedValue]>=(0));
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [CK_LoanApplications_RequestedAmount] CHECK ([RequestedAmount]>(0));
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [CK_LoanApplications_Status] CHECK ([ApplicationStatus]='Released' OR [ApplicationStatus]='Cancelled' OR [ApplicationStatus]='Rejected' OR [ApplicationStatus]='Approved' OR [ApplicationStatus]='Under Review' OR [ApplicationStatus]='Pending');
GO
ALTER TABLE [dbo].[LoanEvaluations] ADD CONSTRAINT [CK_LoanEvaluations_CreditScore] CHECK ([CreditScore] IS NULL OR [CreditScore]>=(0) AND [CreditScore]<=(100));
GO
ALTER TABLE [dbo].[LoanEvaluations] ADD CONSTRAINT [CK_LoanEvaluations_ExistingLoanCount] CHECK ([ExistingLoanCount]>=(0));
GO
ALTER TABLE [dbo].[LoanEvaluations] ADD CONSTRAINT [CK_LoanEvaluations_Result] CHECK ([EvaluationResult]='Needs Review' OR [EvaluationResult]='Not Recommended' OR [EvaluationResult]='Recommended');
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_Amount] CHECK ([MinimumAmount]>(0) AND [MaximumAmount]>=[MinimumAmount]);
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_GracePeriod] CHECK ([GracePeriodDays]>=(0));
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_InterestMethod] CHECK ([InterestMethod]='Compound Interest' OR [InterestMethod]='Add-On Rate' OR [InterestMethod]='Flat Rate' OR [InterestMethod]='Diminishing Balance');
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_InterestRate] CHECK ([InterestRate]>=(0));
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_InterestType] CHECK ([InterestType]='Variable' OR [InterestType]='Fixed');
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_PenaltyRate] CHECK ([PenaltyRate]>=(0));
GO
ALTER TABLE [dbo].[LoanProducts] ADD CONSTRAINT [CK_LoanProducts_ServiceCharge] CHECK ([ServiceCharge]>=(0));
GO
ALTER TABLE [dbo].[LoanProductTerms] ADD CONSTRAINT [CK_LoanProductTerms_TermMonths] CHECK ([TermMonths]>(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_InterestMethod] CHECK ([InterestMethod]='Compound Interest' OR [InterestMethod]='Add-On Rate' OR [InterestMethod]='Flat Rate' OR [InterestMethod]='Diminishing Balance');
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_InterestRate] CHECK ([InterestRate]>=(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_LoanAmount] CHECK ([LoanAmount]>(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_MonthlyAmortization] CHECK ([MonthlyAmortization]>=(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_OutstandingBalance] CHECK ([OutstandingBalance]>=(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_Status] CHECK ([LoanStatus]='Cancelled' OR [LoanStatus]='Defaulted' OR [LoanStatus]='Overdue' OR [LoanStatus]='Fully Paid' OR [LoanStatus]='Active' OR [LoanStatus]='Pending');
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_TermMonths] CHECK ([TermMonths]>(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_TotalInterest] CHECK ([TotalInterest]>=(0));
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [CK_Loans_TotalPayable] CHECK ([TotalPayable]>=(0));
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_Amount] CHECK ([PaymentAmount]>(0));
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_ChargesPaid] CHECK ([ChargesPaid]>=(0));
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_InterestPaid] CHECK ([InterestPaid]>=(0));
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_Method] CHECK ([PaymentMethod]='Other' OR [PaymentMethod]='GCash' OR [PaymentMethod]='Bank Transfer' OR [PaymentMethod]='Cash');
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_PenaltyPaid] CHECK ([PenaltyPaid]>=(0));
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_PrincipalPaid] CHECK ([PrincipalPaid]>=(0));
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [CK_Payments_TotalAllocation] CHECK (((([PrincipalPaid]+[InterestPaid])+[PenaltyPaid])+[ChargesPaid])<=[PaymentAmount]);
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_AmountPaid] CHECK ([AmountPaid]>=(0));
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_AmountPaidLimit] CHECK ([AmountPaid]<=[TotalDue]);
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_InstallmentNumber] CHECK ([InstallmentNumber]>(0));
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_InterestDue] CHECK ([InterestDue]>=(0));
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_PrincipalDue] CHECK ([PrincipalDue]>=(0));
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_Status] CHECK ([PaymentStatus]='Overdue' OR [PaymentStatus]='Paid' OR [PaymentStatus]='Partially Paid' OR [PaymentStatus]='Pending');
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_TotalCalculation] CHECK ([TotalDue]=([PrincipalDue]+[InterestDue]));
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [CK_PaymentSchedules_TotalDue] CHECK ([TotalDue]>=(0));
GO
ALTER TABLE [dbo].[Penalties] ADD CONSTRAINT [CK_Penalties_Amount] CHECK ([PenaltyAmount]>(0));
GO
ALTER TABLE [dbo].[Penalties] ADD CONSTRAINT [CK_Penalties_PaidDate] CHECK ([IsPaid]=(0) OR [PaidDate] IS NOT NULL);
GO
ALTER TABLE [dbo].[Users] ADD CONSTRAINT [CK_Users_Role] CHECK ([Role]='Borrower' OR [Role]='Cashier/Teller' OR [Role]='Loan Officer' OR [Role]='Admin');
GO
ALTER TABLE [dbo].[AmortizationEntries] ADD CONSTRAINT [FK_AmortizationEntries_Loans] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]);
GO
ALTER TABLE [dbo].[Collaterals] ADD CONSTRAINT [FK_Collaterals_LoanApplications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[CreditScores] ADD CONSTRAINT [FK_CreditScores_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
GO
ALTER TABLE [dbo].[CustomerCreditHistory] ADD CONSTRAINT [FK_CustomerCreditHistory_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
GO
ALTER TABLE [dbo].[Guarantors] ADD CONSTRAINT [FK_Guarantors_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
GO
ALTER TABLE [dbo].[Guarantors] ADD CONSTRAINT [FK_Guarantors_LoanApplications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[LoanApplicationDocuments] ADD CONSTRAINT [FK_LoanApplicationDocuments_Applications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[LoanApplicationDocuments] ADD CONSTRAINT [FK_LoanApplicationDocuments_ProductDocuments] FOREIGN KEY ([LoanProductDocumentId]) REFERENCES [dbo].[LoanProductDocuments] ([LoanProductDocumentId]);
GO
ALTER TABLE [dbo].[LoanApplicationHistory] ADD CONSTRAINT [FK_LoanApplicationHistory_Applications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[LoanApplicationHistory] ADD CONSTRAINT [FK_LoanApplicationHistory_Users] FOREIGN KEY ([ChangedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [FK_LoanApplications_ApprovedBy] FOREIGN KEY ([ApprovedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [FK_LoanApplications_CoMaker] FOREIGN KEY ([CoMakerCustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [FK_LoanApplications_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [FK_LoanApplications_EvaluatedBy] FOREIGN KEY ([EvaluatedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [FK_LoanApplications_LoanProductTerms] FOREIGN KEY ([LoanProductTermId]) REFERENCES [dbo].[LoanProductTerms] ([LoanProductTermId]);
GO
ALTER TABLE [dbo].[LoanApplications] ADD CONSTRAINT [FK_LoanApplications_RejectedBy] FOREIGN KEY ([RejectedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[LoanApprovalConditions] ADD CONSTRAINT [FK_LoanApprovalConditions_Applications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[LoanEvaluations] ADD CONSTRAINT [FK_LoanEvaluations_Applications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[LoanEvaluations] ADD CONSTRAINT [FK_LoanEvaluations_Users] FOREIGN KEY ([EvaluatedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[LoanProductDocuments] ADD CONSTRAINT [FK_LoanProductDocuments_LoanProducts] FOREIGN KEY ([LoanProductId]) REFERENCES [dbo].[LoanProducts] ([LoanProductId]);
GO
ALTER TABLE [dbo].[LoanProductTerms] ADD CONSTRAINT [FK_LoanProductTerms_LoanProducts] FOREIGN KEY ([LoanProductId]) REFERENCES [dbo].[LoanProducts] ([LoanProductId]);
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [FK_Loans_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([CustomerId]);
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [FK_Loans_DisbursedBy] FOREIGN KEY ([DisbursedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[Loans] ADD CONSTRAINT [FK_Loans_LoanApplications] FOREIGN KEY ([ApplicationId]) REFERENCES [dbo].[LoanApplications] ([ApplicationId]);
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [FK_Payments_Loans] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]);
GO
ALTER TABLE [dbo].[Payments] ADD CONSTRAINT [FK_Payments_Users] FOREIGN KEY ([ProcessedBy]) REFERENCES [dbo].[Users] ([UserId]);
GO
ALTER TABLE [dbo].[PaymentSchedules] ADD CONSTRAINT [FK_PaymentSchedules_Loans] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]);
GO
ALTER TABLE [dbo].[Penalties] ADD CONSTRAINT [FK_Penalties_Loans] FOREIGN KEY ([LoanId]) REFERENCES [dbo].[Loans] ([LoanId]);
GO
ALTER TABLE [dbo].[Penalties] ADD CONSTRAINT [FK_Penalties_PaymentSchedules] FOREIGN KEY ([ScheduleId]) REFERENCES [dbo].[PaymentSchedules] ([ScheduleId]);
GO
CREATE NONCLUSTERED INDEX [IX_AmortizationEntries_LoanId] ON [dbo].[AmortizationEntries] ([LoanId]);
GO
CREATE NONCLUSTERED INDEX [IX_AmortizationEntries_PaymentDate] ON [dbo].[AmortizationEntries] ([PaymentDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Collaterals_ApplicationId] ON [dbo].[Collaterals] ([ApplicationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Collaterals_CollateralStatus] ON [dbo].[Collaterals] ([CollateralStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_Collaterals_OwnerName] ON [dbo].[Collaterals] ([OwnerName]);
GO
CREATE NONCLUSTERED INDEX [IX_CreditScores_CustomerId] ON [dbo].[CreditScores] ([CustomerId]);
GO
CREATE NONCLUSTERED INDEX [IX_CustomerCreditHistory_CustomerId] ON [dbo].[CustomerCreditHistory] ([CustomerId]);
GO
CREATE NONCLUSTERED INDEX [IX_Customers_Classification] ON [dbo].[Customers] ([CustomerClassification]);
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Customers_ContactNumber_Active] ON [dbo].[Customers] ([ContactNumber]) WHERE ([IsActive]=(1));
GO
CREATE NONCLUSTERED INDEX [IX_Guarantors_ApplicationId] ON [dbo].[Guarantors] ([ApplicationId]);
GO
CREATE NONCLUSTERED INDEX [IX_LoanApplications_ApplicationDate] ON [dbo].[LoanApplications] ([ApplicationDate]);
GO
CREATE NONCLUSTERED INDEX [IX_LoanApplications_ApplicationStatus] ON [dbo].[LoanApplications] ([ApplicationStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_LoanApplications_CustomerId] ON [dbo].[LoanApplications] ([CustomerId]);
GO
CREATE NONCLUSTERED INDEX [IX_LoanApprovalConditions_ApplicationId] ON [dbo].[LoanApprovalConditions] ([ApplicationId]);
GO
CREATE NONCLUSTERED INDEX [IX_LoanEvaluations_ApplicationId] ON [dbo].[LoanEvaluations] ([ApplicationId]);
GO
CREATE NONCLUSTERED INDEX [IX_Loans_CustomerId] ON [dbo].[Loans] ([CustomerId]);
GO
CREATE NONCLUSTERED INDEX [IX_Loans_LoanStatus] ON [dbo].[Loans] ([LoanStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_Loans_MaturityDate] ON [dbo].[Loans] ([MaturityDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Payments_LoanId] ON [dbo].[Payments] ([LoanId]);
GO
CREATE NONCLUSTERED INDEX [IX_Payments_PaymentDate] ON [dbo].[Payments] ([PaymentDate]);
GO
CREATE NONCLUSTERED INDEX [IX_PaymentSchedules_DueDate] ON [dbo].[PaymentSchedules] ([DueDate]);
GO
CREATE NONCLUSTERED INDEX [IX_PaymentSchedules_LoanId] ON [dbo].[PaymentSchedules] ([LoanId]);
GO
CREATE NONCLUSTERED INDEX [IX_PaymentSchedules_PaymentStatus] ON [dbo].[PaymentSchedules] ([PaymentStatus]);
GO
CREATE NONCLUSTERED INDEX [IX_Penalties_IsPaid] ON [dbo].[Penalties] ([IsPaid]);
GO
CREATE NONCLUSTERED INDEX [IX_Penalties_LoanId] ON [dbo].[Penalties] ([LoanId]);
GO
CREATE NONCLUSTERED INDEX [IX_Penalties_PenaltyDate] ON [dbo].[Penalties] ([PenaltyDate]);
GO
CREATE NONCLUSTERED INDEX [IX_Users_Role] ON [dbo].[Users] ([Role]);
GO
