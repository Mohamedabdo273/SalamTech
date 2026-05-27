# CRM Database Schema & Implementation Guide

## 📊 Database Schema Design

### CRM_Patient Table (Enhanced Patient View for CRM)

```sql
CREATE TABLE [dbo].[CRM_Patient] (
    [PatientId] INT PRIMARY KEY NOT NULL,
    [FullName_AR] NVARCHAR(200) NOT NULL,
    [FullName_EN] NVARCHAR(200) NOT NULL,
    [Email] NVARCHAR(150),
    [Phone] NVARCHAR(20) NOT NULL,
    [DateOfBirth] DATETIME,
    [Age] INT COMPUTED,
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
    [EmergencyContact] NVARCHAR(200),
    [EmergencyPhone] NVARCHAR(20),
    [InsuranceCompanyId] INT,
    [InsuranceNumber] NVARCHAR(100),
    [OccupationId] INT,
    [Status] INT,  -- 1: Active, 2: Inactive, 3: Blocked
    [Notes] NTEXT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    [Tags] NVARCHAR(500),  -- Comma separated or JSON
    FOREIGN KEY ([CityId]) REFERENCES [dbo].[City]([CityId]),
    FOREIGN KEY ([AreaId]) REFERENCES [dbo].[Related_Areas]([AreaId]),
    FOREIGN KEY ([CountryId]) REFERENCES [dbo].[Country]([CountryId])
);

CREATE INDEX [IX_CRM_Patient_Phone] ON [CRM_Patient]([Phone]);
CREATE INDEX [IX_CRM_Patient_Email] ON [CRM_Patient]([Email]);
CREATE INDEX [IX_CRM_Patient_CityId] ON [CRM_Patient]([CityId]);
CREATE INDEX [IX_CRM_Patient_Status] ON [CRM_Patient]([Status]);
```

### CRM_Patient_Medical_Info Table

```sql
CREATE TABLE [dbo].[CRM_Patient_Medical_Info] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [PatientId] INT NOT NULL UNIQUE,
    [BloodType] INT,
    [Allergies_Medicine] NTEXT,  -- JSON array or comma-separated
    [Allergies_Food] NTEXT,
    [ChronicDiseases] NTEXT,  -- JSON array or comma-separated
    [CurrentMedications] NTEXT,  -- JSON array
    [SurgicalHistory] NTEXT,  -- Free text or JSON
    [FamilyHistory] NTEXT,
    [LastVisitDate] DATETIME,
    [LastVisitDoctorId] INT,
    [LastVisitNotes] NTEXT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId]),
    FOREIGN KEY ([LastVisitDoctorId]) REFERENCES [dbo].[Doctor]([DoctorId])
);
```

### CRM_Appointment Table (Enhanced Appointment View for CRM)

```sql
CREATE TABLE [dbo].[CRM_Appointment] (
    [AppointmentId] INT PRIMARY KEY NOT NULL,
    [PatientId] INT NOT NULL,
    [DoctorId] INT NOT NULL,
    [ClinicId] INT,
    [HealthEntityId] INT,
    [AppointmentDate] DATETIME NOT NULL,
    [Duration] INT,  -- in minutes
    [MedicalExaminationType] INT,  -- 1: Clinic, 2: Online, 3: Home
    [Status] INT,  -- 1: Scheduled, 2: Completed, 3: Cancelled, 4: No-Show, 5: Pending
    [Fees] DECIMAL(10,2),
    [Paid] BIT DEFAULT 0,
    [PaymentMethod] INT,  -- 1: Cash, 2: Card, 3: Insurance, 4: Bank Transfer
    [PaymentDate] DATETIME,
    [CancellationReason] NVARCHAR(500),
    [CancelledBy] INT,  -- UserId
    [CancelledDate] DATETIME,
    [CreatedBy] INT,  -- CS or Patient UserId
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [UpdatedBy] INT,
    [Notes] NTEXT,
    [RemindersSet] BIT DEFAULT 0,
    FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId]),
    FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[Doctor]([DoctorId])
);

CREATE INDEX [IX_CRM_Appointment_PatientId] ON [CRM_Appointment]([PatientId]);
CREATE INDEX [IX_CRM_Appointment_DoctorId] ON [CRM_Appointment]([DoctorId]);
CREATE INDEX [IX_CRM_Appointment_AppointmentDate] ON [CRM_Appointment]([AppointmentDate]);
CREATE INDEX [IX_CRM_Appointment_Status] ON [CRM_Appointment]([Status]);
```

### CRM_Appointment_History Table

```sql
CREATE TABLE [dbo].[CRM_Appointment_History] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [AppointmentId] INT NOT NULL,
    [PreviousStatus] INT,
    [NewStatus] INT NOT NULL,
    [ChangedBy] INT,
    [ChangedDate] DATETIME DEFAULT GETDATE(),
    [Reason] NVARCHAR(500),
    [Notes] NTEXT,
    FOREIGN KEY ([AppointmentId]) REFERENCES [dbo].[CRM_Appointment]([AppointmentId])
);

CREATE INDEX [IX_CRM_Appointment_History_AppointmentId] ON [CRM_Appointment_History]([AppointmentId]);
```

### CRM_Doctor Table (Enhanced Doctor View for CRM)

```sql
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
    [Status] INT,  -- 1: Active, 2: Inactive, 3: On-Leave, 4: Blocked
    [RatingScore] DECIMAL(3,2),  -- 1 to 5
    [TotalReviews] INT DEFAULT 0,
    [TotalAppointments] INT DEFAULT 0,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    [Notes] NTEXT,
    [VerificationStatus] INT,  -- 1: Pending, 2: Verified, 3: Rejected
    FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[Doctor]([DoctorId])
);

CREATE INDEX [IX_CRM_Doctor_SpecializationId] ON [CRM_Doctor]([SpecializationId]);
CREATE INDEX [IX_CRM_Doctor_Status] ON [CRM_Doctor]([Status]);
CREATE INDEX [IX_CRM_Doctor_RatingScore] ON [CRM_Doctor]([RatingScore]);
```

### CRM_Doctor_Schedule Table

```sql
CREATE TABLE [dbo].[CRM_Doctor_Schedule] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [DoctorId] INT NOT NULL,
    [ClinicId] INT,
    [DayOfWeek] INT,  -- 0: Saturday, 1: Sunday, ..., 6: Friday (Islamic calendar)
    [StartTime] TIME,
    [EndTime] TIME,
    [SlotDuration] INT,  -- in minutes
    [MaxPatientsPerSlot] INT,
    [IsActive] BIT DEFAULT 1,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [UpdatedDate] DATETIME,
    FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[CRM_Doctor]([DoctorId])
);

CREATE INDEX [IX_CRM_Doctor_Schedule_DoctorId_DayOfWeek] ON [CRM_Doctor_Schedule]([DoctorId], [DayOfWeek]);
```

### CRM_Doctor_Vacation Table

```sql
CREATE TABLE [dbo].[CRM_Doctor_Vacation] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [DoctorId] INT NOT NULL,
    [FromDate] DATETIME NOT NULL,
    [ToDate] DATETIME NOT NULL,
    [Reason] NVARCHAR(500),
    [ReplacementDoctorId] INT,
    [ApprovedBy] INT,
    [ApprovedDate] DATETIME,
    [Status] INT,  -- 1: Pending, 2: Approved, 3: Rejected
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    FOREIGN KEY ([DoctorId]) REFERENCES [dbo].[CRM_Doctor]([DoctorId]),
    FOREIGN KEY ([ReplacementDoctorId]) REFERENCES [dbo].[CRM_Doctor]([DoctorId])
);
```

### CRM_Activity Table

```sql
CREATE TABLE [dbo].[CRM_Activity] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [PatientId] INT NOT NULL,
    [ActivityType] INT,  -- 1: Call, 2: Email, 3: SMS, 4: Note, 5: Appointment, 6: Other
    [Description] NTEXT NOT NULL,
    [CreatedBy] INT,
    [CreatedDate] DATETIME DEFAULT GETDATE(),
    [Status] INT,  -- 1: Completed, 2: Pending, 3: Follow-up
    [FollowUpDate] DATETIME,
    [RelatedAppointmentId] INT,
    [RelatedTicketId] INT,
    [Duration] INT,  -- in minutes (for calls)
    FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId]),
    FOREIGN KEY ([RelatedAppointmentId]) REFERENCES [dbo].[CRM_Appointment]([AppointmentId]),
    FOREIGN KEY ([RelatedTicketId]) REFERENCES [dbo].[CRM_Tickets]([Id])
);

CREATE INDEX [IX_CRM_Activity_PatientId] ON [CRM_Activity]([PatientId]);
CREATE INDEX [IX_CRM_Activity_CreatedDate] ON [CRM_Activity]([CreatedDate]);
```

### CRM_Patient_Notes Table

```sql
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
    [Visibility] INT,  -- 1: Private, 2: Team, 3: Public
    [Tags] NVARCHAR(500),
    [Attachment] NVARCHAR(500),  -- File path
    [IsArchived] BIT DEFAULT 0,
    FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId])
);

CREATE INDEX [IX_CRM_Patient_Notes_PatientId] ON [CRM_Patient_Notes]([PatientId]);
CREATE INDEX [IX_CRM_Patient_Notes_CreatedDate] ON [CRM_Patient_Notes]([CreatedDate]);
```

### CRM_Insurance_Plan Table

```sql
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
    FOREIGN KEY ([PatientId]) REFERENCES [dbo].[CRM_Patient]([PatientId])
);
```

---

## 🔗 Entity Relationships Diagram

```
CRM_Patient
    ├─ (1:N) CRM_Patient_Medical_Info
    ├─ (1:N) CRM_Appointment
    ├─ (1:N) CRM_Activity
    ├─ (1:N) CRM_Patient_Notes
    └─ (1:N) CRM_Insurance_Plan

CRM_Appointment
    ├─ (N:1) CRM_Patient
    ├─ (N:1) CRM_Doctor
    └─ (1:N) CRM_Appointment_History

CRM_Doctor
    ├─ (1:N) CRM_Appointment
    ├─ (1:N) CRM_Doctor_Schedule
    ├─ (1:N) CRM_Doctor_Vacation
    └─ (N:1) CRM_Doctor (Self for ReplacementDoctorId)

CRM_Activity
    ├─ (N:1) CRM_Patient
    ├─ (N:1) CRM_Appointment
    └─ (N:1) CRM_Tickets

CRM_Patient_Notes
    └─ (N:1) CRM_Patient
```

---

## 📋 DTO Structure for CRM

### Patient DTOs

```csharp
// List/Search DTO
public class CRMPatientSearchDto : PagedResultRequestDto
{
    public string SearchTerm { get; set; }
    public int? CityId { get; set; }
    public int? AreaId { get; set; }
    public int? Gender { get; set; }
    public int? Status { get; set; }
    public string Tags { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public string SortBy { get; set; } = "Name"; // Name, Phone, LastAppointment
    public bool SortDescending { get; set; }
}

// Response DTO
public class CRMPatientListDto
{
    public int PatientId { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; }
    public string City { get; set; }
    public string Area { get; set; }
    public string Status { get; set; }
    public DateTime? LastAppointment { get; set; }
    public DateTime? NextAppointment { get; set; }
    public string InsuranceCompany { get; set; }
    public string Tags { get; set; }
    public string ProfileImage { get; set; }
}

// Detail DTO
public class CRMPatientDetailDto : CRMPatientListDto
{
    public string ProfileImage { get; set; }
    public string Address { get; set; }
    public string Latitude { get; set; }
    public string Longitude { get; set; }
    public string EmergencyContact { get; set; }
    public string EmergencyPhone { get; set; }
    public string BloodType { get; set; }
    public string Occupation { get; set; }
    public string InsuranceNumber { get; set; }
    public string MedicalHistory { get; set; }
    public List<CRMAppointmentListDto> UpcomingAppointments { get; set; }
    public List<CRMAppointmentListDto> PastAppointments { get; set; }
    public List<CRMPatientNoteDto> Notes { get; set; }
}

// Create/Update DTO
public class CRMPatientCreateUpdateDto
{
    [Required]
    public string FullName_AR { get; set; }
    [Required]
    public string FullName_EN { get; set; }
    [EmailAddress]
    public string Email { get; set; }
    [Required]
    public string Phone { get; set; }
    public DateTime DateOfBirth { get; set; }
    public int Gender { get; set; }
    public string NationalId { get; set; }
    public int BloodType { get; set; }
    public int CityId { get; set; }
    public int AreaId { get; set; }
    public string Address { get; set; }
    public string EmergencyContact { get; set; }
    public string EmergencyPhone { get; set; }
    public int? InsuranceCompanyId { get; set; }
    public string InsuranceNumber { get; set; }
    public string Tags { get; set; }
    public int Status { get; set; } = 1; // Active by default
}
```

### Appointment DTOs

```csharp
public class CRMAppointmentSearchDto : PagedResultRequestDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? PatientId { get; set; }
    public int? DoctorId { get; set; }
    public int? Status { get; set; }
    public int? ClinicId { get; set; }
    public int? ExaminationType { get; set; }
    public string PatientName { get; set; }
    public string DoctorName { get; set; }
}

public class CRMAppointmentListDto
{
    public int AppointmentId { get; set; }
    public int PatientId { get; set; }
    public string PatientName { get; set; }
    public string PatientPhone { get; set; }
    public int DoctorId { get; set; }
    public string DoctorName { get; set; }
    public string Specialization { get; set; }
    public DateTime AppointmentDate { get; set; }
    public TimeSpan AppointmentTime { get; set; }
    public int Duration { get; set; }
    public string Type { get; set; } // Clinic, Online, Home
    public string Location { get; set; }
    public string Status { get; set; }
    public decimal Fees { get; set; }
    public bool Paid { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}

public class CRMAppointmentCreateDto
{
    [Required]
    public int PatientId { get; set; }
    [Required]
    public int DoctorId { get; set; }
    [Required]
    public DateTime AppointmentDate { get; set; }
    public int DoctorWorkingDayTimeId { get; set; }
    [Required]
    public int MedicalExaminationType { get; set; }
    public string Notes { get; set; }
    public decimal? Fees { get; set; }
    public int? PaymentMethod { get; set; }
}

public class CRMAppointmentCancelDto
{
    [Required]
    public int AppointmentId { get; set; }
    [Required]
    public string CancellationReason { get; set; }
}

public class CRMAppointmentCompleteDto
{
    [Required]
    public int AppointmentId { get; set; }
    public string MedicalNotes { get; set; }
    public bool IsNoShow { get; set; }
    public decimal? ActualFees { get; set; }
}
```

### Doctor DTOs

```csharp
public class CRMDoctorSearchDto : PagedResultRequestDto
{
    public int? SpecializationId { get; set; }
    public int? SubSpecializationId { get; set; }
    public int? CityId { get; set; }
    public int? AreaId { get; set; }
    public DateTime? FromDate { get; set; }
    public TimeSpan? FromTime { get; set; }
    public TimeSpan? ToTime { get; set; }
    public int? MinRating { get; set; }
    public decimal? MinFees { get; set; }
    public decimal? MaxFees { get; set; }
    public int? ServiceType { get; set; } // 1: Clinic, 2: Online, 3: Home
}

public class CRMDoctorListDto
{
    public int DoctorId { get; set; }
    public string FullName { get; set; }
    public string Specialization { get; set; }
    public string SubSpecialization { get; set; }
    public int YearsOfExperience { get; set; }
    public string ProfileImage { get; set; }
    public string ClinicName { get; set; }
    public string Location { get; set; }
    public DateTime? NextAvailableSlot { get; set; }
    public decimal Fees { get; set; }
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }
    public string Status { get; set; }
}

public class CRMDoctorDetailDto : CRMDoctorListDto
{
    public string Email { get; set; }
    public string Phone { get; set; }
    public string LicenseNumber { get; set; }
    public string SeniorityLevel { get; set; }
    public List<string> ServiceTypes { get; set; }
    public List<CRMDoctorScheduleDto> Schedule { get; set; }
    public int TotalAppointments { get; set; }
    public string Bio { get; set; }
}

public class CRMDoctorScheduleDto
{
    public int Id { get; set; }
    public string DayOfWeek { get; set; }
    public TimeSpan StartTime { get; set; }
    public TimeSpan EndTime { get; set; }
    public int SlotDuration { get; set; }
    public int MaxPatientsPerSlot { get; set; }
}
```

---

## 🎯 Implementation Checklist

- [ ] Create database tables (SQL scripts)
- [ ] Create Core/Entity models
- [ ] Create DTOs for each module
- [ ] Create BLL (Business Logic Layer) classes
  - [ ] CRMPatientBLL
  - [ ] CRMAppointmentBLL
  - [ ] CRMDoctorBLL
  - [ ] CRMActivityBLL
- [ ] Create API Controllers
  - [ ] CRMPatientController
  - [ ] CRMAppointmentController
  - [ ] CRMDoctorController
  - [ ] CRMActivityController
- [ ] Add Validations
- [ ] Add Error Handling
- [ ] Create Migrations (if using EF)
- [ ] Add Unit Tests
- [ ] Add Integration Tests
- [ ] Create API Documentation (Swagger)
- [ ] Create Database views for reporting

---

## 📌 Key Considerations

1. **Data Consistency**: Sync with existing Patient and Appointment tables
2. **Performance**: Use proper indexing on frequently searched columns
3. **Security**: Implement role-based access control (Admin, CS, Doctor, Patient)
4. **Audit Trail**: Track all changes with CreatedBy, UpdatedBy, timestamps
5. **Search**: Implement full-text search for names and descriptions
6. **Notifications**: Integrate SMS/Email/WhatsApp for appointment reminders
7. **Reporting**: Create views for analytics and reporting
8. **Soft Delete**: Consider implementing soft deletes instead of hard deletes
9. **Multi-language**: Support both AR and EN for all text fields
10. **Time Zone**: Handle time zones properly for international use
