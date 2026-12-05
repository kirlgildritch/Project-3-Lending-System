using System;

namespace LendingSystem.Models
{
    public class CustomerCreditHistory
    {
        public int CreditHistoryId { get; set; }
        public int CustomerId { get; set; }
        public string CreditorName { get; set; }
        public string CreditType { get; set; }

        public decimal OriginalAmount { get; set; }
        public decimal OutstandingBalance { get; set; }
        public decimal? CreditLimit { get; set; }

        public string PaymentStatus { get; set; }
        public string AccountStatus { get; set; }

        public DateTime? StartDate { get; set; }
        public string Remarks { get; set; }
    }
}