-- Receipts and items
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Receipts]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Receipts (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReceiptNumber NVARCHAR(50) NOT NULL,
        ReceiptDate DATETIME NOT NULL,
        Supplier NVARCHAR(200) NULL
    );
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[ReceiptItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.ReceiptItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReceiptId INT NOT NULL FOREIGN KEY REFERENCES dbo.Receipts(Id),
        ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(Id),
        Quantity INT NOT NULL,
        UnitPrice DECIMAL(18,2) NOT NULL
    );
END

-- Deliveries and items
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Deliveries]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Deliveries (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DeliveryNumber NVARCHAR(50) NOT NULL,
        CustomerName NVARCHAR(200) NULL,
        DeliveryAddress NVARCHAR(400) NULL
    );
END

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DeliveryItems]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.DeliveryItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        DeliveryId INT NOT NULL FOREIGN KEY REFERENCES dbo.Deliveries(Id),
        ProductId INT NOT NULL FOREIGN KEY REFERENCES dbo.Products(Id),
        Quantity INT NOT NULL
    );
END
