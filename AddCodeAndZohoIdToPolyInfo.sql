IF COL_LENGTH('dbo.Poly_info', 'Code') IS NULL
BEGIN
    ALTER TABLE dbo.Poly_info
    ADD Code UNIQUEIDENTIFIER NULL;
END
GO

IF COL_LENGTH('dbo.Poly_info', 'ZohoId') IS NULL
BEGIN
    ALTER TABLE dbo.Poly_info
    ADD ZohoId NVARCHAR(100) NULL;
END
GO

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Poly_info')
      AND name = 'Code'
)
BEGIN
    UPDATE dbo.Poly_info
    SET Code = NEWID()
    WHERE Code IS NULL;
END
GO

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Poly_info')
      AND name = 'Code'
)
BEGIN
    ALTER TABLE dbo.Poly_info
    ALTER COLUMN Code UNIQUEIDENTIFIER NOT NULL;
END
GO
