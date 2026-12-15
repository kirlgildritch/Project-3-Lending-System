# Entity Relationship Diagram (ERD)

The ERD presents the principal data entities used to support lending-office operations. It covers staff and customers, loan products and applications, evaluations and approvals, released loans, repayment schedules, payments, penalties, reporting, audit records, and borrower portal account data. The diagram is a logical model intended to explain the data relationships in the system.

```mermaid
erDiagram
  USERS {
    int UserId PK
    nvarchar FirstName
    nvarchar MiddleName
    nvarchar LastName
    nvarchar Username
    nvarchar PasswordHash
    nvarchar Role
    bit IsActive
    decimal MaxApprovalAmount
  }
  CUSTOMERS {
    int CustomerId PK
    nvarchar FirstName
    nvarchar MiddleName
    nvarchar LastName
    nvarchar Address
    nvarchar ContactNumber
    nvarchar EmploymentStatus
    date EmploymentStartDate
    bit IsActive
    nvarchar IdentificationType
    nvarchar IdentificationNumber
    nvarchar EmployerName
    nvarchar Occupation
    decimal MonthlyIncome
    nvarchar CustomerClassification
  }
  CUSTOMER_CREDIT_HISTORY {
    int CreditHistoryId PK
    int CustomerId FK
    nvarchar CreditorName
    nvarchar CreditType
    decimal OriginalAmount
    decimal OutstandingBalance
    nvarchar PaymentStatus
    date StartDate
    decimal CreditLimit
    nvarchar AccountStatus
  }
  CREDIT_SCORES {
    int CreditScoreId PK
    int CustomerId FK
    int CreditScoreValue
    int PaymentHistoryScore
    int CreditUtilizationScore
    int CreditHistoryLengthScore
    int IncomeStabilityScore
    datetime AssessmentDate
  }
  LOAN_PRODUCTS {
    int LoanProductId PK
    nvarchar ProductName
    decimal InterestRate
    nvarchar InterestType
    nvarchar InterestMethod
    decimal ServiceCharge
    decimal MinimumAmount
    decimal MaximumAmount
    int GracePeriodDays
    decimal PenaltyRate
    bit RequiresCollateral
    bit IsActive
  }
  LOAN_PRODUCT_TERMS {
    int LoanProductTermId PK
    int LoanProductId FK
    int TermMonths
  }
  LOAN_PRODUCT_DOCUMENTS {
    int LoanProductDocumentId PK
    int LoanProductId FK
    nvarchar DocumentName
    bit IsRequired
  }
  LOAN_APPLICATIONS {
    int ApplicationId PK
    int CustomerId FK
    int LoanProductTermId FK
    int CoMakerCustomerId FK
    decimal RequestedAmount
    nvarchar LoanPurpose
    date DesiredReleaseDate
    nvarchar ApplicationStatus
    decimal DeclaredMonthlyIncome
    decimal DeclaredMonthlyExpenses
    nvarchar BorrowerRevisionMessage
    nvarchar CollateralDescription
    decimal CollateralEstimatedValue
    nvarchar CollateralOwner
    decimal ApprovedAmount
    int EvaluatedBy FK
    int ApprovedBy FK
    int RejectedBy FK
  }
  LOAN_APPLICATION_DOCUMENTS {
    int LoanApplicationDocumentId PK
    int ApplicationId FK
    int LoanProductDocumentId FK
    bit IsSubmitted
    datetime SubmittedAt
    nvarchar DocumentNameSnapshot
    bit IsRequiredSnapshot
    nvarchar ReviewStatus
    nvarchar Remarks
  }
  LOAN_APPLICATION_HISTORY {
    int HistoryId PK
    int ApplicationId FK
    int ChangedBy FK
    nvarchar PreviousStatus
    nvarchar NewStatus
    nvarchar Remarks
    datetime ChangedAt
  }
  LOAN_EVALUATIONS {
    int EvaluationId PK
    int ApplicationId FK
    int EvaluatedBy FK
    int CreditScore
    int ExistingLoanCount
    decimal MonthlyIncome
    decimal MonthlyExpenses
    decimal ExistingMonthlyObligations
    decimal ProposedMonthlyPayment
    decimal RemainingMonthlyIncome
    decimal DebtToIncomeRatio
    nvarchar EvaluationResult
    nvarchar EvaluationRemarks
    datetime EvaluatedAt
  }
  LOAN_APPROVAL_DECISIONS {
    int ApprovalDecisionId PK
    int ApplicationId FK
    int ApproverId FK
    int ApprovalLevel
    nvarchar Decision
    decimal ApprovedAmount
    bit IsOverride
    nvarchar Remarks
    datetime DecidedAt
  }
  LOAN_APPROVAL_CONDITIONS {
    int ConditionId PK
    int ApplicationId FK
    nvarchar ConditionDescription
    bit IsSatisfied
    datetime SatisfiedAt
  }
  LOANS {
    int LoanId PK
    int ApplicationId FK
    int CustomerId FK
    int DisbursedBy FK
    decimal LoanAmount
    decimal InterestRate
    nvarchar InterestType
    nvarchar InterestMethod
    decimal ServiceCharge
    int GracePeriodDays
    decimal PenaltyRate
    int TermMonths
    date ReleaseDate
    date MaturityDate
    nvarchar LoanStatus
    decimal TotalInterest
    decimal TotalPayable
    decimal MonthlyAmortization
    decimal OutstandingBalance
    nvarchar ReleaseMethod
    nvarchar DisbursementReference
    nvarchar DisbursementRemarks
  }
  AMORTIZATION_ENTRIES {
    int LoanId FK
    int InstallmentNumber
    date PaymentDate
    decimal BeginningBalance
    decimal PrincipalAmount
    decimal InterestAmount
    decimal EndingBalance
  }
  PAYMENT_SCHEDULES {
    int ScheduleId PK
    int LoanId FK
    int InstallmentNumber
    date DueDate
    decimal PrincipalDue
    decimal InterestDue
    decimal ServiceChargeDue
    decimal TotalDue
    decimal AmountPaid
    nvarchar PaymentStatus
    date PaidDate
  }
  PAYMENTS {
    int PaymentId PK
    int LoanId FK
    int ProcessedBy FK
    decimal PaymentAmount
    datetime PaymentDate
    nvarchar PaymentMethod
    nvarchar ReferenceNumber
    nvarchar Remarks
    decimal PrincipalPaid
    decimal InterestPaid
    decimal PenaltyPaid
    decimal ChargesPaid
  }
  PAYMENT_ALLOCATIONS {
    int AllocationId PK
    int PaymentId FK
    int ScheduleId FK
    decimal ServiceChargePaid
    decimal InterestPaid
    decimal PrincipalPaid
    decimal AllocationAmount
  }
  PENALTIES {
    int PenaltyId PK
    int LoanId FK
    int ScheduleId FK
    decimal PenaltyAmount
    date PenaltyDate
    bit IsPaid
    date PaidDate
    nvarchar Remarks
  }
  BORROWER_ACCOUNTS {
    int BorrowerAccountId PK
    int CustomerId FK
    nvarchar FirstName
    nvarchar MiddleName
    nvarchar LastName
    nvarchar Email
    nvarchar PasswordHash
    bit IsActive
    datetime EmailVerifiedAt
    nvarchar ContactNumber
  }
  BORROWER_PROFILES {
    int BorrowerAccountId PK, FK
    nvarchar Address
    nvarchar EmploymentStatus
    nvarchar EmployerName
    nvarchar Occupation
    decimal MonthlyIncome
    date EmploymentStartDate
  }
  BORROWER_EMAIL_VERIFICATION_TOKENS {
    int BorrowerAccountId FK
    nvarchar TokenHash
    datetime ExpiresAt
    datetime UsedAt
  }
  ONLINE_LOAN_SUBMISSIONS {
    int SubmissionId PK
    int BorrowerAccountId FK
    int LoanProductTermId FK
    int ReviewedBy FK
    int ApplicationId FK
    decimal RequestedAmount
    decimal DeclaredMonthlyIncome
    decimal DeclaredMonthlyExpenses
    nvarchar SubmissionStatus
    datetime SubmittedAt
    datetime ReviewedAt
    nvarchar ReviewRemarks
  }
  ONLINE_LOAN_SUBMISSION_HISTORY {
    int HistoryId PK
    int SubmissionId FK
    int ChangedByUserId FK
    int ChangedByBorrowerId FK
    nvarchar PreviousStatus
    nvarchar NewStatus
    nvarchar Remarks
    datetime ChangedAt
  }
  AUDIT_LOGS {
    bigint AuditLogId PK
    datetime2 OccurredAt
    int UserId
    nvarchar Username
    nvarchar Role
    nvarchar Module
    nvarchar Action
    varchar Result
    nvarchar RecordType
    int RecordId
    nvarchar BeforeState
    nvarchar AfterState
  }

  CUSTOMERS ||--o{ CREDIT_SCORES : assessed
  CUSTOMERS ||--o{ CUSTOMER_CREDIT_HISTORY : has
  LOAN_PRODUCTS ||--|{ LOAN_PRODUCT_TERMS : offers
  LOAN_PRODUCTS ||--o{ LOAN_PRODUCT_DOCUMENTS : defines
  CUSTOMERS ||--o{ LOAN_APPLICATIONS : applies
  CUSTOMERS o|--o{ LOAN_APPLICATIONS : co_maker
  LOAN_PRODUCT_TERMS ||--o{ LOAN_APPLICATIONS : selected_for
  LOAN_APPLICATIONS ||--o{ LOAN_APPLICATION_DOCUMENTS : checklist
  LOAN_PRODUCT_DOCUMENTS ||--o{ LOAN_APPLICATION_DOCUMENTS : snapshot_source
  LOAN_APPLICATIONS ||--o{ LOAN_APPLICATION_HISTORY : status_changes
  LOAN_APPLICATIONS ||--o{ LOAN_EVALUATIONS : evaluated
  LOAN_APPLICATIONS ||--o{ LOAN_APPROVAL_DECISIONS : decided
  LOAN_APPLICATIONS ||--o{ LOAN_APPROVAL_CONDITIONS : conditioned
  LOAN_APPLICATIONS ||--o| LOANS : may_create
  CUSTOMERS ||--o{ LOANS : borrows
  LOANS ||--o{ AMORTIZATION_ENTRIES : amortized
  LOANS ||--|{ PAYMENT_SCHEDULES : schedules
  LOANS ||--o{ PAYMENTS : receives
  PAYMENTS ||--o{ PAYMENT_ALLOCATIONS : allocated
  PAYMENT_SCHEDULES ||--o{ PAYMENT_ALLOCATIONS : receives
  LOANS ||--o{ PENALTIES : accrues
  PAYMENT_SCHEDULES o|--o{ PENALTIES : may_trigger
  USERS o|--o{ LOAN_APPLICATIONS : staff_actions
  USERS ||--o{ LOAN_EVALUATIONS : evaluates
  USERS ||--o{ LOAN_APPROVAL_DECISIONS : approves
  USERS o|--o{ LOANS : releases
  USERS o|--o{ PAYMENTS : processes
  BORROWER_ACCOUNTS o|--o| CUSTOMERS : linked_to
  BORROWER_ACCOUNTS ||--o| BORROWER_PROFILES : profile
  BORROWER_ACCOUNTS ||--o{ BORROWER_EMAIL_VERIFICATION_TOKENS : verifies
  BORROWER_ACCOUNTS ||--o{ ONLINE_LOAN_SUBMISSIONS : submits
  LOAN_PRODUCT_TERMS ||--o{ ONLINE_LOAN_SUBMISSIONS : requested_term
  ONLINE_LOAN_SUBMISSIONS ||--o{ ONLINE_LOAN_SUBMISSION_HISTORY : status_changes
  ONLINE_LOAN_SUBMISSIONS o|--o| LOAN_APPLICATIONS : may_convert
```

## Data model notes

- The main process follows customer, product, application, evaluation, approval, loan, schedule, payment, allocation, and penalty records.
- `LoanApplicationDocuments` connects an application to required product documents and stores a review snapshot for each submission.
- `PaymentAllocations` records how a payment is divided across repayment schedules and charge components.
- `AuditLogs` records supported operational changes for administrative review.
- Borrower portal accounts can be linked to customer records and can have profiles, verification tokens, and online-submission history.
- The diagram summarizes the logical relationships among records. The SQL Server schema and migration scripts define the deployed physical data types and constraints.
