using System;

namespace LendingSystem.Models
{
    public class BorrowerRegistrationRequest
    {
        public int RequestId { get; set; }

        public string FirstName { get; set; }

        public string MiddleName { get; set; }

        public string LastName { get; set; }

        public string FullName => PersonNameFormatter.Format(FirstName, MiddleName, LastName);

        public string ContactNumber { get; set; }

        public string Email { get; set; }

        public string Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ReviewedAt { get; set; }

        public string Remarks { get; set; }
    }
}
