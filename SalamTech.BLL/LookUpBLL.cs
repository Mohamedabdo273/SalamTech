using AutoMapper;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Extensions;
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
using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Net.Http;
using Localization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using SalamTech.DTO.Blog;
using SalamTech.DTO.AppVersion;
using SalamTech.DTO.Ads;
using SalamTech.DTO.NationalVacations;
using SalamTech.DTO.DoctorVacations;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using SalamTech.DTO.MailRequest;
using SalamTech.BLL.Enums;
using SalamTech.DTO.QandA;
using SalamTech.DTO.SalamtakGate;
using System.Text.RegularExpressions;
using SalamTech.DTO.Offers;
using SalamTech.DTO.Fawry;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.V_test;
using OfficeOpenXml;
using SalamTech.DTO.ImportHealthEntity;
using System.Globalization;

namespace SalamTech.BLL
{

    public class LookUpBLL : ILookUpBLL
    {
        private IRepository<Specialist> _SpecialistRepository;
        private readonly IRepository<Doctor_Videos> _doctor_Videos;
        private readonly IRepository<V_test> _v_testRepository; 
        private readonly IRepository<HomeService> _HomeService;
        private readonly IRepository<PostSection> _postSectionRepository;
        private readonly IRepository<HealthEntityDoctor> _healthEntityDoctor;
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
        private readonly SalamTech.BLL.Interfaces.IZohoQandAService _zohoQandAService;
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
         IRepository<PostSection> postSectionRepository,
         IRepository<HealthEntityDoctor> healthEntityDoctor,
         SalamTech.BLL.Interfaces.IZohoQandAService zohoQandAService = null

            )
        {
            _zohoQandAService = zohoQandAService;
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
            _postSectionRepository = postSectionRepository;
            this._healthEntityDoctor = healthEntityDoctor;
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

            var medicalExaminationTypes = await _medicalExaminationTypeRepository.GetAllAsNoTracking()
                .OrderBy(m => lang == "ar" ? m.NameAr : m.Name)
                .ToListAsync();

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
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork, null);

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
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork, null);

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
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork, null);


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

            var healthTopics = await _highlightRepository.GetAllAsNoTracking()
                .Where(s => s.IsHighlight == false && s.inactive == false)
                .ToListAsync();

            var references = await _highlightRefRepository.GetAllAsNoTracking()
                .ToListAsync();
            var referenceLookup = references
                .GroupBy(r => r.Highlight_ID)
                .ToDictionary(g => g.Key, g => g.Select(r => r.referenceLink).ToList());

            var data = _mapper.Map<List<GetHighlightDto>>(healthTopics);
            foreach (var item in data)
            {
                if (referenceLookup.TryGetValue(item.id, out var links))
                    item.ReferenceLink = links;
                else
                    item.ReferenceLink = new List<string>();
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
                var blogs = await _blogRepository.GetAll()
                    .AsNoTracking()
                    .Where(a => a.inactive == false && a.TypeID == (int)salamtakGateEnum)
                    .ToListAsync();

                var dto = _mapper.Map<List<GetBlogDto>>(blogs);
                //var regex = new Regex("[!@#$%\^&*\(\)-+=\/\\\{\}\[\]\|:;\"'<>,.\?\~`;]");

                //var result = regex.Replace("Some!D#Text_With%Special$Character", string.Empty);

                //foreach (var item in dto)
                //{
                //    item.Description = Regex.Replace(item.Description, @"[^\u0600-\u06FF]+ ", " ").Replace("\n", "").Replace("\r", "").Replace("\u000b", "");

                //    item.Links = _Blog_LinksRefRepository.Where(a => a.BlogID == item.id).Select(a => a.refLink).ToList();
                //}
                //var docVideos = _doctor_Videos.GetAll();
                //foreach (var item in docVideos)
                //{
                //    GetBlogDto blog = new GetBlogDto() { id = item.Id, Description = "", TypeID = 4, inactive = false, Title = "", image = item.VideoURL, Links = new List<string>() { item.VideoURL }, isVideo = true };
                //    dto.Add(blog);
                //}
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

                // Get blog post sections
                var sections = _postSectionRepository
                    .Where(s => s.BlogId == blogId)
                    .OrderBy(s => s.Order)
                    .ToList();

                blogDto.Sections = _mapper.Map<List<PostSectionDto>>(sections);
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

            if (pat == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Patient not found";
                return response;
            }

            try
            {
                var QandA = _mapper.Map<QandA>(createQandADto);
                QandA.PatientID = pat.Id;
                QandA.QDate = DateTime.Now;
                QandA.Chronic_disease = createQandADto.Chronic_disease;
                QandA.PrevSurgery = createQandADto.PrevSurgery;
                QandA.IsActive = true;
                QandA.IsNoShow = true;
                var outputEntity = await _QandARepository.AddAsync(QandA);

                _unitOfWork.Commit();
                var data = _mapper.Map<GetQandADto>(outputEntity.Entity);
                response.Data = data;

                FireAndForgetPushQandAToZoho(outputEntity.Entity.id);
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

        private void FireAndForgetPushQandAToZoho(int qandAId)
        {
            if (_zohoQandAService == null || qandAId <= 0) return;
            _ = System.Threading.Tasks.Task.Run(async () =>
            {
                try { await _zohoQandAService.PushQandAByIdAsync(qandAId); }
                catch { }
            });
        }

        public async Task<IResponse<List<GetQandADto>>> GetAllQandA(int? userID, string lang = "en")
        {
            var response = new Response<List<GetQandADto>>();
            try
            {
                if (userID == null)
                {
                    var AllQandA = _QandARepository.GetAll().OrderByDescending(a => a.id).ToList();

                    var data = _mapper.Map<List<GetQandADto>>(AllQandA, opts => opts.Items["Lang"] = lang);
                    foreach (var item in data)
                    {
                        var specialist = _specialistRepository.GetById(item.SpecialistID);
                        item.SpecialityName = lang == "en"
                            ? (specialist?.Name ?? string.Empty)
                            : (specialist?.NameAr ?? string.Empty);
                        var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).ToList();
                        var ansDtos = _mapper.Map<List<getAnswerQandADto>>(answers, opts => opts.Items["Lang"] = lang);
                        foreach (var ans in ansDtos)
                        {
                            var doc = _doctorRepository.GetById(ans.DoctorID);
                            // اختر الاسم حسب اللغة المطلوبة
                            ans.DoctorName = lang == "en" 
                                ? (doc?.FullName ?? string.Empty).Replace("*", " ")
                                : (doc?.FullNameAr ?? string.Empty).Replace("*", " ");
                        }
                        item.getAnswers = ansDtos;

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

                        var data = _mapper.Map<List<GetQandADto>>(result, opts => opts.Items["Lang"] = lang);
                        foreach (var item in data)
                        {
                            var specialist = _specialistRepository.GetById(item.SpecialistID);
                            item.SpecialityName = lang == "en"
                                ? (specialist?.Name ?? string.Empty)
                                : (specialist?.NameAr ?? string.Empty);
                        }
                        response.Data = data;
                    }
                    else
                    {
                        var AllQandA = _QandARepository.GetAll().OrderByDescending(a => a.id).ToList();

                        var data = _mapper.Map<List<GetQandADto>>(AllQandA, opts => opts.Items["Lang"] = lang);
                        foreach (var item in data)
                        {
                            var specialist = _specialistRepository.GetById(item.SpecialistID);
                            item.SpecialityName = lang == "en"
                                ? (specialist?.Name ?? string.Empty)
                                : (specialist?.NameAr ?? string.Empty);
                            var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).ToList();
                            var ansDtos = _mapper.Map<List<getAnswerQandADto>>(answers, opts => opts.Items["Lang"] = lang);
                            foreach (var ans in ansDtos)
                            {
                                var doc = _doctorRepository.GetById(ans.DoctorID);
                                // اختر الاسم حسب اللغة المطلوبة
                                ans.DoctorName = lang == "en" 
                                    ? (doc?.FullName ?? string.Empty).Replace("*", "")
                                    : (doc?.FullNameAr ?? string.Empty).Replace("*", "");
                            }
                            item.getAnswers = ansDtos;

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

        public async Task<IResponse<List<GetQandADto>>> GetAllQandAByPatientId(int userId, string lang)
        {
            var pat = _patientRepository.Get(pat => pat.UserId == userId);

            var response = new Response<List<GetQandADto>>();
            try
            {
                if (pat == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                    return response;
                }

                var AllQandA = _QandARepository.GetAll().Where(a => a.PatientID == pat.Id).OrderByDescending(a => a.id).ToList();

                var data = _mapper.Map<List<GetQandADto>>(AllQandA, opts => opts.Items["Lang"] = lang);
                foreach (var item in data)
                {
                    var specialist = _specialistRepository.GetById(item.SpecialistID);
                    item.SpecialityName = lang == "en"
                        ? (specialist?.Name ?? string.Empty)
                        : (specialist?.NameAr ?? string.Empty);

                    var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).ToList();
                    var answersDto = _mapper.Map<List<getAnswerQandADto>>(answers, opts => opts.Items["Lang"] = lang);

                    foreach (var ans in answersDto)
                    {
                        var doc = _doctorRepository.GetById(ans.DoctorID);
                        ans.DoctorName = lang == "en"
                            ? (doc?.FullName ?? string.Empty).Replace("*", " ")
                            : (doc?.FullNameAr ?? string.Empty).Replace("*", " ");
                    }

                    item.getAnswers = answersDto;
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

        public async Task<IResponse<List<GetQandADto>>> GetAllQandAByDoctorId(int userId, int? DoctorID, string lang = "en")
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
                               orderby q.QDate descending
                               select q;
                var data = _mapper.Map<List<GetQandADto>>(AllQandA, opts => opts.Items["Lang"] = lang);
                foreach (var item in data)
                {
                    var answers = _qandA_AnswersRepository.Where(a => a.QandAID == item.id).OrderByDescending(a => a.AnswerDate).ToList();
                    var ansDtos = _mapper.Map<List<getAnswerQandADto>>(answers, opts => opts.Items["Lang"] = lang);
                    foreach (var ans in ansDtos)
                    {
                        var doc = _doctorRepository.GetById(ans.DoctorID);
                        // اختر الاسم حسب اللغة المطلوبة
                        ans.DoctorName = lang == "en" 
                            ? (doc?.FullName ?? string.Empty).Replace("*", " ")
                            : (doc?.FullNameAr ?? string.Empty).Replace("*", " ");
                    }
                    item.getAnswers = ansDtos;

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

        public async Task<IResponse<List<GetQandADto>>> GetAllQandABySpecID(int userId, string lang)
        {
            var response = new Response<List<GetQandADto>>();
            try
            {
                var doctor = await _doctorRepository.GetAsync(d => d.UserId == userId);
                if (doctor == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Doctor not found";
                    return response;
                }

                // Set IsActive to false for questions older than 48 hours
                var cutoffDate = DateTime.Now.AddHours(-48);
                var oldQuestions = _QandARepository.Where(q => q.SpecialistID == doctor.SpecialistId && q.QDate < cutoffDate && q.IsActive == true).ToList();
                foreach (var oldQuestion in oldQuestions)
                {
                    oldQuestion.IsActive = false;
                    _QandARepository.Update(oldQuestion);
                }
                if (oldQuestions.Any())
                {
                     _unitOfWork.Commit();
                }

                var AllQandA = _QandARepository.GetAll()
      .Where(q =>
          q.SpecialistID == doctor.SpecialistId &&
          q.IsActive == true &&
          !_qandA_AnswersRepository.GetAll().Any(a =>
              a.QandAID == q.id &&
              a.DoctorID == doctor.Id &&
              (
              a.Answer != null ||
              a.IsCancelled == true
              )
          )
      )
      .OrderByDescending(q => q.QDate)
      .ToList();



                // Try manual mapping to avoid AutoMapper issues for now
                var data = new List<GetQandADto>();
                foreach (var qanda in AllQandA)
                {
                    // Get related entities manually
                    var specialist = _specialistRepository.GetById(qanda.SpecialistID);
                    var patient = _patientRepository.GetById(qanda.PatientID);
                    
                    var dto = new GetQandADto
                    {
                        id = qanda.id,
                        Question = qanda.Question ?? string.Empty,
                        Chronic_disease = qanda.Chronic_disease ?? string.Empty,
                        PrevSurgery = qanda.PrevSurgery ?? string.Empty,
                        IsForMe = qanda.IsForMe ?? false,
                        GenderID = qanda.GenderID,
                        Age = qanda.Age,
                        QDate = qanda.QDate,
                        SpecialistID = qanda.SpecialistID,
                        PatientID = qanda.PatientID,
                        SpecialityName = (lang == "en" ? (specialist?.Name ?? string.Empty) : (specialist?.NameAr ?? string.Empty)),
                        SpecialityImage = ConvertImagePath(specialist?.Image ?? string.Empty),
                        PatientFirstname = (lang == "en"
                            ? (patient?.FullName?.Split(' ').FirstOrDefault() ?? patient?.FullNameAr?.Split(' ').FirstOrDefault() ?? string.Empty)
                            : (patient?.FullNameAr?.Split(' ').FirstOrDefault() ?? patient?.FullName?.Split(' ').FirstOrDefault() ?? string.Empty)),
                        PatientFulltname = (lang == "en"
                            ? ((patient?.FullName ?? patient?.FullNameAr ?? string.Empty).Replace("*", " "))
                            : ((patient?.FullNameAr ?? patient?.FullName ?? string.Empty).Replace("*", " "))),
                        IsNoShow = qanda.IsNoShow ?? false,
                        DoctorImage = string.Empty // Will be populated if needed
                    };

                    var answers = _qandA_AnswersRepository.Where(a => a.QandAID == qanda.id).ToList();
                    var ansDtos = _mapper.Map<List<getAnswerQandADto>>(answers, opts => opts.Items["Lang"] = lang);
                    foreach (var ans in ansDtos)
                    {
                        var doc = _doctorRepository.GetById(ans.DoctorID);
                        ans.DoctorName = lang == "en"
                            ? (doc?.FullName ?? string.Empty).Replace("*", "")
                            : (doc?.FullNameAr ?? string.Empty).Replace("*", "");
                    }
                    dto.getAnswers = ansDtos;

                    data.Add(dto);
                }

                response.Data = data;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError + ": " + ex.Message;
            }
            return response;
        }

        private string ConvertImagePath(string imagePath)
        {
            return ImagePathHelper.ToBlobImageUrl(imagePath);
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

        public async Task<IResponse<List<PostSectionDto>>> GetPostSectionsByBlogId(int BLogId)
        {
            var response = new Response<List<PostSectionDto>>();
            try
            {
                var sections = await _postSectionRepository.GetManyAsync(s => s.BlogId == BLogId);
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
                section.BlogId = section.BlogId;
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

        public async Task<IResponse<bool>> UpdateQandAIsNoShow(int qAndAId)
        {
            var response = new Response<bool>();
            try
            {
                var qAndA = await _QandARepository.GetByIdAsync(qAndAId);
                if (qAndA == null)
                {
                    response.Success = false;
                    response.Message = "Q&A not found";
                    response.MessageCode = 404;
                    return response;
                }

                if (qAndA.IsNoShow != true)
                {
                    qAndA.IsNoShow = true;
                }
                _QandARepository.Update(qAndA);
                _unitOfWork.Commit();

                response.Data = true;
                response.Message = "Q&A IsNoShow status updated successfully";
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

        public async Task<IResponse<OperationStatues>> UpdateQandAIsNoShowByUser(int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var pat = _patientRepository.Get(p => p.UserId == userId);
                if (pat == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                    return response;
                }

                var items = _QandARepository
                    .Where(q => q.PatientID == pat.Id && (q.IsNoShow != true))
                    .ToList();

                if (items.Any())
                {
                    items.ForEach(q => q.IsNoShow = true);
                    _unitOfWork.Commit();
                }

                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<List<GetHomeServiceDto>>> GetHomeService(string lang)
        {
            var response = new Response<List<GetHomeServiceDto>>();
            var days = await _HomeService.GetAllListAsync();

            var allItems = _mapper.Map<List<GetHomeServiceDto>>(days, opts => opts.Items["Lang"] = lang);
            var requestedOrder = new List<int> { 2, 17, 18, 16, 10, 15, 19, 4, 1, 3, 5 };

            response.Data = requestedOrder
                .Select(id => allItems.FirstOrDefault(x => x.Id == id))
                .Where(x => x != null)
                .ToList();

            return response;
        }

        public async Task<IResponse<ImportCountriesResultDto>> ImportCountriesFromExcelAsync(Stream excelStream)
        {
            var response = new Response<ImportCountriesResultDto>();
            var result = new ImportCountriesResultDto();

            try
            {
                using (var package = new OfficeOpenXml.ExcelPackage(excelStream))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        response.Success = false;
                        response.Message = "Excel file does not contain any worksheets";
                        return response;
                    }

                    var worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension?.Rows ?? 0;

                    if (rowCount < 2)
                    {
                        response.Success = false;
                        response.Message = "Excel file must contain at least one data row (header + data)";
                        return response;
                    }

                    // Get existing country names for duplicate checking (case-insensitive)
                    var existingCountriesAsync = await _countryRepository.GetAllListAsync();
                    var existingCountryDict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    await foreach (var country in existingCountriesAsync)
                    {
                        if (!string.IsNullOrWhiteSpace(country.Name))
                        {
                            existingCountryDict[country.Name.ToLower()] = country.Name;
                        }
                    }

                    // Collect all countries to add (validate first, then add all)
                    var countriesToAdd = new List<Country>();
                    var processedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    // Process each row starting from row 2 (row 1 is header)
                    for (int row = 2; row <= rowCount; row++)
                    {
                        try
                        {
                            var nameCell = worksheet.Cells[row, 1];
                            var nameArCell = worksheet.Cells[row, 2];

                            string name = nameCell?.Value?.ToString()?.Trim();
                            string nameAr = nameArCell?.Value?.ToString()?.Trim();

                            // Validation
                            if (string.IsNullOrWhiteSpace(name))
                            {
                                result.FailedCount++;
                                result.ErrorMessages.Add($"Row {row}: Name is required");
                                continue;
                            }

                            if (string.IsNullOrWhiteSpace(nameAr))
                            {
                                result.FailedCount++;
                                result.ErrorMessages.Add($"Row {row}: Name (Arabic) is required");
                                continue;
                            }

                            // Check if country already exists in database
                            if (existingCountryDict.ContainsKey(name.ToLower()))
                            {
                                result.DuplicateCount++;
                                result.DuplicateNames.Add(name);
                                continue;
                            }

                            // Check if we've already processed this name in the current import
                            if (processedNames.Contains(name.ToLower()))
                            {
                                result.DuplicateCount++;
                                result.DuplicateNames.Add(name);
                                continue;
                            }

                            // Create new country
                            var newCountry = new Country
                            {
                                Name = nameAr,
                                NameAr = name,
                                Inactive = false,
                                Isdefault = false
                            };

                            countriesToAdd.Add(newCountry);
                            processedNames.Add(name.ToLower());
                            result.SuccessCount++;
                        }
                        catch (Exception ex)
                        {
                            result.FailedCount++;
                            result.ErrorMessages.Add($"Row {row}: {ex.Message}");
                        }
                    }

                    // Add all validated countries to the repository
                    foreach (var country in countriesToAdd)
                    {
                        _countryRepository.Add(country);
                    }

                    // Save all changes to database
                    if (countriesToAdd.Count > 0)
                    {
                        _unitOfWork.Commit();
                    }

                    response.Success = true;
                    response.Data = result;
                    response.Message = $"Import completed. Success: {result.SuccessCount}, Duplicates: {result.DuplicateCount}, Failed: {result.FailedCount}";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error processing Excel file: {ex.Message}";
            }

            return response;
        }

        public async Task<IResponse<OperationStatues>> ImportHealthEntityDoctorData(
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
        )
        {
            var response = new Response<OperationStatues>();

            try
            {
                // Find doctor by NationalId
                var doctor = await _doctorRepository.Where(d => d.NationalId == nationalId).FirstOrDefaultAsync();
                if (doctor == null)
                {
                    response.Success = false;
                    response.Message = $"Doctor with NationalId '{nationalId}' not found";
                    return response;
                }

             

                // Resolve City and Area first to use in matching
                int? cityId = null;
                int? areaId = null;

                if (!string.IsNullOrWhiteSpace(cityName))
                {
                    var city = await _cityRepository.Where(c => c.NameAr == cityName).FirstOrDefaultAsync();
                    if (city != null)
                    {
                        cityId = city.Id;
                    }
                }

                if (!string.IsNullOrWhiteSpace(areaName))
                {
                    var area = await _areaRepository.Where(a => a.NameAr == areaName).FirstOrDefaultAsync();
                    if (area != null)
                    {
                        areaId = area.Id;
                    }
                }
                var healthEntityDoctors = await _healthEntityDoctor
                    .GetAllAsNoTracking()
                    .Include(hd => hd.HealthEntity)
                    .Where(e => e.DoctorId == doctor.Id)
                    .ToListAsync();

                var healthEntityDoctor = healthEntityDoctors
                    .FirstOrDefault(hd => hd.HealthEntity?.AreaId == areaId);  // Added null-conditional operator

                if (healthEntityDoctor?.HealthEntity == null)
                {
                    response.Success = false;
                    response.Message = $"No health entity found for doctor ID {doctor.Id} in area ID {areaId}";
                    return response;
                }

                // Now it's safe to access healthEntityDoctor.HealthEntity
                var healthEntity = healthEntityDoctor.HealthEntity;

                // No need to query again, you already have the health entity
                // The following line is not needed and causes a duplicate variable error
                // var healthEntity = await _healthEntityRepository.Where(...).FirstOrDefaultAsync();

                if (healthEntity == null)
                {
                    response.Success = false;
                    response.Message = $"HealthEntity with NameAr '{healthEntityNameAr}' not found";
                    return response;
                }
                // Check if doctor and health entity have relation including City and Area match
                //var healthEntityDoctor = await _healthEntityDoctorRepository
                //    .Where(hed => hed.DoctorId == doctor.Id  &&
                //                  (cityId == null || hed.HealthEntity.CityId == cityId) &&
                //                  (areaId == null || hed.HealthEntity.AreaId == areaId))
                //    .FirstOrDefaultAsync();

                if (healthEntityDoctor == null)
                {
                    response.Success = false;
                    response.Message = $"No relationship found between Doctor (NationalId: {nationalId}) and HealthEntity (Name: {healthEntityNameAr}) with matching City/Area";
                    return response;
                }

                // Update HealthEntity with City and Area
                if (cityId.HasValue)
                {
                    healthEntity.CityId = cityId.Value;
                }

                if (areaId.HasValue)
                {
                    healthEntity.AreaId = areaId.Value;
                }

                // Update address fields
             
                    healthEntity.Address = address;
                    healthEntity.BlockNo = blockNo;
                if (!string.IsNullOrWhiteSpace(floorNo) && int.TryParse(floorNo, out int floorNumber))
                    healthEntity.FloorNo = floorNumber;
                    healthEntity.ApartmentNo = apartmentNo;
                    healthEntity.Street = street;

                _healthEntityRepository.Update(healthEntity);

                // Update HealthEntityPhones
                if (mobilePhones != null && mobilePhones.Count > 0)
                {
                    // Delete existing phones for this health entity
                    var existingPhones = _healthEntityPhoneRepository.Where(p => p.HealthEntityId == healthEntity.Id).ToList();
                    foreach (var phone in existingPhones)
                    {
                        _healthEntityPhoneRepository.Delete(phone);
                    }

                    // Add new phones
                    foreach (var phone in mobilePhones)
                    {
                        _healthEntityPhoneRepository.Add(new HealthEntityPhone
                        {
                            HealthEntityId = healthEntity.Id,
                            Phone = phone
                        });
                    }
                }

                // Process working schedule if days provided
                if (!string.IsNullOrWhiteSpace(days) && !string.IsNullOrWhiteSpace(startTimes) && 
                    !string.IsNullOrWhiteSpace(endTimes) && !string.IsNullOrWhiteSpace(bookingFees))
                {
                    // Delete old DoctorWorkingDays and DoctorWorkingDayTimes for this HealthEntityDoctor
                    var existingWorkingDays = await _healthEntityDoctorRepository.GetAll()
                        .Where(hed => hed.Id == healthEntityDoctor.Id)
                        .SelectMany(hed => hed.DoctorWorkingDays)
                        .ToListAsync();

                    foreach (var workingDay in existingWorkingDays)
                    {
                        // Delete all working day times first
                        var workingDayTimes = workingDay.DoctorWorkingDayTimes?.ToList() ?? new List<DoctorWorkingDayTime>();
                        foreach (var time in workingDayTimes)
                        {
                            _doctorWorkingDayTimeRepository.Delete(time);
                        }
                    }
                    _unitOfWork.Commit();

                    // Split the data
                    var dayList = days.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(d => d.Trim()).ToList();
                    var startTimeList = startTimes.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => t.Trim()).ToList();
                    var endTimeList = endTimes.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(t => t.Trim()).ToList();
                    var feeList = bookingFees.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                        .Select(f => f.Trim()).ToList();

                    // Ensure all lists have same count
                    if (dayList.Count != startTimeList.Count || dayList.Count != endTimeList.Count || dayList.Count != feeList.Count)
                    {
                        response.Success = false;
                        response.Message = "Mismatch in count of Days, StartTimes, EndTimes, and Fees";
                        return response;
                    }

                    // Get or create DoctorMedicalExaminationType with MedicalExaminationTypeId = 1
                    var doctorMedicalExaminationType = await _doctorRepository.GetAll()
                        .Where(d => d.Id == doctor.Id)
                        .SelectMany(d => d.DoctorMedicalExaminationTypes)
                        .Where(dmet => dmet.MedicalExaminationTypeId == 1)
                        .FirstOrDefaultAsync();

                    if (doctorMedicalExaminationType == null)
                    {
                        doctorMedicalExaminationType = new DoctorMedicalExaminationType
                        {
                            DoctorId = doctor.Id,
                            MedicalExaminationTypeId = 1
                        };
                        _doctorRepository.GetAll()
                            .Where(d => d.Id == doctor.Id)
                            .FirstOrDefault()
                            ?.DoctorMedicalExaminationTypes.Add(doctorMedicalExaminationType);
                    }

                    _unitOfWork.Commit();

                    // Get the DoctorMedicalExaminationType Id after commit
                    doctorMedicalExaminationType = await _doctorRepository.GetAll()
                        .Where(d => d.Id == doctor.Id)
                        .SelectMany(d => d.DoctorMedicalExaminationTypes)
                        .Where(dmet => dmet.MedicalExaminationTypeId == 1)
                        .FirstOrDefaultAsync();

                    // Process each day schedule
                    for (int i = 0; i < dayList.Count; i++)
                    {
                        // Find day by NameAr
                        var dayEntity = await _dayRepository.Where(d => d.NameAr == dayList[i]).FirstOrDefaultAsync();
                        if (dayEntity == null)
                        {
                            continue; // Skip if day not found
                        }

                        // Parse times
                        if (!TryParseTime(startTimeList[i], out TimeSpan startTime) || 
                            !TryParseTime(endTimeList[i], out TimeSpan endTime))
                        {
                            continue; // Skip if time parsing fails
                        }

                        // Parse fee
                        if (!decimal.TryParse(feeList[i], NumberStyles.Any, CultureInfo.InvariantCulture, out decimal fee))
                        {
                            continue; // Skip if fee parsing fails
                        }

                        // Create new DoctorWorkingDay
                        var doctorWorkingDay = new DoctorWorkingDay
                        {
                            HealthEntityDoctorId = healthEntityDoctor.Id,
                            DayId = dayEntity.Id,
                            DoctorMedicalExaminationTypeId = doctorMedicalExaminationType.Id,
                            Inactive = false
                        };
                        healthEntityDoctor.DoctorWorkingDays.Add(doctorWorkingDay);
                        _unitOfWork.Commit();

                        // Reload to get the Id
                        doctorWorkingDay = await _healthEntityDoctorRepository.GetAll()
                            .Where(hed => hed.Id == healthEntityDoctor.Id)
                            .SelectMany(hed => hed.DoctorWorkingDays)
                            .Where(dwd => dwd.DayId == dayEntity.Id && 
                                         dwd.DoctorMedicalExaminationTypeId == doctorMedicalExaminationType.Id)
                            .FirstOrDefaultAsync();

                        // Create DoctorWorkingDayTime
                        var doctorWorkingDayTime = new DoctorWorkingDayTime
                        {
                            DoctorWorkingDayId = doctorWorkingDay.Id,
                            TimeFrom = startTime,
                            TimeTo = endTime,
                            Fees = fee,
                            Inactive = false
                        };

                        doctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);
                    }
                }

                _unitOfWork.Commit();

                response.Success = true;
                response.Data = new OperationStatues { Statues = true };
                response.Message = "Data imported successfully";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Error importing data: {ex.Message}";
                response.Data = new OperationStatues { Statues = false };
            }

            return response;
        }

        public async Task<IResponse<OperationStatues>> UpdateDoctorByNationalId(UpdateDoctorByNationalIdDto input)
        {
            var response = new Response<OperationStatues>
            {
                Data = new OperationStatues { Statues = false }
            };
            var skippedSubSpecialists = new List<string>();

            try
            {
                if (input == null || string.IsNullOrWhiteSpace(input.NationalId))
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = "NationalId is required";
                    return response;
                }

                var normalizedNationalId = input.NationalId.Trim();
               


                var certificate = _doctorCertificateRepository.GetAll().Where(x=>x.Id==input.Title).FirstOrDefault();

                if (certificate != null)
                {                                  
                        certificate.CertificateUrl = input.NationalId.Trim();
       
                    _doctorCertificateRepository.Update(certificate);
                }
                            

                _unitOfWork.Commit();

                response.Success = true;
                response.MessageCode = 200;
                response.Message = skippedSubSpecialists.Any()
                    ? $"Doctor updated successfully. Skipped unknown SubSpecialists: {string.Join(", ", skippedSubSpecialists)}"
                    : "Doctor updated successfully";
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Error updating doctor: {ex.Message}";
                response.Data = new OperationStatues { Statues = false };
            }

            return response;
        }
        public async Task<IResponse<OperationStatues>> UpdateDoctorByNationalId2(UpdateDoctorByNationalIdDto input)
        {
            var response = new Response<OperationStatues>
            {
                Data = new OperationStatues { Statues = false }
            };
            var skippedSubSpecialists = new List<string>();

            try
            {
                if (input == null || string.IsNullOrWhiteSpace(input.NationalId))
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = "NationalId is required";
                    return response;
                }

                var normalizedNationalId = input.NationalId.Trim();
                var doctor = await _doctorRepository
                    .GetAll()
                    .Include(d => d.User)
                    .FirstOrDefaultAsync(d => d.NationalId == normalizedNationalId);

                if (doctor == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = $"Doctor with NationalId '{normalizedNationalId}' not found";
                    return response;
                }

            

                doctor.UpdatedDate = DateTime.Now;

                _doctorRepository.Update(doctor);
                _unitOfWork.Commit();

                response.Success = true;
                response.MessageCode = 200;
                response.Message = skippedSubSpecialists.Any()
                    ? $"Doctor updated successfully. Skipped unknown SubSpecialists: {string.Join(", ", skippedSubSpecialists)}"
                    : "Doctor updated successfully";
                response.Data = new OperationStatues { Statues = true };
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Error updating doctor: {ex.Message}";
                response.Data = new OperationStatues { Statues = false };
            }

            return response;
        }

        public async Task<bool> CheckIfSpecialistExistsAsync(string specialistName)
        {
            if (string.IsNullOrWhiteSpace(specialistName))
                return false;

            var normalizedName = specialistName.Trim();
            try
            {
                var exists = await _specialistRepository
                    .GetAll()
                    .AnyAsync(s => s.Name == normalizedName || s.NameAr == normalizedName);
                return exists;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteDoctorSubSpecialistsByNationalIdAsync(string nationalId)
        {
            if (string.IsNullOrWhiteSpace(nationalId))
                return false;

            try
            {
                var normalizedNationalId = nationalId.Trim();
                var doctor = await _doctorRepository
                    .GetAll()
                    .FirstOrDefaultAsync(d => d.NationalId == normalizedNationalId);

                if (doctor == null)
                    return false;

                var existingSubSpecialists = await _doctorSubSpecialistRepository
                    .GetAll()
                    .Where(ds => ds.DoctorId == doctor.Id)
                    .ToListAsync();

                foreach (var existingSubSpecialist in existingSubSpecialists)
                {
                    _doctorSubSpecialistRepository.Delete(existingSubSpecialist);
                }

                if (existingSubSpecialists.Any())
                {
                    _unitOfWork.Commit();
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<IResponse<UpdateHealthEntityNamesFromExcelResultDto>> UpdateHealthEntityNamesFromExcelAsync(Stream excelStream)
        {
            var response = new Response<UpdateHealthEntityNamesFromExcelResultDto>
            {
                Data = new UpdateHealthEntityNamesFromExcelResultDto()
            };
            var result = response.Data;

            var expectedHeaders = new List<string>
            {
                "DoctorPhone",
                "HealthEntityName_EN",
                "HealthEntityName_AR"
            };

            try
            {
                ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

                using (var package = new ExcelPackage(excelStream))
                {
                    if (package.Workbook.Worksheets.Count == 0)
                    {
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = "Excel file does not contain any worksheets";
                        return response;
                    }

                    var worksheet = package.Workbook.Worksheets[0];
                    var rowCount = worksheet.Dimension?.Rows ?? 0;
                    var columnCount = worksheet.Dimension?.Columns ?? 0;

                    if (rowCount < 2)
                    {
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = "Excel file must contain at least one data row (header + data)";
                        return response;
                    }

                    var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    for (int col = 1; col <= columnCount; col++)
                    {
                        var header = worksheet.Cells[1, col].Text?.Trim();
                        if (!string.IsNullOrWhiteSpace(header) && !headerMap.ContainsKey(header))
                        {
                            headerMap[header] = col;
                        }
                    }

                    var missingHeaders = expectedHeaders
                        .Where(h => !headerMap.ContainsKey(h))
                        .ToList();

                    if (missingHeaders.Any())
                    {
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = $"Missing required columns: {string.Join(", ", missingHeaders)}";
                        return response;
                    }

                    for (int row = 2; row <= rowCount; row++)
                    {
                        var doctorPhone = worksheet.Cells[row, headerMap["DoctorPhone"]].Text?.Trim();
                        var healthEntityNameEn = worksheet.Cells[row, headerMap["HealthEntityName_EN"]].Text?.Trim();
                        var healthEntityNameAr = worksheet.Cells[row, headerMap["HealthEntityName_AR"]].Text?.Trim();

                        if (string.IsNullOrWhiteSpace(doctorPhone)
                            && string.IsNullOrWhiteSpace(healthEntityNameEn)
                            && string.IsNullOrWhiteSpace(healthEntityNameAr))
                        {
                            continue;
                        }

                        result.TotalRows++;

                        if (string.IsNullOrWhiteSpace(doctorPhone))
                        {
                            result.ErrorMessages.Add($"Row {row}: DoctorPhone is required");
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(healthEntityNameEn) || string.IsNullOrWhiteSpace(healthEntityNameAr))
                        {
                            result.ErrorMessages.Add($"Row {row}: HealthEntityName_EN and HealthEntityName_AR are required");
                            continue;
                        }

                        var normalizedPhone = NormalizeDoctorPhone(doctorPhone);
                        var doctorQuery = _doctorRepository
                            .GetAll()
                            .Include(d => d.User)
                            .Include(d => d.HealthEntityDoctors)
                                .ThenInclude(hed => hed.HealthEntity)
                            .Where(d => d.User != null && !d.User.Inactive);

                        var doctor = await doctorQuery.FirstOrDefaultAsync(d =>
                            d.User.Phone == doctorPhone || d.User.Phone == normalizedPhone);

                        if (doctor == null && !string.IsNullOrWhiteSpace(normalizedPhone))
                        {
                            var doctors = await doctorQuery
                                .Where(d => d.User.Phone != null)
                                .ToListAsync();

                            doctor = doctors.FirstOrDefault(d =>
                                NormalizeDoctorPhone(d.User.Phone) == normalizedPhone);
                        }

                        if (doctor == null)
                        {
                            result.ErrorMessages.Add($"Row {row}: Doctor with phone '{doctorPhone}' not found");
                            continue;
                        }

                        var healthEntities = doctor.HealthEntityDoctors
                            .Where(hed => !hed.Inactive && hed.HealthEntity != null && hed.HealthEntity.Inactive != true)
                            .Select(hed => hed.HealthEntity)
                            .ToList();

                        if (healthEntities.Count > 1)
                        {
                            if (!result.SkippedPhones.Contains(doctorPhone))
                            {
                                result.SkippedPhones.Add(doctorPhone);
                            }

                            continue;
                        }

                        if (healthEntities.Count == 0)
                        {
                            result.ErrorMessages.Add($"Row {row}: Doctor with phone '{doctorPhone}' has no health entities");
                            continue;
                        }

                        var healthEntity = healthEntities[0];
                        healthEntity.Name = healthEntityNameEn;
                        healthEntity.NameAr = healthEntityNameAr;
                        _healthEntityRepository.Update(healthEntity);
                        result.UpdatedCount++;
                    }

                    if (result.UpdatedCount > 0)
                    {
                        _unitOfWork.Commit();
                    }

                    response.Success = true;
                    response.MessageCode = 200;
                    response.Message = result.SkippedPhones.Any()
                        ? $"Import completed. Updated: {result.UpdatedCount}, Skipped (multiple health entities): {result.SkippedPhones.Count}"
                        : $"Import completed. Updated: {result.UpdatedCount}";
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Error processing Excel file: {ex.Message}";
            }

            return response;
        }

        private static string NormalizeDoctorPhone(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            var digits = new string(input.Where(char.IsDigit).ToArray());

            if (digits.StartsWith("0020") && digits.Length == 13)
            {
                digits = digits.Substring(3);
            }
            else if (digits.StartsWith("20") && digits.Length == 12)
            {
                digits = digits.Substring(2);
            }

            if (digits.Length == 10 && digits.StartsWith("1"))
            {
                digits = "0" + digits;
            }

            if (digits.Length == 10 && digits.StartsWith("0") && !digits.StartsWith("01"))
            {
                digits = "01" + digits.Substring(1);
            }

            return digits;
        }

        private bool TryParseTime(string timeString, out TimeSpan time)
        {
            time = TimeSpan.Zero;

            try
            {
                // Try parsing with AM/PM format
                if (DateTime.TryParse(timeString, out DateTime dateTime))
                {
                    time = dateTime.TimeOfDay;
                    return true;
                }

                // Try parsing as TimeSpan directly (HH:mm format)
                if (TimeSpan.TryParse(timeString, out time))
                {
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        public async Task<IResponse<ImportAreasFromExcelResultDto>> ImportAreasFromExcelAsync(Stream excelStream, int countryId = 1)
        {
            var response = new Response<ImportAreasFromExcelResultDto>();
            var result   = new ImportAreasFromExcelResultDto();

            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using var package   = new ExcelPackage(excelStream);
                var worksheet       = package.Workbook.Worksheets[0];
                if (worksheet == null)
                {
                    response.Success     = false;
                    response.Message     = "Excel file has no worksheets";
                    response.MessageCode = 400;
                    return response;
                }

                // Build header map (case-insensitive)
                var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int colCount  = worksheet.Dimension?.Columns ?? 0;
                for (int c = 1; c <= colCount; c++)
                {
                    var header = worksheet.Cells[1, c].Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(header))
                        headerMap[header] = c;
                }

                var required = new[] { "AreaAr", "CityAr", "AreaEn", "CityEn" };
                var missing  = required.Where(h => !headerMap.ContainsKey(h)).ToList();
                if (missing.Any())
                {
                    response.Success     = false;
                    response.Message     = $"Missing columns: {string.Join(", ", missing)}";
                    response.MessageCode = 400;
                    return response;
                }

                // Load all cities once for fast lookup
                var cities = await _cityRepository.GetAll()
                    .Where(c => !c.Inactive)
                    .ToListAsync();

                int rowCount = worksheet.Dimension?.Rows ?? 0;

                for (int row = 2; row <= rowCount; row++)
                {
                    var areaAr = worksheet.Cells[row, headerMap["AreaAr"]].Text?.Trim();
                    var cityAr = worksheet.Cells[row, headerMap["CityAr"]].Text?.Trim();
                    var areaEn = worksheet.Cells[row, headerMap["AreaEn"]].Text?.Trim();
                    var cityEn = worksheet.Cells[row, headerMap["CityEn"]].Text?.Trim();

                    // Skip empty rows
                    if (string.IsNullOrWhiteSpace(areaEn) && string.IsNullOrWhiteSpace(areaAr))
                        continue;

                    result.TotalRows++;

                    // Match city by CityEn (English name) or CityAr
                    var city = cities.FirstOrDefault(c =>
                        string.Equals(c.Name?.Trim(), cityEn, StringComparison.OrdinalIgnoreCase) ||
                        (!string.IsNullOrWhiteSpace(cityAr) && string.Equals(c.NameAr?.Trim(), cityAr, StringComparison.OrdinalIgnoreCase)));

                    if (city == null)
                    {
                        city = new City
                        {
                            Name      = cityEn,
                            NameAr    = cityAr,
                            CountryId = countryId,
                            Inactive  = false
                        };
                        await _cityRepository.AddAsync(city);
                        _unitOfWork.Commit();

                        cities.Add(city);
                        result.CitiesCreated++;
                    }

                    // Skip if area already exists (same Name + CityId)
                    var exists = await _areaRepository.GetAll()
                        .AnyAsync(a => a.CityId == city.Id &&
                                       a.Name.ToLower() == areaEn.ToLower());
                    if (exists)
                    {
                        result.Skipped++;
                        continue;
                    }

                    var area = new Area
                    {
                        Name     = areaEn,
                        NameAr   = areaAr,
                        CityId   = city.Id,
                        Inactive = false
                    };

                    await _areaRepository.AddAsync(area);
                    _unitOfWork.Commit();
                    result.Created++;
                }

                response.Data        = result;
                response.Success     = true;
                response.MessageCode = 200;
                response.Message     = $"Done — Created: {result.Created}, Skipped: {result.Skipped}, CityNotFound: {result.CityNotFound}";
            }
            catch (Exception ex)
            {
                response.Success     = false;
                response.MessageCode = 500;
                response.Message     = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<UpdateSpecialistNamesFromExcelResultDto>> UpdateSpecialistNamesFromExcelAsync(Stream excelStream)
        {
            var response = new Response<UpdateSpecialistNamesFromExcelResultDto>();
            var result   = new UpdateSpecialistNamesFromExcelResultDto();

            try
            {
                ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

                using var package = new ExcelPackage(excelStream);
                var worksheet     = package.Workbook.Worksheets[0];
                if (worksheet == null)
                {
                    response.Success     = false;
                    response.Message     = "Excel file has no worksheets";
                    response.MessageCode = 400;
                    return response;
                }

                var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                int colCount  = worksheet.Dimension?.Columns ?? 0;
                for (int c = 1; c <= colCount; c++)
                {
                    var header = worksheet.Cells[1, c].Text?.Trim();
                    if (!string.IsNullOrWhiteSpace(header))
                        headerMap[header] = c;
                }

                var required = new[] { "SpecialistId", "SpecialistNameEn", "SpecialistNameAr", "SubSpecialistId", "SubSpecialistNameEn", "SubSpecialistNameAr" };
                var missing  = required.Where(h => !headerMap.ContainsKey(h)).ToList();
                if (missing.Any())
                {
                    response.Success     = false;
                    response.Message     = $"Missing columns: {string.Join(", ", missing)}";
                    response.MessageCode = 400;
                    return response;
                }

                int rowCount = worksheet.Dimension?.Rows ?? 0;

                for (int row = 2; row <= rowCount; row++)
                {
                    var specialistIdText    = worksheet.Cells[row, headerMap["SpecialistId"]].Text?.Trim();
                    var specialistNameEn    = worksheet.Cells[row, headerMap["SpecialistNameEn"]].Text?.Trim();
                    var specialistNameAr    = worksheet.Cells[row, headerMap["SpecialistNameAr"]].Text?.Trim();
                    var subSpecialistIdText = worksheet.Cells[row, headerMap["SubSpecialistId"]].Text?.Trim();
                    var subSpecialistNameEn = worksheet.Cells[row, headerMap["SubSpecialistNameEn"]].Text?.Trim();
                    var subSpecialistNameAr = worksheet.Cells[row, headerMap["SubSpecialistNameAr"]].Text?.Trim();

                    // Update Specialist
                    if (int.TryParse(specialistIdText, out int specialistId) && specialistId > 0 &&
                        (!string.IsNullOrWhiteSpace(specialistNameEn) || !string.IsNullOrWhiteSpace(specialistNameAr)))
                    {
                        result.TotalRows++;
                        var specialist = await _specialistRepository.GetAll()
                            .FirstOrDefaultAsync(s => s.Id == specialistId && s.ParentId == null);

                        if (specialist == null)
                        {
                            result.NotFound++;
                            result.Errors.Add($"Row {row}: Specialist ID {specialistId} not found");
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(specialistNameEn)) specialist.Name   = specialistNameEn;
                            if (!string.IsNullOrWhiteSpace(specialistNameAr)) specialist.NameAr = specialistNameAr;
                            _specialistRepository.Update(specialist);
                            result.Updated++;
                        }
                    }

                    // Update SubSpecialist
                    if (int.TryParse(subSpecialistIdText, out int subSpecialistId) && subSpecialistId > 0 &&
                        (!string.IsNullOrWhiteSpace(subSpecialistNameEn) || !string.IsNullOrWhiteSpace(subSpecialistNameAr)))
                    {
                        result.TotalRows++;
                        var subSpecialist = await _specialistRepository.GetAll()
                            .FirstOrDefaultAsync(s => s.Id == subSpecialistId && s.ParentId != null);

                        if (subSpecialist == null)
                        {
                            result.NotFound++;
                            result.Errors.Add($"Row {row}: SubSpecialist ID {subSpecialistId} not found");
                        }
                        else
                        {
                            if (!string.IsNullOrWhiteSpace(subSpecialistNameEn)) subSpecialist.Name   = subSpecialistNameEn;
                            if (!string.IsNullOrWhiteSpace(subSpecialistNameAr)) subSpecialist.NameAr = subSpecialistNameAr;
                            _specialistRepository.Update(subSpecialist);
                            result.Updated++;
                        }
                    }
                }

                _unitOfWork.Commit();

                response.Data        = result;
                response.Success     = true;
                response.MessageCode = 200;
                response.Message     = $"Done — Updated: {result.Updated}, NotFound: {result.NotFound}";
            }
            catch (Exception ex)
            {
                response.Success     = false;
                response.MessageCode = 500;
                response.Message     = ex.Message;
            }

            return response;
        }
    }
}
