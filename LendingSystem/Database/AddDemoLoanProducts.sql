/*
    Adds sample loan products to an existing LendingSystemDB.
    Safe to rerun: products, terms, and documents are checked before insert.
*/
SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @ProductId int;

    -- Short-term emergency borrowing.
    SELECT @ProductId = LoanProductId
    FROM dbo.LoanProducts
    WHERE ProductName = N'Emergency Loan';

    IF @ProductId IS NULL
    BEGIN
        INSERT dbo.LoanProducts
            (ProductName, InterestRate, InterestType, InterestMethod, ServiceCharge,
             MinimumAmount, MaximumAmount, GracePeriodDays, PenaltyRate, IsActive,
             RequiresCollateral, CollateralDescription)
        VALUES
            (N'Emergency Loan', 18, N'Fixed', N'Flat Rate', 100,
             1000, 30000, 5, 2, 1, 0, NULL);
        SET @ProductId = CONVERT(int, SCOPE_IDENTITY());
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 3)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 3);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 6)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 6);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Government-issued ID')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Government-issued ID', 1);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Proof of income')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Proof of income', 1);

    -- Financing for school-related expenses.
    SET @ProductId = NULL;
    SELECT @ProductId = LoanProductId
    FROM dbo.LoanProducts
    WHERE ProductName = N'Education Loan';

    IF @ProductId IS NULL
    BEGIN
        INSERT dbo.LoanProducts
            (ProductName, InterestRate, InterestType, InterestMethod, ServiceCharge,
             MinimumAmount, MaximumAmount, GracePeriodDays, PenaltyRate, IsActive,
             RequiresCollateral, CollateralDescription)
        VALUES
            (N'Education Loan', 10, N'Fixed', N'Flat Rate', 150,
             5000, 80000, 7, 2, 1, 0, NULL);
        SET @ProductId = CONVERT(int, SCOPE_IDENTITY());
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 6)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 6);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 12)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 12);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 18)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 18);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Government-issued ID')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Government-issued ID', 1);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Proof of enrollment')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Proof of enrollment', 1);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Proof of income')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Proof of income', 1);

    -- Working capital for small businesses.
    SET @ProductId = NULL;
    SELECT @ProductId = LoanProductId
    FROM dbo.LoanProducts
    WHERE ProductName = N'Small Business Loan';

    IF @ProductId IS NULL
    BEGIN
        INSERT dbo.LoanProducts
            (ProductName, InterestRate, InterestType, InterestMethod, ServiceCharge,
             MinimumAmount, MaximumAmount, GracePeriodDays, PenaltyRate, IsActive,
             RequiresCollateral, CollateralDescription)
        VALUES
            (N'Small Business Loan', 14, N'Fixed', N'Flat Rate', 300,
             10000, 200000, 7, 2, 1, 0, NULL);
        SET @ProductId = CONVERT(int, SCOPE_IDENTITY());
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 6)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 6);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 12)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 12);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductTerms WHERE LoanProductId = @ProductId AND TermMonths = 24)
        INSERT dbo.LoanProductTerms (LoanProductId, TermMonths) VALUES (@ProductId, 24);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Government-issued ID')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Government-issued ID', 1);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Business permit')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Business permit', 1);
    IF NOT EXISTS (SELECT 1 FROM dbo.LoanProductDocuments WHERE LoanProductId = @ProductId AND DocumentName = N'Proof of income')
        INSERT dbo.LoanProductDocuments (LoanProductId, DocumentName, IsRequired) VALUES (@ProductId, N'Proof of income', 1);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
