using System;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface ICashierDailyReportRepository
    {
        CashierDailyReportSnapshot GetReport(int cashierUserId, DateTime reportDate);
    }
}
