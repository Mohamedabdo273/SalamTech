-- Prevent two ACTIVE users with the same Phone + UserTypeId (e.g. patient 13848 / 13850 duplicate).
-- Review and run manually. Step 1 only reads; Step 2 only runs when no duplicates are left.

-- STEP 1: list duplicates. Fix each one first (keep the user that owns the appointments/patient data,
--         then:  UPDATE [User] SET Inactive = 1 WHERE Id = <duplicate id>;  -- reversible, nothing deleted)
SELECT u.Phone, u.UserTypeId, COUNT(*) AS ActiveUsers,
       STRING_AGG(CAST(u.Id AS varchar(20)), ', ') AS UserIds
FROM [User] u
WHERE u.Inactive = 0
GROUP BY u.Phone, u.UserTypeId
HAVING COUNT(*) > 1;

-- STEP 2: filtered unique index (inactive/deactivated users may keep the same phone).
IF EXISTS (SELECT 1 FROM [User] WHERE Inactive = 0 GROUP BY Phone, UserTypeId HAVING COUNT(*) > 1)
    THROW 50001, 'Duplicate active users still exist - resolve STEP 1 results first.', 1;

IF NOT EXISTS (SELECT 1 FROM sys.indexes
               WHERE name = 'UX_User_Phone_UserTypeId_Active' AND object_id = OBJECT_ID('dbo.[User]'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_User_Phone_UserTypeId_Active
        ON dbo.[User] (Phone, UserTypeId)
        WHERE Inactive = 0;
