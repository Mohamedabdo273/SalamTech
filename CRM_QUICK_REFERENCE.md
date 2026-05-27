# CRM Implementation - Quick Reference & Architecture

## 🏗️ CRM System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         CRM Frontend                             │
│  (Dashboard, Patient List, Appointments, Doctor Search, etc.)   │
└──────────────────────┬──────────────────────────────────────────┘
                       │ HTTP/REST API
┌──────────────────────▼──────────────────────────────────────────┐
│                    API Layer (Controllers)                      │
│  ┌──────────────────┬──────────────────┬──────────────────────┐│
│  │ CRMPatient       │ CRMAppointment   │ CRMDoctor            ││
│  │ Controller       │ Controller       │ Controller           ││
│  └────────────┬─────┴────────────┬─────┴──────────────┬───────┘│
└───────────────┼───────────────────┼─────────────────────┼────────┘
                │                   │                     │
┌───────────────▼───────────────────▼─────────────────────▼────────┐
│                    BLL Layer (Business Logic)                    │
│  ┌──────────────────┬──────────────────┬──────────────────────┐ │
│  │ CRMPatientBLL    │ CRMAppointment   │ CRMDoctorBLL         │ │
│  │                  │ BLL              │                      │ │
│  │ - Validation     │ - Booking logic  │ - Search logic       │ │
│  │ - Calculations   │ - Cancellation   │ - Availability calc  │ │
│  │ - Business rules │ - Notifications  │ - Rating update      │ │
│  └────────────┬─────┴────────────┬─────┴──────────────┬───────┘ │
└───────────────┼───────────────────┼─────────────────────┼────────┘
                │                   │                     │
┌───────────────▼───────────────────▼─────────────────────▼────────┐
│                  Repository Layer (Data Access)                  │
│  ┌──────────────────┬──────────────────┬──────────────────────┐ │
│  │ PatientRepository│ AppointmentRepo  │ DoctorRepository     │ │
│  │                  │                  │                      │ │
│  │ - Get/Create     │ - Get/Create     │ - Get/Create         │ │
│  │ - Update/Delete  │ - Update/Delete  │ - Update/Delete      │ │
│  └────────────┬─────┴────────────┬─────┴──────────────┬───────┘ │
└───────────────┼───────────────────┼─────────────────────┼────────┘
                │                   │                     │
┌───────────────▼───────────────────▼─────────────────────▼────────┐
│                         Database Layer                           │
│  ┌──────────────────┬──────────────────┬──────────────────────┐ │
│  │ CRM_Patient      │ CRM_Appointment  │ CRM_Doctor           │ │
│  │ CRM_Patient_     │ CRM_Appointment_ │ CRM_Doctor_Schedule  │ │
│  │ Medical_Info     │ History          │ CRM_Doctor_Vacation  │ │
│  │ CRM_Activity     │ CRM_Patient_     │ CRM_Insurance_Plan   │ │
│  │ CRM_Insurance_   │ Notes            │                      │ │
│  │ Plan             │                  │                      │ │
│  └──────────────────┴──────────────────┴──────────────────────┘ │
└──────────────────────────────────────────────────────────────────┘
```

---

## 📊 Data Flow Diagrams

### Patient Management Flow

```
┌─────────────────┐
│   CS/Admin      │
└────────┬────────┘
         │ Search/Filter
         ▼
   ┌──────────────┐
   │  PatientList │  ◄─────────────────┐
   │  Endpoint    │                    │
   └──────┬───────┘                    │
          │ Get PatientId              │
          ▼                            │
   ┌──────────────────┐               │
   │  Patient Details │               │
   │  Endpoint        │               │
   └──────┬───────────┘               │
          │ View/Edit Patient          │
          ▼                            │
   ┌──────────────────┐     ┌────────────────┐
   │   Update/Create  │────►│  Validate &    │
   │   Patient        │     │  Save to DB    │
   │   Endpoint       │     └────────────────┘
   └──────────────────┘              │
          ▲                          │
          │ Add Notes                │
          │ Verify Info              │
          └──────────────────────────┘
```

### Appointment Management Flow

```
1. Search Doctor
   ┌──────────────────┐
   │  DoctorSearch    │
   │  Endpoint        │
   │                  │
   │  Filters:        │
   │  - Speciality    │
   │  - Area/City     │
   │  - Date/Time     │
   │  - Fees          │
   │  - Rating        │
   └────────┬─────────┘
            │
            ▼
   ┌──────────────────┐
   │  Doctor List     │
   │  with Slots      │
   └────────┬─────────┘

2. Create Appointment
            │
            ▼
   ┌──────────────────────────┐
   │  CreateAppointment       │
   │  Endpoint                │
   │                          │
   │  Input:                  │
   │  - PatientId             │
   │  - DoctorId              │
   │  - Date/Time             │
   │  - Type (Clinic/Online)  │
   │  - Fees                  │
   └────────┬─────────────────┘
            │
            ▼
   ┌────────────────────┐
   │  Validate:         │
   │  - Doctor available│
   │  - Patient status  │
   │  - Fees            │
   └────────┬───────────┘
            │
            ▼
   ┌────────────────────┐
   │  Save to DB        │
   │  Create Activity   │
   │  Send Notification │
   └────────────────────┘

3. Manage Appointment
   ┌───────────────────────────┐
   │  GetAppointments          │
   │  (Upcoming/History/Cancel)│
   └────────┬──────────────────┘
            │
            ├─► View Details
            ├─► Edit/Reschedule
            ├─► Cancel (with reason)
            └─► Complete (mark done, add notes)
```

### Doctor Search & Booking Flow

```
User Input:
┌─────────────────────────┐
│ Specialization          │
│ City/Area               │
│ Available Date/Time     │
│ Fees Range              │
│ Rating Min              │
│ Service Type            │
└────────────┬────────────┘
             │
             ▼
┌──────────────────────────────┐
│  Build Query:                │
│  - Join Doctor tables        │
│  - Check Schedule            │
│  - Filter by criteria        │
│  - Sort by rating/fees/dist  │
└────────────┬─────────────────┘
             │
             ▼
┌──────────────────────────────┐
│  Available Doctors:          │
│  ┌─────────────────────────┐ │
│  │ Dr. Name               │ │
│  │ Specialization         │ │
│  │ Location               │ │
│  │ Next Slot: 2026-05-30  │ │
│  │ Fees: 150 EGP          │ │
│  │ Rating: 4.5/5 (245)    │ │
│  │ [Book Button]          │ │
│  └─────────────────────────┘ │
└────────────┬─────────────────┘
             │ Click Book
             ▼
┌──────────────────────────────┐
│  Select Time Slot:           │
│  ┌─────────────────────────┐ │
│  │ 09:00 - 09:30 ✓        │ │
│  │ 09:30 - 10:00 ✓        │ │
│  │ 10:00 - 10:30 X        │ │
│  │ 10:30 - 11:00 ✓        │ │
│  └─────────────────────────┘ │
└────────────┬─────────────────┘
             │ Confirm
             ▼
┌──────────────────────────────┐
│  Create Appointment          │
│  - Save to DB                │
│  - Update available slots    │
│  - Send confirmations        │
│  - Set reminders             │
└──────────────────────────────┘
```

---

## 📋 Module Components Matrix

| Module | Components | Key Functions |
|--------|-----------|---|
| **Patient** | Controller, BLL, Repository, DTO | List, View, Create, Update, Search, Filter, Export |
| **Appointment** | Controller, BLL, Repository, DTO | List, Create, Cancel, Complete, Reschedule, History |
| **Doctor** | Controller, BLL, Repository, DTO | Search, View, Rate, Schedule, Vacation, Status |
| **Activity** | Controller, BLL, Repository, DTO | Log, View, Follow-up, Notifications |
| **Insurance** | Repository, DTO | Track Plans, Verify Coverage |
| **Payment** | Integration | Payment Gateway, Refunds, Receipts |

---

## 🔌 API Endpoints Summary

### Patient Module
```
POST   /api/crm/patient/search              Search patients with filters
GET    /api/crm/patient/{id}                Get patient details
POST   /api/crm/patient/create              Create new patient
PUT    /api/crm/patient/{id}                Update patient profile
GET    /api/crm/patient/{id}/history        Get patient's medical history
POST   /api/crm/patient/{id}/notes          Add note for patient
GET    /api/crm/patient/{id}/appointments   Get patient's appointments
DELETE /api/crm/patient/{id}                Archive/Delete patient
```

### Appointment Module
```
POST   /api/crm/appointment/search          Search appointments
GET    /api/crm/appointment/{id}            Get appointment details
POST   /api/crm/appointment/create          Create appointment (CS)
PUT    /api/crm/appointment/{id}            Update appointment
POST   /api/crm/appointment/{id}/cancel     Cancel appointment
POST   /api/crm/appointment/{id}/complete   Mark appointment complete
GET    /api/crm/appointment/upcoming        Get upcoming appointments
GET    /api/crm/appointment/history         Get past appointments
GET    /api/crm/appointment/cancelled       Get cancelled appointments
```

### Doctor Module
```
GET    /api/crm/doctor/search               Search doctors with filters
GET    /api/crm/doctor/{id}                 Get doctor profile
GET    /api/crm/doctor/{id}/slots           Get available time slots
GET    /api/crm/doctor/{id}/schedule        Get doctor's schedule
POST   /api/crm/doctor/{id}/vacation        Add doctor vacation
GET    /api/crm/doctor/{id}/ratings         Get doctor ratings/reviews
GET    /api/crm/doctor/top                  Get top rated doctors
```

### Activity & Notes Module
```
POST   /api/crm/activity/log                Log activity
GET    /api/crm/patient/{id}/activities     Get patient activities
POST   /api/crm/notes/create                Create note
GET    /api/crm/patient/{id}/notes          Get patient notes
PUT    /api/crm/notes/{id}                  Update note
DELETE /api/crm/notes/{id}                  Delete note
```

---

## 🎯 Priority Implementation Order

### Phase 1: Core CRM (Week 1-2)
1. ✅ Database schema creation
2. ✅ Patient Management module
   - List all patients (with search/filter)
   - View patient details
   - Create/Edit patient profile
   - View appointment history

### Phase 2: Appointment Management (Week 3-4)
1. ✅ Appointment Management module
   - Create appointment (CS books for patient)
   - View upcoming/past/cancelled appointments
   - Cancel appointment
   - Add medical notes

### Phase 3: Doctor Integration (Week 5-6)
1. ✅ Doctor Search & Booking
   - Search doctors by specialization/location/availability
   - View available time slots
   - Create appointment from search

### Phase 4: Advanced Features (Week 7-8)
1. ✅ Activity & Notes tracking
2. ✅ Payment tracking
3. ✅ Notifications & Reminders
4. ✅ Reporting & Analytics

---

## 📈 Data Validation Rules

### Patient
- ✓ Phone: Required, Valid format (+20XXXXXXXXXX or 01XXXXXXXXX)
- ✓ Email: Valid email format
- ✓ Age: Calculated from DOB, typically 18-120
- ✓ Gender: 1 (Male) or 2 (Female)
- ✓ Blood Type: Valid blood type code
- ✓ Name: Required, min 3 chars, max 200 chars
- ✓ Status: 1 (Active), 2 (Inactive), 3 (Blocked)

### Appointment
- ✓ Date: Must be future date
- ✓ Time: Must be within doctor's working hours
- ✓ Duration: Typically 15, 30, 45, or 60 minutes
- ✓ Fees: Must be > 0
- ✓ Type: 1 (Clinic), 2 (Online), 3 (Home)
- ✓ Status: Must be valid status code

### Doctor
- ✓ Experience: 0-70 years
- ✓ Rating: 0-5 scale
- ✓ License: Format validation
- ✓ Status: Active, Inactive, On-Leave, Blocked

---

## 🔐 Security & Permissions

### Role-Based Access Control (RBAC)

```
Admin (Full Access)
├─ View all patients
├─ View all appointments
├─ View all doctors
├─ Manage all records
└─ Generate reports

CS (Customer Service)
├─ View assigned patients
├─ Create/Edit appointments for patients
├─ View appointment history
├─ Add notes/activities
└─ Limited reporting

Doctor
├─ View own profile
├─ View own schedule/appointments
├─ View patient appointments with them
├─ Add medical notes to appointments
└─ Update availability/vacation

Patient
├─ View own profile
├─ View own appointments
├─ View own medical history
├─ Search and book doctors
└─ Cancel own appointments (within time limit)

Manager/Supervisor
├─ View all records
├─ Generate reports
├─ View team metrics
└─ Approve appointments/changes
```

### Data Permissions
- Patients can only see own data
- CS can see assigned patients
- Doctors can see patients they have appointments with
- Admins can see everything

---

## 💡 Key Implementation Tips

1. **Use DTOs for API responses** - Never expose database models directly
2. **Implement soft deletes** - Don't actually delete, mark as deleted
3. **Add audit trails** - Track who changed what and when
4. **Validate on both sides** - Client-side and server-side validation
5. **Use transactions** - Ensure data consistency in multi-step operations
6. **Cache frequently accessed data** - Doctor list, specializations, etc.
7. **Implement pagination** - Always paginate large result sets
8. **Add search indexing** - Full-text search for names, descriptions
9. **Handle concurrency** - Use optimistic locking for updates
10. **Log everything** - For debugging and auditing

---

## 📞 Integration Points

- **SMS Service**: Send appointment reminders & confirmations
- **Email Service**: Send notifications & receipts
- **WhatsApp Service**: Send appointment reminders & updates
- **Payment Gateway**: Process payments for appointments
- **Insurance API**: Verify coverage & plan details
- **Zoho CRM**: Sync patient & appointment data
- **Google Maps**: Get location coordinates & directions
- **Firebase**: Push notifications to mobile app

---

## 🚀 Performance Optimization

1. **Database Indexes**
   - PatientId, DoctorId, AppointmentDate, Status on all appointment queries
   - CityId, AreaId on location-based searches
   - Phone, Email on patient search

2. **Caching Strategy**
   - Cache doctor profiles (15 min)
   - Cache specializations (1 hour)
   - Cache availability slots (5 min)
   - Cache patient data (user session)

3. **Query Optimization**
   - Use JOIN instead of N+1 queries
   - Select only needed columns
   - Use stored procedures for complex reports
   - Implement lazy loading for related data

4. **API Response**
   - Paginate large result sets (20-50 items per page)
   - Return only essential fields in list views
   - Use compression (gzip)
   - Implement rate limiting

---

## 📊 Reporting & Analytics

### Patient Metrics
- Total active patients
- New patients (This month/quarter/year)
- Patients by city/area
- Patients by age group
- Patient retention rate
- Churn rate

### Appointment Metrics
- Total appointments (by period)
- Appointment completion rate
- Cancellation rate
- No-show rate
- Revenue by appointment type
- Average appointment duration

### Doctor Metrics
- Doctor utilization (appointments per day/week)
- Average rating
- Top performing doctors
- Appointment slots fill rate
- Revenue per doctor
- Patient satisfaction

---

## 🔄 Integration with Existing API

```
Existing Endpoints → CRM Enhancement

GetAllPatients (existing)
    ↓
CRM Patient List (enhanced with more filters)

GetPatientProfileByPateintId (existing)
    ↓
CRM Patient Detail (with medical history + activities)

CreatePatientAppointmentCS (existing)
    ↓
CRM Appointment Create (with validation + tracking)

GetUpcomingAppointmentesCS (existing)
    ↓
CRM Appointment Upcoming (with doctor details + location)

GetCanceledAppointmentesCS (existing)
    ↓
CRM Appointment Cancelled (with reasons + date range filter)

GetMedicalHistoryAppointmentesCS (existing)
    ↓
CRM Appointment History (with notes + medical data)
```

This architecture extends your existing API without breaking changes.
