using LendingSystem.Calculators;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    public class LoanRepository : ILoanRepository
    {
        private const string LoanSelectColumns = @"
            LoanId,
            ApplicationId,
            CustomerId,
            LoanAmount,
            InterestRate,
            InterestType,
            InterestMethod,
            ServiceCharge,
            GracePeriodDays,
            PenaltyRate,
            TermMonths,
            ReleaseDate,
            MaturityDate,
            LoanStatus,
            CreatedAt,
            TotalInterest,
            TotalPayable,
            MonthlyAmortization,
            OutstandingBalance,
            DisbursementDate,
            FullyPaidDate,
            Remarks,
            DisbursedBy,
            ReleaseMethod,
            DisbursementReference,
            DisbursementRemarks";

        public int GetExistingLoanCount(int customerId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT COUNT(*)
                    FROM Loans
                    WHERE CustomerId = @CustomerId
                      AND LoanStatus IN ('Active', 'Overdue', 'Defaulted');";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        public bool HasLoanWithStatus(int customerId, string loanStatus)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT CASE WHEN EXISTS
                    (
                        SELECT 1
                        FROM Loans
                        WHERE CustomerId = @CustomerId
                          AND LoanStatus = @LoanStatus
                    ) THEN 1 ELSE 0 END;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@CustomerId", SqlDbType.Int).Value = customerId;
                    command.Parameters.Add("@LoanStatus", SqlDbType.NVarChar, 30).Value = loanStatus;
                    connection.Open();
                    return Convert.ToInt32(command.ExecuteScalar()) == 1;
                }
            }
        }

        public int CreateFromApprovedApplication(
            int applicationId,
            decimal totalInterest,
            decimal totalPayable,
            decimal monthlyAmortization,
            decimal expectedApprovedAmount,
            decimal expectedInterestRate,
            string expectedInterestMethod,
            string expectedInterestType,
            int expectedTermMonths,
            decimal expectedServiceCharge,
            int expectedLoanProductTermId,
            int expectedLoanProductId,
            int expectedCustomerId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        EnsureApprovedAmountWithinProductLimits(
                            connection,
                            transaction,
                            applicationId);

                        string query = @"
                            INSERT INTO Loans
                            (
                                ApplicationId,
                                CustomerId,
                                LoanAmount,
                                InterestRate,
                                InterestType,
                                InterestMethod,
                                ServiceCharge,
                                GracePeriodDays,
                                PenaltyRate,
                                TermMonths,
                                TotalInterest,
                                TotalPayable,
                                MonthlyAmortization,
                                LoanStatus
                            )
                            OUTPUT INSERTED.LoanId
                            SELECT
                                la.ApplicationId,
                                la.CustomerId,
                                la.ApprovedAmount,
                                lp.InterestRate,
                                lp.InterestType,
                                lp.InterestMethod,
                                lp.ServiceCharge,
                                lp.GracePeriodDays,
                                lp.PenaltyRate,
                                lpt.TermMonths,
                                @TotalInterest,
                                @TotalPayable,
                                @MonthlyAmortization,
                                'Pending'
                            FROM LoanApplications la WITH (UPDLOCK, HOLDLOCK)
                            INNER JOIN Customers c
                                ON c.CustomerId = la.CustomerId
                            INNER JOIN LoanProductTerms lpt
                                ON lpt.LoanProductTermId = la.LoanProductTermId
                            INNER JOIN LoanProducts lp
                                ON lp.LoanProductId = lpt.LoanProductId
                            WHERE la.ApplicationId = @ApplicationId
                              AND la.ApplicationStatus = 'Approved'
                              AND la.ApprovedAmount > 0
                              AND la.ApprovedAmount = @ExpectedApprovedAmount
                              AND la.CustomerId = @ExpectedCustomerId
                              AND la.LoanProductTermId = @ExpectedLoanProductTermId
                              AND lpt.LoanProductTermId = @ExpectedLoanProductTermId
                              AND lpt.LoanProductId = @ExpectedLoanProductId
                              AND lpt.TermMonths > 0
                              AND lpt.TermMonths = @ExpectedTermMonths
                              AND lp.LoanProductId = @ExpectedLoanProductId
                              AND lp.InterestRate = @ExpectedInterestRate
                              AND lp.InterestMethod = @ExpectedInterestMethod
                              AND lp.InterestType = @ExpectedInterestType
                              AND lp.ServiceCharge = @ExpectedServiceCharge
                              AND la.ApprovedAmount >= lp.MinimumAmount
                              AND la.ApprovedAmount <= lp.MaximumAmount;";

                        using (SqlCommand command = new SqlCommand(query, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;
                            AddDecimalParameter(command, "@TotalInterest", totalInterest, 18, 2);
                            AddDecimalParameter(command, "@TotalPayable", totalPayable, 18, 2);
                            AddDecimalParameter(command, "@MonthlyAmortization", monthlyAmortization, 18, 2);
                            AddDecimalParameter(command, "@ExpectedApprovedAmount", expectedApprovedAmount, 18, 2);
                            AddDecimalParameter(command, "@ExpectedInterestRate", expectedInterestRate, 9, 4);
                            command.Parameters.Add("@ExpectedInterestMethod", SqlDbType.NVarChar, 30).Value = expectedInterestMethod;
                            command.Parameters.Add("@ExpectedInterestType", SqlDbType.NVarChar, 20).Value = expectedInterestType;
                            command.Parameters.Add("@ExpectedTermMonths", SqlDbType.Int).Value = expectedTermMonths;
                            AddDecimalParameter(command, "@ExpectedServiceCharge", expectedServiceCharge, 18, 2);
                            command.Parameters.Add("@ExpectedLoanProductTermId", SqlDbType.Int).Value = expectedLoanProductTermId;
                            command.Parameters.Add("@ExpectedLoanProductId", SqlDbType.Int).Value = expectedLoanProductId;
                            command.Parameters.Add("@ExpectedCustomerId", SqlDbType.Int).Value = expectedCustomerId;

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                transaction.Rollback();
                                return 0;
                            }

                            AuditWriter.Loan.Record(transaction, "Create loan", Convert.ToInt32(result));
                            transaction.Commit();
                            return Convert.ToInt32(result);
                        }
                    }
                    catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
                    {
                        transaction.Rollback();
                        throw new InvalidOperationException(
                            "A loan record already exists for this application.", ex);
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public void DisburseLoan(
            int loanId,
            int disbursedBy,
            string releaseMethod,
            Loan expectedLoanSnapshot,
            LoanFinancialCalculator.CalculationResult calculation,
            string transactionReference = null,
            string disbursementRemarks = null)
        {
            if (loanId <= 0)
                throw new ArgumentException("Invalid loan ID.", nameof(loanId));

            if (disbursedBy <= 0)
                throw new ArgumentException("Invalid disbursing user ID.", nameof(disbursedBy));

            if (releaseMethod != "Cash" && releaseMethod != "Bank transfer")
                throw new ArgumentException("Invalid loan release method.", nameof(releaseMethod));

            if (expectedLoanSnapshot == null)
                throw new ArgumentNullException(nameof(expectedLoanSnapshot));

            if (calculation == null)
                throw new ArgumentNullException(nameof(calculation));

            if (expectedLoanSnapshot.LoanId != loanId)
            {
                throw new ArgumentException(
                    "The expected loan snapshot does not match the requested loan ID.",
                    nameof(expectedLoanSnapshot));
            }

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    bool transactionCompleted = false;

                    try
                    {
                        UserRepository.EnsureTransactionUser(transaction, disbursedBy);

                        string selectQuery = "SELECT " + LoanSelectColumns + @"
                            FROM Loans WITH (UPDLOCK, HOLDLOCK)
                            WHERE LoanId = @LoanId;";

                        Loan currentLoan;
                        using (SqlCommand command = new SqlCommand(selectQuery, connection, transaction))
                        {
                            command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;

                            using (SqlDataReader reader = command.ExecuteReader())
                            {
                                currentLoan = reader.Read() ? ReadLoan(reader) : null;
                            }
                        }

                        if (currentLoan == null)
                            throw new InvalidOperationException("Loan does not exist.");

                        ValidateLoanForDisbursement(currentLoan);
                        EnsureLoanSnapshotMatches(expectedLoanSnapshot, currentLoan);

                        LoanFinancialCalculator financialCalculator =
                            new LoanFinancialCalculator();
                        LoanFinancialCalculator.CalculationResult lockedCalculation =
                            financialCalculator.Calculate(
                                currentLoan.LoanAmount,
                                currentLoan.InterestRate,
                                currentLoan.InterestMethod,
                                currentLoan.InterestType,
                                currentLoan.TermMonths,
                                currentLoan.ServiceCharge ?? 0m);

                        EnsureCalculationMatchesLoan(lockedCalculation, currentLoan);
                        EnsureCalculationsMatch(calculation, lockedCalculation);

                        const string amortizationExistsQuery = @"
                            SELECT CASE WHEN EXISTS
                            (
                                SELECT 1
                                FROM AmortizationEntries WITH (UPDLOCK, HOLDLOCK)
                                WHERE LoanId = @LoanId
                            ) THEN 1 ELSE 0 END;";

                        const string paymentScheduleExistsQuery = @"
                            SELECT CASE WHEN EXISTS
                            (
                                SELECT 1
                                FROM PaymentSchedules WITH (UPDLOCK, HOLDLOCK)
                                WHERE LoanId = @LoanId
                            ) THEN 1 ELSE 0 END;";

                        if (HasRowsForLoan(
                                connection,
                                transaction,
                                amortizationExistsQuery,
                                loanId) ||
                            HasRowsForLoan(
                                connection,
                                transaction,
                                paymentScheduleExistsQuery,
                                loanId))
                        {
                            throw new InvalidOperationException(
                                "Amortization entries or payment schedules already exist for this loan.");
                        }

                        string before = AuditWriter.Release.Snapshot(transaction, loanId);
                        const string updateQuery = @"
                            UPDATE Loans
                            SET LoanStatus = 'Active',
                                DisbursementDate = SYSDATETIME(),
                                DisbursedBy = @DisbursedBy,
                                ReleaseMethod = @ReleaseMethod,
                                DisbursementReference = @DisbursementReference,
                                DisbursementRemarks = @DisbursementRemarks,
                                OutstandingBalance = TotalPayable
                            OUTPUT INSERTED.DisbursementDate
                            WHERE LoanId = @LoanId
                              AND LoanStatus = 'Pending'
                              AND DisbursementDate IS NULL
                              AND DisbursedBy IS NULL
                              AND TotalPayable > 0;";

                        object timestampValue;
                        using (SqlCommand command = new SqlCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                            command.Parameters.Add("@DisbursedBy", SqlDbType.Int).Value = disbursedBy;
                            command.Parameters.Add("@ReleaseMethod", SqlDbType.NVarChar, 30).Value = releaseMethod;
                            command.Parameters.Add("@DisbursementReference", SqlDbType.NVarChar, 100).Value =
                                (object)transactionReference ?? DBNull.Value;
                            command.Parameters.Add("@DisbursementRemarks", SqlDbType.NVarChar, 500).Value =
                                (object)disbursementRemarks ?? DBNull.Value;
                            timestampValue = command.ExecuteScalar();
                        }

                        if (timestampValue == null || timestampValue == DBNull.Value)
                        {
                            string failureMessage = GetDisbursementFailureMessage(
                                connection,
                                transaction,
                                loanId);
                            throw new InvalidOperationException(failureMessage);
                        }

                        DateTime disbursementTimestamp =
                            Convert.ToDateTime(timestampValue);

                        PaymentScheduleCalculator.GenerationResult generatedEntries =
                            new PaymentScheduleCalculator().Generate(
                                currentLoan,
                                lockedCalculation.Installments,
                                disbursementTimestamp);

                        ValidateGeneratedEntries(
                            currentLoan,
                            lockedCalculation,
                            generatedEntries);

                        PaymentSchedule finalSchedule = generatedEntries.PaymentSchedules[
                            generatedEntries.PaymentSchedules.Count - 1];
                        const string updateLoanDatesQuery = @"
                            UPDATE dbo.Loans
                            SET ReleaseDate = @ReleaseDate,
                                MaturityDate = @MaturityDate
                            WHERE LoanId = @LoanId
                              AND LoanStatus = 'Active'
                              AND DisbursementDate = @DisbursementDate;";

                        using (SqlCommand command = new SqlCommand(
                            updateLoanDatesQuery, connection, transaction))
                        {
                            command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                            command.Parameters.Add("@ReleaseDate", SqlDbType.Date).Value =
                                disbursementTimestamp.Date;
                            command.Parameters.Add("@MaturityDate", SqlDbType.Date).Value =
                                finalSchedule.DueDate.Date;
                            command.Parameters.Add("@DisbursementDate", SqlDbType.DateTime2).Value =
                                disbursementTimestamp;

                            if (command.ExecuteNonQuery() != 1)
                            {
                                throw new InvalidOperationException(
                                    "The loan release and maturity dates could not be saved.");
                            }
                        }

                        new AmortizationRepository().InsertMany(
                            connection,
                            transaction,
                            generatedEntries.AmortizationEntries);

                        new PaymentScheduleRepository().InsertMany(
                            connection,
                            transaction,
                            generatedEntries.PaymentSchedules);

                        VerifyPersistedEntries(
                            connection,
                            transaction,
                            currentLoan,
                            lockedCalculation,
                            generatedEntries);

                        AuditWriter.Release.Record(transaction, "Disburse loan", loanId, before, disbursedBy);
                        transaction.Commit();
                        transactionCompleted = true;
                    }
                    catch (Exception originalException)
                    {
                        if (!transactionCompleted)
                        {
                            try
                            {
                                transaction.Rollback();
                            }
                            catch (Exception rollbackException)
                            {
                                originalException.Data["RollbackException"] = rollbackException;
                            }
                        }

                        throw;
                    }
                }
            }
        }

        private static void ValidateLoanForDisbursement(Loan loan)
        {
            if (loan.LoanStatus != "Pending")
            {
                throw new InvalidOperationException(
                    "Only Pending loans can be disbursed. Current status: " +
                    loan.LoanStatus + ".");
            }

            if (loan.DisbursementDate.HasValue || loan.DisbursedBy.HasValue)
            {
                throw new InvalidOperationException(
                    "This loan already has disbursement details and cannot be disbursed again.");
            }

            if (loan.TotalPayable <= 0m)
            {
                throw new InvalidOperationException(
                    "Total payable must be greater than zero before disbursement.");
            }
        }

        private static void EnsureLoanSnapshotMatches(Loan expectedLoan, Loan currentLoan)
        {
            bool matches =
                expectedLoan.LoanId == currentLoan.LoanId &&
                expectedLoan.ApplicationId == currentLoan.ApplicationId &&
                expectedLoan.CustomerId == currentLoan.CustomerId &&
                expectedLoan.LoanAmount == currentLoan.LoanAmount &&
                expectedLoan.InterestRate == currentLoan.InterestRate &&
                string.Equals(expectedLoan.InterestType, currentLoan.InterestType, StringComparison.Ordinal) &&
                string.Equals(expectedLoan.InterestMethod, currentLoan.InterestMethod, StringComparison.Ordinal) &&
                expectedLoan.ServiceCharge == currentLoan.ServiceCharge &&
                expectedLoan.GracePeriodDays == currentLoan.GracePeriodDays &&
                expectedLoan.PenaltyRate == currentLoan.PenaltyRate &&
                expectedLoan.TermMonths == currentLoan.TermMonths &&
                expectedLoan.TotalInterest == currentLoan.TotalInterest &&
                expectedLoan.TotalPayable == currentLoan.TotalPayable &&
                expectedLoan.MonthlyAmortization == currentLoan.MonthlyAmortization &&
                expectedLoan.OutstandingBalance == currentLoan.OutstandingBalance &&
                string.Equals(expectedLoan.LoanStatus, currentLoan.LoanStatus, StringComparison.Ordinal) &&
                expectedLoan.DisbursementDate == currentLoan.DisbursementDate &&
                expectedLoan.DisbursedBy == currentLoan.DisbursedBy &&
                string.Equals(expectedLoan.ReleaseMethod, currentLoan.ReleaseMethod, StringComparison.Ordinal);

            if (!matches)
            {
                throw new InvalidOperationException(
                    "The loan's financial snapshot changed during disbursement. Refresh the loan and try again.");
            }
        }

        private static void EnsureCalculationMatchesLoan(
            LoanFinancialCalculator.CalculationResult calculation,
            Loan loan)
        {
            if (calculation.TotalInterest != loan.TotalInterest ||
                calculation.TotalPayable != loan.TotalPayable ||
                calculation.MonthlyAmortization != loan.MonthlyAmortization)
            {
                throw new InvalidOperationException(
                    "The stored loan totals do not match the financial calculation. Disbursement was cancelled.");
            }
        }

        private static void EnsureCalculationsMatch(
            LoanFinancialCalculator.CalculationResult suppliedCalculation,
            LoanFinancialCalculator.CalculationResult lockedCalculation)
        {
            if (suppliedCalculation.TotalInterest != lockedCalculation.TotalInterest ||
                suppliedCalculation.TotalPayable != lockedCalculation.TotalPayable ||
                suppliedCalculation.MonthlyAmortization != lockedCalculation.MonthlyAmortization ||
                suppliedCalculation.FinalInstallment != lockedCalculation.FinalInstallment ||
                suppliedCalculation.Installments == null ||
                lockedCalculation.Installments == null ||
                suppliedCalculation.Installments.Count != lockedCalculation.Installments.Count)
            {
                throw new InvalidOperationException(
                    "The financial calculation no longer matches the locked loan data. Disbursement was cancelled.");
            }

            for (int index = 0; index < suppliedCalculation.Installments.Count; index++)
            {
                LoanFinancialCalculator.InstallmentBreakdown supplied =
                    suppliedCalculation.Installments[index];
                LoanFinancialCalculator.InstallmentBreakdown locked =
                    lockedCalculation.Installments[index];

                if (supplied == null || locked == null ||
                    supplied.InstallmentNumber != locked.InstallmentNumber ||
                    supplied.BeginningBalance != locked.BeginningBalance ||
                    supplied.PrincipalDue != locked.PrincipalDue ||
                    supplied.InterestDue != locked.InterestDue ||
                    supplied.ServiceChargeDue != locked.ServiceChargeDue ||
                    supplied.TotalDue != locked.TotalDue ||
                    supplied.EndingBalance != locked.EndingBalance)
                {
                    throw new InvalidOperationException(
                        "The installment breakdown no longer matches the locked loan data. Disbursement was cancelled.");
                }
            }
        }

        private static void EnsureApprovedAmountWithinProductLimits(
            SqlConnection connection,
            SqlTransaction transaction,
            int applicationId)
        {
            const string query = @"
                SELECT la.ApprovedAmount, lp.MinimumAmount, lp.MaximumAmount
                FROM LoanApplications la WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN LoanProductTerms lpt WITH (UPDLOCK, HOLDLOCK)
                    ON lpt.LoanProductTermId = la.LoanProductTermId
                INNER JOIN LoanProducts lp WITH (UPDLOCK, HOLDLOCK)
                    ON lp.LoanProductId = lpt.LoanProductId
                WHERE la.ApplicationId = @ApplicationId;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read() || reader["ApprovedAmount"] == DBNull.Value)
                        return;

                    decimal approvedAmount = Convert.ToDecimal(reader["ApprovedAmount"]);
                    decimal minimumAmount = Convert.ToDecimal(reader["MinimumAmount"]);
                    decimal maximumAmount = Convert.ToDecimal(reader["MaximumAmount"]);

                    if (minimumAmount <= 0m || maximumAmount < minimumAmount)
                    {
                        throw new InvalidOperationException(
                            "The selected loan product has invalid minimum and maximum amount limits.");
                    }

                    if (approvedAmount < minimumAmount || approvedAmount > maximumAmount)
                    {
                        throw new InvalidOperationException(
                            "Approved amount must be between ₱" + minimumAmount.ToString("N2") +
                            " and ₱" + maximumAmount.ToString("N2") +
                            " for the selected loan product.");
                    }
                }
            }
        }

        private static bool HasRowsForLoan(
            SqlConnection connection,
            SqlTransaction transaction,
            string query,
            int loanId)
        {
            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                return Convert.ToInt32(command.ExecuteScalar()) == 1;
            }
        }

        private static void ValidateGeneratedEntries(
            Loan loan,
            LoanFinancialCalculator.CalculationResult calculation,
            PaymentScheduleCalculator.GenerationResult generatedEntries)
        {
            if (generatedEntries == null ||
                generatedEntries.PaymentSchedules == null ||
                generatedEntries.AmortizationEntries == null ||
                generatedEntries.PaymentSchedules.Count != loan.TermMonths ||
                generatedEntries.AmortizationEntries.Count != loan.TermMonths)
            {
                throw new InvalidOperationException(
                    "Schedule generation did not produce exactly one record per loan installment.");
            }

            decimal schedulePrincipal = 0m;
            decimal scheduleInterest = 0m;
            decimal scheduleServiceCharge = 0m;
            decimal scheduleTotal = 0m;
            decimal amortizationPrincipal = 0m;
            decimal amortizationInterest = 0m;

            for (int index = 0; index < loan.TermMonths; index++)
            {
                PaymentSchedule schedule = generatedEntries.PaymentSchedules[index];
                AmortizationEntry entry = generatedEntries.AmortizationEntries[index];
                int installmentNumber = index + 1;

                if (schedule == null || entry == null ||
                    schedule.LoanId != loan.LoanId ||
                    entry.LoanId != loan.LoanId ||
                    schedule.InstallmentNumber != installmentNumber ||
                    entry.InstallmentNumber != installmentNumber ||
                    schedule.TotalDue != schedule.PrincipalDue +
                                         schedule.InterestDue +
                                         schedule.ServiceChargeDue ||
                    entry.PrincipalAmount != schedule.PrincipalDue ||
                    entry.InterestAmount != schedule.InterestDue)
                {
                    throw new InvalidOperationException(
                        "Generated schedule records do not match the calculated installments.");
                }

                schedulePrincipal += schedule.PrincipalDue;
                scheduleInterest += schedule.InterestDue;
                scheduleServiceCharge += schedule.ServiceChargeDue;
                scheduleTotal += schedule.TotalDue;
                amortizationPrincipal += entry.PrincipalAmount;
                amortizationInterest += entry.InterestAmount;
            }

            AmortizationEntry finalEntry =
                generatedEntries.AmortizationEntries[loan.TermMonths - 1];

            if (schedulePrincipal != loan.LoanAmount ||
                scheduleInterest != calculation.TotalInterest ||
                scheduleServiceCharge != (loan.ServiceCharge ?? 0m) ||
                scheduleTotal != calculation.TotalPayable ||
                amortizationPrincipal != loan.LoanAmount ||
                amortizationInterest != calculation.TotalInterest ||
                finalEntry.EndingBalance != 0m)
            {
                throw new InvalidOperationException(
                    "Generated schedule totals do not reconcile with the loan's financial snapshot.");
            }
        }

        private static void VerifyPersistedEntries(
            SqlConnection connection,
            SqlTransaction transaction,
            Loan loan,
            LoanFinancialCalculator.CalculationResult calculation,
            PaymentScheduleCalculator.GenerationResult expectedEntries)
        {
            if (expectedEntries == null ||
                expectedEntries.AmortizationEntries == null ||
                expectedEntries.PaymentSchedules == null ||
                expectedEntries.AmortizationEntries.Count != loan.TermMonths ||
                expectedEntries.PaymentSchedules.Count != loan.TermMonths)
            {
                throw new InvalidOperationException(
                    "Expected schedule data does not contain exactly one record per loan installment.");
            }

            const string amortizationQuery = @"
                SELECT
                    LoanId,
                    InstallmentNumber,
                    PaymentDate,
                    BeginningBalance,
                    PrincipalAmount,
                    InterestAmount,
                    EndingBalance
                FROM AmortizationEntries
                WHERE LoanId = @LoanId
                ORDER BY InstallmentNumber ASC;";

            int amortizationCount = 0;
            decimal amortizationPrincipal = 0m;
            decimal amortizationInterest = 0m;
            decimal finalEndingBalance = -1m;

            using (SqlCommand command = new SqlCommand(amortizationQuery, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loan.LoanId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (amortizationCount >= expectedEntries.AmortizationEntries.Count)
                        {
                            throw new InvalidOperationException(
                                "Persisted amortization entries contain unexpected additional records.");
                        }

                        AmortizationEntry expected =
                            expectedEntries.AmortizationEntries[amortizationCount];

                        if (Convert.ToInt32(reader["LoanId"]) != expected.LoanId ||
                            Convert.ToInt32(reader["InstallmentNumber"]) != expected.InstallmentNumber ||
                            Convert.ToDateTime(reader["PaymentDate"]).Date != expected.PaymentDate.Date ||
                            Convert.ToDecimal(reader["BeginningBalance"]) != expected.BeginningBalance ||
                            Convert.ToDecimal(reader["PrincipalAmount"]) != expected.PrincipalAmount ||
                            Convert.ToDecimal(reader["InterestAmount"]) != expected.InterestAmount ||
                            Convert.ToDecimal(reader["EndingBalance"]) != expected.EndingBalance)
                        {
                            throw new InvalidOperationException(
                                "Persisted amortization entry does not match its expected installment data.");
                        }

                        amortizationPrincipal += Convert.ToDecimal(reader["PrincipalAmount"]);
                        amortizationInterest += Convert.ToDecimal(reader["InterestAmount"]);
                        finalEndingBalance = Convert.ToDecimal(reader["EndingBalance"]);
                        amortizationCount++;
                    }
                }
            }

            if (amortizationCount != loan.TermMonths ||
                amortizationPrincipal != loan.LoanAmount ||
                amortizationInterest != calculation.TotalInterest ||
                finalEndingBalance != 0m)
            {
                throw new InvalidOperationException(
                    "Persisted amortization entries do not match the loan's expected installments and totals.");
            }

            const string paymentScheduleQuery = @"
                SELECT
                    LoanId,
                    InstallmentNumber,
                    DueDate,
                    PrincipalDue,
                    InterestDue,
                    ServiceChargeDue,
                    TotalDue
                FROM PaymentSchedules
                WHERE LoanId = @LoanId
                ORDER BY InstallmentNumber ASC;";

            int paymentScheduleCount = 0;
            decimal schedulePrincipal = 0m;
            decimal scheduleInterest = 0m;
            decimal scheduleServiceCharge = 0m;
            decimal scheduleTotal = 0m;

            using (SqlCommand command = new SqlCommand(paymentScheduleQuery, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loan.LoanId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        if (paymentScheduleCount >= expectedEntries.PaymentSchedules.Count)
                        {
                            throw new InvalidOperationException(
                                "Persisted payment schedules contain unexpected additional records.");
                        }

                        PaymentSchedule expected =
                            expectedEntries.PaymentSchedules[paymentScheduleCount];

                        if (Convert.ToInt32(reader["LoanId"]) != expected.LoanId ||
                            Convert.ToInt32(reader["InstallmentNumber"]) != expected.InstallmentNumber ||
                            Convert.ToDateTime(reader["DueDate"]).Date != expected.DueDate.Date ||
                            Convert.ToDecimal(reader["PrincipalDue"]) != expected.PrincipalDue ||
                            Convert.ToDecimal(reader["InterestDue"]) != expected.InterestDue ||
                            Convert.ToDecimal(reader["ServiceChargeDue"]) != expected.ServiceChargeDue ||
                            Convert.ToDecimal(reader["TotalDue"]) != expected.TotalDue)
                        {
                            throw new InvalidOperationException(
                                "Persisted payment schedule does not match its expected installment data.");
                        }

                        schedulePrincipal += Convert.ToDecimal(reader["PrincipalDue"]);
                        scheduleInterest += Convert.ToDecimal(reader["InterestDue"]);
                        scheduleServiceCharge += Convert.ToDecimal(reader["ServiceChargeDue"]);
                        scheduleTotal += Convert.ToDecimal(reader["TotalDue"]);
                        paymentScheduleCount++;
                    }
                }
            }

            if (paymentScheduleCount != loan.TermMonths ||
                schedulePrincipal != loan.LoanAmount ||
                scheduleInterest != calculation.TotalInterest ||
                scheduleServiceCharge != (loan.ServiceCharge ?? 0m) ||
                scheduleTotal != calculation.TotalPayable)
            {
                throw new InvalidOperationException(
                    "Persisted payment schedules do not match the loan's expected installments and totals.");
            }
        }

        private static string GetDisbursementFailureMessage(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId)
        {
            const string query = @"
                SELECT LoanStatus, TotalPayable, DisbursementDate, DisbursedBy
                FROM Loans WITH (UPDLOCK, HOLDLOCK)
                WHERE LoanId = @LoanId;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return "Loan does not exist.";

                    string loanStatus = reader["LoanStatus"].ToString();
                    decimal totalPayable = Convert.ToDecimal(reader["TotalPayable"]);
                    bool hasDisbursementDate = reader["DisbursementDate"] != DBNull.Value;
                    bool hasDisbursedBy = reader["DisbursedBy"] != DBNull.Value;

                    if (loanStatus != "Pending")
                    {
                        return "Only Pending loans can be disbursed. Current status: " +
                               loanStatus + ".";
                    }

                    if (hasDisbursementDate || hasDisbursedBy)
                    {
                        return "This loan already has disbursement details and cannot be disbursed again.";
                    }

                    if (totalPayable <= 0m)
                    {
                        return "Total payable must be greater than zero before disbursement.";
                    }

                    return "The loan could not be disbursed. Refresh the loan and try again.";
                }
            }
        }

        private static void AddDecimalParameter(
            SqlCommand command,
            string parameterName,
            decimal value,
            byte precision,
            byte scale)
        {
            SqlParameter parameter = command.Parameters.Add(parameterName, SqlDbType.Decimal);
            parameter.Precision = precision;
            parameter.Scale = scale;
            parameter.Value = value;
        }

        public Loan GetById(int loanId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + LoanSelectColumns + " FROM Loans WHERE LoanId = @LoanId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? ReadLoan(reader) : null;
                    }
                }
            }
        }

        public Loan GetByIdForUpdate(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }

            if (loanId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(loanId), "Loan ID must be greater than zero.");
            }

            string query = "SELECT " + LoanSelectColumns + @"
                FROM dbo.Loans WITH (UPDLOCK, HOLDLOCK)
                WHERE LoanId = @LoanId;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    return reader.Read() ? ReadLoan(reader) : null;
                }
            }
        }

        public int ApplyPaymentToOutstandingBalance(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId,
            decimal scheduledPaymentAmount,
            decimal outstandingPenaltyBalance)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }

            if (loanId <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(loanId), "Loan ID must be greater than zero.");
            }

            if (scheduledPaymentAmount < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(scheduledPaymentAmount), "Scheduled payment amount cannot be negative.");
            }

            if (outstandingPenaltyBalance < 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(outstandingPenaltyBalance), "Outstanding penalty balance cannot be negative.");
            }

            int scheduledDecimalScale = (decimal.GetBits(scheduledPaymentAmount)[3] >> 16) & 0xFF;
            int penaltyDecimalScale = (decimal.GetBits(outstandingPenaltyBalance)[3] >> 16) & 0xFF;
            if (scheduledDecimalScale > 2 || penaltyDecimalScale > 2)
            {
                throw new ArgumentException(
                    "Payment and penalty balances cannot have more than two decimal places.");
            }

            const string query = @"
                UPDATE dbo.Loans
                SET OutstandingBalance = OutstandingBalance - @ScheduledPaymentAmount,
                    LoanStatus = CASE
                        WHEN OutstandingBalance = @ScheduledPaymentAmount
                         AND @OutstandingPenaltyBalance = 0 THEN 'Fully Paid'
                        WHEN EXISTS
                        (
                            SELECT 1
                            FROM dbo.PaymentSchedules AS ps
                            WHERE ps.LoanId = dbo.Loans.LoanId
                              AND ps.DueDate < CONVERT(date, GETDATE())
                              AND ps.AmountPaid < ps.TotalDue
                        ) THEN 'Overdue'
                        ELSE 'Active'
                    END,
                    FullyPaidDate = CASE
                        WHEN OutstandingBalance = @ScheduledPaymentAmount
                         AND @OutstandingPenaltyBalance = 0 THEN COALESCE(FullyPaidDate, SYSDATETIME())
                        ELSE NULL
                    END
                WHERE LoanId = @LoanId
                  AND LoanStatus IN ('Active', 'Overdue', 'Fully Paid')
                  AND OutstandingBalance >= @ScheduledPaymentAmount;";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int).Value = loanId;
                AddDecimalParameter(command, "@ScheduledPaymentAmount", scheduledPaymentAmount, 18, 2);
                AddDecimalParameter(command, "@OutstandingPenaltyBalance", outstandingPenaltyBalance, 18, 2);

                int affectedRows = command.ExecuteNonQuery();
                if (affectedRows != 1)
                {
                    throw new InvalidOperationException(
                        "The loan balance was not updated. Its status or outstanding schedule balance may have changed.");
                }

                return affectedRows;
            }
        }

        public Loan GetByApplicationId(int applicationId)
        {
            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + LoanSelectColumns + " FROM Loans WHERE ApplicationId = @ApplicationId;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ApplicationId", SqlDbType.Int).Value = applicationId;
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        return reader.Read() ? ReadLoan(reader) : null;
                    }
                }
            }
        }

        public List<Loan> GetAll()
        {
            List<Loan> loans = new List<Loan>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + LoanSelectColumns + " FROM Loans ORDER BY LoanId DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loans.Add(ReadLoan(reader));
                        }
                    }
                }
            }

            return loans;
        }

        public List<Loan> GetByCustomerId(int customerId)
        {
            List<Loan> loans = new List<Loan>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + LoanSelectColumns + @"
            FROM Loans
            WHERE CustomerId = @CustomerId
            ORDER BY LoanId DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@CustomerId", SqlDbType.Int)
                        .Value = customerId;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loans.Add(ReadLoan(reader));
                        }
                    }
                }
            }

            return loans;
        }
        public int GetActiveLoanCount()
        {
            const string query = "SELECT COUNT(*) FROM dbo.Loans WHERE LoanStatus = 'Active';";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public int GetOverdueLoanCount()
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.Loans AS l
                WHERE l.LoanStatus IN ('Active', 'Overdue')
                  AND l.OutstandingBalance > 0
                  AND EXISTS
                  (
                      SELECT 1
                      FROM dbo.PaymentSchedules AS ps
                      WHERE ps.LoanId = l.LoanId
                        AND ps.DueDate < CONVERT(date, GETDATE())
                        AND ps.AmountPaid < ps.TotalDue
                  );";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<OverdueLoanRecord> GetOverdueLoanPreview()
        {
            const string query = @"
                SELECT TOP (5)
                    COALESCE(
                        NULLIF(LTRIM(RTRIM(c.Fullname)), ''),
                        'Unavailable') AS BorrowerFullName,
                    SUM(CAST(ps.TotalDue - ps.AmountPaid AS decimal(38, 2))) AS OverdueAmount,
                    DATEDIFF(
                        day,
                        MIN(CONVERT(date, ps.DueDate)),
                        CONVERT(date, GETDATE())) AS DaysLate
                FROM dbo.Loans AS l
                INNER JOIN dbo.PaymentSchedules AS ps
                    ON ps.LoanId = l.LoanId
                LEFT JOIN dbo.Customers AS c
                    ON c.CustomerId = l.CustomerId
                WHERE l.LoanStatus IN ('Active', 'Overdue')
                  AND l.OutstandingBalance > 0
                  AND ps.DueDate < CONVERT(date, GETDATE())
                  AND ps.AmountPaid < ps.TotalDue
                GROUP BY l.LoanId, c.Fullname
                ORDER BY DaysLate DESC, l.LoanId ASC;";

            List<OverdueLoanRecord> records = new List<OverdueLoanRecord>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new OverdueLoanRecord
                        {
                            BorrowerFullName = reader["BorrowerFullName"] == DBNull.Value
                                ? "Unavailable"
                                : Convert.ToString(reader["BorrowerFullName"]),
                            OverdueAmount = Convert.ToDecimal(reader["OverdueAmount"]),
                            DaysLate = Convert.ToInt32(reader["DaysLate"])
                        });
                    }
                }
            }

            return records;
        }

        public decimal GetTotalDisbursedAmount()
        {
            const string query = @"
                SELECT COALESCE(
                    SUM(CAST(LoanAmount AS decimal(38, 2))),
                    CAST(0 AS decimal(38, 2)))
                FROM dbo.Loans
                WHERE DisbursementDate IS NOT NULL
                  AND DisbursedBy IS NOT NULL
                  AND LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid');";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        public Dictionary<DateTime, decimal> GetMonthlyDisbursementTotals(
            DateTime startDate,
            DateTime endDateExclusive)
        {
            if (startDate.Date >= endDateExclusive.Date)
            {
                throw new ArgumentException(
                    "The end date must be later than the start date.",
                    nameof(endDateExclusive));
            }

            const string query = @"
                SELECT
                    YEAR(DisbursementDate) AS ReportYear,
                    MONTH(DisbursementDate) AS ReportMonth,
                    SUM(CAST(LoanAmount AS decimal(38, 2))) AS Amount
                FROM dbo.Loans
                WHERE DisbursementDate >= @StartDate
                  AND DisbursementDate < @EndDateExclusive
                  AND DisbursementDate IS NOT NULL
                  AND DisbursedBy IS NOT NULL
                  AND LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                GROUP BY YEAR(DisbursementDate), MONTH(DisbursementDate)
                ORDER BY ReportYear, ReportMonth;";

            Dictionary<DateTime, decimal> totals = new Dictionary<DateTime, decimal>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate.Date;
                command.Parameters.Add("@EndDateExclusive", SqlDbType.Date).Value = endDateExclusive.Date;
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime month = new DateTime(
                            reader.GetInt32(0),
                            reader.GetInt32(1),
                            1);
                        totals.Add(month, reader.GetDecimal(2));
                    }
                }
            }

            return totals;
        }

        public LoanPortfolioStatusSummary GetPortfolioStatusSummary()
        {
            const string query = @"
                WITH EligibleLoans AS
                (
                    SELECT
                        LoanId,
                        LoanStatus,
                        OutstandingBalance,
                        DisbursementDate,
                        DisbursedBy
                    FROM dbo.Loans
                    WHERE DisbursementDate IS NOT NULL
                      AND DisbursedBy IS NOT NULL
                      AND LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                ),
                ScheduleSummary AS
                (
                    SELECT
                        ps.LoanId,
                        COUNT(*) AS ScheduleCount,
                        MAX(CASE
                            WHEN ps.DueDate < CONVERT(date, GETDATE())
                             AND ps.AmountPaid < ps.TotalDue THEN 1
                            ELSE 0
                        END) AS HasUnsettledPastDueInstallment,
                        MAX(CASE
                            WHEN ps.TotalDue < 0
                              OR ps.AmountPaid < 0
                              OR ps.AmountPaid > ps.TotalDue THEN 1
                            ELSE 0
                        END) AS HasInvalidScheduleBalance
                    FROM dbo.PaymentSchedules AS ps
                    INNER JOIN EligibleLoans AS e
                        ON e.LoanId = ps.LoanId
                    GROUP BY ps.LoanId
                ),
                LoanFacts AS
                (
                    SELECT
                        e.LoanId,
                        e.LoanStatus,
                        e.OutstandingBalance,
                        e.DisbursementDate,
                        e.DisbursedBy,
                        COALESCE(s.ScheduleCount, 0) AS ScheduleCount,
                        COALESCE(s.HasUnsettledPastDueInstallment, 0) AS HasUnsettledPastDueInstallment,
                        COALESCE(s.HasInvalidScheduleBalance, 0) AS HasInvalidScheduleBalance
                    FROM EligibleLoans AS e
                    LEFT JOIN ScheduleSummary AS s
                        ON s.LoanId = e.LoanId
                ),
                ClassifiedLoans AS
                (
                    SELECT
                        CASE
                            WHEN LoanStatus = 'Fully Paid' THEN 'Fully Paid'
                            WHEN LoanStatus = 'Defaulted' THEN 'Defaulted'
                            WHEN LoanStatus IN ('Active', 'Overdue')
                             AND OutstandingBalance > 0
                             AND HasUnsettledPastDueInstallment = 1 THEN 'Overdue'
                            WHEN LoanStatus = 'Active'
                             AND OutstandingBalance > 0
                             AND ScheduleCount > 0
                             AND HasUnsettledPastDueInstallment = 0
                             AND HasInvalidScheduleBalance = 0 THEN 'Current'
                            ELSE 'Unclassified'
                        END AS Category
                    FROM LoanFacts
                ),
                PortfolioCounts AS
                (
                    SELECT
                        COUNT(*) AS TotalDisbursedLoanCount,
                        COALESCE(SUM(CASE WHEN Category = 'Current' THEN 1 ELSE 0 END), 0) AS CurrentLoanCount,
                        COALESCE(SUM(CASE WHEN Category = 'Overdue' THEN 1 ELSE 0 END), 0) AS OverdueLoanCount,
                        COALESCE(SUM(CASE WHEN Category = 'Fully Paid' THEN 1 ELSE 0 END), 0) AS FullyPaidLoanCount,
                        COALESCE(SUM(CASE WHEN Category = 'Defaulted' THEN 1 ELSE 0 END), 0) AS DefaultedLoanCount,
                        COALESCE(SUM(CASE WHEN Category = 'Unclassified' THEN 1 ELSE 0 END), 0) AS UnclassifiedLoanCount
                    FROM ClassifiedLoans
                ),
                DisbursementDataIssues AS
                (
                    SELECT
                        COALESCE(SUM(CASE
                            WHEN (DisbursementDate IS NULL AND DisbursedBy IS NOT NULL)
                              OR (DisbursementDate IS NOT NULL AND DisbursedBy IS NULL)
                            THEN 1 ELSE 0
                        END), 0) AS IncompleteDisbursementMarkerCount,
                        COALESCE(SUM(CASE
                            WHEN DisbursementDate IS NOT NULL
                             AND DisbursedBy IS NOT NULL
                             AND (LoanStatus IS NULL
                               OR LoanStatus NOT IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid'))
                            THEN 1 ELSE 0
                        END), 0) AS UnsupportedDisbursementStatusCount
                    FROM dbo.Loans
                )
                SELECT
                    p.TotalDisbursedLoanCount,
                    p.CurrentLoanCount,
                    p.OverdueLoanCount,
                    p.FullyPaidLoanCount,
                    p.DefaultedLoanCount,
                    p.UnclassifiedLoanCount,
                    d.IncompleteDisbursementMarkerCount,
                    d.UnsupportedDisbursementStatusCount
                FROM PortfolioCounts AS p
                CROSS JOIN DisbursementDataIssues AS d;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        throw new InvalidOperationException(
                            "The portfolio status summary could not be retrieved.");
                    }

                    return new LoanPortfolioStatusSummary
                    {
                        TotalDisbursedLoanCount = Convert.ToInt32(reader[0]),
                        CurrentLoanCount = Convert.ToInt32(reader[1]),
                        OverdueLoanCount = Convert.ToInt32(reader[2]),
                        FullyPaidLoanCount = Convert.ToInt32(reader[3]),
                        DefaultedLoanCount = Convert.ToInt32(reader[4]),
                        UnclassifiedLoanCount = Convert.ToInt32(reader[5]),
                        IncompleteDisbursementMarkerCount = Convert.ToInt32(reader[6]),
                        UnsupportedDisbursementStatusCount = Convert.ToInt32(reader[7])
                    };
                }
            }
        }

        public decimal GetOutstandingPrincipal()
        {
            const string query = @"
                WITH PrincipalPaidByLoan AS
                (
                    SELECT
                        LoanId,
                        SUM(CAST(PrincipalPaid AS decimal(38, 2))) AS PrincipalPaid
                    FROM dbo.Payments
                    GROUP BY LoanId
                )
                SELECT COALESCE(
                    SUM(CAST(l.LoanAmount - COALESCE(p.PrincipalPaid, 0) AS decimal(38, 2))),
                    CAST(0 AS decimal(38, 2)))
                FROM dbo.Loans AS l
                LEFT JOIN PrincipalPaidByLoan AS p
                    ON p.LoanId = l.LoanId
                WHERE l.DisbursementDate IS NOT NULL
                  AND l.DisbursedBy IS NOT NULL
                  AND l.LoanStatus IN ('Active', 'Overdue', 'Defaulted');";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToDecimal(command.ExecuteScalar());
            }
        }

        public int GetPendingLoanCount()
        {
            const string query = "SELECT COUNT(*) FROM dbo.Loans WHERE LoanStatus = 'Pending';";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public int GetPaymentsDueTodayLoanCount()
        {
            const string query = @"
                SELECT COUNT(*)
                FROM dbo.Loans AS l
                WHERE l.LoanStatus = 'Active'
                  AND l.OutstandingBalance > 0
                  AND EXISTS
                  (
                      SELECT 1
                      FROM dbo.PaymentSchedules AS ps
                      WHERE ps.LoanId = l.LoanId
                        AND ps.DueDate = CONVERT(date, GETDATE())
                        AND ps.AmountPaid < ps.TotalDue
                  );";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        public List<Loan> GetPendingLoans()
        {
            List<Loan> loans = new List<Loan>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = "SELECT " + LoanSelectColumns + " FROM Loans WHERE LoanStatus = 'Pending' ORDER BY LoanId DESC;";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            loans.Add(ReadLoan(reader));
                        }
                    }
                }
            }

            return loans;
        }

        public List<Loan> GetDisbursedLoans()
        {
            List<Loan> loans = new List<Loan>();

            const string query = @"
                SELECT " + LoanSelectColumns + @"
                FROM dbo.Loans
                WHERE DisbursementDate IS NOT NULL
                  AND DisbursedBy IS NOT NULL
                  AND LoanStatus IN ('Active', 'Overdue', 'Defaulted', 'Fully Paid')
                ORDER BY DisbursementDate DESC, LoanId DESC;";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        loans.Add(ReadLoan(reader));
                    }
                }
            }

            return loans;
        }

        public DateTime GetDatabaseCurrentDateTime()
        {
            const string query = "SELECT SYSDATETIME();";

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return Convert.ToDateTime(command.ExecuteScalar());
            }
        }

        private Loan ReadLoan(SqlDataReader reader)
        {
            return new Loan
            {
                LoanId = Convert.ToInt32(reader["LoanId"]),
                ApplicationId = Convert.ToInt32(reader["ApplicationId"]),
                CustomerId = Convert.ToInt32(reader["CustomerId"]),
                LoanAmount = Convert.ToDecimal(reader["LoanAmount"]),
                InterestRate = Convert.ToDecimal(reader["InterestRate"]),
                InterestType = reader["InterestType"] == DBNull.Value ? null : reader["InterestType"].ToString(),
                InterestMethod = reader["InterestMethod"].ToString(),
                ServiceCharge = reader["ServiceCharge"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["ServiceCharge"]),
                GracePeriodDays = reader["GracePeriodDays"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["GracePeriodDays"]),
                PenaltyRate = reader["PenaltyRate"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["PenaltyRate"]),
                TermMonths = Convert.ToInt32(reader["TermMonths"]),
                ReleaseDate = reader["ReleaseDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ReleaseDate"]),
                MaturityDate = reader["MaturityDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["MaturityDate"]),
                LoanStatus = reader["LoanStatus"].ToString(),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                TotalInterest = Convert.ToDecimal(reader["TotalInterest"]),
                TotalPayable = Convert.ToDecimal(reader["TotalPayable"]),
                MonthlyAmortization = Convert.ToDecimal(reader["MonthlyAmortization"]),
                OutstandingBalance = Convert.ToDecimal(reader["OutstandingBalance"]),
                DisbursementDate = reader["DisbursementDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["DisbursementDate"]),
                FullyPaidDate = reader["FullyPaidDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["FullyPaidDate"]),
                Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString(),
                DisbursedBy = reader["DisbursedBy"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["DisbursedBy"]),
                ReleaseMethod = reader["ReleaseMethod"] as string,
                DisbursementReference = reader["DisbursementReference"] as string,
                DisbursementRemarks = reader["DisbursementRemarks"] as string
            };
        }
    }
}
