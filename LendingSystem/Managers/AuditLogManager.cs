using LendingSystem.Data;
using LendingSystem.Models;
using LendingSystem.Security;
using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace LendingSystem.Managers
{
    internal sealed class AuditLogManager
    {
        private readonly AuditLogRepository _repository = new AuditLogRepository();

        private static User RequireAdmin()
        {
            if (!UserSession.IsActiveAdmin)
                throw new UnauthorizedAccessException();
            return UserSession.CurrentUser;
        }

        private static void Validate(AuditFilter filter)
        {
            if (filter == null || filter.From > filter.To || filter.Search?.Length > 150)
                throw new ArgumentException("Invalid audit filters.");
        }

        internal AuditPage GetPage(AuditFilter filter, int number, long? snapshot, bool loadOptions)
        {
            RequireAdmin();
            Validate(filter);
            if (number < 1)
                throw new ArgumentOutOfRangeException(nameof(number));
            return _repository.GetPage(filter, number, snapshot, loadOptions);
        }

        internal AuditLog GetDetails(long id)
        {
            RequireAdmin();
            return _repository.GetDetails(id);
        }

        internal void Export(AuditFilter filter, long snapshot, string path)
        {
            var admin = RequireAdmin();
            Validate(filter);
            string temp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                using (var output = new StreamWriter(temp, false, new UTF8Encoding(true)))
                {
                    output.WriteLine("Log ID,Date and time,User,Role,Action,Module,Result,Affected record");
                    foreach (var entry in _repository.ReadForExport(filter, snapshot))
                    {
                        if (RequireAdmin() != admin)
                            throw new UnauthorizedAccessException();

                        output.WriteLine(string.Join(",", entry.Id.ToString(CultureInfo.InvariantCulture),
                            entry.OccurredAt.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture),
                            Csv(entry.Username), Csv(entry.Role), Csv(entry.Action), Csv(entry.Module),
                            Csv(entry.Result), Csv(entry.Record)));
                    }
                }
                if (RequireAdmin() != admin)
                    throw new UnauthorizedAccessException();
                if (File.Exists(path))
                    File.Replace(temp, path, null);
                else
                    File.Move(temp, path);
            }
            finally
            {
                if (File.Exists(temp))
                    File.Delete(temp);
            }
        }

        private static string Csv(string value)
        {
            // Prevent spreadsheet programs from interpreting account names as formulas.
            string trimmed = value.TrimStart();
            if (trimmed.Length > 0 && "=+-@".IndexOf(trimmed[0]) >= 0)
                value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }
    }
}
