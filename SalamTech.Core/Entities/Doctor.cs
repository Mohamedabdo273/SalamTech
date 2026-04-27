using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class Doctor : EntityBase
    {
        public Doctor()
        {
            Contracts = new HashSet<Contract>();
            DoctorCertificates = new HashSet<DoctorCertificate>();
            DoctorDocuments = new HashSet<DoctorDocument>();
            DoctorMedicalExaminationTypes = new HashSet<DoctorMedicalExaminationType>();
            DoctorRates = new HashSet<DoctorRate>();
            DoctorSubSpecialists = new HashSet<DoctorSubSpecialist>();
            HealthEntityDoctors = new HashSet<HealthEntityDoctor>();
            PatientAppointments = new HashSet<PatientAppointment>();
            PatientFavoirtDoctors = new HashSet<PatientFavoirtDoctor>();
            Doctor_Videos = new HashSet<Doctor_Videos>();
        }

        public int Id { get; set; }
        public int UserId { get; set; }
        public string Code { get; set; }
        public string FullName { get; set; }
        public string FullNameAr { get; set; }
        public int GenderId { get; set; }
        public DateTime? Birthday { get; set; }
        public int? SpecialistId { get; set; }
        public int? SeniorityLevelId { get; set; }
        public string Image { get; set; }
        public string Website { get; set; }
        public string DoctorInfo { get; set; }
        public string DoctorInfoAr { get; set; }
        public int NationalityId { get; set; }
        public string NationalId { get; set; }
        public string SyndicateId { get; set; }
        public string LicenseNumber { get; set; }
        public string FacebookAccount { get; set; }
        public int StatusId { get; set; }
        public int ProfileStatus { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string? NickName { get; set; }
        public string? NickNameAr { get; set; }

        // Zoho integration fields
        public string ZohoId { get; set; }
        public DateTime? ZohoLastModifiedUtc { get; set; }
        public bool IsZohoDeleted { get; set; } = false;

        public virtual Gender Gender { get; set; }
        public virtual Country Nationality { get; set; }
        public virtual SeniorityLevel SeniorityLevel { get; set; }
        public virtual Specialist Specialist { get; set; }
        public virtual Status Status { get; set; }
        public virtual User User { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string FirstNameArNormalized { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string FirstNameEnNormalized { get; private set; }


        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string NickFirstNameArNormalized { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string NickFirstNameEnNormalized { get; private set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string FullNameArNormalizedAll { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string NickNameArNormalizedAll { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string FullNameEnNormalizedAll { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string NickNameEnNormalizedAll { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string NormalizedNameAr { get; private set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public string NormalizedNameEn { get; private set; }
        public virtual ICollection<Contract> Contracts { get; set; }
        public virtual ICollection<DoctorCertificate> DoctorCertificates { get; set; }
        public virtual ICollection<DoctorDocument> DoctorDocuments { get; set; }
        public virtual ICollection<DoctorMedicalExaminationType> DoctorMedicalExaminationTypes { get; set; }
        public virtual ICollection<DoctorRate> DoctorRates { get; set; }
        public virtual ICollection<DoctorSubSpecialist> DoctorSubSpecialists { get; set; }
        public virtual ICollection<HealthEntityDoctor> HealthEntityDoctors { get; set; }
        public virtual ICollection<PatientAppointment> PatientAppointments { get; set; }
        public virtual ICollection<PatientFavoirtDoctor> PatientFavoirtDoctors { get; set; }
        public virtual ICollection<Doctor_Videos> Doctor_Videos { get; set; }
    }
}
