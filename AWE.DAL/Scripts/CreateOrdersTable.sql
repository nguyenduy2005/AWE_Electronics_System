-- Create Orders and OrderItems tables for customer order management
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
        Status NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Paid, Processing, Shipped, Delivered, Cancelled
        TotalAmount DECIMAL(18,2) NOT NULL DEFAULT 0,
        Notes NVARCHAR(1000) NULL
    );
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[OrderItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.OrderItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL FOREIGN KEY REFERENCES dbo.Orders(Id),
        ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(Id),
        ProductName NVARCHAR(200) NOT NULL,
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL,
        Subtotal DECIMAL(18,2) NOT NULL
    );
END

-- Create Categories table for product categorization
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Categories (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Description NVARCHAR(500) NULL
    );
END

-- Add CategoryId to Products if not exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = 'CategoryId')
BEGIN
    ALTER TABLE dbo.Products ADD CategoryId INT NULL;
END

-- Create Customers table for B2C customer accounts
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
END

-- Create Cart table for shopping cart
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[CartItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.CartItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        CustomerId INT NOT NULL FOREIGN KEY REFERENCES dbo.Customers(Id),
        ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(Id),
        Quantity INT NOT NULL,
        AddedAt DATETIME NOT NULL DEFAULT GETDATE(),
        CONSTRAINT UQ_CartItems_Customer_Product UNIQUE (CustomerId, ProductId)
    );
END
