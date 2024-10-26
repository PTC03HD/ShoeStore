DECLARE @tableName NVARCHAR(128);
DECLARE @sql NVARCHAR(MAX);

-- Tạo danh sách các bảng cần kiểm tra và thêm cột
DECLARE table_cursor CURSOR FOR
SELECT TABLE_NAME 
FROM INFORMATION_SCHEMA.TABLES 
WHERE TABLE_NAME IN ('Product', 'Product_Item', 'Variant', 'Variant_Option', 'Brand', 'Category', 'Discount', 'User', 'Bill', 'Bill_Item', 'Address', 'Review');

-- Khởi tạo con trỏ để lặp qua các bảng
OPEN table_cursor;
FETCH NEXT FROM table_cursor INTO @tableName;

WHILE @@FETCH_STATUS = 0
BEGIN
    -- Kiểm tra và thêm cột nếu chưa tồn tại
    SET @sql = '
        IF NOT EXISTS (
            SELECT 1 
            FROM INFORMATION_SCHEMA.COLUMNS 
            WHERE TABLE_NAME = ''' + @tableName + ''' 
              AND COLUMN_NAME = ''IsDelete''
        )
        BEGIN
            ALTER TABLE ' + @tableName + ' 
            ADD IsDelete BIT NOT NULL DEFAULT 0;

            PRINT ''IsDelete da duoc them vao bang ' + @tableName + '.''; 
        END
        ELSE
        BEGIN
            PRINT ''IsDelete da ton tai trong bang ' + @tableName + '.''; 
        END;
    ';

    -- Thực thi SQL động
    EXEC sp_executesql @sql;

    -- Tiếp tục với bảng kế tiếp
    FETCH NEXT FROM table_cursor INTO @tableName;
END;

-- Đóng và giải phóng con trỏ
CLOSE table_cursor;
DEALLOCATE table_cursor;
