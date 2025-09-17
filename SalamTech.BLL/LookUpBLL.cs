using AutoMapper;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Status;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Localization;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.Blog;

using SalamTech.DTO.AppVersion;
using SalamTech.DTO.Ads;
using SalamTech.DTO.NationalVacations;
using SalamTech.DTO.DoctorVacations;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net;
using System.IO;
using SalamTech.DTO.MailRequest;
using SalamTech.BLL.Enums;
using SalamTech.DTO.QandA;
using SalamTech.DTO.SalamtakGate;
using System.Text.RegularExpressions;
using SalamTech.DTO.Offers;
using SalamTech.DTO.Fawry;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.V_test;
using SalamTech.DTO.Blog;

namespace SalamTech.BLL
{

    public class LookUpBLL : ILookUpBLL
    {
        private IRepository<Specialist> _SpecialistRepository;
        private readonly IRepository<Doctor_Videos> _doctor_Videos;
        private readonly IRepository<V_test> _v_testRepository; 
        private readonly IRepository<HomeService> _HomeService;
        private readonly IRepository<PostBlog> _postBlogRepository;
        private readonly IRepository<PostSection> _postSectionRepository;
        private readonly IRepository<Blog> _blogRepository;
        private IRepository<Day> _dayRepository;
        private IRepository<SalamtakGate> _salamtakGateRepository;
        private IRepository<HealthEntity> _healthEntityRepository;
        private IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private IRepository<Country> _countryRepository;
        private IRepository<Doctor> _doctorRepository;
        private IRepository<Offer_Categories> _offerRepository;
        private IRepository<Patient> _patientRepository;
        private IRepository<LegalDocumentType> _legalDocumentTypeRepository;
        private IRepository<DurationMedicalExamination> _durationMedicalExaminationRepository;
        private IRepository<Occupation> _occupationRepository;
        private IRepository<Status> _statusRepository;
        private IRepository<AppVersion> _appVersionReposirory;
        private IRepository<Ads> _adsReposirory;
        private IRepository<Ad_Images> _adsIReposirory;
        private IRepository<Ad_Periods> _adsPReposirory;
        private IRepository<DoctorVacations> _doctorVacationsReposirory;
        private IRepository<MedicalExaminationType> _medicalExaminationTypeRepository;
        private IRepository<NationalVacations> _nationalVacationsRepository;
        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private IRepository<PatientAppointment> _PatientAppointmentRepository;
        private IRepository<Survey> _SurveyRepository;
        private IRepository<User> _UserRepository;
        private IRepository<QandA> _QandARepository;
        private readonly INotificationService _notificationSrv;
        private IRepository<Highlights_Reference> _highlightRefRepository;
        private IRepository<Blog_Links> _Blog_LinksRefRepository;
        private readonly Fawry_SettingP _fawry_SettingP;
        private readonly Fawry_SettingD _fawry_SettingD;
        private IRepository<Highlights> _highlightRepository;

        private IRepository<ContactUs> _contactUsRepository;
        private readonly Agoura_Setting _agoura_Setting;

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private IRepository<User> _userRepository;
        private IRepository<ChangeLog> _changeLogRepository;
        private IRepository<HealthEntity_Offers> _healthEntity_OffersRepository;
        private IRepository<ChangeLog_Details> _ChangeLog_DetailsRepository;
        private IRepository<Insurance_Companies> _insurance_CompaniesRepository;
        private IRepository<HealthEntity_InsuranceCompanies> _healthEntity_InsuranceCompaniesRepository;
        private IRepository<HealthEntityOffer_Images> _healthEntityOffer_ImagesRepository;
        private IRepository<Specialist> _specialistRepository;
        private IRepository<SeniorityLevel> _seniorityLevelRepository;
        private IRepository<Area> _areaRepository;
        private IRepository<City> _cityRepository;
        private IRepository<Service> _serviceRepository;
        private IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private IRepository<HealthEntityGallery> _healthEntityGalleryRepository;
        private IRepository<features> _featuresRepository;
        private IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private IRepository<DoctorCertificate> _doctorCertificateRepository;
        private IRepository<DoctorDocument> _doctorDocumentRepository;
        private IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private IRepository<HealthEntityService> _healthEntityServiceRepository;

        private IRepository<HealthEntityVideos> _healthEntityVideosRepository;
        private IRepository<QandA_Answers> _qandA_AnswersRepository;
        private IRepository<Doctor_Videos> _doctor_VideosRepository;
       
        IDoctorBLL _doctorBLL;
        public LookUpBLL(IRepository<Day> dayRepository,
            IRepository<Country> countryRepository,
            IRepository<SalamtakGate> salamtakGateRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<Patient> patientRepository,
            IRepository<LegalDocumentType> legalDocumentTypeRepository,
               IRepository<HealthEntityDoctor> HealthEntityDoctorRepository,
            IRepository<NationalVacations> nationalVacationsRepository,
            IMapper mapper, IUnitOfWork unitOfWork, IRepository<DurationMedicalExamination> durationMedicalExaminationRepository,
            IRepository<Occupation> occupationRepository, IRepository<Status> statusRepository, IRepository<Ads> adsRepository,
            IRepository<DoctorVacations> doctorVacationsRepository,
            IRepository<MedicalExaminationType> medicalExaminationTypeRepository, IRepository<AppVersion> appVersionRepository
            , IRepository<Ad_Images> adsIReposirory, IRepository<Ad_Periods> adsPReposirory, IDoctorBLL doctorBLL
            , IRepository<PatientAppointment> patientAppointmentRepository
            , IRepository<Survey> surveyRepository
            , IRepository<User> UserRepository
            , IRepository<QandA> QandARepository
            , IRepository<Highlights> highlightsRepository
            , IRepository<ContactUs> contactUsRepository
            , IRepository<Blog> blogRepository
            , IRepository<Highlights_Reference> highlightRefRepository
            , IRepository<Blog_Links> Blog_LinksRefRepository
            , IRepository<Offer_Categories> offerRepository
            , IOptions<Agoura_Setting> agoura_Setting
            , INotificationService notificationSrv,
            IOptions<Fawry_SettingP> fawry_SettingP,
            IOptions<Fawry_SettingD> fawry_SettingD,
                        IRepository<HealthEntityGallery> healthEntityGalleryRepository,
                         IRepository<features> featuresRepository,
         IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<HealthEntityService> healthEntityServiceRepository,
              IRepository<SeniorityLevel> seniorityLevelRepository,
              IRepository<HealthEntity> healthEntityRepository,
         IRepository<Area> areaRepository,
         IRepository<City> cityRepository,
      IRepository<ChangeLog> changeLogRepository,
            IRepository<ChangeLog_Details> changeLog_DetailsRepository,
              IRepository<DoctorDocument> doctorDocumentRepository
            , IRepository<DoctorCertificate> doctorCertificateRepository,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository,
            IRepository<Specialist> specialistRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
             IRepository<Specialist> SpecialistRepository,
         IRepository<Service> serviceRepository,
          IRepository<HealthEntityVideos> healthEntityVideosRepository,
         IRepository<Doctor_Videos> doctor_VideosRepository,
         IRepository<QandA_Answers> qandA_AnswersRepository,
         IRepository<Doctor_Videos> doctor_Videos,
         IRepository<V_test> v_testRepository,
         IRepository<HomeService> homeService,
         IRepository<PostBlog> postBlogRepository,
         IRepository<PostSection> postSectionRepository
         
            )
        {
            _appVersionReposirory = appVersionRepository;
            _dayRepository = dayRepository;
            _salamtakGateRepository = salamtakGateRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _countryRepository = countryRepository;
            _legalDocumentTypeRepository = legalDocumentTypeRepository;
            _durationMedicalExaminationRepository = durationMedicalExaminationRepository;
            _occupationRepository = occupationRepository;
            _statusRepository = statusRepository;
            _medicalExaminationTypeRepository = medicalExaminationTypeRepository;
            _adsReposirory = adsRepository;
            _adsIReposirory = adsIReposirory;
            _adsPReposirory = adsPReposirory;
            _nationalVacationsRepository = nationalVacationsRepository;
            _doctorVacationsReposirory = doctorVacationsRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _healthEntityDoctorRepository = HealthEntityDoctorRepository;
            _doctorBLL = doctorBLL;
            _PatientAppointmentRepository = patientAppointmentRepository;
            _SurveyRepository = surveyRepository;
            _UserRepository = UserRepository;
            _QandARepository = QandARepository;
            _highlightRepository = highlightsRepository;
            _contactUsRepository = contactUsRepository;
            _blogRepository = blogRepository;
            _highlightRefRepository = highlightRefRepository;
            _agoura_Setting = agoura_Setting.Value;
            _notificationSrv = notificationSrv;
            _Blog_LinksRefRepository = Blog_LinksRefRepository;
            _offerRepository = offerRepository;
            _fawry_SettingP = fawry_SettingP.Value;
            _fawry_SettingD = fawry_SettingD.Value;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _seniorityLevelRepository = seniorityLevelRepository;
            _healthEntityRepository = healthEntityRepository;
            _areaRepository = areaRepository;
            _cityRepository = cityRepository;
            _countryRepository = countryRepository;
            _serviceRepository = serviceRepository;
            _notificationSrv = notificationSrv;
            _doctorDocumentRepository = doctorDocumentRepository;
            _doctorCertificateRepository = doctorCertificateRepository;
            _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
            _specialistRepository = specialistRepository;
            _changeLogRepository = changeLogRepository;
            _ChangeLog_DetailsRepository = changeLog_DetailsRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _healthEntityGalleryRepository = healthEntityGalleryRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
            _featuresRepository = featuresRepository;
            _specialistRepository = specialistRepository;
            _qandA_AnswersRepository = qandA_AnswersRepository;
            _doctor_Videos = doctor_Videos;
            _v_testRepository = v_testRepository; 
            _HomeService = homeService;
            _postBlogRepository = postBlogRepository;
            _postSectionRepository = postSectionRepository;
        }
        public async Task<IResponse<List<GetDaysDto>>> GetDays(string lang)
        {

            var response = new Response<List<GetDaysDto>>();

            var days = await _dayRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetDaysDto>>(days, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<List<GetCountryDto>>> GetCountries(string lang)
        {

            var response = new Response<List<GetCountryDto>>();
            var countries = await _countryRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetCountryDto>>(countries, opts => opts.Items["Lang"] = lang).OrderBy(a => a.Name).ToList();
            return response;
        }


        public async Task<IResponse<List<GetLegalDocumentTypeDto>>> GetLegalDocument(string lang)
        {
            var response = new Response<List<GetLegalDocumentTypeDto>>();

            var countries = await _legalDocumentTypeRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetLegalDocumentTypeDto>>(countries, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<List<GetDurationMedicalExaminationDto>>> GetDurationMedicalExamination()
        {

            var response = new Response<List<GetDurationMedicalExaminationDto>>();

            var durationMedicalExamination = await _durationMedicalExaminationRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetDurationMedicalExaminationDto>>(durationMedicalExamination);
            return response;
        }

        public async Task<IResponse<List<GetOccupationDto>>> GetOccupation(string lang)
        {
            var response = new Response<List<GetOccupationDto>>();

            var occupations = await _occupationRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetOccupationDto>>(occupations, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<object>> StartAudioMeeting(int AppointmentID)
        {
            string customerKey = "bb41fb93be7044a48ec7af3bd29fada8";
            // Customer secret
            string customerSecret = "3027cd28594c4da592c4571e3ffdd3ba";
            // Concatenate customer key and customer secret and use base64 to encode the concatenated string
            string plainCredential = customerKey + ":" + customerSecret;

            // Encode with base64
            var plainTextBytes = Encoding.UTF8.GetBytes(plainCredential);
            string encodedCredential = Convert.ToBase64String(plainTextBytes);
            // Create authorization header
            string authorizationHeader = "Authorization: Basic " + encodedCredential;

            // Create request object
            WebRequest request = WebRequest.Create("https://api.agora.io/dev/v1/projects");
            request.Method = "GET";

            // Add authorization header
            request.Headers.Add(authorizationHeader);
            request.ContentType = "application/json";

            WebResponse response = request.GetResponse();
            Console.WriteLine(((HttpWebResponse)response).StatusDescription);

            using (Stream dataStream = response.GetResponseStream())
            {
                StreamReader reader = new StreamReader(dataStream);
                string responseFromServer = reader.ReadToEnd();
                Console.WriteLine(responseFromServer);
            }

            response.Close();
            return null;
        }


        public async Task<IResponse<List<GetStatusDto>>> GetStatus(string lang)
        {
            var response = new Response<List<GetStatusDto>>();
            try
            {
                var status = await _statusRepository.GetAllListAsync();
                response.Data = _mapper.Map<List<GetStatusDto>>(status, opts => opts.Items["Lang"] = lang);

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetMedicalExaminationTypeDto>>> GetMedicalExaminationType(string lang)
        {
            var response = new Response<List<GetMedicalExaminationTypeDto>>();

            var medicalExaminationTypes = await _medicalExaminationTypeRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetMedicalExaminationTypeDto>>(medicalExaminationTypes, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<List<GetAppVersion>>> GetAppversion(string lang)
        {
            //var response = new Response<List<GetAppVersion>>();
            //try
            //{
            //    var version = await _appVersionReposirory.GetAllListAsync();
            //    response.Data = _mapper.Map<List<GetAppVersion>>(version, opts => opts.Items["Lang"] = lang);

            //}
            //catch (Exception ex)
            //{
            //    response.Success = false;
            //    response.MessageCode = 500;
            //    response.Message = ErrorMessage.InternalServerError;
            //}
            //return response;
            var response = new Response<List<GetAppVersion>>();

            var appVersion = _appVersionReposirory.GetAll().OrderByDescending(p => p.ID).FirstOrDefault();
            response.Data = _mapper.Map<List<GetAppVersion>>(appVersion, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<List<GetAdsDto>>> GetAds(string lang, bool DoctorApp, BlogType blogType)
        {
            var response = new Response<List<GetAdsDto>>();

            var ads = _adsReposirory.GetAll().Where(a => a.Ad_Periods.Any(s => s.StartDate <= DateTime.Now && s.EndDate >= DateTime.Now)
           && a.Deleted == false && a.IsDoctor == DoctorApp && a.TypeID == (int)blogType
            );

            if (ads.Count() > 0)
            {

                var dtoS = _mapper.Map<List<GetAdsDto>>(ads, opts => opts.Items["Lang"] = lang);


                //foreach (var item in dtoS)
                //{
                //    item.getAd_PeriodDtos = new List<GetAd_periodDto>();

                //    var adsP = _adsPReposirory.GetAll().
                //        Where(a => a.AdsId == item.Id).ToList();
                //    var dtoSP = _mapper.Map<List<GetAd_periodDto>>(adsP, opts => opts.Items["Lang"] = lang);
                //    item.getAd_PeriodDtos.AddRange(dtoSP);

                //}
                foreach (var item in dtoS)
                {
                    item.getAd_ImagesDtos = new List<GetAd_ImagesDto>();
                    var adsI = _adsIReposirory.GetAll().
                        Where(a => a.AdsId == item.Id).ToList();
                    var dtoSI = _mapper.Map<List<GetAd_ImagesDto>>(adsI, opts => opts.Items["Lang"] = lang);
                    item.getAd_ImagesDtos.AddRange(dtoSI);

                }

                response.Data = dtoS;
                return response;
            }
            else
            {
                //var Defaultads = _adsReposirory.GetAll().Where(s => s.ExpireDate == null && s.IsDoctor == DoctorApp && s.PageID == PageID);
                //var data = Defaultads.FirstOrDefault();
                //var dto = _mapper.Map<GetAdsDto>(data, opts => opts.Items["Lang"] = lang);

                //    List<string> Images = new List<string>();
                //    if (data.Img1 != null)
                //        Images.Add(data.Img1);
                //    if (data.Img2 != null)
                //        Images.Add(data.Img2);
                //    if (data.Img3 != null)
                //        Images.Add(data.Img3);
                //    if (data.Img4 != null)
                //        Images.Add(data.Img4);
                //    if (data.Img5 != null)
                //        Images.Add(data.Img5);

                //    if (dto != null)
                //        dto.Images = Images;


                //var list = new List<GetAdsDto>();
                //list.Add(dto);
                //response.Data = list;
                return response;
            }


        }

        public async Task<IResponse<List<GetHomeAdsDto>>> GetVideosAds(string lang, int PageID, bool DoctorApp)
        {
            var response = new Response<List<GetHomeAdsDto>>();

            var ads = _adsReposirory.GetAll().Where(a => a.Ad_Periods.Any(s => s.StartDate <= DateTime.Now && s.EndDate >= DateTime.Now)
           && a.Deleted == false && a.IsDoctor == true && a.PageID == PageID
            );

            List<GetHomeAdsDto> dtos = new List<GetHomeAdsDto>();
            if (ads.Count() > 0)
            {
                foreach (var item in ads)
                {
                    if (item.IsVideo)
                    {
                        GetHomeAdsDto dto = new GetHomeAdsDto();
                        dto.IsVideo = item.IsVideo;
                        dto.VideoLink = item.VideoLink;
                        dtos.Add(dto);
                    }
                    else
                    {
                        foreach (var img in item.Ad_Images)
                        {
                            GetHomeAdsDto dto = new GetHomeAdsDto();
                            dto.IsVideo = item.IsVideo;
                            dto.VideoLink = img.ImageURL;
                            dtos.Add(dto);
                        }
                    }
                }

                // var dtoS = _mapper.Map<List<GetHomeAdsDto>>(ads, opts => opts.Items["Lang"] = lang)
                response.Data = dtos;
                return response;
            }
            else
            {

                return response;
            }
        }

        public async Task<IResponse<List<GetNationalVacationsDto>>> GetNationalVacations(string lang)
        {
            var response = new Response<List<GetNationalVacationsDto>>();

            var countries = _nationalVacationsRepository.GetAll().ToList();
            response.Data = _mapper.Map<List<GetNationalVacationsDto>>(countries, opts => opts.Items["Lang"] = lang);
            return response;
        }
        public async Task<IResponse<string>> GetAgoraAppID()
        {
            var response = new Response<string>();
            try
            {
                string AppId = _agoura_Setting.AppID;
                if (string.IsNullOrWhiteSpace(AppId))
                {
                    response.Success = false;
                }
                else
                {
                    response.Success = true;
                    response.Data = AppId;
                }

            }
            catch (Exception)
            {
                response.Success = false;
            }
            return response;
        }
        public async Task<IResponse<List<GetDoctorVacationsDto>>> GetDoctorVacations(int userId, int? ClinicID, string lang)
        {
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetDoctorVacationsDto>>();

            var Vacations = _doctorVacationsReposirory.GetAll().Where(s => s.DoctorID == doctorId && (s.ClinicID == null || s.ClinicID == 0 || s.ClinicID == ClinicID));

            var VacationDTO = _mapper.Map<List<GetDoctorVacationsDto>>(Vacations);


            var doctorClinics = _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(doc => doc.HealthEntity).ToList();



            foreach (var item in VacationDTO)
            {
                if (item.ClinicID.HasValue && item.ClinicID.Value != 0)
                {
                    var clinic = doctorClinics.Where(a => a.Id == item.ClinicID.Value).FirstOrDefault();
                    if (clinic != null)
                        item.ClinicName = clinic.Name;
                    if (lang == "en")
                    {
                        item.AreaName = clinic.Area.Name;
                    }
                    else
                    {
                        item.AreaName = clinic.Area.NameAr;
                    }

                }
                else
                {
                    if (lang == "en")
                    {
                        item.ClinicName = "All Clinics";
                        item.AreaName = "All Areas";
                    }
                    else
                    {
                        item.ClinicName = "جميع العيادات";
                        item.AreaName = "جميع المناطق";

                    }
                }

            }
            response.Data = VacationDTO;
            return response;
        }
        public async Task<IResponse<List<GetDoctorVacationsDto>>> GetDoctorVacationsCs(int userId, int doctorId, int? ClinicID, string lang)
        {
            // var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetDoctorVacationsDto>>();

            var Vacations = _doctorVacationsReposirory.GetAll().Where(s => s.DoctorID == doctorId && (ClinicID == null || ClinicID == 0 || s.ClinicID == ClinicID));

            var VacationDTO = _mapper.Map<List<GetDoctorVacationsDto>>(Vacations);


            var doctorClinics = _healthEntityDoctorRepository.Where(doc => doc.DoctorId == doctorId).Select(doc => doc.HealthEntity).ToList();



            foreach (var item in VacationDTO)
            {
                if (item.ClinicID.HasValue && item.ClinicID.Value != 0)
                {
                    var clinic = doctorClinics.Where(a => a.Id == item.ClinicID.Value).FirstOrDefault();
                    if (clinic != null)
                        item.ClinicName = clinic.Name;
                    if (lang == "en")
                    {
                        item.AreaName = clinic.Area.Name;
                    }
                    else
                    {
                        item.AreaName = clinic.Area.NameAr;
                    }

                }
                else
                {
                    if (lang == "en")
                    {
                        item.ClinicName = "All Clinics";
                        item.AreaName = "All Areas";
                    }
                    else
                    {
                        item.ClinicName = "جميع العيادات";
                        item.AreaName = "جميع المناطق";

                    }
                }

            }
            response.Data = VacationDTO;
            return response;
        }

        public async Task<IResponse<GetDoctorVacationsDto>> CreateDoctorVacations(CreateDoctorVacationsDto createDoctorVacations, int userId)
        {
            var doctorId = 0;
            var user = _UserRepository.GetById(userId);
            if (user.UserTypeId == 1)
            {
                doctorId = createDoctorVacations.DoctorID;
            }
            else
            {
                doctorId = _doctorBLL.GetDoctorIdByUSerId(userId).Value;
            }
            var response = new Response<GetDoctorVacationsDto>();
            DateTime dateF = createDoctorVacations.FromDate.Date;
            DateTime dateT = new DateTime(createDoctorVacations.ToDate.Year, createDoctorVacations.ToDate.Month, createDoctorVacations.ToDate.Day
                , 11, 59, 59
                );

            var existVac = new List<DoctorVacations>();
            if (createDoctorVacations.ClinicID == null || createDoctorVacations.ClinicID.Value == 0)
            {

                existVac = _doctorVacationsReposirory.Where(sa => sa.FromDate <= createDoctorVacations.ToDate && createDoctorVacations.FromDate <= sa.FromDate
               && sa.DoctorID == doctorId).ToList();
            }
            else
            {
                existVac = _doctorVacationsReposirory.Where(sa => sa.FromDate <= createDoctorVacations.ToDate && createDoctorVacations.FromDate <= sa.FromDate
              && sa.DoctorID == doctorId && (sa.ClinicID == createDoctorVacations.ClinicID || sa.ClinicID == null)).ToList();
            }
            //   (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
            //(sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
            // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom < TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
            // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
            // (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
            //(sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeTo))

            //     )

            if (existVac.Count > 0)
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = "Vacation overlap";
                return response;
            }
            var appointments = _PatientAppointmentRepository.Where(a => a.DoctorId == doctorId && a.AppointmentDate >= dateF
            && a.AppointmentDate <= dateT && a.IsCancel == false && a.IsNoShow == false && a.IsCompleted == false).ToList();
            if (createDoctorVacations.ClinicID == null || createDoctorVacations.ClinicID == 0)
            {

            }
            else
            {
                appointments = appointments.Where(a => a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == createDoctorVacations.ClinicID).ToList();
            }
            try
            {
                ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                if (appointments.Count() > 0)
                {
                    //var app= _PatientAppointmentRepository.Where(a => a.AppointmentDate <= dateF && a.AppointmentDate > dateF.AddHours(-1));
                    //var app = appointments.Where(a => a.AppointmentDate.AddHours(-1) > dateT.AddHours(3) && a.AppointmentDate.AddHours(-1) < dateT.AddHours(1)
                    //&& a.AppointmentDate < dateF.AddHours(3) && a.AppointmentDate < dateF.AddHours(1));

                    //if (app.Count() > 0)
                    //{
                    //    string err = "";
                    //    foreach (var item in app)
                    //    {
                    //        err += item.AppointmentDate.ToString("yyyy-MM-dd HH:mm");
                    //    }
                    //    _unitOfWork.Dispose();
                    //    response.Success = true;
                    //    response.MessageCode = 204;
                    //    response.Message = ErrorMessage.AppointmentExist + err + " Date " + DateTime.Now.AddHours(3);
                    //}
                    //else
                    //{
                    if (!createDoctorVacations.IsApproved)
                    {
                        _unitOfWork.Dispose();
                        response.Success = true;
                        response.MessageCode = 206;
                        response.Message = ErrorMessage.AppointmentExist;
                    }
                    else
                    {
                        var outputEntity = await _doctorVacationsReposirory.AddAsync(_mapper.Map<DoctorVacations>(createDoctorVacations));
                        outputEntity.Entity.DoctorID = (int)doctorId;
                        outputEntity.Entity.CreateDate = DateTime.Now.AddHours(3);
                        if (createDoctorVacations.ClinicID == 0)
                        {
                            outputEntity.Entity.ClinicID = null;

                        }
                        string title = " الغاء الحجز";
                        foreach (var appointment in appointments)
                        {
                            var app1 = _PatientAppointmentRepository.Where(a => a.Id == appointment.Id).FirstOrDefault();
                            var he = app1.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
                            var adress = he.City.NameAr + " - " + he.Area.NameAr + "- ";
                            if (he.Address != null)

                                adress += " الشارع " + he.Street + " ";
                            if (he.BlockNo != null)
                                adress += " رقم البلوك " + he.BlockNo + " ";
                            if (he.FloorNo != null)
                                adress += " رقم الدور " + he.FloorNo + " ";
                            if (he.ApartmentNo != null)
                                adress += " رقم الشقة " + he.ApartmentNo + " ";
                            app1.IsCancel = true;
                            var Puser = _patientRepository.Where(a => a.Id == appointment.PatientId).FirstOrDefault().User;
                            var fcm = Puser.FCM;
                            var AppointmentDTO = _mapper.Map<GetBookingInformationDetails>(appointment);
                            if (user.UserTypeId == 2)
                                bll.CreateCreticalLog(AppointmentDTO, null, EnumChange.CancelAppointment, appointment.Id, userId, "", "", 0);

                            if (fcm != null && fcm.Length > 10)
                            {
                                StringBuilder body = new StringBuilder();
                                body.Append(" نأسف علي الازعاج  ");
                                body.AppendLine();
                                body.Append("لقد تم الغاء حجزك مع الطبيب  ");
                                body.AppendLine();

                                body.Append(appointment.Doctor.FullNameAr);
                                body.AppendLine();
                                body.Append(" تاريخ الموعد : ");
                                body.Append(appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                                body.AppendLine();
                                body.Append(" العنوان ");
                                body.Append(adress);
                                body.AppendLine();
                                body.Append(" برجاء اعادة الحجز ");



                                await _notificationSrv.Sendreminder(title, body.ToString(), fcm, user.Id);

                            }
                        }
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetDoctorVacationsDto>(outputEntity.Entity);
                    }

                }
                else
                {
                    var outputEntity = await _doctorVacationsReposirory.AddAsync(_mapper.Map<DoctorVacations>(createDoctorVacations));
                    outputEntity.Entity.DoctorID = (int)doctorId;
                    outputEntity.Entity.CreateDate = DateTime.Now.AddHours(3);
                    if (createDoctorVacations.ClinicID == 0)
                    {
                        outputEntity.Entity.ClinicID = null;

                    }
                    _unitOfWork.Commit();




                    if (user.UserTypeId == 2)
                        bll.CreateCreticalLog(createDoctorVacations, null, EnumChange.Vacation, doctorId, userId, "", "", 0);

                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;

            }
            return response;
        }

        public async Task<IResponse<GetDoctorVacationsDto>> UpdatePatientAccount(UpdateDoctorVacationsDtto updateDoctorVacations, int userId)
        {
            var doctorId = 0;
            var user = _UserRepository.GetById(userId);
            var Oldvacation = await _doctorVacationsReposirory.GetByIdAsync(updateDoctorVacations.id);

            doctorId = Oldvacation.DoctorID;

            var response = new Response<GetDoctorVacationsDto>();
            DateTime dateF = updateDoctorVacations.FromDate.Date;
            DateTime dateT = new DateTime(updateDoctorVacations.ToDate.Year, updateDoctorVacations.ToDate.Month, updateDoctorVacations.ToDate.Day
                , 11, 59, 59
                );
            var appointments = _PatientAppointmentRepository.Where(a => a.DoctorId == doctorId && a.AppointmentDate >= dateF && a.AppointmentDate <= dateT && a.IsCancel == false);
            if (updateDoctorVacations.ClinicID == null || updateDoctorVacations.ClinicID == 0)
            {

            }
            else
            {
                appointments = appointments.Where(a => a.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == updateDoctorVacations.ClinicID);
            }
            try
            {
                if (appointments.Count() > 0)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.AppointmentExist;
                }
                else
                {


                    if (user.UserTypeId == 2)
                    {
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                        bll.CreateCreticalLog(updateDoctorVacations, Oldvacation, EnumChange.Vacation, Oldvacation.DoctorID, userId, "", "", 0);
                    }
                    var vacation = await _doctorVacationsReposirory.GetByIdAsync(updateDoctorVacations.id);
                    var vacdate = vacation.CreateDate;
                    vacation = _mapper.Map(updateDoctorVacations, vacation);
                    vacation.DoctorID = (int)doctorId;
                    vacation.CreateDate = vacdate;
                    if (updateDoctorVacations.ClinicID == 0)
                    {
                        vacation.ClinicID = null;
                    }
                    var vac = _mapper.Map<GetDoctorVacationsDto>(vacation);
                    response.Data = vac; _unitOfWork.Commit();
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }


            return response;
        }

        public async Task<IResponse<OperationStatues>> DeleteDoctorVacation(int vacationId, int UserID)
        {
            var user = _UserRepository.GetById(UserID);
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _doctorVacationsReposirory.GetByIdAsync(vacationId);
                var doc = _doctorRepository.GetById(outputEntity.DoctorID);
                if (user.UserTypeId == 2)
                {
                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                    bll.CreateCreticalLog(outputEntity, null, EnumChange.Vacation, outputEntity.DoctorID, doc.UserId, "", "", 0);
                }
                _doctorVacationsReposirory.Delete(outputEntity);
                _unitOfWork.Commit();

            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetSurveyDto>> CreateSurvey(CreateSurvey createSurvey)
        {

            var response = new Response<GetSurveyDto>();
            var outputEntity = await _SurveyRepository.AddAsync(_mapper.Map<Survey>(createSurvey));
            _unitOfWork.Commit();
            response.Data = _mapper.Map<GetSurveyDto>(outputEntity.Entity);
            return response;

        }


        public async Task<IResponse<GetHighlightDto>> CreateDoctorHeiglight(CreateHighlightDto createHighlightDto, string image)
        {

            var response = new Response<GetHighlightDto>();
            try
            {
                var highlight = _mapper.Map<Highlights>(createHighlightDto);
                highlight.ImageURL = image;
                highlight.CreatedDate = DateTime.Now;
                createHighlightDto.inactive = false;
                var outputEntity = await _highlightRepository.AddAsync(highlight);

                _unitOfWork.Commit();
                foreach (var item in createHighlightDto.ReferenceLink)
                {
                    Highlights_Reference highlights_Reference = new Highlights_Reference();
                    highlights_Reference.Highlight_ID = highlight.id;
                    highlights_Reference.referenceLink = item;
                    _highlightRefRepository.Add(highlights_Reference);
                }
                _unitOfWork.Commit();
                var data = _mapper.Map<GetHighlightDto>(outputEntity.Entity);
                response.Data = data;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }
        public async Task<IResponse<List<GetHighlightDto>>> GetDoctorSpotLight()
        {
            var response = new Response<List<GetHighlightDto>>();

            var SpotLight = _highlightRepository.GetAll().Where(s => s.IsHighlight == true && s.inactive == false).ToList();
            var data = _mapper.Map<List<GetHighlightDto>>(SpotLight);
            var References = _highlightRefRepository.GetAll();
            foreach (var item in data)
            {
                item.ReferenceLink = References.Where(a => a.Highlight_ID == item.id).Select(a => a.referenceLink).ToList();
            }
            response.Data = data;
            return response;
        }
        public async Task<IResponse<List<GetHighlightDto>>> GetDoctorHealthTopics()
        {
            var response = new Response<List<GetHighlightDto>>();

            var HealthTopics = _highlightRepository.GetAll().Where(s => s.IsHighlight == false && s.inactive == false).ToList();
            var data = _mapper.Map<List<GetHighlightDto>>(HealthTopics);
            var References = _highlightRefRepository.GetAll();
            foreach (var item in data)
            {
                item.ReferenceLink = References.Where(a => a.Highlight_ID == item.id).Select(a => a.referenceLink).ToList();
            }
            response.Data = data;
            return response;
        }
        public async Task<IResponse<List<GetHighlightDto>>> GetAllSpotLightAndHealthTopics()
        {
            var response = new Response<List<GetHighlightDto>>();

            var HealthTopics = _highlightRepository.GetAll().ToList();
            var data = _mapper.Map<List<GetHighlightDto>>(HealthTopics);
            var References = _highlightRefRepository.GetAll();
            foreach (var item in data)
            {
                item.ReferenceLink = References.Where(a => a.Highlight_ID == item.id).Select(a => a.referenceLink).ToList();
            }
            response.Data = data;
            return response;
        }
        public async Task<IResponse<GetHighlightDto>> UpdateHighlight(UpdateHighlightDto updateHighlightDto, string image)
        {
            var response = new Response<GetHighlightDto>();

            try
            {

                var highlight = await _highlightRepository.GetByIdAsync(updateHighlightDto.Id);
                if (!string.IsNullOrEmpty(image))
                {
                    highlight.ImageURL
                     = image;
                }
                highlight = _mapper.Map(updateHighlightDto, highlight);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetHighlightDto>(highlight);
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<ContactUsDto>> CreateContact(CreateContactDto createContactDto)
        {

            var response = new Response<ContactUsDto>();
            try
            {
                var mail = _mapper.Map<ContactUs>(createContactDto);
                var outputEntity = await _contactUsRepository.AddAsync(mail);

                _unitOfWork.Commit();
                var data = _mapper.Map<ContactUsDto>(outputEntity.Entity);
                response.Data = data;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<List<GetBlogDto>>> GetBlogs(SalamtakGateEnum salamtakGateEnum, string lang)
        {
            var response = new Response<List<GetBlogDto>>();
            try
            {
                var blogs = _blogRepository.GetAll().Where(a => a.inactive == false && a.TypeID == (int)salamtakGateEnum).ToList();
                var dto = _mapper.Map<List<GetBlogDto>>(blogs);
                //var regex = new Regex("[!@#$%\^&*\(\)-+=\/\\\{\}\[\]\|:;\"'<>,.\?\~`;]");

                //var result = regex.Replace("Some!D#Text_With%Special$Character", string.Empty);

                foreach (var item in dto)
                {
                    item.Description = Regex.Replace(item.Description, @"[^\u0600-\u06FF]+ ", " ").Replace("\n", "").Replace("\r", "").Replace("\u000b", "");

                    item.Links = _Blog_LinksRefRepository.Where(a => a.BlogID == item.id).Select(a => a.refLink).ToList();
                }
                var docVideos = _doctor_Videos.GetAll();
                foreach (var item in docVideos)
                {
                    GetBlogDto blog = new GetBlogDto() { id = item.Id, Description = "", TypeID = 4, inactive = false, Title = "", image = item.VideoURL, Links = new List<string>() { item.VideoURL }, isVideo = true };
                    dto.Add(blog);
                }
                response.Data = dto;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetBlogDto>> GetBlogById(int blogId)
        {
            var response = new Response<GetBlogDto>();
            try
            {
                var blog = await _blogRepository.GetByIdAsync(blogId);
                if (blog == null || blog.inactive)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Blog not found";
                    return response;
                }

                var blogDto = _mapper.Map<GetBlogDto>(blog);
                
                // Get associated links
                var links = _Blog_LinksRefRepository
                    .Where(l => l.BlogID == blogId)
                    .Select(l => l.refLink)
                    .ToList();
                
                blogDto.Links = links;
                response.Data = blogDto;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetBlogDto>> CreateBlog(CreateBlog createBlog, string Image)
        {
            var response = new Response<GetBlogDto>();
            try
            {
                var blog = _mapper.Map<Blog>(createBlog);
                blog.CreatedDate = DateTime.Now;
                blog.inactive = false;
                blog.image = Image;
                var outputEntity = await _blogRepository.AddAsync(blog);

                _unitOfWork.Commit();
                if(createBlog.Links !=null)
                {
                    foreach (var item in createBlog.Links)
                    {
                        Blog_Links link = new Blog_Links();
                        link.BlogID = blog.id;
                        link.refLink = item;
                        _Blog_LinksRefRepository.Add(link);
                    }
                }
                _unitOfWork.Commit();
                var data = _mapper.Map<GetBlogDto>(outputEntity.Entity);
                response.Data = data;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<GetBlogDto>> UpdateBlog(int id,UpdateBlogDto updateBlog, string Image = null)
        {
            var response = new Response<GetBlogDto>();
            try
            {
                var existingBlog = await _blogRepository.GetByIdAsync(id);
                if (existingBlog == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Blog not found";
                    return response;
                }

                // Update blog properties
                existingBlog.id = id;
                existingBlog.inactive = false;
                
                // Only update properties that have values in the DTO
                if (!string.IsNullOrWhiteSpace(updateBlog.Title))
                    existingBlog.Title = updateBlog.Title;
                    
                if (!string.IsNullOrWhiteSpace(updateBlog.Description))
                    existingBlog.Description = updateBlog.Description;
                    
                if (updateBlog.TypeID > 0)  // Assuming TypeID is a required field with positive values
                    existingBlog.TypeID = updateBlog.TypeID;
                    
                existingBlog.isVideo = updateBlog.isVideo;  // bool is non-nullable
                
                if (!string.IsNullOrEmpty(Image))
                {
                    existingBlog.image = Image;
                }

                _blogRepository.Update(existingBlog);
                _unitOfWork.Commit();
                // Update links if provided
                if (updateBlog.Links != null && updateBlog.Links.Any())
                {
                    // Remove existing links
                    var existingLinks = _Blog_LinksRefRepository.Where(l => l.BlogID == id).ToList();
                    foreach (var link in existingLinks)
                    {
                        _Blog_LinksRefRepository.Delete(link);
                    }

                    // Add new links
                    foreach (var link in updateBlog.Links)
                    {
                        _Blog_LinksRefRepository.Add(new Blog_Links
                        {
                            refLink = link
                        });
                    }
                    _unitOfWork.Commit();
                }

                var updatedBlog = await _blogRepository.GetByIdAsync(id);
                response.Data = _mapper.Map<GetBlogDto>(updatedBlog);
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<bool>> DeleteBlog(int blogId)
        {
            var response = new Response<bool>();
            try
            {
                var existingBlog = await _blogRepository.GetByIdAsync(blogId);
                if (existingBlog == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Blog not found";
                    return response;
                }

                // Soft delete by setting inactive flag
                _blogRepository.Delete(existingBlog);
                _unitOfWork.Commit();

                response.Data = true;
                response.Message = "Blog deleted successfully";
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetQandADto>> CreateQandA(CreateQandADto createQandADto, int userId)
        {
            var pat = _patientRepository.Get(pat => pat.UserId == userId);
            var response = new Response<GetQandADto>();
            try
            {
                var QandA = _mapper.Map<QandA>(createQandADto);
                QandA.PatientID = pat.Id;
                QandA.QDate = DateTime.Now;
                QandA.Chronic_disease = createQandADto.Chronic_disease;
                QandA.PrevSurgery = createQandADto.PrevSurgery;
                var outputEntity = await _QandARepository.AddAsync(QandA);

                _unitOfWork.Commit();
                var data = _mapper.Map<GetQandADto>(outputEntity.Entity);
                response.Data = data;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<List<GetQandADto>>> GetAllQandA(int? userID)
        {
            var response = new Response<List<GetQandADto>>();
            try
            {
                if (userID == null)
                {
                    var AllQandA = _QandARepository.GetAll().OrderByDescending(a => a.id).ToList();

                    var data = _mapper.Map<List<GetQandADto>>(AllQandA);
                    for (int i = 0; i < data.Count; i++)
                    {
                        var answers = _qandA_AnswersRepository.Where(a => a.QandAID == data[i].id).ToList();
                        //if (answers == null || answers.Count == 0)
                        //    data.RemoveAt(i);
                        //else
                            data[i].getAnswers = _mapper.Map<List<getAnswerQandADto>>(answers);

                    }

                    data = data.Where(a => a.getAnswers != null && a.getAnswers.Count > 0).ToList();
                    response.Data = data;
                }
                else
                {
                    var outputEntity = await _doctorRepository.GetAsync(us => us.UserId == userID && us.StatusId == 1);
                    if (outputEntity != null)
                    {
                        var AllQandA = _QandARepository.Where(a => a.SpecialistID == outputEntity.SpecialistId).OrderByDescending(a => a.id).ToList();
                        var allDoctorAnswers = _qandA_AnswersRepository.Where(a => a.DoctorID == outputEntity.Id).ToList();
                        var result = AllQandA.Where(p => !allDoctorAnswers.Any(p2 => p2.QandAID == p.id)).ToList();


                        response.Data = _mapper.Map<List<GetQandADto>>(result);
                    }
                    else
                    {
                        var AllQandA = _QandARepository.GetAll().OrderByDescending(a => a.id).ToList();

                        var data = _mapper.Map<List<GetQandADto>>(AllQandA);
                        foreach (var item in data)
                        {
                            var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).ToList();
                            item.getAnswers = _mapper.Map<List<getAnswerQandADto>>(answers);

                        }

                        response.Data = data;
                    }
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetQandADto>>> GetAllQandAByPatientId(int userId)
        {
            var pat = _patientRepository.Get(pat => pat.UserId == userId);

            var response = new Response<List<GetQandADto>>();
            try
            {
                var AllQandA = _QandARepository.GetAll().Where(a => a.PatientID == pat.Id).OrderByDescending(a => a.id).ToList();

                var data = _mapper.Map<List<GetQandADto>>(AllQandA);
                foreach (var item in data)
                {
                    var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).ToList();
                    item.getAnswers = _mapper.Map<List<getAnswerQandADto>>(answers);

                }

                response.Data = data;
                // response.Data = _mapper.Map<List<GetQandADto>>(AllQandA);

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetQandADto>>> GetAllQandAByDoctorId(int userId, int? DoctorID)
        {
            int doctorId = 0;
            if (DoctorID.HasValue)
                doctorId = DoctorID.Value;
            else
                doctorId = _doctorBLL.GetDoctorIdByUSerId(userId).Value;

            var response = new Response<List<GetQandADto>>();
            try
            {
                var AllQandA = from q in _QandARepository.GetAll()
                               join qa in _qandA_AnswersRepository.Where(a => a.DoctorID == doctorId)
                               on q.id equals qa.QandAID
                               select q;
                var data = _mapper.Map<List<GetQandADto>>(AllQandA);
                foreach (var item in data)
                {
                    var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).ToList();
                    item.getAnswers = _mapper.Map<List<getAnswerQandADto>>(answers);

                }
                response.Data = data;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetSalamtakGateDto>>> GetSalamtakGate()
        {
            var response = new Response<List<GetSalamtakGateDto>>();
            var SalamtakGate = await _salamtakGateRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetSalamtakGateDto>>(SalamtakGate);
            return response;
        }

        //public async Task<IResponse<List<Offer_CategoriesDTO>>> GetOfferByParentID(int parentID)
        //{
        //    var response = new Response<List<Offer_CategoriesDTO>>();
        //    var offers = new List<Offer_Categories>();
        //    if(parentID==0)
        //        offers = _offerRepository.Where(a => a.ParentID == null).ToList();
        //    else
        //        offers= _offerRepository.Where(a=>a.ParentID==parentID).ToList();
        //    response.Data = _mapper.Map<List<Offer_CategoriesDTO>>(offers);
        //    return response;
        //}
        public async Task<IResponse<List<Offer_CategoriesMainDTO>>> GetOfferMainCategory(string lang)
        {
            var response = new Response<List<Offer_CategoriesMainDTO>>();
            var offers = new List<Offer_Categories>();

            offers = _offerRepository.Where(a => a.ParentID == null).ToList();
            response.Data = _mapper.Map<List<Offer_CategoriesMainDTO>>(offers, opts => opts.Items["Lang"] = lang);


            return response;
        }

        public async Task<IResponse<List<Offer_CategoriesSubDTO>>> GetOfferSubCategory(int parentID, string lang)
        {
            var response = new Response<List<Offer_CategoriesSubDTO>>();
            var offers = new List<Offer_Categories>();

            offers = _offerRepository.Where(a => a.ParentID == parentID).ToList();
            response.Data = _mapper.Map<List<Offer_CategoriesSubDTO>>(offers, opts => opts.Items["Lang"] = lang);


            return response;
        }
        public async Task<IResponse<FawrySettingsDTO>> GetDoctor_Fawry_Setting()
        {
            var response = new Response<FawrySettingsDTO>();
            try
            {
                var fawry = new FawrySettingsDTO();
                fawry.merchantSecretCode = _fawry_SettingD.merchantSecretCode;
                fawry.merchantCode = _fawry_SettingD.merchantCode;
                fawry.URL = _fawry_SettingD.URL;
                response.Data = fawry;
                response.Success = true;


            }
            catch (Exception)
            {
                response.Success = false;
            }
            return response;
        }
        public async Task<IResponse<FawrySettingsDTO>> GetPatient_Fawry_Setting()
        {
            var response = new Response<FawrySettingsDTO>();
            try
            {
                var fawry = new FawrySettingsDTO();
                fawry.merchantSecretCode = _fawry_SettingP.merchantSecretCode;
                fawry.merchantCode = _fawry_SettingP.merchantCode;
                fawry.URL = _fawry_SettingP.URL;
                response.Data = fawry;
                response.Success = true;


            }
            catch (Exception)
            {
                response.Success = false;
            }
            return response;
        }

        public async Task<IResponse<List<Offer_CategoriesMainDTO>>> GetMainOfferBySpecID(int userID, string lang)
        {
            var response = new Response<List<Offer_CategoriesMainDTO>>();
            var offers = new List<Offer_Categories>();
            var doctor = _doctorRepository.Where(a => a.UserId == userID).FirstOrDefault();
            if (doctor != null)
            {
                offers = _offerRepository.Where(a => a.ParentID == null && a.SpecID == doctor.SpecialistId).ToList();
                response.Data = _mapper.Map<List<Offer_CategoriesMainDTO>>(offers, opts => opts.Items["Lang"] = lang);
                response.MessageCode = 200;
                response.Success = true;
            }
            else
            {
                response.Data = new List<Offer_CategoriesMainDTO>();
                response.MessageCode = 200;
                response.Success = true;
            }

            return response;
        }
        public async Task<IResponse<List<Offer_CategoriesMainDTO>>> GetMainOfferByUserSpecID(int UserID, string lang)
        {
            var response = new Response<List<Offer_CategoriesMainDTO>>();
            //var offers = new List<Offer_Categories>();

            //    offers = _offerRepository.Where(a => a.ParentID == null && a.SpecID ==SpecID).ToList();
            //    response.Data = _mapper.Map<List<Offer_CategoriesMainDTO>>(offers, opts => opts.Items["Lang"] = lang);
            //    response.MessageCode = 200;
            //    response.Success = true;


            return response;
        }

        public async Task<IResponse<List<V_testDto>>> GetV_Test()
        {
            var response = new Response<List<V_testDto>>();

            var images = await _v_testRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<V_testDto>>(images);
            return response;
        }
        public async Task<int> GetIdByTableAndNameAsync(TableEnum table, string name, string lang)
        {
            switch (table)
            {
                case TableEnum.SeniorityLevel:
                    var seniority = _seniorityLevelRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    return seniority?.Id ?? 0;

                case TableEnum.Speciality:
                    var speciality = _specialistRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    return speciality?.Id ?? 0;
                case TableEnum.MediacalType:
                    var Medicales = _medicalExaminationTypeRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    return Medicales?.Id ?? 0;
                case TableEnum.City:
                    var Cities = _cityRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    return Cities?.Id ?? 0;
                case TableEnum.Area:
                    var Areas = _areaRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    return Areas?.Id ?? 0;
                case TableEnum.SubSpeciality:
                    var Sub_speciality = _specialistRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    return Sub_speciality?.Id ?? 0;


                default:
                    throw new ArgumentException("Invalid table type");
            }
        }
        public async Task<GetNameDto> GetNameInOtherLanguageAsync(TableEnum table, string name, string lang)
        {
            switch (table)
            {
                case TableEnum.SeniorityLevel:
                    var seniority = _seniorityLevelRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    if (seniority != null)
                    {
                        return new GetNameDto
                        {
                            Id = seniority.Id,
                            Name = lang == "ar" ? seniority.Name : seniority.NameAr
                        };
                    }
                    break;

                case TableEnum.Speciality:
                    var speciality = _specialistRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    if (speciality != null)
                    {
                        return new GetNameDto
                        {
                            Id = speciality.Id,
                            Name = lang == "ar" ? speciality.Name : speciality.NameAr
                        };
                    }
                    break;
                case TableEnum.MediacalType:
                    var MediacalType = _medicalExaminationTypeRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    if (MediacalType != null)
                    {
                        return new GetNameDto
                        {
                            Id = MediacalType.Id,
                            Name = lang == "ar" ? MediacalType.Name : MediacalType.NameAr
                        };
                    }
                    break;
                case TableEnum.City:
                    var City = _cityRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    if (City != null)
                    {
                        return new GetNameDto
                        {
                            Id = City.Id,
                            Name = lang == "ar" ? City.Name : City.NameAr
                        };
                    }
                    break;
                case TableEnum.Area:
                    var Area = _areaRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    if (Area != null)
                    {
                        return new GetNameDto
                        {
                            Id = Area.Id,
                            Name = lang == "ar" ? Area.Name : Area.NameAr
                        };
                    }
                    break;
                case TableEnum.SubSpeciality:
                    var SubSpeciality = _specialistRepository.GetAll()
                        .FirstOrDefault(s => lang == "ar" ? s.NameAr == name : s.Name == name);
                    if (SubSpeciality != null)
                    {
                        return new GetNameDto
                        {
                            Id = SubSpeciality.Id,
                            Name = lang == "ar" ? SubSpeciality.Name : SubSpeciality.NameAr
                        };
                    }
                    break;
            }
            return null;
        }

        #region PostBlog CRUD Operations

        public async Task<IResponse<PostBlogDto>> GetPostBlogById(int postId)
        {
            var response = new Response<PostBlogDto>();
            try
            {
                var postBlog = await _postBlogRepository.GetByIdAsync(postId);
                if (postBlog == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Post blog not found";
                    return response;
                }

                var postBlogDto = _mapper.Map<PostBlogDto>(postBlog);
        
        // Get associated sections
        var sections = await _postSectionRepository.GetManyAsync(s => s.PostId == postId);
        postBlogDto.Sections = _mapper.Map<List<PostSectionDto>>(sections);
        
        response.Data = postBlogDto;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<PostBlogDto>>> GetPostBlogsByBlogId(int blogId)
        {
            var response = new Response<List<PostBlogDto>>();
            try
            {
                // Get the blog details
                var blog = await _blogRepository.GetByIdAsync(blogId);
                if (blog == null)
                {
                    response.Success = false;
                    response.Message = "Blog not found";
                    return response;
                }

                // If NewBlog is false, create a single post with blog details if it doesn't exist
                if (!blog.NewBlog)
                {
                    // Check if any posts exist for this blog
                    var existingPosts = await _postBlogRepository.GetManyAsync(p => p.BlogId == blogId);
                    var postsList = new List<PostBlog>();
                    await foreach (var post in existingPosts)
                    {
                        postsList.Add(post);
                    }
                    
                    if (!postsList.Any())
                    {
                        var newPost = new PostBlog
                        {
                            Title = blog.Title,
                            Description = blog.Description,
                            HeroImageUrl = blog.image,
                            BlogId = blog.id
                        };
                        
                        await _postBlogRepository.AddAsync(newPost);
                        _unitOfWork.Commit();
                        
                        // Map the newly created post to DTO
                        var postBlogDto = _mapper.Map<PostBlogDto>(newPost);
                        postBlogDto.Sections = new List<PostSectionDto>();
                        response.Data = new List<PostBlogDto> { postBlogDto };
                    }
                    else
                    {
                        // Return existing posts
                        var postDtos = new List<PostBlogDto>();
                        await foreach (var post in existingPosts)
                        {
                            var postDto = _mapper.Map<PostBlogDto>(post);
                            var sections = await _postSectionRepository.GetManyAsync(s => s.PostId == post.Id);
                            postDto.Sections = _mapper.Map<List<PostSectionDto>>(sections);
                            postDtos.Add(postDto);
                        }
                        response.Data = postDtos;
                    }
                }
                else
                {
                    // If NewBlog is true, get the actual posts
                    var postBlogs = await _postBlogRepository.GetManyAsync(p => p.BlogId == blogId);
                    var postBlogDtos = new List<PostBlogDto>();

                    await foreach (var postBlog in postBlogs)
                    {
                        var postBlogDto = _mapper.Map<PostBlogDto>(postBlog);
                        
                        // Get associated sections
                        var sections = await _postSectionRepository.GetManyAsync(s => s.PostId == postBlog.Id);
                        postBlogDto.Sections = _mapper.Map<List<PostSectionDto>>(sections);
                        
                        postBlogDtos.Add(postBlogDto);
                    }

                    response.Data = postBlogDtos;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<PostBlogDto>> CreatePostBlog(CreatePostBlogDto createPostBlog, string? imagePath = null)
        {
            var response = new Response<PostBlogDto>();
            try
            {
                var post = _mapper.Map<PostBlog>(createPostBlog);
                post.HeroImageUrl = imagePath; // Set the image path

                await _postBlogRepository.AddAsync(post);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<PostBlogDto>(post);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Success = false;
            }
            return response;
        }

        public async Task<IResponse<PostBlogDto>> UpdatePostBlog(int postId, UpdatePostBlogDto updatePostBlog, string? imagePath = null)
        {
            var response = new Response<PostBlogDto>();
            try
            {
                var post = await _postBlogRepository.GetByIdAsync(postId);
                if (post == null)
                {
                    response.Message = "Post not found";
                    return response;
                }

                _mapper.Map(updatePostBlog, post);

                // Only update image path if a new one is provided
                if (imagePath != null)
                {
                    post.HeroImageUrl = imagePath;
                }
                post.Id = postId;
                post.BlogId = post.BlogId;
                _postBlogRepository.Update(post);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<PostBlogDto>(post);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Success = false;
            }
            return response;
        }

        public async Task<IResponse<bool>> DeletePostBlog(int postId)
        {
            var response = new Response<bool>();
            try
            {
                var postBlog = await _postBlogRepository.GetByIdAsync(postId);
                if (postBlog == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Post blog not found";
                    return response;
                }

                // Delete associated sections first
                var sections = await _postSectionRepository.GetManyAsync(s => s.PostId == postId);
                await foreach (var section in sections)
                {
                    _postSectionRepository.Delete(section);
                }

                // Delete the post
                _postBlogRepository.Delete(postBlog);
                _unitOfWork.Commit();

                response.Data = true;
                response.Message = "Post blog deleted successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        #endregion

        #region PostSection CRUD Operations

        public async Task<IResponse<PostSectionDto>> GetPostSectionById(int sectionId)
        {
            var response = new Response<PostSectionDto>();
            try
            {
                var section = await _postSectionRepository.GetByIdAsync(sectionId);
                if (section == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Post section not found";
                    return response;
                }

                response.Data = _mapper.Map<PostSectionDto>(section);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<PostSectionDto>>> GetPostSectionsByPostId(int postId)
        {
            var response = new Response<List<PostSectionDto>>();
            try
            {
                var sections = await _postSectionRepository.GetManyAsync(s => s.PostId == postId);
                response.Data = _mapper.Map<List<PostSectionDto>>(sections);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<PostSectionDto>> CreatePostSection(CreatePostSectionDto createPostSection, string? imagePath = null)
        {
            var response = new Response<PostSectionDto>();
            try
            {
                var section = _mapper.Map<PostSection>(createPostSection);
                section.ImageUrl = imagePath;
                
                await _postSectionRepository.AddAsync(section);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<PostSectionDto>(section);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Success = false;
            }
            return response;
        }

        public async Task<IResponse<PostSectionDto>> UpdatePostSection(int sectionId, UpdatePostSectionDto updatePostSection, string? imagePath = null)
        {
            var response = new Response<PostSectionDto>();
            try
            {
                var section = await _postSectionRepository.GetByIdAsync(sectionId);
                if (section == null)
                {
                    response.Message = "Section not found";
                    return response;
                }

                _mapper.Map(updatePostSection, section);

                if (imagePath != null)
                {
                    section.ImageUrl = imagePath;
                }
                section.Id = sectionId;
                section.PostId = section.PostId;
                _postSectionRepository.Update(section);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<PostSectionDto>(section);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Success = false;
            }
            return response;
        }
        public async Task<IResponse<bool>> DeletePostSection(int sectionId)
        {
            var response = new Response<bool>();
            try
            {
                var section = await _postSectionRepository.GetByIdAsync(sectionId);
                if (section == null)
                {
                    response.Message = "Section not found";
                    return response;
                }

                _postSectionRepository.Delete(section);
                _unitOfWork.Commit ();

                response.Data = true;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
                response.Success = false;
            }
            return response;
        }
        public async Task<IResponse<List<GetHomeServiceDto>>> GetHomeService(string lang)
        {
            var response = new Response<List<GetHomeServiceDto>>();
            var days = await _HomeService.GetAllListAsync();
            response.Data = _mapper.Map<List<GetHomeServiceDto>>(days, opts => opts.Items["Lang"] = lang);
            return response;
        }

        #endregion
    }
}
