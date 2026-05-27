# CRM Patient Management - Modules Architecture

## 📋 Endpoints Analysis & Purpose

### **Endpoint 1: GetAllPatients**
```
URL: /api/en/PatientCS/GetAllPatients
Method: POST
Purpose: عرض قائمة بجميع المرضى للـ Admin/CS
Returns: List of patients with pagination
Fields: FirstName, MiddleName, LastName, Image, Phone, Birthdate, Gender, City, Area
```

### **Endpoint 2: GetPatientProfileByPateintId**
```
URL: /api/en/Patient/GetPatientProfileByPateintId?PatientId=1
Method: GET
Purpose: الحصول على بيانات مريض واحد كاملة
Returns: Complete patient profile
Fields: Full address, Emergency contact, Medical history flag, Insurance info
```

### **Endpoint 3: CreatePatientAppointmentCS**
```
URL: /api/en/Patient/CreatePatientAppointmentCS
Method: POST
Purpose: الـ CS ينشئ حجز جديد للمريض عند دكتور
Required Fields: 
  - PatientId
  - DoctorId
  - AppointmentDate & Time
  - MedicalExaminationType (Clinic/Online)
  - Clinic/Doctor location
Returns: Booking confirmation with appointment ID and time
```

### **Endpoint 4: GetUpcomingAppointmentesCS**
```
URL: /api/en/PatientAppointment/GetUpcomingAppointmentesCS?PatientID=1
Method: GET
Purpose: عرض الحجوزات القادمة للمريض
Returns: List of future appointments with doctor details
```

### **Endpoint 5: GetCanceledAppointmentesCS**
```
URL: /api/en/PatientAppointment/GetCanceledAppointmentesCS?PatientID=1
Method: GET
Purpose: عرض الحجوزات الملغاة
Returns: Cancelled appointments with cancellation reason & date
```

### **Endpoint 6: GetMedicalHistoryAppointmentesCS**
```
URL: /api/en/PatientAppointment/GetMedicalHistoryAppointmentesCS?PatientID=1
Method: GET
Purpose: عرض السجل الطبي - الحجوزات المكتملة
Returns: Past/completed appointments with medical notes
```

---

## 🏗️ Recommended CRM Module Structure

### **Module 1: Patient Management**
**Purpose**: إدارة بيانات المرضى

**Tables/Entities Needed**:
```
CRM_Patient
├─ PatientId (PK)
├─ FullName (AR + EN)
├─ Email
├─ Phone
├─ DateOfBirth
├─ Gender (1=Male, 2=Female)
├─ NationalId
├─ BloodType
├─ ProfileImage
├─ Country
├─ City
├─ Area
├─ Address
├─ Latitude/Longitude
├─ EmergencyContact
├─ EmergencyPhone
├─ Insurance Company
├─ Insurance Number
├─ Occupation
├─ CreatedDate
├─ UpdatedDate
├─ Status (Active/Inactive)
├─ Notes
└─ Tags (للتصنيف)

CRM_Patient_Medical_Info
├─ PatientId (FK)
├─ BloodType
├─ Allergies (Medicine + Food)
├─ ChronicDiseases
├─ CurrentMedications
├─ SurgicalHistory
├─ FamilyHistory
└─ LastVisitDate
```

**Fields for CRM Display**:
```
- Name (Full Name AR/EN)
- Phone
- Email
- Age (from DOB)
- Gender
- City
- Status (Last appointment date, Next appointment)
- Insurance Company
- Tags/Classification
- Last Modified Date
```

**Module Capabilities**:
- ✅ View all patients (with search/filter/pagination)
- ✅ View patient details & medical history
- ✅ Add/Edit patient profile
- ✅ Track patient appointments
- ✅ Add medical notes/history
- ✅ Insurance management
- ✅ Emergency contacts

---

### **Module 2: Appointment Management**
**Purpose**: إدارة حجوزات المرضى مع الأطباء

**Tables/Entities Needed**:
```
CRM_Appointment
├─ AppointmentId (PK)
├─ PatientId (FK)
├─ DoctorId (FK)
├─ ClinicId (FK)
├─ AppointmentDate
├─ AppointmentTime
├─ Duration (minutes)
├─ MedicalExaminationType (Clinic/Online/Home)
├─ Status (Scheduled/Completed/Cancelled/No-Show)
├─ Fees
├─ Paid (Yes/No)
├─ PaymentMethod
├─ CancellationReason
├─ CancelledBy (Patient/Doctor/CS)
├─ CancelledDate
├─ CreatedBy (CS/Patient/API)
├─ CreatedDate
├─ UpdatedDate
├─ Notes
└─ Reminders Sent (Yes/No)

CRM_Appointment_History
├─ Id (PK)
├─ AppointmentId (FK)
├─ PreviousStatus
├─ NewStatus
├─ ChangedBy
├─ ChangedDate
├─ Reason
└─ Notes
```

**Fields for CRM Display**:
```
- Patient Name
- Doctor Name
- Appointment Date/Time
- Duration
- Type (Clinic/Online/Home)
- Clinic/Location
- Status (with color coding)
- Fees
- Payment Status
- Created By
- Actions (Edit/Cancel/Complete)
```

**Module Capabilities**:
- ✅ View all upcoming appointments
- ✅ View past appointments (medical history)
- ✅ View cancelled appointments
- ✅ Create new appointment (CS books for patient)
- ✅ Edit appointment time/details
- ✅ Cancel appointment (with reason)
- ✅ Mark as completed
- ✅ Add medical notes after appointment
- ✅ Payment tracking
- ✅ Send reminders (SMS/Email/WhatsApp)
- ✅ Generate reports (by doctor/clinic/date)

---

### **Module 3: Doctor Management**
**Purpose**: إدارة الأطباء والعيادات

**Tables/Entities Needed**:
```
CRM_Doctor
├─ DoctorId (PK)
├─ FullName (AR + EN)
├─ Email
├─ Phone
├─ Specialization
├─ SubSpecialization
├─ License Number
├─ Years of Experience
├─ Image
├─ Seniority Level
├─ Status (Active/Inactive/On-Leave)
├─ Availability (Schedule)
├─ ServiceTypes (Clinic/Online/Home)
├─ Fees (By type)
├─ Rating/Reviews Count
├─ CreatedDate
└─ Notes

CRM_Doctor_Schedule
├─ Id (PK)
├─ DoctorId (FK)
├─ ClinicId (FK)
├─ DayOfWeek (Saturday-Thursday)
├─ StartTime
├─ EndTime
├─ SlotDuration (minutes)
├─ MaxPatientsPerSlot
└─ IsActive

CRM_Doctor_Vacation
├─ Id (PK)
├─ DoctorId (FK)
├─ FromDate
├─ ToDate
├─ Reason
└─ Replacement Doctor

CRM_Doctor_Rates
├─ DoctorId (FK)
├─ Rating (1-5)
├─ ReviewCount
├─ AverageRating
└─ LastReviewDate
```

**Fields for CRM Display**:
```
- Doctor Name
- Specialization
- Email/Phone
- Availability Status
- Next Available Slot
- Total Appointments (Month/Year)
- Average Rating
- Fees
- Status (Active/On-Leave)
```

---

### **Module 4: Doctor Search & Booking**
**Purpose**: البحث عن دكتور والحجز

**Features**:
```
Search Filters:
├─ Specialization (Multi-select)
├─ Sub-Specialization
├─ City/Area
├─ Available Date/Time Range
├─ Fees Range (Min-Max)
├─ Rating (Min value)
├─ Service Type (Clinic/Online/Home)
├─ Language
└─ Insurance Acceptance

Display Results:
├─ Doctor Photo
├─ Name
├─ Specialization
├─ Experience
├─ Location/Clinic
├─ Next Available Appointment
├─ Fees
├─ Rating/Reviews
├─ Available Time Slots

Booking Process:
1. Select doctor from search results
2. View available time slots
3. Confirm appointment details
4. Select payment method
5. Confirm booking
6. Send confirmation (SMS/Email/WhatsApp)
```

---

### **Module 5: CRM Activities & Notes**
**Purpose**: تتبع جميع الأنشطة والملاحظات

**Tables/Entities Needed**:
```
CRM_Activity
├─ Id (PK)
├─ PatientId (FK)
├─ ActivityType (Call/Email/SMS/Note/Appointment)
├─ Description
├─ CreatedBy
├─ CreatedDate
├─ Status (Completed/Pending/Follow-up)
├─ FollowUpDate
└─ RelatedAppointmentId (FK)

CRM_Patient_Notes
├─ Id (PK)
├─ PatientId (FK)
├─ NoteType (Medical/Administrative/Follow-up)
├─ Title
├─ Content
├─ CreatedBy
├─ CreatedDate
├─ Visibility (Private/Team/Public)
└─ Tags
```

**Module Capabilities**:
- ✅ Add notes/comments for patients
- ✅ Track all patient interactions
- ✅ Set follow-up reminders
- ✅ Activity timeline/history
- ✅ Task assignments

---

## 🗄️ Database Schema Overview

```
Existing Tables (to utilize):
├─ Patient (User profile)
├─ DoctorWorkingDayTime (Doctor availability)
├─ PatientAppointment (Bookings)
├─ Doctor (Doctor profile)
├─ HealthEntity/Clinic
├─ DoctorMedicalExaminationType (Service types)
├─ DoctorRate (Ratings/Reviews)
└─ CRM_* (Already existing: Activities, Tickets, Inquiries)

New CRM Tables to Create:
├─ CRM_Patient (Enhanced view)
├─ CRM_Patient_Medical_Info
├─ CRM_Appointment (Enhanced view)
├─ CRM_Appointment_History
├─ CRM_Doctor (Enhanced view)
├─ CRM_Doctor_Schedule
├─ CRM_Doctor_Vacation
├─ CRM_Activity
├─ CRM_Patient_Notes
└─ CRM_Doctor_Rates
```

---

## 📊 Module Dependencies

```
Patient Management
    ↓
    ├─→ Appointment Management
    │       ├─→ Doctor Management
    │       └─→ Doctor Search & Booking
    │
    ├─→ CRM Activities & Notes
    └─→ Payment/Insurance tracking
```

---

## 🎯 Implementation Priority

### Phase 1 (Basic CRM):
1. Patient Management (List/View/Edit)
2. Appointment Management (List/Create/Cancel)
3. Doctor Search & Booking

### Phase 2 (Enhanced CRM):
1. Doctor Management
2. Scheduling/Availability
3. CRM Activities & Notes

### Phase 3 (Advanced):
1. Analytics & Reporting
2. AI-based recommendations
3. Integration with external services

---

## 🔗 API Endpoints to Create/Modify

### Patient Module:
```
POST   /api/crm/patient/list              - Get all patients
GET    /api/crm/patient/{id}              - Get patient details
POST   /api/crm/patient/create            - Create patient
PUT    /api/crm/patient/{id}/update       - Update patient
POST   /api/crm/patient/{id}/add-note     - Add medical note
GET    /api/crm/patient/{id}/history      - Get patient history
POST   /api/crm/patient/{id}/add-tags     - Add tags
```

### Appointment Module:
```
POST   /api/crm/appointment/list          - Get appointments
GET    /api/crm/appointment/{id}          - Get appointment details
POST   /api/crm/appointment/create        - Create appointment
PUT    /api/crm/appointment/{id}/update   - Update appointment
POST   /api/crm/appointment/{id}/cancel   - Cancel appointment
POST   /api/crm/appointment/{id}/complete - Mark as completed
GET    /api/crm/appointment/history       - Get history by patient
```

### Doctor Module:
```
GET    /api/crm/doctor/search             - Search doctors
GET    /api/crm/doctor/{id}               - Get doctor details
GET    /api/crm/doctor/{id}/slots         - Get available slots
GET    /api/crm/doctor/{id}/schedule      - Get doctor schedule
POST   /api/crm/doctor/{id}/vacation      - Add vacation
```

### Activities Module:
```
POST   /api/crm/activity/create           - Create activity
GET    /api/crm/patient/{id}/activities   - Get patient activities
POST   /api/crm/notes/create              - Add note
GET    /api/crm/patient/{id}/notes        - Get patient notes
```

---

## ✅ Key Fields for Each Module

### Patient CRM Card:
```json
{
  "patientId": 1,
  "fullName": "أحمد محمد",
  "phone": "+20123456789",
  "email": "ahmed@example.com",
  "age": 35,
  "gender": "Male",
  "city": "Cairo",
  "area": "Maadi",
  "status": "Active",
  "lastAppointment": "2026-05-20",
  "nextAppointment": "2026-05-30",
  "insuranceCompany": "AXA",
  "tags": ["Regular", "VIP"],
  "bloodType": "O+",
  "image": "url/to/image"
}
```

### Appointment CRM Card:
```json
{
  "appointmentId": 1,
  "patientName": "أحمد محمد",
  "doctorName": "د. فاطمة أحمد",
  "specialization": "طب عام",
  "appointmentDate": "2026-05-30",
  "appointmentTime": "10:30",
  "duration": 30,
  "type": "Clinic",
  "location": "عيادة الأمل - المعادي",
  "status": "Scheduled",
  "fees": 150,
  "paid": true,
  "paymentMethod": "Cash",
  "createdBy": "CS-01",
  "createdDate": "2026-05-20"
}
```

### Doctor Search Result:
```json
{
  "doctorId": 1,
  "name": "د. فاطمة أحمد",
  "specialization": "طب عام",
  "subSpecialization": "Family Medicine",
  "experience": 10,
  "image": "url/to/image",
  "clinic": "عيادة الأمل - المعادي",
  "fees": 150,
  "rating": 4.5,
  "reviewCount": 245,
  "nextAvailableSlot": "2026-05-30 10:30",
  "serviceTypes": ["Clinic", "Online"],
  "location": {
    "city": "Cairo",
    "area": "Maadi",
    "address": "شارع النيل"
  }
}
```

---

## 📱 UI/UX Components Needed

### Lists:
- Patient list with filters (name, phone, city, status, tags)
- Appointment list with filters (date, status, doctor, patient)
- Doctor list with search by specialization

### Forms:
- Patient profile form
- Create/Edit appointment form
- Doctor search & filter form
- Medical notes form

### Views:
- Patient detail view (with appointment history)
- Appointment detail view (with patient & doctor info)
- Doctor profile view (with rates & schedule)

### Dashboard:
- Total patients
- Upcoming appointments today
- Recent activities
- Top doctors by appointments
- Cancellation rate

---

## 🚀 Next Steps

1. **Design Database Schema** (Create new CRM tables)
2. **Create Models/Entities** (Add to Core)
3. **Create DTOs** (For CRM operations)
4. **Implement BLL** (Business logic for each module)
5. **Create API Endpoints** (Controllers for each module)
6. **Build UI Components** (If using frontend)
7. **Add Validations** (Data integrity)
8. **Create Reports** (Analytics)
9. **Add Notifications** (SMS/Email/WhatsApp)
10. **Integration Tests** (End-to-end)
