# Zoho Clinic Schedule - Complete Integration Workflow

## 📊 Data Flow Diagram

```
┌─────────────────────────────────────────────────────────────────┐
│                    ZOHO CRM (CustomModule2)                     │
│                      Clinic Schedule Module                      │
└─────────────────────────────────────────────────────────────────┘
                              ↓
                  ┌─────────────────────────┐
                  │ Fetch All Schedules     │
                  │ GetAllSchedulesAsync()  │
                  │ (200 per page)          │
                  └─────────────────────────┘
                              ↓
        ┌─────────────────────┴──────────────────────┐
        ↓                                            ↓
    ┌────────────────────┐            ┌─────────────────────────┐
    │ Record_Image Field │            │ Schedule Data Fields    │
    │                    │            │                         │
    │ Fallback Pipeline: │            │ - Lookup_1 (Clinic)    │
    │ 1. attachment_id   │            │ - Doctor               │
    │ 2. file_id         │            │ - DateFrom/DateTo      │
    │ 3. /photo endpoint │            │ - Pick_List_1 (Day)    │
    │ 4. download_url    │            │ - Fees, FollowUpFees   │
    │ 5. raw URL         │            │ - MaxNoOfPatients      │
    │                    │            │                         │
    │ ↓ DOWNLOAD         │            │ ↓ EXTRACT & MAP        │
    │                    │            │                         │
    │ /Images/Clinic     │            │                         │
    │ Schedule/xxx.jpg   │            │                         │
    └────────────────────┘            └─────────────────────────┘
        ↓                                 ↓
        │                                 │
        └────────────┬────────────────────┘
                     ↓
    ┌───────────────────────────────────────────┐
    │  Data Mapping & Local Database Linking    │
    └───────────────────────────────────────────┘
                     ↓
        ┌────────────┴──────────────────┐
        ↓                               ↓
    ┌─────────────────┐         ┌──────────────────┐
    │ STEP 1: CLINIC  │         │ STEP 2: DOCTOR   │
    │                 │         │                  │
    │ Lookup_1.id     │         │ Doctor.id        │
    │   ↓             │         │   ↓              │
    │ Find HealthEntity│         │ Call /Contacts  │
    │ where ZohoId    │         │   ↓             │
    │   ↓             │         │ Extract National │
    │ Get ClinicId    │         │ _ID2             │
    └────────┬────────┘         │   ↓              │
             │                  │ Find Doctor      │
             │                  │ where NationalID │
             │                  │   ↓              │
             │                  │ Get DoctorId     │
             │                  └────────┬─────────┘
             │                           ↓
             │         ┌─────────────────────────────┐
             │         │ STEP 3: DAY MAPPING         │
             │         │ Pick_List_1 = "Saturday"    │
             │         │   ↓                         │
             │         │ Search Day table            │
             │         │   ↓                         │
             │         │ Get DayId                   │
             │         └────────────┬────────────────┘
             │                      ↓
             └──────────┬───────────────────┬───────────┐
                        ↓                   ↓           ↓
            ┌─────────────────────┐  ┌───────────┐  ┌──────────┐
            │ Find/Create         │  │ DayId     │  │ DoctorId │
            │ DoctorWorkingDay    │  │ ClinicId  │  │          │
            │ (HealthEntityDoctor │  │ Extracted │  │ From     │
            │  + DayId)           │  │ and       │  │ Linking  │
            │                     │  │ Linked    │  │          │
            └────────────┬────────┘  └───────────┘  └──────────┘
                         ↓
            ┌──────────────────────────────────────────┐
            │ STEP 4: CREATE DoctorWorkingDayTime      │
            │ ────────────────────────────────────────  │
            │ TimeFrom: DateFrom.ToString("HH:mm")     │
            │ TimeTo: DateTo.ToString("HH:mm")         │
            │ Fees: From Fees field                    │
            │ FollowUp_Fees: From Follow_Up_Fees       │
            │ MaxNoOfPatients: From Max_No_Of_Patients │
            │ Inactive: false                          │
            └────────────┬─────────────────────────────┘
                         ↓
            ┌──────────────────────────────────────────┐
            │        LOCAL DATABASE UPDATED            │
            │                                          │
            │ DoctorWorkingDayTime Record Created:     │
            │ - Id: auto-generated                     │
            │ - DoctorWorkingDayId: linked             │
            │ - TimeFrom: extracted time               │
            │ - TimeTo: extracted time                 │
            │ - Fees: stored                           │
            │ - FollowUp_Fees: stored                  │
            │ - MaxNoOfPatients: stored                │
            │ - ImagePath: /Images/ClinicSchedule/...  │
            └──────────────────────────────────────────┘
```

---

## 🔄 Complete Method Flow

### Main Import Method: `ImportSchedulesFromZohoAsync()`

```
ImportSchedulesFromZohoAsync()
    │
    ├─► GetAllSchedulesAsync()
    │   └─► Fetch all schedules from Zoho with pagination
    │       Returns: List<ZohoClinicScheduleDto>
    │
    ├─► FOR EACH schedule IN schedules:
    │   │
    │   └─► UpsertDoctorWorkingDayFromScheduleAsync(schedule)
    │       │
    │       ├─► LinkClinicByZohoIdAsync(clinicZohoId)
    │       │   └─► Search HealthEntity.ZohoId == clinicZohoId
    │       │       Returns: ClinicId or null
    │       │
    │       ├─► LinkDoctorByNationalIdAsync(doctorZohoId)
    │       │   │
    │       │   ├─► GetDoctorNationalIdFromZohoAsync(doctorZohoId)
    │       │   │   └─► GET /Contacts/{doctorZohoId}
    │       │   │       Extract: National_ID2
    │       │   │
    │       │   └─► Search Doctor.NationalID == national_id_2
    │       │       Returns: DoctorId or null
    │       │
    │       ├─► MapDayNameToDayIdAsync(dayName)
    │       │   └─► Search Day.Name OR Day.NameAr == dayName
    │       │       Returns: DayId or null
    │       │
    │       ├─► Find/Create DoctorWorkingDay
    │       │   └─► WHERE HealthEntityDoctorId = linkedDoctorClinicId
    │       │       AND DayId = mappedDayId
    │       │
    │       ├─► Create DoctorWorkingDayTime
    │       │   ├─► TimeFrom = TimeSpan.Parse(schedule.GetTimeFrom())
    │       │   ├─► TimeTo = TimeSpan.Parse(schedule.GetTimeTo())
    │       │   ├─► Fees = schedule.Fees
    │       │   ├─► FollowUp_Fees = schedule.FollowUpFees
    │       │   ├─► MaxNoOfPatients = schedule.MaxNumberOfPatients
    │       │   └─► Inactive = false
    │       │
    │       └─► Save to database
    │           Returns: DoctorWorkingDayTimeId or null
    │
    └─► Return total synced count
```

---

## 🖼️ Image Download Detailed Flow

```
TryDownloadScheduleImageAsync(scheduleId, imageField)
    │
    ├─► ExtractZohoImageIds(imageField)
    │   │
    │   ├─ IF JsonElement.Array:
    │   │  └─► Extract fields_attachment_id, file_id, download_url
    │   │
    │   ├─ IF JsonElement.Object:
    │   │  └─► Extract fields_attachment_id, file_id, download_url
    │   │
    │   └─ IF JsonElement.String OR string:
    │      └─► Use as raw URL
    │
    ├─► TRY Stage 1: DownloadFieldsAttachmentAsync(fields_attachment_id)
    │   │
    │   ├─► GET /attachments?actions=download_fields_attachment&id={id}
    │   │
    │   ├─► IF success:
    │   │   ├─► Load image bytes
    │   │   ├─► Resize using ImageSharp (max 700×700)
    │   │   ├─► Save as JPEG to /Images/ClinicSchedule/{guid}.jpg
    │   │   └─► RETURN path ✓
    │   │
    │   └─► IF fail: Continue to Stage 2
    │
    ├─► TRY Stage 2: DownloadFileByIdAsync(file_id)
    │   │
    │   ├─► GET /files?id={file_id}
    │   ├─► [Same processing as Stage 1]
    │   └─► IF fail: Continue to Stage 3
    │
    ├─► TRY Stage 3: DownloadSchedulePhotoAsync(scheduleId)
    │   │
    │   ├─► GET /CustomModule2/{scheduleId}/photo
    │   ├─► [Same processing as Stage 1]
    │   └─► IF fail: Continue to Stage 4
    │
    ├─► TRY Stage 4: DownloadFromUrlAsync(download_url)
    │   │
    │   ├─► GET {download_url}
    │   ├─► [Same processing as Stage 1]
    │   └─► IF fail: Continue to Stage 5
    │
    ├─► TRY Stage 5: DownloadFromUrlAsync(raw_url)
    │   │
    │   ├─► Validate URL format (http/https)
    │   ├─► GET {raw_url}
    │   ├─► [Same processing as Stage 1]
    │   └─► IF fail: Return null
    │
    └─► FINAL RESULT
        ├─ IF downloaded: /Images/ClinicSchedule/{guid}.jpg
        └─ IF all failed: null
```

---

## 💾 Database Changes

### New Records Created/Updated

#### 1. DoctorWorkingDay
```
CREATE/UPDATE DoctorWorkingDay
  ├─ HealthEntityDoctorId: [Clinic Doctor Link]
  ├─ DayId: [Mapped from Zoho Day]
  └─ Inactive: false
```

#### 2. DoctorWorkingDayTime
```
CREATE DoctorWorkingDayTime
  ├─ DoctorWorkingDayId: [Created above]
  ├─ TimeFrom: [Extracted from DateFrom]
  ├─ TimeTo: [Extracted from DateTo]
  ├─ Fees: [From Fees field]
  ├─ FollowUp_Fees: [From Follow_Up_Fees]
  ├─ MaxNoOfPatients: [From Max_No_Of_Patients]
  ├─ Inactive: false
  └─ ImagePath: [From downloaded image]
```

---

## 📋 Field Transformation Examples

### Example 1: Time Extraction
```
Zoho Input:  DateFrom = DateTime(2024-01-15T09:30:00)
             DateTo   = DateTime(2024-01-15T17:00:00)
                        ↓
Service:     schedule.GetTimeFrom()  → "09:30"
             schedule.GetTimeTo()    → "17:00"
                        ↓
Local DB:    TimeSpan.Parse("09:30") → 09:30:00
             TimeSpan.Parse("17:00") → 17:00:00
```

### Example 2: Clinic Linking
```
Zoho Input:  Lookup_1.id = "112233445566778899"
                        ↓
Service:     LinkClinicByZohoIdAsync("112233445566778899")
             Search: HealthEntity.ZohoId == "112233445566778899"
                        ↓
Local DB:    HealthEntity.Id = 42
```

### Example 3: Doctor Linking (Two-Step)
```
Zoho Input:  Doctor.id = "998877665544332211"
                        ↓
Zoho Call:   GET /Contacts/998877665544332211
             Response: { ..., National_ID2: "29912345678901" }
                        ↓
Service:     LinkDoctorByNationalIdAsync("998877665544332211")
             Extract: national_id_2 = "29912345678901"
             Search: Doctor.NationalID == "29912345678901"
                        ↓
Local DB:    Doctor.Id = 5
```

### Example 4: Day Mapping
```
Zoho Input:  Pick_List_1 = "Saturday"
                        ↓
Service:     MapDayNameToDayIdAsync("Saturday")
             Search: Day.Name == "Saturday" OR Day.NameAr == "السبت"
                        ↓
Local DB:    Day.Id = 1
```

---

## 🔌 Integration Points

### Controller Example
```csharp
[ApiController]
[Route("api/[controller]")]
public class ScheduleController : ControllerBase
{
    private readonly IZohoClinicScheduleService _scheduleService;
    
    public ScheduleController(IZohoClinicScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }
    
    [HttpPost("import")]
    public async Task<IActionResult> ImportSchedules()
    {
        var count = await _scheduleService.ImportSchedulesFromZohoAsync();
        return Ok(new { syncedCount = count });
    }
    
    [HttpGet("{scheduleId}")]
    public async Task<IActionResult> GetSchedule(string scheduleId)
    {
        var schedule = await _scheduleService.GetScheduleByIdAsync(scheduleId);
        if (schedule == null) return NotFound();
        return Ok(schedule);
    }
    
    [HttpPost("sync-single")]
    public async Task<IActionResult> SyncSchedule([FromBody] ZohoClinicScheduleDto schedule)
    {
        var localId = await _scheduleService.UpsertDoctorWorkingDayFromScheduleAsync(schedule);
        return localId.HasValue ? Ok(new { id = localId }) : BadRequest("Sync failed");
    }
}
```

### Scheduled Job Example (Hangfire)
```csharp
public class ZohoSyncJob
{
    private readonly IZohoClinicScheduleService _scheduleService;
    
    public async Task SyncSchedulesPeriodically()
    {
        RecurringJob.AddOrUpdate(
            "sync-zoho-schedules",
            async () => await _scheduleService.ImportSchedulesFromZohoAsync(),
            Cron.Daily(2) // Run daily at 2 AM
        );
    }
}
```

---

## ✅ Validation Checklist

Before going live, verify:

- [ ] ZohoSettings configured in appsettings.json
- [ ] All repositories registered in DI container
- [ ] IZohoClinicScheduleService registered in DI
- [ ] ImageStoragePath points to writable directory
- [ ] Zoho OAuth token is valid and refreshable
- [ ] All HealthEntity records have ZohoId populated
- [ ] All Doctor records have NationalID populated
- [ ] Day table has expected entries (Saturday, Sunday, etc.)
- [ ] Sample import completes without errors
- [ ] Images download and save correctly
- [ ] Local database records created with correct relationships

