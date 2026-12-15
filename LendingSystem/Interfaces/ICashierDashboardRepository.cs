using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ICashierDashboardRepository
    {
        CashierDashboardSnapshot GetDashboardSnapshot(int cashierUserId);
    }
}
