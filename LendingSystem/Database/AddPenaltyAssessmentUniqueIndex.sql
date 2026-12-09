SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Penalties', N'U') IS NULL
        THROW 51000, 'Cannot create the penalty assessment index: dbo.Penalties does not exist.', 1;

    IF COL_LENGTH(N'dbo.Penalties', N'ScheduleId') IS NULL
       OR COL_LENGTH(N'dbo.Penalties', N'PenaltyDate') IS NULL
        THROW 51001, 'Cannot create the penalty assessment index: dbo.Penalties must contain ScheduleId and PenaltyDate columns.', 1;

    DECLARE @DuplicateKeys NVARCHAR(MAX);

    SELECT @DuplicateKeys = STUFF((
        SELECT N'; (ScheduleId=' + CONVERT(NVARCHAR(20), duplicates.ScheduleId)
             + N', PenaltyDate=' + CONVERT(NVARCHAR(33), duplicates.PenaltyDate, 126)
             + N', Count=' + CONVERT(NVARCHAR(20), duplicates.DuplicateCount) + N')'
        FROM (
            SELECT ScheduleId, PenaltyDate, COUNT_BIG(*) AS DuplicateCount
            FROM dbo.Penalties
            WHERE ScheduleId IS NOT NULL
            GROUP BY ScheduleId, PenaltyDate
            HAVING COUNT_BIG(*) > 1
        ) AS duplicates
        ORDER BY duplicates.ScheduleId, duplicates.PenaltyDate
        FOR XML PATH(N''), TYPE
    ).value(N'.', N'NVARCHAR(MAX)'), 1, 2, N'');

    IF @DuplicateKeys IS NOT NULL
    BEGIN
        DECLARE @DuplicateError NVARCHAR(2048) =
            LEFT(N'Duplicate non-NULL penalty assessment keys exist. Resolve them manually; no records were changed: '
                + @DuplicateKeys, 2048);
        THROW 51002, @DuplicateError, 1;
    END;

    DECLARE @EquivalentIndexExists BIT = 0;

    SELECT TOP (1) @EquivalentIndexExists = 1
    FROM sys.indexes AS i
    WHERE i.object_id = OBJECT_ID(N'dbo.Penalties')
      AND i.is_unique = 1
      AND i.has_filter = 1
      AND i.is_disabled = 0
      AND i.is_hypothetical = 0
      AND LOWER(REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(i.filter_definition,
          N' ', N''), N'[', N''), N']', N''), N'(', N''), N')', N''))
          = N'scheduleidisnotnull'
      AND 2 = (
          SELECT COUNT(*)
          FROM sys.index_columns AS ic
          WHERE ic.object_id = i.object_id
            AND ic.index_id = i.index_id
            AND ic.key_ordinal > 0
      )
      AND EXISTS (
          SELECT 1
          FROM sys.index_columns AS ic
          JOIN sys.columns AS c
            ON c.object_id = ic.object_id AND c.column_id = ic.column_id
          WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
            AND ic.key_ordinal = 1 AND c.name = N'ScheduleId'
      )
      AND EXISTS (
          SELECT 1
          FROM sys.index_columns AS ic
          JOIN sys.columns AS c
            ON c.object_id = ic.object_id AND c.column_id = ic.column_id
          WHERE ic.object_id = i.object_id AND ic.index_id = i.index_id
            AND ic.key_ordinal = 2 AND c.name = N'PenaltyDate'
      );

    IF @EquivalentIndexExists = 0
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX UX_Penalties_ScheduleId_PenaltyDate
            ON dbo.Penalties (ScheduleId, PenaltyDate)
            WHERE ScheduleId IS NOT NULL;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
