# Zoho Clinic Schedule Service - Quick Reference

## 🚀 Quick Start

### Step 1: Register in Dependency Injection
```csharp
// In Startup.cs or Program.cs
services.AddScoped<IZohoClinicScheduleService, ZohoClinicScheduleService>();
```

### Step 2: Inject and Use
```csharp
public class YourController
{
    private readonly IZohoClinicScheduleService _scheduleService;
    
    public YourController(IZohoClinicScheduleService scheduleService)
    {
        _scheduleService = scheduleService;
    }
    
    public async Task SyncSchedules()
    {
        int count = await _scheduleService.ImportSchedulesFromZohoAsync();
    }
}
```

---

## 📦 Created Files

| File | Purpose |
|------|---------|
| `SalamTech.DTO/ZohoCRM/ZohoClinicScheduleDto.cs` | DTO for Zoho clinic schedule records |
| `SalamTech.BLL/Services/ZohoClinicScheduleService.cs` | Main service implementation |
| `SalamTech.BLL/Interfaces/IZohoClinicScheduleService.cs` | Service interface for DI |

---

## 📋 Main Methods

### Data Retrieval
```csharp
// Get all schedules
IEnumerable<ZohoClinicScheduleDto> schedules = 
    await _scheduleService.GetAllSchedulesAsync();

// Get single schedule
ZohoClinicScheduleDto schedule = 
    await _scheduleService.GetScheduleByIdAsync("scheduleId");
```

### Image Download
```csharp
// Download with 5-stage fallback
string imagePath = await _scheduleService.TryDownloadScheduleImageAsync(
    scheduleId: "id",
    imageField: schedule.RecordImage
);
// Returns: "/Images/ClinicSchedule/{guid}.jpg" or null
```

### Sync to Local Database
```csharp
// Single schedule
int? localId = await _scheduleService.UpsertDoctorWorkingDayFromScheduleAsync(schedule);

// All schedules (main import method)
int syncedCount = await _scheduleService.ImportSchedulesFromZohoAsync();
```

### Manual Linking
```csharp
// Link clinic by ZohoId
int? clinicId = await _scheduleService.LinkClinicByZohoIdAsync("zohoId");

// Link doctor by National ID (fetches from Zoho Contacts)
int? doctorId = await _scheduleService.LinkDoctorByNationalIdAsync("doctorZohoId");

// Map day name
int? dayId = await _scheduleService.MapDayNameToDayIdAsync("Saturday");
```

### Create/Update in Zoho
```csharp
// Single schedule
bool success = await _scheduleService.UpsertScheduleAsync(schedule);

// Bulk schedules
bool success = await _scheduleService.UpsertSchedulesBulkAsync(schedules);
```

### Delete
```csharp
// Single
bool success = await _scheduleService.DeleteScheduleAsync("id");

// Bulk
bool success = await _scheduleService.DeleteSchedulesBulkAsync(ids);
```

---

## 🔗 Field Mapping Reference

```
ZOHO                    →    LOCAL DATABASE
═══════════════════════════════════════════════════════════
Lookup_1.id            →    HealthEntity.Id
Doctor.id              →    Doctor.Id (via National_ID2)
Doctor.National_ID2    →    Doctor.NationalID
DateFrom               →    TimeSpan TimeFrom (HH:mm)
DateTo                 →    TimeSpan TimeTo (HH:mm)
Pick_List_1            →    Day.Id (by name match)
Name                   →    DoctorWorkingDay description
Fees                   →    DoctorWorkingDayTime.Fees
Follow_Up_Fees         →    DoctorWorkingDayTime.FollowUp_Fees
Max_No_Of_Patients     →    DoctorWorkingDayTime.MaxNoOfPatients
Record_Image           →    Saved to /Images/ClinicSchedule/
```

---

## 🖼️ Image Download Fallback Chain

```
Record_Image field
    ↓ Try Stage 1: fields_attachment_id
    ↓ Try Stage 2: file_id
    ↓ Try Stage 3: /photo endpoint
    ↓ Try Stage 4: download_url field
    ↓ Try Stage 5: Raw URL string
    ↓ All failed
    ↓ Return null
```

**All images:**
- Resized to max 700×700
- Saved as JPEG
- Stored in `/Images/ClinicSchedule/{guid}.jpg`

---

## 🔑 Key Features

✅ **5-Stage Image Fallback Pipeline** - Never miss an image  
✅ **Automatic Time Extraction** - Converts DateTime to HH:mm  
✅ **Two-Module Doctor Linking** - Handles Products + Contacts split  
✅ **Pagination Support** - Handles 200+ records per page  
✅ **Bulk Operations** - Create/update/delete multiple at once  
✅ **Comprehensive Logging** - Track all operations  
✅ **Error Resilience** - Graceful failures with logging  

---

## 📊 Zoho API Calls Made

| Operation | Endpoint |
|-----------|----------|
| Get schedules | `GET /CustomModule2?per_page=200` |
| Get single | `GET /CustomModule2/{id}` |
| Photo download | `GET /CustomModule2/{id}/photo` |
| Get doctor National ID | `GET /Contacts/{id}` |
| Create | `POST /CustomModule2` |
| Update | `PUT /CustomModule2/{id}` |
| Delete | `DELETE /CustomModule2/{id}` |
| Bulk upsert | `POST /CustomModule2/upsert` |

---

## ⚠️ Important Notes

1. **Doctor Linking is Two-Step:**
   - Zoho Products has Doctor.id + Doctor.name
   - Must call `/Contacts/{id}` to get National_ID2
   - Then match to local Doctor.NationalID

2. **Time Extraction:**
   - DateFrom/DateTo are full DateTime in Zoho
   - Service extracts only HH:mm portion
   - Uses "09:00" as default if not provided

3. **Day Mapping:**
   - Must match day name exactly with local Day table
   - Supports both English and Arabic names
   - Returns null if day not found

4. **Image Storage:**
   - Automatic directory creation
   - GUID-based filenames for uniqueness
   - Max 700×700 resolution maintained
   - JPEG format for compatibility

5. **Pagination:**
   - Automatic handling of multiple pages
   - 200 records per page
   - Transparent to caller

---

## 🧪 Testing Example

```csharp
[HttpPost("sync-schedules")]
public async Task<IActionResult> SyncSchedules()
{
    try
    {
        int syncedCount = await _scheduleService.ImportSchedulesFromZohoAsync();
        return Ok(new { message = $"Synced {syncedCount} schedules" });
    }
    catch (Exception ex)
    {
        return BadRequest(new { error = ex.Message });
    }
}
```

---

## 📞 Support

Check logs for:
- `Successfully retrieved X clinic schedules`
- `Linked clinic/doctor/day successfully`
- `Synced schedule to local database`
- `Error downloading image` - check image field format
- `Day not found` - verify day name in local database

