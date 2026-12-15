# Class Diagram

This diagram shows the current source's principal domain, service, calculation, persistence, and user-interface types. It is intentionally selective: generated WinForms designer partials, theme helpers, and simple display DTOs are omitted. Attribute lists show representative fields rather than every property. There are no role-specific `User` subclasses; role is a field on `User` and access is checked in the shell and managers.

```mermaid
classDiagram
direction LR

class User {
  +int UserId
  +string FirstName
  +string LastName
  +string Username
  +string PasswordHash
  +string Role
  +bool IsActive
  +decimal MaxApprovalAmount
}
class Customer {
  +int CustomerId
  +string FirstName
  +string LastName
  +string ContactNumber
  +string EmploymentStatus
  +decimal? MonthlyIncome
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
  +int? CreditScoreValue
  +int? PaymentHistoryScore
  +int? CreditUtilizationScore
  +int? CreditHistoryLengthScore
  +int? IncomeStabilityScore
}
class LoanProduct {
  +int LoanProductId
  +string ProductName
  +decimal InterestRate
  +string InterestType
  +string InterestMethod
  +decimal ServiceCharge
  +int GracePeriodDays
  +decimal PenaltyRate
  +bool RequiresCollateral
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
  +decimal? DeclaredMonthlyIncome
  +decimal? DeclaredMonthlyExpenses
  +string ApplicationStatus
  +int? CoMakerCustomerId
  +string CollateralDescription
  +decimal? ApprovedAmount
}
class LoanApplicationDocument {
  +int LoanApplicationDocumentId
  +int ApplicationId
  +int LoanProductDocumentId
  +bool IsSubmitted
  +string ReviewStatus
  +string DocumentName
}
class LoanEvaluation {
  +int EvaluationId
  +int ApplicationId
  +int? CreditScore
  +decimal? ProposedMonthlyPayment
  +decimal? RemainingMonthlyIncome
  +decimal? DebtToIncomeRatio
  +string EvaluationResult
}
class LoanApprovalDecision {
  +int ApprovalDecisionId
  +int ApplicationId
  +int ApproverId
  +int ApprovalLevel
  +string Decision
  +decimal? ApprovedAmount
  +bool IsOverride
}
class LoanApprovalCondition {
  +int ConditionId
  +int ApplicationId
  +string ConditionDescription
  +bool IsSatisfied
}
class LoanApprovalHistoryItem {
  +int ApprovalDecisionId
  +int ApplicationId
  +string Decision
  +int ApprovalLevel
  +bool IsOverride
}
class Loan {
  +int LoanId
  +int ApplicationId
  +int CustomerId
  +decimal LoanAmount
  +decimal TotalPayable
  +decimal OutstandingBalance
  +string LoanStatus
  +string ReleaseMethod
  +string DisbursementReference
}
class PaymentSchedule {
  +int ScheduleId
  +int LoanId
  +int InstallmentNumber
  +decimal PrincipalDue
  +decimal InterestDue
  +decimal ServiceChargeDue
  +decimal TotalDue
  +decimal AmountPaid
}
class Payment {
  +int PaymentId
  +int LoanId
  +decimal PaymentAmount
  +DateTime PaymentDate
  +string PaymentMethod
  +string ReferenceNumber
  +int? ProcessedBy
}
class PaymentAllocation {
  +int AllocationId
  +int PaymentId
  +int ScheduleId
  +decimal ServiceChargePaid
  +decimal InterestPaid
  +decimal PrincipalPaid
}
class Penalty {
  +int PenaltyId
  +int LoanId
  +int? ScheduleId
  +decimal PenaltyAmount
  +bool IsPaid
}
class BorrowerPortalAccount {
  +int BorrowerAccountId
  +int? CustomerId
  +string Email
  +bool IsActive
  +DateTime? EmailVerifiedAt
}
class OnlineLoanSubmission {
  +int SubmissionId
  +int BorrowerAccountId
  +int? CustomerId
  +int LoanProductTermId
  +decimal RequestedAmount
  +string SubmissionStatus
  +int? ApplicationId
}
class AuditLog {
  +long AuditLogId
  +DateTime OccurredAt
  +int? UserId
  +string Module
  +string Action
  +string Result
  +string RecordType
  +int? RecordId
}

class UserManager {
  +Authenticate(username, password)
  +ChangePassword(userId, currentPassword, newPassword)
  +Add(user, password, requestingUserId)
  +ResetPasswordByAdmin(userId, ...)
}
class CustomerManager {
  +GetAllCustomers()
  +AddCustomer(customer)
  +UpdateCustomer(customer)
  +ActivateCustomer(customerId)
  +DeactivateCustomer(customerId)
}
class BorrowerPortalAccountManager {
  +Invite(customerId, email)
  +CreateCustomerFromAccount(...)
  +Link(accountId, customerId, identityVerified)
}
class LoanProductManager {
  +GetAll()
  +Add(loanProduct)
  +Update(loanProduct)
  +AddTerm(term)
}
class LoanApplicationManager {
  +GetAll()
  +Add(application)
  +Update(application)
  +RequestRevision(applicationId, remarks)
}
class LoanApplicationDocumentManager {
  +GetByApplicationId(applicationId)
  +Add(document)
  +Update(document)
}
class LoanEvaluationManager {
  +GetByApplicationId(applicationId)
  +AddAndRecordEvaluation(evaluation)
}
class LoanApprovalManager {
  +ApproveApplication(...)
  +ConditionallyApproveApplication(...)
  +RejectApplication(...)
}
class LoanApprovalDecisionManager {
  +GetByApplicationId(applicationId)
  +GetAllHistory()
  +Add(decision)
}
class LoanManager {
  +GetActiveLoans()
  +GetOverdueLoanCount()
  +CreateLoanFromApprovedApplication(applicationId)
  +DisburseLoan(loanId, ...)
}
class PaymentManager {
  +GetByLoanId(loanId)
  +ProcessPayment(payment)
}
class PaymentAllocationManager {
  +GetByPaymentId(paymentId)
  +GetByLoanId(loanId)
}
class PenaltyManager {
  +GetNewAssessments(...)
}
class CashierDashboardManager {
  +GetDashboardSnapshot()
}
class CashierTransactionManager {
  +GetHistory(...)
  +GetDetails(...)
}
class CashierDailyReportManager {
  +GetReport(reportDate)
  +CalculateCashReconciliation(...)
}
class AuditLogManager {
  +GetPage(...)
  +GetDetails(id)
  +Export(...)
}
class OnlineLoanSubmissionManager {
  +GetAll(status)
  +StartReview(submissionId)
  +ConvertToApplication(...)
  +RejectSubmission(...)
  +RequestRevision(...)
}

class LoanFinancialCalculator
class PaymentScheduleCalculator
class PaymentAllocationCalculator
class RepaymentCapacityCalculator
class CreditScoreCalculator
class PaymentHistoryCalculator
class PenaltyCalculator

class UserRepository
class CustomerRepository
class BorrowerPortalAccountRepository
class LoanProductRepository
class LoanApplicationRepository
class LoanApplicationDocumentRepository
class LoanEvaluationRepository
class LoanApprovalDecisionRepository
class LoanRepository
class PaymentRepository
class PaymentAllocationRepository
class PaymentScheduleRepository
class PenaltyRepository
class CashierDashboardRepository
class CashierDailyReportRepository
class AuditLogRepository
class OnlineLoanSubmissionRepository

class AppForm
class BufferedForm
class LoginForm
class InitialAdminSetupForm
class NewMainForm
class LoanApplicationForm
class LoanApprovalForm
class NewLoanDisbursementForm
class NewPaymentProcessingForm
class RecordPaymentForm
class DashboardForm
class CashierDashboardForm
class CashierTransactionForm
class CashierDailyReportForm
class CashierDailyReportTransactionsForm
class AuditLogForm
class CashierDailyReportPrintDocument
class PaymentReceiptPrintDocument
class LoanDisbursementVoucherPrintDocument

AppForm <|-- BufferedForm
AppForm <|-- NewMainForm
AppForm <|-- CashierDailyReportTransactionsForm
BufferedForm <|-- LoginForm
BufferedForm <|-- InitialAdminSetupForm
BufferedForm <|-- LoanApplicationForm
BufferedForm <|-- LoanApprovalForm
BufferedForm <|-- NewLoanDisbursementForm
BufferedForm <|-- NewPaymentProcessingForm
BufferedForm <|-- RecordPaymentForm
BufferedForm <|-- DashboardForm
BufferedForm <|-- CashierDashboardForm
BufferedForm <|-- CashierTransactionForm
BufferedForm <|-- CashierDailyReportForm
BufferedForm <|-- AuditLogForm

Customer "1" --> "0..*" CreditScore : scored
LoanProduct "1" --> "1..*" LoanProductTerm : defines
LoanProduct "1" --> "0..*" LoanProductDocument : requires
Customer "1" --> "0..*" LoanApplication : borrower
LoanProductTerm "1" --> "0..*" LoanApplication : selected term
LoanApplication "1" --> "0..*" LoanApplicationDocument : checklist
LoanProductDocument "1" --> "0..*" LoanApplicationDocument : source
LoanApplication "1" --> "0..*" LoanEvaluation : evaluations
LoanApplication "1" --> "0..*" LoanApprovalDecision : decisions
LoanApplication "1" --> "0..*" LoanApprovalCondition : conditions
LoanApplication "1" --> "0..1" Loan : may produce
Customer "1" --> "0..*" Loan : borrower
Loan "1" --> "1..*" PaymentSchedule : schedule
Loan "1" --> "0..*" Payment : payments
Payment "1" --> "0..*" PaymentAllocation : split into
PaymentSchedule "1" --> "0..*" PaymentAllocation : receives
Loan "1" --> "0..*" Penalty : accrues
BorrowerPortalAccount "0..1" --> "0..1" Customer : linked customer
BorrowerPortalAccount "1" --> "0..*" OnlineLoanSubmission : submits
OnlineLoanSubmission "0..*" --> "0..1" LoanApplication : may convert to

LoginForm ..> UserManager : signs in
NewMainForm ..> CustomerManager : opens customer module
NewMainForm ..> LoanApplicationManager : opens application module
NewMainForm ..> LoanApprovalManager : opens approvals
NewMainForm ..> LoanManager : opens releases and dashboard
NewMainForm ..> PaymentManager : opens payment module
NewMainForm ..> AuditLogManager : opens audit logs
LoanApplicationForm ..> LoanApplicationManager : maintains applications
LoanApprovalForm ..> LoanApprovalManager : handles decisions
NewLoanDisbursementForm ..> LoanManager : releases loans
NewPaymentProcessingForm ..> PaymentManager : locates payments
RecordPaymentForm ..> PaymentManager : records payment
CashierDashboardForm ..> CashierDashboardManager : displays cashier summary
DashboardForm ..> LoanManager : displays portfolio summary
CashierTransactionForm ..> CashierTransactionManager : displays transaction history
CashierDailyReportForm ..> CashierDailyReportManager : generates report
CashierDailyReportForm ..> CashierDailyReportPrintDocument : prints report
CashierTransactionForm ..> PaymentReceiptPrintDocument : prints receipt
CashierTransactionForm ..> LoanDisbursementVoucherPrintDocument : prints release voucher

UserManager ..> UserRepository : persists users
CustomerManager ..> CustomerRepository : persists customers
BorrowerPortalAccountManager ..> BorrowerPortalAccountRepository : account operations
LoanProductManager ..> LoanProductRepository : persists products
LoanApplicationManager ..> LoanApplicationRepository : persists applications
LoanApplicationDocumentManager ..> LoanApplicationDocumentRepository : persists reviews
LoanEvaluationManager ..> LoanEvaluationRepository : persists evaluations
LoanApprovalDecisionManager ..> LoanApprovalDecisionRepository : persists decisions
LoanManager ..> LoanRepository : persists loans
PaymentManager ..> PaymentRepository : records payments
PaymentAllocationManager ..> PaymentAllocationRepository : allocates payments
PenaltyManager ..> PenaltyRepository : assesses penalties
CashierDashboardManager ..> CashierDashboardRepository : reads dashboard
CashierDailyReportManager ..> CashierDailyReportRepository : reads reports
AuditLogManager ..> AuditLogRepository : reads and exports
OnlineLoanSubmissionManager ..> OnlineLoanSubmissionRepository : submission operations
LoanManager ..> LoanFinancialCalculator : computes loan terms
LoanManager ..> PaymentScheduleCalculator : builds schedule
PaymentManager ..> PaymentAllocationCalculator : allocates amounts
LoanEvaluationManager ..> RepaymentCapacityCalculator : evaluates affordability
LoanEvaluationManager ..> CreditScoreCalculator : calculates score
PaymentManager ..> PaymentHistoryCalculator : calculates history
CreditUtilizationCalculator ..> CustomerCreditHistory : uses input data
CreditHistoryLengthCalculator ..> CustomerCreditHistory : uses input data
PenaltyManager ..> PenaltyCalculator : calculates penalties
```

## Notes

- `OnlineLoanSubmissionManager` and its repository/model remain in the project, but the current shell has no online-submission review screen. Borrower-facing portal UI is not present in this checkout.
- `CustomerCreditHistory` remains as a calculation input model, but the customer credit-history repository and manager are absent from the current source tree; the class does not imply a current customer-history maintenance workflow.
- `AmortizationEntry`, `LoanApprovalQueueItem`, `LoanPortfolioStatusSummary`, `CashierDashboardSnapshot`, and other result/view models exist in source but are omitted from the diagram for readability. `AmortizationEntry` is also inserted by the demo seed script.
- Database relationships in this diagram indicate domain associations used by the code; see the ERD notes for limits on verifying physical constraints.
