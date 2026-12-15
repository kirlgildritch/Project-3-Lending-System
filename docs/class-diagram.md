# Class Diagram

This diagram summarizes the principal domain, manager, calculator, repository, and UI classes found in the current source. It emphasizes the lending workflow; generated WinForms designer classes, theme helpers, and simple result/DTO types are omitted for readability. Attributes are representative rather than exhaustive. Role-specific subclasses are not shown because the implementation uses a single `User` model with a `Role` field.

```mermaid
classDiagram
direction LR

class User {
  +int UserId
  +string FullName
  +string Username
  +string PasswordHash
  +string Role
  +bool IsActive
  +decimal MaxApprovalAmount
}
class Customer {
  +int CustomerId
  +string Fullname
  +string Address
  +string ContactNumber
  +string EmploymentStatus
  +decimal MonthlyIncome
  +string CustomerClassification
}
class CustomerCreditHistory {
  +int CreditHistoryId
  +int CustomerId
  +decimal OriginalAmount
  +decimal OutstandingBalance
  +string PaymentStatus
}
class CreditScore {
  +int CreditScoreId
  +int CustomerId
  +int CreditScoreValue
  +DateTime AssessmentDate
}
class LoanProduct {
  +int LoanProductId
  +string ProductName
  +decimal InterestRate
  +string InterestMethod
  +decimal ServiceCharge
  +decimal MinimumAmount
  +decimal MaximumAmount
}
class LoanProductTerm {
  +int LoanProductTermId
  +int LoanProductId
  +int TermMonths
}
class LoanProductDocument {
  +int LoanProductDocumentId
  +int LoanProductId
  +string DocumentName
  +bool IsRequired
}
class LoanApplication {
  +int ApplicationId
  +int CustomerId
  +int LoanProductTermId
  +decimal RequestedAmount
  +string ApplicationStatus
  +int CoMakerCustomerId
  +decimal ApprovedAmount
}
class LoanEvaluation {
  +int EvaluationId
  +int ApplicationId
  +int CreditScore
  +decimal DebtToIncomeRatio
  +string EvaluationResult
}
class LoanApprovalDecision {
  +int ApprovalDecisionId
  +int ApplicationId
  +int ApproverId
  +int ApprovalLevel
  +string Decision
  +bool IsOverride
}
class LoanApprovalCondition {
  +int ConditionId
  +int ApplicationId
  +string ConditionDescription
  +bool IsSatisfied
}
class LoanApplicationHistory {
  +int HistoryId
  +int ApplicationId
  +string PreviousStatus
  +string NewStatus
  +int ChangedBy
}
class LoanApplicationDocument {
  +int LoanApplicationDocumentId
  +int ApplicationId
  +int LoanProductDocumentId
  +string ReviewStatus
}
class Loan {
  +int LoanId
  +int ApplicationId
  +int CustomerId
  +decimal LoanAmount
  +decimal InterestRate
  +string InterestMethod
  +decimal TotalPayable
  +decimal OutstandingBalance
  +string LoanStatus
}
class PaymentSchedule {
  +int ScheduleId
  +int LoanId
  +int InstallmentNumber
  +DateTime DueDate
  +decimal TotalDue
  +decimal AmountPaid
  +string PaymentStatus
}
class Payment {
  +int PaymentId
  +int LoanId
  +decimal PaymentAmount
  +DateTime PaymentDate
  +string PaymentMethod
  +string ReferenceNumber
}
class PaymentAllocation {
  +int AllocationId
  +int PaymentId
  +int ScheduleId
  +decimal AllocationAmount
}
class Penalty {
  +int PenaltyId
  +int LoanId
  +int ScheduleId
  +decimal PenaltyAmount
  +bool IsPaid
}
class AmortizationEntry {
  +int LoanId
  +int InstallmentNumber
  +decimal BeginningBalance
  +decimal PrincipalAmount
  +decimal InterestAmount
  +decimal EndingBalance
}

class UserManager
class CustomerManager
class LoanProductManager
class LoanApplicationManager
class LoanEvaluationManager
class LoanApprovalManager
class LoanManager
class PaymentManager
class PenaltyManager
class CreditAssessmentManager
class LoanFinancialCalculator
class PaymentScheduleCalculator
class PaymentAllocationCalculator
class PenaltyCalculator
class CreditScoreCalculator
class LoanEvaluator

class UserRepository
class CustomerRepository
class LoanProductRepository
class LoanApplicationRepository
class LoanRepository
class PaymentRepository
class PaymentProcessingRepository
class PaymentScheduleRepository
class PenaltyRepository

class LoginForm
class NewMainForm
class LoanApplicationForm
class LoanApprovalForm
class LoanDisbursementForm
class PaymentProcessingForm
class DashboardForm

Customer "1" --> "0..*" CustomerCreditHistory : has
Customer "1" --> "0..*" CreditScore : assessed
LoanProduct "1" --> "1..*" LoanProductTerm : offers
LoanProduct "1" --> "0..*" LoanProductDocument : requires
Customer "1" --> "0..*" LoanApplication : applies
LoanProductTerm "1" --> "0..*" LoanApplication : selected term
LoanApplication "1" --> "0..*" LoanEvaluation : evaluated
LoanApplication "1" --> "0..*" LoanApprovalDecision : decisions
LoanApplication "1" --> "0..*" LoanApprovalCondition : conditions
LoanApplication "1" --> "0..*" LoanApplicationHistory : status history
LoanApplication "1" --> "0..*" LoanApplicationDocument : checklist
LoanProductDocument "1" --> "0..*" LoanApplicationDocument : checklist item
LoanApplication "1" --> "0..1" Loan : may produce
Customer "1" --> "0..*" Loan : borrower
Loan "1" --> "1..*" PaymentSchedule : schedule
Loan "1" --> "0..*" Payment : receives
Payment "1" --> "0..*" PaymentAllocation : allocated by
PaymentSchedule "1" --> "0..*" PaymentAllocation : receives
Loan "1" --> "0..*" Penalty : accrues
PaymentSchedule "0..1" --> "0..*" Penalty : may trigger
Loan "1" --> "1..*" AmortizationEntry : amortized as

LoginForm ..> UserManager : authenticates
NewMainForm ..> UserManager : user administration
LoanApplicationForm ..> LoanApplicationManager : manages applications
LoanApprovalForm ..> LoanApprovalManager : records decisions
LoanDisbursementForm ..> LoanManager : disburses loans
PaymentProcessingForm ..> PaymentManager : processes payments
DashboardForm ..> LoanManager : portfolio summaries

UserManager ..> UserRepository : persists
CustomerManager ..> CustomerRepository : persists
LoanProductManager ..> LoanProductRepository : persists
LoanApplicationManager ..> LoanApplicationRepository : persists
LoanManager ..> LoanRepository : persists
PaymentManager ..> PaymentProcessingRepository : processes
PenaltyManager ..> PenaltyRepository : persists
LoanManager ..> LoanFinancialCalculator : computes terms
LoanManager ..> PaymentScheduleCalculator : creates schedule
PaymentManager ..> PaymentAllocationCalculator : allocates
PenaltyManager ..> PenaltyCalculator : assesses
CreditAssessmentManager ..> CreditScoreCalculator : scores
LoanEvaluationManager ..> LoanEvaluator : evaluates
```

## Notes

- `LoanApplication` stores co-maker and collateral details as fields; the current code does not define separate `Guarantor` or `Collateral` domain classes.
- `AmortizationEntry` is a calculation model. Its persistence and physical database table should be confirmed against the SQL Server schema.
- The actual manager/repository wiring is distributed among forms and startup code; arrows above describe the main responsibility/use relationships, not inheritance.
