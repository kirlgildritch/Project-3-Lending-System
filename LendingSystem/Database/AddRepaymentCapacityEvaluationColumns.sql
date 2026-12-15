SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.LoanEvaluations', N'U') IS NULL
    BEGIN
        THROW 51000, 'The dbo.LoanEvaluations table was not found.', 1;
    END;

    IF COL_LENGTH(N'dbo.LoanEvaluations', N'MonthlyIncome') IS NULL
        ALTER TABLE dbo.LoanEvaluations ADD MonthlyIncome DECIMAL(18, 2) NULL;

    IF COL_LENGTH(N'dbo.LoanEvaluations', N'MonthlyExpenses') IS NULL
        ALTER TABLE dbo.LoanEvaluations ADD MonthlyExpenses DECIMAL(18, 2) NULL;

    IF COL_LENGTH(N'dbo.LoanEvaluations', N'ExistingMonthlyObligations') IS NULL
        ALTER TABLE dbo.LoanEvaluations ADD ExistingMonthlyObligations DECIMAL(18, 2) NULL;

    IF COL_LENGTH(N'dbo.LoanEvaluations', N'ProposedMonthlyPayment') IS NULL
        ALTER TABLE dbo.LoanEvaluations ADD ProposedMonthlyPayment DECIMAL(18, 2) NULL;

    IF COL_LENGTH(N'dbo.LoanEvaluations', N'RemainingMonthlyIncome') IS NULL
        ALTER TABLE dbo.LoanEvaluations ADD RemainingMonthlyIncome DECIMAL(18, 2) NULL;

    IF COL_LENGTH(N'dbo.LoanEvaluations', N'DebtToIncomeRatio') IS NULL
        ALTER TABLE dbo.LoanEvaluations ADD DebtToIncomeRatio DECIMAL(18, 2) NULL;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
