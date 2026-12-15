SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH(N'dbo.LoanApplications', N'DeclaredMonthlyIncome') IS NULL
    BEGIN
        ALTER TABLE dbo.LoanApplications
            ADD DeclaredMonthlyIncome DECIMAL(18,2) NULL;
    END;

    IF COL_LENGTH(N'dbo.LoanApplications', N'DeclaredMonthlyExpenses') IS NULL
    BEGIN
        ALTER TABLE dbo.LoanApplications
            ADD DeclaredMonthlyExpenses DECIMAL(18,2) NULL;
    END;

    IF COL_LENGTH(N'dbo.LoanApplications', N'BorrowerRevisionMessage') IS NULL
    BEGIN
        ALTER TABLE dbo.LoanApplications
            ADD BorrowerRevisionMessage NVARCHAR(500) NULL;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.LoanApplications')
          AND name = N'CK_LoanApplications_Status'
    )
    BEGIN
        ALTER TABLE dbo.LoanApplications
            DROP CONSTRAINT CK_LoanApplications_Status;
    END;

    ALTER TABLE dbo.LoanApplications WITH CHECK
        ADD CONSTRAINT CK_LoanApplications_Status
        CHECK (ApplicationStatus IN
            (N'Pending', N'Under Review', N'Needs Revision', N'Approved',
             N'Rejected', N'Cancelled', N'Released'));

    ALTER TABLE dbo.LoanApplications
        CHECK CONSTRAINT CK_LoanApplications_Status;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
