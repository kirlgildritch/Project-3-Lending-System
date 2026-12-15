-- Run once per database before deploying the audit-enabled client.
SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.AuditLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditLogs
    (
        AuditLogId bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditLogs PRIMARY KEY,
        OccurredAt datetime2(3) NOT NULL CONSTRAINT DF_AuditLogs_Time DEFAULT SYSDATETIME(),
        UserId int NULL,
        Username nvarchar(50) NULL,
        [Role] nvarchar(30) NULL,
        Module nvarchar(40) NOT NULL,
        [Action] nvarchar(60) NOT NULL,
        Result varchar(10) NOT NULL CONSTRAINT CK_AuditLogs_Result CHECK (Result IN ('Success','Failed')),
        RecordType nvarchar(40) NOT NULL,
        RecordId int NULL,
        BeforeState nvarchar(2000) NULL CONSTRAINT CK_AuditLogs_Before CHECK (ISJSON(BeforeState) = 1),
        AfterState nvarchar(2000) NULL CONSTRAINT CK_AuditLogs_After CHECK (ISJSON(AfterState) = 1)
    );

    CREATE INDEX IX_AuditLogs_Time ON dbo.AuditLogs(OccurredAt DESC, AuditLogId DESC)
        INCLUDE (UserId, Username, Module, [Action], Result);
END;

IF OBJECT_ID(N'dbo.TR_AuditLogs_AppendOnly', N'TR') IS NULL
    EXEC(N'CREATE TRIGGER dbo.TR_AuditLogs_AppendOnly ON dbo.AuditLogs
        INSTEAD OF UPDATE, DELETE AS
        BEGIN
            SET NOCOUNT ON;
            THROW 51001, ''Audit records are read-only.'', 1;
        END;');

COMMIT TRANSACTION;
