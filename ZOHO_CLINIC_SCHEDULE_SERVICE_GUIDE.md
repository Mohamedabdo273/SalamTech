# Zoho Clinic Schedule Service - Implementation Guide

## Overview
Complete service implementation for syncing clinic schedules from Zoho CRM (CustomModule2) to the local database. Handles full data mapping, image downloads, and relationship linking.

---

## 📁 Files Created

### 1. **ZohoClinicScheduleDto.cs**
**Location:** `SalamTech.DTO/ZohoCRM/ZohoClinicScheduleDto.cs`

DTO class for Zoho Clinic Schedule records with the following fields:

| Zoho Field | DTO Property | Type | Purpose |
|-----------|--------------|------|---------|
| `id` | `Id` | string | Zoho record ID |
| `Lookup_1` | `Clinic` | ZohoLookupDto | Clinic/HealthEntity reference |
| `Doctor` | `Doctor` | ZohoLookupDto | Doctor reference (ID + Name) |
| `Doctor.National_ID2` | `DoctorNationalId` | string | Doctor's National ID (extracted separately) |
| `DateFrom` | `DateFrom` | DateTime? | Schedule start (full datetime) |
| `DateTo` | `DateTo` | DateTime? | Schedule end (full datetime) |
| `Pick_List_1` | `Day` | string | Day of week (e.g., "Saturday") |
| `Record_Image` | `RecordImage` | object | Schedule image (supports fallback pipeline) |
| `Name` | `Name` | string | Schedule name/title |
| `Fees` | `Fees` | decimal? | Consultation fees |
| `Follow_Up_Fees` | `FollowUpFees` | decimal? | Follow-up consultation fees |
| `Max_No_Of_Patients` | `MaxNumberOfPatients` | int? | Max patients allowed |
| `Email` | `Email` | string | Primary email |
| `Email_Opt_Out` | `EmailOptOut` | bool? | Email opt-out flag |
| `Secondary_Email` | `SecondaryEmail` | string | Secondary email |
| `Owner` | `Owner` | Owner | Record owner |
| `Created_By` | `CreatedBy` | string | Created by user |
| `Modified_By` | `ModifiedBy` | string | Modified by user |
| `Tag` | `Tag` | string | Record tags |
| `Connected_To__s` | `ConnectedTo` | object | Multi-module lookup |
| `Connected_To` | `ConnectedToAlt` | string | Connection field |

**Helper Methods:**
```csharp
string GetTimeFrom()        // Extracts HH:mm from DateFrom
string GetTimeTo()          // Extracts HH:mm from DateTo
string GetClinicZohoId()    // Gets Clinic lookup ID
string GetDoctorZohoId()    // Gets Doctor lookup ID
string GetClinicName()      // Gets Clinic name
string GetDoctorName()      // Gets Doctor name
```

---

### 2. **ZohoClinicScheduleService.cs**
**Location:** `SalamTech.BLL/Services/ZohoClinicScheduleService.cs`

Main service class implementing all CRUD, sync, and data mapping operations.

#### Key Features:

##### A. **Authentication & API Setup**
- OAuth token refresh with 5-minute buffer
- Automatic re-authentication
- Authenticated HTTP client for all requests
- API URL building with proper endpoint formatting

##### B. **Data Retrieval**
```csharp
// Get all schedules with pagination (200 per page)
Task<IEnumerable<ZohoClinicScheduleDto>> GetAllSchedulesAsync()

// Get single schedule by Zoho ID
Task<ZohoClinicScheduleDto> GetScheduleByIdAsync(string scheduleId)
```

##### C. **Image Download Pipeline** (5-Stage Fallback)
```csharp
Task<string> TryDownloadScheduleImageAsync(string scheduleId, object imageField)
```

**Stages:**
1. **fields_attachment** - If Record_Image has `fields_attachment_id`
2. **file_id** - If Record_Image has `file_id`
3. **/photo endpoint** - Direct Zoho CustomModule2/{id}/photo
4. **download_url** - If Record_Image has direct URL
5. **Raw URL** - Last resort if field contains HTTP(S) URL

**Image Processing:**
- Max resolution: 700×700 pixels
- Output format: JPEG
- Storage path: `/Images/ClinicSchedule/`
- Naming: GUID-based (e.g., `a1b2c3d4-e5f6-7890-abcd.jpg`)

##### D. **Create/Update Operations**
```csharp
// Single schedule upsert
Task<bool> UpsertScheduleAsync(ZohoClinicScheduleDto schedule)

// Bulk schedules upsert
Task<bool> UpsertSchedulesBulkAsync(IEnumerable<ZohoClinicScheduleDto> schedules)
```

##### E. **Delete Operations**
```csharp
// Single schedule delete
Task<bool> DeleteScheduleAsync(string scheduleId)

// Bulk schedules delete
Task<bool> DeleteSchedulesBulkAsync(IEnumerable<string> scheduleIds)
```

##### F. **Data Mapping & Local Sync**
```csharp
// Main upsert method - orchestrates all mapping
Task<int?> UpsertDoctorWorkingDayFromScheduleAsync(ZohoClinicScheduleDto schedule)

// Map Clinic ZohoId → Local HealthEntity Id
Task<int?> LinkClinicByZohoIdAsync(string clinicZohoId)

// Map Doctor ZohoId → Local Doctor Id (via National ID)
Task<int?> LinkDoctorByNationalIdAsync(string doctorZohoId)

// Map Day name → Local DayId
Task<int?> MapDayNameToDayIdAsync(string dayName)
```

##### G. **Import/Sync Operations**
```csharp
// Fetch all Zoho schedules and sync to local database
Task<int> ImportSchedulesFromZohoAsync()  // Returns count of synced records

// Sync local schedules back to Zoho (reverse sync)
Task<bool> SyncSchedulesToZohoAsync()
```

---

### 3. **IZohoClinicScheduleService.cs**
**Location:** `SalamTech.BLL/Interfaces/IZohoClinicScheduleService.cs`

Interface defining all service operations for dependency injection.

---

## 🔗 Data Mapping Logic

### Complete Sync Workflow: `UpsertDoctorWorkingDayFromScheduleAsync`

```
Zoho Schedule Record
        ↓
┌───────────────────────────────────────────┐
│ Step 1: Link Clinic                        │
│ Clinic ZohoId → HealthEntity.Id            │
└───────────────────────────────────────────┘
        ↓
┌───────────────────────────────────────────┐
│ Step 2: Link Doctor                        │
│ Doctor ZohoId → Get National_ID2           │
│              → Match to Doctor.NationalID  │
└───────────────────────────────────────────┘
        ↓
┌───────────────────────────────────────────┐
│ Step 3: Map Day                            │
│ Day Name → Local Day table → DayId         │
└───────────────────────────────────────────┘
        ↓
┌───────────────────────────────────────────┐
│ Step 4: Get/Create DoctorWorkingDay        │
│ Link: HealthEntityDoctor + DayId           │
└───────────────────────────────────────────┘
        ↓
┌───────────────────────────────────────────┐
│ Step 5: Create DoctorWorkingDayTime        │
│ - TimeFrom: Extract from DateFrom (HH:mm)  │
│ - TimeTo: Extract from DateTo (HH:mm)      │
│ - Fees: From Fees field                    │
│ - FollowUpFees: From Follow_Up_Fees        │
│ - MaxNoOfPatients: From Max_No_Of_Patients │
└───────────────────────────────────────────┘
        ↓
Local Database (DoctorWorkingDayTime created)
```

---

## 📋 Usage Examples

### Example 1: Import All Schedules from Zoho
```csharp
var service = serviceProvider.GetRequiredService<IZohoClinicScheduleService>();

// Import and sync all schedules
int syncedCount = await service.ImportSchedulesFromZohoAsync();
Console.WriteLine($"Successfully synced {syncedCount} schedules");
```

### Example 2: Get Doctor's Schedule Details
```csharp
// Get a single schedule by ID
var schedule = await service.GetScheduleByIdAsync("scheduleZohoId");

if (schedule != null)
{
    Console.WriteLine($"Clinic: {schedule.GetClinicName()}");
    Console.WriteLine($"Doctor: {schedule.GetDoctorName()}");
    Console.WriteLine($"Day: {schedule.Day}");
    Console.WriteLine($"Time: {schedule.GetTimeFrom()} - {schedule.GetTimeTo()}");
    Console.WriteLine($"Fees: {schedule.Fees}");
}
```

### Example 3: Download Schedule Image
```csharp
// Download schedule image with fallback pipeline
string imagePath = await service.TryDownloadScheduleImageAsync(
    scheduleId: "scheduleZohoId",
    imageField: schedule.RecordImage
);

if (!string.IsNullOrEmpty(imagePath))
{
    Console.WriteLine($"Image saved to: {imagePath}");
}
```

### Example 4: Manual Sync of Single Schedule
```csharp
// Fetch specific schedule and sync
var schedule = await service.GetScheduleByIdAsync("scheduleZohoId");
var localId = await service.UpsertDoctorWorkingDayFromScheduleAsync(schedule);

if (localId.HasValue)
{
    Console.WriteLine($"Schedule synced. Local DoctorWorkingDayTime ID: {localId}");
}
```

### Example 5: Bulk Operations
```csharp
// Get all schedules
var allSchedules = await service.GetAllSchedulesAsync();

// Update multiple schedules at once
bool success = await service.UpsertSchedulesBulkAsync(allSchedules);

// Delete multiple schedules
var idsToDelete = new[] { "id1", "id2", "id3" };
bool deleteSuccess = await service.DeleteSchedulesBulkAsync(idsToDelete);
```

---

## ⚙️ Configuration Required

### In `appsettings.json`
```json
{
  "ZohoSettings": {
    "ApiBaseUrl": "https://www.zohoapis.com/crm/v2",
    "AuthUrl": "https://accounts.zoho.com/oauth/v2/token",
    "ClientId": "YOUR_CLIENT_ID",
    "ClientSecret": "YOUR_CLIENT_SECRET",
    "RefreshToken": "YOUR_REFRESH_TOKEN",
    "OrgId": "YOUR_ORG_ID"
  },
  "ImageStoragePath": "wwwroot"  // Base directory for image storage
}
```

### Dependency Injection Setup (in `Startup.cs` or `Program.cs`)
```csharp
services.Configure<ZohoSettings>(configuration.GetSection("ZohoSettings"));
services.AddScoped<IZohoClinicScheduleService, ZohoClinicScheduleService>();
```

### Required Repositories
The service requires the following repositories to be injected:
- `IRepository<HealthEntity>` - Clinic/HealthEntity lookup
- `IRepository<HealthEntityDoctor>` - Doctor-Clinic relationship
- `IRepository<Doctor>` - Local doctor records
- `IRepository<Day>` - Day of week mapping
- `IRepository<DoctorWorkingDay>` - Working day records
- `IRepository<DoctorWorkingDayTime>` - Working day time slots

---

## 🔑 Critical Field Mappings

### Clinic Linking
```
Zoho: Lookup_1.id
  ↓
Search in HealthEntity where ZohoId == Lookup_1.id
  ↓
Local HealthEntity.Id
```

### Doctor Linking (Two-Step Process)
```
Zoho: Doctor.id (from Products module)
  ↓
Call GET /crm/v2/Contacts/{Doctor.id}
  ↓
Extract National_ID2 from response
  ↓
Search in Doctor where NationalID == National_ID2
  ↓
Local Doctor.Id
```

### Day Mapping
```
Zoho: Pick_List_1 (e.g., "Saturday")
  ↓
Search in Day table where Name == "Saturday" OR NameAr == "السبت"
  ↓
Local Day.Id
```

### Time Extraction
```
Zoho: DateFrom = "2024-01-15T09:30:00"
  ↓
Extract: "09:30"
  ↓
Local TimeSpan.Parse("09:30") → TimeFrom

Zoho: DateTo = "2024-01-15T17:00:00"
  ↓
Extract: "17:00"
  ↓
Local TimeSpan.Parse("17:00") → TimeTo
```

---

## 📊 API Endpoints Reference

### Zoho Endpoints Used

| Operation | Endpoint | Method |
|-----------|----------|--------|
| Get all schedules | `/CustomModule2?per_page=200` | GET |
| Get single schedule | `/CustomModule2/{id}` | GET |
| Get schedule photo | `/CustomModule2/{id}/photo` | GET |
| Create schedule | `/CustomModule2` | POST |
| Update schedule | `/CustomModule2/{id}` | PUT |
| Bulk upsert | `/CustomModule2/upsert` | POST |
| Delete schedule | `/CustomModule2/{id}` | DELETE |
| Get doctor (Contacts) | `/Contacts/{id}` | GET |
| Download attachment | `/attachments?actions=download_fields_attachment&id={id}` | GET |
| Download file | `/files?id={id}` | GET |

---

## ✅ Testing Checklist

- [ ] ZohoClinicScheduleDto deserializes correctly from API responses
- [ ] GetAllSchedulesAsync pagination works (handles page_token)
- [ ] GetScheduleByIdAsync returns correct schedule details
- [ ] TryDownloadScheduleImageAsync downloads images correctly
- [ ] LinkClinicByZohoIdAsync finds clinic by ZohoId
- [ ] LinkDoctorByNationalIdAsync retrieves National_ID2 from Contacts
- [ ] MapDayNameToDayIdAsync correctly maps day names
- [ ] UpsertDoctorWorkingDayFromScheduleAsync creates records with correct relationships
- [ ] ImportSchedulesFromZohoAsync syncs multiple schedules
- [ ] Time extraction (HH:mm format) works correctly
- [ ] Fees and MaxNumberOfPatients are correctly stored

---

## 🐛 Logging & Debugging

All operations include detailed logging at appropriate levels:
- **Information**: Successful operations, counts, IDs
- **Warning**: Missing data, failed lookups, incomplete operations
- **Error**: Exceptions, API failures, sync errors

Check application logs for messages like:
```
Fetching clinic schedules from Zoho - PageToken: ...
Retrieved X clinic schedules
Linked clinic 123 with ZohoId abc123
Successfully upserted schedule to local database
```

---

## 🔄 Next Steps

1. **Register Service in DI Container**
   - Add to `Startup.cs` or `Program.cs`

2. **Create Scheduled Job** (Optional)
   - Use Hangfire/Quartz.NET to run `ImportSchedulesFromZohoAsync` periodically

3. **Add Web API Endpoints** (Optional)
   - Create controller to trigger imports manually
   - Expose `UpsertScheduleAsync`, `DeleteScheduleAsync` if needed

4. **Webhook Integration** (Optional)
   - Configure Zoho webhooks to notify app of schedule changes
   - Create webhook handler to call relevant service methods

5. **Error Handling & Retry Logic** (Optional)
   - Implement exponential backoff for API failures
   - Store failed syncs in separate table for manual review

---

## 📝 Notes

- **Authentication**: Token is automatically refreshed with 5-minute buffer before expiry
- **Pagination**: Service handles automatic pagination (200 records per page)
- **Image Processing**: Uses SixLabors.ImageSharp for resizing to max 700×700
- **Doctor Data Split**: Doctor info is split between Products (name/ID) and Contacts (National_ID) modules - service handles this automatically
- **Time Format**: DateTime fields are stored as full datetime in Zoho but extracted as HH:mm time strings for local storage
- **Error Resilience**: Service logs all operations and returns null/false on failures without throwing (except critical config issues)

