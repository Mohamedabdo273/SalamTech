using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.DTO.Appointment
{
    public class DoctorSearchAppointmentInPutDto : PagedResultRequestDto
    {
        public string PatientName { get; set; }
        public int? ClinicId { get; set; } = null;
        public int? MedicalExaminationTypeId { get; set; } = null;
        public string FromDate { get; set; }
        public string ToDate { get; set; }



    }

    public class TrafficReportDTO
    {
        public string PatientName { get; set; }
        public string PatientPhone { get; set; }
        public string PatientCity { get; set; }
        public string PatientArea { get; set; }
        public string Patientgender { get; set; }
        public int AppointmentId { get; set; }
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string AppointmentType { get; set; }
        public string AppointmentStatus { get; set; }
        public string AppointmentCanceledBy { get; set; }
        public string AppointmentCancelDate { get; set; }
        public string AppointmentCancelTime { get; set; }
        public string ClinicName { get; set; }
        public string ClinicCity { get; set; }
        public string ClinicArea { get; set; }
        public string DoctorName { get; set; }
        public string DoctorPhone { get; set; }
        public decimal Fees { get; set; }
    }

    public class DoctorSearchAppointmentOutPutDto
    {
        public int PatientId { get; set; }
        public string PatientImage { get; set; }
        public string PatientName { get; set; }
        public string PatientPhone { get; set; }
        public int AppointmentId { get; set; }
        public string AppointmentDate { get; set; }
        public string AppointmentTime { get; set; }
        public string ClinicName { get; set; }
        public int MedicalExaminationTypeId { get; set; }
        public string MedicalExaminationTypeName { get; set; }
        public string MedicalExaminationTypeImage { get; set; }
        public int IntervalTime { get; set; }
        public int? MaxNumberOfPatient { get; set; }
        public bool HaveEMR { get; set; }
        public bool IsCancel { get; set; }
        public string CancelReason { get; set; }
        public bool CanCancel { get; set; }
        public bool? IsCompleted { get; set; }
        public bool? IsNoShow { get; set; }
        public string AgoraThreadId { get; set; }

        public string AgoraToken { get; set; }

        public string AgoraChannelName { get; set; }
        public string ClinicAddress { get; set; }
        public List<string> ClinicPhone { get; set; }
        public string AnotherPatientFullName { get; set; }
        public int? RelationshipTypeId { get; set; }
        public string RelationshipTypeName { get; set; }
    }

    public class DoctorSearchAppointmentOutPutPolyClinicDto : DoctorSearchAppointmentOutPutDto
    {

        public string DoctorImage { get; set; }
        public string DoctorName { get; set; }
        public string SpecName { get; set; }

    }
    public class CancelAppointmentDto
    {
        public int AppointmentId { get; set; }
        public string CancelReason { get; set; }

    }
    public class Fawrypay_Refund
    {
        public string merchantCode { get; set; }
        public string referenceNumber { get; set; }
        public string refundAmount { get; set; }
        public string reason { get; set; }
        public string signature { get; set; }
    }
    public class AppointmentStatusDto
    {
        public int AppointmentId { get; set; }
        public int StatusID { get; set; }


    }
    public class CancelPatientAppointment
    {
        public int AppointmentId { get; set; }
        public string CancelReason { get; set; }


    }
    public class EditPatientAppointment
    {
        public int AppointmentId { get; set; }
        public int DoctorWorkingDayTimeId { get; set; }
        public DateTime AppointmentDate { get; set; }


    }
    public class GetCurrentAppointmentByCsDto : PagedResultRequestDto
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? clinicId { get; set; }
        public int? medicalTypeId { get; set; }
        public string PatientName { get; set; }

    }
    public class GetCurrentAppointmentPolyClinicDto : PagedResultRequestDto
    {
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public int? clinicId { get; set; }
        public int PolyInfoID { get; set; }
        public int? DoctorID { get; set; }
        public int? medicalTypeId { get; set; }
        public string PatientName { get; set; }

    }
    public class GetBookingInformationDetailsWeb : GetBookingInformationDetails
    {
        public int? BookedBy_UserID { get; set; }
        public string BookedBy_UserName { get; set; }
    }
    
public class GetBookingInformationDetails
{
    public int AppointmentId { get; set; }  
    public string DoctorName { get; set; }
    public string PatientName { get; set; }
    public string PatientArea { get; set; }
    public string PatientNumber { get; set; }
    public string HealthentityName { get; set; }
    public decimal Fees { get; set; }
    public string AppointmentDate { get; set; }
    public int? DurationMedicalExaminationId { get; set; }
    public int? TimeInterval { get; set; }
    public int? MaxNoOfPatients { get; set; }
    public string MedicalExaminationTypeName { get; set; }
    public int MedicalExaminationTypeId { get; set; }
    public string HealthentityAddress { get; set; }
    public List<string> HealthEntityPhoneDtos { get; set; }
    public GetDoctorDto doctorDto { get; set; }
    public int? DoctorWorkingDayTimeId { get; set; }

    public bool? IsBook { get; set; }
    public int? PaymentMethodID { get; set; }
    public string Fawryrefnum { get; set; }
    public string FawrySign { get; set; }
    public SalamTech.DTO.HealthEntityDto.GetDoctorClinicDto Clinic { get; set; }
    public bool IsCancel { get; set; }
    public string CancelReason { get; set; }
    public bool CanCancel { get; set; }
    public bool? IsCompleted { get; set; }
    public bool? IsNoShow { get; set; }
    public int? CancelBy { get; set; }
    public int? CompleteAction { get; set; }
    public bool IsBookingForAnotherPatient { get; set; } = false;
    public string AnotherPatientFullName { get; set; }
    public string AnotherPatientPhone { get; set; }

    }

public class CancelPatientAppointmentCS : CancelPatientAppointment
{    //1-Doctor , 2-Patient
    public int CancelOnBehafeOf { get; set; }
}
public class GetAllAppointmentCS : PagedResultRequestDto
{
    public string Search { get; set; }
    public string DoctorPhone { get; set; }
    public int? DoctorSpeciality { get; set; }
    public int? DoctorSeniority { get; set; }
    public string PatientPhone { get; set; }
    public int? PatientAreaId { get; set; }
    public int? ClinicAreaId { get; set; }
    public int? MedicalService { get; set; }

}
}
