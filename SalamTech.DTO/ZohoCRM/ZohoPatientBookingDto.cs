using System.Text.Json.Serialization;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// DTO for Zoho CRM CustomModule12 (Patient Booking).
    /// Push: POST /CustomModule12/upsert  (duplicate_check_fields: Code)
    /// </summary>
    public class ZohoPatientBookingPushDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        /// <summary>Local appointment ID — used as the upsert duplicate-check key.</summary>
        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        /// <summary>Pick list: Upcoming | Complete | Cancel</summary>
        [JsonPropertyName("Booking_Status")]
        public string BookingStatus { get; set; }

        [JsonPropertyName("Appointment_Date")]
        public string AppointmentDate { get; set; }

        [JsonPropertyName("Fees")]
        public decimal? Fees { get; set; }

        /// <summary>Lookup to Contacts (patient)</summary>
        [JsonPropertyName("Patient")]
        public object Patient { get; set; }

        /// <summary>Lookup to Contacts / CustomModule22 (doctor)</summary>
        [JsonPropertyName("Doctor")]
        public object Doctor { get; set; }

        /// <summary>Lookup to HealthEntity / clinic module</summary>
        [JsonPropertyName("Clinic")]
        public object Clinic { get; set; }

        /// <summary>Lookup to CustomModule7 (schedule)</summary>
        [JsonPropertyName("Schedule")]
        public object Schedule { get; set; }

        [JsonPropertyName("Cancel_Reason")]
        public string CancelReason { get; set; }

        [JsonPropertyName("Is_Completed")]
        public bool? IsCompleted { get; set; }

        [JsonPropertyName("Is_Cancelled")]
        public bool? IsCancelled { get; set; }
    }

    /// <summary>Response DTO when reading a Patient Booking record from Zoho CustomModule12.</summary>
    public class ZohoPatientBookingReadDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("Code")]
        public string Code { get; set; }

        [JsonPropertyName("Name")]
        public string Name { get; set; }

        [JsonPropertyName("Booking_Status")]
        public string BookingStatus { get; set; }

        [JsonPropertyName("Appointment_Date")]
        public string AppointmentDate { get; set; }

        [JsonPropertyName("Fees")]
        public decimal? Fees { get; set; }

        [JsonPropertyName("Cancel_Reason")]
        public string CancelReason { get; set; }

        [JsonPropertyName("Is_Completed")]
        public bool? IsCompleted { get; set; }

        [JsonPropertyName("Is_Cancelled")]
        public bool? IsCancelled { get; set; }

        /// <summary>Lookup to Accounts (Patient). Raw JSON object — we extract .id from it.</summary>
        [JsonPropertyName("Patient")]
        public ZohoLookupDto PatientLookup { get; set; }

        [JsonPropertyName("Doctor")]
        public ZohoLookupDto DoctorLookup { get; set; }

        [JsonPropertyName("Clinic")]
        public ZohoLookupDto ClinicLookup { get; set; }

        [JsonPropertyName("Schedule")]
        public ZohoLookupDto ScheduleLookup { get; set; }

        [JsonPropertyName("Appointment_Slot1")]
        public string AppointmentSlot1 { get; set; }

        // Convenience accessors
        [System.Text.Json.Serialization.JsonIgnore]
        public string PatientLookupId  => PatientLookup?.Id;
        [System.Text.Json.Serialization.JsonIgnore]
        public string DoctorLookupId   => DoctorLookup?.Id;
        [System.Text.Json.Serialization.JsonIgnore]
        public string ClinicLookupId   => ClinicLookup?.Id;
        [System.Text.Json.Serialization.JsonIgnore]
        public string ScheduleLookupId => ScheduleLookup?.Id;
    }
}
