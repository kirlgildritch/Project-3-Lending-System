
using System;

namespace LendingSystem.Models
{
    public class LoanApplicationHistory
    {
        public int HistoryId { get; set; }

        public int ApplicationId { get; set; }

        public string PreviousStatus { get; set; }

        public string NewStatus { get; set; }

        public string Remarks { get; set; }

        public DateTime ChangedAt { get; set; }

        public int? ChangedBy { get; set; }
    }
}
