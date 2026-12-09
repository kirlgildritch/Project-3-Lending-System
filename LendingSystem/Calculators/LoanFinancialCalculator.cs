using System;
using System.Collections.Generic;

namespace LendingSystem.Calculators
{
    /// <summary>
    /// Calculates the interest and installment summary for a monthly loan.
    /// This calculator is standalone and does not persist or modify loan data.
    /// </summary>
    public class LoanFinancialCalculator
    {
        private const int MaximumTermMonths = 600;

        public CalculationResult Calculate(
            decimal loanAmount,
            decimal interestRate,
            string interestMethod,
            string interestType,
            int termMonths,
            decimal serviceCharge)
        {
            ValidateInputs(
                loanAmount,
                interestRate,
                interestMethod,
                interestType,
                termMonths,
                serviceCharge);

            try
            {
                decimal principal = RoundCurrency(loanAmount);
                decimal charge = RoundCurrency(serviceCharge);

                if (principal <= 0m)
                    throw new ArgumentOutOfRangeException(
                        nameof(loanAmount),
                        "Loan amount must be at least 0.01 after currency rounding.");

                decimal annualRate = interestRate / 100m;
                decimal monthlyRate = annualRate / 12m;
                bool isFlatRate = IsMethod(interestMethod, "Flat Rate") ||
                                  IsMethod(interestMethod, "Add-On Rate");
                decimal totalInterest;
                decimal regularPrincipalAndInterestInstallment;
                decimal remainingPrincipalAndInterest;
                List<InstallmentBreakdown> installmentBreakdown;

                if (isFlatRate)
                {
                    decimal simpleInterestFactor =
                        annualRate * (termMonths / 12m);
                    totalInterest = RoundCurrency(principal * simpleInterestFactor);
                    regularPrincipalAndInterestInstallment = RoundCurrency(
                        (principal + totalInterest) / termMonths);
                    if (regularPrincipalAndInterestInstallment <= 0m)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(termMonths),
                            "The principal-and-interest installment rounds to ₱0.00.");
                    }

                    remainingPrincipalAndInterest = RoundCurrency(
                        principal + totalInterest -
                        (regularPrincipalAndInterestInstallment * (termMonths - 1)));

                    if (remainingPrincipalAndInterest <= 0m)
                    {
                        throw new InvalidOperationException(
                            "The loan would be paid off before its final scheduled installment.");
                    }

                    installmentBreakdown = CreateFlatRateInstallments(
                        principal,
                        totalInterest,
                        regularPrincipalAndInterestInstallment,
                        remainingPrincipalAndInterest,
                        termMonths);
                }
                else
                {
                    regularPrincipalAndInterestInstallment =
                        CalculateAmortizedInstallment(principal, monthlyRate, termMonths);

                    AmortizationResult amortization = SimulateAmortization(
                        principal,
                        monthlyRate,
                        termMonths,
                        regularPrincipalAndInterestInstallment);
                    totalInterest = amortization.TotalInterest;
                    remainingPrincipalAndInterest =
                        amortization.FinalPrincipalAndInterest;
                    installmentBreakdown = amortization.Installments;
                }

                decimal totalPayable = RoundCurrency(
                    principal + totalInterest + charge);
                decimal regularServiceCharge;
                decimal monthlyAmortization;

                if (isFlatRate)
                {
                    regularServiceCharge = GetRegularServiceChargeAllocation(
                        charge, termMonths);
                    monthlyAmortization =
                        regularPrincipalAndInterestInstallment + regularServiceCharge;
                }
                else
                {
                    regularServiceCharge = GetRegularServiceChargeAllocation(
                        charge, termMonths);
                    monthlyAmortization =
                        regularPrincipalAndInterestInstallment + regularServiceCharge;
                }

                if (monthlyAmortization <= 0m)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(termMonths),
                        "The regular monthly installment rounds to ₱0.00. Reduce the term or increase the loan amount.");
                }

                decimal remainingServiceCharge = RoundCurrency(
                    charge - (regularServiceCharge * (termMonths - 1)));

                if (remainingServiceCharge < 0m)
                {
                    throw new InvalidOperationException(
                        "The rounded regular installments allocate more than the total service charge.");
                }

                decimal finalInstallment = RoundCurrency(
                    remainingPrincipalAndInterest + remainingServiceCharge);

                decimal installmentTotal = RoundCurrency(
                    (monthlyAmortization * (termMonths - 1)) + finalInstallment);

                if (installmentTotal != totalPayable)
                {
                    throw new InvalidOperationException(
                        "The calculated installments do not reconcile with the total payable amount.");
                }

                decimal finalInstallmentTolerance = Math.Max(
                    0.05m,
                    0.01m * (termMonths - 1));

                if (Math.Abs(finalInstallment - monthlyAmortization) >
                    finalInstallmentTolerance)
                {
                    throw new InvalidOperationException(
                        "The final installment differs from the regular installment by more than the permitted currency-rounding tolerance.");
                }

                installmentBreakdown = ApplyServiceChargeAllocations(
                    installmentBreakdown,
                    regularServiceCharge,
                    remainingServiceCharge);

                ValidateInstallmentBreakdown(
                    installmentBreakdown,
                    principal,
                    totalInterest,
                    charge,
                    totalPayable,
                    monthlyAmortization,
                    finalInstallment,
                    termMonths);

                return new CalculationResult(
                    totalInterest,
                    totalPayable,
                    monthlyAmortization,
                    finalInstallment,
                    installmentBreakdown);
            }
            catch (OverflowException ex)
            {
                throw new InvalidOperationException(
                    "The supplied financial values exceed the supported decimal calculation range.",
                    ex);
            }
        }

        private static List<InstallmentBreakdown> CreateFlatRateInstallments(
            decimal principal,
            decimal totalInterest,
            decimal regularPrincipalAndInterestInstallment,
            decimal finalPrincipalAndInterestInstallment,
            int termMonths)
        {
            List<InstallmentBreakdown> installments =
                new List<InstallmentBreakdown>(termMonths);
            decimal regularInterestDue = GetRegularInterestAllocation(
                totalInterest,
                termMonths);
            decimal regularPrincipalDue = RoundCurrency(
                regularPrincipalAndInterestInstallment - regularInterestDue);

            if (regularPrincipalDue < 0m)
            {
                throw new InvalidOperationException(
                    "The flat-rate installment breakdown produced a negative principal allocation.");
            }

            decimal beginningBalance = principal;

            for (int installmentNumber = 1;
                 installmentNumber < termMonths;
                 installmentNumber++)
            {
                decimal endingBalance = RoundCurrency(
                    beginningBalance - regularPrincipalDue);

                if (endingBalance < 0m)
                {
                    throw new InvalidOperationException(
                        "The flat-rate installment breakdown repays more principal than remains.");
                }

                decimal totalDue = RoundCurrency(
                    regularPrincipalDue + regularInterestDue);

                installments.Add(new InstallmentBreakdown(
                    installmentNumber,
                    beginningBalance,
                    regularPrincipalDue,
                    regularInterestDue,
                    0m,
                    totalDue,
                    endingBalance));

                beginningBalance = endingBalance;
            }

            decimal finalInterestDue = RoundCurrency(
                totalInterest - (regularInterestDue * (termMonths - 1)));
            decimal finalPrincipalDue = beginningBalance;
            decimal finalPrincipalAndInterest = RoundCurrency(
                finalPrincipalDue + finalInterestDue);

            if (finalInterestDue < 0m ||
                finalPrincipalAndInterest != finalPrincipalAndInterestInstallment)
            {
                throw new InvalidOperationException(
                    "The flat-rate installment breakdown does not match the calculated final installment.");
            }

            installments.Add(new InstallmentBreakdown(
                termMonths,
                beginningBalance,
                finalPrincipalDue,
                finalInterestDue,
                0m,
                finalPrincipalAndInterest,
                0m));

            return installments;
        }

        private static decimal GetRegularInterestAllocation(
            decimal totalInterest,
            int termMonths)
        {
            decimal allocation = RoundCurrency(totalInterest / termMonths);

            while (termMonths > 1 &&
                   allocation * (termMonths - 1) > totalInterest)
            {
                allocation = RoundCurrency(allocation - 0.01m);
            }

            return allocation;
        }

        private static List<InstallmentBreakdown> ApplyServiceChargeAllocations(
            List<InstallmentBreakdown> installments,
            decimal regularServiceCharge,
            decimal finalServiceCharge)
        {
            List<InstallmentBreakdown> result =
                new List<InstallmentBreakdown>(installments.Count);

            for (int index = 0; index < installments.Count; index++)
            {
                InstallmentBreakdown installment = installments[index];
                decimal serviceChargeDue = index < installments.Count - 1
                    ? regularServiceCharge
                    : finalServiceCharge;
                decimal totalDue = RoundCurrency(
                    installment.PrincipalDue +
                    installment.InterestDue +
                    serviceChargeDue);

                result.Add(new InstallmentBreakdown(
                    installment.InstallmentNumber,
                    installment.BeginningBalance,
                    installment.PrincipalDue,
                    installment.InterestDue,
                    serviceChargeDue,
                    totalDue,
                    installment.EndingBalance));
            }

            return result;
        }

        private static void ValidateInstallmentBreakdown(
            List<InstallmentBreakdown> installments,
            decimal principal,
            decimal totalInterest,
            decimal serviceCharge,
            decimal totalPayable,
            decimal monthlyAmortization,
            decimal finalInstallment,
            int termMonths)
        {
            if (installments == null || installments.Count != termMonths)
            {
                throw new InvalidOperationException(
                    "The installment breakdown must contain exactly one installment per loan term month.");
            }

            decimal principalTotal = 0m;
            decimal interestTotal = 0m;
            decimal serviceChargeTotal = 0m;
            decimal installmentTotal = 0m;
            decimal expectedBeginningBalance = principal;

            for (int index = 0; index < installments.Count; index++)
            {
                InstallmentBreakdown installment = installments[index];

                if (installment.InstallmentNumber != index + 1)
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
                        "The installment breakdown cannot contain negative allocations or balances.");
                }

                if (installment.BeginningBalance != expectedBeginningBalance)
                {
                    throw new InvalidOperationException(
                        "An installment beginning balance does not match the previous ending balance.");
                }

                decimal componentTotal = installment.PrincipalDue +
                                         installment.InterestDue +
                                         installment.ServiceChargeDue;
                if (installment.TotalDue != componentTotal)
                {
                    throw new InvalidOperationException(
                        "An installment total does not equal its principal, interest, and service charge allocations.");
                }

                decimal expectedEndingBalance = RoundCurrency(
                    installment.BeginningBalance - installment.PrincipalDue);
                if (expectedEndingBalance != installment.EndingBalance)
                {
                    throw new InvalidOperationException(
                        "An installment ending balance does not match its principal repayment.");
                }

                if (index < installments.Count - 1 &&
                    installment.TotalDue != monthlyAmortization)
                {
                    throw new InvalidOperationException(
                        "A regular installment does not match the calculated monthly amortization.");
                }

                principalTotal += installment.PrincipalDue;
                interestTotal += installment.InterestDue;
                serviceChargeTotal += installment.ServiceChargeDue;
                installmentTotal += installment.TotalDue;
                expectedBeginningBalance = installment.EndingBalance;
            }

            InstallmentBreakdown finalInstallmentRow = installments[installments.Count - 1];
            if (finalInstallmentRow.TotalDue != finalInstallment ||
                finalInstallmentRow.EndingBalance != 0m)
            {
                throw new InvalidOperationException(
                    "The final installment must match the calculated final payment and clear the principal balance.");
            }

            if (principalTotal != principal ||
                interestTotal != totalInterest ||
                serviceChargeTotal != serviceCharge ||
                installmentTotal != totalPayable)
            {
                throw new InvalidOperationException(
                    "The installment breakdown does not reconcile with the calculated loan totals.");
            }
        }

        private static void ValidateInputs(
            decimal loanAmount,
            decimal interestRate,
            string interestMethod,
            string interestType,
            int termMonths,
            decimal serviceCharge)
        {
            if (loanAmount <= 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(loanAmount), "Loan amount must be greater than zero.");

            if (interestRate < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(interestRate), "Interest rate cannot be negative.");

            if (termMonths <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(termMonths), "Term must be at least one month.");

            if (termMonths > MaximumTermMonths)
                throw new ArgumentOutOfRangeException(
                    nameof(termMonths),
                    "Term cannot exceed 600 months.");

            if (serviceCharge < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(serviceCharge), "Service charge cannot be negative.");

            if (string.IsNullOrWhiteSpace(interestMethod))
                throw new ArgumentException(
                    "Interest method is required.", nameof(interestMethod));

            if (!IsMethod(interestMethod, "Flat Rate") &&
                !IsMethod(interestMethod, "Add-On Rate") &&
                !IsMethod(interestMethod, "Diminishing Balance") &&
                !IsMethod(interestMethod, "Compound Interest"))
            {
                throw new ArgumentException(
                    "Unsupported interest method. Supported methods are Flat Rate, Add-On Rate, Diminishing Balance, and Compound Interest.",
                    nameof(interestMethod));
            }

            if (string.IsNullOrWhiteSpace(interestType) ||
                (!string.Equals(interestType.Trim(), "Fixed", StringComparison.OrdinalIgnoreCase) &&
                 !string.Equals(interestType.Trim(), "Variable", StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException(
                    "Interest type must be Fixed or Variable.", nameof(interestType));
            }
        }

        private static decimal CalculateAmortizedInstallment(
            decimal principal,
            decimal monthlyRate,
            int termMonths)
        {
            if (monthlyRate == 0m)
                return RoundCurrency(principal / termMonths);

            decimal growthFactor = 1m;
            for (int month = 0; month < termMonths; month++)
                growthFactor *= 1m + monthlyRate;

            decimal installment =
                principal * monthlyRate * growthFactor / (growthFactor - 1m);

            decimal roundedInstallment = RoundCurrency(installment);
            if (roundedInstallment <= 0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(principal),
                    "The loan cannot be amortized using installments rounded to cents.");
            }

            return roundedInstallment;
        }

        private static decimal GetRegularServiceChargeAllocation(
            decimal serviceCharge,
            int termMonths)
        {
            decimal allocation = RoundCurrency(serviceCharge / termMonths);

            while (termMonths > 1 &&
                   allocation > serviceCharge / (termMonths - 1))
            {
                allocation = RoundCurrency(allocation - 0.01m);
            }

            return allocation;
        }

        private static AmortizationResult SimulateAmortization(
            decimal principal,
            decimal monthlyRate,
            int termMonths,
            decimal regularInstallment)
        {
            decimal remainingBalance = principal;
            decimal totalInterest = 0m;
            List<InstallmentBreakdown> installments =
                new List<InstallmentBreakdown>(termMonths);

            for (int month = 1; month < termMonths; month++)
            {
                decimal beginningBalance = remainingBalance;
                decimal monthlyInterest = RoundCurrency(remainingBalance * monthlyRate);
                totalInterest += monthlyInterest;

                decimal amountDue = remainingBalance + monthlyInterest;
                if (regularInstallment <= monthlyInterest)
                {
                    throw new InvalidOperationException(
                        "The regular installment does not repay principal after monthly interest.");
                }

                if (regularInstallment >= amountDue)
                {
                    throw new InvalidOperationException(
                        "The loan would be paid off before its final scheduled installment.");
                }

                decimal principalRepayment = regularInstallment - monthlyInterest;
                if (principalRepayment <= 0m)
                {
                    throw new InvalidOperationException(
                        "The regular installment must repay a positive amount of principal.");
                }

                remainingBalance = RoundCurrency(
                    remainingBalance - principalRepayment);

                if (remainingBalance <= 0m)
                {
                    throw new InvalidOperationException(
                        "The loan would be paid off before its final scheduled installment.");
                }

                installments.Add(new InstallmentBreakdown(
                    month,
                    beginningBalance,
                    principalRepayment,
                    monthlyInterest,
                    0m,
                    regularInstallment,
                    remainingBalance));
            }

            decimal finalMonthInterest = RoundCurrency(remainingBalance * monthlyRate);
            totalInterest += finalMonthInterest;

            decimal finalPrincipalAndInterest = RoundCurrency(
                remainingBalance + finalMonthInterest);

            installments.Add(new InstallmentBreakdown(
                termMonths,
                remainingBalance,
                remainingBalance,
                finalMonthInterest,
                0m,
                finalPrincipalAndInterest,
                0m));

            return new AmortizationResult(
                RoundCurrency(totalInterest),
                finalPrincipalAndInterest,
                installments);
        }

        private static decimal RoundCurrency(decimal amount)
        {
            return decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        }

        private static bool IsMethod(string actual, string expected)
        {
            return string.Equals(
                actual == null ? null : actual.Trim(),
                expected,
                StringComparison.OrdinalIgnoreCase);
        }

        private sealed class AmortizationResult
        {
            public decimal TotalInterest { get; private set; }
            public decimal FinalPrincipalAndInterest { get; private set; }
            public List<InstallmentBreakdown> Installments { get; private set; }

            public AmortizationResult(
                decimal totalInterest,
                decimal finalPrincipalAndInterest,
                List<InstallmentBreakdown> installments)
            {
                TotalInterest = totalInterest;
                FinalPrincipalAndInterest = finalPrincipalAndInterest;
                Installments = installments;
            }
        }

        public sealed class InstallmentBreakdown
        {
            public int InstallmentNumber { get; private set; }
            public decimal BeginningBalance { get; private set; }
            public decimal PrincipalDue { get; private set; }
            public decimal InterestDue { get; private set; }
            public decimal ServiceChargeDue { get; private set; }
            public decimal TotalDue { get; private set; }
            public decimal EndingBalance { get; private set; }

            internal InstallmentBreakdown(
                int installmentNumber,
                decimal beginningBalance,
                decimal principalDue,
                decimal interestDue,
                decimal serviceChargeDue,
                decimal totalDue,
                decimal endingBalance)
            {
                InstallmentNumber = installmentNumber;
                BeginningBalance = beginningBalance;
                PrincipalDue = principalDue;
                InterestDue = interestDue;
                ServiceChargeDue = serviceChargeDue;
                TotalDue = totalDue;
                EndingBalance = endingBalance;
            }
        }

        public sealed class CalculationResult
        {
            public decimal TotalInterest { get; private set; }
            public decimal TotalPayable { get; private set; }
            public decimal MonthlyAmortization { get; private set; }
            public decimal FinalInstallment { get; private set; }
            public IReadOnlyList<InstallmentBreakdown> Installments { get; private set; }

            internal CalculationResult(
                decimal totalInterest,
                decimal totalPayable,
                decimal monthlyAmortization,
                decimal finalInstallment,
                List<InstallmentBreakdown> installments)
            {
                TotalInterest = totalInterest;
                TotalPayable = totalPayable;
                MonthlyAmortization = monthlyAmortization;
                FinalInstallment = finalInstallment;
                Installments = installments.AsReadOnly();
            }
        }
    }
}
