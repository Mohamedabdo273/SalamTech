using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.BLL.Interfaces
{
    /// <summary>
    /// Interface for Zoho Clinic Schedule Service
    /// Handles fetching, mapping, and syncing clinic schedules from Zoho CRM (CustomModule2)
    /// </summary>
    public interface IZohoClinicScheduleService
    {
        // ============= Get Operations =============
        
        /// <summary>
        /// Retrieves all clinic schedules from Zoho with pagination
        /// </summary>
        Task<IEnumerable<ZohoClinicScheduleDto>> GetAllSchedulesAsync();

        /// <summary>
        /// Retrieves a single clinic schedule by its Zoho ID
        /// </summary>
        Task<ZohoClinicScheduleDto> GetScheduleByIdAsync(string scheduleId);

        // ============= Image Download Operations =============
        
        /// <summary>
        /// Downloads schedule image using 5-stage fallback pipeline:
        /// 1. fields_attachment - if image has attachment ID
        /// 2. file_id - if image has file ID reference
        /// 3. /photo endpoint - direct Zoho photo endpoint
        /// 4. download_url - if image field has direct URL
        /// 5. Raw string URL - last resort
        /// Returns local path to saved image or null if download fails
        /// </summary>
        Task<string> TryDownloadScheduleImageAsync(string scheduleId, object imageField);

        // ============= Create/Update Operations =============
        
        /// <summary>
        /// Creates or updates a schedule in Zoho
        /// </summary>
        Task<bool> UpsertScheduleAsync(ZohoClinicScheduleDto schedule);

        /// <summary>
        /// Bulk creates or updates multiple schedules in Zoho
        /// </summary>
        Task<bool> UpsertSchedulesBulkAsync(IEnumerable<ZohoClinicScheduleDto> schedules);

        // ============= Delete Operations =============
        
        /// <summary>
        /// Deletes a schedule from Zoho
        /// </summary>
        Task<bool> DeleteScheduleAsync(string scheduleId);

        /// <summary>
        /// Bulk deletes multiple schedules from Zoho
        /// </summary>
        Task<bool> DeleteSchedulesBulkAsync(IEnumerable<string> scheduleIds);

        // ============= Import/Sync Operations =============
        
        /// <summary>
        /// Imports all clinic schedules from Zoho and syncs to local database
        /// Returns count of schedules synced
        /// </summary>
        Task<int> ImportSchedulesFromZohoAsync();

        /// <summary>
        /// Syncs all local schedules to Zoho (reverse sync)
        /// </summary>
        Task<bool> SyncSchedulesToZohoAsync();

        /// <summary>
        /// Upload a single clinic schedule (DoctorWorkingDayTime) to Zoho
        /// Filters: HealthEntityTypeId = 1, MedicalExaminationTypeId = 1
        /// </summary>
        Task<bool> UploadClinicScheduleAsync(int doctorWorkingDayTimeId);

        /// <summary>
        /// Upload multiple clinic schedules (DoctorWorkingDayTime) to Zoho
        /// Filters: HealthEntityTypeId = 1, MedicalExaminationTypeId = 1
        /// Returns number of schedules successfully sent
        /// </summary>
        Task<int> UploadClinicSchedulesBulkAsync(IEnumerable<int> doctorWorkingDayTimeIds);

        /// <summary>
        /// Search Zoho Contacts by doctor NationalId and return Zoho record Id
        /// </summary>
        Task<string> SearchDoctorZohoIdAsync(string nationalId);

        /// <summary>
        /// Search Zoho Products by clinic code and return Zoho record Id
        /// </summary>
        Task<string> SearchHealthEntityZohoIdAsync(string clinicCode);

        /// <summary>
        /// Sync all clinic schedules (HealthEntityTypeId = 1, MedicalExaminationTypeId = 1) to Zoho
        /// </summary>
        Task<int> SyncAllClinicSchedulesToZohoAsync(int skip = 0, int take = 0);

        // ============= Local Database Sync =============
        
        /// <summary>
        /// Creates or updates a local DoctorWorkingDay and DoctorWorkingDayTime
        /// from a Zoho clinic schedule
        /// 
        /// Handles:
        /// - Mapping Clinic lookup to HealthEntity
        /// - Fetching Doctor National ID from Contacts module
        /// - Linking to local Doctor by National ID
        /// - Extracting times from DateFrom/DateTo
        /// - Matching Day name to local DayId
        /// - Storing Fees, FollowUpFees, MaxNumberOfPatients
        /// 
        /// Returns the local DoctorWorkingDay Id if successful, otherwise null
        /// </summary>
        Task<int?> UpsertDoctorWorkingDayFromScheduleAsync(ZohoClinicScheduleDto schedule);

        /// <summary>
        /// Links a doctor schedule to a clinic (HealthEntity)
        /// by matching Clinic lookup ZohoId to local HealthEntity
        /// Returns the local HealthEntity Id if found, otherwise null
        /// </summary>
        Task<int?> LinkClinicByZohoIdAsync(string clinicZohoId);

        /// <summary>
        /// Links a doctor to a schedule by extracting National ID from Zoho Contacts module
        /// by matching Doctor ZohoId to local Doctor.NationalID
        /// Returns the local Doctor Id if found, otherwise null
        /// </summary>
        Task<int?> LinkDoctorByNationalIdAsync(string doctorZohoId);

        /// <summary>
        /// Maps a day name (e.g., "Saturday") to local DayId
        /// Returns DayId if found, otherwise null
        /// </summary>
        Task<int?> MapDayNameToDayIdAsync(string dayName);

        // ============= Create Schedule from Zoho Data =============
        
        /// <summary>
        /// Creates a doctor clinic schedule using values returned from Zoho
        /// Similar to CreateDoctorClinicSchedualByCS but uses Zoho data mapping
        /// Maps Clinic and Doctor lookups, extracts times, and creates the working schedule
        /// Returns the created DoctorWorkingDayTime Id if successful, otherwise null
        /// </summary>
        Task<int?> CreateDoctorClinicScheduleFromZohoAsync(ZohoClinicScheduleDto zohoSchedule);

        /// <summary>
        /// Bulk creates doctor clinic schedules from multiple Zoho schedules
        /// Returns list of created DoctorWorkingDayTime Ids
        /// </summary>
        Task<List<int>> CreateDoctorClinicSchedulesFromZohoBulkAsync(IEnumerable<ZohoClinicScheduleDto> zohoSchedules);

        // ============= Appointment Slots =============

        /// <summary>
        /// Gets the Schedule Zoho ID linked to a Patient Booking record in Zoho CustomModule12.
        /// </summary>
        Task<string> GetScheduleIdByPatientBookingAsync(string patientBookingId);

        /// <summary>
        /// Generates appointment slots for a schedule and creates them in Zoho Appointment_Slots module.
        /// Calculates slot duration = (DateTo - DateFrom) / MaxNoOfPatients.
        /// Deletes existing slots for this schedule before creating new ones.
        /// Returns the list of created slot times.
        /// </summary>
        Task<List<string>> GenerateAndPushAppointmentSlotsAsync(string scheduleId);

        // ============= Utility Operations =============

        /// <summary>
        /// Refreshes the Zoho OAuth access token
        /// </summary>
        Task<string> RefreshAccessTokenAsync();
    }
}
