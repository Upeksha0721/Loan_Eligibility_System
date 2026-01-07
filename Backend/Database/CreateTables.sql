USE LoanEligibilityDB;
GO

-- Create Customers Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Customers')
BEGIN
    CREATE TABLE Customers (
        CustomerId INT PRIMARY KEY IDENTITY(1,1),
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(150) NOT NULL UNIQUE,
        Phone NVARCHAR(20) NOT NULL,
        MonthlyIncome DECIMAL(18,2) NOT NULL,
        CreatedDate DATETIME DEFAULT GETDATE(),
        UpdatedDate DATETIME NULL
    );
END
GO

-- Create LoanApplications Table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'LoanApplications')
BEGIN
    CREATE TABLE LoanApplications (
        ApplicationId INT PRIMARY KEY IDENTITY(1,1),
        CustomerId INT NOT NULL,
        LoanAmount DECIMAL(18,2) NOT NULL,
        InterestRate DECIMAL(5,2) NOT NULL,
        TenureMonths INT NOT NULL,
        EMI DECIMAL(18,2) NOT NULL,
        EMIToIncomeRatio DECIMAL(5,2) NOT NULL,
        EligibilityStatus NVARCHAR(20) NOT NULL,
        RiskLevel NVARCHAR(20) NOT NULL,
        ApplicationDate DATETIME DEFAULT GETDATE(),
        CONSTRAINT FK_LoanApplications_Customers 
            FOREIGN KEY (CustomerId) REFERENCES Customers(CustomerId) ON DELETE CASCADE
    );
END
GO

-- Create Indexes for better performance
CREATE NONCLUSTERED INDEX IX_Customers_Email ON Customers(Email);
CREATE NONCLUSTERED INDEX IX_LoanApplications_CustomerId ON LoanApplications(CustomerId);
CREATE NONCLUSTERED INDEX IX_LoanApplications_ApplicationDate ON LoanApplications(ApplicationDate DESC);
GO

-- Insert Sample Data
INSERT INTO Customers (FirstName, LastName, Email, Phone, MonthlyIncome)
VALUES 
    ('John', 'Doe', 'john.doe@example.com', '+1234567890', 50000.00),
    ('Jane', 'Smith', 'jane.smith@example.com', '+1234567891', 75000.00),
    ('Michael', 'Johnson', 'michael.j@example.com', '+1234567892', 60000.00);
GO
