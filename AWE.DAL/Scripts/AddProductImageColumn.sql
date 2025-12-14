-- Add ImageUrl column to Products table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND name = 'ImageUrl')
BEGIN
    ALTER TABLE dbo.Products ADD ImageUrl NVARCHAR(500) NULL;
END
