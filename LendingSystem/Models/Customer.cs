using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LendingSystem.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Fullname => PersonNameFormatter.Format(FirstName, MiddleName, LastName);
        public string Address { get; set; }
        public string ContactNumber { get; set; }
        public string EmploymentStatus { get; set; }
        public DateTime? EmploymentStartDate { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public string IdentificationType { get; set; }
        public string IdentificationNumber { get; set; }
        public string EmployerName { get; set; }
        public string Occupation { get; set; }
        public decimal? MonthlyIncome { get; set; }
        public string CustomerClassification { get; set; }


    }
}
