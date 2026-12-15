using System;

namespace LendingSystem.Models
{
    public class BorrowerPortalAccount
    {
        public int BorrowerAccountId { get; set; }
        public int? CustomerId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FullName => PersonNameFormatter.Format(FirstName, MiddleName, LastName);
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime? EmailVerifiedAt { get; set; }
        public string Address { get; set; }
        public string EmploymentStatus { get; set; }
        public string EmployerName { get; set; }
        public string Occupation { get; set; }
        public decimal? MonthlyIncome { get; set; }
        public DateTime? EmploymentStartDate { get; set; }
    }
}
