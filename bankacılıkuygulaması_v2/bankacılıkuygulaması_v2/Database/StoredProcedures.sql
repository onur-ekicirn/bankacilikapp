-- =============================================
-- Para Transferi Stored Procedure
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_TransferMoney]
    @FromAccountId INT,
    @ToAccountNumber NVARCHAR(20),
    @Amount DECIMAL(18,2),
    @Description NVARCHAR(500) = NULL,
    @ResultCode INT OUTPUT,
    @ResultMessage NVARCHAR(500) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET TRANSACTION ISOLATION LEVEL SERIALIZABLE;
    
    BEGIN TRANSACTION;
    
    BEGIN TRY
        -- Gönderen hesabı kontrol et
        DECLARE @FromBalance DECIMAL(18,2);
        DECLARE @ToAccountId INT;
        
        SELECT @FromBalance = Balance, @ToAccountId = AccountId
        FROM Accounts
        WHERE AccountId = @FromAccountId AND IsActive = 1;
        
        IF @FromBalance IS NULL
        BEGIN
            SET @ResultCode = -1;
            SET @ResultMessage = 'Gönderen hesap bulunamadı veya aktif değil.';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Alıcı hesabı kontrol et
        DECLARE @ToBalance DECIMAL(18,2);
        
        SELECT @ToBalance = Balance, @ToAccountId = AccountId
        FROM Accounts
        WHERE AccountNumber = @ToAccountNumber AND IsActive = 1;
        
        IF @ToBalance IS NULL
        BEGIN
            SET @ResultCode = -2;
            SET @ResultMessage = 'Alıcı hesap bulunamadı veya aktif değil.';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Aynı hesaba transfer kontrolü
        IF @FromAccountId = @ToAccountId
        BEGIN
            SET @ResultCode = -3;
            SET @ResultMessage = 'Aynı hesaba transfer yapılamaz.';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Bakiye kontrolü
        IF @FromBalance < @Amount
        BEGIN
            SET @ResultCode = -4;
            SET @ResultMessage = 'Yetersiz bakiye.';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Tutar kontrolü
        IF @Amount <= 0
        BEGIN
            SET @ResultCode = -5;
            SET @ResultMessage = 'Geçersiz tutar.';
            ROLLBACK TRANSACTION;
            RETURN;
        END
        
        -- Gönderen hesaptan para çek
        UPDATE Accounts
        SET Balance = Balance - @Amount
        WHERE AccountId = @FromAccountId;
        
        -- Alıcı hesaba para yatır
        UPDATE Accounts
        SET Balance = Balance + @Amount
        WHERE AccountId = @ToAccountId;
        
        -- Gönderen hesap için işlem kaydı
        DECLARE @NewFromBalance DECIMAL(18,2) = @FromBalance - @Amount;
        INSERT INTO Transactions (AccountId, ToAccountNumber, TransactionType, Amount, BalanceAfterTransaction, Description, TransactionDate, Status)
        VALUES (@FromAccountId, @ToAccountNumber, 'Transfer', @Amount, @NewFromBalance, 
                ISNULL(@Description, 'Para Transferi'), GETDATE(), 'Başarılı');
        
        -- Alıcı hesap için işlem kaydı
        DECLARE @NewToBalance DECIMAL(18,2) = @ToBalance + @Amount;
        INSERT INTO Transactions (AccountId, ToAccountNumber, TransactionType, Amount, BalanceAfterTransaction, Description, TransactionDate, Status)
        VALUES (@ToAccountId, NULL, 'Para Yatırma', @Amount, @NewToBalance, 
                ISNULL(@Description, 'Para Transferi'), GETDATE(), 'Başarılı');
        
        COMMIT TRANSACTION;
        
        SET @ResultCode = 0;
        SET @ResultMessage = 'Transfer başarıyla tamamlandı.';
        
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @ResultCode = -99;
        SET @ResultMessage = 'Transfer sırasında bir hata oluştu: ' + ERROR_MESSAGE();
    END CATCH
END
GO

-- =============================================
-- İşlem Geçmişi Getir Stored Procedure
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetTransactionHistory]
    @AccountId INT,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        TransactionId,
        AccountId,
        ToAccountNumber,
        TransactionType,
        Amount,
        BalanceAfterTransaction,
        Description,
        TransactionDate,
        Status
    FROM Transactions
    WHERE AccountId = @AccountId
        AND (@StartDate IS NULL OR TransactionDate >= @StartDate)
        AND (@EndDate IS NULL OR TransactionDate <= @EndDate)
    ORDER BY TransactionDate DESC;
END
GO

-- =============================================
-- Kullanıcı İşlem Geçmişi Getir Stored Procedure
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[sp_GetUserTransactionHistory]
    @UserId INT,
    @StartDate DATETIME = NULL,
    @EndDate DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TransactionId,
        t.AccountId,
        a.AccountNumber,
        t.ToAccountNumber,
        t.TransactionType,
        t.Amount,
        t.BalanceAfterTransaction,
        t.Description,
        t.TransactionDate,
        t.Status
    FROM Transactions t
    INNER JOIN Accounts a ON t.AccountId = a.AccountId
    WHERE a.UserId = @UserId
        AND (@StartDate IS NULL OR t.TransactionDate >= @StartDate)
        AND (@EndDate IS NULL OR t.TransactionDate <= @EndDate)
    ORDER BY t.TransactionDate DESC;
END
GO

