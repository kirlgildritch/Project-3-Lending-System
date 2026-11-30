namespace LendingSystem.Models
{
    public class LoanProductTerm
    {
        public int LoanProductTermId { get; set; }
        public int LoanProductId { get; set; }
        public int TermMonths { get; set; }
    }
}
