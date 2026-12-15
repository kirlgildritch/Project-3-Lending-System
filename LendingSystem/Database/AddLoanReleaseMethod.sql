IF COL_LENGTH('dbo.Loans', 'ReleaseMethod') IS NULL
BEGIN
    ALTER TABLE dbo.Loans
        ADD ReleaseMethod NVARCHAR(30) NULL;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE name = 'CK_Loans_ReleaseMethod'
      AND parent_object_id = OBJECT_ID('dbo.Loans')
)
BEGIN
    ALTER TABLE dbo.Loans WITH CHECK
        ADD CONSTRAINT CK_Loans_ReleaseMethod
        CHECK (ReleaseMethod IS NULL OR ReleaseMethod IN (N'Cash', N'Bank transfer'));
END;
GO
