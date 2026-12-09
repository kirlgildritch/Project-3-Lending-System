namespace LendingSystem.Models
{
    public class PaymentAllocation
    {
        public int AllocationId { get; set; }
        public int PaymentId { get; set; }
        public int ScheduleId { get; set; }
        public decimal ServiceChargePaid { get; set; }
        public decimal InterestPaid { get; set; }
        public decimal PrincipalPaid { get; set; }
        public decimal AllocationAmount { get; set; }
    }
}
