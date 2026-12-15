IF DB_ID('VBPracticeDb') IS NULL
BEGIN
    CREATE DATABASE VBPracticeDb;
END
GO

USE VBPracticeDb;
GO

IF OBJECT_ID('dbo.Products', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products (
        Id    INT IDENTITY(1,1) PRIMARY KEY,
        Name  NVARCHAR(100) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        Notes NVARCHAR(200) NULL
    );

    INSERT INTO dbo.Products (Name, Price, Notes)
    VALUES
        (N'Laptop', 55000.00, N'16GB RAM'),
        (N'Mouse', 799.00, NULL),
        (N'Monitor', 12500.00, N'27 inch');
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_GetProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, Name, Price, Notes
    FROM dbo.Products
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_CreateProduct
    @Name  NVARCHAR(100),
    @Price DECIMAL(18,2),
    @NewId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Products (Name, Price, Notes)
    VALUES (@Name, @Price, N'Created via Stored Proc');

    SET @NewId = SCOPE_IDENTITY();
END
GO
