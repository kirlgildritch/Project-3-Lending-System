using System;
using System.Globalization;
using System.IO;
using System.Text;
using LendingSystem.Models;

namespace LendingSystem.Services
{
    public class PenaltyJobLogger
    {
        private const int RetentionDays = 90;
        private static readonly object FileLock = new object();
        private readonly string _logDirectory;

        public PenaltyJobLogger()
            : this(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                "LendingSystem",
                "Logs"))
        {
        }

        public PenaltyJobLogger(string logDirectory)
        {
            if (string.IsNullOrWhiteSpace(logDirectory))
                throw new ArgumentException("A log directory is required.", nameof(logDirectory));

            _logDirectory = logDirectory;
            Directory.CreateDirectory(_logDirectory);
            CleanupOldLogs();
        }

        public void LogJobStarted(string details = null)
        {
            WriteEntry(
                "INFO",
                "JobStarted",
                string.IsNullOrEmpty(details) ? details : FormatValue(details));
        }

        public void LogJobCompleted(string details = null)
        {
            WriteEntry(
                "INFO",
                "JobCompleted",
                string.IsNullOrEmpty(details) ? details : FormatValue(details));
        }

        public void LogLoanSkipped(int loanId, string reason, int? scheduleId = null)
        {
            if (loanId <= 0)
                throw new ArgumentOutOfRangeException(nameof(loanId));
            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("A skip reason is required.", nameof(reason));

            string details = "loanId=" + loanId.ToString(CultureInfo.InvariantCulture);
            if (scheduleId.HasValue)
                details += " scheduleId=" + scheduleId.Value.ToString(CultureInfo.InvariantCulture);
            details += " reason=" + FormatValue(reason);
            WriteEntry("WARNING", "LoanSkipped", details);
        }

        public void LogPenaltyAssessmentCreated(PenaltyAssessment assessment)
        {
            if (assessment == null)
                throw new ArgumentNullException(nameof(assessment));

            string details = "loanId=" + assessment.LoanId.ToString(CultureInfo.InvariantCulture) +
                " scheduleId=" + assessment.ScheduleId.ToString(CultureInfo.InvariantCulture) +
                " assessmentDate=" + assessment.PenaltyDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) +
                " amount=" + assessment.PenaltyAmount.ToString("0.00", CultureInfo.InvariantCulture);
            WriteEntry("INFO", "PenaltyAssessmentCreated", details);
        }

        public void LogLoanProcessingFailure(int loanId, Exception exception)
        {
            if (loanId <= 0)
                throw new ArgumentOutOfRangeException(nameof(loanId));
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));

            WriteEntry(
                "ERROR",
                "LoanProcessingFailure",
                "loanId=" + loanId.ToString(CultureInfo.InvariantCulture) +
                " exception=" + FormatValue(exception.ToString()));
        }

        public void LogFatalJobFailure(Exception exception)
        {
            if (exception == null)
                throw new ArgumentNullException(nameof(exception));

            WriteEntry("ERROR", "FatalJobFailure", "exception=" + FormatValue(exception.ToString()));
        }

        public void CleanupOldLogs()
        {
            try
            {
                DateTime cutoffDateUtc = DateTime.UtcNow.Date.AddDays(-RetentionDays);
                foreach (string path in Directory.EnumerateFiles(
                    _logDirectory, "PenaltyJob_*.log", SearchOption.TopDirectoryOnly))
                {
                    string fileName = Path.GetFileNameWithoutExtension(path);
                    const string prefix = "PenaltyJob_";
                    DateTime logDate;
                    if (fileName.Length != prefix.Length + 10 ||
                        !fileName.StartsWith(prefix, StringComparison.Ordinal) ||
                        !DateTime.TryParseExact(
                            fileName.Substring(prefix.Length),
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out logDate))
                    {
                        continue;
                    }

                    if (logDate.Date <= cutoffDateUtc)
                        File.Delete(path);
                }
            }
            catch (Exception cleanupException)
            {
                // Retention is best-effort. Attempt to record its failure, but do not
                // let cleanup or its warning write prevent the penalty job from running.
                try
                {
                    WriteEntry("WARNING", "LogRetentionCleanupFailure",
                        "exception=" + FormatValue(cleanupException.ToString()));
                }
                catch
                {
                    // A cleanup warning is best-effort; normal log writes still propagate errors.
                }
            }
        }

        private void WriteEntry(string level, string eventName, string details)
        {
            DateTime timestampUtc = DateTime.UtcNow;
            string filePath = Path.Combine(
                _logDirectory,
                "PenaltyJob_" + timestampUtc.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".log");
            string entry = timestampUtc.ToString(
                    "yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture) +
                " level=" + level +
                " event=" + eventName +
                (string.IsNullOrEmpty(details) ? string.Empty : " " + details);

            lock (FileLock)
            {
                using (StreamWriter writer = new StreamWriter(filePath, true, new UTF8Encoding(false)))
                {
                    writer.WriteLine(entry);
                    writer.Flush();
                }
            }
        }

        private static string FormatValue(string value)
        {
            if (value == null)
                return "\"\"";

            StringBuilder escaped = new StringBuilder(value.Length + 2);
            escaped.Append('"');
            foreach (char character in value)
            {
                switch (character)
                {
                    case '\\': escaped.Append("\\\\"); break;
                    case '"': escaped.Append("\\\""); break;
                    case '\r': escaped.Append("\\r"); break;
                    case '\n': escaped.Append("\\n"); break;
                    case '\t': escaped.Append("\\t"); break;
                    default: escaped.Append(character); break;
                }
            }
            escaped.Append('"');
            return escaped.ToString();
        }
    }
}
