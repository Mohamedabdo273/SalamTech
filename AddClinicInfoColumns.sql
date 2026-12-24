/* =====================================================================
   Adds per-clinic Info (Bio) text fields used by Hospital/CreateHospitalClinic.
   Run this manually against the SalamTech database.
   ===================================================================== */

ALTER TABLE dbo.HealthEntity ADD BioEn NVARCHAR(MAX) NULL;
ALTER TABLE dbo.HealthEntity ADD BioAr NVARCHAR(MAX) NULL;
GO
