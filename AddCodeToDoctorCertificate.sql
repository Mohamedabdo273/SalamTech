-- Add Code column to DoctorCertificate and backfill existing rows with random codes
IF COL_LENGTH('dbo.DoctorCertificate', 'Code') IS NULL
BEGIN
    ALTER TABLE dbo.DoctorCertificate
    ADD Code NVARCHAR(50) NULL;
END;

-- Backfill missing codes for existing records
UPDATE dbo.DoctorCertificate
SET Code = 'CERT-' + UPPER(SUBSTRING(REPLACE(CONVERT(VARCHAR(36), NEWID()), '-', ''), 1, 12))
WHERE Code IS NULL OR LTRIM(RTRIM(Code)) = '';

-- Ensure codes stay unique
IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_DoctorCertificate_Code'
      AND object_id = OBJECT_ID('dbo.DoctorCertificate')
)
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_DoctorCertificate_Code
        ON dbo.DoctorCertificate(Code)
        WHERE Code IS NOT NULL;
END;
