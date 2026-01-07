USE LoanEligibilityDB;
GO

-- =============================================
-- Stored Procedure: Get Customer by ID
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_GetCustomer')
    DROP PROCEDURE SP_GetCustomer;
GO

CREATE PROCEDURE SP_GetCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CustomerId,
        FirstName,
        LastName,
        Email,
        Phone,
        MonthlyIncome,
        CreatedDate,
        UpdatedDate
    FROM Customers
    WHERE CustomerId = @CustomerId;
END
GO

-- =============================================
-- Stored Procedure: Get All Customers
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_GetAllCustomers')
    DROP PROCEDURE SP_GetAllCustomers;
GO

CREATE PROCEDURE SP_GetAllCustomers
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        CustomerId,
        FirstName,
        LastName,
        Email,
        Phone,
        MonthlyIncome,
        CreatedDate,
        UpdatedDate
    FROM Customers
    ORDER BY CreatedDate DESC;
END
GO

-- =============================================
-- Stored Procedure: Create Customer
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_CreateCustomer')
    DROP PROCEDURE SP_CreateCustomer;
GO

CREATE PROCEDURE SP_CreateCustomer
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(150),
    @Phone NVARCHAR(20),
    @MonthlyIncome DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO Customers (FirstName, LastName, Email, Phone, MonthlyIncome)
        VALUES (@FirstName, @LastName, @Email, @Phone, @MonthlyIncome);
        
        SELECT SCOPE_IDENTITY() AS CustomerId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Update Customer
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_UpdateCustomer')
    DROP PROCEDURE SP_UpdateCustomer;
GO

CREATE PROCEDURE SP_UpdateCustomer
    @CustomerId INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(150),
    @Phone NVARCHAR(20),
    @MonthlyIncome DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        UPDATE Customers
        SET 
            FirstName = @FirstName,
            LastName = @LastName,
            Email = @Email,
            Phone = @Phone,
            MonthlyIncome = @MonthlyIncome,
            UpdatedDate = GETDATE()
        WHERE CustomerId = @CustomerId;
        
        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Delete Customer
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_DeleteCustomer')
    DROP PROCEDURE SP_DeleteCustomer;
GO

CREATE PROCEDURE SP_DeleteCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        DELETE FROM Customers
        WHERE CustomerId = @CustomerId;
        
        SELECT @@ROWCOUNT AS RowsAffected;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Save Loan Application
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_SaveLoanApplication')
    DROP PROCEDURE SP_SaveLoanApplication;
GO

CREATE PROCEDURE SP_SaveLoanApplication
    @CustomerId INT,
    @LoanAmount DECIMAL(18,2),
    @InterestRate DECIMAL(5,2),
    @TenureMonths INT,
    @EMI DECIMAL(18,2),
    @EMIToIncomeRatio DECIMAL(5,2),
    @EligibilityStatus NVARCHAR(20),
    @RiskLevel NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        INSERT INTO LoanApplications 
        (CustomerId, LoanAmount, InterestRate, TenureMonths, EMI, 
         EMIToIncomeRatio, EligibilityStatus, RiskLevel)
        VALUES 
        (@CustomerId, @LoanAmount, @InterestRate, @TenureMonths, @EMI,
         @EMIToIncomeRatio, @EligibilityStatus, @RiskLevel);
        
        SELECT SCOPE_IDENTITY() AS ApplicationId;
    END TRY
    BEGIN CATCH
        THROW;
    END CATCH
END
GO

-- =============================================
-- Stored Procedure: Get Loan Applications by Customer
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE type = 'P' AND name = 'SP_GetLoanApplicationsByCustomer')
    DROP PROCEDURE SP_GetLoanApplicationsByCustomer;
GO

CREATE PROCEDURE SP_GetLoanApplicationsByCustomer
    @CustomerId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        la.ApplicationId,
        la.CustomerId,
        la.LoanAmount,
        la.InterestRate,
        la.TenureMonths,
        la.EMI,
        la.EMIToIncomeRatio,
        la.EligibilityStatus,
        la.RiskLevel,
        la.ApplicationDate,
        c.FirstName,
        c.LastName,
        c.Email,
        c.MonthlyIncome
    FROM LoanApplications la
    INNER JOIN Customers c ON la.CustomerId = c.CustomerId
    WHERE la.CustomerId = @CustomerId
    ORDER BY la.ApplicationDate DESC;
END
GO

PRINT 'All stored procedures created successfully!';
