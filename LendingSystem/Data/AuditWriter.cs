using LendingSystem.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Data;

namespace LendingSystem.Data
{
    // Only these projections may enter the change history. Never serialize a model,
    // SQL parameters, exception text, or user-supplied descriptions.
    internal sealed class AuditWriter
    {
        internal static readonly AuditWriter Authentication = new AuditWriter("Authentication", "User");
        internal static readonly AuditWriter Account = new AuditWriter("User Management", "User",
            "Role, IsActive, MaxApprovalAmount", "Users", "UserId");
        internal static readonly AuditWriter Credential = new AuditWriter("User Management", "User");
        internal static readonly AuditWriter Customer = new AuditWriter("Customers", "Customer",
            "Fullname, ContactNumber, Address, IdentificationType, IdentificationNumber, CustomerClassification, IsActive, EmploymentStatus, EmployerName, Occupation, MonthlyIncome, EmploymentStartDate",
            "Customers", "CustomerId");
        internal static readonly AuditWriter Product = new AuditWriter("Loan Products", "Product",
            "IsActive, MinimumAmount, MaximumAmount, InterestRate, ServiceCharge, RequiresCollateral, GracePeriodDays, PenaltyRate",
            "LoanProducts", "LoanProductId");
        internal static readonly AuditWriter Term = new AuditWriter("Loan Products", "Product term",
            "LoanProductId, TermMonths", "LoanProductTerms", "LoanProductTermId");
        internal static readonly AuditWriter Requirement = new AuditWriter("Loan Products", "Product document",
            "LoanProductId, IsRequired", "LoanProductDocuments", "LoanProductDocumentId");
        internal static readonly AuditWriter Application = new AuditWriter("Loan Applications", "Application",
            "CustomerId, LoanProductTermId, RequestedAmount, DesiredReleaseDate, ApplicationStatus",
            "LoanApplications", "ApplicationId");
        internal static readonly AuditWriter Document = new AuditWriter("Loan Applications", "Application document",
            "ApplicationId, LoanProductDocumentId, ReviewStatus, IsSubmitted", "LoanApplicationDocuments", "LoanApplicationDocumentId");
        internal static readonly AuditWriter Evaluation = new AuditWriter("Loan Applications", "Evaluation",
            "ApplicationId, EvaluationResult, EvaluatedBy, EvaluatedAt", "LoanEvaluations", "EvaluationId");
        internal static readonly AuditWriter Decision = new AuditWriter("Approvals", "Approval decision",
            "ApplicationId, Decision, ApprovalLevel, ApprovedAmount, IsOverride", "LoanApprovalDecisions", "ApprovalDecisionId");
        internal static readonly AuditWriter Condition = new AuditWriter("Approvals", "Approval condition",
            "ApplicationId, IsSatisfied", "LoanApprovalConditions", "ConditionId");
        internal static readonly AuditWriter Loan = new AuditWriter("Loan Applications", "Loan",
            "ApplicationId, LoanAmount, LoanStatus", "Loans", "LoanId");
        internal static readonly AuditWriter Release = new AuditWriter("Disbursements", "Loan",
            "ApplicationId, LoanAmount, LoanStatus, DisbursementDate, ReleaseMethod", "Loans", "LoanId");
        internal static readonly AuditWriter Payment = new AuditWriter("Payments", "Payment",
            "LoanId, PaymentAmount, PaymentDate", "Payments", "PaymentId");

        private readonly string _module;
        private readonly string _recordType;
        private readonly string _snapshotSql;

        private AuditWriter(string module, string recordType, string fields = null, string table = null, string key = null)
        {
            _module = module;
            _recordType = recordType;
            if (fields != null)
                _snapshotSql = $"SELECT (SELECT {fields} FROM dbo.[{table}] WITH (UPDLOCK) " +
                    $"WHERE [{key}] = @Id FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER);";
        }

        internal string Snapshot(SqlTransaction transaction, int id)
        {
            if (_snapshotSql == null)
                return null;

            using (var command = new SqlCommand(_snapshotSql, transaction.Connection, transaction))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                return command.ExecuteScalar() as string;
            }
        }

        // Standalone DML and the audit entry commit together. Composite workflows
        // call Record once, immediately before committing their existing transaction.
        internal int Insert(SqlCommand command, string action)
        {
            using (var transaction = command.Connection.BeginTransaction())
            {
                command.Transaction = transaction;
                int id = Convert.ToInt32(command.ExecuteScalar());
                if (id > 0)
                    Record(transaction, action, id);
                transaction.Commit();
                return id;
            }
        }

        internal int Change(SqlCommand command, string action, int id, bool scalarCount = false, int? actorId = null)
        {
            using (var transaction = command.Connection.BeginTransaction())
            {
                command.Transaction = transaction;
                string before = Snapshot(transaction, id);
                int count = scalarCount ? Convert.ToInt32(command.ExecuteScalar()) : command.ExecuteNonQuery();
                if (count < 0 || count > 1)
                    throw new InvalidOperationException("Unexpected number of affected records.");
                if (count == 1)
                    Record(transaction, action, id, before, actorId);
                transaction.Commit();
                return count;
            }
        }

        internal void Record(SqlTransaction transaction, string action, int id, string before = null, int? actorId = null)
        {
            Append(transaction, action, id, actorId ?? UserSession.CurrentUser?.UserId, before, Snapshot(transaction, id));
        }

        internal static void RecordAuthentication(int? signedOutUserId)
        {
            using (var connection = DatabaseConnection.GetConnection())
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                {
                    Authentication.Append(transaction, signedOutUserId.HasValue ? "Sign out" : "Sign in",
                        signedOutUserId, signedOutUserId, null, null);
                    transaction.Commit();
                }
            }
        }

        private void Append(SqlTransaction transaction, string action, int? id, int? actorId, string before, string after)
        {
            const string sql = @"
                INSERT dbo.AuditLogs (UserId, Username, [Role], Module, [Action], Result,
                                      RecordType, RecordId, BeforeState, AfterState)
                SELECT @Actor, u.Username, u.[Role], @Module, @Action, @Result, @Type, @Id, @Before, @After
                FROM (VALUES (1)) AS source(n)
                LEFT JOIN dbo.Users u ON u.UserId = @Actor;";

            using (var command = new SqlCommand(sql, transaction.Connection, transaction))
            {
                command.Parameters.Add("@Actor", SqlDbType.Int).Value = (object)actorId ?? DBNull.Value;
                command.Parameters.Add("@Module", SqlDbType.NVarChar, 40).Value = _module;
                command.Parameters.Add("@Action", SqlDbType.NVarChar, 60).Value = action;
                command.Parameters.Add("@Result", SqlDbType.VarChar, 10).Value =
                    this == Authentication && !actorId.HasValue ? "Failed" : "Success";
                command.Parameters.Add("@Type", SqlDbType.NVarChar, 40).Value = _recordType;
                command.Parameters.Add("@Id", SqlDbType.Int).Value = (object)id ?? DBNull.Value;
                command.Parameters.Add("@Before", SqlDbType.NVarChar, 2000).Value = (object)before ?? DBNull.Value;
                command.Parameters.Add("@After", SqlDbType.NVarChar, 2000).Value = (object)after ?? DBNull.Value;
                command.ExecuteNonQuery();
            }
        }
    }
}
