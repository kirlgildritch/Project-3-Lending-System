namespace LendingSystem.Models
{
    public class LoanProductDocument
    {
        public int LoanProductDocumentId { get; set; }
        public int LoanProductId { get; set; }
        public string DocumentName { get; set; }
        public bool IsRequired { get; set; }
    }
}