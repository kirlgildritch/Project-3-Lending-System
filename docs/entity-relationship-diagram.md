# Entity Relationship Diagram (ERD)

This is a logical ERD inferred from model fields and repository usage in the current application. It is **not yet a verified physical schema**: the repository has incremental migrations but no initial `CREATE TABLE` schema or database backup. In particular, confirm the table and column names, SQL data types, nullability, unique constraints, delete behavior, and cardinalities against `LendingSystemDB`.

```mermaid
erDiagram
  USERS {
    int UserId PK
    nvarchar FullName
    nvarchar Username
    nvarchar PasswordHash
    nvarchar Role
    bit IsActive
    decimal MaxApprovalAmount
  }
  CUSTOMERS {
    int CustomerId PK
    nvarchar Fullname
    nvarchar Address
    nvarchar ContactNumber
    nvarchar IdentificationNumber
    nvarchar EmployerName
    decimal MonthlyIncome
    nvarchar CustomerClassification
  }
  CUSTOMER_CREDIT_HISTORY {
    int CreditHistoryId PK
    int CustomerId FK
    nvarchar CreditorName
    decimal OriginalAmount
    decimal OutstandingBalance
    nvarchar PaymentStatus
  }
  CREDIT_SCORES {
    int CreditScoreId PK
    int CustomerId FK
    int CreditScoreValue
    datetime AssessmentDate
  }
  LOAN_PRODUCTS {
    int LoanProductId PK
    nvarchar ProductName
    decimal InterestRate
    nvarchar InterestMethod
    decimal ServiceCharge
    decimal MinimumAmount
    decimal MaximumAmount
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
    nvarchar ApplicationStatus
    int EvaluatedBy FK
    int ApprovedBy FK
    int RejectedBy FK
  }
  LOAN_APPLICATION_DOCUMENTS {
    int LoanApplicationDocumentId PK
    int ApplicationId FK
    int LoanProductDocumentId FK
    bit IsSubmitted
    nvarchar ReviewStatus
  }
  LOAN_APPLICATION_HISTORY {
    int HistoryId PK
    int ApplicationId FK
    int ChangedBy FK
    nvarchar PreviousStatus
    nvarchar NewStatus
    datetime ChangedAt
  }
  LOAN_EVALUATIONS {
    int EvaluationId PK
    int ApplicationId FK
    int EvaluatedBy FK
    int CreditScore
    decimal DebtToIncomeRatio
    nvarchar EvaluationResult
  }
  LOAN_APPROVAL_DECISIONS {
    int ApprovalDecisionId PK
    int ApplicationId FK
    int ApproverId FK
    int ApprovalLevel
    nvarchar Decision
    bit IsOverride
  }
  LOAN_APPROVAL_CONDITIONS {
    int ConditionId PK
    int ApplicationId FK
    nvarchar ConditionDescription
    bit IsSatisfied
  }
  LOANS {
    int LoanId PK
    int ApplicationId FK
    int CustomerId FK
    int DisbursedBy FK
    decimal LoanAmount
    decimal InterestRate
    decimal TotalPayable
    decimal OutstandingBalance
    nvarchar LoanStatus
  }
  PAYMENT_SCHEDULES {
    int ScheduleId PK
    int LoanId FK
    int InstallmentNumber
    date DueDate
    decimal PrincipalDue
    decimal InterestDue
    decimal TotalDue
    decimal AmountPaid
    nvarchar PaymentStatus
  }
  PAYMENTS {
    int PaymentId PK
    int LoanId FK
    int ProcessedBy FK
    decimal PaymentAmount
    datetime PaymentDate
    nvarchar PaymentMethod
    nvarchar ReferenceNumber
  }
  PAYMENT_ALLOCATIONS {
    int AllocationId PK
    int PaymentId FK
    int ScheduleId FK
    decimal AllocationAmount
    decimal PrincipalPaid
    decimal InterestPaid
    decimal ServiceChargePaid
  }
  PENALTIES {
    int PenaltyId PK
    int LoanId FK
    int ScheduleId FK
    decimal PenaltyAmount
    date PenaltyDate
    bit IsPaid
  }

  CUSTOMERS ||--o{ CUSTOMER_CREDIT_HISTORY : has
  CUSTOMERS ||--o{ CREDIT_SCORES : assessed
  LOAN_PRODUCTS ||--|{ LOAN_PRODUCT_TERMS : offers
  LOAN_PRODUCTS ||--o{ LOAN_PRODUCT_DOCUMENTS : requires
  CUSTOMERS ||--o{ LOAN_APPLICATIONS : submits
  LOAN_PRODUCT_TERMS ||--o{ LOAN_APPLICATIONS : selected_for
  CUSTOMERS o|--o{ LOAN_APPLICATIONS : co_maker
  LOAN_APPLICATIONS ||--o{ LOAN_APPLICATION_DOCUMENTS : tracks
  LOAN_PRODUCT_DOCUMENTS ||--o{ LOAN_APPLICATION_DOCUMENTS : checklist_source
  LOAN_APPLICATIONS ||--o{ LOAN_EVALUATIONS : evaluated_by
  LOAN_APPLICATIONS ||--o{ LOAN_APPROVAL_DECISIONS : decided_by
  LOAN_APPLICATIONS ||--o{ LOAN_APPROVAL_CONDITIONS : conditioned_by
  LOAN_APPLICATIONS ||--o{ LOAN_APPLICATION_HISTORY : records
  LOAN_APPLICATIONS ||--o| LOANS : may_create
  CUSTOMERS ||--o{ LOANS : borrows
  LOANS ||--|{ PAYMENT_SCHEDULES : has
  LOANS ||--o{ PAYMENTS : receives
  PAYMENTS ||--o{ PAYMENT_ALLOCATIONS : split_into
  PAYMENT_SCHEDULES ||--o{ PAYMENT_ALLOCATIONS : paid_by
  LOANS ||--o{ PENALTIES : accrues
  PAYMENT_SCHEDULES o|--o{ PENALTIES : assessed_for

  USERS o|--o{ LOAN_APPLICATIONS : evaluates_or_approves
  USERS o|--o{ LOAN_APPLICATION_HISTORY : changes
  USERS ||--o{ LOAN_APPROVAL_DECISIONS : decides
  USERS o|--o{ LOAN_EVALUATIONS : evaluates
  USERS o|--o{ LOANS : disburses
  USERS o|--o{ PAYMENTS : processes
```

## Model-to-table notes

- `AmortizationEntry` exists as a C# calculation model, but repository evidence does not establish a persisted amortization table; it is omitted from the physical-table draft.
- `LoanApplication` carries co-maker and collateral attributes. There is no separate guarantor or collateral model in the current code.
- `PenaltyAssessment`, `PenaltyAllocationHistoryItem`, `OverdueLoanRecord`, and `LoanPortfolioStatusSummary` are calculation/result/history transfer models rather than clearly independent persistent entities.
- Names in this diagram are descriptive pluralizations. Verify the actual SQL names and constraints before using this as a database implementation specification.
