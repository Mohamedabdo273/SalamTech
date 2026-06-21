using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Patient : EntityBase
    {
        public Patient()
        {
            DoctorRates = new HashSet<DoctorRate>();
            PatientAppointments = new HashSet<PatientAppointment>();
            PatientFavoirtDoctors = new HashSet<PatientFavoirtDoctor>();
            PatientFoodAllergies = new HashSet<PatientFoodAllergy>();
            PatientMedicalInfos = new HashSet<PatientMedicalInfo>();
            PatientMedicineAllergies = new HashSet<PatientMedicineAllergy>();
            Patient_Insurance = new HashSet<Patient_Insurance>();
        }

        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public string Image { get; set; }
        public int GenderId { get; set; }
        public DateTime  Birthdate { get; set; }
        public int NationalityId { get; set; }
        public string? OccupationId { get; set; }
        public string? EmergencyContact { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public int ProfileStatus { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }

        // Zoho CRM integration
        public string ZohoId { get; set; }
        public string Code { get; set; }

        public virtual Area Area { get; set; }
        public virtual City City { get; set; }
        public virtual Country Country { get; set; }
        public virtual Gender Gender { get; set; }
        public virtual Country Nationality { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<DoctorRate> DoctorRates { get; set; }
        public virtual ICollection<PatientAppointment> PatientAppointments { get; set; }
        public virtual ICollection<PatientFavoirtDoctor> PatientFavoirtDoctors { get; set; }
        public virtual ICollection<PatientFoodAllergy> PatientFoodAllergies { get; set; }
        public virtual ICollection<PatientMedicalInfo> PatientMedicalInfos { get; set; }
        public virtual ICollection<PatientMedicineAllergy> PatientMedicineAllergies { get; set; }
        public virtual ICollection<Patient_Insurance> Patient_Insurance { get; set; }
    }
}
