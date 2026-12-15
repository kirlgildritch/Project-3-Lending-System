using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Models;
using System;

namespace LendingSystem.Interfaces
{
    public interface IPenaltyRepository
    {
        List<int> GetPenaltyEligibleLoanIds(SqlConnection connection);

        List<int> GetEligibleActiveLoanIds(SqlConnection connection);

        List<PaymentSchedule> GetSchedulesByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);

        List<PenaltyAllocationHistoryItem> GetAllocationHistoryByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);

        List<Penalty> GetByScheduleId(
            SqlConnection connection,
            SqlTransaction transaction,
            int scheduleId);

        List<Penalty> GetByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);

        List<Payment> GetPenaltyPaymentHistoryByLoanId(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);

        Dictionary<int, decimal> GetOutstandingBalances(DateTime asOfDate);

        decimal GetOutstandingBalance(int loanId, DateTime asOfDate);

        int UpdateSettlementStatus(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId,
            int penaltyId,
            bool isPaid,
            DateTime? paidDate);

        int Insert(
            SqlConnection connection,
            SqlTransaction transaction,
            Penalty penalty);
    }
}
