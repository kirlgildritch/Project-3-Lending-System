SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Loans', 'DisbursementReference') IS NULL
    ALTER TABLE dbo.Loans ADD DisbursementReference NVARCHAR(100) NULL;

IF COL_LENGTH('dbo.Loans', 'DisbursementRemarks') IS NULL
    ALTER TABLE dbo.Loans ADD DisbursementRemarks NVARCHAR(500) NULL;

COMMIT TRANSACTION;
