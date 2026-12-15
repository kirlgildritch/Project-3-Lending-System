using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using Microsoft.Data.SqlClient;
using LendingSystem.Calculators;
using LendingSystem.Data;
using LendingSystem.Managers;
using LendingSystem.Models;

namespace LendingSystem.Services
{
    public class PenaltyJobRunner
    {
        private const string MutexName = @"Global\LendingSystem.PenaltyJob";

        private readonly PenaltyRepository _penaltyRepository;
        private readonly LoanRepository _loanRepository;
        private readonly PenaltyManager _penaltyManager;
        private readonly PenaltyJobLogger _logger;

        public PenaltyJobRunner()
            : this(
                new PenaltyRepository(),
                new LoanRepository(),
                new PenaltyManager(new PenaltyCalculator()),
                new PenaltyJobLogger())
        {
        }

        public PenaltyJobRunner(
            PenaltyRepository penaltyRepository,
            LoanRepository loanRepository,
            PenaltyManager penaltyManager,
            PenaltyJobLogger logger)
        {
            _penaltyRepository = penaltyRepository
                ?? throw new ArgumentNullException(nameof(penaltyRepository));
            _loanRepository = loanRepository
                ?? throw new ArgumentNullException(nameof(loanRepository));
            _penaltyManager = penaltyManager
                ?? throw new ArgumentNullException(nameof(penaltyManager));
            _logger = logger
                ?? throw new ArgumentNullException(nameof(logger));
        }

        public int Run()
        {
            bool ownsMutex = false;
            Mutex mutex = null;
            int exitCode = 2;
            try
            {
                mutex = new Mutex(false, MutexName);
                try
                {
                    ownsMutex = mutex.WaitOne(0);
                }
                catch (AbandonedMutexException)
                {
                    // An abandoned mutex is acquired by this thread. Continue safely;
                    // database transactions and the unique index provide idempotency.
                    ownsMutex = true;
                }

                if (!ownsMutex)
                {
                    exitCode = 3;
                }
                else
                {
                    RunTotals totals = new RunTotals();
                    Log(() => _logger.LogJobStarted());

                    List<int> loanIds;
                    using (SqlConnection candidateConnection = DatabaseConnection.GetConnection())
                    {
                        candidateConnection.Open();
                        loanIds = _penaltyRepository.GetPenaltyEligibleLoanIds(candidateConnection);
                    }

                    totals.CandidateLoans = loanIds.Count;
                    DateTime assessmentThroughDate = DateTime.Today;

                    foreach (int loanId in loanIds)
                    {
                        List<PenaltyAssessment> createdAssessments;
                        bool loanSkipped;
                        try
                        {
                            createdAssessments = ProcessLoan(
                                loanId, assessmentThroughDate, totals, out loanSkipped);
                            if (!loanSkipped)
                                totals.LoansProcessed++;
                        }
                        catch (JobLoggingException)
                        {
                            throw;
                        }
                        catch (Exception ex)
                        {
                            totals.LoanFailures++;
                            Log(() => _logger.LogLoanProcessingFailure(loanId, ex));
                            continue;
                        }

                        foreach (PenaltyAssessment assessment in createdAssessments)
                        {
                            Log(() => _logger.LogPenaltyAssessmentCreated(assessment));
                            totals.AssessmentsCreated++;
                        }
                    }

                    string summary =
                        "candidateLoans=" + totals.CandidateLoans +
                        " loansProcessed=" + totals.LoansProcessed +
                        " loanFailures=" + totals.LoanFailures +
                        " schedulesSkipped=" + totals.SchedulesSkipped +
                        " loansSkipped=" + totals.LoansSkipped +
                        " assessmentsCreated=" + totals.AssessmentsCreated;
                    Log(() => _logger.LogJobCompleted(summary));

                    exitCode = totals.LoanFailures == 0 ? 0 : 1;
                }
            }
            catch (Exception ex)
            {
                TryLogFatal(ex);
                exitCode = 2;
            }
            finally
            {
                if (ownsMutex && mutex != null)
                {
                    try
                    {
                        mutex.ReleaseMutex();
                    }
                    catch (Exception ex)
                    {
                        TryLogFatal(ex);
                        exitCode = 2;
                    }
                }

                if (mutex != null)
                {
                    try
                    {
                        mutex.Dispose();
                    }
                    catch (Exception ex)
                    {
                        TryLogFatal(ex);
                        exitCode = 2;
                    }
                }
            }

            return exitCode;
        }

        private List<PenaltyAssessment> ProcessLoan(
            int loanId,
            DateTime assessmentThroughDate,
            RunTotals totals,
            out bool loanSkipped)
        {
            loanSkipped = false;
            List<PenaltyAssessment> createdAssessments = new List<PenaltyAssessment>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    bool transactionCompleted = false;
                    try
                    {
                        Loan loan = _loanRepository.GetByIdForUpdate(
                            connection, transaction, loanId);

                        if (loan == null || !IsPenaltyEligible(loan.LoanStatus))
                        {
                            transaction.Commit();
                            transactionCompleted = true;
                            totals.LoansSkipped++;
                            loanSkipped = true;
                            Log(() => _logger.LogLoanSkipped(
                                loanId, loan == null
                                    ? "Loan no longer exists."
                                    : "Loan is no longer eligible for penalty assessment."));
                            return createdAssessments;
                        }

                        if (!loan.PenaltyRate.HasValue || loan.PenaltyRate.Value < 0m ||
                            !loan.GracePeriodDays.HasValue || loan.GracePeriodDays.Value < 0)
                        {
                            transaction.Commit();
                            transactionCompleted = true;
                            totals.LoansSkipped++;
                            loanSkipped = true;
                            Log(() => _logger.LogLoanSkipped(
                                loanId, "PenaltyRate or GracePeriodDays is missing or negative."));
                            return createdAssessments;
                        }

                        List<PaymentSchedule> schedules =
                            _penaltyRepository.GetSchedulesByLoanId(connection, transaction, loanId);
                        if (schedules.Count == 0)
                        {
                            transaction.Commit();
                            transactionCompleted = true;
                            totals.LoansSkipped++;
                            loanSkipped = true;
                            Log(() => _logger.LogLoanSkipped(loanId, "Loan has no payment schedules."));
                            return createdAssessments;
                        }

                        List<PenaltyAllocationHistoryItem> allocationHistory =
                            _penaltyRepository.GetAllocationHistoryByLoanId(
                                connection, transaction, loanId);

                        foreach (PaymentSchedule schedule in schedules)
                        {
                            List<PenaltyAllocationHistoryItem> scheduleHistory =
                                new List<PenaltyAllocationHistoryItem>();
                            foreach (PenaltyAllocationHistoryItem historyItem in allocationHistory)
                            {
                                if (historyItem.ScheduleId == schedule.ScheduleId)
                                    scheduleHistory.Add(historyItem);
                            }

                            List<Penalty> existingPenalties =
                                _penaltyRepository.GetByScheduleId(
                                    connection, transaction, schedule.ScheduleId);

                            IReadOnlyList<PenaltyAssessment> newAssessments;
                            try
                            {
                                newAssessments = _penaltyManager.GetNewAssessments(
                                    loan,
                                    schedule,
                                    scheduleHistory,
                                    existingPenalties,
                                    assessmentThroughDate);
                            }
                            catch (ArgumentException ex)
                            {
                                Log(() => _logger.LogLoanSkipped(
                                    loanId, ex.Message, schedule.ScheduleId));
                                totals.SchedulesSkipped++;
                                continue;
                            }
                            catch (InvalidOperationException ex)
                            {
                                Log(() => _logger.LogLoanSkipped(
                                    loanId, ex.Message, schedule.ScheduleId));
                                totals.SchedulesSkipped++;
                                continue;
                            }
                            catch (OverflowException ex)
                            {
                                Log(() => _logger.LogLoanSkipped(
                                    loanId, ex.Message, schedule.ScheduleId));
                                totals.SchedulesSkipped++;
                                continue;
                            }

                            foreach (PenaltyAssessment assessment in newAssessments)
                            {
                                Penalty penalty = new Penalty
                                {
                                    LoanId = assessment.LoanId,
                                    ScheduleId = assessment.ScheduleId,
                                    PenaltyAmount = assessment.PenaltyAmount,
                                    PenaltyDate = assessment.PenaltyDate,
                                    IsPaid = false,
                                    PaidDate = null,
                                    Remarks = null
                                };

                                int penaltyId = _penaltyRepository.Insert(
                                    connection, transaction, penalty);
                                if (penaltyId <= 0)
                                {
                                    throw new InvalidOperationException(
                                        "The penalty repository returned an invalid PenaltyId.");
                                }
                                createdAssessments.Add(assessment);
                            }
                        }

                        transaction.Commit();
                        transactionCompleted = true;
                        return createdAssessments;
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

        private static bool IsPenaltyEligible(string loanStatus)
        {
            return string.Equals(loanStatus, "Active", StringComparison.Ordinal) ||
                   string.Equals(loanStatus, "Overdue", StringComparison.Ordinal);
        }

        private void Log(Action logAction)
        {
            try
            {
                logAction();
            }
            catch (Exception ex)
            {
                throw new JobLoggingException("Penalty job logging failed.", ex);
            }
        }

        private void TryLogFatal(Exception exception)
        {
            try
            {
                _logger.LogFatalJobFailure(exception);
            }
            catch
            {
                // The required result is still fatal exit code 2 if logging is unavailable.
            }
        }

        private sealed class RunTotals
        {
            public int CandidateLoans { get; set; }
            public int LoansProcessed { get; set; }
            public int LoanFailures { get; set; }
            public int LoansSkipped { get; set; }
            public int SchedulesSkipped { get; set; }
            public int AssessmentsCreated { get; set; }
        }

        private sealed class JobLoggingException : Exception
        {
            public JobLoggingException(string message, Exception innerException)
                : base(message, innerException)
            {
            }
        }

    }
}
