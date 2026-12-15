using LendingSystem.Calculators;
using LendingSystem.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace LendingSystem.Interfaces
{
    public interface ILoanRepository
    {
        int GetExistingLoanCount(int customerId);
        bool HasLoanWithStatus(int customerId, string loanStatus);
        int CreateFromApprovedApplication(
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
            int expectedCustomerId);
        void DisburseLoan(
            int loanId,
            int disbursedBy,
            string releaseMethod,
            Loan expectedLoanSnapshot,
            LoanFinancialCalculator.CalculationResult calculation,
            string transactionReference = null,
            string disbursementRemarks = null);
        Loan GetById(int loanId);
        Loan GetByIdForUpdate(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);
        int ApplyPaymentToOutstandingBalance(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId,
            decimal scheduledPaymentAmount,
            decimal outstandingPenaltyBalance);
        Loan GetByApplicationId(int applicationId);
        List<Loan> GetPendingLoans();
        List<Loan> GetAll();

        List<Loan> GetByCustomerId(int customerId);
        int GetActiveLoanCount();
        List<Loan> GetDisbursedLoans();
        DateTime GetDatabaseCurrentDateTime();
        int GetOverdueLoanCount();
        List<OverdueLoanRecord> GetOverdueLoanPreview();
        decimal GetTotalDisbursedAmount();
        Dictionary<DateTime, decimal> GetMonthlyDisbursementTotals(
            DateTime startDate,
            DateTime endDateExclusive);
        LoanPortfolioStatusSummary GetPortfolioStatusSummary();
        decimal GetOutstandingPrincipal();
        int GetPendingLoanCount();
        int GetPaymentsDueTodayLoanCount();
    }
}
