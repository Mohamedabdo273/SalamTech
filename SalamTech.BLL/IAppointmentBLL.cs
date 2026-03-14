using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.Patient;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
   public interface IAppointmentBLL
    {
        IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> GetDoctorSearchAppointment(DoctorSearchAppointmentInPutDto doctorSearchAppointmentInPutDto,string lang,int userId);
        //IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> DoctorSearchCurrentAppointment(DoctorSearchAppointmentInPutDto doctorSearchAppointmentInPutDto, string lang,int userId);
        Task<IResponse<OperationStatues>> CancelAppointment(CancelAppointmentDto cancelAppointmentDto, int UserID);
        IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> GetDoctorHistoryAppointment(PagedResultRequestDto  pagedResultRequestDto, string lang,int userId);
        IResponse<PagedResultDto<GetBookingInformationDetails>> GetAllAppointments(PagedResultRequestDto  pagedResultRequestDto, string lang);
       Task< IResponse<PagedResultDto<GetBookingInformationDetails>>> GetAllAppointmentss(GetAllAppointmentCS  getAllAppointmentCS, string lang);
        IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> GetDoctorCurrentAppointment(PagedResultRequestDto pagedResultRequestDto, string lang, int userId, DateTime DateFrom, DateTime DateTo,int clinicId,int medicalTypeId,string PatientName,int DoctorId);
        Task<IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>>> GetDoctorCurrentAppointmentByCs(GetCurrentAppointmentByCsDto currentAppointmentByCsDto, string lang, int userId);

        Task<IResponse<GetBookingInformationDetails>> GetBookingdetails( int appointmentId);
        Task<IResponse<List<GetPatientAppointmentDto>>> GetPatientAppointmentes(int userId,string lang,int? medicalExaminationTypeId=null);
        Task<IResponse<GetPatientAppointmentDto>> GetLatestPatientAppointment(int userId, string lang);
        Task<IResponse<OperationStatues>> CancelPatientAppointment(CancelPatientAppointment cancelAppointmentDto, int UserID, string lang);
        Task<IResponse<List<GetPatientAppointmentDto>>> GetPatientAppointmentIsSeen(int userId);
        Task<IResponse<GetNewPatientAppointment>> GetNewNotificationCount(int userId);
        Task<IResponse<List<GetPatientAppointmentDto>>> GetBookedAppointmentes(int doctorWorkingDayTimeId, string lang, DateTime bookingDate);
        Task<IResponse<OperationStatues>> ChangeAppointmentStatus(AppointmentStatusDto appointmentStatusDto);
        Task<IResponse<List<GetPatientAppointmentDto>>> GetUpcomingAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null);
        Task<IResponse<List<GetPatientAppointmentDto>>> GetMedicalHistoryAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null);
        Task<IResponse<List<GetPatientAppointmentDto>>> GetCanceledAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null);

        Task<IResponse<OperationStatues>> SendPatientAppointmentesForNotifications(string lang = "ar");
        //Task<IResponse<OperationStatues>> EditPatientAppointment(EditPatientAppointment editAppointmentDto);
        Task<IResponse<List<GetPatientAppointmentCSDto>>> GetUpcomingAppointmentesCS(int patientID, string lang, int? medicalExaminationTypeId);
        Task<IResponse<List<GetPatientAppointmentCSDto>>> GetCanceledAppointmentesCS(int patientID, string lang, int? medicalExaminationTypeId);
        Task<IResponse<List<GetPatientAppointmentCSDto>>> GetMedicalHistoryAppointmentesCS(int patientID, string lang, int? medicalExaminationTypeId);
        Task<IResponse<OperationStatues>> CancelPatientAppointmentCS(CancelPatientAppointmentCS cancelAppointmentDto, int UserID);
        Task<IResponse<OperationStatues>> EditPatientAppointment(EditPatientAppointment editAppointmentDto, int Userid);
        Task<IResponse<PagedResultDto<DoctorSearchAppointmentOutPutPolyClinicDto>>> GetDoctorCurrentAppointmentPolyclinic(GetCurrentAppointmentPolyClinicDto currentAppointmentDto, string lang);
    }
}
