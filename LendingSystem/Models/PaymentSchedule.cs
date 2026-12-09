using System;

namespace LendingSystem.Models
{
    public class PaymentSchedule
    {
        public int ScheduleId { get; set; }
        public int LoanId { get; set; }
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal PrincipalDue { get; set; }
        public decimal InterestDue { get; set; }
        public decimal ServiceChargeDue { get; set; }
        public decimal TotalDue { get; set; }
        public decimal AmountPaid { get; set; }
        public string PaymentStatus { get; set; }
        public DateTime? PaidDate { get; set; }
    }
}
