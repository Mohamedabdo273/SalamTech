-- Add ZohoCertificateId field to store CustomModule5 record id on DoctorCertificate
IF COL_LENGTH('dbo.DoctorCertificate', 'ZohoCertificateId') IS NULL
BEGIN
    ALTER TABLE dbo.DoctorCertificate
    ADD ZohoCertificateId NVARCHAR(100) NULL;
END;
