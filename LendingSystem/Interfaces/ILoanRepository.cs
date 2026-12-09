using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Calculators;
using LendingSystem.Models;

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
            Loan expectedLoanSnapshot,
            LoanFinancialCalculator.CalculationResult calculation);
        Loan GetById(int loanId);
        Loan GetByIdForUpdate(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId);
        int ApplyPaymentToOutstandingBalance(
            SqlConnection connection,
            SqlTransaction transaction,
            int loanId,
            decimal paymentAmount);
        Loan GetByApplicationId(int applicationId);
        List<Loan> GetPendingLoans();
        List<Loan> GetAll();
    }
}
