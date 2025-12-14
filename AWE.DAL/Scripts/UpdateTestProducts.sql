-- Update TestProduct entries with real product names
-- This script replaces generic "TestProduct" names with real electronics products

-- First, let's see what we have
-- SELECT Id, Name FROM Products WHERE Name LIKE '%TestProduct%' OR Name LIKE '%Test%';

-- Update TestProduct entries with real product names based on their IDs
UPDATE Products SET Name = 'Google Pixel 8 Pro', Price = 899.00, Quantity = 45 WHERE Name = 'TestProduct' AND Id % 25 = 20;
UPDATE Products SET Name = 'OnePlus 12', Price = 799.00, Quantity = 55 WHERE Name = 'TestProduct' AND Id % 25 = 21;
UPDATE Products SET Name = 'Xiaomi 14 Ultra', Price = 749.00, Quantity = 40 WHERE Name = 'TestProduct' AND Id % 25 = 22;
UPDATE Products SET Name = 'ASUS ZenBook 14', Price = 1299.00, Quantity = 30 WHERE Name = 'TestProduct' AND Id % 25 = 23;
UPDATE Products SET Name = 'HP Spectre x360', Price = 1449.00, Quantity = 25 WHERE Name = 'TestProduct' AND Id % 25 = 24;
UPDATE Products SET Name = 'Lenovo ThinkPad X1 Carbon', Price = 1599.00, Quantity = 20 WHERE Name = 'TestProduct' AND Id % 25 = 0;

-- Update remaining TestProduct entries with variety of real products
DECLARE @counter INT = 1;
DECLARE @productNames TABLE (Id INT IDENTITY(1,1), ProductName NVARCHAR(200), Price DECIMAL(18,2), Qty INT);

INSERT INTO @productNames (ProductName, Price, Qty) VALUES
('Samsung Galaxy Buds Pro 2', 229.00, 80),
('Bose QuietComfort Ultra', 429.00, 35),
('JBL Flip 6 Speaker', 129.00, 90),
('Anker PowerCore 26800', 65.00, 120),
('Razer BlackWidow V4', 169.00, 45),
('Corsair K70 RGB', 179.00, 40),
('SteelSeries Arctis Nova Pro', 349.00, 30),
('LG UltraGear 27" Monitor', 449.00, 25),
('Samsung Odyssey G7', 649.00, 20),
('Elgato Stream Deck', 149.00, 55),
('DJI Mini 3 Pro', 759.00, 15),
('GoPro Hero 12 Black', 399.00, 35),
('Fujifilm X-T5', 1699.00, 12),
('Sony A7 IV', 2499.00, 8),
('Kindle Paperwhite', 139.00, 70),
('Garmin Fenix 7', 699.00, 25),
('Fitbit Charge 6', 159.00, 65),
('Ring Video Doorbell Pro', 229.00, 50),
('Nest Learning Thermostat', 249.00, 40),
('Sonos Arc Soundbar', 899.00, 18),
('Marshall Stanmore III', 379.00, 28),
('Dyson V15 Detect', 749.00, 22),
('iRobot Roomba j7+', 799.00, 30),
('Nvidia Shield TV Pro', 199.00, 45),
('Apple TV 4K', 179.00, 55),
('Roku Ultra', 99.00, 75),
('Samsung T7 SSD 1TB', 109.00, 85),
('WD Black SN850X 2TB', 179.00, 60),
('Seagate Expansion 4TB', 99.00, 70),
('TP-Link Archer AX6000', 299.00, 35),
('ASUS RT-AX88U Pro', 349.00, 25),
('Netgear Orbi WiFi 6E', 899.00, 15),
('Ubiquiti Dream Machine', 379.00, 20),
('CalDigit TS4 Dock', 399.00, 30),
('Belkin Thunderbolt 4 Dock', 349.00, 25),
('Anker 737 Charger', 89.00, 100),
('Apple MagSafe Charger', 39.00, 150),
('Samsung Wireless Charger Trio', 89.00, 80),
('Logitech StreamCam', 169.00, 45),
('Elgato Facecam Pro', 299.00, 25),
('Blue Yeti X', 169.00, 50),
('Shure SM7B', 399.00, 20),
('Rode NT-USB+', 169.00, 40),
('HyperX Cloud III', 99.00, 65),
('Logitech G Pro X', 129.00, 55),
('Microsoft Surface Laptop 5', 1299.00, 22),
('Acer Swift 3', 699.00, 35),
('MSI Stealth 16', 2199.00, 10),
('Alienware m18', 2499.00, 8),
('Razer Blade 16', 2799.00, 6);

-- Update all remaining TestProduct entries
UPDATE p
SET 
    p.Name = pn.ProductName,
    p.Price = pn.Price,
    p.Quantity = pn.Qty
FROM Products p
INNER JOIN (
    SELECT 
        ROW_NUMBER() OVER (ORDER BY Id) AS RowNum,
        Id
    FROM Products 
    WHERE Name = 'TestProduct'
) AS numbered ON p.Id = numbered.Id
INNER JOIN @productNames pn ON ((numbered.RowNum - 1) % 50) + 1 = pn.Id;

-- Update any remaining TestProduct entries with random electronics names
UPDATE Products 
SET 
    Name = CASE (Id % 10)
        WHEN 0 THEN 'Wireless Earbuds Pro ' + CAST(Id AS VARCHAR(10))
        WHEN 1 THEN 'Smart Watch Ultra ' + CAST(Id AS VARCHAR(10))
        WHEN 2 THEN 'Portable SSD ' + CAST(Id AS VARCHAR(10)) + 'TB'
        WHEN 3 THEN 'Gaming Mouse RGB ' + CAST(Id AS VARCHAR(10))
        WHEN 4 THEN 'Mechanical Keyboard ' + CAST(Id AS VARCHAR(10))
        WHEN 5 THEN 'Bluetooth Speaker ' + CAST(Id AS VARCHAR(10))
        WHEN 6 THEN 'USB-C Hub ' + CAST(Id AS VARCHAR(10))
        WHEN 7 THEN 'Webcam HD Pro ' + CAST(Id AS VARCHAR(10))
        WHEN 8 THEN 'Power Bank ' + CAST(Id AS VARCHAR(10)) + '000mAh'
        WHEN 9 THEN 'Noise Cancelling Headphones ' + CAST(Id AS VARCHAR(10))
    END,
    Price = 50 + (Id * 7 % 500),
    Quantity = 10 + (Id % 90)
WHERE Name = 'TestProduct';

-- Verify the update
SELECT Id, Name, Price, Quantity FROM Products ORDER BY Id;
