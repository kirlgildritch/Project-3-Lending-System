using System;
using System.Linq;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;

namespace LendingSystem.Managers
{
    public class CashierDailyReportManager
    {
        private readonly ICashierDailyReportRepository _repository;

        public CashierDailyReportManager()
            : this(new CashierDailyReportRepository())
        {
        }

        public CashierDailyReportManager(ICashierDailyReportRepository repository)
        {
            _repository = repository
                ?? throw new ArgumentNullException(nameof(repository));
        }

        public CashierDailyReportSnapshot GetReport(DateTime reportDate)
        {
            User cashier = RequireCashier();

            CashierDailyReportSnapshot report =
                _repository.GetReport(cashier.UserId, reportDate.Date);
            if (report == null)
                throw new InvalidOperationException("The daily cashier report is unavailable.");

            report.CashierName = cashier.FullName ?? "Unavailable";
            return report;
        }

        public CashierCashReconciliationResult CalculateCashReconciliation(
            CashierDailyReportSnapshot report,
            decimal openingCash,
            decimal otherNetCashMovements,
            decimal actualCash)
        {
            if (report == null)
                throw new ArgumentNullException(nameof(report));

            RequireCashier();

            if (openingCash < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(openingCash), "Opening cash must be zero or greater.");

            if (actualCash < 0m)
                throw new ArgumentOutOfRangeException(
                    nameof(actualCash), "Actual cash must be zero or greater.");

            ValidateCurrencyPrecision(openingCash, nameof(openingCash));
            ValidateCurrencyPrecision(otherNetCashMovements, nameof(otherNetCashMovements));
            ValidateCurrencyPrecision(actualCash, nameof(actualCash));

            if (report.UnclassifiedReleaseCount > 0)
            {
                throw new InvalidOperationException(
                    "Cash variance cannot be calculated because one or more loan release methods are unknown.");
            }

            decimal cashCollections = report.MethodBreakdown
                .Where(item => string.Equals(
                    item.Method, "Cash", StringComparison.OrdinalIgnoreCase))
                .Sum(item => item.CollectionAmount);

            decimal expectedCash = openingCash + cashCollections - report.CashReleaseAmount + otherNetCashMovements;
            if (expectedCash < 0m)
            {
                throw new ArgumentException(
                    "Other cash movements cannot make the expected cash balance negative.",
                    nameof(otherNetCashMovements));
            }

            return new CashierCashReconciliationResult
            {
                ExpectedCash = expectedCash,
                Variance = actualCash - expectedCash
            };
        }

        private static User RequireCashier()
        {
            User cashier = UserSession.CurrentUser;
            if (cashier == null || !cashier.IsActive || cashier.UserId <= 0 ||
                !string.Equals(cashier.Role, "Cashier/Teller", StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "Only an active cashier can use the daily cashier report.");
            }

            return cashier;
        }

        private static void ValidateCurrencyPrecision(decimal amount, string parameterName)
        {
            int decimalPlaces = (decimal.GetBits(amount)[3] >> 16) & 0xFF;
            if (decimalPlaces > 2)
            {
                throw new ArgumentException(
                    "Cash amounts cannot have more than two decimal places.",
                    parameterName);
            }
        }
    }
}
