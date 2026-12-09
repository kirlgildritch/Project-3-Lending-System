SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.LoanApplicationDocuments', N'DocumentNameSnapshot') IS NULL
    BEGIN
        ALTER TABLE dbo.LoanApplicationDocuments
            ADD DocumentNameSnapshot NVARCHAR(150) NULL;
    END;

    IF COL_LENGTH(N'dbo.LoanApplicationDocuments', N'IsRequiredSnapshot') IS NULL
    BEGIN
        ALTER TABLE dbo.LoanApplicationDocuments
            ADD IsRequiredSnapshot BIT NULL;
    END;

    IF COL_LENGTH(N'dbo.LoanApplicationDocuments', N'ReviewStatus') IS NULL
    BEGIN
        ALTER TABLE dbo.LoanApplicationDocuments
            ADD ReviewStatus NVARCHAR(30) NULL;
    END;

    EXEC sys.sp_executesql N'
        UPDATE dbo.LoanApplicationDocuments
        SET ReviewStatus = CASE
            WHEN IsSubmitted = 1 THEN N''Submitted''
            ELSE N''Not Submitted''
        END
        WHERE ReviewStatus IS NULL;';

    IF EXISTS
    (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.LoanApplicationDocuments')
          AND name = N'ReviewStatus'
          AND is_nullable = 1
    )
    BEGIN
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.LoanApplicationDocuments
                ALTER COLUMN ReviewStatus NVARCHAR(30) NOT NULL;';
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.default_constraints AS dc
        INNER JOIN sys.columns AS c
            ON c.object_id = dc.parent_object_id
           AND c.column_id = dc.parent_column_id
        WHERE dc.parent_object_id = OBJECT_ID(N'dbo.LoanApplicationDocuments')
          AND c.name = N'ReviewStatus'
    )
    BEGIN
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.LoanApplicationDocuments
                ADD CONSTRAINT DF_LoanApplicationDocuments_ReviewStatus
                DEFAULT (N''Not Submitted'') FOR ReviewStatus;';
    END;

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.LoanApplicationDocuments')
          AND name = N'CK_LoanApplicationDocuments_ReviewStatus'
    )
    BEGIN
        EXEC sys.sp_executesql N'
            ALTER TABLE dbo.LoanApplicationDocuments WITH CHECK
                ADD CONSTRAINT CK_LoanApplicationDocuments_ReviewStatus
                CHECK (ReviewStatus IN
                    (N''Not Submitted'', N''Submitted'', N''Under Review'', N''Accepted'', N''Needs Resubmission''));';
    END;

    EXEC sys.sp_executesql N'
        ALTER TABLE dbo.LoanApplicationDocuments
            CHECK CONSTRAINT CK_LoanApplicationDocuments_ReviewStatus;';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
    BEGIN
        ROLLBACK TRANSACTION;
    END;

    THROW;
END CATCH;
