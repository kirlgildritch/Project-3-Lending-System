using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IPenaltyRepository
    {
        List<int> GetActiveLoanIds(SqlConnection connection);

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

        int Insert(
            SqlConnection connection,
            SqlTransaction transaction,
            Penalty penalty);
    }
}
