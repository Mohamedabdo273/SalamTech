# Doctor Complete Profile API Documentation

## Overview
This API endpoint returns comprehensive doctor profile information including personal details, documents, health entities, working schedules, and all related data for approved doctors with clinic type = 1.

## Endpoint
`GET /api/Doctor/GetDoctorsCompleteProfile`

## Parameters
- **lang** (string, required): Language code ("en" or "ar")

## Response Structure

### Main Response Object: `DoctorCompleteProfileDto`

```json
{
  "doctorId": 123,
  "firstName": "Mohamed",
  "middleName": "Abdo",
  "lastName": "Saleh",
  "firstNameAr": "محمد",
  "middleNameAr": "عبده",
  "lastNameAr": "صالح",
  "specialistNameEn": "Cardiology",
  "specialistNameAr": "أمراض القلب",
  "seniorityLevelNameEn": "Consultant",
  "seniorityLevelNameAr": "استشاري",
  "subSpecialistNameEn": ["Interventional Cardiology", "Echocardiography"],
  "subSpecialistNameAr": ["قسطرة القلب", "الموجات فوق الصوتية للقلب"],
  "birthdayDay": 15,
  "birthdayMonth": 3,
  "birthdayYear": 1985,
  "phone": "+201234567890",
  "email": "doctor@example.com",
  "genderNameEn": "Male",
  "genderNameAr": "ذكر",
  "doctorInfo": "Experienced cardiologist with 15 years of practice",
  "doctorInfoAr": "طبيب قلب متمرس بخبرة 15 سنة",
  "nationalityId": 1,
  "nationalId": "12345678901234",
  "syndicateId": "SYN123456",
  "licenseNumber": "LIC789012",
  "facebookAccount": "https://facebook.com/doctor",
  "website": "https://doctorwebsite.com",
  "nickName": "Dr. Mo",
  "nickNameAr": "د. محمد",
  "hasImage": 1,
  "documents": [...],
  "healthEntities": [...]
}
```

## Detailed Field Descriptions

### Doctor Personal Information

| Field | Type | Description |
|-------|------|-------------|
| `doctorId` | int | Unique identifier for the doctor |
| `firstName` | string | First name in English (extracted from FullName by splitting on *) |
| `middleName` | string | Middle name in English |
| `lastName` | string | Last name in English |
| `firstNameAr` | string | First name in Arabic (extracted from FullNameAr by splitting on *) |
| `middleNameAr` | string | Middle name in Arabic |
| `lastNameAr` | string | Last name in Arabic |
| `specialistNameEn` | string | Medical specialty name in English |
| `specialistNameAr` | string | Medical specialty name in Arabic |
| `seniorityLevelNameEn` | string | Seniority level in English (e.g., "Consultant", "Specialist") |
| `seniorityLevelNameAr` | string | Seniority level in Arabic |
| `subSpecialistNameEn` | string[] | Array of subspecialty names in English |
| `subSpecialistNameAr` | string[] | Array of subspecialty names in Arabic |
| `birthdayDay` | int? | Day of birth (1-31) |
| `birthdayMonth` | int? | Month of birth (1-12) |
| `birthdayYear` | int? | Year of birth |
| `phone` | string | Doctor's phone number |
| `email` | string | Doctor's email address |
| `genderNameEn` | string | Gender in English ("Male", "Female", "Other") |
| `genderNameAr` | string | Gender in Arabic ("ذكر", "أنثى", "أخرى") |
| `doctorInfo` | string | Doctor's biography/info in English |
| `doctorInfoAr` | string | Doctor's biography/info in Arabic |
| `nationalityId` | int? | Nationality ID reference |
| `nationalId` | string | National ID number |
| `syndicateId` | string | Medical syndicate ID |
| `licenseNumber` | string | Medical license number |
| `facebookAccount` | string | Facebook profile URL |
| `website` | string | Personal/professional website URL |
| `nickName` | string | Nickname in English |
| `nickNameAr` | string | Nickname in Arabic |
| `hasImage` | int | 1 if doctor has profile image, 0 if not |

### Documents Array: `DoctorDocumentInfoDto[]`

Each document contains:

```json
{
  "documentId": 456,
  "legalDocumentTypeNameEn": "National ID",
  "legalDocumentTypeNameAr": "البطاقة الشخصية",
  "hasImage": 1,
  "documentUrl": "https://storage.example.com/documents/nationalid.pdf"
}
```

| Field | Type | Description |
|-------|------|-------------|
| `documentId` | int | Unique document identifier |
| `legalDocumentTypeNameEn` | string | Document type name in English |
| `legalDocumentTypeNameAr` | string | Document type name in Arabic |
| `hasImage` | int | 1 if document file exists, 0 if not |
| `documentUrl` | string | URL to the document file |

### Health Entities Array: `DoctorHealthEntityInfoDto[]`

Each health entity (clinic) contains:

```json
{
  "healthEntityId": 789,
  "nameEn": "Heart Care Clinic",
  "nameAr": "عيادة رعاية القلب",
  "email": "clinic@example.com",
  "countryNameEn": "Egypt",
  "countryNameAr": "مصر",
  "cityNameEn": "Cairo",
  "cityNameAr": "القاهرة",
  "areaNameEn": "Nasr City",
  "areaNameAr": "مدينة نصر",
  "address": "123 Main Street",
  "latitude": "30.0444",
  "longitude": "31.2357",
  "blockNo": "12",
  "floorNo": "3",
  "apartmentNo": "5",
  "street": "Main Street",
  "subAreaNameEn": "Zone A",
  "subAreaNameAr": "المنطقة أ",
  "polyInfoId": 100,
  "phones": ["+201234567890", "+201098765432"],
  "features": [...],
  "services": [...],
  "workingSchedules": [...]
}
```

#### Health Entity Fields

| Field | Type | Description |
|-------|------|-------------|
| `healthEntityId` | int | Unique clinic/health entity identifier |
| `nameEn` | string | Clinic name in English |
| `nameAr` | string | Clinic name in Arabic |
| `email` | string | Clinic email address |
| `countryNameEn` | string | Country name in English |
| `countryNameAr` | string | Country name in Arabic |
| `cityNameEn` | string | City name in English |
| `cityNameAr` | string | City name in Arabic |
| `areaNameEn` | string | Area name in English |
| `areaNameAr` | string | Area name in Arabic |
| `address` | string | Full address |
| `latitude` | string | Geographic latitude |
| `longitude` | string | Geographic longitude |
| `blockNo` | string | Building/block number |
| `floorNo` | string | Floor number |
| `apartmentNo` | string | Apartment/unit number |
| `street` | string | Street name |
| `subAreaNameEn` | string | Sub-area name in English |
| `subAreaNameAr` | string | Sub-area name in Arabic |
| `polyInfoId` | int? | Polyclinic info ID reference |
| `phones` | string[] | Array of phone numbers |

#### Features Array: `HealthEntityFeatureInfoDto[]`

```json
{
  "featureId": 1,
  "featureNameEn": "WiFi",
  "featureNameAr": "واي فاي"
}
```

| Field | Type | Description |
|-------|------|-------------|
| `featureId` | int | Feature identifier |
| `featureNameEn` | string | Feature name in English |
| `featureNameAr` | string | Feature name in Arabic |

#### Services Array: `HealthEntityServiceInfoDto[]`

```json
{
  "serviceId": 2,
  "serviceNameEn": "Consultation",
  "serviceNameAr": "استشارة"
}
```

| Field | Type | Description |
|-------|------|-------------|
| `serviceId` | int | Service identifier |
| `serviceNameEn` | string | Service name in English |
| `serviceNameAr` | string | Service name in Arabic |

#### Working Schedules Array: `DoctorWorkingScheduleInfoDto[]`

```json
{
  "workingDayId": 301,
  "dayNameEn": "Sunday",
  "dayNameAr": "الأحد",
  "times": [
    {
      "workingTimeId": 401,
      "timeFrom": "09:00",
      "timeTo": "13:00",
      "fees": 250.00
    },
    {
      "workingTimeId": 402,
      "timeFrom": "16:00",
      "timeTo": "20:00",
      "fees": 250.00
    }
  ]
}
```

##### Working Schedule Fields

| Field | Type | Description |
|-------|------|-------------|
| `workingDayId` | int | Working day identifier |
| `dayNameEn` | string | Day name in English |
| `dayNameAr` | string | Day name in Arabic |

##### Working Times Array

| Field | Type | Description |
|-------|------|-------------|
| `workingTimeId` | int | Working time slot identifier |
| `timeFrom` | string | Start time (HH:mm format) |
| `timeTo` | string | End time (HH:mm format) |
| `fees` | decimal? | Consultation fees for this time slot |

## Filtering Criteria

The API returns only doctors that meet the following criteria:
- **Doctor Status** = 1 (Approved)
- **Health Entity Type** = 1 (Clinic type)

## Implementation Details

### Name Splitting Logic
- The doctor's `FullName` and `FullNameAr` fields store names with `*` as separator
- Example: "Mohamed*Abdo*Saleh" → FirstName: "Mohamed", MiddleName: "Abdo", LastName: "Saleh"
- The API replaces `*` with spaces and splits to extract individual name parts

### Birthday Extraction
- If the doctor has a birthday, it's split into:
  - Day (1-31)
  - Month (1-12)
  - Year (full year)

### Gender Mapping
- Gender ID 1 → "Male" (EN) / "ذكر" (AR)
- Gender ID 2 → "Female" (EN) / "أنثى" (AR)
- Other values → "Other" (EN) / "أخرى" (AR)

### Image Indicators
- `hasImage` field is set to 1 if the image/document URL is not null or empty
- Set to 0 if the image/document is missing

## Database Relations

The method uses the following Entity Framework includes:
- Doctor → User
- Doctor → Specialist
- Doctor → SeniorityLevel
- Doctor → DoctorSubSpecialists → SubSpecialist
- Doctor → DoctorDocuments → LegalDocumentType
- Doctor → HealthEntityDoctors → HealthEntity
- HealthEntity → Area → City → Country
- HealthEntity → HealthEntityPhones
- HealthEntity → HealthEntityFeatures → Features
- HealthEntity → HealthEntityServices → ClinicService
- HealthEntityDoctor → DoctorWorkingDays → Day
- DoctorWorkingDay → DoctorWorkingDayTimes

## Example API Call

**Request:**
```http
GET /api/Doctor/GetDoctorsCompleteProfile?lang=en
```

**Response:**
```json
{
  "success": true,
  "messageCode": 200,
  "message": null,
  "data": [
    {
      "doctorId": 123,
      "firstName": "Mohamed",
      "middleName": "Abdo",
      "lastName": "Saleh",
      ...
    },
    {
      "doctorId": 124,
      ...
    }
  ]
}
```

## Error Handling

In case of errors:
```json
{
  "success": false,
  "messageCode": 500,
  "message": "Internal Server Error",
  "data": null
}
```

## Performance Considerations

- The method uses `.Include()` and `.ThenInclude()` for eager loading to minimize database queries
- Consider implementing pagination if the result set becomes large
- Add caching for frequently accessed data
- Use `.AsNoTracking()` if read-only access is sufficient

## Notes

- All string fields return empty strings ("") instead of null for missing data
- Numeric nullable fields return null if not set
- Arrays return empty arrays ([]) if no items exist
- The language parameter affects only the field selection in related entities
