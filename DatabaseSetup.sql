IF DB_ID(N'GroceryStoreDB') IS NULL
BEGIN
    CREATE DATABASE GroceryStoreDB;
END
GO

USE GroceryStoreDB;
GO

IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        ProductID INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        ProductName NVARCHAR(100) NOT NULL,
        Price DECIMAL(10,2) NOT NULL,
        CategoryID INT NOT NULL,
        SupplierID INT NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Products)
BEGIN
    INSERT INTO dbo.Products (ProductName, Price, CategoryID, SupplierID)
    VALUES
        (N'Milk', 3.49, 1, 1),
        (N'Bread', 2.99, 1, 2),
        (N'Apples', 4.50, 2, 1),
        (N'Eggs', 4.29, 1, 3),
        (N'Rice', 8.99, 3, 2);
END
GO
