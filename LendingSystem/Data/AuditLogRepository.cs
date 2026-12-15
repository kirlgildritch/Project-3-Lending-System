using LendingSystem.Models;
using LendingSystem.Security;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace LendingSystem.Data
{
    internal sealed class AuditLogRepository
    {
        // Recheck the persisted account for every read, including details and export.
        private const string Authorize = @"
            IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserId = @AdminId AND IsActive = 1 AND [Role] = N'Admin')
                THROW 51002, 'Audit access denied.', 1;
            ";

        private const string Columns = @"
            SELECT AuditLogId, OccurredAt, COALESCE(Username, N'Unauthenticated'), [Role],
                   [Action], Module, Result, RecordType + COALESCE(' #' + CONVERT(varchar(12), RecordId), '')
            FROM dbo.AuditLogs ";

        private const string Filter = @"
            WHERE AuditLogId <= @Snapshot
              AND (@From IS NULL OR OccurredAt >= @From)
              AND (@To IS NULL OR OccurredAt < DATEADD(day, 1, @To))
              AND (@User IS NULL OR Username = @User)
              AND (@Action IS NULL OR [Action] = @Action)
              AND (@Module IS NULL OR Module = @Module)
              AND (@Search IS NULL OR AuditLogId = TRY_CONVERT(bigint, @Search)
                   OR RecordId = TRY_CONVERT(int, @Search)
                   OR CHARINDEX(@Search, CONCAT(Username, ' ', [Role], ' ', [Action], ' ', Module, ' ',
                       Result, ' ', RecordType, ' #', RecordId)) > 0) ";

        private const string Order = " ORDER BY OccurredAt DESC, AuditLogId DESC ";

        private static SqlCommand CreateCommand(SqlConnection connection, string sql)
        {
            if (!UserSession.IsActiveAdmin)
                throw new UnauthorizedAccessException();

            var command = new SqlCommand(Authorize + sql, connection);
            command.Parameters.Add("@AdminId", SqlDbType.Int).Value = UserSession.CurrentUser.UserId;
            return command;
        }

        private static void AddFilters(SqlCommand command, AuditFilter filter, long? snapshot)
        {
            var p = command.Parameters;
            p.Add("@Snapshot", SqlDbType.BigInt).Value = (object)snapshot ?? DBNull.Value;
            p.Add("@From", SqlDbType.Date).Value = (object)filter.From ?? DBNull.Value;
            p.Add("@To", SqlDbType.Date).Value = (object)filter.To ?? DBNull.Value;
            p.Add("@User", SqlDbType.NVarChar, 50).Value = (object)filter.Username ?? DBNull.Value;
            p.Add("@Action", SqlDbType.NVarChar, 60).Value = (object)filter.Action ?? DBNull.Value;
            p.Add("@Module", SqlDbType.NVarChar, 40).Value = (object)filter.Module ?? DBNull.Value;
            p.Add("@Search", SqlDbType.NVarChar, 150).Value =
                string.IsNullOrWhiteSpace(filter.Search) ? (object)DBNull.Value : filter.Search.Trim();
        }

        internal AuditPage GetPage(AuditFilter filter, int page, long? snapshot, bool loadOptions)
        {
            const string query = @"
                DECLARE @Today date = CAST(SYSDATETIME() AS date);
                IF @Snapshot IS NULL SET @Snapshot = ISNULL((SELECT MAX(AuditLogId) FROM dbo.AuditLogs), 0);
                SELECT @Snapshot, @Today,
                    ISNULL((SELECT MIN(OccurredAt) FROM dbo.AuditLogs), @Today),
                    COUNT_BIG(*), COUNT(DISTINCT UserId),
                    COUNT_BIG(CASE WHEN Module = N'Authentication' AND [Action] = N'Sign in' AND Result = 'Failed' THEN 1 END)
                FROM dbo.AuditLogs
                WHERE OccurredAt >= @Today AND OccurredAt < DATEADD(day,1,@Today);

                SELECT COUNT_BIG(*) FROM dbo.AuditLogs " + Filter + @" OPTION (RECOMPILE);
                " + Columns + Filter + Order + @" OFFSET @Offset ROWS FETCH NEXT @Limit ROWS ONLY OPTION (RECOMPILE);
                IF @Options = 1
                BEGIN
                    SELECT DISTINCT Username FROM dbo.AuditLogs WHERE Username IS NOT NULL ORDER BY Username;
                    SELECT DISTINCT [Action] FROM dbo.AuditLogs ORDER BY [Action];
                    SELECT DISTINCT Module FROM dbo.AuditLogs ORDER BY Module;
                END;";

            using (var connection = DatabaseConnection.GetConnection())
            using (var command = CreateCommand(connection, query))
            {
                AddFilters(command, filter, snapshot);
                command.Parameters.Add("@Offset", SqlDbType.BigInt).Value = (page - 1L) * AuditPage.PageSize;
                command.Parameters.Add("@Limit", SqlDbType.Int).Value = AuditPage.PageSize;
                command.Parameters.Add("@Options", SqlDbType.Bit).Value = loadOptions;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    reader.Read();
                    var result = new AuditPage
                    {
                        Number = page,
                        SnapshotId = reader.GetInt64(0),
                        Today = reader.GetDateTime(1),
                        FirstDate = reader.GetDateTime(2).Date,
                        ActivitiesToday = reader.GetInt64(3),
                        ActiveUsersToday = reader.GetInt32(4),
                        FailedLoginsToday = reader.GetInt64(5)
                    };
                    reader.NextResult();
                    reader.Read();
                    result.Total = reader.GetInt64(0);
                    reader.NextResult();
                    while (reader.Read())
                        result.Records.Add(ReadLog(reader));

                    if (loadOptions)
                    {
                        result.Users = ReadOptions(reader);
                        result.Actions = ReadOptions(reader);
                        result.Modules = ReadOptions(reader);
                    }
                    return result;
                }
            }
        }

        private static string[] ReadOptions(SqlDataReader reader)
        {
            var values = new List<string>();
            reader.NextResult();
            while (reader.Read())
                values.Add(reader.GetString(0));
            return values.ToArray();
        }

        private static AuditLog ReadLog(SqlDataReader reader)
        {
            return new AuditLog
            {
                Id = reader.GetInt64(0),
                OccurredAt = reader.GetDateTime(1),
                Username = reader.GetString(2),
                Role = reader.IsDBNull(3) ? "—" : reader.GetString(3),
                Action = reader.GetString(4),
                Module = reader.GetString(5),
                Result = reader.GetString(6),
                Record = reader.GetString(7)
            };
        }

        internal AuditLog GetDetails(long id)
        {
            const string query = Columns + @" WHERE AuditLogId = @Id;
                DECLARE @Before nvarchar(2000), @After nvarchar(2000);
                SELECT @Before = BeforeState, @After = AfterState FROM dbo.AuditLogs WHERE AuditLogId = @Id;
                SELECT COALESCE(b.[key], a.[key]), b.value, a.value
                FROM OPENJSON(@Before) b FULL JOIN OPENJSON(@After) a ON b.[key] = a.[key]
                WHERE b.value <> a.value OR (b.value IS NULL AND a.value IS NOT NULL)
                    OR (b.value IS NOT NULL AND a.value IS NULL)
                ORDER BY 1;";

            using (var connection = DatabaseConnection.GetConnection())
            using (var command = CreateCommand(connection, query))
            {
                command.Parameters.Add("@Id", SqlDbType.BigInt).Value = id;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        throw new InvalidOperationException("Audit record unavailable.");

                    var record = ReadLog(reader);
                    reader.NextResult();
                    while (reader.Read())
                        record.Changes.Add(new AuditChange
                        {
                            Field = reader.GetString(0),
                            Previous = reader.IsDBNull(1) ? "—" : reader.GetString(1),
                            Current = reader.IsDBNull(2) ? "—" : reader.GetString(2)
                        });
                    return record;
                }
            }
        }

        internal IEnumerable<AuditLog> ReadForExport(AuditFilter filter, long snapshot)
        {
            using (var connection = DatabaseConnection.GetConnection())
            using (var command = CreateCommand(connection, Columns + Filter + Order + " OPTION (RECOMPILE);"))
            {
                AddFilters(command, filter, snapshot);
                connection.Open();
                using (var reader = command.ExecuteReader())
                    while (reader.Read())
                        yield return ReadLog(reader);
            }
        }
    }
}
