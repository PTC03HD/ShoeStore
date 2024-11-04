IF NOT EXISTS (
    SELECT * 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME = 'Product' 
    AND COLUMN_NAME = 'Product_Images'
)
BEGIN
    ALTER TABLE Product
    ADD Product_Images varchar(255)
END