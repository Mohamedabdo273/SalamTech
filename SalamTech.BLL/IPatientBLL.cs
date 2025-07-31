using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.Patient;
using SalamTech.DTO.PatientAccount;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IPatientBLL
    {
        IResponse<PagedResultDto<GetPatientProfileDto>> GetALLPatient(PatienttSearch patienttSearch);
        Task<IResponse<PatientProfileStatusDto>> CreateProfile(CreateProfileDto createProfileDto, int userId, string imageUrl);
        Task<IResponse<PatientProfileStatusDto>> CreatePatientProfileFirstStep(CreatePatientProfileDto createProfileDto, int userId, string imageUrl);
        Task<IResponse<PatientProfileStatusDto>> CreatePatientProfileSecondStep(CreateExtraInfoInPatientProfileDto createExtraInfo, int userId);
        Task<IResponse<OperationStatues>> UpdatePatientProfileFirstStep(UpdatePatientProfileFirstStepDto updatePatientProfileDto, int userId, string imageUrl);
        Task<IResponse<GetProfileDto>> GetPatient(int userId,string lang);
        Task<IResponse<GetDoctorId>> GetDoctorId(int userId, string lang);


        Task<IResponse<GetProfileDto>> UpdatePatientProfile(UpdatePatientProfileDto updatePatientProfileDto,int userId);
        Task<IResponse<GetProfileDto>> UpdatePatientProfileByCS(UpdatePatientProfileDto updatePatientProfileDto, string imageUrl);

        Task<IResponse<GetPatientMedicalInfoDto>> CreatePatientMedicallInfo(CreatePatientMedicallInfoDto createPatientMedicallInfoDto,int userId, string lang);
        Task<IResponse<GetPatientMedicalInfoDto>> UpdatePatientMedicalInfo(UpdatePatientMedicalInfo updatePatientMedicalInfo, string UserID);
        Task<IResponse<GetPatientMedicalInfoDto>> GetPatientMedicalInfo(int PatientId,string lang,bool IsPatientID=false );
        Task<IResponse<OperationStatues>> CreatePatientFavoirtDoctor(CreatePatientFavoirtDoctorDto createPatientFavoirtDoctorDto, int userId);
        Task<IResponse<List<GetPatientFavoirtDto>>> GetpatientFavoiritDoctor(int userId, string lang);
        Task<IResponse<GetPatientDetails>> GetPatientDetails(int appointmentId,string lang);
        Task<IResponse<GetPatientEmrDto>> CreatePatientEmr(CreatePatientEmr patientEmr);
        Task<IResponse<List<GetPatientEmrDetailsDto>>> GetPatientEmrDetails(int appointmentId);
        Task<IResponse<OperationStatues>> DeletePatientDocumentEmr(int documentId);
        Task<IResponse<GetPatientEmrDetailDto>> CreatePatientEmrDetails(CreatePatientEmrDetailsDto createPatientEmrDetailsDto);
        Task<IResponse<GetPatientEmrDocumentDto>> CreatePatientEmrDocumentDto(CreatePatientEmrDocumentDto createPatientEmrDocumentDto, string documentUrl);
        Task<IResponse<OperationStatues>> DeletePatientEmrDetails(int patientEmrDetailsId);
        Task<IResponse<GetBookingInformationDetails>> CreatePatientAppointment(CreatePatientAppointmentDto patientAppointmentDto,int userId,string lang);
        Task<IResponse<List<GetPatientEmrHistoryByDoctor>>> GetPatientEmrHistoryByDoctor(int userId, int patientId,string lang);
        Task<IResponse<List<GetPatientEmrHistoryDetail>>> GetPatientEmrHistoryWithDetails(int userId, int patientId, string lang);
        Task<IResponse<GetProfileDto>> GetPatientProfileByPatientId(int patientId);
        Task<IResponse<List<GetPatientAccountDto>>> GetPatientAccount(int patientId, int doctorId);
        Task<IResponse<GetPatientAccountDto>> GetPatientAccountById(int Id);
        Task<IResponse<PatientAccountResponseDto>> GetAllPatientAccount(int userId, GetPatientAccountFilterDto filter, string lang);        Task<IResponse<GetPatientAccountDto>> UpdatePatientAccount(UpdatePatientAccount  updatePatientAccount,int userId);
        Task<IResponse<GetPatientAccountDto>> CreatePatientAccount(CreatePatientAccount createPatientAccount,int userId);
        Task<IResponse<OperationStatues>> DeletePatientAccount(int patientAccountId);
        Task<IResponse<InvoiceDto>> CreateInvoice(CreateInvoiceDto createInvoiceDto, string lang);
        Task<IResponse<InvoiceDto>> AddInvoiceItems(AddInvoiceItemsDto addInvoiceItemsDto, string lang);
        Task<IResponse<InvoiceDtoResponseDto>> GetInvoicesByPatientId(int patientId, string lang);
        Task<IResponse<InvoiceDtoResponseDto>> GetAllInvoicesByDoctorId(int userId, GetPatientAccountFilterDto filter, string lang);  
        Task<IResponse<List<InvoiceforPatientDto>>> GetAllInvoicesForPatient(int userId, string lang);
        Task<IResponse<InvoiceDto>> EditInvoiceItem(EditInvoiceItemDto editInvoiceItemDto, string lang);
        Task<IResponse<OperationStatues>> DeleteInvoiceItem(int invoiceItem);

        Task<IResponse<List<SymptomDto>>> GetSymptomsBySpecialityId(int specialityId, string lang);
        Task<IResponse<PatientSymptomsDto>> CreatePatientSymptomsAsync(CreatePatientSymptomsDto createPatientSymptomsDto, string lang);
        Task<IResponse<List<PatientAppointmentDetailsDto>>> GetPatientAppointmentDetailsAsync(int userId, string lang);
        Task<IResponse<AppointmentSymptomsDetailsDto>> GetSymptomsByAppointmentIdAsync(int appointmentId, string lang);
        Task<IResponse<DoctorResponseDto>> CreateDoctorResponseAsync(CreateDoctorResponseDto createDoctorResponseDto, int userId);
        Task<IResponse<DoctorResponseWithUnreadCountDto>> GetUnreadDoctorResponsesByUserIdAsync(int userId, string lang);
        Task<IResponse<MarkAllResponsesDto>> MarkAllDoctorResponsesAsReadAsync(int userId);
        int GetPatientIdByUSerId(int userId);
        int? GetDoctorIdByUSerId(int userId);
        Task<IResponse<OperationStatues>> RemovePatientFavoritDoctor(CreatePatientFavoirtDoctorDto patientFavoirtDoctorDto, int userID);
        Task<IResponse<OperationStatues>> CreatePatientEmrAllDTO(CreatePatientEmrAllDTO createPatientEmrAll, List<string> images);
        Task<IResponse<GetBookingInformationDetails>> CreatePatientAppointmentCS(CreatePatientAppointmentCSDto createPatientAppointmentDto, int UserId, string lang);



    }
}
