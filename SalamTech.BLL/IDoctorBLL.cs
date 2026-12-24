using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.DoctorExcel;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Offers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IDoctorBLL
    {
        IResponse<PagedResultDto<GetDoctorDto>> GetALLDoctors(DoctorSearchDto doctorSearchDto);
        Task<IResponse<List<GetDoctorExportDto>>>  GetDoctorList();
        Task<IResponse<DoctorProfileStatusDto>> CreateProfile(createProfileDto createProfileDto,int userId,string imageUrl,bool CSUser);
        Task<IResponse<DoctorProfileStatusDto>> CreateExtraDoctorProfileInfo(CreateExtraInfo createExtraInfo, int userId);
        Task<IResponse<GetDoctorProfileDto>> GetDoctorProfile(int userId, string lang);
        Task<IResponse<GetDoctorProfileDto>> GetDoctorProfileByDoctorId(int doctorId, int userId, string lang);
        Task<IResponse<GetDoctorProfileAndClinicDto>> GetDoctorProfileByDoctorIdAndClinicID(int doctorId,int ClinicID, int userId, string lang);
        Task<IResponse<GetDoctorCertificateDto>> CreateDoctorCertificate(CreateDoctorCertificateDto  createDoctorCertificateDto, int userId,string certificateUrl,bool IsCsUser);
        Task<IResponse<GetDoctorCertificateDto>> UpdateDoctorCertificate(UpdateDoctorCertificateDto  updateDoctorCertificateDto, int userId, string certificateUrl);
        Task<IResponse<DoctorCertificateExcelUpdateResultDto>> UpdateDoctorCertificateUrlsFromExcelAsync(List<DoctorCertificateExcelRowUpdateDto> rows);
        Task<IResponse<List<GetDoctorCertificateDto>>> GetDoctorCertificate(int userId,int?DoctorID);
        Task<IResponse<OperationStatues>> DeleteDoctorCertificate(int certificateId, int userId);
        Task<IResponse<GetDoctorCertificateDto>> GetDoctorCertificateByCertificateId(int certificateId);
        Task<IResponse<GetDoctorDocumentDto>> CreateDoctorDocument(CreateDoctorDocumentDto doctorDocumentDto,int userId,string documentUrl,bool IsCSUser);
        Task<IResponse<GetDoctorDocumentDto>> CreateDoctorDocumentPolyClinic(CreateDoctorDocumentPolyClinicDto doctorDocumentDto,  string documentUrl);
        Task<IResponse<GetDoctorDocumentDto>> UpdateDoctorDocument(updateDoctorDocumentDto doctorDocumentDto, int userId, string documentUrl);
        Task<IResponse<List<GetDoctorDocumentDto>>> GetDoctorDocuments(int userId,string lang, bool csDoc = false,int DoctorID=0);
        Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocument(int userId,string lang,bool csDoc=false);
        Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocument2(int userId,string lang, bool csDoc =false, int DoctorID = 0);
        Task<IResponse<OperationStatues>> DeleteDoctorDocument(int documentId);
        Task<IResponse<DoctorProfileStatusDto>> UpdateProfile(UpdateDoctorProfileDto  updateDoctorProfileDto, int userId,string imageUrl);
        Task<IResponse<DoctorProfileStatusDto>> UpdateDoctorProfile(UpdateDoctorProfileDto updateDoctorProfileDto, int userId, string imageUrl);

        Task<IResponse<GetDoctorClinicIdDto>> CreateDoctorHealthEntity(CreateHealthEntityDoctorDto createHealthEntityDoctorDto, int userId,string clinicLogo, HealthEntityTypeEnum healthEntityTypeEnum,bool IsCSUser);
        Task<IResponse<GetDoctorClinicIdDto>> CreateExtraInfoInDoctorHealthEntity(CreateExtraInfoInHealthEntityDto createExtraInfoInHealthEntityDto, int userId);
        Task<IResponse<GetHealthEntityDoctorDto>> UpdateDoctorHealthEntity(UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto, string clinicLogo, string lang, int UserID);

        //Task<IResponse<GetHealthEntityDoctorDto>> UpdateDoctorHealthEntity(UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto, string clinicLogo,int UserID);
        Task<IResponse<GetDoctorClinicIdDto>> UpdateDoctorHealthEntity2(UpdateDoctorClinicDto updateHealthEntityDoctorDto, string clinicLogo, int UserID);
         
        Task<IResponse<GetHealthEntityDoctorDto>> GetDoctorClinicById(int clinicId, string lang);
        Task<IResponse<GetHealthEntityGalleryDto>> CreateHealthEntityGallary(CreateHealthEntityGalleryDto createHealthEntityGalleryDto,string imageUrl, int userId);
        Task<IResponse<OperationStatues>> DeleteHealthEntityGallary(int healthEntityGallary,int userId,bool IsCSuser);
        Task<IResponse<List<GetHealthEntityGalleryDto>>> GetHealthEntityGallary(int clinicId);
        Task<IResponse<OperationStatues>> CreateDoctorClinicWorkingSchedual(CreateDoctorClinicWorkingSchedualDto createDoctorClinicWorkingSchedualDto,int userId,bool isCsUser=false);
        Task<IResponse<List<GetHealthEntityDoctorDto>>> GetDoctorClinics(int userId,string lang);
        Task<IResponse<List<GetDoctorClinicDtoWithDetails>>> GetDoctorClinicsWithDetails(int userId, string lang);

        Task<IResponse<List<GetHealthEntityDoctorWorkingSchedualDto>>> GetClinicSchedualByClinicId(int clinicId, string lang);
          Task<IResponse<OperationStatues>> CreateDoctorServicesWorkingSchedual(HealthEntityDoctorWorkingSchedualDto HealthEntityDoctorWorkingSchedualDto, int userId);
      //  Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByService(int userId,MedicalExaminationTypeEnum medicalExaminationTypeEnum,string lang);
        Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByService(int userId, int medicalExaminationTypeId, string lang);
       // Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorSchedualByServiceDayId(int userId, int dayId, MedicalExaminationTypeEnum medicalExaminationTypeEnum, string lang);
        Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorSchedualByServiceDayId(int userId, int dayId, int medicalExaminationTypeId, string lang);
        Task<IResponse<OperationStatues>> UpdateDoctorClinicSchedual(UpdateDoctorClinicWorkingSchedualDto updateDoctorClinicWorkingSchedualDto,int UserID);

        /// <summary>Hard-deletes a Doctor and every relation owned by them across the whole system
        /// (all hospitals/clinics, schedules, appointments, queue tickets, certificates, documents,
        /// sub-specialists, rates, contracts, videos, favorites, and the linked login account).
        /// Atomic: if any relation can't be removed (e.g. ERP/financial records not covered here
        /// still reference the doctor), nothing is deleted. See DoctorBLL for the exact scope.</summary>
        Task<IResponse<bool>> DeleteDoctorCompletelyAsync(int doctorId, int? hospitalId = null);
        
        Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorClinicSchedualByClinicId(int clinicId,int MedicalExaminationTypeId, string lang);

        Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorClinicSchedualByClinicDayId(int clinicId, int dayId,int MedicalExaminationTypeId,string BookDate, string lang, int? doctorId = null);
        Task<IResponse<DoctorProfileStatusDto>> UpdateDoctorCSProfile(UpdateDoctorCSProfileDto doctorCSProfileDto, string imageUrl);


        Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByServiceByCS(int doctorId, int medicalExaminationTypeId, string lang);
        Task<IResponse<HealthEntityOffer>> CreateClinicOffer(CreateHealthEntityOffersDTO createHealthEntityOffersDTO);
        Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorSchedualByServiceDayIdByCS(int doctorId, int dayId, int medicalExaminationTypeId, string lang);
        Task<IResponse<OperationStatues>> CreateDoctorServicesWorkingSchedualByCS(HealthEntityDoctorWorkingSchedualByCSDto HealthEntityDoctorWorkingSchedualByCsDto,int medicalExaminationTypeId);
        //public async Task<IResponse<GetDoctorDashboardDto>> GetDoctorDashboard(int userId, DateTime DateFrom, DateTime DateTo, string lang);
       // Task<IResponse<GetDoctorClinicIdDto>> CreateDoctorHealthEntity(CreateHealthEntityDoctorDto createHealthEntityDoctorDto,int UserID, HealthEntityTypeEnum healthEntityTypeEnum, string clinicLogo);
        Task<IResponse<DoctorProfileStatusDto>> CreateDoctorToPolyClinic(createProfileDto createProfileDto, int userId, string imageUrl, int? clinicId=0);
        Task<IResponse<List<GetDoctorDto>>> GetDoctorByClinicId(int clinicId,string lang, int?SpecID,bool IsApproved, string searchByDoctorName = null);
        Task<IResponse<OperationStatues>> DeleteClinic(int clinicId);
        Task<IResponse<OperationStatues>> DeleteHealthEntityWithRelations(int healthEntityId);
        Task<IResponse<OperationStatues>> DeleteDoctorWithRelations(int doctorId);
        Task<IResponse<List<GetDoctorDto>>>  GetDoctorswithOffers();

        // Task<IResponse<List<GetDoctorClinicDto>>> GetDoctorClinicssCs(int userId, string lang);

        Task<IResponse<GetScheduale>> GetSchedualeById(int SchedualeId);

        Task<IResponse<List<GetDoctorPopularDto>>> DoctorPopularAsync(DoctorPopularFilterDto filter, string lang);

        Task<IResponse<OperationStatues>> DeleteDoctorClinicSchedual(int schedualId,bool IsApproved ,int UserID);


        int? GetDoctorIdByUSerId(int userId);
        Task<IResponse<GetHealthEntityOfferGalleryDto>>  CreateHealthEntityOfeerGallary(HealthEntityOfferGalleryDto offerGalleryDto, string dbPath, int v);
        Task<IResponse<List<GetHealthEntityOffersDTO>>> GetHealthEntityOfeer(int userId, string lang,int doctorID);
        Task<IResponse<GetHealthEntityOffersDTO>> GetHealthEntityOfferByOfferId(int offerId);
        Task<IResponse<GetHealthEntityOffersDTO>> UpdateHealthEntityOfferByOfferId(UpdateHealthEntityOffer  updateHealthEntityOffer);
        Task<IResponse<List<GetHealthEntityOfferGalleryDto>>> GetHealthEntityOfferGallary(int offerId);
        Task<IResponse<OperationStatues>> DeleteOfferGallary(int offerGallary, int userId);
        List<GetDoctorWorkingSchedualDto> _getDoctorClinicSchedualByClinicId(int clinicId, int MedicalExaminationTypeId, string lang);
        Task<IResponse<OperationStatues>> CreateDoctorClinicWorkingSchedualPolyClinic(CreateDoctorClinicWorkingSchedualPolyClinicDto createDoctorClinicWorkingSchedualDto, int userId, bool isCsUser = false);
        Task<IResponse<List<GetHealthEntityDoctorWorkingSchedualDto>>> GetPolyClinicSchedualByClinicId(int clinicId, int doctorID, string lang);
        Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorPolyClinicSchedualByClinicDayId(int doctorID, int clinicId, int dayId, string bookDate, string lang);
         Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorPolyClinicSchedualByClinicId(int clinicId, int doctorID, string lang);
        Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocumentByDoctorID(int doctorId, string lang, bool csDoc = false);
        Task<IResponse<List<GetDoctorCertificateDto>>> GetDoctorCertificateByDoctorID(int DoctorID);
        Task<IResponse<GetDoctorCertificateDto>> CreateDoctorCertificatePolyclinic(CreateDoctorCertificatePolyclinicDto createDoctorCertificateDto,  string certificateUrl);
        Task<IResponse<List<GetDoctorClinicDto>>> GetFilteredPolyClinics(PolyClinicSearchDTO polyClinic, string lang);
        Task<PolyClinicResponse> GetNewFilteredPolyClinics(PolyClinicSearchDTO polyClinic, string lang);
        Task<IResponse<OperationStatues>> CreateDoctorClinicVideo(HealthEntityVideoDto videoDto, int UserID,string Filepath);
        Task<IResponse<List<GetHealthEntityVideoDto>>> GetHealthEntityVideo(int clinicID);
        Task<IResponse<GetDoctorCertificateDto>> CreateDoctorCertificateCS(CreateDoctorCertificateDto createDoctorCertificateDto, string certificateUrl,int DoctorID);
        Task<IResponse<OperationStatues>> CreateDoctorVideo(DoctorVideoDto videoDto, int UserID);
        Task<IResponse<List<GetDoctorVideoDto>>> GetDoctorVideo(int DoctorID);
        Task<IResponse<OperationStatues>> DeleteDoctorVideo(int VideoID);
        Task<IResponse<OperationStatues>> DeleteHealthEntityVideo(int healthEntityVideoID, int userId);

        Task<IResponse<List<GetDoctorVideoDto>>> GetPolyClinicDoctorsVideo(int PolyInfoID);
        Task<IResponse<OperationStatues>>  AnswerpatientQ(int id, int UserID, string answer, string language = "en");
        Task<IResponse<OperationStatues>> CancelQuestion(int userID, int QuestionID);
        Task<IResponse<List<DoctorShortDTO>>> GetAllDoctors_ShortData(string lang);
        Task<IResponse<List<DoctorClinicsShortDTO>>> GetDoctorClinics_ShortData(int DoctorID);
        Task<IResponse<PagedResultDto<DoctorCompleteProfileDto>>> GetDoctorsCompleteProfile(DoctorCompleteProfileSearchDto searchDto, string lang);
        Task<IResponse<object>> ImportDoctorsFromExcelAsync(Stream excelStream);
    }
}
