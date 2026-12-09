using System;

namespace LendingSystem.Models
{
    public class Payment
    {
        public int PaymentId { get; set; }
        public int LoanId { get; set; }
        public decimal PaymentAmount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public string ReferenceNumber { get; set; }
        public string Remarks { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PenaltyPaid { get; set; }
        public decimal ChargesPaid { get; set; }
        public int? ProcessedBy { get; set; }
    }
}
