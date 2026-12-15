SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.OnlineLoanSubmissions', 'DeclaredMonthlyIncome') IS NULL
    ALTER TABLE dbo.OnlineLoanSubmissions ADD DeclaredMonthlyIncome decimal(18,2) NULL;

IF COL_LENGTH('dbo.OnlineLoanSubmissions', 'DeclaredMonthlyExpenses') IS NULL
    ALTER TABLE dbo.OnlineLoanSubmissions ADD DeclaredMonthlyExpenses decimal(18,2) NULL;

COMMIT TRANSACTION;
