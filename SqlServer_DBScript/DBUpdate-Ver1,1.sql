IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME =  'Review'
      AND COLUMN_NAME = 'Create_Date'
)
BEGIN
    ALTER TABLE Review
    ADD Create_Date datetime2;
END

IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE TABLE_NAME =  'Review'
      AND COLUMN_NAME = 'Update_Date'
)
BEGIN
    ALTER TABLE Review
    ADD Update_Date datetime2;
END

IF EXISTS (
    SELECT 1 
    FROM sys.objects 
    WHERE object_id = OBJECT_ID('UQ__Product___7B894B3D3A30E1FE') 
            AND type = 'UQ'
)
BEGIN
    ALTER TABLE Product_Variant 
    DROP CONSTRAINT UQ__Product___7B894B3D3A30E1FE;
END

IF NOT EXISTS (
    SELECT 1 
    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS 
    WHERE TABLE_NAME = 'Product_Variant' 
        AND CONSTRAINT_TYPE = 'PRIMARY KEY'
)
BEGIN
    ALTER TABLE Product_Variant 
    ALTER COLUMN Variant_Option_Id VARCHAR(255) NOT NULL;

    ALTER TABLE Product_Variant 
    ALTER COLUMN Product_Item_Id VARCHAR(255) NOT NULL;

    ALTER TABLE Product_Variant 
    ADD CONSTRAINT PK_Product_Variant 
    PRIMARY KEY (Variant_Option_Id, Product_Item_Id);
END
