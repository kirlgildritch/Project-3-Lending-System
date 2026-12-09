using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using LendingSystem.Interfaces;
using LendingSystem.Models;

namespace LendingSystem.Data
{
    public class AmortizationRepository : IAmortizationRepository
    {
        public void InsertMany(
            SqlConnection connection,
            SqlTransaction transaction,
            IEnumerable<AmortizationEntry> entries)
        {
            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (entries == null)
                throw new ArgumentNullException(nameof(entries));

            if (connection.State != ConnectionState.Open)
            {
                throw new InvalidOperationException(
                    "The supplied SQL connection must be open.");
            }

            if (!ReferenceEquals(transaction.Connection, connection))
            {
                throw new ArgumentException(
                    "The supplied SQL transaction must belong to the supplied SQL connection.",
                    nameof(transaction));
            }

            List<AmortizationEntry> entryList = new List<AmortizationEntry>();
            foreach (AmortizationEntry entry in entries)
            {
                if (entry == null)
                {
                    throw new ArgumentException(
                        "The amortization entry collection cannot contain null entries.",
                        nameof(entries));
                }

                entryList.Add(entry);
            }

            if (entryList.Count == 0)
                return;

            const string query = @"
                INSERT INTO AmortizationEntries
                (
                    LoanId,
                    InstallmentNumber,
                    PaymentDate,
                    BeginningBalance,
                    PrincipalAmount,
                    InterestAmount,
                    EndingBalance
                )
                VALUES
                (
                    @LoanId,
                    @InstallmentNumber,
                    @PaymentDate,
                    @BeginningBalance,
                    @PrincipalAmount,
                    @InterestAmount,
                    @EndingBalance
                );";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@LoanId", SqlDbType.Int);
                command.Parameters.Add("@InstallmentNumber", SqlDbType.Int);
                command.Parameters.Add("@PaymentDate", SqlDbType.Date);
                AddDecimalParameter(command, "@BeginningBalance");
                AddDecimalParameter(command, "@PrincipalAmount");
                AddDecimalParameter(command, "@InterestAmount");
                AddDecimalParameter(command, "@EndingBalance");

                foreach (AmortizationEntry entry in entryList)
                {
                    command.Parameters["@LoanId"].Value = entry.LoanId;
                    command.Parameters["@InstallmentNumber"].Value = entry.InstallmentNumber;
                    command.Parameters["@PaymentDate"].Value = entry.PaymentDate.Date;
                    command.Parameters["@BeginningBalance"].Value = entry.BeginningBalance;
                    command.Parameters["@PrincipalAmount"].Value = entry.PrincipalAmount;
                    command.Parameters["@InterestAmount"].Value = entry.InterestAmount;
                    command.Parameters["@EndingBalance"].Value = entry.EndingBalance;

                    command.ExecuteNonQuery();
                }
            }
        }

        private static void AddDecimalParameter(
            SqlCommand command,
            string parameterName)
        {
            SqlParameter parameter = command.Parameters.Add(
                parameterName,
                SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
        }
    }
}
