# Zoho Clinic Schedule Field Mapping Reference

## 🗂️ Complete Field Mapping Table

### Zoho CustomModule2 (Clinic) Fields → Local Database

| # | Zoho Field Name | Zoho API Name | DTO Property | Type | Local Destination | Transformation |
|---|---|---|---|---|---|---|
| 1 | Record ID | `id` | `Id` | string | N/A (Reference) | Direct |
| 2 | Clinic | `Lookup_1` | `Clinic` | ZohoLookupDto | HealthEntity.Id | LinkClinicByZohoIdAsync() |
| 3 | Doctor | `Doctor` | `Doctor` | ZohoLookupDto | Doctor.Id | LinkDoctorByNationalIdAsync() |
| 4 | Doctor National ID | `Doctor.National_ID2` | `DoctorNationalId` | string | Doctor.NationalID | GetDoctorNationalIdFromZohoAsync() |
| 5 | Schedule Start | `DateFrom` | `DateFrom` | DateTime? | DoctorWorkingDayTime.TimeFrom | Extract HH:mm |
| 6 | Schedule End | `DateTo` | `DateTo` | DateTime? | DoctorWorkingDayTime.TimeTo | Extract HH:mm |
| 7 | Day of Week | `Pick_List_1` | `Day` | string | Day.Id | MapDayNameToDayIdAsync() |
| 8 | Schedule Image | `Record_Image` | `RecordImage` | object | Image File Path | TryDownloadScheduleImageAsync() |
| 9 | Schedule Name | `Name` | `Name` | string | DoctorWorkingDay.Description | Direct |
| 10 | Consultation Fee | `Fees` | `Fees` | decimal? | DoctorWorkingDayTime.Fees | Direct |
| 11 | Follow-up Fee | `Follow_Up_Fees` | `FollowUpFees` | decimal? | DoctorWorkingDayTime.FollowUp_Fees | Direct |
| 12 | Max Patients | `Max_No_Of_Patients` | `MaxNumberOfPatients` | int? | DoctorWorkingDayTime.MaxNoOfPatients | Direct |
| 13 | Primary Email | `Email` | `Email` | string | N/A (Reference) | Direct |
| 14 | Email Opt-Out | `Email_Opt_Out` | `EmailOptOut` | bool? | N/A (Reference) | Direct |
| 15 | Secondary Email | `Secondary_Email` | `SecondaryEmail` | string | N/A (Reference) | Direct |
| 16 | Owner | `Owner` | `Owner` | Owner | N/A (Audit) | Direct |
| 17 | Created By | `Created_By` | `CreatedBy` | string | N/A (Audit) | Direct |
| 18 | Modified By | `Modified_By` | `ModifiedBy` | string | N/A (Audit) | Direct |
| 19 | Tags | `Tag` | `Tag` | string | N/A (Reference) | Direct |
| 20 | Multi-Module Link | `Connected_To__s` | `ConnectedTo` | object | N/A (Optional) | Direct |
| 21 | Connection Field | `Connected_To` | `ConnectedToAlt` | string | N/A (Optional) | Direct |

---

## 🔄 Field Transformation Logic

### Group 1: Direct Mapping (No Transformation)
```
Fees              → DoctorWorkingDayTime.Fees              (decimal → decimal)
FollowUpFees      → DoctorWorkingDayTime.FollowUp_Fees     (decimal → decimal)
MaxNumberOfPatients → DoctorWorkingDayTime.MaxNoOfPatients (int → int)
Name              → DoctorWorkingDay.Description           (string → string)
Email             → Stored for reference                    (string → string)
SecondaryEmail    → Stored for reference                    (string → string)
Tag               → Stored for reference                    (string → string)
```

### Group 2: Lookup Linking
```
Clinic (Lookup_1.id)
  ↓
LinkClinicByZohoIdAsync(zohoId)
  ↓
Search: HealthEntity WHERE ZohoId == zohoId
  ↓
Result: HealthEntity.Id

Doctor (Doctor.id)
  ↓
LinkDoctorByNationalIdAsync(doctorZohoId)
  ↓
GetDoctorNationalIdFromZohoAsync(doctorZohoId)
  ├─ API Call: GET /Contacts/{doctorZohoId}
  ├─ Extract: National_ID2
  └─ Return: national_id_2
  ↓
Search: Doctor WHERE NationalID == national_id_2
  ↓
Result: Doctor.Id
```

### Group 3: DateTime to TimeSpan Conversion
```
DateFrom (DateTime: 2024-01-15T09:30:00)
  ↓ Extract HH:mm
  ↓ "09:30"
  ↓ TimeSpan.Parse("09:30")
  ↓
TimeFrom: 09:30:00 (TimeSpan)

DateTo (DateTime: 2024-01-15T17:00:00)
  ↓ Extract HH:mm
  ↓ "17:00"
  ↓ TimeSpan.Parse("17:00")
  ↓
TimeTo: 17:00:00 (TimeSpan)
```

### Group 4: Day Name to DayId Mapping
```
Day (Pick_List_1: "Saturday")
  ↓
MapDayNameToDayIdAsync("Saturday")
  ↓
Search: Day WHERE Name == "Saturday" OR NameAr == "السبت"
  ↓
Result: Day.Id (1, 2, 3, ... 7)

Possible Values:
├─ "Saturday"    / "السبت"     → DayId: 1
├─ "Sunday"      / "الأحد"     → DayId: 2
├─ "Monday"      / "الاثنين"   → DayId: 3
├─ "Tuesday"     / "الثلاثاء"  → DayId: 4
├─ "Wednesday"   / "الأربعاء"  → DayId: 5
├─ "Thursday"    / "الخميس"    → DayId: 6
└─ "Friday"      / "الجمعة"    → DayId: 7
```

### Group 5: Image Download with Fallback
```
RecordImage (object)
  ↓
TryDownloadScheduleImageAsync(scheduleId, recordImage)
  ↓
ExtractZohoImageIds(recordImage)
  ├─ Try: fields_attachment_id
  ├─ Try: file_id
  ├─ Try: download_url
  ├─ Try: raw URL string
  └─ Each: Load → Resize → Save
  ↓
Resize to 700×700 max (ImageSharp)
Conversion: Any format → JPEG
  ↓
Save to: /Images/ClinicSchedule/{guid}.jpg
  ↓
Return: "/Images/ClinicSchedule/{guid}.jpg" or null
```

---

## 📊 Data Type Conversions

| Zoho Type | C# Type | Local Type | Example |
|-----------|---------|-----------|---------|
| Single Line | string | string | "Dr. Ahmed Schedule" |
| Number | decimal | decimal | 100.50 |
| Number | int | int | 20 |
| Pick List | string | string | "Saturday" |
| DateTime | DateTime? | TimeSpan | Extract HH:mm |
| Lookup | ZohoLookupDto | int | Map to entity ID |
| Attachment | object | string | File path |
| Boolean | bool? | bool? | true/false |
| Email | string | string | "doctor@clinic.com" |

---

## 🔗 Entity Relationships Created

### DoctorWorkingDay
```
DoctorWorkingDay
├─ HealthEntityDoctorId  ← From: Clinic + Doctor linking
├─ DayId                 ← From: Pick_List_1 mapping
├─ Inactive: false       ← Default: not inactive
└─ WorkingDate           ← Optional: from schedule context
```

### DoctorWorkingDayTime
```
DoctorWorkingDayTime
├─ DoctorWorkingDayId    ← FK to DoctorWorkingDay
├─ TimeFrom              ← From: DateFrom.HH:mm
├─ TimeTo                ← From: DateTo.HH:mm
├─ Fees                  ← From: Fees field
├─ FollowUp_Fees         ← From: Follow_Up_Fees field
├─ MaxNoOfPatients       ← From: Max_No_Of_Patients field
├─ Inactive: false       ← Default: not inactive
└─ ImagePath             ← From: downloaded image
```

---

## 🔐 Field Validation Rules

### Required Fields
```
✓ Lookup_1 (Clinic)         - Must exist in HealthEntity
✓ Doctor                    - Must exist in Contacts module
✓ Pick_List_1 (Day)        - Must exist in Day table
✓ DateFrom                  - Must be valid DateTime
✓ DateTo                    - Must be valid DateTime
```

### Optional Fields
```
◇ Record_Image              - If missing, no error (just no image)
◇ Fees                      - Defaults to NULL if missing
◇ Follow_Up_Fees            - Defaults to NULL if missing
◇ Max_No_Of_Patients        - Defaults to NULL if missing
◇ Email, Secondary_Email    - Stored as reference only
```

### Validation Logic
```
IF Clinic lookup not found
  ↓ Log warning
  ↓ Skip this schedule
  ↓ Return null

IF Doctor not found (via National_ID2)
  ↓ Log warning
  ↓ Skip this schedule
  ↓ Return null

IF Day not found in mapping
  ↓ Log warning
  ↓ Skip this schedule
  ↓ Return null

IF DateFrom/DateTo invalid
  ↓ Log warning
  ↓ Use defaults "09:00" - "17:00"
  ↓ Continue processing

IF Record_Image download fails (all 5 stages)
  ↓ Log warning
  ↓ Continue processing (schedule without image)
  ↓ Return null for image path
```

---

## 📝 Sample Data Transformation

### Input: Zoho Schedule Record
```json
{
  "id": "112233445566778899",
  "Lookup_1": { "id": "99887766554433221", "name": "Clinic Alpha" },
  "Doctor": { "id": "555666777888999", "name": "Dr. Ahmed" },
  "Doctor.National_ID2": "29912345678901",
  "DateFrom": "2024-01-15T09:30:00",
  "DateTo": "2024-01-15T17:00:00",
  "Pick_List_1": "Saturday",
  "Record_Image": [{ "fields_attachment_id": "img123", "download_url": "https://..." }],
  "Name": "Weekend Schedule",
  "Fees": 100.50,
  "Follow_Up_Fees": 50.25,
  "Max_No_Of_Patients": 20,
  "Email": "clinic@email.com"
}
```

### Processing Steps
```
Step 1: Link Clinic
  Input: Lookup_1.id = "99887766554433221"
  Search: HealthEntity WHERE ZohoId = "99887766554433221"
  Output: ClinicId = 42

Step 2: Link Doctor
  Input: Doctor.id = "555666777888999"
  Call: GET /Contacts/555666777888999
  Extract: National_ID2 = "29912345678901"
  Search: Doctor WHERE NationalID = "29912345678901"
  Output: DoctorId = 5

Step 3: Map Day
  Input: Pick_List_1 = "Saturday"
  Search: Day WHERE Name = "Saturday"
  Output: DayId = 1

Step 4: Create DoctorWorkingDay
  Input: ClinicId=42, DoctorId=5, DayId=1
  Get HealthEntityDoctor WHERE HealthEntityId=42 AND DoctorId=5
  Create/Get DoctorWorkingDay
  Output: WorkingDayId = 10

Step 5: Extract Times
  DateFrom "2024-01-15T09:30:00" → "09:30"
  DateTo "2024-01-15T17:00:00" → "17:00"

Step 6: Download Image
  Record_Image → Try 5 fallback stages
  Success → Save to /Images/ClinicSchedule/{guid}.jpg
  Output: ImagePath = "/Images/ClinicSchedule/a1b2c3d4.jpg"

Step 7: Create DoctorWorkingDayTime
  TimeFrom: TimeSpan.Parse("09:30")
  TimeTo: TimeSpan.Parse("17:00")
  Fees: 100.50
  FollowUp_Fees: 50.25
  MaxNoOfPatients: 20
  ImagePath: "/Images/ClinicSchedule/a1b2c3d4.jpg"
  Inactive: false
```

### Output: Local Database Records
```
DoctorWorkingDay
├─ Id: 10
├─ HealthEntityDoctorId: [HealthEntityDoctor linking 42-5]
├─ DayId: 1 (Saturday)
└─ Inactive: false

DoctorWorkingDayTime
├─ Id: 99
├─ DoctorWorkingDayId: 10
├─ TimeFrom: 09:30:00
├─ TimeTo: 17:00:00
├─ Fees: 100.50
├─ FollowUp_Fees: 50.25
├─ MaxNoOfPatients: 20
└─ ImagePath: "/Images/ClinicSchedule/a1b2c3d4.jpg"
```

---

## 🔍 Field Mapping Verification Checklist

When reviewing Zoho API responses, verify:

- [ ] `id` field present and non-empty
- [ ] `Lookup_1` object has `id` and `name`
- [ ] `Doctor` object has `id` and `name`
- [ ] `DateFrom` is valid ISO DateTime format
- [ ] `DateTo` is valid ISO DateTime format
- [ ] `Pick_List_1` has valid day name
- [ ] `Fees` is numeric or null
- [ ] `Follow_Up_Fees` is numeric or null
- [ ] `Max_No_Of_Patients` is numeric or null
- [ ] `Record_Image` is array/object/string or null

---

## 🛠️ Troubleshooting Field Mapping

| Problem | Cause | Solution |
|---------|-------|----------|
| Clinic not found | ZohoId missing in HealthEntity | Populate ZohoId field for all clinics |
| Doctor not found | NationalID missing in Doctor table | Extract and populate National_ID2 from Zoho |
| Day not found | Day name doesn't match | Verify day name matches Day table entries |
| Time extract fails | Invalid DateTime format | Verify DateFrom/DateTo format in Zoho |
| Image download fails | All 5 stages fail | Check Record_Image field format in Zoho |
| Wrong mapping | Case sensitivity issue | Use case-insensitive string comparison |

