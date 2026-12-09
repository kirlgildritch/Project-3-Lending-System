using System;

namespace LendingSystem.Models
{
    /// <summary>
    /// Allocation history associated with the date of its payment.
    /// </summary>
    public class PenaltyAllocationHistoryItem
    {
        public int PaymentId { get; set; }
        public int LoanId { get; set; }
        public int PaymentLoanId { get; set; }
        public int ScheduleId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal ServiceChargePaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal AllocationAmount { get; set; }
    }
}
