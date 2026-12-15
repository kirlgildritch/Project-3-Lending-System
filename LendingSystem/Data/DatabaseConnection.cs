using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

using Microsoft.Data.SqlClient;

namespace LendingSystem.Data
{
    public static class DatabaseConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["LendingSystem"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new InvalidOperationException("The LendingSystem database connection is not configured.");

            return new SqlConnection(connectionString);
        }
    }
}
