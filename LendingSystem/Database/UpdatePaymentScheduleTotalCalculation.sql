SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.PaymentSchedules', N'U') IS NULL
    BEGIN
        THROW 50001, 'Table dbo.PaymentSchedules does not exist.', 1;
    END;

    DECLARE @currentDefinition NVARCHAR(MAX);
    DECLARE @normalizedDefinition NVARCHAR(MAX);
    DECLARE @isDisabled BIT;
    DECLARE @isNotTrusted BIT;

    SELECT
        @currentDefinition = definition,
        @isDisabled = is_disabled,
        @isNotTrusted = is_not_trusted
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.PaymentSchedules', N'U')
      AND name = N'CK_PaymentSchedules_TotalCalculation';

    IF @currentDefinition IS NOT NULL
    BEGIN
        SET @normalizedDefinition = LOWER(@currentDefinition);
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, N'[', N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, N']', N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, N'(', N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, N')', N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, N' ', N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, NCHAR(9), N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, NCHAR(10), N'');
        SET @normalizedDefinition = REPLACE(@normalizedDefinition, NCHAR(13), N'');
    END;

    IF @currentDefinition IS NULL
       OR @normalizedDefinition <> N'totaldue=principaldue+interestdue+servicechargedue'
       OR @isDisabled = 1
       OR @isNotTrusted = 1
    BEGIN
        IF @currentDefinition IS NOT NULL
        BEGIN
            ALTER TABLE dbo.PaymentSchedules
                DROP CONSTRAINT CK_PaymentSchedules_TotalCalculation;
        END;

        ALTER TABLE dbo.PaymentSchedules WITH CHECK
            ADD CONSTRAINT CK_PaymentSchedules_TotalCalculation
            CHECK (TotalDue = PrincipalDue + InterestDue + ServiceChargeDue);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
