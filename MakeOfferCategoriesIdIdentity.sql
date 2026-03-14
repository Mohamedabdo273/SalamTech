-- Script to make Offer_Categories.id an IDENTITY column

-- Step 1: Check if the table exists and has data
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Offer_Categories')
BEGIN
    -- Step 2: Create a temporary table with IDENTITY
    IF OBJECT_ID('tempdb..#TempOfferCategories') IS NOT NULL
        DROP TABLE #TempOfferCategories;
    
    CREATE TABLE #TempOfferCategories (
        id INT IDENTITY(1,1) PRIMARY KEY,
        SpecID INT NULL,
        NameEn NVARCHAR(MAX) NULL,
        DecriptionEn NVARCHAR(MAX) NULL,
        image NVARCHAR(MAX) NULL,
        ParentID INT NULL,
        NameAr NVARCHAR(MAX) NULL,
        DescriptionAr NVARCHAR(MAX) NULL,
        Inactive BIT NULL,
        IsDeleted BIT NULL
    );
    
    -- Step 3: Copy existing data (if any) to temp table
    IF EXISTS (SELECT 1 FROM Offer_Categories)
    BEGIN
        SET IDENTITY_INSERT #TempOfferCategories ON;
        
        INSERT INTO #TempOfferCategories (id, SpecID, NameEn, DecriptionEn, image, ParentID, NameAr, DescriptionAr, Inactive, IsDeleted)
        SELECT id, SpecID, NameEn, DecriptionEn, image, ParentID, NameAr, DescriptionAr, Inactive, IsDeleted
        FROM Offer_Categories;
        
        SET IDENTITY_INSERT #TempOfferCategories OFF;
    END
    
    -- Step 4: Drop the original table
    -- WARNING: This will drop all foreign key constraints
    -- You may need to recreate them after
    DROP TABLE Offer_Categories;
    
    -- Step 5: Recreate the table with IDENTITY
    CREATE TABLE Offer_Categories (
        id INT IDENTITY(1,1) PRIMARY KEY,
        SpecID INT NULL,
        NameEn NVARCHAR(MAX) NULL,
        DecriptionEn NVARCHAR(MAX) NULL,
        image NVARCHAR(MAX) NULL,
        ParentID INT NULL,
        NameAr NVARCHAR(MAX) NULL,
        DescriptionAr NVARCHAR(MAX) NULL,
        Inactive BIT NULL,
        IsDeleted BIT NULL
    );
    
    -- Step 6: Copy data back from temp table
    IF EXISTS (SELECT 1 FROM #TempOfferCategories)
    BEGIN
        SET IDENTITY_INSERT Offer_Categories ON;
        
        INSERT INTO Offer_Categories (id, SpecID, NameEn, DecriptionEn, image, ParentID, NameAr, DescriptionAr, Inactive, IsDeleted)
        SELECT id, SpecID, NameEn, DecriptionEn, image, ParentID, NameAr, DescriptionAr, Inactive, IsDeleted
        FROM #TempOfferCategories;
        
        SET IDENTITY_INSERT Offer_Categories OFF;
    END
    
    -- Step 7: Drop temp table
    DROP TABLE #TempOfferCategories;
    
    PRINT 'Offer_Categories table has been recreated with IDENTITY on id column';
END
ELSE
BEGIN
    PRINT 'Offer_Categories table does not exist';
END
