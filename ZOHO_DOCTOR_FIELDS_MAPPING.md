# Zoho Doctor Fields Mapping - Complete Documentation

## Overview
This document describes all fields synced between SalamTech Doctor entity and Zoho CRM Contacts module.

---

## 1. IDENTIFICATION FIELDS

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Doctor_Code` | `Code` | Unique doctor code/ID |
| `Doctor_Name` | `FullName` | Full name of doctor |
| `id` | `Code` | Primary identifier in Zoho |

---

## 2. NAME FIELDS (ENGLISH)

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `First_Name` | `FullName` (split) | First name in English |
| `Middel_Name` | `FullName` (split) | Middle name in English |
| `Last_Name` | `FullName` (split) | Last name in English |
| `Full_Name` | `FullName` | Complete full name in English |
| `NickName_English` | `NickName` | Nickname in English |
| `Nick_Name` | `NickName` | Alternative nickname field |

---

## 3. NAME FIELDS (ARABIC)

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `First_Name_Arabic` | `FullNameAr` (split) | First name in Arabic |
| `Middel_Name_Arabic` | `FullNameAr` (split) | Middle name in Arabic |
| `Last_Name_Arabic` | `FullNameAr` (split) | Last name in Arabic |
| `Full_Name_Ar` | `FullNameAr` | Complete full name in Arabic |
| `NickName_Arabic` | `NickNameAr` | Nickname in Arabic |
| `Nick_Name_Ar` | `NickNameAr` | Alternative nickname field |

---

## 4. CONTACT INFORMATION

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `PhoneNumber` | `User.Phone` | Primary phone number |
| `Mobile` | `User.Phone` | Mobile number (same as phone) |
| `Email_1` | `User.Email` | Email address |

---

## 5. PERSONAL INFORMATION

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Salutation` | `GenderId` | Mr./Ms./Dr. based on gender |
| `Gender` | `Gender.Name` | Gender name |
| `Birthday` | `Birthday` | Date of birth (YYYY-MM-DD) |
| `Nationality` | `Nationality.Name` | Nationality country name |

---

## 6. PROFESSIONAL INFORMATION

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Description` | `DoctorInfo` | Doctor information/bio |
| `Doctor_Info` | `DoctorInfo` | Doctor info (English) |
| `Doctor_Info_Ar` | `DoctorInfoAr` | Doctor info (Arabic) |
| `Seniority_Level` | `SeniorityLevel.Name` | Professional seniority level |
| `SpecialityName` | `Specialist.Name` | Primary specialization |
| `Specialization` | `Specialist.Name` | Alternative specialization field |

---

## 7. SUBSPECIALTIES & CERTIFICATIONS

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Subspecialties` | `DoctorSubSpecialists` | Array of subspecialty names |
| `Sub_Specialists` | `DoctorSubSpecialists` | Comma-separated subspecialties |
| `Certificates` | `DoctorCertificates` | Comma-separated certificate names |

---

## 8. OFFICIAL DOCUMENTS (IDs & Numbers)

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `National_Id` | `NationalId` | National ID number |
| `National_ID2` | `NationalId` | Alternative national ID field |
| `Syndicate_Id` | `SyndicateId` | Medical syndicate ID |
| `Syndicate_ID` | `SyndicateId` | Alternative syndicate ID field |
| `License_Number` | `LicenseNumber` | Medical license number |

---

## 9. DOCUMENT IMAGES

### 9.1 National ID Photos
| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `National_Id_Photo1` | `DoctorDocuments` (Type=1, Order=1) | First national ID image |
| `National_Id_Photo2` | `DoctorDocuments` (Type=1, Order=2) | Second national ID image |

### 9.2 Syndicate ID Photo
| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Syndicate_Id_Photo` | `DoctorDocuments` (Type=Syndicate) | Syndicate ID card image |

### 9.3 Medical/Clinic License Photos
| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Medical_License_or_Clinic_License_Photo1` | `DoctorDocuments` (Type=3, Order=1) | License image 1 |
| `Medical_License_or_Clinic_License_Photo2` | `DoctorDocuments` (Type=3, Order=2) | License image 2 |
| `Medical_License_or_Clinic_License_Photo3` | `DoctorDocuments` (Type=3, Order=3) | License image 3 |
| `Medical_License_or_Clinic_License_Photo4` | `DoctorDocuments` (Type=3, Order=4) | License image 4 |

### 9.4 Form & Approval Documents
| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Form` | `DoctorDocuments` (Type=5) | Application form document |
| `Approvel` | `DoctorDocuments` (Type=6) | Approval document |

---

## 10. PROFILE IMAGE

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Record_Image` | `Image` | Doctor profile picture URL |

---

## 11. SOCIAL MEDIA & WEB

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Website` | `Website` | Personal/professional website |
| `Facebook_Account` | `FacebookAccount` | Facebook profile link |

---

## 12. STATUS & WORKFLOW

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Doctor_Stage` | `StatusId` | Approve/Reject/Inactive/In review/New |
| `Profile_Status` | `ProfileStatus` | Profile completion status |
| `Last_Activity_Time` | Calculated | Last activity timestamp |

---

## 13. DATES & TIMESTAMPS

| Zoho Field | Doctor Entity | Description |
|------------|---------------|-------------|
| `Created_Date` | `CreatedDate` | Record creation date |
| `Updated_Date` | `UpdatedDate` | Last update date |

---

## 14. ZOHO SYSTEM FIELDS

| Zoho Field | Description |
|------------|-------------|
| `Owner` | Zoho CRM record owner |
| `Created_By` | User who created record |
| `Modified_By` | User who last modified |
| `Created_Time` | System creation time |
| `Modified_Time` | System modification time |

---

## Doctor Stage Mapping

| Doctor StatusId | Zoho Doctor_Stage |
|----------------|-------------------|
| 1 (Approve) | "Approve" |
| 2 (Reject) | "Reject" |
| 3 (Inactive) | "Inactive" |
| 4 (InReview) | "In review" |
| Other | "New" |

---

## Salutation Mapping

| GenderId | Zoho Salutation |
|----------|----------------|
| 1 (Male) | "Mr." |
| 2 (Female) | "Ms." |
| Other | "Dr." |

---

## Document Type ID Mapping

| LegalDocumentTypeId | Document Type | Zoho Fields |
|---------------------|---------------|-------------|
| 1 | National ID | `National_Id_Photo1`, `National_Id_Photo2` |
| 2 or "Syndicate" | Syndicate ID | `Syndicate_Id_Photo` |
| 3 | Medical License | `Medical_License_or_Clinic_License_Photo1-4` |
| 5 | Form | `Form` |
| 6 | Approval | `Approvel` |

---

## Filter Criteria for Sync

Doctors are synced to Zoho CRM when they meet the following criteria:

1. **StatusId = 1** (Approved doctors only)
2. **HealthEntityTypeId = 1** (Doctors associated with specific health entity type)
   - Through `HealthEntityDoctors` → `HealthEntity` → `HealthEntityTypeId == 1`

---

## Image Upload Format

For Image Upload fields in Zoho (Medical License photos), the format is:
```json
[
  {
    "download_url": "https://...",
    "file_name": "License1.jpg"
  }
]
```

For regular image/file fields (National ID, Syndicate, Form, Approval), send the URL directly as string.

---

## Notes

1. **Batch Processing**: Doctors are synced in batches of 100 to Zoho CRM
2. **Upsert Operation**: Uses Zoho's upsert API to create or update records based on `Doctor_Code`
3. **Includes**: The query includes all related entities (User, Specialist, SeniorityLevel, Gender, Nationality, Documents, SubSpecialists, Certificates)
4. **Image Handling**: Document images are loaded from `DoctorDocuments` table and mapped to appropriate Zoho image fields
5. **Array Fields**: Subspecialties are sent as array; other collections as comma-separated strings

---

## API Endpoint

**Zoho CRM Endpoint**: `/Contacts/upsert`  
**Module**: Contacts (mapped to Doctors)

---

## Logging

The sync process logs:
- Start of sync operation
- Number of doctors found
- Batch processing progress
- Success/failure for each batch
- Individual doctor upsert success/failure
- Error details for failures
