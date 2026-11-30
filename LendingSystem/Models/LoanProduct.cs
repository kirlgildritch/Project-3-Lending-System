namespace LendingSystem.Models
{
    public class LoanProduct
    {
        public int LoanProductId {get; set;}
        public string ProductName {get; set;}
        public decimal InterestRate {get; set;}
        public string InterestType {get; set;}
        public string InterestMethod {get; set;}
        public decimal ServiceCharge {get; set;}
        public decimal MinimumAmount {get; set;}
        public decimal MaximumAmount {get; set;}
        public int GracePeriodDays {get; set;}
        public decimal PenaltyRate {get; set;}
        public bool IsActive {get; set;}
        public bool RequiresCollateral { get; set; }
        public string CollateralDescription { get; set; }

    }
}