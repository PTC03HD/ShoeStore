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