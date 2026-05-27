-- ============================================================
-- CRM Database Schema Creation Script
-- ============================================================
-- Run this script to create all necessary CRM tables
-- Make sure you're connected to the correct database
-- ============================================================

-- Check if tables exist and drop them (for fresh installation)
-- Comment out these lines if you want to preserve existing data

-- DROP TABLE IF EXISTS [dbo].[CRM_Patient_Notes];
-- DROP TABLE IF EXISTS [dbo].[CRM_Insurance_Plan];
-- DROP TABLE IF EXISTS [dbo].[CRM_Activity];
-- DROP TABLE IF EXISTS [dbo].[CRM_Doctor_Vacation];
-- DROP TABLE IF EXISTS [dbo].[CRM_Doctor_Schedule];
-- DROP TABLE IF EXISTS [dbo].[CRM_Doctor];
-- DROP TABLE IF EXISTS [dbo].[CRM_Appointment_History];
-- DROP TABLE IF EXISTS [dbo].[CRM_Appointment];
-- DROP TABLE IF EXISTS [dbo].[CRM_Patient_Medical_Info];
-- DROP TABLE IF EXISTS [dbo].[CRM_Patient];

-- ============================================================
-- 1. CRM_Patient Table (Core Patient CRM Data)
-- ============================================================
CREATE TABLE [dbo].[CRM_Patient] (
    [PatientId] INT PRIMARY KEY NOT NULL,
    [FullName_AR] NVARCHAR(200) NOT NULL,
    [FullName_EN] NVARCHAR(200) NOT NULL,
    [Email] NVARCHAR(150),
    [Phone] NVARCHAR(20) NOT NULL,
    [DateOfBirth] DATETIME,
    [Gender] INT,  -- 1: Male, 2: Female
    [NationalId] NVARCHAR(50),
    [BloodType] INT,
    [ProfileImage] NVARCHAR(500),
    [CountryId] INT,
    [CityId] INT,
    [AreaId] INT,
    [Address] NVARCHAR(500),
    [Latitude] NVARCHAR(50),
    [Longitude] NVARCHAR(50),
    [BlockNo] NVARCHAR(50),
    [FloorNo] INT,
    [ApartmentNo] NVARCHAR(50),
    [EmergencyContact] NVARCHAR(200),
    [EmergencyPhone] NVARCHAR(20),
    [InsuranceCompanyId] INT,
    [InsuranceNumber] NVARCHAR(100),
    [OccupationId] INT,
    [Status] INT DEFAULT 1,  -- 1: Active, 2: Inactive, 3: Blocked
    [Notes] NTEXT,
    [Tags] NVARCHAR(500),
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    CONSTRAINT [FK_CRM_Patient_City] FOREIGN KEY ([CityId]) REFERENCES [dbo].[City]([CityId]),
    CONSTRAINT [FK_CRM_Patient_Area] FOREIGN KEY ([AreaId]) REFERENCES [dbo].[Related_Areas]([AreaId])
);

CREATE INDEX [IX_CRM_Patient_Phone] ON [dbo].[CRM_Patient]([Phone]);
CREATE INDEX [IX_CRM_Patient_Email] ON [dbo].[CRM_Patient]([Email]);
CREATE INDEX [IX_CRM_Patient_CityId] ON [dbo].[CRM_Patient]([CityId]);
CREATE INDEX [IX_CRM_Patient_Status] ON [dbo].[CRM_Patient]([Status]);
CREATE INDEX [IX_CRM_Patient_CreatedDate] ON [dbo].[CRM_Patient]([CreatedDate]);

-- ============================================================
-- 2. CRM_Patient_Medical_Info Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Patient_Medical_Info] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [PatientId] INT NOT NULL UNIQUE,
    [BloodType] INT,
    [Allergies_Medicine] NTEXT,
    [Allergies_Food] NTEXT,
    [ChronicDiseases] NTEXT,
    [CurrentMedications] NTEXT,
    [SurgicalHistory] NTEXT,
    [FamilyHistory] NTEXT,
    [LastVisitDate] DATETIME,
    [LastVisitDoctorId] INT,
    [LastVisitNotes] NTEXT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    CONSTRAINT [FK_PatientMedicalInfo_Patient] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId])
);

CREATE INDEX [IX_CRM_Patient_Medical_Info_PatientId] ON [dbo].[CRM_Patient_Medical_Info]([PatientId]);

-- ============================================================
-- 3. CRM_Appointment Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Appointment] (
    [AppointmentId] INT PRIMARY KEY NOT NULL,
    [PatientId] INT NOT NULL,
    [DoctorId] INT NOT NULL,
    [ClinicId] INT,
    [HealthEntityId] INT,
    [AppointmentDate] DATETIME NOT NULL,
    [AppointmentTime] TIME,
    [Duration] INT DEFAULT 30,  -- in minutes
    [MedicalExaminationType] INT,  -- 1: Clinic, 2: Online, 3: Home
    [Status] INT,  -- 1: Scheduled, 2: Completed, 3: Cancelled, 4: No-Show, 5: Pending
    [Fees] DECIMAL(10,2),
    [Paid] BIT DEFAULT 0,
    [PaymentMethod] INT,  -- 1: Cash, 2: Card, 3: Insurance, 4: Bank Transfer
    [PaymentDate] DATETIME,
    [CancellationReason] NVARCHAR(500),
    [CancelledBy] INT,
    [CancelledDate] DATETIME,
    [CreatedBy] INT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    [Notes] NTEXT,
    [RemindersSet] BIT DEFAULT 0,
    CONSTRAINT [FK_CRM_Appointment_Patient] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId])
);

CREATE INDEX [IX_CRM_Appointment_PatientId] ON [dbo].[CRM_Appointment]([PatientId]);
CREATE INDEX [IX_CRM_Appointment_DoctorId] ON [dbo].[CRM_Appointment]([DoctorId]);
CREATE INDEX [IX_CRM_Appointment_AppointmentDate] ON [dbo].[CRM_Appointment]([AppointmentDate]);
CREATE INDEX [IX_CRM_Appointment_Status] ON [dbo].[CRM_Appointment]([Status]);
CREATE INDEX [IX_CRM_Appointment_CreatedDate] ON [dbo].[CRM_Appointment]([CreatedDate]);

-- ============================================================
-- 4. CRM_Appointment_History Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Appointment_History] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [AppointmentId] INT NOT NULL,
    [PreviousStatus] INT,
    [NewStatus] INT NOT NULL,
    [ChangedBy] INT,
    [ChangedDate] DATETIME DEFAULT GETDATE(),
    [Reason] NVARCHAR(500),
    [Notes] NTEXT,
    CONSTRAINT [FK_AppointmentHistory_Appointment] FOREIGN KEY ([AppointmentId]) REFERENCES [dbo].[CRM_Appointment]([AppointmentId])
);

CREATE INDEX [IX_CRM_Appointment_History_AppointmentId] ON [dbo].[CRM_Appointment_History]([AppointmentId]);
CREATE INDEX [IX_CRM_Appointment_History_ChangedDate] ON [dbo].[CRM_Appointment_History]([ChangedDate]);

-- ============================================================
-- 5. CRM_Doctor Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Doctor] (
    [DoctorId] INT PRIMARY KEY NOT NULL,
    [FullName_AR] NVARCHAR(200) NOT NULL,
    [FullName_EN] NVARCHAR(200) NOT NULL,
    [Email] NVARCHAR(150),
    [Phone] NVARCHAR(20),
    [SpecializationId] INT,
    [SubSpecializationId] INT,
    [LicenseNumber] NVARCHAR(100),
    [YearsOfExperience] INT,
    [ProfileImage] NVARCHAR(500),
    [SeniorityLevelId] INT,
    [Status] INT DEFAULT 1,  -- 1: Active, 2: Inactive, 3: On-Leave, 4: Blocked
    [RatingScore] DECIMAL(3,2) DEFAULT 0,
    [TotalReviews] INT DEFAULT 0,
    [TotalAppointments] INT DEFAULT 0,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [Notes] NTEXT,
    [VerificationStatus] INT DEFAULT 1  -- 1: Pending, 2: Verified, 3: Rejected
);

CREATE INDEX [IX_CRM_Doctor_SpecializationId] ON [dbo].[CRM_Doctor]([SpecializationId]);
CREATE INDEX [IX_CRM_Doctor_Status] ON [dbo].[CRM_Doctor]([Status]);
CREATE INDEX [IX_CRM_Doctor_RatingScore] ON [dbo].[CRM_Doctor]([RatingScore]);
CREATE INDEX [IX_CRM_Doctor_Email] ON [dbo].[CRM_Doctor]([Email]);

-- ============================================================
-- 6. CRM_Doctor_Schedule Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Doctor_Schedule] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [DoctorId] INT NOT NULL,
    [ClinicId] INT,
    [DayOfWeek] INT,  -- 0: Saturday, 1: Sunday, ..., 6: Friday
    [StartTime] TIME,
    [EndTime] TIME,
    [SlotDuration] INT DEFAULT 30,  -- in minutes
    [MaxPatientsPerSlot] INT DEFAULT 1,
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    CONSTRAINT [FK_Doctor_Schedule_Doctor] FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[CRM_Doctor]([DoctorId])
);

CREATE INDEX [IX_CRM_Doctor_Schedule_DoctorId] ON [dbo].[CRM_Doctor_Schedule]([DoctorId]);
CREATE INDEX [IX_CRM_Doctor_Schedule_DayOfWeek] ON [dbo].[CRM_Doctor_Schedule]([DayOfWeek]);

-- ============================================================
-- 7. CRM_Doctor_Vacation Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Doctor_Vacation] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [DoctorId] INT NOT NULL,
    [FromDate] DATETIME NOT NULL,
    [ToDate] DATETIME NOT NULL,
    [Reason] NVARCHAR(500),
    [ReplacementDoctorId] INT,
    [ApprovedBy] INT,
    [ApprovedDate] DATETIME,
    [Status] INT DEFAULT 1,  -- 1: Pending, 2: Approved, 3: Rejected
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    CONSTRAINT [FK_Doctor_Vacation_Doctor] FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[CRM_Doctor]([DoctorId]),
    CONSTRAINT [FK_Doctor_Vacation_Replacement] FOREIGN KEY ([ReplacementDoctorId]) REFERENCES [dbo].[CRM_Doctor]([DoctorId])
);

CREATE INDEX [IX_CRM_Doctor_Vacation_DoctorId] ON [dbo].[CRM_Doctor_Vacation]([DoctorId]);
CREATE INDEX [IX_CRM_Doctor_Vacation_FromDate] ON [dbo].[CRM_Doctor_Vacation]([FromDate]);

-- ============================================================
-- 8. CRM_Activity Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Activity] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [PatientId] INT NOT NULL,
    [ActivityType] INT,  -- 1: Call, 2: Email, 3: SMS, 4: Note, 5: Appointment, 6: Other
    [Description] NTEXT NOT NULL,
    [CreatedBy] INT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [Status] INT DEFAULT 1,  -- 1: Completed, 2: Pending, 3: Follow-up
    [FollowUpDate] DATETIME,
    [RelatedAppointmentId] INT,
    [RelatedTicketId] INT,
    [Duration] INT,  -- in minutes
    [Outcome] NVARCHAR(500),
    CONSTRAINT [FK_Activity_Patient] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId]),
    CONSTRAINT [FK_Activity_Appointment] FOREIGN KEY ([RelatedAppointmentId]) REFERENCES [dbo].[CRM_Appointment]([AppointmentId])
);

CREATE INDEX [IX_CRM_Activity_PatientId] ON [dbo].[CRM_Activity]([PatientId]);
CREATE INDEX [IX_CRM_Activity_CreatedDate] ON [dbo].[CRM_Activity]([CreatedDate]);
CREATE INDEX [IX_CRM_Activity_Status] ON [dbo].[CRM_Activity]([Status]);
CREATE INDEX [IX_CRM_Activity_FollowUpDate] ON [dbo].[CRM_Activity]([FollowUpDate]);

-- ============================================================
-- 9. CRM_Patient_Notes Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Patient_Notes] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [PatientId] INT NOT NULL,
    [NoteType] INT,  -- 1: Medical, 2: Administrative, 3: Follow-up, 4: Other
    [Title] NVARCHAR(300),
    [Content] NTEXT NOT NULL,
    [CreatedBy] INT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    [Visibility] INT DEFAULT 2,  -- 1: Private, 2: Team, 3: Public
    [Tags] NVARCHAR(500),
    [Attachment] NVARCHAR(500),
    [IsArchived] BIT DEFAULT 0,
    CONSTRAINT [FK_Patient_Notes_Patient] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId])
);

CREATE INDEX [IX_CRM_Patient_Notes_PatientId] ON [dbo].[CRM_Patient_Notes]([PatientId]);
CREATE INDEX [IX_CRM_Patient_Notes_CreatedDate] ON [dbo].[CRM_Patient_Notes]([CreatedDate]);
CREATE INDEX [IX_CRM_Patient_Notes_NoteType] ON [dbo].[CRM_Patient_Notes]([NoteType]);

-- ============================================================
-- 10. CRM_Insurance_Plan Table
-- ============================================================
CREATE TABLE [dbo].[CRM_Insurance_Plan] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [PatientId] INT NOT NULL,
    [InsuranceCompanyId] INT,
    [PolicyNumber] NVARCHAR(100),
    [PlanName] NVARCHAR(200),
    [CoveragePercentage] INT,
    [CoPay] DECIMAL(10,2),
    [StartDate] DATETIME,
    [EndDate] DATETIME,
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    CONSTRAINT [FK_Insurance_Plan_Patient] FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId])
);

CREATE INDEX [IX_CRM_Insurance_Plan_PatientId] ON [dbo].[CRM_Insurance_Plan]([PatientId]);
CREATE INDEX [IX_CRM_Insurance_Plan_IsActive] ON [dbo].[CRM_Insurance_Plan]([IsActive]);

-- ============================================================
-- 11. Populate CRM_Patient from existing Patient table (One-time migration)
-- ============================================================
-- Uncomment and run this ONCE after creating the tables
-- This assumes you have an existing Patient table
/*
INSERT INTO [dbo].[CRM_Patient] (
    [PatientId],
    [FullName_AR],
    [FullName_EN],
    [Email],
    [Phone],
    [DateOfBirth],
    [Gender],
    [NationalId],
    [BloodType],
    [ProfileImage],
    [CountryId],
    [CityId],
    [AreaId],
    [Address],
    [Latitude],
    [Longitude],
    [EmergencyContact],
    [EmergencyPhone],
    [OccupationId],
    [Status],
    [CreatedDate]
)
SELECT 
    [PatientId],
    [FullNameAr],
    [FullNameEn],
    [Email],
    [Phone],
    [DateOfBirth],
    [GenderId],
    [NationalID],
    [BloodTypeId],
    [ProfileImage],
    [CountryId],
    [CityId],
    [AreaId],
    [Address],
    [Latitude],
    [Longitude],
    [EmergencyContact],
    [EmergencyPhone],
    [OccupationId],
    1, -- Status = Active
    GETDATE()
FROM [dbo].[Patient]
WHERE [IsDeleted] = 0 OR [IsDeleted] IS NULL;
*/

-- ============================================================
-- 12. Populate CRM_Doctor from existing Doctor table (One-time migration)
-- ============================================================
-- Uncomment and run this ONCE after creating the tables
/*
INSERT INTO [dbo].[CRM_Doctor] (
    [DoctorId],
    [FullName_AR],
    [FullName_EN],
    [Email],
    [Phone],
    [SpecializationId],
    [SubSpecializationId],
    [LicenseNumber],
    [YearsOfExperience],
    [ProfileImage],
    [SeniorityLevelId],
    [Status],
    [CreatedDate]
)
SELECT 
    [DoctorId],
    [FirstNameAr] + ' ' + [LastNameAr],
    [FirstNameEn] + ' ' + [LastNameEn],
    [Email],
    [Phone],
    [SpecializationId],
    [SubSpecializationId],
    [LicenseNumber],
    [YearsOfExperience],
    [Image],
    [SeniorityLevelId],
    1, -- Status = Active
    GETDATE()
FROM [dbo].[Doctor]
WHERE [IsDeleted] = 0 OR [IsDeleted] IS NULL;
*/

-- ============================================================
-- 13. Populate CRM_Appointment from existing PatientAppointment table (One-time migration)
-- ============================================================
-- Uncomment and run this ONCE after creating the tables
/*
INSERT INTO [dbo].[CRM_Appointment] (
    [AppointmentId],
    [PatientId],
    [DoctorId],
    [ClinicId],
    [AppointmentDate],
    [Duration],
    [MedicalExaminationType],
    [Status],
    [Fees],
    [Paid],
    [CreatedBy],
    [CreatedDate],
    [Notes]
)
SELECT 
    [AppointmentId],
    [PatientId],
    [DoctorId],
    [ClinicId],
    [AppointmentDate],
    30, -- Default duration
    [MedicalExaminationTypeId],
    CASE 
        WHEN [IsCancel] = 1 THEN 3 -- Cancelled
        WHEN [IsCompleted] = 1 THEN 2 -- Completed
        WHEN [IsNoShow] = 1 THEN 4 -- No-Show
        ELSE 1 -- Scheduled
    END,
    [Fees],
    [IsPayed],
    [CreatedByUserId],
    [CreatedDate],
    [Notes]
FROM [dbo].[PatientAppointment]
WHERE [IsDeleted] = 0 OR [IsDeleted] IS NULL;
*/

-- ============================================================
-- 14. Create Views for CRM Reports (Optional)
-- ============================================================

-- View: Upcoming Appointments
CREATE VIEW [dbo].[v_CRM_Upcoming_Appointments] AS
SELECT 
    a.[AppointmentId],
    a.[PatientId],
    p.[FullName_AR] AS [PatientName],
    p.[Phone] AS [PatientPhone],
    a.[DoctorId],
    d.[FullName_AR] AS [DoctorName],
    a.[AppointmentDate],
    a.[AppointmentTime],
    a.[Duration],
    a.[Fees],
    a.[Status],
    a.[MedicalExaminationType]
FROM [dbo].[CRM_Appointment] a
INNER JOIN [dbo].[CRM_Patient] p ON a.[PatientId] = p.[PatientId]
INNER JOIN [dbo].[CRM_Doctor] d ON a.[DoctorId] = d.[DoctorId]
WHERE a.[AppointmentDate] >= CAST(GETDATE() AS DATE)
    AND a.[Status] = 1 -- Scheduled
ORDER BY a.[AppointmentDate], a.[AppointmentTime];

-- View: Patient Appointment History
CREATE VIEW [dbo].[v_CRM_Patient_Appointment_History] AS
SELECT 
    a.[AppointmentId],
    a.[PatientId],
    d.[FullName_AR] AS [DoctorName],
    d.[SpecializationId],
    a.[AppointmentDate],
    a.[Duration],
    a.[Fees],
    a.[Status],
    a.[Notes],
    DATEDIFF(DAY, a.[AppointmentDate], GETDATE()) AS [DaysAgo]
FROM [dbo].[CRM_Appointment] a
INNER JOIN [dbo].[CRM_Doctor] d ON a.[DoctorId] = d.[DoctorId]
WHERE a.[AppointmentDate] < CAST(GETDATE() AS DATE)
ORDER BY a.[AppointmentDate] DESC;

-- View: Doctor Appointment Statistics
CREATE VIEW [dbo].[v_CRM_Doctor_Statistics] AS
SELECT 
    d.[DoctorId],
    d.[FullName_AR] AS [DoctorName],
    COUNT(DISTINCT a.[AppointmentId]) AS [TotalAppointments],
    SUM(CASE WHEN a.[Status] = 2 THEN 1 ELSE 0 END) AS [CompletedAppointments],
    SUM(CASE WHEN a.[Status] = 3 THEN 1 ELSE 0 END) AS [CancelledAppointments],
    SUM(CASE WHEN a.[Status] = 4 THEN 1 ELSE 0 END) AS [NoShowAppointments],
    SUM(CASE WHEN a.[Status] = 2 THEN a.[Fees] ELSE 0 END) AS [TotalRevenue],
    d.[RatingScore],
    d.[TotalReviews]
FROM [dbo].[CRM_Doctor] d
LEFT JOIN [dbo].[CRM_Appointment] a ON d.[DoctorId] = a.[DoctorId]
GROUP BY d.[DoctorId], d.[FullName_AR], d.[RatingScore], d.[TotalReviews];

-- ============================================================
-- Verification Queries
-- ============================================================

-- Check if all tables were created successfully
-- SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME LIKE 'CRM_%';

-- Count rows in each table
-- SELECT 'CRM_Patient' AS TableName, COUNT(*) AS RowCount FROM [dbo].[CRM_Patient]
-- UNION ALL
-- SELECT 'CRM_Appointment', COUNT(*) FROM [dbo].[CRM_Appointment]
-- UNION ALL
-- SELECT 'CRM_Doctor', COUNT(*) FROM [dbo].[CRM_Doctor]
-- UNION ALL
-- SELECT 'CRM_Activity', COUNT(*) FROM [dbo].[CRM_Activity];

-- ============================================================
-- End of Script
-- ============================================================
