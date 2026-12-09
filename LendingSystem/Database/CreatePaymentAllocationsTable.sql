SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.PaymentAllocations', N'U') IS NULL
    BEGIN
        IF OBJECT_ID(N'dbo.Payments', N'U') IS NULL
        BEGIN
            THROW 50001, 'Table dbo.Payments does not exist.', 1;
        END;

        IF OBJECT_ID(N'dbo.PaymentSchedules', N'U') IS NULL
        BEGIN
            THROW 50002, 'Table dbo.PaymentSchedules does not exist.', 1;
        END;

        CREATE TABLE dbo.PaymentAllocations
        (
            AllocationId INT IDENTITY(1,1) NOT NULL,
            PaymentId INT NOT NULL,
            ScheduleId INT NOT NULL,
            ServiceChargePaid DECIMAL(18,2) NOT NULL
                CONSTRAINT DF_PaymentAllocations_ServiceChargePaid DEFAULT (0),
            InterestPaid DECIMAL(18,2) NOT NULL
                CONSTRAINT DF_PaymentAllocations_InterestPaid DEFAULT (0),
            PrincipalPaid DECIMAL(18,2) NOT NULL
                CONSTRAINT DF_PaymentAllocations_PrincipalPaid DEFAULT (0),
            AllocationAmount DECIMAL(18,2) NOT NULL,

            CONSTRAINT PK_PaymentAllocations
                PRIMARY KEY (AllocationId),
            CONSTRAINT FK_PaymentAllocations_Payments
                FOREIGN KEY (PaymentId)
                REFERENCES dbo.Payments (PaymentId),
            CONSTRAINT FK_PaymentAllocations_PaymentSchedules
                FOREIGN KEY (ScheduleId)
                REFERENCES dbo.PaymentSchedules (ScheduleId),
            CONSTRAINT UQ_PaymentAllocations_PaymentId_ScheduleId
                UNIQUE (PaymentId, ScheduleId),
            CONSTRAINT CK_PaymentAllocations_ServiceChargePaid_Nonnegative
                CHECK (ServiceChargePaid >= 0),
            CONSTRAINT CK_PaymentAllocations_InterestPaid_Nonnegative
                CHECK (InterestPaid >= 0),
            CONSTRAINT CK_PaymentAllocations_PrincipalPaid_Nonnegative
                CHECK (PrincipalPaid >= 0),
            CONSTRAINT CK_PaymentAllocations_AllocationAmount_Positive
                CHECK (AllocationAmount > 0),
            CONSTRAINT CK_PaymentAllocations_AllocationAmount_Total
                CHECK (AllocationAmount = ServiceChargePaid + InterestPaid + PrincipalPaid)
        );
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
