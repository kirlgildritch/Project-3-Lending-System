namespace LendingSystem.Models
{
    public sealed class OverdueLoanRecord
    {
        public string BorrowerFullName { get; set; }
        public decimal OverdueAmount { get; set; }
        public int DaysLate { get; set; }
    }
}
