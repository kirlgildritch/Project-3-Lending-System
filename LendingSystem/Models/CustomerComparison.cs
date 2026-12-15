namespace LendingSystem.Models
{
    public sealed class CustomerComparison
    {
        public Customer Portal { get; set; }
        public Customer Record { get; set; }
        public bool LinkedMismatch { get; set; }
    }
}
