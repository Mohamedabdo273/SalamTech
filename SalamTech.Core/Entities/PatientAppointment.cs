using System;
using System.Collections.Generic;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class PatientAppointment : EntityBase
    {
        public PatientAppointment()
        {
            PatientEmrs = new HashSet<PatientEmr>();
        }

        public int Id { get; set; }
        public int PatientId { get; set; }
        public int? DoctorId { get; set; }
        public int? DoctorWorkingDayTimeId { get; set; }
        public int? HealthEntityServiceDayTimeId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public decimal Fees { get; set; }
        public string Comment { get; set; }
        public int? CancelBy { get; set; }
        public string CancelReason { get; set; }
        public bool IsCancel { get; set; }
        public bool? IsSeen { get; set; }
        public bool? IsCompleted { get; set; }
        public bool? IsNoShow { get; set; }
        public bool? NotifiedBefore24H { get; set; }
        public string AgoraThreadId { get; set; }

        public string AgoraToken { get; set; }

        public string AgoraChannelName { get; set; }
        public int? PaymentMethodID { get; set; }
        public string Fawryrefnum { get; set; }
        public string FawrySign { get; set; }
        public int? Patient_InsuranceID { get; set; }
        public DateTime? CreatedDate { get; set; }
        
        public int? BookedBy_UserID { get; set; }
        public int? CanceledBy_UserID { get; set; }
        public int? EditedBy_UserID { get; set; }

        public int? HealthEntity_OffersID { get; set; }
       
        public int? MedicalExaminationTypeID { get; set; }
        public DateTime? ChangeStatusDate { get; set; }
        public int? CompleteAction { get; set; }
        
        // Relationship with patient (self, father, mother, etc.)
        public int? RelationshipTypeId { get; set; }
        public virtual PatientRelationshipType RelationshipType { get; set; }

        public bool? IsBookingForAnotherPatient { get; set; } = false;
        public string AnotherPatientFullName { get; set; }
        public string AnotherPatientPhone { get; set; }

        public virtual Doctor Doctor { get; set; }
        public virtual DoctorWorkingDayTime DoctorWorkingDayTime { get; set; }
        public virtual HealthEntityServiceDayTime HealthEntityServiceDayTime { get; set; }
        public virtual Patient Patient { get; set; }
        public virtual Patient_Insurance patient_Insurance { get; set; }
        public virtual MedicalExaminationType medicalExaminationType { get; set; }
        public virtual HealthEntity_Offers healthEntity_Offers { get; set; }
        public virtual ICollection<PatientEmr> PatientEmrs { get; set; }

        // Zoho CRM integration
        public string ZohoId { get; set; }
        public string Code { get; set; }
        public string AppointmentSlot { get; set; }
    }
}
