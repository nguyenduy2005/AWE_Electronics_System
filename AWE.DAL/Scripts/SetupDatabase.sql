-- =============================================
-- AWE Electronics - Complete Database Setup Script
-- Run this script in SQL Server Management Studio
-- =============================================

-- Create Database if not exists
IF DB_ID('AWE_Electronics_DB') IS NULL
BEGIN
    CREATE DATABASE AWE_Electronics_DB;
    PRINT 'Database AWE_Electronics_DB created.';
END
GO

USE AWE_Electronics_DB;
GO

-- =============================================
-- 1. Create Products table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Products (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        Price DECIMAL(18,2) NOT NULL,
        Quantity INT NOT NULL
    );
    PRINT 'Table Products created.';
END
GO

-- =============================================
-- 2. Create Users table (for staff/agents)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Users]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash VARBINARY(MAX) NOT NULL,
        PasswordSalt VARBINARY(MAX) NOT NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Table Users created.';
END
GO

-- =============================================
-- 3. Create Customers table (for B2C)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Customers]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Customers (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Email NVARCHAR(200) NOT NULL UNIQUE,
        PasswordHash VARBINARY(MAX) NOT NULL,
        PasswordSalt VARBINARY(MAX) NOT NULL,
        FullName NVARCHAR(200) NOT NULL,
        Phone NVARCHAR(50) NULL,
        Address NVARCHAR(500) NULL,
        CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
        IsActive BIT NOT NULL DEFAULT 1
    );
    PRINT 'Table Customers created.';
END
GO

-- =============================================
-- 4. Create Categories table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Categories (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500) NULL
    );
    PRINT 'Table Categories created.';
END
GO

-- Add CategoryId to Products if not exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = 'CategoryId')
BEGIN
    ALTER TABLE dbo.Products ADD CategoryId INT NULL;
    PRINT 'Column CategoryId added to Products.';
END
GO

-- =============================================
-- 5. Create Orders table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Orders]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Orders (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OrderNumber NVARCHAR(50) NOT NULL UNIQUE,
        CustomerId INT NULL,
        CustomerName NVARCHAR(200) NOT NULL,
        CustomerEmail NVARCHAR(200) NULL,
        CustomerPhone NVARCHAR(50) NULL,
        ShippingAddress NVARCHAR(500) NOT NULL,
        OrderDate DATETIME NOT NULL DEFAULT GETDATE(),
        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending',
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Notes NVARCHAR(1000) NULL
    );
    PRINT 'Table Orders created.';
END
GO

-- =============================================
-- 6. Create OrderItems table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OrderItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.OrderItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL,
        ProductId INT NOT NULL,
        ProductName NVARCHAR(200) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        Subtotal DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_OrderItems_Orders FOREIGN KEY (OrderId) REFERENCES dbo.Orders(Id),
        CONSTRAINT FK_OrderItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
    );
    PRINT 'Table OrderItems created.';
END
GO

-- =============================================
-- 7. Create CartItems table (shopping cart)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CartItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.CartItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL,
        AddedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_CartItems_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers(Id),
        CONSTRAINT FK_CartItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id),
        CONSTRAINT UQ_CartItems_Customer_Product UNIQUE (CustomerId, ProductId)
    );
    PRINT 'Table CartItems created.';
END
GO

-- =============================================
-- 8. Create Receipts table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Receipts]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Receipts (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReceiptNumber NVARCHAR(50) NOT NULL UNIQUE,
        SupplierName NVARCHAR(200) NOT NULL,
        ReceivedDate DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy NVARCHAR(100) NULL,
        Notes NVARCHAR(500) NULL
    );
    PRINT 'Table Receipts created.';
END
GO

-- =============================================
-- 9. Create ReceiptItems table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ReceiptItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.ReceiptItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReceiptId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL,
        UnitCost DECIMAL(18,2) NOT NULL,
        CONSTRAINT FK_ReceiptItems_Receipts FOREIGN KEY (ReceiptId) REFERENCES dbo.Receipts(Id),
        CONSTRAINT FK_ReceiptItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
    );
    PRINT 'Table ReceiptItems created.';
END
GO

-- =============================================
-- 10. Create Deliveries table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Deliveries]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Deliveries (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DeliveryNumber NVARCHAR(50) NOT NULL UNIQUE,
        CustomerName NVARCHAR(200) NOT NULL,
        CustomerAddress NVARCHAR(500) NOT NULL,
        DeliveryDate DATETIME NOT NULL DEFAULT GETDATE(),
        CreatedBy NVARCHAR(100) NULL,
        OrderId INT NULL,
        Notes NVARCHAR(500) NULL
    );
    PRINT 'Table Deliveries created.';
END
GO

-- =============================================
-- 11. Create DeliveryItems table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.DeliveryItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DeliveryId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL,
        CONSTRAINT FK_DeliveryItems_Deliveries FOREIGN KEY (DeliveryId) REFERENCES dbo.Deliveries(Id),
        CONSTRAINT FK_DeliveryItems_Products FOREIGN KEY (ProductId) REFERENCES dbo.Products(Id)
    );
    PRINT 'Table DeliveryItems created.';
END
GO

-- =============================================
-- 12. Insert Sample Products
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Products WHERE Name = 'iPhone 15 Pro Max')
BEGIN
    INSERT INTO Products (Name, Price, Quantity) VALUES 
    ('iPhone 15 Pro Max', 32990000, 50),
    ('Samsung Galaxy S24 Ultra', 31990000, 45),
    ('MacBook Pro 14" M3', 52990000, 20),
    ('Dell XPS 15', 42990000, 25),
    ('iPad Pro 12.9"', 28990000, 35),
    ('Apple Watch Series 9', 11990000, 60),
    ('AirPods Pro 2', 6990000, 100),
    ('Samsung Galaxy Tab S9', 22990000, 30),
    ('Sony WH-1000XM5', 8990000, 40),
    ('Logitech MX Master 3S', 2990000, 75),
    ('Asus ROG Strix G16', 45990000, 15),
    ('Nintendo Switch OLED', 8490000, 55),
    ('PlayStation 5', 14990000, 8),
    ('Xbox Series X', 13990000, 12),
    ('Canon EOS R6 Mark II', 62990000, 10);
    
    PRINT 'Sample products inserted.';
END
GO

-- =============================================
-- 13. Insert Sample Categories
-- =============================================
IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = N'Điện thoại')
BEGIN
    INSERT INTO Categories (Name, Description) VALUES 
    (N'Điện thoại', N'Smartphone và điện thoại di động'),
    (N'Laptop', N'Máy tính xách tay'),
    (N'Tablet', N'Máy tính bảng'),
    (N'Phụ kiện', N'Phụ kiện điện tử'),
    (N'Gaming', N'Thiết bị chơi game'),
    (N'Máy ảnh', N'Máy ảnh và thiết bị quay phim');
    
    PRINT 'Sample categories inserted.';
END
GO

-- =============================================
-- Summary
-- =============================================
PRINT '';
PRINT '========================================';
PRINT 'Database setup completed successfully!';
PRINT '========================================';
PRINT '';

SELECT 'Products' AS TableName, COUNT(*) AS RecordCount FROM Products
UNION ALL SELECT 'Users', COUNT(*) FROM Users
UNION ALL SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL SELECT 'Categories', COUNT(*) FROM Categories;

PRINT '';
PRINT 'Next steps:';
PRINT '1. Run the Setup tool to create admin user: cd tools/Setup && dotnet run';
PRINT '2. Or manually create admin using the application';
PRINT '';
