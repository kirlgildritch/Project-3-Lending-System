using System;
using System.Collections.Generic;

namespace LendingSystem.Models
{
    internal sealed class AuditLog
    {
        public long Id { get; set; }
        public DateTime OccurredAt { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string Action { get; set; }
        public string Module { get; set; }
        public string Result { get; set; }
        public string Record { get; set; }
        public List<AuditChange> Changes { get; } = new List<AuditChange>();
    }

    internal sealed class AuditChange
    {
        public string Field { get; set; }
        public string Previous { get; set; }
        public string Current { get; set; }
    }

    internal sealed class AuditFilter
    {
        public string Search { get; set; }
        public string Username { get; set; }
        public string Action { get; set; }
        public string Module { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }

    internal sealed class AuditPage
    {
        public const int PageSize = 25;
        public long SnapshotId { get; set; }
        public long Total { get; set; }
        public int Number { get; set; }
        public long Pages => (Total + PageSize - 1) / PageSize;
        public long ActivitiesToday { get; set; }
        public int ActiveUsersToday { get; set; }
        public long FailedLoginsToday { get; set; }
        public DateTime FirstDate { get; set; }
        public DateTime Today { get; set; }
        public List<AuditLog> Records { get; } = new List<AuditLog>();
        public string[] Users { get; set; }
        public string[] Actions { get; set; }
        public string[] Modules { get; set; }
    }
}
