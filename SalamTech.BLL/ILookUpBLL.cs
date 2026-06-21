using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.ImportHealthEntity;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Status;
using SalamTech.DTO.AppVersion;
using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SalamTech.DTO.Ads;
using SalamTech.DTO.NationalVacations;
using SalamTech.DTO.DoctorVacations;
using SalamTech.DTO.MailRequest;
using SalamTech.BLL.Enums;
using SalamTech.DTO.QandA;
using SalamTech.DTO.SalamtakGate;
using SalamTech.DTO.Offers;
using SalamTech.DTO.Fawry;
using SalamTech.DTO.V_test;
using SalamTech.DTO.Blog;
using SalamTech.DTO.ImportHealthEntity;

namespace SalamTech.BLL
{
   

    public interface ILookUpBLL
    {
        Task<IResponse<List<GetDaysDto>>> GetDays(string lang);
        Task<IResponse<List<GetCountryDto>>> GetCountries(string lang);
        Task<IResponse<List<GetLegalDocumentTypeDto>>> GetLegalDocument(string lang);
        Task<IResponse<List<GetDurationMedicalExaminationDto>>> GetDurationMedicalExamination();
        Task<IResponse<List<GetOccupationDto>>> GetOccupation(string lang);
        Task<IResponse<List<GetStatusDto>>> GetStatus(string lang);
        Task<IResponse<List<GetMedicalExaminationTypeDto>>> GetMedicalExaminationType(string lang);
        Task<IResponse<List<GetAppVersion>>> GetAppversion(string lang);
        Task<IResponse<List<GetAdsDto>>> GetAds(string lang, bool DoctorApp, BlogType blogType);

        Task<IResponse<List<GetHomeAdsDto>>> GetVideosAds(string lang, int PageID, bool DoctorApp);
        Task<IResponse<List<GetNationalVacationsDto>>> GetNationalVacations(string lang);
        Task<IResponse<List<GetDoctorVacationsDto>>> GetDoctorVacations(int userId,int? ClinicID,string lang);
        Task<IResponse<List<GetDoctorVacationsDto>>> GetDoctorVacationsCs(int userId, int doctorId,int? ClinicID, string lang);

        Task<IResponse<GetDoctorVacationsDto>> CreateDoctorVacations(CreateDoctorVacationsDto createDoctorVacations, int userId);
        Task<IResponse<GetDoctorVacationsDto>> UpdatePatientAccount(UpdateDoctorVacationsDtto updateDoctorVacations, int userId);
        Task<IResponse<OperationStatues>> DeleteDoctorVacation(int vacationId,int UserID);
        Task<IResponse<GetSurveyDto>> CreateSurvey(CreateSurvey createSurvey);
        
        Task<IResponse<GetHighlightDto>> CreateDoctorHeiglight(CreateHighlightDto createHighlightDto ,string Image);
        Task<IResponse<List<GetHighlightDto>>> GetDoctorSpotLight();
        Task<IResponse<List<GetHighlightDto>>> GetDoctorHealthTopics();
        Task<IResponse<GetHighlightDto>> UpdateHighlight(UpdateHighlightDto updateHighlightDto ,string image);
        Task<IResponse<List<GetHighlightDto>>> GetAllSpotLightAndHealthTopics();
        Task<IResponse<object>> StartAudioMeeting(int AppointmentID);
        Task<IResponse<ContactUsDto>> CreateContact(CreateContactDto createContactDto);
        Task<IResponse<List<GetBlogDto>>> GetBlogs(SalamtakGateEnum salamtakGateEnum, string lang);
        Task<IResponse<GetBlogDto>> CreateBlog(CreateBlog createBlog, string Image);
        Task<IResponse<GetBlogDto>> UpdateBlog(int id,UpdateBlogDto updateBlog, string Image = null);
        Task<IResponse<bool>> DeleteBlog(int blogId);
        Task<IResponse<GetBlogDto>> GetBlogById(int blogId);

        // PostSection CRUD Operations
        Task<IResponse<PostSectionDto>> GetPostSectionById(int sectionId);
        Task<IResponse<List<PostSectionDto>>> GetPostSectionsByBlogId(int postId);
        Task<IResponse<PostSectionDto>> CreatePostSection(CreatePostSectionDto createPostSection, string? imagePath = null);
        Task<IResponse<PostSectionDto>> UpdatePostSection(int sectionId, UpdatePostSectionDto updatePostSection, string? imagePath = null);
        Task<IResponse<bool>> DeletePostSection(int sectionId);

        Task<IResponse<string>> GetAgoraAppID();
        Task<IResponse<GetQandADto>> CreateQandA(CreateQandADto createQandADto,int userId);
        Task<IResponse<List<GetQandADto>>> GetAllQandA(int? userID, string lang = "en");
        Task<IResponse<List<GetQandADto>>> GetAllQandAByPatientId(int userId, string lang);
        Task<IResponse<List<GetQandADto>>> GetAllQandAByDoctorId(int userId,int?DoctorID, string lang = "en");
        Task<IResponse<List<GetQandADto>>> GetAllQandABySpecID(int userId, string lang);
        Task<IResponse<bool>> UpdateQandAIsNoShow(int qAndAId);
        Task<IResponse<OperationStatues>> UpdateQandAIsNoShowByUser(int userId);
        Task<IResponse<List<GetSalamtakGateDto>>> GetSalamtakGate();
        //Task<IResponse<List<Offer_CategoriesDTO>>> GetOfferByParentID(int parentID);
        Task<IResponse<List<Offer_CategoriesMainDTO>>> GetOfferMainCategory(string lang);
        Task<IResponse<List<Offer_CategoriesSubDTO>>> GetOfferSubCategory(int parentID, string lang);
        Task<IResponse<FawrySettingsDTO>> GetDoctor_Fawry_Setting();
        Task<IResponse<FawrySettingsDTO>> GetPatient_Fawry_Setting();
        Task<IResponse<List<Offer_CategoriesMainDTO>>> GetMainOfferBySpecID(int SpecID, string lang);
        Task<IResponse<List<Offer_CategoriesMainDTO>>> GetMainOfferByUserSpecID(int userID, string lang);
        Task<IResponse<List<V_testDto>>> GetV_Test();
        Task<int> GetIdByTableAndNameAsync(TableEnum table, string name, string lang);

        Task<GetNameDto> GetNameInOtherLanguageAsync(TableEnum table, string name, string lang);
        Task<IResponse<List<GetHomeServiceDto>>> GetHomeService(string lang);
        Task<IResponse<ImportCountriesResultDto>> ImportCountriesFromExcelAsync(Stream excelStream);
        Task<IResponse<OperationStatues>> ImportHealthEntityDoctorData(
            string nationalId,
            string healthEntityNameAr,
            string cityName,
            string areaName,
            string address,
            string blockNo,
            string floorNo,
            string apartmentNo,
            string street,
            List<string> mobilePhones,
            string days,
            string startTimes,
            string endTimes,
            string bookingFees
        );
        Task<IResponse<OperationStatues>> UpdateDoctorByNationalId(UpdateDoctorByNationalIdDto input);
        Task<IResponse<OperationStatues>> UpdateDoctorByNationalId2(UpdateDoctorByNationalIdDto input);
        Task<bool> CheckIfSpecialistExistsAsync(string specialistName);
        Task<bool> DeleteDoctorSubSpecialistsByNationalIdAsync(string nationalId);
        Task<IResponse<UpdateHealthEntityNamesFromExcelResultDto>> UpdateHealthEntityNamesFromExcelAsync(Stream excelStream);
        Task<IResponse<ImportAreasFromExcelResultDto>> ImportAreasFromExcelAsync(Stream excelStream, int countryId = 1);
        Task<IResponse<UpdateSpecialistNamesFromExcelResultDto>> UpdateSpecialistNamesFromExcelAsync(Stream excelStream);

    }
}
