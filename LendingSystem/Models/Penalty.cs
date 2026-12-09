using System;

namespace LendingSystem.Models
{
    public class Penalty
    {
        public int PenaltyId { get; set; }
        public int LoanId { get; set; }
        public int? ScheduleId { get; set; }
        public decimal PenaltyAmount { get; set; }
        public DateTime PenaltyDate { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaidDate { get; set; }
        public string Remarks { get; set; }
    }
}
