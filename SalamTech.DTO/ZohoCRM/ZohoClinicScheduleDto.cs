using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for Zoho Clinic (CustomModule2) Schedule records
    /// Maps Zoho fields to local ClinicSchedule entity properties
    /// </summary>
    public class ZohoClinicScheduleDto
    {
        /// <summary>
        /// Zoho record ID (internal)
        /// </summary>
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>
        /// Clinic lookup - connects to HealthEntity (e.g., clinic branch)
        /// Must be matched to local HealthEntity.Id using ZohoId
        /// </summary>
        [JsonPropertyName("Clinic")]
        public ZohoLookupDto Clinic { get; set; }

        /// <summary>
        /// Doctor lookup - connects to Doctor from Contacts module
        /// Must fetch full doctor data (National_ID2) from Contacts module using this ID
        /// </summary>
        [JsonPropertyName("Doctor")]
        public ZohoLookupDto Doctor { get; set; }

        /// <summary>
        /// Doctor's National ID (from Contacts module - will be extracted separately)
        /// Used to link with local Doctor entity
        /// </summary>
        [JsonPropertyName("Doctor.National_ID2")]
        public string DoctorNationalId { get; set; }

        /// <summary>
        /// Schedule start date and time.
        /// Stored as DateTimeOffset to preserve the original timezone offset from Zoho
        /// (e.g. +02:00 for Cairo). Using DateTime? would silently convert to UTC and
        /// lose 2 hours, causing wrong TimeFrom values.
        /// </summary>
        [JsonPropertyName("DateFrom")]
        public DateTimeOffset? DateFrom { get; set; }

        /// <summary>
        /// Schedule end date and time.
        /// Stored as DateTimeOffset to preserve the original timezone offset from Zoho.
        /// </summary>
        [JsonPropertyName("DateTo")]
        public DateTimeOffset? DateTo { get; set; }

        /// <summary>
        /// Day of week (Pick List)
        /// Values: "Saturday", "Sunday", "Monday", etc.
        /// Will be matched to local Day table to get DayId
        /// </summary>
        [JsonPropertyName("Day")]
        public string Day { get; set; }

        /// <summary>
        /// Schedule record image (attachment)
        /// Can be used for visual reference (e.g., clinic schedule poster)
        /// Follows 5-stage fallback pipeline for download
        /// </summary>
        [JsonPropertyName("Record_Image")]
        public object RecordImage { get; set; }

        /// <summary>
        /// Max No Of Patients - API name in Zoho is "Name" (the module's primary Name field
        /// was relabeled to "Max No Of Patients"). Stored as string, parsed to int on access.
        /// </summary>
        [JsonPropertyName("Name")]
        public string Name { get; set; }

        /// <summary>
        /// Parsed integer value of the Name field (Max No Of Patients).
        /// </summary>
        public int? MaxNumberOfPatients => int.TryParse(Name, out var n) ? n : (int?)null;

        /// <summary>
        /// Consultation fees for this schedule (decimal)
        /// Example: 100.50
        /// </summary>
        [JsonPropertyName("Fees")]
        public decimal? Fees { get; set; }

        /// <summary>
        /// Follow-up consultation fees (number)
        /// Example: 50
        /// </summary>
        [JsonPropertyName("Follow_Up_Fees")]
        public decimal? FollowUpFees { get; set; }



        /// </summary>
        [JsonPropertyName("Service")]
        public string ExaminationType { get; set; }
        /// <summary>
        /// Primary email address
        /// </summary>
        [JsonPropertyName("Email")]
        public string Email { get; set; }

        /// <summary>
        /// Whether to opt out of email communications (boolean)
        /// </summary>
        [JsonPropertyName("Email_Opt_Out")]
        public bool? EmailOptOut { get; set; }

        /// <summary>
        /// Secondary email address
        /// </summary>
        [JsonPropertyName("Secondary_Email")]
        public string SecondaryEmail { get; set; }

        /// <summary>
        /// Owner of the record (who created/manages this schedule)
        /// </summary>
        [JsonPropertyName("Owner")]
        public Owner Owner { get; set; }

        /// <summary>
        /// Record creation user
        /// </summary>
        [JsonPropertyName("Created_By")]
        public string CreatedBy { get; set; }

        /// <summary>
        /// Record modification user
        /// </summary>
        [JsonPropertyName("Modified_By")]
        public string ModifiedBy { get; set; }

        /// <summary>
        /// Tags for categorization (can be array or string)
        /// </summary>
        [JsonPropertyName("Tag")]
        public object Tag { get; set; }

        /// <summary>
        /// Multi-module lookup field (if needed for advanced linking)
        /// </summary>
        [JsonPropertyName("Connected_To__s")]
        public object ConnectedTo { get; set; }

        /// <summary>
        /// Connection field (alternative)
        /// </summary>
        [JsonPropertyName("Connected_To")]
        public string ConnectedToAlt { get; set; }

        // Helper methods for extracting time values

        /// <summary>
        /// Returns the time portion (HH:mm) in the original Zoho timezone offset.
        /// Using .ToString("HH:mm") on DateTimeOffset gives the offset-local hour,
        /// so 16:00+02:00 returns "16:00" (not UTC "14:00").
        /// </summary>
        public string GetTimeFrom() => DateFrom?.ToString("HH:mm");
        public string GetTimeTo() => DateTo?.ToString("HH:mm");

        /// <summary>
        /// Returns "AM" if session starts before 12:00, "PM" otherwise.
        /// Derived from DateFrom hour in the original Zoho timezone offset.
        /// </summary>
        public string GetSessionPeriod() => DateFrom.HasValue
            ? (DateFrom.Value.Hour < 12 ? "AM" : "PM")
            : null;

        /// <summary>
        /// Returns clinic ZohoId from lookup
        /// </summary>
        public string GetClinicZohoId()
        {
            return Clinic?.Id ?? null;
        }

        /// <summary>
        /// Returns doctor ZohoId from lookup
        /// </summary>
        public string GetDoctorZohoId()
        {
            return Doctor?.Id ?? null;
        }

        /// <summary>
        /// Returns clinic name from lookup
        /// </summary>
        public string GetClinicName()
        {
            return Clinic?.Name ?? null;
        }

        /// <summary>
        /// Returns doctor name from lookup
        /// </summary>
        public string GetDoctorName()
        {
            return Doctor?.Name ?? null;
        }

        [JsonPropertyName("Code")]
        public string Code { get; set; }
    }
}
