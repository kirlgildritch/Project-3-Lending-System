SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.Loans', 'InterestType') IS NULL
        ALTER TABLE dbo.Loans ADD InterestType NVARCHAR(20) NULL;

    IF COL_LENGTH('dbo.Loans', 'ServiceCharge') IS NULL
        ALTER TABLE dbo.Loans ADD ServiceCharge DECIMAL(18, 2) NULL;

    IF COL_LENGTH('dbo.Loans', 'GracePeriodDays') IS NULL
        ALTER TABLE dbo.Loans ADD GracePeriodDays INT NULL;

    IF COL_LENGTH('dbo.Loans', 'PenaltyRate') IS NULL
        ALTER TABLE dbo.Loans ADD PenaltyRate DECIMAL(9, 4) NULL;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
