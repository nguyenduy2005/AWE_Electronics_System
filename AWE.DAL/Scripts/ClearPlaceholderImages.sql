-- Clear all placeholder/external images, keep only uploaded images
-- Uploaded images start with /uploads/, images/, or are relative paths (not http/https)

UPDATE Products 
SET ImageUrl = NULL 
WHERE ImageUrl IS NOT NULL 
  AND ImageUrl LIKE 'http%';

PRINT 'Cleared all placeholder/external images. Only uploaded images remain.';

-- Verify
SELECT Id, Name, ImageUrl,
    CASE 
        WHEN ImageUrl IS NULL THEN 'No Image'
        WHEN ImageUrl LIKE '/uploads/%' OR ImageUrl LIKE 'uploads/%' THEN 'Uploaded'
        WHEN ImageUrl LIKE '/images/%' OR ImageUrl LIKE 'images/%' THEN 'Uploaded'
        WHEN ImageUrl NOT LIKE 'http%' THEN 'Local'
        ELSE 'External'
    END AS ImageType
FROM Products
ORDER BY Id;
