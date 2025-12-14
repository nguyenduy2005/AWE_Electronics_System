-- Add Description column to Products table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = 'Description')
BEGIN
    ALTER TABLE dbo.Products ADD Description NVARCHAR(MAX) NULL;
    PRINT 'Description column added to Products table.';
END
ELSE
BEGIN
    PRINT 'Description column already exists.';
END
