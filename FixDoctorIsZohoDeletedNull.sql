-- Fix NULL values in IsZohoDeleted column for existing Doctor rows
-- This resolves SqlNullValueException when EF Core materializes Doctor entities

-- Step 1: Set all NULL values to 0 (not deleted)
UPDATE dbo.Doctors
SET IsZohoDeleted = 0
WHERE IsZohoDeleted IS NULL;

-- DEFAULT constraint already exists on the column, no action needed.
