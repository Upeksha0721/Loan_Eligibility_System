-- Create Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'LoanEligibilityDB')
BEGIN
    CREATE DATABASE LoanEligibilityDB;
END
GO

USE LoanEligibilityDB;
GO
