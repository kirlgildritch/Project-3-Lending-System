using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using LendingSystem.Models;

namespace LendingSystem.Interfaces
{
    public interface IAmortizationRepository
    {
        void InsertMany(
            SqlConnection connection,
            SqlTransaction transaction,
            IEnumerable<AmortizationEntry> entries);
    }
}
