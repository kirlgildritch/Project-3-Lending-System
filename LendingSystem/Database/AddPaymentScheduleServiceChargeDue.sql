SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF COL_LENGTH('dbo.PaymentSchedules', 'ServiceChargeDue') IS NULL
    BEGIN
        ALTER TABLE dbo.PaymentSchedules
            ADD ServiceChargeDue DECIMAL(18, 2) NOT NULL
                CONSTRAINT DF_PaymentSchedules_ServiceChargeDue DEFAULT (0) WITH VALUES;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
