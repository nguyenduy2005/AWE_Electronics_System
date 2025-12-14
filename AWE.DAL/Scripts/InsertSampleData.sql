-- Sample Data for AWE Electronics System
-- Run this after creating all tables

-- Insert sample products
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
    
    PRINT 'Sample products inserted successfully.';
END
ELSE
BEGIN
    PRINT 'Sample products already exist.';
END

-- Insert sample categories (if table exists)
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]'))
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name = N'Ði?n tho?i')
    BEGIN
        INSERT INTO Categories (Name, Description) VALUES 
        (N'Ði?n tho?i', N'Smartphone và ði?n tho?i di ð?ng'),
        (N'Laptop', N'Máy tính xách tay'),
        (N'Tablet', N'Máy tính b?ng'),
        (N'Ph? ki?n', N'Ph? ki?n ði?n t?'),
        (N'Gaming', N'Thi?t b? chõi game'),
        (N'Máy ?nh', N'Máy ?nh và thi?t b? quay phim');
        
        PRINT 'Sample categories inserted successfully.';
    END
END

-- Display summary
SELECT 'Products' AS TableName, COUNT(*) AS RecordCount FROM Products
UNION ALL
SELECT 'Users', COUNT(*) FROM Users
UNION ALL
SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL
SELECT 'Customers', COUNT(*) FROM Customers;
