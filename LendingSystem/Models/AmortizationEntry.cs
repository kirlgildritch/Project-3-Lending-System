using System;

namespace LendingSystem.Models
{
    public class AmortizationEntry
    {
        public int LoanId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal BeginningBalance { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal EndingBalance { get; set; }
    }
}
