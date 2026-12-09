using System;
using System.Collections.Generic;
using LendingSystem.Models;

namespace LendingSystem.Calculators
{
    public class PaymentScheduleCalculator
    {
        public GenerationResult Generate(
            Loan loan,
            IReadOnlyList<LoanFinancialCalculator.InstallmentBreakdown> installments,
            DateTime disbursementTimestamp)
        {
            ValidateInputs(loan, installments);
            ValidateInstallments(loan, installments);

            List<PaymentSchedule> paymentSchedules =
                new List<PaymentSchedule>(installments.Count);
            List<AmortizationEntry> amortizationEntries =
                new List<AmortizationEntry>(installments.Count);

            foreach (LoanFinancialCalculator.InstallmentBreakdown installment in installments)
            {
                DateTime dueDate = disbursementTimestamp
                    .AddMonths(installment.InstallmentNumber)
                    .Date;

                paymentSchedules.Add(new PaymentSchedule
                {
                    LoanId = loan.LoanId,
                    InstallmentNumber = installment.InstallmentNumber,
                    DueDate = dueDate,
                    PrincipalDue = installment.PrincipalDue,
                    InterestDue = installment.InterestDue,
                    ServiceChargeDue = installment.ServiceChargeDue,
                    TotalDue = installment.TotalDue,
                    AmountPaid = 0m,
                    PaymentStatus = "Pending",
                    PaidDate = null
                });

                amortizationEntries.Add(new AmortizationEntry
                {
                    LoanId = loan.LoanId,
                    InstallmentNumber = installment.InstallmentNumber,
                    PaymentDate = dueDate,
                    BeginningBalance = installment.BeginningBalance,
                    PrincipalAmount = installment.PrincipalDue,
                    InterestAmount = installment.InterestDue,
                    EndingBalance = installment.EndingBalance
                });
            }

            return new GenerationResult(paymentSchedules, amortizationEntries);
        }

        private static void ValidateInputs(
            Loan loan,
            IReadOnlyList<LoanFinancialCalculator.InstallmentBreakdown> installments)
        {
            if (loan == null)
                throw new ArgumentNullException(nameof(loan));

            if (loan.LoanId <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(loan), "Loan ID must be greater than zero.");

            if (loan.LoanAmount <= 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(loan), "Loan amount must be greater than zero.");

            if (loan.TermMonths <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(loan), "Loan term must be greater than zero.");

            if (installments == null)
                throw new ArgumentNullException(nameof(installments));

            if (installments.Count != loan.TermMonths)
            {
                throw new InvalidOperationException(
                    "The installment breakdown must contain exactly one installment per loan term month.");
            }
        }

        private static void ValidateInstallments(
            Loan loan,
            IReadOnlyList<LoanFinancialCalculator.InstallmentBreakdown> installments)
        {
            decimal originalPrincipal = loan.LoanAmount;
            decimal originalServiceCharge = loan.ServiceCharge ?? 0m;
            decimal principalTotal = 0m;
            decimal interestTotal = 0m;
            decimal serviceChargeTotal = 0m;
            decimal installmentTotal = 0m;
            decimal expectedBeginningBalance = originalPrincipal;

            for (int index = 0; index < installments.Count; index++)
            {
                LoanFinancialCalculator.InstallmentBreakdown installment = installments[index];
                int expectedInstallmentNumber = index + 1;

                if (installment == null ||
                    installment.InstallmentNumber != expectedInstallmentNumber)
                {
                    throw new InvalidOperationException(
                        "Installment numbers must be sequential and start at one.");
                }

                if (installment.PrincipalDue < 0m ||
                    installment.InterestDue < 0m ||
                    installment.ServiceChargeDue < 0m ||
                    installment.BeginningBalance < 0m ||
                    installment.EndingBalance < 0m)
                {
                    throw new InvalidOperationException(
                        "Installments cannot contain negative allocations or principal balances.");
                }

                if (installment.BeginningBalance != expectedBeginningBalance)
                {
                    throw new InvalidOperationException(
                        "Each installment beginning balance must match the previous ending balance.");
                }

                decimal expectedTotalDue = installment.PrincipalDue +
                                           installment.InterestDue +
                                           installment.ServiceChargeDue;
                if (installment.TotalDue != expectedTotalDue)
                {
                    throw new InvalidOperationException(
                        "Each installment total must equal principal, interest, and service charge due.");
                }

                decimal expectedEndingBalance = RoundCurrency(
                    installment.BeginningBalance - installment.PrincipalDue);
                if (installment.EndingBalance != expectedEndingBalance)
                {
                    throw new InvalidOperationException(
                        "Each ending balance must reflect its principal repayment.");
                }

                if (index < installments.Count - 1 &&
                    installment.TotalDue != loan.MonthlyAmortization)
                {
                    throw new InvalidOperationException(
                        "A regular installment does not match the loan's monthly amortization.");
                }

                principalTotal += installment.PrincipalDue;
                interestTotal += installment.InterestDue;
                serviceChargeTotal += installment.ServiceChargeDue;
                installmentTotal += installment.TotalDue;
                expectedBeginningBalance = installment.EndingBalance;
            }

            LoanFinancialCalculator.InstallmentBreakdown finalInstallment =
                installments[installments.Count - 1];

            if (principalTotal != originalPrincipal)
            {
                throw new InvalidOperationException(
                    "Installment principal allocations do not equal the original loan principal.");
            }

            if (interestTotal != loan.TotalInterest)
            {
                throw new InvalidOperationException(
                    "Installment interest allocations do not equal the loan's calculated total interest.");
            }

            if (serviceChargeTotal != originalServiceCharge)
            {
                throw new InvalidOperationException(
                    "Installment service charge allocations do not equal the loan's service charge.");
            }

            if (installmentTotal != loan.TotalPayable)
            {
                throw new InvalidOperationException(
                    "Installment totals do not equal the loan's total payable amount.");
            }

            if (finalInstallment.EndingBalance != 0m)
            {
                throw new InvalidOperationException(
                    "The final installment must clear the remaining principal balance.");
            }
        }

        private static decimal RoundCurrency(decimal amount)
        {
            return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        public sealed class GenerationResult
        {
            public IReadOnlyList<PaymentSchedule> PaymentSchedules { get; private set; }
            public IReadOnlyList<AmortizationEntry> AmortizationEntries { get; private set; }

            internal GenerationResult(
                List<PaymentSchedule> paymentSchedules,
                List<AmortizationEntry> amortizationEntries)
            {
                PaymentSchedules = paymentSchedules.AsReadOnly();
                AmortizationEntries = amortizationEntries.AsReadOnly();
            }
        }
    }
}
