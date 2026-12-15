using System;
using LendingSystem.Data;
using LendingSystem.Interfaces;
using LendingSystem.Models;
using LendingSystem.Security;

namespace LendingSystem.Managers
{
    public class CashierDashboardManager
    {
        private readonly ICashierDashboardRepository _repository;
        private readonly LoanManager _loanManager;

        public CashierDashboardManager()
            : this(
                new CashierDashboardRepository(),
                new LoanManager(new CustomerManager()))
        {
        }

        public CashierDashboardManager(
            ICashierDashboardRepository repository,
            LoanManager loanManager)
        {
            _repository = repository
                ?? throw new ArgumentNullException(nameof(repository));
            _loanManager = loanManager
                ?? throw new ArgumentNullException(nameof(loanManager));
        }

        public CashierDashboardSnapshot GetDashboardSnapshot()
        {
            User cashier = UserSession.RequireTransactionUser();
            if (!string.Equals(cashier.Role, "Cashier/Teller", StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException(
                    "Only a cashier can view cashier dashboard totals.");
            }

            CashierDashboardSnapshot snapshot =
                _repository.GetDashboardSnapshot(cashier.UserId);
            snapshot.LoansAwaitingReleaseCount = _loanManager.GetPendingLoanCount();
            return snapshot;
        }
    }
}
