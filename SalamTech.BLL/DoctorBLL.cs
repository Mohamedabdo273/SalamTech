using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using Localization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Reflection;
using SalamTech.DTO.Patient;
using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.Offers;
using FluentValidation;
using SalamTech.DTO.Appointment;

namespace SalamTech.BLL
{
    public class DoctorBLL : BaseBLL, IDoctorBLL
    {

        private IRepository<Doctor> _doctorRepository;
        private IRepository<PatientFavoirtDoctor> _patientFavoirtDoctorRepository;
        private IRepository<Patient> _patientRepository;
        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private IRepository<DoctorCertificate> _doctorCertificateRepository;
        private IRepository<DoctorDocument> _doctorDocumentRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private IRepository<Specialist> _SpecialistRepository;
        private IRepository<HealthEntity> _healthEntityRepository;
        private IRepository<HealthEntityGallery> _healthEntityGalleryRepository;
        private IRepository<DoctorWorkingDay> _doctorWorkingDayRepository;
        private IRepository<DoctorMedicalExaminationType> _doctorMedicalExaminationTypeRepository;
        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        DoctorWorkingDay HealthEntityDoctorWorkingDay;
        private IRepository<Day> _dayRepository;
        private IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private IRepository<LegalDocumentType> _legalDocumentTypeRepository;
        private IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private IRepository<HealthEntityService> _healthEntityServiceRepository;
        private IRepository<User> _userRepository;
        private IRepository<ChangeLog> _changeLogRepository;
        private IRepository<HealthEntity_Offers> _healthEntity_OffersRepository;
        private IRepository<ChangeLog_Details> _ChangeLog_DetailsRepository;
        private IRepository<Insurance_Companies> _insurance_CompaniesRepository;
        private IRepository<HealthEntity_InsuranceCompanies> _healthEntity_InsuranceCompaniesRepository;
        private IRepository<HealthEntityOffer_Images> _healthEntityOffer_ImagesRepository;
        private readonly INotificationService _notificationSrv;
        private IRepository<Specialist> _specialistRepository;
        private IRepository<SeniorityLevel> _seniorityLevelRepository;
        private IRepository<Area> _areaRepository;
        private IRepository<City> _cityRepository;
        private IRepository<Country> _countryRepository;
        private IRepository<Service> _serviceRepository;
        private IRepository<Offer_Categories> _offer_CategoriesRepository;
        private IRepository<Poly_owner> _Poly_ownerRepository;
        private IRepository<Poly_info> _Poly_infoRepository;
        private IRepository<features> _featuresRepository;
        private IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private IRepository<HealthEntityVideos> _healthEntityVideosRepository;
        private IRepository<Doctor_Videos> _doctor_VideosRepository;
        private IRepository<QandA_Answers> _qandaAnswersRepository;
        private readonly IRepository<Related_Spec> _related_SpecRepository;
        private IRepository<QandA> _qandaRepository;

        private IRepository<Related_Areas> _related_AreasRepository;


        INotificationService notificationSrv;
        int? doctorId;
        public DoctorBLL(IUnitOfWork unitOfWork, IMapper mapper, IRepository<Doctor> doctorRepository
            , IRepository<DoctorDocument> doctorDocumentRepository
            , IRepository<DoctorCertificate> doctorCertificateRepository,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository,
            IRepository<Specialist> SpecialistRepository,

            IRepository<HealthEntity> healthEntityRepository,
            IRepository<QandA> qandARepository,
            IRepository<HealthEntityGallery> healthEntityGalleryRepository,
            IRepository<DoctorWorkingDay> doctorWorkingDayRepository,
            IRepository<DoctorMedicalExaminationType> doctorMedicalExaminationTypeRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<Day> dayRepository,
                      IRepository<Related_Areas> related_AreasRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IRepository<LegalDocumentType> legalDocumentTypeRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<HealthEntityService> healthEntityServiceRepository,
            IRepository<PatientAppointment> patientAppointmentRepository,
            IRepository<User> UserRepository,
            IRepository<ChangeLog> changeLogRepository,
            IRepository<ChangeLog_Details> changeLog_DetailsRepository,
            IRepository<Patient> patientRepository,
            IRepository<HealthEntity_Offers> healthEntity_OffersRepository
            , IRepository<PatientFavoirtDoctor> patientFavoirtDoctorRepository
            , IRepository<Insurance_Companies> insurance_CompaniesRepository
            , IRepository<HealthEntity_InsuranceCompanies> healthEntity_InsuranceCompaniesRepository
            , IRepository<HealthEntityOffer_Images> healthEntityOffer_ImagesRepository,
          IRepository<SeniorityLevel> seniorityLevelRepository,
         IRepository<Offer_Categories> offer_CategoriesRepository,
         IRepository<Area> areaRepository,
         IRepository<City> cityRepository,
         IRepository<Country> countryRepository,
         IRepository<Service> serviceRepository,
         IRepository<Poly_owner> Poly_ownerRepository,
         IRepository<Poly_info> Poly_infoRepository,
         IRepository<features> featuresRepository,
         IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
         IRepository<HealthEntityVideos> healthEntityVideosRepository,
         IRepository<Doctor_Videos> doctor_VideosRepository,
            IRepository<QandA_Answers> qandaAnswersRepository,
            IRepository<Related_Spec> related_SpecRepository


            , INotificationService notificationSrv
            ) : base(mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _qandaRepository = qandARepository;
            _doctorRepository = doctorRepository;
            _doctorDocumentRepository = doctorDocumentRepository;
            _doctorDocumentRepository = doctorDocumentRepository;
            _doctorCertificateRepository = doctorCertificateRepository;
            _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityGalleryRepository = healthEntityGalleryRepository;
            _doctorWorkingDayRepository = doctorWorkingDayRepository;
            _doctorMedicalExaminationTypeRepository = doctorMedicalExaminationTypeRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _dayRepository = dayRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _legalDocumentTypeRepository = legalDocumentTypeRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _userRepository = UserRepository;
            _changeLogRepository = changeLogRepository;
            _ChangeLog_DetailsRepository = changeLog_DetailsRepository;
            _SpecialistRepository = SpecialistRepository;
            _patientRepository = patientRepository;
            _related_AreasRepository = related_AreasRepository;
            _patientFavoirtDoctorRepository = patientFavoirtDoctorRepository;
            _insurance_CompaniesRepository = insurance_CompaniesRepository;
            _healthEntity_InsuranceCompaniesRepository = healthEntity_InsuranceCompaniesRepository;
            _healthEntity_OffersRepository = healthEntity_OffersRepository;
            _healthEntityOffer_ImagesRepository = healthEntityOffer_ImagesRepository;
            _seniorityLevelRepository = seniorityLevelRepository;
            _offer_CategoriesRepository = offer_CategoriesRepository;
            _areaRepository = areaRepository;
            _cityRepository = cityRepository;
            _countryRepository = countryRepository;
            _serviceRepository = serviceRepository;
            _Poly_infoRepository = Poly_infoRepository;
            _Poly_ownerRepository = Poly_ownerRepository;
            _notificationSrv = notificationSrv;
            _qandaAnswersRepository = qandaAnswersRepository;
            this._related_SpecRepository = related_SpecRepository;
            _healthEntityVideosRepository = healthEntityVideosRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
            _featuresRepository = featuresRepository;
            _doctor_VideosRepository = doctor_VideosRepository;
        }
        public IResponse<PagedResultDto<GetDoctorDto>> GetALLDoctors(DoctorSearchDto doctorSearchDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = doctorSearchDto.MaxResultCount;
            pagedDto.SkipCount = doctorSearchDto.SkipCount;

            var response = new Response<PagedResultDto<GetDoctorDto>>();

            var result = GetPagedList<GetDoctorDto, Doctor, DateTime>
                (pagedDto, _doctorRepository, x => x.CreatedDate ?? DateTime.Now,
                x => x.User.Inactive == false && ((x.FullName.Contains(doctorSearchDto.Search))
                || (x.FullNameAr.Contains(doctorSearchDto.Search))
                || (x.User.Phone.Contains(doctorSearchDto.Search))
                 || (x.SyndicateId.Contains(doctorSearchDto.Search))
                )
                || doctorSearchDto.Search == null, "Desc");
            response.Data = result;
            return response;


        }
        public async Task<IResponse<List<GetDoctorExportDto>>> GetDoctorList()
        {
            var doctorList = _doctorRepository.GetAll().AsNoTracking();
            var response = new Response<List<GetDoctorExportDto>>();
            var retList = new List<GetDoctorExportDto>();
            foreach (var item in doctorList)
            {
                GetDoctorExportDto doctorExportDto = new GetDoctorExportDto();
                doctorExportDto.FullName = item.FullName;
                doctorExportDto.SpecialistName = _SpecialistRepository.GetById(item.SpecialistId ?? 0).Name;
                var clinics = _healthEntityDoctorRepository.Where(a => a.DoctorId == item.Id && a.HealthEntity.IsApproved != false).Select(a => a.HealthEntity).ToList();
                var areas = clinics.Select(a => a.Area);
                var phones = clinics.Select(a => a.HealthEntityPhones);
                doctorExportDto.ClinicNames = clinics.Select(i => i.Name).ToList();
                doctorExportDto.ClinicAreas = areas.Select(i => i.Name).ToList();
                // doctorExportDto.ClinicPhones = phones.Select(a=>a.SelectMany(a=>a.Phone)).ToList().Select(a=>a.ph);
                doctorExportDto.StatusName = item.StatusId == 1 ? "Approved" : "In Review";

            }
            response.Data = retList;
            response.Success = true;
            return response;

        }
        /// <summary>
        /// create doctor profile
        /// </summary>
        /// <param name="createProfileDto"></param>
        /// <returns>DoctorProfileStatusDto</returns>

        public async Task<IResponse<DoctorProfileStatusDto>> CreateProfile(createProfileDto createProfileDto, int userId, string imageUrl, bool CSUser)
        {

            var response = new Response<DoctorProfileStatusDto>();
            var validator = new DoctorProfileValidationDto();
            var result = validator.Validate(createProfileDto);
            if (result.IsValid)
            {
                try
                {
                    var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                    if (doctorEntity == null)
                    {
                        var doctor = _mapper.Map<Doctor>(createProfileDto);
                        doctor.UserId = userId;
                        doctor.Image = imageUrl;
                        if (createProfileDto.Birthday == null && createProfileDto.BirthdayStr != "")
                            doctor.Birthday = Convert.ToDateTime(toEnglishNumber(createProfileDto.BirthdayStr));
                        if (createProfileDto.DoctorSubSpecialist != null)
                        {
                            for (int i = 0; i < createProfileDto.DoctorSubSpecialist.Count; i++)
                            {
                                DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                                doctorSubSpecialist.SubSpecialistId = createProfileDto.DoctorSubSpecialist[i];
                                doctor.DoctorSubSpecialists.Add(doctorSubSpecialist);

                            }
                        }
                        doctor.FullName = createProfileDto.FirstName + "*" + createProfileDto.MiddelName + "*" + createProfileDto.LastName;
                        doctor.FullNameAr = createProfileDto.FirstNameAr + "*" + createProfileDto.MiddelNameAr + "*" + createProfileDto.LastNameAr;
                        doctor.Code = Guid.NewGuid().ToString();
                        if (CSUser)
                        {
                            doctor.StatusId = (int)DoctorStatus.Approve;
                            doctor.ProfileStatus = 4;


                        }

                        else
                        {
                            doctor.StatusId = (int)DoctorStatus.InReview;
                            doctor.ProfileStatus = 1;
                        }

                        var birthDate = toEnglishNumber(createProfileDto.Birthday.ToString());
                        doctor.Birthday = Convert.ToDateTime(birthDate);
                        var outputEntity = await _doctorRepository.AddAsync(doctor);

                        _unitOfWork.Commit();
                        //ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                        //    _doctorSubSpecialistRepository, _doctorDocumentRepository,_healthEntityRepository,_healthEntityDoctorRepository,
                        //    _mapper, _unitOfWork);
                        //bll.CreateLog(createProfileDto, null, EnumChange.Doctor, doctor.Id, userId, imageUrl, "");

                        response.Data = _mapper.Map<DoctorProfileStatusDto>(outputEntity.Entity);
                        response.Success = true;
                        response.MessageCode = 200;
                        response.Message = "Success";
                    }
                    else
                    {
                        response.Success = false;
                        response.MessageCode = 500;
                        response.Message = "Already Exist";
                    }

                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ex.Message;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }
        // Added Change log when approved
        public async Task<IResponse<DoctorProfileStatusDto>> CreateExtraDoctorProfileInfo(CreateExtraInfo createExtraInfo, int userId)
        {
            var response = new Response<DoctorProfileStatusDto>();
            var validator = new ExtraDoctorProfileValidationDto();
            var result = validator.Validate(createExtraInfo);
            if (result.IsValid)
            {
                Doctor doctorEntity = null;
                try
                {
                    var userEntity = await _userRepository.GetByIdAsync(userId);

                    if (userEntity.UserTypeId == 4)
                    {
                        if (createExtraInfo.DoctorID.HasValue)
                        {
                            doctorEntity = await _doctorRepository.GetAsync(doc => doc.Id == createExtraInfo.DoctorID.Value);
                            var en = _mapper.Map(createExtraInfo, doctorEntity);
                            List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
                            if (createExtraInfo.DoctorSubSpecialist != null)
                            {

                                for (int i = 0; i < createExtraInfo.DoctorSubSpecialist.Count; i++)
                                {

                                    DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                                    doctorSubSpecialist.SubSpecialistId = createExtraInfo.DoctorSubSpecialist[i];
                                    doctorSubSpecialist.DoctorId = doctorEntity.Id;
                                    listDoctorSubSpecialist.Add(doctorSubSpecialist);
                                }


                            }
                            if (doctorEntity.ProfileStatus < 2)
                                doctorEntity.ProfileStatus = 2;
                            _doctorSubSpecialistRepository.UpdateCrossTable(listDoctorSubSpecialist, p => p.DoctorId == doctorEntity.Id, "DoctorSubSpecialists");

                        }
                        else
                        {

                        }
                    }
                    else
                    {
                        doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                        if (doctorEntity.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                        {
                            var en = _mapper.Map(createExtraInfo, doctorEntity);
                            List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
                            if (createExtraInfo.DoctorSubSpecialist != null)
                            {

                                for (int i = 0; i < createExtraInfo.DoctorSubSpecialist.Count; i++)
                                {

                                    DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                                    doctorSubSpecialist.SubSpecialistId = createExtraInfo.DoctorSubSpecialist[i];
                                    doctorSubSpecialist.DoctorId = doctorEntity.Id;
                                    listDoctorSubSpecialist.Add(doctorSubSpecialist);
                                }


                            }
                            if (doctorEntity.ProfileStatus < 2)
                                doctorEntity.ProfileStatus = 2;
                            _doctorSubSpecialistRepository.UpdateCrossTable(listDoctorSubSpecialist, p => p.DoctorId == doctorEntity.Id, "DoctorSubSpecialists");
                        }
                        else
                        {
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                            bll.CreateLog(createExtraInfo, doctorEntity, EnumChange.Doctor, doctorEntity.Id, userId, "", userEntity.Email, 0);
                            // var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);

                            doctorEntity.DoctorInfo = createExtraInfo.DoctorInfo;
                            doctorEntity.DoctorInfoAr = createExtraInfo.DoctorInfoAr;
                            response.Success = true;
                            response.MessageCode = 201;
                        }

                    }
                    response.Data = _mapper.Map<DoctorProfileStatusDto>(doctorEntity);
                    response.Success = true;
                    response.MessageCode = 200;
                    response.Message = "Success";

                    _unitOfWork.Commit();

                }


                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;

                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }

            return response;
        }
        /// <summary>
        /// Update doctor profile
        /// </summary>
        /// <param name="updateDoctorProfileDto"></param>
        /// <returns></returns>
        private static List<ChangeLog_Details> GetPropertyValues(Object Oldobj, object newObj)
        {
            var changes = new List<ChangeLog_Details>();
            Type t = Oldobj.GetType();

            PropertyInfo[] props = t.GetProperties();
            var l = props.Length;

            foreach (var prop in props)
                if (prop.GetIndexParameters().Length == 0)
                {
                    var n1 = prop.Name;

                    try
                    {
                        var Oldv = prop.GetValue(Oldobj);
                        var newV = newObj.GetType().GetProperties().Where(a => a.Name == n1).FirstOrDefault().GetValue(newObj);
                        if (Oldv.ToString() != newV.ToString())
                        {
                            ChangeLog_Details log_Details = new ChangeLog_Details();
                            log_Details.FieldName = n1;
                            log_Details.NewValue = newV.ToString();
                            log_Details.OldValue = Oldv.ToString();
                            changes.Add(log_Details);
                        }

                    }
                    catch (Exception ex)
                    {

                    }
                }

                else
                {
                    var n1 = prop.Name;
                    var n2 = prop.PropertyType.Name;
                    var v = prop.GetValue(Oldobj);
                }
            return changes;
        }
        //Added Change log
        public async Task<IResponse<DoctorProfileStatusDto>> UpdateProfile(UpdateDoctorProfileDto updateDoctorProfileDto, int userId, string imageUrl)
        {

            var response = new Response<DoctorProfileStatusDto>();
            var validator = new DoctorUpdateProfileValidationDto();
            var result = validator.Validate(updateDoctorProfileDto);

            if (result.IsValid)
            {
                try
                {
                    var userEntity = await _userRepository.GetByIdAsync(userId);


                    var doctorEntity = _doctorRepository.Where(doc => doc.UserId == userId).FirstOrDefault();
                    var doctorOldEntity = _doctorRepository.Where(doc => doc.UserId == userId).AsNoTracking().FirstOrDefault();




                    if (doctorEntity.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                    {
                        var en = _mapper.Map(updateDoctorProfileDto, doctorEntity);
                        doctorEntity.FullNameAr = updateDoctorProfileDto.FirstNameAr + "*" + updateDoctorProfileDto.MiddelNameAr + "*" + updateDoctorProfileDto.LastNameAr;
                        doctorEntity.FullName = updateDoctorProfileDto.FirstName + "*" + updateDoctorProfileDto.MiddelName + "*" + updateDoctorProfileDto.LastName;
                        if (updateDoctorProfileDto.Birthday == null && updateDoctorProfileDto.BirthdayStr != "")
                            doctorEntity.Birthday = Convert.ToDateTime(toEnglishNumber(updateDoctorProfileDto.BirthdayStr));



                        if (!string.IsNullOrEmpty(imageUrl))
                        {
                            doctorEntity.Image
                             = imageUrl;
                            doctorEntity.UpdatedDate = DateTime.Now;
                        }
                        List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
                        if (updateDoctorProfileDto.DoctorSubSpecialist != null)
                        {

                            for (int i = 0; i < updateDoctorProfileDto.DoctorSubSpecialist.Count; i++)
                            {

                                DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                                doctorSubSpecialist.SubSpecialistId = updateDoctorProfileDto.DoctorSubSpecialist[i];
                                doctorSubSpecialist.DoctorId = doctorEntity.Id;
                                listDoctorSubSpecialist.Add(doctorSubSpecialist);
                            }


                        }
                        _doctorSubSpecialistRepository.UpdateCrossTable(listDoctorSubSpecialist, p => p.DoctorId == doctorEntity.Id, "DoctorSubSpecialists");
                        //ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                        //       _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                        //       _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                        //       _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                        //      _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                        //       _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                        //bll.CreateLog(updateDoctorProfileDto, doctorOldEntity, EnumChange.Doctor, doctorEntity.Id, userId, imageUrl, userEntity.Email, 1);
                        response.Success = true;

                        response.MessageCode = 200;
                    }
                    else
                    {
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                        bll.CreateLog(updateDoctorProfileDto, doctorEntity, EnumChange.Doctor, doctorEntity.Id, userId, imageUrl, userEntity.Email, 0);
                        // var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);

                        doctorEntity.DoctorInfo = updateDoctorProfileDto.DoctorInfo;
                        doctorEntity.DoctorInfoAr = updateDoctorProfileDto.DoctorInfoAr;
                        response.Success = true;
                        response.MessageCode = 201;
                    }
                    //var changes=  GetPropertyValues(doctorEntity, doctorEntit1y);
                    //  if(changes.Count>0)
                    //  {

                    //  }
                    _unitOfWork.Commit();
                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ex.Message + " " + ex.InnerException.Message;
                }




            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }


        /// <summary>
        /// Get doctor profile data
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public async Task<IResponse<GetDoctorProfileDto>> GetDoctorProfile(int userId, string lang)
        {
            var response = new Response<GetDoctorProfileDto>();
            try
            {
                var outputEntity = await _doctorRepository.GetAsync(us => us.UserId == userId);
                if (outputEntity != null)
                {
                    response.Data = _mapper.Map<GetDoctorProfileDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                    var doctorFullName = outputEntity.FullName.Split("*");

                    response.Data.Birthday = response.Data.Birthday;
                    response.Data.BirthdayStr = response.Data.Birthday.ToString().Substring(0, 10);
                    var doctorFullNameAr = outputEntity.FullNameAr.Split("*");
                    if (doctorFullName.Length > 0)
                        response.Data.FirstName = doctorFullName[0];
                    if (doctorFullName.Length > 1)
                        response.Data.MiddelName = doctorFullName[1];
                    if (doctorFullName.Length > 2)
                        response.Data.LastName = doctorFullName[2];
                    if (doctorFullNameAr.Length > 0)
                        response.Data.FirstNameAr = doctorFullNameAr[0];
                    if (doctorFullNameAr.Length > 1)
                        response.Data.MiddelNameAr = doctorFullNameAr[1];
                    if (doctorFullNameAr.Length > 2)
                        response.Data.LastNameAr = doctorFullNameAr[2];
                    if (outputEntity.DoctorSubSpecialists != null)
                    {
                        response.Data.DoctorSubSpecialist = new List<int>();
                        if (outputEntity.DoctorSubSpecialists.Count > 0)
                        {
                            for (int i = 0; i < outputEntity.DoctorSubSpecialists.Count; i++)
                            {
                                response.Data.DoctorSubSpecialist.Add(outputEntity.DoctorSubSpecialists.ElementAt(i).SubSpecialistId);
                            }
                        }
                    }
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = ErrorMessage.CreateDoctorProfileFirst;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }

            return response;




        }
        public async Task<IResponse<GetDoctorProfileDto>> GetDoctorProfileByDoctorId(int doctorId, int UserID, string lang)
        {
            var response = new Response<GetDoctorProfileDto>();
            try
            {
                bool IsFav = false;
                if (UserID != 0)
                {
                    var userEntity = await _userRepository.GetByIdAsync(UserID);

                    if (userEntity.UserTypeId == 3)
                    {
                        var PatEntity = _patientRepository.Where(a => a.UserId == UserID).FirstOrDefault();
                        var FavEntity = _patientFavoirtDoctorRepository.Where(a => a.DoctorId == doctorId && a.PatientId == PatEntity.Id && a.IsFavoirt == true).FirstOrDefault();
                        if (FavEntity != null)
                            IsFav = true;
                    }
                }
                var outputEntity = _doctorRepository.Where(a => a.Id == doctorId).Include("HealthEntityDoctors").Include("HealthEntityDoctors.HealthEntity").FirstOrDefault();
                // var doctorClinics = await _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(doc => doc.HealthEntity).ToListAsync();
                var clinics = _mapper.Map<List<GetDoctorClinicDto>>(outputEntity.HealthEntityDoctors.Where(a => a.HealthEntity.IsApproved != false).Select(a => a.HealthEntity), opts => opts.Items["Lang"] = lang);
                var docdto = _mapper.Map<GetDoctorProfileDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                docdto.clinicDtos = new List<GetDoctorClinicDto>();
                var subSpecialists = _doctorSubSpecialistRepository
               .Where(a => a.DoctorId == doctorId)
               .GroupBy(a => new { id = a.SubSpecialistId, name = lang == "en" ? a.SubSpecialist.Name : a.SubSpecialist.NameAr })
               .Select(a => new Sub_SpecialistList
               {
                   Id = a.Key.id,
                   Name = a.Key.name
               }).ToList();

                docdto.Sub_SpecialistList = subSpecialists;
                docdto.clinicDtos.AddRange(clinics);
                response.Data = docdto;
                var doctorFullName = outputEntity.FullName.Split("*");
                var doctorFullNameAr = outputEntity.FullNameAr.Split("*");
                response.Data.BirthdayStr = response.Data.Birthday.ToString().Substring(0, 10);
                response.Data.FirstName = doctorFullName[0];
                response.Data.MiddelName = doctorFullName[1];
                response.Data.IsFavoiritDoctor = IsFav;
                if (doctorFullName.Length > 2)
                {
                    response.Data.LastName = doctorFullName[2];
                }
                response.Data.FirstNameAr = doctorFullNameAr[0];
                response.Data.MiddelNameAr = doctorFullNameAr[1];
                if (doctorFullNameAr.Length > 2)
                {
                    response.Data.LastNameAr = doctorFullNameAr[2];
                }
                if (outputEntity.DoctorSubSpecialists != null)
                {
                    response.Data.DoctorSubSpecialist = new List<int>();
                    for (int i = 0; i < outputEntity.DoctorSubSpecialists.Count; i++)
                    {
                        response.Data.DoctorSubSpecialist.Add(outputEntity.DoctorSubSpecialists.ElementAt(i).SubSpecialistId);
                    }
                }
                List<MedicalExamationTypeDto> medicalExamationTypeDtos = new List<MedicalExamationTypeDto>();
                var meds = _doctorMedicalExaminationTypeRepository
                    .Where(a => a.DoctorId == doctorId)
                    .GroupBy(a => new { id = a.MedicalExaminationTypeId, name = lang == "en" ? a.MedicalExaminationType.Name : a.MedicalExaminationType.NameAr, image = a.MedicalExaminationType.Image })
                    .Select(a => new MedicalExamationTypeDto
                    {
                        Id = a.Key.id,
                        Name = a.Key.name,
                        Image = a.Key.image
                    }).ToList();

                // إضافة الأنواع إلى الـ DTO
                response.Data.MedicalExamationTypes = meds;


            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;





        }

        public async Task<IResponse<GetDoctorProfileAndClinicDto>> GetDoctorProfileByDoctorIdAndClinicID(int doctorId, int ClinicID, int UserID, string lang)
        {
            var response = new Response<GetDoctorProfileAndClinicDto>();
            try
            {
                bool IsFav = false;
                if (UserID != 0)
                {
                    var userEntity = await _userRepository.GetByIdAsync(UserID);

                    if (userEntity.UserTypeId == 3)
                    {
                        var PatEntity = _patientRepository.Where(a => a.UserId == UserID).FirstOrDefault();
                        var FavEntity = _patientFavoirtDoctorRepository.Where(a => a.DoctorId == doctorId && a.PatientId == PatEntity.Id && a.IsFavoirt == true).FirstOrDefault();
                        if (FavEntity != null)
                            IsFav = true;
                    }
                }
                var outputEntity = _doctorRepository.Where(a => a.Id == doctorId).Include("HealthEntityDoctors").Include("HealthEntityDoctors.HealthEntity").FirstOrDefault();
                // var doctorClinics = await _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(doc => doc.HealthEntity).ToListAsync();
                var clinics = _mapper.Map<List<GetDoctorClinicDto>>(outputEntity.HealthEntityDoctors.Where(a => a.HealthEntity.IsApproved != false).Select(a => a.HealthEntity), opts => opts.Items["Lang"] = lang);
                var docdto = _mapper.Map<GetDoctorProfileAndClinicDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                docdto.clinicDtos = new List<GetDoctorClinicDto>();
                clinics = clinics.Where(a => a.ClinicId != ClinicID).ToList();
                foreach (var item in clinics)
                {
                    var Hfeatures = _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == item.ClinicId).ToList().Select(a => a.featureID);
                    var Ins = _healthEntity_InsuranceCompaniesRepository.Where(a => a.Id == item.ClinicId).Select(a => a.InsCompanyID).ToList();
                    if (lang == "en")
                    {
                        var features = _featuresRepository.Where(a => Hfeatures.Contains(a.Id)).Select(a => a.Name).ToList();
                        item.Features = features;
                        var InsComp = _insurance_CompaniesRepository.Where(a => Ins.Contains(a.ID)).Select(a => a.Name).ToList();
                        item.Insurance = InsComp;
                    }
                    else
                    {
                        var features = _featuresRepository.Where(a => Hfeatures.Contains(a.Id)).Select(a => a.NameAr).ToList();
                        item.Features = features;
                        var InsComp = _insurance_CompaniesRepository.Where(a => Ins.Contains(a.ID)).Select(a => a.NameAr).ToList();
                        item.Insurance = InsComp;
                    }

                }
                docdto.clinicDtos.AddRange(clinics);
                var CurrClinic = _healthEntityRepository.GetById(ClinicID);
                docdto.CurrentClinicDtos = _mapper.Map<GetDoctorClinicDto>(CurrClinic, opts => opts.Items["Lang"] = lang);

                var CurrHfeatures = _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == CurrClinic.Id).Select(a => a.featureID).ToList();
                var CurrIns = _healthEntity_InsuranceCompaniesRepository.Where(a => a.HealthEntityID == CurrClinic.Id).Select(a => a.InsCompanyID).ToList();
                if (lang == "en")
                {
                    var features = _featuresRepository.Where(a => CurrHfeatures.Contains(a.Id)).Select(a => a.Name).ToList();
                    docdto.CurrentClinicDtos.Features = features;
                    var InsComp = _insurance_CompaniesRepository.Where(a => CurrIns.Contains(a.ID)).Select(a => a.Name).ToList();
                    docdto.CurrentClinicDtos.Insurance = InsComp;
                }
                else
                {
                    var features = _featuresRepository.Where(a => CurrHfeatures.Contains(a.Id)).Select(a => a.NameAr).ToList();
                    docdto.CurrentClinicDtos.Features = features;
                    var InsComp = _insurance_CompaniesRepository.Where(a => CurrIns.Contains(a.ID)).Select(a => a.NameAr).ToList();
                    docdto.CurrentClinicDtos.Insurance = InsComp;
                }


                response.Data = docdto;
                var doctorFullName = outputEntity.FullName.Split("*");
                var doctorFullNameAr = outputEntity.FullNameAr.Split("*");
                response.Data.BirthdayStr = response.Data.Birthday.ToString().Substring(0, 10);
                response.Data.FirstName = doctorFullName[0];
                if (doctorFullName.Length > 1)
                {
                    response.Data.MiddelName = doctorFullName[1];
                }
                response.Data.IsFavoiritDoctor = IsFav;
                if (doctorFullName.Length > 2)
                {
                    response.Data.LastName = doctorFullName[2];
                }
                response.Data.FirstNameAr = doctorFullNameAr[0];
                if (doctorFullNameAr.Length > 1)
                {
                    response.Data.MiddelNameAr = doctorFullNameAr[1];
                }
                if (doctorFullNameAr.Length > 2)
                {
                    response.Data.LastNameAr = doctorFullNameAr[2];
                }
                if (outputEntity.DoctorSubSpecialists != null)
                {
                    response.Data.DoctorSubSpecialist = new List<int>();
                    for (int i = 0; i < outputEntity.DoctorSubSpecialists.Count; i++)
                    {
                        response.Data.DoctorSubSpecialist.Add(outputEntity.DoctorSubSpecialists.ElementAt(i).SubSpecialistId);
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
        //Added Chnge log
        public async Task<IResponse<GetDoctorDocumentDto>> CreateDoctorDocument(CreateDoctorDocumentDto doctorDocumentDto, int userId, string documentUrl, bool IsCSUser = false)
        {
            var response = new Response<GetDoctorDocumentDto>();
            var validator = new DoctorDocumentDtoValidation();
            var result = validator.Validate(doctorDocumentDto);

            if (result.IsValid)
            {
                try
                {
                    var doctor = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                    if (doctor != null)
                    {
                        if (doctor.StatusId == (int)DoctorStatus.InReview || IsCSUser)
                        {
                            var doctorDocument = _mapper.Map<DoctorDocument>(doctorDocumentDto);
                            doctorDocument.DoctorId = doctor.Id;
                            var _docUrl = documentUrl;
                            if (!string.IsNullOrWhiteSpace(_docUrl))
                            {
                                var idx = _docUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0 && _docUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    _docUrl = _docUrl.Substring(0, idx) + "/wwwroot" + _docUrl.Substring(idx);
                                }
                            }
                            doctorDocument.DocumentUrl = _docUrl;
                            var outputEntity = await _doctorDocumentRepository.AddAsync(doctorDocument);
                            _unitOfWork.Commit();
                            var legalDocumentTypes = _legalDocumentTypeRepository.Where(sa => sa.Csdocumnet == IsCSUser).AsQueryable();
                            var DocDocum = _doctorDocumentRepository.Where(a => a.DoctorId == doctor.Id);
                            var uploaded = true;
                            foreach (var item in legalDocumentTypes)
                            {
                                var required = item.RequiredImages ?? 1;
                                var uplaodeDoc = DocDocum.Where(a => a.LegalDocumentTypeId == item.Id).ToList();
                                if (uplaodeDoc.Count() < required)
                                {
                                    uploaded = false;
                                    break;
                                }
                            }
                            if (doctor.ProfileStatus <= 3 && uploaded)
                            {
                                doctor.ProfileStatus = 4;
                            }

                            _unitOfWork.Commit();

                            var data = _mapper.Map<GetDoctorDocumentDto>(outputEntity.Entity);
                            var HD = _healthEntityDoctorRepository.Where(a => a.DoctorId == doctor.Id);
                            if (HD != null && HD.Count() > 0)
                            {
                                var HE = _healthEntityRepository.GetById(HD.FirstOrDefault().HealthEntityId);
                                if (HE.Poly_infoID != null && HE.Poly_infoID > 0)
                                    data.IsPolyClinic = true;
                            }
                            response.Data = data;
                            response.Success = true;
                            response.MessageCode = 200;
                        }
                        else
                        {
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                            var doctorEntityOld = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                            bll.CreateLog(doctorDocumentDto, null, EnumChange.DoctorDocuments, doctor.Id, userId, documentUrl);
                            response.Data = null;
                            response.Success = true;
                            response.MessageCode = 201;
                        }


                        // 
                    }
                    else
                    {
                        string errorMessages = ErrorMessage.CreateDoctorProfileFirst;
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = errorMessages;
                    }
                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;

        }

        public async Task<IResponse<GetDoctorDocumentDto>> CreateDoctorDocumentPolyClinic(CreateDoctorDocumentPolyClinicDto doctorDocumentDto, string documentUrl)
        {
            var response = new Response<GetDoctorDocumentDto>();
            var validator = new DoctorDocumentDtoValidation();


            try
            {
                var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorDocumentDto.DoctorID);
                if (doctor != null)
                {
                    //if (doctor.StatusId == (int)DoctorStatus.InReview || IsCSUser)
                    //{
                    var doctorDocument = _mapper.Map<DoctorDocument>(doctorDocumentDto);
                    doctorDocument.DoctorId = doctor.Id;
                    var _docUrl = documentUrl;
                    if (!string.IsNullOrWhiteSpace(_docUrl))
                    {
                        var idx = _docUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                        if (idx >= 0 && _docUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                        {
                            _docUrl = _docUrl.Substring(0, idx) + "/wwwroot" + _docUrl.Substring(idx);
                        }
                    }
                    doctorDocument.DocumentUrl = _docUrl;
                    var outputEntity = await _doctorDocumentRepository.AddAsync(doctorDocument);
                    _unitOfWork.Commit();
                    var legalDocumentTypes = _legalDocumentTypeRepository.Where(sa => sa.Csdocumnet == false).AsQueryable();
                    var DocDocum = _doctorDocumentRepository.Where(a => a.DoctorId == doctor.Id);
                    var uploaded = true;
                    foreach (var item in legalDocumentTypes)
                    {
                        var required = item.RequiredImages ?? 1;
                        var uplaodeDoc = DocDocum.Where(a => a.LegalDocumentTypeId == item.Id).ToList();
                        if (uplaodeDoc.Count() < required)
                        {
                            uploaded = false;
                            break;
                        }
                    }
                    if (doctor.ProfileStatus <= 3 && uploaded)
                    {
                        doctor.ProfileStatus = 4;
                    }

                    _unitOfWork.Commit();

                    var data = _mapper.Map<GetDoctorDocumentDto>(outputEntity.Entity);
                    var HD = _healthEntityDoctorRepository.Where(a => a.DoctorId == doctor.Id);
                    if (HD != null && HD.Count() > 0)
                    {
                        var HE = _healthEntityRepository.GetById(HD.FirstOrDefault().HealthEntityId);
                        if (HE.Poly_infoID != null && HE.Poly_infoID > 0)
                            data.IsPolyClinic = true;
                    }
                    response.Data = data;
                    response.Success = true;
                    response.MessageCode = 200;
                    //}
                    //else
                    //{
                    //    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                    //    _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                    //    _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                    //    _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                    //  _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository,
                    //    _mapper, _unitOfWork);
                    //    var doctorEntityOld = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                    //    bll.CreateLog(doctorDocumentDto, null, EnumChange.DoctorDocuments, doctor.Id, userId, documentUrl);
                    //    response.Data = null;
                    //    response.Success = true;
                    //    response.MessageCode = 201;
                    //}


                    // 
                }
                else
                {
                    string errorMessages = ErrorMessage.CreateDoctorProfileFirst;
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = errorMessages;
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


        public async Task<IResponse<List<GetDoctorDocumentDto>>> GetDoctorDocuments(int userId, string lang, bool csDoc = false, int DoctorID = 0)
        {

            var response = new Response<List<GetDoctorDocumentDto>>();
            try
            {
                if (!csDoc)
                {
                    var doctorDocumentList = await _doctorDocumentRepository.Where(doc => doc.Doctor.UserId == userId && doc.LegalDocumentType.Csdocumnet == false).ToListAsync();
                    response.Data = _mapper.Map<List<GetDoctorDocumentDto>>(doctorDocumentList);
                    if (response.Data != null)
                    {
                        foreach (var item in response.Data)
                        {
                            if (!string.IsNullOrWhiteSpace(item.DocumentUrl))
                            {
                                var idx = item.DocumentUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0 && item.DocumentUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    item.DocumentUrl = item.DocumentUrl.Substring(0, idx) + "/wwwroot" + item.DocumentUrl.Substring(idx);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (DoctorID == 0)
                    {
                        var doctorDocumentList = await _doctorDocumentRepository.Where(doc => doc.Doctor.UserId == userId).ToListAsync();
                        response.Data = _mapper.Map<List<GetDoctorDocumentDto>>(doctorDocumentList);
                    }
                    else
                    {
                        var doctorDocumentList = await _doctorDocumentRepository.Where(doc => doc.DoctorId == DoctorID).ToListAsync();
                        response.Data = _mapper.Map<List<GetDoctorDocumentDto>>(doctorDocumentList);
                    }
                    if (response.Data != null)
                    {
                        foreach (var item in response.Data)
                        {
                            if (!string.IsNullOrWhiteSpace(item.DocumentUrl))
                            {
                                var idx = item.DocumentUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0 && item.DocumentUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    item.DocumentUrl = item.DocumentUrl.Substring(0, idx) + "/wwwroot" + item.DocumentUrl.Substring(idx);
                                }
                            }
                        }
                    }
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
        public async Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocument(int userId, string lang, bool csDoc = false, int DoctorID = 0)
        {
            var response = new Response<List<GetDoctorDocumentDto>>();
            int doctorId = 0;
            if (DoctorID == 0)
                doctorId = GetDoctorIdByUSerId(userId).Value;
            else
                doctorId = DoctorID;
            if (doctorId != null)
            {
                try
                {
                    if (!csDoc)
                    {
                        var legalDocumentTypes = _legalDocumentTypeRepository.Where(sa => sa.Csdocumnet == false).AsQueryable();
                        var result = await legalDocumentTypes.SelectMany(p => p.DoctorDocuments.Where(sa => sa.DoctorId == doctorId).DefaultIfEmpty(), (p, b) => new GetDoctorDocumentDto
                        {
                            DocumentUrl = b != null ? b.DocumentUrl : null,
                            Id = b != null ? b.Id : 0,
                            LegalDocumentTypeId = p.Id,
                            LegalDocumentTypeName = lang.ToLower() == "ar" ? p.NameAr : p.Name,
                            Doc_Desc = lang.ToLower() == "ar" ? p.Doc_DescAr : p.Doc_Desc,
                            RequiredImages = p.RequiredImages ?? 1,
                            ImageCount = p.ImageCount ?? 1

                        }).ToListAsync();
                        if (result != null)
                        {
                            foreach (var item in result)
                            {
                                if (!string.IsNullOrWhiteSpace(item.DocumentUrl))
                                {
                                    var idx = item.DocumentUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                    if (idx >= 0 && item.DocumentUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                    {
                                        item.DocumentUrl = item.DocumentUrl.Substring(0, idx) + "/wwwroot" + item.DocumentUrl.Substring(idx);
                                    }
                                }
                            }
                        }
                        //if (result.Count == 3)
                        //{
                        //    GetDoctorDocumentDto doc = new GetDoctorDocumentDto();
                        //    doc.LegalDocumentTypeId = 1;
                        //    doc.Id = 0;
                        //    doc.LegalDocumentTypeName = legalDocumentTypes.Where(a => a.Id == 1).FirstOrDefault().Name;
                        //    result.Add(doc);
                        //}
                        //result = result.OrderBy(a => a.LegalDocumentTypeId).ToList();
                        response.Data = result;
                    }
                    else
                        if (csDoc)
                    {
                        var legalDocumentTypes = _legalDocumentTypeRepository.GetAll();
                        var result = await legalDocumentTypes.SelectMany(p => p.DoctorDocuments.Where(sa => sa.DoctorId == doctorId).DefaultIfEmpty(), (p, b) => new GetDoctorDocumentDto
                        {
                            DocumentUrl = b != null ? b.DocumentUrl : null,
                            Id = b != null ? b.Id : 0,
                            LegalDocumentTypeId = p.Id,
                            LegalDocumentTypeName = lang.ToLower() == "ar" ? p.NameAr : p.Name,
                            Doc_Desc = lang.ToLower() == "ar" ? p.Doc_DescAr : p.Doc_Desc,
                            RequiredImages = p.RequiredImages ?? 1,
                            ImageCount = p.ImageCount ?? 1
                        }).ToListAsync();

                        if (result != null)
                        {
                            foreach (var item in result)
                            {
                                if (!string.IsNullOrWhiteSpace(item.DocumentUrl))
                                {
                                    var idx = item.DocumentUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                    if (idx >= 0 && item.DocumentUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                    {
                                        item.DocumentUrl = item.DocumentUrl.Substring(0, idx) + "/wwwroot" + item.DocumentUrl.Substring(idx);
                                    }
                                }
                            }
                        }

                        response.Data = result;
                    }
                }
                catch (Exception ex)
                {

                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
            }
            return response;
        }
        //public async Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocument2(int userId, string lang, bool csDoc = false)
        //{
        //    var response = new Response<List<GetDoctorDocumentDto>>();
        //    var doctorId = GetDoctorIdByUSerId(userId);

        //    if (doctorId != null)
        //    {
        //        try
        //        {
        //            if (!csDoc)
        //            {
        //                var legalDocumentTypes = _legalDocumentTypeRepository.Where(sa => sa.Csdocumnet == false).AsQueryable();
        //                var result = _doctorDocumentRepository.Where(a => a.DoctorId == doctorId);
        //                var ret = new List<GetDoctorDocumentDto>();
        //                foreach (var item in legalDocumentTypes)
        //                {
        //                    var DocExist = ret.Where(a => a.LegalDocumentTypeId == item.Id).FirstOrDefault();
        //                    if (DocExist == null)
        //                    {
        //                        var doc = new GetDoctorDocumentDto();
        //                        doc.LegalDocumentTypeId = item.Id;
        //                        doc.RequiredImages = item.RequiredImages??1;
        //                        doc.URLs = new List<string>();
        //                        doc.LegalDocumentTypeName = lang.ToLower() == "ar" ? item.NameAr : item.Name;
        //                        doc.Doc_Desc = lang.ToLower() == "ar" ? item.Doc_DescAr : item.Doc_Desc;
        //                        var exist = result.Where(a => a.LegalDocumentTypeId == item.Id).ToList();

        //                        if (exist.Count() > 0)

        //                        {
        //                            foreach (var document in exist)
        //                            {
        //                                doc.URLs.Add(document.DocumentUrl);
        //                            }
        //                        }

        //                        ret.Add(doc);
        //                    }
        //                }
        //                //(p, b) => new GetDoctorDocumentDto
        //                ////{
        //                ////    DocumentUrl = b != null ? b.DocumentUrl : null,
        //                ////    Id = b != null ? b.Id : 0,
        //                ////    LegalDocumentTypeId = p.Id,
        //                ////    LegalDocumentTypeName = lang.ToLower() == "ar" ? p.NameAr : p.Name,
        //                ////    RequiredImages = p.RequiredImages ?? 1
        //                ////}); ; ;;.ToListAsync();
        //                //foreach (var item in result)
        //                //{if(item.URLs==null)
        //                //    item.URLs = new List<string>();
        //                //    item.URLs.Add(item.DocumentUrl);

        //                //}
        //                //if (result.Count == 3)
        //                //{
        //                //    GetDoctorDocumentDto doc = new GetDoctorDocumentDto();
        //                //    doc.LegalDocumentTypeId = 1;
        //                //    doc.Id = 0;
        //                //    doc.LegalDocumentTypeName = legalDocumentTypes.Where(a => a.Id == 1).FirstOrDefault().Name;
        //                //    result.Add(doc);
        //                //}
        //                //result = result.OrderBy(a => a.LegalDocumentTypeId).ToList();
        //                response.Data = ret;
        //            }
        //            else
        //                if (csDoc)
        //            {
        //                var legalDocumentTypes = _legalDocumentTypeRepository.GetAll();
        //                var result = await legalDocumentTypes.SelectMany(p => p.DoctorDocuments.Where(sa => sa.DoctorId == doctorId).DefaultIfEmpty(), (p, b) => new GetDoctorDocumentDto
        //                {
        //                    DocumentUrl = b != null ? b.DocumentUrl : null,
        //                    Id = b != null ? b.Id : 0,
        //                    LegalDocumentTypeId = p.Id,
        //                    LegalDocumentTypeName = lang.ToLower() == "ar" ? p.NameAr : p.Name
        //                }).ToListAsync();

        //                response.Data = result;
        //            }
        //        }
        //        catch (Exception ex)
        //        {

        //            response.Success = false;
        //            response.MessageCode = 500;
        //            response.Message = ErrorMessage.InternalServerError;
        //        }
        //    }
        //    else
        //    {
        //        response.Success = false;
        //        response.MessageCode = 400;
        //        response.Message = ErrorMessage.CreateDoctorProfileFirst;
        //    }
        //    return response;
        //}

        public async Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocument2(int userId, string lang, bool csDoc = false, int DoctorID = 0)
        {
            var response = new Response<List<GetDoctorDocumentDto>>();
            int doctorId = 0;
            if (DoctorID == 0)
                doctorId = GetDoctorIdByUSerId(userId).Value;
            else
                doctorId = DoctorID;
            response.Data = GetAllDoctorDocumentByDoctorID(doctorId, lang, csDoc).Result.Data;
            return response;
        }
        public async Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocumentByDoctorID(int doctorId, string lang, bool csDoc = false)
        {
            var response = new Response<List<GetDoctorDocumentDto>>();

            if (doctorId != null)
            {
                var doctor = _doctorRepository.Where(a => a.Id == doctorId).FirstOrDefault();
                try
                {
                    if (!csDoc)
                    {
                        var legalDocumentTypes = _legalDocumentTypeRepository.Where(sa => sa.Csdocumnet == false).AsQueryable();
                        var result = _doctorDocumentRepository.Where(a => a.DoctorId == doctorId);

                        var ret = new List<GetDoctorDocumentDto>();
                        foreach (var item in legalDocumentTypes)
                        {
                            var DocExist = ret.Where(a => a.LegalDocumentTypeId == item.Id).FirstOrDefault();
                            if (DocExist == null)
                            {
                                var doc = new GetDoctorDocumentDto();
                                doc.LegalDocumentTypeId = item.Id;
                                doc.RequiredImages = item.RequiredImages ?? 1;
                                doc.ImageCount = item.ImageCount ?? 1;
                                doc.URLs = new List<DocumentURL>();
                                doc.LegalDocumentTypeName = lang.ToLower() == "ar" ? item.NameAr : item.Name;
                                doc.Doc_Desc = lang.ToLower() == "ar" ? item.Doc_DescAr : item.Doc_Desc;
                                var exist = result.Where(a => a.LegalDocumentTypeId == item.Id).ToList();
                                doc.ProfileStatus = doctor.ProfileStatus;
                                if (exist.Count() > 0)

                                {
                                    foreach (var document in exist)
                                    {
                                        {
                                            var url = document.DocumentUrl;
                                            if (!string.IsNullOrWhiteSpace(url))
                                            {
                                                var idx = url.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                                if (idx >= 0 && url.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                                {
                                                    url = url.Substring(0, idx) + "/wwwroot" + url.Substring(idx);
                                                }
                                            }
                                            doc.URLs.Add(new DocumentURL { id = document.Id, URL = url, DocumentOrder = document.DocumentOrder });
                                        }
                                    }
                                }

                                ret.Add(doc);
                            }
                        }
                        //(p, b) => new GetDoctorDocumentDto
                        ////{
                        ////    DocumentUrl = b != null ? b.DocumentUrl : null,
                        ////    Id = b != null ? b.Id : 0,
                        ////    LegalDocumentTypeId = p.Id,
                        ////    LegalDocumentTypeName = lang.ToLower() == "ar" ? p.NameAr : p.Name,
                        ////    RequiredImages = p.RequiredImages ?? 1
                        ////}); ; ;;.ToListAsync();
                        //foreach (var item in result)
                        //{if(item.URLs==null)
                        //    item.URLs = new List<string>();
                        //    item.URLs.Add(item.DocumentUrl);

                        //}
                        //if (result.Count == 3)
                        //{
                        //    GetDoctorDocumentDto doc = new GetDoctorDocumentDto();
                        //    doc.LegalDocumentTypeId = 1;
                        //    doc.Id = 0;
                        //    doc.LegalDocumentTypeName = legalDocumentTypes.Where(a => a.Id == 1).FirstOrDefault().Name;
                        //    result.Add(doc);
                        //}
                        //result = result.OrderBy(a => a.LegalDocumentTypeId).ToList();
                        response.Data = ret;
                    }
                    else

                    {
                        var legalDocumentTypes = _legalDocumentTypeRepository.GetAll();

                        var result = _doctorDocumentRepository.Where(a => a.DoctorId == doctorId);
                        var ret = new List<GetDoctorDocumentDto>();
                        foreach (var item in legalDocumentTypes)
                        {
                            var DocExist = ret.Where(a => a.LegalDocumentTypeId == item.Id).FirstOrDefault();
                            if (DocExist == null)
                            {
                                var doc = new GetDoctorDocumentDto();
                                doc.LegalDocumentTypeId = item.Id;
                                doc.RequiredImages = item.RequiredImages ?? 1;
                                doc.ImageCount = item.ImageCount ?? 1;
                                doc.URLs = new List<DocumentURL>();
                                doc.LegalDocumentTypeName = lang.ToLower() == "ar" ? item.NameAr : item.Name;
                                doc.Doc_Desc = lang.ToLower() == "ar" ? item.Doc_DescAr : item.Doc_Desc;
                                var exist = result.Where(a => a.LegalDocumentTypeId == item.Id).ToList();
                                doc.ProfileStatus = doctor.ProfileStatus;
                                if (exist.Count() > 0)

                                {
                                    foreach (var document in exist)
                                    {
                                        var url = document.DocumentUrl;
                                        if (!string.IsNullOrWhiteSpace(url))
                                        {
                                            var idx = url.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                            if (idx >= 0 && url.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                            {
                                                url = url.Substring(0, idx) + "/wwwroot" + url.Substring(idx);
                                            }
                                        }
                                        doc.URLs.Add(new DocumentURL { id = document.Id, URL = url, DocumentOrder = document.DocumentOrder });
                                    }
                                }

                                ret.Add(doc);
                            }
                        }

                        //var result = await legalDocumentTypes.SelectMany(p => p.DoctorDocuments.Where(sa => sa.DoctorId == doctorId).DefaultIfEmpty(), (p, b) => new GetDoctorDocumentDto
                        //{
                        //    DocumentUrl = b != null ? b.DocumentUrl : null,
                        //    Id = b != null ? b.Id : 0,
                        //    LegalDocumentTypeId = p.Id,
                        //    LegalDocumentTypeName = lang.ToLower() == "ar" ? p.NameAr : p.Name
                        //}).ToListAsync();

                        response.Data = ret;
                    }
                }
                catch (Exception ex)
                {

                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
            }
            return response;
        }
        public async Task<IResponse<OperationStatues>> DeleteDoctorDocument(int documentId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _doctorDocumentRepository.GetByIdAsync(documentId);
                _doctorDocumentRepository.Delete(outputEntity);
                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "";
            }
            catch
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
        //Added Change Log
        public async Task<IResponse<GetDoctorCertificateDto>> CreateDoctorCertificate(CreateDoctorCertificateDto createDoctorCertificateDto, int userId, string certificateUrl, bool Iscsuser = false)
        {
            var response = new Response<GetDoctorCertificateDto>();
            var validator = new DoctorCertificateDtoValidation();
            var result = validator.Validate(createDoctorCertificateDto);

            if (result.IsValid)
            {
                try
                {

                    var doctor = _doctorRepository.Where(doc => doc.UserId == userId).FirstOrDefault();
                    if (doctor != null)
                    {
                        if (doctor.StatusId == (int)DoctorStatus.InReview || Iscsuser)
                        {
                            var doctorCertificate = _mapper.Map<DoctorCertificate>(createDoctorCertificateDto);
                            doctorCertificate.DoctorId = doctor.Id;
                            var _certUrl = certificateUrl;
                            if (!string.IsNullOrWhiteSpace(_certUrl))
                            {
                                var idx = _certUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0 && _certUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    _certUrl = _certUrl.Substring(0, idx) + "/wwwroot" + _certUrl.Substring(idx);
                                }
                            }
                            doctorCertificate.CertificateUrl = _certUrl;
                            var outputEntity = await _doctorCertificateRepository.AddAsync(doctorCertificate);

                            if (doctor.ProfileStatus <= 2)
                            {
                                doctor.ProfileStatus = 3;
                            }
                            _unitOfWork.Commit();
                            response.Data = _mapper.Map<GetDoctorCertificateDto>(outputEntity.Entity);
                            response.Success = true;
                            response.MessageCode = 200;
                        }
                        else
                        {
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                            bll.CreateLog(createDoctorCertificateDto, null, EnumChange.DoctorCertificate, doctor.Id, userId, certificateUrl);
                            response.Success = true;
                            response.MessageCode = 201;
                        }

                    }
                    else
                    {
                        string errorMessages = ErrorMessage.CreateDoctorProfileFirst;
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = errorMessages;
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
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }
        public async Task<IResponse<GetDoctorCertificateDto>> CreateDoctorCertificatePolyclinic(CreateDoctorCertificatePolyclinicDto createDoctorCertificateDto, string certificateUrl)
        {
            var response = new Response<GetDoctorCertificateDto>();
            var validator = new DoctorCertificateDtoValidation();
            var result = validator.Validate(createDoctorCertificateDto);

            if (result.IsValid)
            {
                try
                {
                    var doctor = await _doctorRepository.GetAsync(doc => doc.Id == createDoctorCertificateDto.DoctorID);
                    if (doctor != null)
                    {

                        //if (doctor.StatusId == (int)DoctorStatus.InReview || Iscsuser)
                        //{
                        var doctorCertificate = _mapper.Map<DoctorCertificate>(createDoctorCertificateDto);
                        doctorCertificate.DoctorId = doctor.Id;
                        var _certUrl = certificateUrl;
                        if (!string.IsNullOrWhiteSpace(_certUrl))
                        {
                            var idx = _certUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0 && _certUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                _certUrl = _certUrl.Substring(0, idx) + "/wwwroot" + _certUrl.Substring(idx);
                            }
                        }
                        doctorCertificate.CertificateUrl = _certUrl;
                        var outputEntity = await _doctorCertificateRepository.AddAsync(doctorCertificate);

                        if (doctor.ProfileStatus <= 2)
                        {
                            doctor.ProfileStatus = 3;
                        }
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetDoctorCertificateDto>(outputEntity.Entity);
                        response.Success = true;
                        response.MessageCode = 200;
                        //}
                        //else
                        //{
                        //    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                        //     _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                        //     _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                        //     _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                        //    _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository,
                        //     _mapper, _unitOfWork);
                        //    bll.CreateLog(createDoctorCertificateDto, null, EnumChange.DoctorCertificate, doctor.Id, userId, certificateUrl);
                        //    response.Success = true;
                        //    response.MessageCode = 201;
                        //}

                    }
                    else
                    {
                        string errorMessages = ErrorMessage.CreateDoctorProfileFirst;
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = errorMessages;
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
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }

        //Added Change Log
        public async Task<IResponse<GetDoctorCertificateDto>> UpdateDoctorCertificate(UpdateDoctorCertificateDto updateDoctorCertificateDto, int userId, string certificateUrl)
        {
            var response = new Response<GetDoctorCertificateDto>();
            var validator = new DoctorCertificateDtoValidation();
            var user = _userRepository.GetById(userId);
            var result = validator.Validate(updateDoctorCertificateDto);
            if (result.IsValid)
            {
                try
                {


                    var doctorCertificateEntity = await _doctorCertificateRepository.GetByIdAsync(updateDoctorCertificateDto.CertificateId);
                    if (doctorCertificateEntity != null)
                    {
                        var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorCertificateEntity.DoctorId);
                        if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1)
                        {
                            doctorCertificateEntity = _mapper.Map(updateDoctorCertificateDto, doctorCertificateEntity);

                            if (!string.IsNullOrEmpty(certificateUrl))
                            {
                                var _certUrl = certificateUrl;
                                var idx = _certUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0 && _certUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    _certUrl = _certUrl.Substring(0, idx) + "/wwwroot" + _certUrl.Substring(idx);
                                }
                                doctorCertificateEntity.CertificateUrl = _certUrl;
                            }
                            _unitOfWork.Commit();
                            response.Data = _mapper.Map<GetDoctorCertificateDto>(doctorCertificateEntity);
                            response.Success = true;
                            response.MessageCode = 200;
                        }
                        else
                        {
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                            bll.CreateLog(updateDoctorCertificateDto, doctorCertificateEntity, EnumChange.DoctorCertificate, updateDoctorCertificateDto.CertificateId, userId, certificateUrl);
                            response.Success = true;
                            response.MessageCode = 201;
                        }


                    }
                    else
                    {
                        string errorMessages = ErrorMessage.DataNotFound;
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = errorMessages;
                    }
                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ex.Message;
                }
                return response;
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }
        public async Task<IResponse<List<GetDoctorCertificateDto>>> GetDoctorCertificate(int userId, int? DoctorID)
        {
            var response = new Response<List<GetDoctorCertificateDto>>();
            try
            {
                if (DoctorID.HasValue)
                {
                    var outputEntityList = await _doctorCertificateRepository.Where(doc => doc.DoctorId == DoctorID.Value).ToListAsync();
                    response.Data = _mapper.Map<List<GetDoctorCertificateDto>>(outputEntityList);
                }
                else
                {
                    var outputEntityList = await _doctorCertificateRepository.Where(doc => doc.Doctor.UserId == userId).ToListAsync();
                    response.Data = _mapper.Map<List<GetDoctorCertificateDto>>(outputEntityList);
                }
                if (response.Data != null)
                {
                    foreach (var item in response.Data)
                    {
                        if (!string.IsNullOrWhiteSpace(item.CertificateUrl))
                        {
                            var idx = item.CertificateUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0 && item.CertificateUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                item.CertificateUrl = item.CertificateUrl.Substring(0, idx) + "/wwwroot" + item.CertificateUrl.Substring(idx);
                            }
                        }
                    }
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
        public async Task<IResponse<List<GetDoctorCertificateDto>>> GetDoctorCertificateByDoctorID(int DoctorID)
        {
            var response = new Response<List<GetDoctorCertificateDto>>();
            try
            {
                var outputEntityList = await _doctorCertificateRepository.Where(doc => doc.DoctorId == DoctorID).ToListAsync();
                response.Data = _mapper.Map<List<GetDoctorCertificateDto>>(outputEntityList);
                if (response.Data != null)
                {
                    foreach (var item in response.Data)
                    {
                        if (!string.IsNullOrWhiteSpace(item.CertificateUrl))
                        {
                            if (!item.CertificateUrl.StartsWith("/wwwroot", StringComparison.OrdinalIgnoreCase) && item.CertificateUrl.StartsWith("/Images", StringComparison.OrdinalIgnoreCase))
                            {
                                item.CertificateUrl = "/wwwroot" + item.CertificateUrl;
                            }
                        }
                    }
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
        public async Task<IResponse<OperationStatues>> DeleteDoctorCertificate(int certificateId, int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var user = _userRepository.GetById(UserID);
                var outputEntity = await _doctorCertificateRepository.GetByIdAsync(certificateId);
                var doctor = await _doctorRepository.GetAsync(doc => doc.Id == outputEntity.DoctorId);
                if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1)
                {

                    _doctorCertificateRepository.Delete(outputEntity);
                    _unitOfWork.Commit();
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                    response.Message = "";
                }
                else
                {
                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                    bll.CreateLog(outputEntity, null, EnumChange.DoctorCertificate, certificateId, doctor.UserId, "");
                    response.Success = true;
                    response.MessageCode = 201;
                }
            }
            catch
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
        public async Task<IResponse<GetDoctorCertificateDto>> GetDoctorCertificateByCertificateId(int certificateId)
        {
            var response = new Response<GetDoctorCertificateDto>();
            try
            {
                var outputEntity = await _doctorCertificateRepository.GetByIdAsync(certificateId);
                response.Data = _mapper.Map<GetDoctorCertificateDto>(outputEntity);
                if (response.Data != null && !string.IsNullOrWhiteSpace(response.Data.CertificateUrl))
                {
                    var url = response.Data.CertificateUrl;
                    var idx = url.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                    if (idx >= 0 && url.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        url = url.Substring(0, idx) + "/wwwroot" + url.Substring(idx);
                        response.Data.CertificateUrl = url;
                    }
                }


            }
            catch
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
        public async Task<IResponse<List<GetDoctorClinicDtoWithDetails>>> GetDoctorClinicsWithDetails(int DoctorID, string lang)
        {
            var response = new Response<List<GetDoctorClinicDtoWithDetails>>();
            try
            {
                var user = _doctorRepository.GetById(DoctorID).User;
                if (user.UserTypeId == 2)
                {
                    var doctorClinics = await _healthEntityDoctorRepository.Where(doc => doc.DoctorId == DoctorID).Select(doc => doc.HealthEntity).ToListAsync();
                    var clinics = _mapper.Map<List<GetDoctorClinicDtoWithDetails>>(doctorClinics, opts => opts.Items["Lang"] = lang);
                    foreach (var clinic in clinics)
                    {
                        if (!string.IsNullOrWhiteSpace(clinic.Logo))
                        {
                            var idx = clinic.Logo.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0 && clinic.Logo.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                clinic.Logo = clinic.Logo.Substring(0, idx) + "/wwwroot" + clinic.Logo.Substring(idx);
                            }
                        }
                        List<GetDoctorServiceWorkingSchedualDto> Schedule = new List<GetDoctorServiceWorkingSchedualDto>();
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 1, "", lang));
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 2, "", lang));
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 3, "", lang));
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 4, "", lang));
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 5, "", lang));
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 6, "", lang));
                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 7, "", lang));

                        Schedule.AddRange(getPolySchedule(DoctorID, clinic.ClinicId, 0, "", lang));
                        clinic.Schedule = Schedule;
                    }
                    response.Data = clinics;
                }
                else if (user.UserTypeId == 4)
                {
                    //   var owner = _Poly_ownerRepository.Where(a => a.UserID == userId).FirstOrDefault();
                    //  var info = _Poly_infoRepository.Where(a => a.OwnerID == owner.Id).FirstOrDefault();
                    var doctorClinics = _healthEntityDoctorRepository.Where(doc => doc.DoctorId == DoctorID).Select(a => a.HealthEntity);

                    var clinics = _mapper.Map<List<GetDoctorClinicDtoWithDetails>>(doctorClinics, opts => opts.Items["Lang"] = lang);

                    response.Data = clinics;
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
        public async Task<IResponse<List<GetHealthEntityDoctorDto>>> GetDoctorClinics(int userId, string lang)
        {

            var response = new Response<List<GetHealthEntityDoctorDto>>();
            try
            {
                var user = _userRepository.GetById(userId);
                if (user.UserTypeId == 2)
                {
                    var doctorClinics = _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(a => a.HealthEntity);

                    var health = _mapper.Map<List<GetHealthEntityDoctorDto>>(doctorClinics, opts => opts.Items["Lang"] = lang);
                    foreach (var data in health)
                    {
                        if (data.Email == null)
                            data.Email = "";
                        if (!string.IsNullOrWhiteSpace(data.Logo))
                        {
                            var idx = data.Logo.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0 && data.Logo.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                data.Logo = data.Logo.Substring(0, idx) + "/wwwroot" + data.Logo.Substring(idx);
                            }
                        }
                        var h = _insurance_CompaniesRepository.GetAll();
                        var HealthEntityInsID = new List<string>();
                        var HealthEntityInsName = new List<string>();
                        var Hins = _healthEntity_InsuranceCompaniesRepository.Where(a => a.HealthEntityID == data.ClinicId);
                        var ins = _insurance_CompaniesRepository.GetAll();
                        foreach (var item in Hins)
                        {
                            HealthEntityInsID.Add(item.InsCompanyID);
                            if (lang == "en")
                                HealthEntityInsName.Add(ins.Where(a => a.ID == item.InsCompanyID).FirstOrDefault().Name);
                            else
                                HealthEntityInsName.Add(ins.Where(a => a.ID == item.InsCompanyID).FirstOrDefault().NameAr);

                        }
                        data.HealthEntityInsName = HealthEntityInsName;
                        data.HealthEntityInsID = HealthEntityInsID;


                    }
                    response.Data = health;
                }
                else if (user.UserTypeId == 4)
                {
                    var owner = _Poly_ownerRepository.Where(a => a.UserID == userId).FirstOrDefault();
                    var info = _Poly_infoRepository.Where(a => a.OwnerID == owner.Id).FirstOrDefault();
                    var doctorClinics = _healthEntityRepository.Where(doc => doc.Poly_infoID == info.Id);

                    var health = _mapper.Map<List<GetHealthEntityDoctorDto>>(doctorClinics, opts => opts.Items["Lang"] = lang);
                    foreach (var data in health)
                    {
                        if (data.Email == null)
                            data.Email = "";
                        var h = _insurance_CompaniesRepository.GetAll();
                        var HealthEntityInsID = new List<string>();
                        var HealthEntityInsName = new List<string>();
                        var Hins = _healthEntity_InsuranceCompaniesRepository.Where(a => a.HealthEntityID == data.ClinicId);
                        var ins = _insurance_CompaniesRepository.GetAll();
                        foreach (var item in Hins)
                        {
                            HealthEntityInsID.Add(item.InsCompanyID);
                            if (lang == "en")
                                HealthEntityInsName.Add(ins.Where(a => a.ID == item.InsCompanyID).FirstOrDefault().Name);
                            else
                                HealthEntityInsName.Add(ins.Where(a => a.ID == item.InsCompanyID).FirstOrDefault().NameAr);

                        }
                        data.HealthEntityInsName = HealthEntityInsName;
                        data.HealthEntityInsID = HealthEntityInsID;


                    }
                    response.Data = health;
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
            //var doctorClinics = await _healthEntityDoctorRepository.Where(doc => doc.Doctor.UserId == userId).Select(doc => doc.HealthEntity).ToListAsync();
            //response.Data = _mapper.Map<List<GetHealthEntityDoctorDto>>(doctorClinics, opts => opts.Items["Lang"] = lang);


        }
        public async Task<IResponse<GetDoctorClinicIdDto>> CreateDoctorHealthEntity(CreateHealthEntityDoctorDto createHealthEntityDoctorDto, int userId, string clinicLogo, HealthEntityTypeEnum healthEntityTypeEnum, bool IsCSUser)
        {
            var response = new Response<GetDoctorClinicIdDto>();
            var validator = new DoctorHealthEntityDtoValidation();
            var result = validator.Validate(createHealthEntityDoctorDto);
            // var doctorId = GetDoctorIdByUSerId(userId);

            var doctor = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
            if (doctor != null)
            {
                if (result.IsValid)
                {
                    try
                    {
                        var healthEntity = _mapper.Map<HealthEntity>(createHealthEntityDoctorDto);
                        var IsApproved = false;
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                        if (doctor.StatusId == (int)DoctorStatus.InReview || IsCSUser)
                        {



                            IsApproved = true;

                            response.MessageCode = 200;

                        }
                        else
                        {


                            response.MessageCode = 201;
                        }
                        response.Success = true;
                        var _logo = clinicLogo;
                        if (!string.IsNullOrWhiteSpace(_logo))
                        {
                            var idx = _logo.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0 && _logo.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                _logo = _logo.Substring(0, idx) + "/wwwroot" + _logo.Substring(idx);
                            }
                        }
                        healthEntity.Logo = _logo;
                        healthEntity.IsApproved = IsApproved;
                        if (createHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
                        {
                            foreach (var item in createHealthEntityDoctorDto.HealthEntityPhoneDtos)
                            {
                                HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                                healthEntityPhone.Phone = item;
                                healthEntity.HealthEntityPhones.Add(healthEntityPhone);
                            }
                        }
                        if (createHealthEntityDoctorDto.HealthEntityFeaturesDtos != null)
                        {
                            foreach (var item in createHealthEntityDoctorDto.HealthEntityFeaturesDtos)
                            {
                                HealthEntityFeatures healthEntityFeatures = new HealthEntityFeatures();
                                healthEntityFeatures.featureID = item;
                                healthEntity.HealthEntityFeatures.Add(healthEntityFeatures);
                            }
                        }
                        if (createHealthEntityDoctorDto.HealthEntityServiceDtos != null)
                        {
                            foreach (var item in createHealthEntityDoctorDto.HealthEntityServiceDtos)
                            {
                                HealthEntityService healthEntityService = new HealthEntityService();
                                healthEntityService.ClinicServiceId = item;
                                healthEntity.HealthEntityServices.Add(healthEntityService);
                            }
                        }

                        HealthEntityDoctor healthEntityDoctor = new HealthEntityDoctor();

                        healthEntityDoctor.DoctorId = doctor.Id;
                        healthEntity.HealthEntityTypeId = (int)healthEntityTypeEnum;
                        healthEntity.HealthEntityDoctors.Add(healthEntityDoctor);
                        var outputEntity = await _healthEntityRepository.AddAsync(healthEntity);
                        _unitOfWork.Commit();
                        if (createHealthEntityDoctorDto.insurance_CompaniesID != null)
                        {
                            for (int i = 0; i < createHealthEntityDoctorDto.insurance_CompaniesID.Count; i++)
                            {
                                var item = createHealthEntityDoctorDto.insurance_CompaniesID[i];
                                var insurance_Company = await _insurance_CompaniesRepository.Where(ci => ci.ID == item).FirstOrDefaultAsync();
                                if (insurance_Company == null)
                                {
                                    Insurance_Companies comp = new Insurance_Companies();
                                    comp.ID = item;
                                    if (createHealthEntityDoctorDto.insurance_CompaniesNames != null)
                                    {
                                        if (createHealthEntityDoctorDto.insurance_CompaniesNames[i] != null)
                                        {
                                            comp.Name = createHealthEntityDoctorDto.insurance_CompaniesNames[i];
                                        }
                                    }

                                    await _insurance_CompaniesRepository.AddAsync(comp);

                                    _unitOfWork.Commit();

                                }
                                var HInsurance = new HealthEntity_InsuranceCompanies()
                                {
                                    HealthEntityID = healthEntity.Id,
                                    InsCompanyID = insurance_Company.ID
                                };
                                await _healthEntity_InsuranceCompaniesRepository.AddAsync(HInsurance);
                                _unitOfWork.Commit();

                            }
                        }
                        //ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                        //    _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                        //    _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                        //    _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                        //   _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository,
                        //    _mapper, _unitOfWork);
                        //bll.CreateLog(createHealthEntityDoctorDto, null, EnumChange.Clinic, healthEntity.Id, userId, clinicLogo);
                        if (!IsApproved)

                            bll.CreateLog(createHealthEntityDoctorDto, null, EnumChange.Clinic, healthEntity.Id, userId, clinicLogo);

                        response.Data = _mapper.Map<GetDoctorClinicIdDto>(outputEntity.Entity);


                        //response.Success = true;
                        //response.MessageCode = 200;
                    }
                    catch (Exception ex)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 500;
                        response.Message = ErrorMessage.InternalServerError;
                    }
                }
                else
                {
                    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = errorMessages;
                }
            }
            else
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
            }
            return response;
        }
        //no included in change log
        public async Task<IResponse<GetHealthEntityDoctorDto>> UpdateDoctorHealthEntity(UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto, string clinicLogo, string lang, int UserID = 0)
        {

            var response = new Response<GetHealthEntityDoctorDto>();
            var validator = new UpdateDoctorHealthEntityDtoValidation();
            var result = validator.Validate(updateHealthEntityDoctorDto);
            var user = _userRepository.GetById(UserID);
            if (result.IsValid)
            {
                try
                {
                    var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                    var entDoc = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == updateHealthEntityDoctorDto.ClinicId);
                    if (healthEntity.HealthEntityTypeId == 1)
                    {
                        var DocID = entDoc.ToList()[0].DoctorId;
                        var doctor = await _doctorRepository.GetAsync(doc => doc.Id == DocID);

                        if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1)
                        {
                            //var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                            healthEntity = _mapper.Map(updateHealthEntityDoctorDto, healthEntity);
                            if (!string.IsNullOrEmpty(clinicLogo))
                            {
                                var _logo = clinicLogo;
                                var idx = _logo.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                                if (idx >= 0 && _logo.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                                {
                                    _logo = _logo.Substring(0, idx) + "/wwwroot" + _logo.Substring(idx);
                                }
                                healthEntity.Logo = _logo;
                            }


                            _healthEntityPhoneRepository.Delete(a => a.HealthEntityId == updateHealthEntityDoctorDto.ClinicId);
                            _unitOfWork.Commit();
                            List<HealthEntityPhone> healthEntityPhones = new List<HealthEntityPhone>();
                            if (updateHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityPhoneDtos.Count; i++)
                                {
                                    if (!string.IsNullOrWhiteSpace(updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i]))
                                    {
                                        HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                                        healthEntityPhone.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                                        healthEntityPhone.Phone = updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i];
                                        // healthEntityPhones.Add(healthEntityPhone);
                                        _healthEntityPhoneRepository.Add(healthEntityPhone);
                                        _unitOfWork.Commit();
                                    }
                                }
                                // _healthEntityPhoneRepository.UpdateCrossTable(healthEntityPhones, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityPhones");
                            }
                            if (updateHealthEntityDoctorDto.insurance_CompaniesIDDtos != null)
                            {
                                for (int i = 0; i < updateHealthEntityDoctorDto.insurance_CompaniesIDDtos.Count; i++)
                                {
                                    var insurance_Company = await _insurance_CompaniesRepository.Where(ci => ci.ID == updateHealthEntityDoctorDto.insurance_CompaniesIDDtos[i]).FirstOrDefaultAsync();
                                    if (insurance_Company == null)
                                    {
                                        Insurance_Companies comp = new Insurance_Companies();
                                        comp.ID = updateHealthEntityDoctorDto.insurance_CompaniesIDDtos[i];
                                        comp.Name = updateHealthEntityDoctorDto.insurance_CompaniesNameDtos[i];
                                        await _insurance_CompaniesRepository.AddAsync(comp);

                                        _unitOfWork.Commit();

                                    }
                                    var insurance_CompanyHE = await _healthEntity_InsuranceCompaniesRepository.Where(ci => ci.InsCompanyID == updateHealthEntityDoctorDto.insurance_CompaniesIDDtos[i] && ci.HealthEntityID == healthEntity.Id).FirstOrDefaultAsync();
                                    if (insurance_CompanyHE == null)
                                    {
                                        var HInsurance = new HealthEntity_InsuranceCompanies()
                                        {
                                            HealthEntityID = healthEntity.Id,
                                            InsCompanyID = insurance_Company.ID,
                                        };
                                        await _healthEntity_InsuranceCompaniesRepository.AddAsync(_mapper.Map<HealthEntity_InsuranceCompanies>(HInsurance));
                                        _unitOfWork.Commit();
                                    }
                                }




                            }
                            response.Success = true;
                            response.Data = _mapper.Map<GetHealthEntityDoctorDto>(healthEntity, opts => opts.Items["Lang"] = lang);

                            // response.Data = _mapper.Map<GetHealthEntityDoctorDto>(healthEntity);
                            response.MessageCode = 200;
                        }
                        else
                        {
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                            var healthEntityOld = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                            bll.CreateLog(updateHealthEntityDoctorDto, healthEntityOld, EnumChange.Clinic, healthEntityOld.Id, UserID, clinicLogo);
                            response.Success = true;
                            response.MessageCode = 201;
                        }
                    }
                    else
                    {
                        healthEntity = _mapper.Map(updateHealthEntityDoctorDto, healthEntity);
                        if (!string.IsNullOrEmpty(clinicLogo))
                        {
                            healthEntity.Logo = clinicLogo;
                        }



                        List<HealthEntityPhone> healthEntityPhones = new List<HealthEntityPhone>();
                        if (updateHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
                        {

                            for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityPhoneDtos.Count; i++)
                            {

                                HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                                healthEntityPhone.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                                healthEntityPhone.Phone = updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i];
                                healthEntityPhones.Add(healthEntityPhone);
                            }

                            _healthEntityPhoneRepository.UpdateCrossTable(healthEntityPhones, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityPhones");
                        }
                        response.Success = true;
                        response.Data = _mapper.Map<GetHealthEntityDoctorDto>(healthEntity, opts => opts.Items["Lang"] = lang);


                        response.MessageCode = 200;
                    }
                    List<HealthEntityService> healthEntityServices = new List<HealthEntityService>();
                    if (updateHealthEntityDoctorDto.HealthEntityServiceDtos != null)
                    {

                        for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityServiceDtos.Count; i++)
                        {

                            HealthEntityService healthEntityService = new HealthEntityService();
                            healthEntityService.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                            healthEntityService.ClinicServiceId = updateHealthEntityDoctorDto.HealthEntityServiceDtos[i];
                            healthEntityServices.Add(healthEntityService);
                        }

                    }
                    _healthEntityServiceRepository.UpdateCrossTable(healthEntityServices, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityServices");
                    _unitOfWork.Commit();
                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }




            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }
        //public async Task<IResponse<GetHealthEntityDoctorDto>> UpdateDoctorHealthEntity(UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto, string clinicLogo, int UserID = 0)
        //{

        //    var response = new Response<GetHealthEntityDoctorDto>();
        //    var validator = new UpdateDoctorHealthEntityDtoValidation();
        //    var result = validator.Validate(updateHealthEntityDoctorDto);
        //    var user = _userRepository.GetById(UserID);
        //    if (result.IsValid)
        //    {
        //        try
        //        {
        //            var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
        //            var entDoc = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == updateHealthEntityDoctorDto.ClinicId);
        //            if (healthEntity.HealthEntityTypeId == 1)
        //            {
        //                var DocID = entDoc.ToList()[0].DoctorId;
        //                var doctor = await _doctorRepository.GetAsync(doc => doc.Id == DocID);

        //                if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1)
        //                {
        //                    //var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
        //                    healthEntity = _mapper.Map(updateHealthEntityDoctorDto, healthEntity);
        //                    if (!string.IsNullOrEmpty(clinicLogo))
        //                    {
        //                        healthEntity.Logo = clinicLogo;
        //                    }



        //                    List<HealthEntityPhone> healthEntityPhones = new List<HealthEntityPhone>();
        //                    if (updateHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
        //                    {

        //                        for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityPhoneDtos.Count; i++)
        //                        {

        //                            HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
        //                            healthEntityPhone.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
        //                            healthEntityPhone.Phone = updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i];
        //                            healthEntityPhones.Add(healthEntityPhone);
        //                        }

        //                        _healthEntityPhoneRepository.UpdateCrossTable(healthEntityPhones, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityPhones");
        //                    }
        //                    if (updateHealthEntityDoctorDto.insurance_CompaniesDtos != null)
        //                    {
        //                        foreach (var item in updateHealthEntityDoctorDto.insurance_CompaniesDtos)
        //                        {
        //                            var insurance_Company = await _insurance_CompaniesRepository.Where(ci => ci.ID == item.ID).FirstOrDefaultAsync();
        //                            if (insurance_Company == null)
        //                            {
        //                                Insurance_Companies comp = new Insurance_Companies();
        //                                comp.ID = item.ID;
        //                                comp.Name = item.Name;
        //                                await _insurance_CompaniesRepository.AddAsync(comp);

        //                                _unitOfWork.Commit();

        //                            }
        //                            var insurance_CompanyHE = await _healthEntity_InsuranceCompaniesRepository.Where(ci => ci.InsCompanyID == item.ID && ci.HealthEntityID == healthEntity.Id).FirstOrDefaultAsync();
        //                            if (insurance_CompanyHE == null)
        //                            {
        //                                var HInsurance = new HealthEntity_InsuranceCompanies()
        //                                {
        //                                    HealthEntityID = healthEntity.Id,
        //                                    InsCompanyID = insurance_Company.ID,
        //                                };
        //                                await _healthEntity_InsuranceCompaniesRepository.AddAsync(_mapper.Map<HealthEntity_InsuranceCompanies>(item));
        //                                _unitOfWork.Commit();
        //                            }
        //                        }



        //                    }
        //                    response.Success = true;
        //                    response.Data = _mapper.Map<GetHealthEntityDoctorDto>(healthEntity);
        //                    response.MessageCode = 200;
        //                }
        //                else
        //                {
        //                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
        //                     _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
        //                   _doctorWorkingDayTimeRepository, _mapper, _unitOfWork);
        //                    var healthEntityOld = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
        //                    bll.CreateLog(updateHealthEntityDoctorDto, healthEntityOld, EnumChange.Clinic, healthEntityOld.Id, UserID, clinicLogo);
        //                    response.Success = true;
        //                    response.MessageCode = 201;
        //                }
        //            }
        //            else
        //            {
        //                healthEntity = _mapper.Map(updateHealthEntityDoctorDto, healthEntity);
        //                if (!string.IsNullOrEmpty(clinicLogo))
        //                {
        //                    healthEntity.Logo = clinicLogo;
        //                }



        //                List<HealthEntityPhone> healthEntityPhones = new List<HealthEntityPhone>();
        //                if (updateHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
        //                {

        //                    for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityPhoneDtos.Count; i++)
        //                    {

        //                        HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
        //                        healthEntityPhone.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
        //                        healthEntityPhone.Phone = updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i];
        //                        healthEntityPhones.Add(healthEntityPhone);
        //                    }

        //                    _healthEntityPhoneRepository.UpdateCrossTable(healthEntityPhones, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityPhones");
        //                }
        //                response.Success = true;
        //                response.Data = _mapper.Map<GetHealthEntityDoctorDto>(healthEntity);
        //                response.MessageCode = 200;
        //            }
        //            List<HealthEntityService> healthEntityServices = new List<HealthEntityService>();
        //            if (updateHealthEntityDoctorDto.HealthEntityServiceDtos != null)
        //            {

        //                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityServiceDtos.Count; i++)
        //                {

        //                    HealthEntityService healthEntityService = new HealthEntityService();
        //                    healthEntityService.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
        //                    healthEntityService.ClinicServiceId = updateHealthEntityDoctorDto.HealthEntityServiceDtos[i];
        //                    healthEntityServices.Add(healthEntityService);
        //                }

        //            }
        //            _healthEntityServiceRepository.UpdateCrossTable(healthEntityServices, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityServices");
        //            _unitOfWork.Commit();
        //        }
        //        catch (Exception ex)
        //        {
        //            _unitOfWork.Dispose();
        //            response.Success = false;
        //            response.MessageCode = 500;
        //            response.Message = ErrorMessage.InternalServerError;
        //        }




        //    }
        //    else
        //    {
        //        string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
        //        response.Success = false;
        //        response.MessageCode = 400;
        //        response.Message = errorMessages;
        //    }
        //    return response;
        //}
        public async Task<IResponse<GetHealthEntityDoctorDto>> GetDoctorClinicById(int clinicId, string lang)
        {
            var response = new Response<GetHealthEntityDoctorDto>();
            try
            {
                var doctorClinics = await _healthEntityRepository.GetByIdAsync(clinicId);

                var data = _mapper.Map<GetHealthEntityDoctorDto>(doctorClinics, opts => opts.Items["Lang"] = lang);
                if (!string.IsNullOrWhiteSpace(data.Logo))
                {
                    var idx = data.Logo.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                    if (idx >= 0 && data.Logo.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        data.Logo = data.Logo.Substring(0, idx) + "/wwwroot" + data.Logo.Substring(idx);
                    }
                }
                if (data.Email == null)
                    data.Email = "";
                var h = _insurance_CompaniesRepository.GetAll();
                var HealthEntityInsID = new List<string>();
                var HealthEntityInsName = new List<string>();
                var Hins = _healthEntity_InsuranceCompaniesRepository.Where(a => a.HealthEntityID == clinicId);
                var ins = _insurance_CompaniesRepository.GetAll();
                foreach (var item in Hins)
                {
                    HealthEntityInsID.Add(item.InsCompanyID);
                    if (lang == "en")
                        HealthEntityInsName.Add(ins.Where(a => a.ID == item.InsCompanyID).FirstOrDefault().Name);
                    else
                        HealthEntityInsName.Add(ins.Where(a => a.ID == item.InsCompanyID).FirstOrDefault().NameAr);

                }
                var HfeatureId = new List<int>();
                var Hfeaturename = new List<string>();
                var HFea = _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == clinicId);
                var fea = _featuresRepository.GetAll();
                foreach (var item in HFea)
                {
                    HfeatureId.Add(item.featureID);
                    if (lang == "en")
                        Hfeaturename.Add(fea.Where(a => a.Id == item.featureID).FirstOrDefault().Name);
                    else
                        Hfeaturename.Add(fea.Where(a => a.Id == item.featureID).FirstOrDefault().NameAr);

                }

                data.HealthEntityInsID = HealthEntityInsID;
                data.HealthEntityInsName = HealthEntityInsName;
                data.HealthEntityFeaturesDtos = HfeatureId;
                data.HealthEntityFeaturesNamesDtos = Hfeaturename;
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
        public async Task<IResponse<GetHealthEntityGalleryDto>> CreateHealthEntityGallary(CreateHealthEntityGalleryDto createHealthEntityGalleryDto, string imageUrl, int userID = 0)
        {
            var response = new Response<GetHealthEntityGalleryDto>();
            // var validator = new HealthEntityGallaryDtoValidation();
            //var result = validator.Validate(createHealthEntityGalleryDto);
            //if (result.IsValid)
            //{
            try
            {
                var clinic = _healthEntityRepository.GetById(createHealthEntityGalleryDto.ClinicId);
                if (clinic.Poly_infoID == null)
                {
                    var doctorEntity = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == createHealthEntityGalleryDto.ClinicId).FirstOrDefault();
                    if (doctorEntity != null)
                        doctorId = doctorEntity.DoctorId;
                    var doctor = _doctorRepository.Get(doc => doc.Id == doctorId);
                    var userEntity = _userRepository.GetById(userID);
                    //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                    //{

                    if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                    {
                        var healthEntityGallery = _mapper.Map<HealthEntityGallery>(createHealthEntityGalleryDto);
                        healthEntityGallery.ImageUrl = imageUrl;
                        var outputEntity = await _healthEntityGalleryRepository.AddAsync(healthEntityGallery);
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetHealthEntityGalleryDto>(outputEntity.Entity);
                        response.Success = true;
                        response.MessageCode = 200;
                    }
                    else
                    {
                        response.MessageCode = 201;
                        //}
                        //else
                        //{
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                        bll.CreateLog(createHealthEntityGalleryDto, null, EnumChange.HealthEntityGallery, 0, userID, imageUrl);
                    }
                }
                else
                {
                    var healthEntityGallery = _mapper.Map<HealthEntityGallery>(createHealthEntityGalleryDto);
                    healthEntityGallery.ImageUrl = imageUrl;
                    var outputEntity = await _healthEntityGalleryRepository.AddAsync(healthEntityGallery);
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<GetHealthEntityGalleryDto>(outputEntity.Entity);
                    response.Success = true;
                    response.MessageCode = 200;

                }
                //    response.Data = _mapper.Map<GetHealthEntityGalleryDto>(new GetHealthEntityGalleryDto());
                //    response.Success = true;
                //    response.MessageCode = 201;
                //}
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = _mapper.Map<GetHealthEntityGalleryDto>(new GetHealthEntityGalleryDto());
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            //}
            //else
            //{
            //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //    response.Success = false;
            //    response.MessageCode = 400;
            //    response.Message = errorMessages;
            //}
            return response;

        }
        public async Task<IResponse<OperationStatues>> DeleteHealthEntityGallary(int healthEntityGallary, int userId, bool IsCS)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var doc = _doctorRepository.Where(a => a.UserId == userId).FirstOrDefault();
                var userEntity = _userRepository.GetById(doc.UserId);
                var outputEntity = await _healthEntityGalleryRepository.GetByIdAsync(healthEntityGallary);
                if (doc.StatusId == (int)DoctorStatus.InReview || IsCS)
                {

                    _healthEntityGalleryRepository.Delete(outputEntity);
                    _unitOfWork.Commit();
                }
                else
                {
                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                    bll.CreateLog(outputEntity, null, EnumChange.HealthEntityGallery, doc.Id, userId, outputEntity.ImageUrl);

                }


            }
            catch
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }
        public async Task<IResponse<List<GetHealthEntityGalleryDto>>> GetHealthEntityGallary(int clinicId)
        {
            var response = new Response<List<GetHealthEntityGalleryDto>>();
            try
            {
                var clinicGallary = await _healthEntityGalleryRepository.GetManyAsync(ga => ga.HealthEntityId == clinicId);
                response.Data = _mapper.Map<List<GetHealthEntityGalleryDto>>(clinicGallary);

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
        private string toEnglishNumber(string input)
        {
            string EnglishNumbers = "";

            for (int i = 0; i < input.Length; i++)
            {
                if (Char.IsDigit(input[i]))
                {
                    EnglishNumbers += char.GetNumericValue(input, i);
                }
                else
                {
                    EnglishNumbers += input[i].ToString();
                }
            }
            return EnglishNumbers;
        }
        private int GetDayNo(DateTime AvalibleDate)
        {
            var dayNo = Convert.ToInt32(AvalibleDate.DayOfWeek) + 1;

            return dayNo;
        }
        //Added to change log
        public async Task<IResponse<OperationStatues>> CreateDoctorClinicWorkingSchedual(CreateDoctorClinicWorkingSchedualDto createDoctorClinicWorkingSchedualDto, int userId, bool isCsUser = false)
        {
            if (createDoctorClinicWorkingSchedualDto.OverlapApproved.HasValue == false)
                createDoctorClinicWorkingSchedualDto.OverlapApproved = false;
            var response = new Response<OperationStatues>();
            var validator = new CreateDoctorClinicWorkingSchedualDtoValidation();
            createDoctorClinicWorkingSchedualDto.TimeFrom = toEnglishNumber(createDoctorClinicWorkingSchedualDto.TimeFrom);
            createDoctorClinicWorkingSchedualDto.TimeTo = toEnglishNumber(createDoctorClinicWorkingSchedualDto.TimeTo);
            var TimeT = TimeSpan.Parse(createDoctorClinicWorkingSchedualDto.TimeTo);
            var TimeF = TimeSpan.Parse(createDoctorClinicWorkingSchedualDto.TimeFrom);
            var user = _userRepository.GetById(userId);
            if (TimeF >= TimeT)
            {
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 215;
                response.Message = ErrorMessage.InvalidScheduleTimes;
            }
            else
            {

                var result = validator.Validate(createDoctorClinicWorkingSchedualDto);
                if (!isCsUser)
                {
                    doctorId = GetDoctorIdByUSerId(userId);
                }
                else
                {
                    doctorId = _healthEntityDoctorRepository.Where(sa => sa.HealthEntityId == createDoctorClinicWorkingSchedualDto.ClinicId).FirstOrDefault().DoctorId;
                }


                if (result.IsValid)
                {
                    try
                    {

                        createDoctorClinicWorkingSchedualDto.Inactive = false;
                        var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(createDoctorClinicWorkingSchedualDto);
                        schedualOvelLapDto.DoctorId = doctorId ?? 0;
                        schedualOvelLapDto.ClinicId = createDoctorClinicWorkingSchedualDto.ClinicId;

                        var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorId);
                        var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == createDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);

                        if (createDoctorClinicWorkingSchedualDto.WorkingDate == null)

                        {

                            var overlap = CheckSchedualOverLap(schedualOvelLapDto);
                            if (!overlap)
                            {
                                if (doctorClinic != null)
                                {

                                    //if (doctor.StatusId == (int)DoctorStatus.InReview || isCsUser)
                                    //{
                                    DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                                    doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                                    int MedTypeID = 0;
                                    var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                    var medTyp = new DoctorMedicalExaminationType();
                                    if (medType == null || medType.Count() == 0)
                                    {

                                        medTyp.DoctorId = doctorId.Value;
                                        medTyp.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                        _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                        _unitOfWork.Commit();
                                        MedTypeID = medTyp.Id;
                                    }
                                    else
                                    {
                                        medTyp = medType.ToList()[0];
                                        MedTypeID = medType.ToList()[0].Id;
                                    }
                                    var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == createDoctorClinicWorkingSchedualDto.DayId).ToList();
                                    if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                    {
                                        HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                        HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                                        HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                    }
                                    else
                                    {
                                        foreach (var item in HealthEntityDoctorWorkingDays)
                                        {
                                            if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                            {
                                                HealthEntityDoctorWorkingDay = item;
                                            }
                                        }
                                    }

                                    if (HealthEntityDoctorWorkingDay == null)
                                    {
                                        HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                        HealthEntityDoctorWorkingDay.DayId = createDoctorClinicWorkingSchedualDto.DayId.Value;
                                        HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                        //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                        //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                        //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                                    }

                                    HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                    HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                                    _unitOfWork.Commit();
                                    response.Data = new OperationStatues { Statues = true };
                                    response.Success = true;
                                    response.MessageCode = 200;
                                    //}
                                    //else
                                    //{
                                    if (!isCsUser)
                                    {
                                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);



                                        bll.CreateLog(createDoctorClinicWorkingSchedualDto, null, EnumChange.Scheduele, doctor.Id, userId, "");
                                    }
                                    //response.Data = new OperationStatues { Statues = true };
                                    //response.Success = true;
                                    //response.MessageCode = 201;
                                    //}


                                }
                                else
                                {
                                    response.Data = new OperationStatues { Statues = false };
                                    response.Success = false;
                                    response.MessageCode = 400;
                                    response.Message = ErrorMessage.CreateClinicFirst;
                                }


                            }
                            else if (!CheckSchedualOverLapClinic(schedualOvelLapDto) || (isCsUser))
                            {
                                if (createDoctorClinicWorkingSchedualDto.OverlapApproved.Value || isCsUser)
                                {
                                    //  var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == createDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);
                                    if (doctorClinic != null)
                                    {
                                        //if (doctor.StatusId == (int)DoctorStatus.InReview || isCsUser)
                                        //{



                                        var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == createDoctorClinicWorkingSchedualDto.DayId).ToList();
                                        if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                        }
                                        else
                                        {
                                            foreach (var item in HealthEntityDoctorWorkingDays)
                                            {
                                                if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                                {
                                                    HealthEntityDoctorWorkingDay = item;
                                                }
                                            }
                                        }
                                        DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                                        doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                                        int MedTypeID = 0;
                                        var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                        var medTyp = new DoctorMedicalExaminationType();
                                        if (medType == null || medType.Count() == 0)
                                        {

                                            medTyp.DoctorId = doctorId.Value;
                                            medTyp.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                            _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                            _unitOfWork.Commit();
                                            MedTypeID = medTyp.Id;
                                        }
                                        else
                                        {
                                            medTyp = medType.ToList()[0];
                                            MedTypeID = medType.ToList()[0].Id;
                                        }
                                        if (HealthEntityDoctorWorkingDay == null)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay.DayId = createDoctorClinicWorkingSchedualDto.DayId;
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                            _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                                        }

                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);
                                        _unitOfWork.Commit();
                                        response.Data = new OperationStatues { Statues = true };
                                        response.Success = true;
                                        response.MessageCode = 200;
                                        //}
                                        //else
                                        //{
                                        if (!isCsUser)
                                        {
                                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                  _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                  _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                  _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                                 _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                                  _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                                            bll.CreateLog(createDoctorClinicWorkingSchedualDto, null, EnumChange.Scheduele, doctorId.Value, userId, "");
                                        }
                                        //response.Data = new OperationStatues { Statues = true };
                                        //response.Success = true;
                                        //response.MessageCode = 201;
                                        // }

                                    }
                                    else
                                    {
                                        response.Data = new OperationStatues { Statues = false };
                                        response.Success = false;
                                        response.MessageCode = 400;
                                        response.Message = ErrorMessage.CreateClinicFirst;
                                    }
                                }
                                else
                                {
                                    var HEntity = GetSchedualOverLap(schedualOvelLapDto);
                                    response.Data = new OperationStatues { Statues = false };
                                    response.Success = true;
                                    response.MessageCode = 220;
                                    response.Message = "Overlap With Clinic " + HEntity.Name;
                                }
                            }
                            else
                            {
                                response.Data = new OperationStatues { Statues = false };
                                response.Success = false;
                                response.MessageCode = 400;
                                response.Message = ErrorMessage.SchedualOverlap;
                            }
                        }
                        else
                        {
                            var overlap = CheckSchedualOverLap(schedualOvelLapDto);
                            int MedTypeID = 0;
                            if (!overlap)
                            {
                                var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                var medTyp = new DoctorMedicalExaminationType();
                                if (medType == null || medType.Count() == 0)
                                {

                                    medTyp.DoctorId = doctorId.Value;
                                    medTyp.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                    _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                    _unitOfWork.Commit();
                                    MedTypeID = medTyp.Id;
                                }
                                else
                                {
                                    medTyp = medType.ToList()[0];
                                    MedTypeID = medType.ToList()[0].Id;
                                }
                                createDoctorClinicWorkingSchedualDto.DayId = 0; //GetDayNo(createDoctorClinicWorkingSchedualDto.WorkingDate.Value);
                                var HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                                HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);


                                DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                                doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);

                                if (HealthEntityDoctorWorkingDay == null)
                                {
                                    HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                    HealthEntityDoctorWorkingDay.DayId = createDoctorClinicWorkingSchedualDto.DayId;
                                    HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                    HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                    _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                    //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                    //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                    //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                                }

                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);
                                _unitOfWork.Commit();
                                if (!isCsUser)
                                {
                                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                               _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                                _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                                    bll.CreateLog(createDoctorClinicWorkingSchedualDto, null, EnumChange.Scheduele, doctorId.Value, userId, "");
                                }
                                response.Data = new OperationStatues { Statues = true };
                                response.Success = true;
                                response.MessageCode = 200;
                            }
                            else if (!CheckSchedualOverLapClinic(schedualOvelLapDto) || (isCsUser))
                            {
                                if (createDoctorClinicWorkingSchedualDto.OverlapApproved.Value || isCsUser)
                                {
                                    //  var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == createDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);
                                    if (doctorClinic != null)
                                    {
                                        //if (doctor.StatusId == (int)DoctorStatus.InReview || isCsUser)
                                        //{



                                        var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == createDoctorClinicWorkingSchedualDto.DayId).ToList();
                                        if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                        }
                                        else
                                        {
                                            foreach (var item in HealthEntityDoctorWorkingDays)
                                            {
                                                if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                                {
                                                    HealthEntityDoctorWorkingDay = item;
                                                }
                                            }
                                        }
                                        DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                                        doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);

                                        var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                        var medTyp = new DoctorMedicalExaminationType();
                                        if (medType == null || medType.Count() == 0)
                                        {

                                            medTyp.DoctorId = doctorId.Value;
                                            medTyp.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                            _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                            _unitOfWork.Commit();
                                            MedTypeID = medTyp.Id;
                                        }
                                        else
                                        {
                                            medTyp = medType.ToList()[0];
                                            MedTypeID = medType.ToList()[0].Id;
                                        }
                                        if (HealthEntityDoctorWorkingDay == null)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay.DayId = createDoctorClinicWorkingSchedualDto.DayId;
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                            _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                                        }

                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);
                                        _unitOfWork.Commit();
                                        response.Data = new OperationStatues { Statues = true };
                                        response.Success = true;
                                        response.MessageCode = 200;
                                        //}
                                        //else
                                        //{
                                        if (!isCsUser)
                                        {
                                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                                            bll.CreateLog(createDoctorClinicWorkingSchedualDto, null, EnumChange.Scheduele, doctorId.Value, userId, "");

                                        }
                                        //response.Data = new OperationStatues { Statues = true };
                                        //response.Success = true;
                                        //response.MessageCode = 201;
                                        // }

                                    }
                                    else
                                    {
                                        response.Data = new OperationStatues { Statues = false };
                                        response.Success = false;
                                        response.MessageCode = 400;
                                        response.Message = ErrorMessage.CreateClinicFirst;
                                    }
                                }
                                else
                                {
                                    var HEntity = GetSchedualOverLap(schedualOvelLapDto);
                                    response.Data = new OperationStatues { Statues = false };
                                    response.Success = true;
                                    response.MessageCode = 220;
                                    response.Message = "Overlap With Clinic " + HEntity.Name;
                                }
                            }
                            else
                            {
                                response.Data = new OperationStatues { Statues = false };
                                response.Success = false;
                                response.MessageCode = 400;
                                response.Message = ErrorMessage.SchedualOverlap;
                            }
                        }


                    }
                    catch (Exception ex)
                    {


                        _unitOfWork.Dispose();
                        response.Data = new OperationStatues { Statues = false };
                        response.Success = false;
                        response.MessageCode = 500;
                        response.Message = ErrorMessage.InternalServerError;
                    }

                    //}
                }
                else
                {
                    response.Data = new OperationStatues { Statues = false };
                    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = errorMessages;
                }

            }
            //else
            //{
            //    response.Success = false;
            //    response.Message = ErrorMessage.CreateDoctorProfileFirst;
            //    response.MessageCode = 400;
            //}
            return response;

        }

        public async Task<IResponse<OperationStatues>> CreateDoctorServicesWorkingSchedual(HealthEntityDoctorWorkingSchedualDto createDoctorClinicWorkingSchedualDto, int userId)
        {
            var response = new Response<OperationStatues>();
            var validator = new HealthEntityDoctorWorkingSchedualDtoValidation();
            var result = validator.Validate(createDoctorClinicWorkingSchedualDto);
            var doctorId = GetDoctorIdByUSerId(userId);
            if (doctorId != null)
            {
                if (result.IsValid)
                {
                    try
                    {



                        var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(createDoctorClinicWorkingSchedualDto);
                        schedualOvelLapDto.DoctorId = doctorId ?? 0;
                        if (!CheckSchedualOverLap(schedualOvelLapDto))
                        {
                            var doctorExistService = await _doctorMedicalExaminationTypeRepository.GetAsync(doc => doc.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value && doc.DoctorId == doctorId);
                            if (doctorExistService == null)
                            {
                                HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = new DoctorMedicalExaminationType();
                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                HealthEntityDoctorWorkingDay.Inactive = false;
                            }

                            HealthEntityDoctorWorkingDay = doctorExistService.DoctorWorkingDays.FirstOrDefault(wd => wd.DayId == createDoctorClinicWorkingSchedualDto.DayId);
                            if (HealthEntityDoctorWorkingDay == null)
                            {
                                HealthEntityDoctorWorkingDay = new DoctorWorkingDay();

                                HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = doctorExistService.Id;

                                var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                            }





                            DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                            doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                            doctorWorkingDayTime.DoctorWorkingDayId = HealthEntityDoctorWorkingDay.Id;
                            doctorWorkingDayTime.Inactive = false;
                            HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);
                            _unitOfWork.Commit();
                            response.Data = new OperationStatues { Statues = true };
                            response.Success = true;
                            response.MessageCode = 200;

                        }
                        else
                        {
                            response.Data = new OperationStatues { Statues = false };
                            response.Success = false;
                            response.MessageCode = 400;
                            response.Message = ErrorMessage.SchedualOverlap;
                        }
                    }
                    catch (Exception ex)
                    {


                        _unitOfWork.Dispose();
                        response.Data = new OperationStatues { Statues = false };
                        response.Success = false;
                        response.MessageCode = 500;
                        response.Message = ErrorMessage.InternalServerError;
                    }

                    //}
                }
                else
                {
                    response.Data = new OperationStatues { Statues = false };
                    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = errorMessages;
                }
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;

        }



        public async Task<IResponse<List<GetHealthEntityDoctorWorkingSchedualDto>>> GetClinicSchedualByClinicId(int clinicId, string lang)
        {
            var response = new Response<List<GetHealthEntityDoctorWorkingSchedualDto>>();
            try
            {
                var clinicDays = await _doctorWorkingDayTimeRepository.GetManyAsync(da => da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId);
                response.Data = _mapper.Map<List<GetHealthEntityDoctorWorkingSchedualDto>>(clinicDays, opts => opts.Items["Lang"] = lang);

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


        public async Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByService(int userId, int medicalExaminationTypeId, string lang)
        {
            var doctorId = GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetDoctorWorkingSchedualDto>>();
            if (doctorId != null)
            {

                try
                {
                    var days = _dayRepository.GetAll();
                    var result = await days.SelectMany(p => p.DoctorWorkingDays.Where(sa => sa.DoctorMedicalExaminationType.DoctorId == doctorId && sa.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId).DefaultIfEmpty(), (p, b) => new GetDoctorWorkingSchedualDto
                    {
                        DayId = p.Id,
                        DayName = lang.ToLower() == "en" ? p.Name : p.NameAr,
                        Active = b != null ? true : false,
                        DayPeriodCount = b != null ? b.DoctorWorkingDayTimes != null ? b.DoctorWorkingDayTimes.Count : 0 : 0,
                        //       FixedFee =p. b != null ? b.HealthEntityDoctor != null ? b.HealthEntityDoctor.HealthEntity.FixedFee : 0 : 0
                    }).ToListAsync();

                    response.Data = result;

                }
                catch (Exception ex)
                {

                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }



        public async Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorSchedualByServiceDayId(int userId, int dayId, int medicalExaminationTypeId, string lang)
        {
            var response = new Response<List<GetDoctorServiceWorkingSchedualDto>>();
            var doctorId = GetDoctorIdByUSerId(userId);
            if (doctorId != null)
            {
                try
                {

                    var clinicDays = await _doctorWorkingDayTimeRepository.GetManyAsync(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId && da.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId == doctorId && da.Inactive == false);
                    response.Data = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(clinicDays, opts => opts.Items["Lang"] = lang);

                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else

            {

                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;



        }

        //Added to change log
        public async Task<IResponse<OperationStatues>> UpdateDoctorClinicSchedual(UpdateDoctorClinicWorkingSchedualDto updateDoctorClinicWorkingSchedualDto, int UserID = 0)
        {
            if (updateDoctorClinicWorkingSchedualDto.OverlapApproved.HasValue == false)
                updateDoctorClinicWorkingSchedualDto.OverlapApproved = false;
            var response = new Response<OperationStatues>();
            var val = new UpdateDoctorClinicWorkingSchedualDtoValidation();
            var result = val.Validate(updateDoctorClinicWorkingSchedualDto);
            updateDoctorClinicWorkingSchedualDto.TimeFrom = toEnglishNumber(updateDoctorClinicWorkingSchedualDto.TimeFrom);
            updateDoctorClinicWorkingSchedualDto.TimeTo = toEnglishNumber(updateDoctorClinicWorkingSchedualDto.TimeTo);
            var TimeT = TimeSpan.Parse(updateDoctorClinicWorkingSchedualDto.TimeTo);
            var TimeF = TimeSpan.Parse(updateDoctorClinicWorkingSchedualDto.TimeFrom);
            if (TimeF >= TimeT)
            {
                response.Data = new OperationStatues { Statues = false };

                response.Success = false;
                response.MessageCode = 400;
                response.Message = ErrorMessage.InvalidScheduleTimes;
            }
            else
            {

                var userEntity = _userRepository.GetById(UserID);


                if (result.IsValid)
                {
                    try
                    {

                        //var response = new Response<OperationStatues>();
                        //try
                        //{
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                        var AppoutputEntity = await _doctorWorkingDayTimeRepository.Where(a => a.Id == updateDoctorClinicWorkingSchedualDto.SchedualId).Include(a => a.DoctorWorkingDay).FirstOrDefaultAsync();
                        var appointments = _patientAppointmentRepository.Where(a => a.DoctorWorkingDayTime.DoctorWorkingDayId == AppoutputEntity.DoctorWorkingDayId
                        && a.IsCancel == false && a.IsCompleted == false && a.IsNoShow == false
                        && ((a.AppointmentDate.TimeOfDay < TimeSpan.Parse(updateDoctorClinicWorkingSchedualDto.TimeFrom)
                        || a.AppointmentDate.TimeOfDay > TimeSpan.Parse(updateDoctorClinicWorkingSchedualDto.TimeTo)) ||
                        a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId != updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)).ToList();
                        if (appointments.Count() > 0)
                        {

                            //var app = appointments.Where(a => a.AppointmentDate.AddHours(-1) < DateTime.Now.AddHours(3) && a.AppointmentDate > DateTime.Now.AddHours(3));

                            //if (app.Count() > 0)
                            //{
                            //    _unitOfWork.Dispose();
                            //    response.Success = true;
                            //    response.MessageCode = 204;
                            //    response.Message = "";
                            //}
                            //else
                            //{

                            if (!updateDoctorClinicWorkingSchedualDto.IsApproved)
                            {
                                _unitOfWork.Dispose();
                                response.Success = true;
                                response.MessageCode = 206;
                                response.Message = "";
                            }
                            else
                            {
                                string title = " الغاء الموعد";

                                foreach (var appointment in appointments)
                                {
                                    var app1 = _patientAppointmentRepository.Where(a => a.Id == appointment.Id).FirstOrDefault();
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
                                    appointment.IsCancel = true;
                                    appointment.CancelBy = (int)CancelBy.Doctor;
                                    var user = _doctorRepository.Where(a => a.Id == appointment.DoctorId).FirstOrDefault().User;
                                    var fcm = user.FCM;
                                    var AppointmentDTO = _mapper.Map<GetBookingInformationDetails>(appointment);
                                    if (userEntity.UserTypeId == 2)
                                        bll.CreateCreticalLog(AppointmentDTO, null, EnumChange.CancelAppointment, appointment.Id, UserID, "", "", 0);

                                    if (fcm != null && fcm.Length > 10)
                                    {
                                        StringBuilder body = new StringBuilder();
                                        body.Append("لقد قام المريض بالغاء الموعد   ");
                                        body.Append(" المريض ");

                                        body.Append(appointment.Patient.FullNameAr.Replace('*', ' '));
                                        body.AppendLine();
                                        body.Append(" تاريخ الموعد : ");
                                        body.Append(appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                                        body.AppendLine();
                                        body.Append(" العنوان ");
                                        body.Append(adress);
                                        body.AppendLine();
                                        body.Append(" برجاء مراجعة جدول مواعيدك ");



                                        await _notificationSrv.Sendreminder(title, body.ToString(), fcm, user.Id);

                                    }
                                }
                                var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(updateDoctorClinicWorkingSchedualDto);

                                var docID = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == schedualOvelLapDto.ClinicId).FirstOrDefault().DoctorId;
                                schedualOvelLapDto.DoctorId = docID;
                                var overlap = CheckSchedualOverLap(schedualOvelLapDto);
                                var doctorEntity = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == updateDoctorClinicWorkingSchedualDto.ClinicId).FirstOrDefault();
                                if (doctorEntity != null)
                                    doctorId = doctorEntity.DoctorId;
                                var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorId);
                                if (!overlap)
                                {
                                    var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == updateDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);
                                    if (doctorClinic != null)
                                    {

                                        //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                                        //{
                                        var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == updateDoctorClinicWorkingSchedualDto.DayId).ToList();
                                        if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(updateDoctorClinicWorkingSchedualDto);
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                        }
                                        else
                                        {
                                            foreach (var item in HealthEntityDoctorWorkingDays)
                                            {
                                                if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                                {
                                                    HealthEntityDoctorWorkingDay = item;
                                                }
                                            }
                                        }

                                        // HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                                        //}
                                        //else
                                        //{
                                        var OlddoctorWorkingDayTime = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId);



                                        bll.CreateLog(updateDoctorClinicWorkingSchedualDto, OlddoctorWorkingDayTime, EnumChange.Scheduele, doctor.Id, UserID, "");
                                        //response.Data = new OperationStatues { Statues = true };
                                        //response.Success = true;
                                        //response.MessageCode = 201;
                                        //}
                                        var doctorWorkingDayTime = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId);


                                        doctorWorkingDayTime = _mapper.Map(updateDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);

                                        int MedTypeID = 0;
                                        var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                        var medTyp = new DoctorMedicalExaminationType();
                                        if (medType == null || medType.Count() == 0)
                                        {

                                            medTyp.DoctorId = doctorId.Value;
                                            medTyp.MedicalExaminationTypeId = updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                            _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                            _unitOfWork.Commit();
                                            MedTypeID = medTyp.Id;
                                        }
                                        else
                                        {
                                            medTyp = medType.ToList()[0];
                                            MedTypeID = medType.ToList()[0].Id;
                                        }
                                        if (HealthEntityDoctorWorkingDay == null)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay.DayId = updateDoctorClinicWorkingSchedualDto.DayId;
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                            _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                            _unitOfWork.Commit();
                                        }

                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        if (updateDoctorClinicWorkingSchedualDto.WorkingDate != null)
                                            HealthEntityDoctorWorkingDay.WorkingDate = updateDoctorClinicWorkingSchedualDto.WorkingDate;
                                        doctorWorkingDayTime.DoctorWorkingDayId = HealthEntityDoctorWorkingDay.Id;
                                        _unitOfWork.Commit();
                                        response.Data = new OperationStatues { Statues = true };
                                        response.Success = true;
                                        response.MessageCode = 200;

                                    }
                                    else
                                    {
                                        response.Data = new OperationStatues { Statues = false };
                                        response.Success = false;
                                        response.MessageCode = 400;
                                        response.Message = ErrorMessage.CreateClinicFirst;
                                    }


                                }
                                else if (!CheckSchedualOverLapClinic(schedualOvelLapDto))
                                {
                                    if (updateDoctorClinicWorkingSchedualDto.OverlapApproved.Value)
                                    {
                                        var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == updateDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);
                                        if (doctorClinic != null)
                                        {
                                            //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                                            //{



                                            var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == updateDoctorClinicWorkingSchedualDto.DayId).ToList();
                                            if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                            {
                                                HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                                HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(updateDoctorClinicWorkingSchedualDto);
                                                HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                                var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                            }
                                            else
                                            {
                                                foreach (var item in HealthEntityDoctorWorkingDays)
                                                {
                                                    if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                                    {
                                                        HealthEntityDoctorWorkingDay = item;
                                                    }
                                                }
                                            }

                                            // HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                                            //}
                                            //else
                                            //{
                                            var OlddoctorWorkingDayTime = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId);

                                            //                   ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                            // _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                            // _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                            // _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository,
                                            //_mapper, _unitOfWork);
                                            bll.CreateLog(updateDoctorClinicWorkingSchedualDto, OlddoctorWorkingDayTime, EnumChange.Scheduele, 0, UserID, "");
                                            //}
                                            DoctorWorkingDayTime doctorWorkingDayTime = _doctorWorkingDayTimeRepository.Where(a => a.Id == updateDoctorClinicWorkingSchedualDto.SchedualId).FirstOrDefault();
                                            doctorWorkingDayTime = _mapper.Map(updateDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                                            int MedTypeID = 0;
                                            var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                            var medTyp = new DoctorMedicalExaminationType();
                                            if (medType == null || medType.Count() == 0)
                                            {

                                                medTyp.DoctorId = doctorId.Value;
                                                medTyp.MedicalExaminationTypeId = updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                                _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                                _unitOfWork.Commit();
                                                MedTypeID = medTyp.Id;
                                            }
                                            else
                                            {
                                                medTyp = medType.ToList()[0];
                                                MedTypeID = medType.ToList()[0].Id;
                                            }
                                            if (HealthEntityDoctorWorkingDay == null)
                                            {
                                                HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                                HealthEntityDoctorWorkingDay.DayId = updateDoctorClinicWorkingSchedualDto.DayId;
                                                HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                                HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                                _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                                //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                                //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                                //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                                            }
                                            if (updateDoctorClinicWorkingSchedualDto.WorkingDate != null)
                                                HealthEntityDoctorWorkingDay.WorkingDate = updateDoctorClinicWorkingSchedualDto.WorkingDate;
                                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                            response.Data = new OperationStatues { Statues = true };
                                            response.Success = true;
                                            response.MessageCode = 200;
                                            _unitOfWork.Commit();
                                        }
                                        else
                                        {
                                            response.Data = new OperationStatues { Statues = false };
                                            response.Success = false;
                                            response.MessageCode = 400;
                                            response.Message = ErrorMessage.CreateClinicFirst;
                                        }
                                    }
                                    else
                                    {
                                        response.Data = new OperationStatues { Statues = false };
                                        response.Success = true;
                                        response.MessageCode = 220;
                                        response.Message = "Overlap";
                                    }
                                }
                                else
                                {
                                    response.Data = new OperationStatues { Statues = false };
                                    response.Success = false;
                                    response.MessageCode = 400;
                                    response.Message = ErrorMessage.SchedualOverlap;
                                }
                                //                _unitOfWork.Commit();
                                //                response.Data = new OperationStatues { Statues = true };
                                //                response.Success = true;
                                //                response.MessageCode = 200;
                                //                response.Message = "";
                                //            }
                                //        }

                                //        //_unitOfWork.Dispose();
                                //        //response.Data = new OperationStatues { Statues = false };
                                //        //response.Success = false;
                                //        //response.MessageCode = 500;
                                //        //response.Message = "There is Appointments in this Period";
                                //    }
                                //    else
                                //    {
                                //        outputEntity.Inactive = true;
                                //        _unitOfWork.Commit();
                                //        response.Data = new OperationStatues { Statues = true };
                                //        response.Success = true;
                                //        response.MessageCode = 200;
                                //        response.Message = "";
                                //    }

                                //}
                                //catch
                                //{
                                //    _unitOfWork.Dispose();
                                //    response.Data = new OperationStatues { Statues = false };
                                //    response.Success = false;
                                //    response.MessageCode = 500;
                                //    response.Message = ErrorMessage.InternalServerError;
                                //}
                                //return response;



                            }
                            // }
                        }
                        else
                        {
                            var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(updateDoctorClinicWorkingSchedualDto);

                            var docID = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId).DoctorWorkingDay.HealthEntityDoctor.DoctorId;


                            //  var docID = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == schedualOvelLapDto.ClinicId).FirstOrDefault().DoctorId;
                            schedualOvelLapDto.DoctorId = docID;
                            var overlap = CheckSchedualOverLap(schedualOvelLapDto);
                            //var doctorEntity = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == updateDoctorClinicWorkingSchedualDto.ClinicId).FirstOrDefault();
                            //if (doctorEntity != null)
                            doctorId = docID;
                            var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorId);
                            if (!overlap)
                            {
                                var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == updateDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);
                                if (doctorClinic != null)
                                {

                                    //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                                    //{
                                    var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == updateDoctorClinicWorkingSchedualDto.DayId).ToList();
                                    if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                    {
                                        HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                        HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(updateDoctorClinicWorkingSchedualDto);
                                        HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                        var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                    }
                                    else
                                    {
                                        foreach (var item in HealthEntityDoctorWorkingDays)
                                        {
                                            if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                            {
                                                HealthEntityDoctorWorkingDay = item;
                                            }
                                        }
                                    }

                                    // HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                                    //}
                                    //else
                                    //{
                                    var OlddoctorWorkingDayTime = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId);
                                    //        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                    // _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                    // _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                    // _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository,
                                    //_mapper, _unitOfWork);

                                    bll.CreateLog(updateDoctorClinicWorkingSchedualDto, OlddoctorWorkingDayTime, EnumChange.Scheduele, doctor.Id, UserID, "");
                                    //response.Data = new OperationStatues { Statues = true };
                                    //response.Success = true;
                                    //response.MessageCode = 201;
                                    //}


                                    var doctorWorkingDayTime = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId);


                                    doctorWorkingDayTime = _mapper.Map(updateDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);

                                    int MedTypeID = 0;
                                    var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                    var medTyp = new DoctorMedicalExaminationType();
                                    if (medType == null || medType.Count() == 0)
                                    {

                                        medTyp.DoctorId = doctorId.Value;
                                        medTyp.MedicalExaminationTypeId = updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                        _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                        _unitOfWork.Commit();
                                        MedTypeID = medTyp.Id;
                                    }
                                    else
                                    {
                                        medTyp = medType.ToList()[0];
                                        MedTypeID = medType.ToList()[0].Id;
                                    }
                                    if (HealthEntityDoctorWorkingDay == null)
                                    {
                                        HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                        HealthEntityDoctorWorkingDay.DayId = updateDoctorClinicWorkingSchedualDto.DayId;
                                        HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                        //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                        //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                        //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                        _unitOfWork.Commit();
                                    }
                                    HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                    if (updateDoctorClinicWorkingSchedualDto.WorkingDate != null)
                                        HealthEntityDoctorWorkingDay.WorkingDate = updateDoctorClinicWorkingSchedualDto.WorkingDate;
                                    doctorWorkingDayTime.DoctorWorkingDayId = HealthEntityDoctorWorkingDay.Id;

                                    response.Data = new OperationStatues { Statues = true };
                                    _unitOfWork.Commit();
                                    response.Success = true;
                                    response.MessageCode = 200;

                                }
                                else
                                {
                                    response.Data = new OperationStatues { Statues = false };
                                    response.Success = false;
                                    response.MessageCode = 400;
                                    response.Message = ErrorMessage.CreateClinicFirst;
                                }


                            }
                            else if (!CheckSchedualOverLapClinic(schedualOvelLapDto))
                            {
                                if (updateDoctorClinicWorkingSchedualDto.OverlapApproved.Value)
                                {
                                    var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == updateDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == doctorId);
                                    if (doctorClinic != null)
                                    {
                                        //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                                        //{



                                        var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == updateDoctorClinicWorkingSchedualDto.DayId).ToList();
                                        if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(updateDoctorClinicWorkingSchedualDto);
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                                        }
                                        else
                                        {
                                            foreach (var item in HealthEntityDoctorWorkingDays)
                                            {
                                                if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                                {
                                                    HealthEntityDoctorWorkingDay = item;
                                                }
                                            }
                                        }

                                        // HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                                        //}
                                        //else
                                        //{
                                        var OlddoctorWorkingDayTime = _doctorWorkingDayTimeRepository.GetById(updateDoctorClinicWorkingSchedualDto.SchedualId);

                                        //            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                        // _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                        // _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                        // _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository,
                                        //_mapper, _unitOfWork);
                                        bll.CreateLog(updateDoctorClinicWorkingSchedualDto, OlddoctorWorkingDayTime, EnumChange.Scheduele, 0, UserID, "");
                                        //}
                                        DoctorWorkingDayTime doctorWorkingDayTime = _doctorWorkingDayTimeRepository.Where(a => a.Id == updateDoctorClinicWorkingSchedualDto.SchedualId).FirstOrDefault();
                                        doctorWorkingDayTime = _mapper.Map(updateDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                                        int MedTypeID = 0;
                                        var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                                        var medTyp = new DoctorMedicalExaminationType();
                                        if (medType == null || medType.Count() == 0)
                                        {

                                            medTyp.DoctorId = doctorId.Value;
                                            medTyp.MedicalExaminationTypeId = updateDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                                            _doctorMedicalExaminationTypeRepository.Add(medTyp);
                                            _unitOfWork.Commit();
                                            MedTypeID = medTyp.Id;
                                        }
                                        else
                                        {
                                            medTyp = medType.ToList()[0];
                                            MedTypeID = medType.ToList()[0].Id;
                                        }
                                        if (HealthEntityDoctorWorkingDay == null)
                                        {
                                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                                            HealthEntityDoctorWorkingDay.DayId = updateDoctorClinicWorkingSchedualDto.DayId;
                                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                            _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                                        }
                                        if (updateDoctorClinicWorkingSchedualDto.WorkingDate != null)
                                            HealthEntityDoctorWorkingDay.WorkingDate = updateDoctorClinicWorkingSchedualDto.WorkingDate;
                                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                                        _unitOfWork.Commit();
                                        response.Data = new OperationStatues { Statues = true };
                                        response.Success = true;
                                        response.MessageCode = 200;
                                    }
                                    else
                                    {
                                        response.Data = new OperationStatues { Statues = false };
                                        response.Success = false;
                                        response.MessageCode = 400;
                                        response.Message = ErrorMessage.CreateClinicFirst;
                                    }
                                }
                                else
                                {
                                    response.Data = new OperationStatues { Statues = false };
                                    response.Success = true;
                                    response.MessageCode = 220;
                                    response.Message = "Overlap";
                                }
                            }
                            else
                            {
                                response.Data = new OperationStatues { Statues = false };
                                response.Success = false;
                                response.MessageCode = 400;
                                response.Message = ErrorMessage.SchedualOverlap;
                            }
                        }
                    }
                    catch (Exception ex)
                    {


                        _unitOfWork.Dispose();

                        response.Success = false;
                        response.MessageCode = 500;
                        response.Message = ErrorMessage.InternalServerError;
                    }

                    //}
                }
                else
                {
                    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = errorMessages;
                }
            }
            //else
            //{
            //    response.Success = false;
            //    response.Message = ErrorMessage.CreateDoctorProfileFirst;
            //    response.MessageCode = 400;
            //}
            return response;

            //var response = new Response<GetDoctorServiceWorkingSchedualDto>();

            //var TimeT = TimeSpan.Parse(updateDoctorClinicWorkingSchedualDto.TimeTo);
            //var TimeF = TimeSpan.Parse(updateDoctorClinicWorkingSchedualDto.TimeFrom);
            //if (TimeF >= TimeT)
            //{
            //    response.Success = false;
            //    response.MessageCode = 400;
            //    response.Message = ErrorMessage.InvalidScheduleTimes;
            //}
            //else
            //{
            //    if (result.IsValid)
            //    {
            //        try
            //        {
            //            var doctorClinicWorkingDayTime = await _doctorWorkingDayTimeRepository.GetByIdAsync(updateDoctorClinicWorkingSchedualDto.SchedualId);
            //            doctorId = doctorClinicWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType != null ? doctorClinicWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId : doctorClinicWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.DoctorId;
            //            var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(updateDoctorClinicWorkingSchedualDto);
            //            schedualOvelLapDto.DoctorId = doctorId ?? 0;
            //            schedualOvelLapDto.SchedualId = updateDoctorClinicWorkingSchedualDto.SchedualId;

            //            if (!CheckSchedualOverLap(schedualOvelLapDto))
            //            {

            //                doctorClinicWorkingDayTime = _mapper.Map(updateDoctorClinicWorkingSchedualDto, doctorClinicWorkingDayTime);
            //                ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
            //                     _doctorSubSpecialistRepository,
            //                    _mapper, _unitOfWork);
            //                bll.CreateLog(updateDoctorClinicWorkingSchedualDto, null, EnumChange.Scheduele, 0, UserID, "");

            //                _unitOfWork.Commit();
            //            }
            //            else
            //            {
            //                response.Success = false;
            //                response.MessageCode = 400;
            //                response.Message = ErrorMessage.SchedualOverlap;
            //            }
            //        }
            //        catch (Exception ex)
            //        {
            //            _unitOfWork.Dispose();
            //            response.Success = false;
            //            response.MessageCode = 500;
            //            response.Message = ErrorMessage.InternalServerError;
            //        }




            //    }
            //    else
            //    {
            //        string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //        response.Success = false;
            //        response.MessageCode = 400;
            //        response.Message = errorMessages;
            //    }
            //}
            //return response;


        }
        public List<GetDoctorWorkingSchedualDto> _getDoctorClinicSchedualByClinicId(int clinicId, int MedicalExaminationTypeId, string lang)
        {
            List<GetDoctorWorkingSchedualDto> list = new List<GetDoctorWorkingSchedualDto>();

            try
            {
                var days = _dayRepository.GetAll().Select(p => new GetDoctorWorkingSchedualDto
                {
                    DayId = p.Id,
                    DayName = lang.ToLower() == "en" ? p.Name : p.NameAr

                }).ToList();



                var hd = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == clinicId).FirstOrDefault();
                var AllServices = _healthEntityDoctorRepository.Where(a => a.DoctorId == hd.DoctorId).Include("DoctorWorkingDays.DoctorMedicalExaminationType").SelectMany(a => a.DoctorWorkingDays).GroupBy(a => new { id = a.DoctorMedicalExaminationType.MedicalExaminationType.Id, name = a.DoctorMedicalExaminationType.MedicalExaminationType.Name }).
                      Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = a.Key.name }).ToList();

                foreach (var item in days)
                {
                    if (item.DayId > 0)
                    {

                        var c = _doctorWorkingDayTimeRepository.Where(a => a.DoctorWorkingDay.DayId == item.DayId && a.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId && a.Inactive == false && a.DoctorWorkingDay.Inactive == false && (a.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == MedicalExaminationTypeId || MedicalExaminationTypeId == 0));
                        item.DayPeriodCount = c.Count();
                        item.ScheduleDetails = getSchedule(clinicId, item.DayId, MedicalExaminationTypeId, "", lang);

                    }
                    else
                    {
                        //  item.FixedFee = _healthEntityRepository.GetById(clinicId).FixedFee;

                        var c2 = _doctorWorkingDayTimeRepository.Where(a => a.DoctorWorkingDay.WorkingDate != null && a.DoctorWorkingDay.WorkingDate >= DateTime.Now.Date && a.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId && a.Inactive == false && a.DoctorWorkingDay.Inactive == false && (a.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == MedicalExaminationTypeId || MedicalExaminationTypeId == 0));
                        item.DayPeriodCount = c2.Count();
                        //item.ScheduleDetails = getSchedule(clinicId, item.DayId, MedicalExaminationTypeId, "", lang);
                        item.ScheduleDetails = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(c2, opts => opts.Items["Lang"] = lang);

                        for (int i = c2.Count() - 1; i > -1; i--)
                        {
                            //item.MedicalExaminationTypeId = c2[i].DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                            item.ScheduleDetails[i].MedicalExamationTypeDto = AllServices;
                            var day = c2.Where(da => da.Id == item.ScheduleDetails[i].SchedualId).FirstOrDefault();

                            item.ScheduleDetails[i].MedicalExaminationTypeId = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                            if (lang == "en")
                            {
                                item.ScheduleDetails[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                            }
                            else
                            {


                                item.ScheduleDetails[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                            }
                            item.ScheduleDetails[i].MedicalExaminationTypeImage = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image;


                        }
                    }

                }
                var d0 = days.Where(a => a.DayId == 0).FirstOrDefault();
                days.Remove(d0);
                days.Add(d0);
                return days.ToList();

            }
            catch (Exception ex)
            {

                return null;
            }
        }
        public async Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorClinicSchedualByClinicId(int clinicId, int MedicalExaminationTypeId, string lang)
        {

            var response = new Response<List<GetDoctorWorkingSchedualDto>>();

            var ret = _getDoctorClinicSchedualByClinicId(clinicId, MedicalExaminationTypeId, lang);
            if (ret == null)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            else
            {

                response.Success = true;
                response.MessageCode = 200;
                response.Data = ret;
            }
            return response;
        }
        public List<GetDoctorWorkingSchedualDto> _getDoctorPolyClinicSchedualByClinicId(int DoctorID, int clinicId, string lang)
        {
            List<GetDoctorWorkingSchedualDto> list = new List<GetDoctorWorkingSchedualDto>();

            try
            {
                var days = _dayRepository.GetAll().Select(p => new GetDoctorWorkingSchedualDto
                {
                    DayId = p.Id,
                    DayName = lang.ToLower() == "en" ? p.Name : p.NameAr

                }).ToList();



                var hd = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == clinicId && a.DoctorId == DoctorID).FirstOrDefault();
                var AllServices = _healthEntityDoctorRepository.Where(a => a.DoctorId == hd.DoctorId).Include("DoctorWorkingDays.DoctorMedicalExaminationType").
                    SelectMany(a => a.DoctorWorkingDays).GroupBy(a => new { id = a.DoctorMedicalExaminationType.MedicalExaminationType.Id, name = a.DoctorMedicalExaminationType.MedicalExaminationType.Name }).
                      Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = a.Key.name }).ToList();

                foreach (var item in days)
                {
                    if (item.DayId > 0)
                    {

                        var c = _doctorWorkingDayTimeRepository.Where(a => a.DoctorWorkingDay.DayId == item.DayId && a.DoctorWorkingDay.HealthEntityDoctorId
                         == hd.Id && a.Inactive == false && a.DoctorWorkingDay.Inactive == false
                        );
                        item.DayPeriodCount = c.Count();
                        item.ScheduleDetails = getPolySchedule(DoctorID, clinicId, item.DayId, "", lang);

                    }
                    else
                    {
                        //  item.FixedFee = _healthEntityRepository.GetById(clinicId).FixedFee;

                        var c2 = _doctorWorkingDayTimeRepository.Where(a => a.DoctorWorkingDay.WorkingDate != null &&
                        a.DoctorWorkingDay.WorkingDate >= DateTime.Now.Date && a.DoctorWorkingDay.HealthEntityDoctor.Id == hd.Id
                        && a.Inactive == false && a.DoctorWorkingDay.Inactive == false);
                        item.DayPeriodCount = c2.Count();
                        //item.ScheduleDetails = getSchedule(clinicId, item.DayId, MedicalExaminationTypeId, "", lang);
                        item.ScheduleDetails = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(c2, opts => opts.Items["Lang"] = lang);

                        for (int i = c2.Count() - 1; i > -1; i--)
                        {
                            //item.MedicalExaminationTypeId = c2[i].DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                            item.ScheduleDetails[i].MedicalExamationTypeDto = AllServices;
                            var day = c2.Where(da => da.Id == item.ScheduleDetails[i].SchedualId).FirstOrDefault();

                            item.ScheduleDetails[i].MedicalExaminationTypeId = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                            if (lang == "en")
                            {
                                item.ScheduleDetails[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                            }
                            else
                            {


                                item.ScheduleDetails[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                            }
                            item.ScheduleDetails[i].MedicalExaminationTypeImage = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image;


                        }
                    }

                }
                var d0 = days.Where(a => a.DayId == 0).FirstOrDefault();
                days.Remove(d0);
                days.Add(d0);
                return days.ToList();

            }
            catch (Exception ex)
            {

                return null;
            }
        }

        public async Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorPolyClinicSchedualByClinicId(int clinicId, int doctorID, string lang)
        {

            var response = new Response<List<GetDoctorWorkingSchedualDto>>();

            var ret = _getDoctorPolyClinicSchedualByClinicId(doctorID, clinicId, lang);
            if (ret == null)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            else
            {

                response.Success = true;
                response.MessageCode = 200;
                response.Data = ret;
            }
            return response;
        }

        private List<GetDoctorServiceWorkingSchedualDto> getSchedule(int clinicId, int dayId, int MedicalExaminationTypeID, string BookDate, string lang)
        {
            var hd = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == clinicId).FirstOrDefault();
            var doc = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == clinicId).FirstOrDefault().DoctorId;
            if (hd != null)
            {


                var AllServices = _healthEntityDoctorRepository.Where(a => a.DoctorId == hd.DoctorId).Include("DoctorWorkingDays.DoctorMedicalExaminationType").SelectMany(a => a.DoctorWorkingDays).GroupBy(a => new { id = a.DoctorMedicalExaminationType.MedicalExaminationType.Id, name = a.DoctorMedicalExaminationType.MedicalExaminationType.Name, nameAr = a.DoctorMedicalExaminationType.MedicalExaminationType.NameAr }).
                      Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = lang == "en" ? a.Key.name : a.Key.nameAr }).ToList();
                //var SPclinicDaysq = new List<DoctorWorkingDayTime>();
                //if (dayId ==0)
                //{

                //   var  l = _doctorWorkingDayTimeRepository.Where(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.Inactive == false
                //    && da.Inactive == false && da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId  &&
                //    (da.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == MedicalExaminationTypeID || MedicalExaminationTypeID == 0));

                //    var bookDate = Convert.ToDateTime(BookDate);
                //}
                var clinicDaysq = _doctorWorkingDayTimeRepository.Where(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.Inactive == false
           && da.Inactive == false && da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId &&
           (da.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == MedicalExaminationTypeID || MedicalExaminationTypeID == 0));
                //var clinicDaysq2 = _doctorWorkingDayTimeRepository.Where(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId).ToList();

                var list = new List<GetDoctorServiceWorkingSchedualDto>();
                //if (SPclinicDaysq == null || SPclinicDaysq.Count() == 0)
                //{
                list = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(clinicDaysq, opts => opts.Items["Lang"] = lang);
                //}
                //else
                //    list = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(SPclinicDaysq, opts => opts.Items["Lang"] = lang);
                for (int i = list.Count - 1; i > -1; i--)
                {
                    list[i].MedicalExamationTypeDto = AllServices;
                    var day = clinicDaysq.Where(da => da.Id == list[i].SchedualId).FirstOrDefault();

                    list[i].MedicalExaminationTypeId = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                    if (lang == "en")
                    {
                        list[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                    }
                    else
                    {


                        list[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                    }
                    list[i].MedicalExaminationTypeImage = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image;
                    if (!string.IsNullOrWhiteSpace(BookDate))
                    {
                        var bookDate = Convert.ToDateTime(BookDate);

                        var appointmentList = _patientAppointmentRepository.Where(sa => sa.AppointmentDate.Date == bookDate.Date &&
                        sa.DoctorId == doc && sa.IsCancel == false && sa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId)
                            .Select(a => a.AppointmentDate.ToString("yyyy-MM-dd HH:mm")); list[i].BookedAppointments = appointmentList.ToList();
                        DateTime BookDatetime = bookDate.Add(TimeSpan.Parse(list[i].TimeTo));
                        if (BookDatetime < DateTime.Now)
                        {
                            list.RemoveAt(i);
                        }


                    }

                }

                return list;
            }
            else return null;
        }

        private List<GetDoctorServiceWorkingSchedualDto> getPolySchedule(int DoctorID, int clinicId, int dayId, string BookDate, string lang)
        {
            var hd = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == clinicId && a.DoctorId == DoctorID).FirstOrDefault();

            if (hd != null)
            {


                var AllServices = _healthEntityDoctorRepository.Where(a => a.DoctorId == hd.DoctorId).Include("DoctorWorkingDays.DoctorMedicalExaminationType").SelectMany(a => a.DoctorWorkingDays).GroupBy(a => new { id = a.DoctorMedicalExaminationType.MedicalExaminationType.Id, name = a.DoctorMedicalExaminationType.MedicalExaminationType.Name, nameAr = a.DoctorMedicalExaminationType.MedicalExaminationType.NameAr }).
                      Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = lang == "en" ? a.Key.name : a.Key.nameAr }).ToList();
                //var SPclinicDaysq = new List<DoctorWorkingDayTime>();
                //if (dayId ==0)
                //{

                //   var  l = _doctorWorkingDayTimeRepository.Where(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.Inactive == false
                //    && da.Inactive == false && da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId  &&
                //    (da.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == MedicalExaminationTypeID || MedicalExaminationTypeID == 0));

                //    var bookDate = Convert.ToDateTime(BookDate);
                //}
                var clinicDaysq = _doctorWorkingDayTimeRepository.Where(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.Inactive == false
           && da.Inactive == false && da.DoctorWorkingDay.HealthEntityDoctor.Id == hd.Id);
                //var clinicDaysq2 = _doctorWorkingDayTimeRepository.Where(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId).ToList();

                var list = new List<GetDoctorServiceWorkingSchedualDto>();
                //if (SPclinicDaysq == null || SPclinicDaysq.Count() == 0)
                //{
                list = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(clinicDaysq, opts => opts.Items["Lang"] = lang);
                //}
                //else
                //    list = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(SPclinicDaysq, opts => opts.Items["Lang"] = lang);
                for (int i = list.Count - 1; i > -1; i--)
                {
                    list[i].MedicalExamationTypeDto = AllServices;
                    var day = clinicDaysq.Where(da => da.Id == list[i].SchedualId).FirstOrDefault();

                    list[i].MedicalExaminationTypeId = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                    if (lang == "en")
                    {
                        list[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                    }
                    else
                    {


                        list[i].MedicalExaminationTypeName = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                    }
                    list[i].MedicalExaminationTypeImage = day.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image;
                    if (!string.IsNullOrWhiteSpace(BookDate))
                    {
                        var bookDate = Convert.ToDateTime(BookDate);

                        var appointmentList = _patientAppointmentRepository.Where(sa => sa.AppointmentDate.Date == bookDate.Date &&
                        sa.DoctorId == doctorId && sa.IsCancel == false && sa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId)
                            .Select(a => a.AppointmentDate.ToString("yyyy-MM-dd HH:mm")); list[i].BookedAppointments = appointmentList.ToList();
                        DateTime BookDatetime = bookDate.Add(TimeSpan.Parse(list[i].TimeTo));
                        if (BookDatetime < DateTime.Now)
                        {
                            list.RemoveAt(i);
                        }


                    }

                }

                return list;
            }
            else return null;
        }
        public async Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorClinicSchedualByClinicDayId(int clinicId, int dayId, int MedicalExaminationTypeID, string BookDate, string lang)
        {
            var response = new Response<List<GetDoctorServiceWorkingSchedualDto>>();
            try
            {
                var list = getSchedule(clinicId, dayId, MedicalExaminationTypeID, BookDate, lang);


                response.Data = list;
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

        public async Task<IResponse<List<MedicalExamationTypeDto>>> GetMedicalExaminationTypeForClinic(int clinicId, string lang)
        {
            var response = new Response<List<MedicalExamationTypeDto>>();
            try
            {
                var hd = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == clinicId).FirstOrDefault();
                if (hd != null)
                {
                    var AllServices = _healthEntityDoctorRepository.Where(a => a.DoctorId == hd.DoctorId).Include("DoctorWorkingDays.DoctorMedicalExaminationType").SelectMany(a => a.DoctorWorkingDays).GroupBy(a => new { id = a.DoctorMedicalExaminationType.MedicalExaminationType.Id, name = a.DoctorMedicalExaminationType.MedicalExaminationType.Name, image = a.DoctorMedicalExaminationType.MedicalExaminationType.Image }).
                     Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = a.Key.name, Image = a.Key.image }).ToList();
                    response.Data = AllServices;
                }
                else
                {

                    return null;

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
        public async Task<IResponse<OperationStatues>> DeleteDoctorClinicSchedual(int schedualId, bool IsApproved, int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                var UserEntity = _userRepository.GetById(UserID);
                var outputEntity = await _doctorWorkingDayTimeRepository.Where(a => a.Id == schedualId).Include(a => a.DoctorWorkingDay).FirstOrDefaultAsync();
                var appointments = _patientAppointmentRepository.Where(a => a.DoctorWorkingDayTime.DoctorWorkingDayId == outputEntity.DoctorWorkingDayId
               && a.IsCancel == false && a.IsCompleted == false && a.IsNoShow == false);
                if (appointments.Count() > 0)
                {
                    var app = appointments.Where(a => a.AppointmentDate.AddHours(-1) < DateTime.Now.AddHours(3) && a.AppointmentDate > DateTime.Now.AddHours(3));

                    //if (app.Count() > 0)
                    //{
                    //    _unitOfWork.Dispose();
                    //    response.Success = true;
                    //    response.MessageCode = 204;
                    //    response.Message = "";
                    //}
                    //else
                    //{

                    if (!IsApproved)
                    {
                        _unitOfWork.Dispose();
                        response.Success = true;
                        response.MessageCode = 206;
                        response.Message = "";
                    }
                    else
                    {


                        string title = " الغاء الموعد";
                        outputEntity.Inactive = true;
                        foreach (var appointment in appointments)
                        {
                            var app1 = _patientAppointmentRepository.Where(a => a.Id == appointment.Id).FirstOrDefault();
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
                            appointment.IsCancel = true;
                            appointment.CancelBy = (int)CancelBy.Doctor;
                            var user = _doctorRepository.Where(a => a.Id == appointment.DoctorId).FirstOrDefault().User;
                            var fcm = user.FCM;
                            var AppointmentDTO = _mapper.Map<GetBookingInformationDetails>(appointment);
                            if (UserEntity.UserTypeId == 2)
                                bll.CreateCreticalLog(AppointmentDTO, null, EnumChange.CancelAppointment, appointment.Id, user.Id, "", "", 0);

                            if (fcm != null && fcm.Length > 10)
                            {
                                StringBuilder body = new StringBuilder();
                                body.Append("لقد قام المريض بالغاء الموعد   ");
                                body.Append(" المريض ");

                                body.Append(appointment.Patient.FullNameAr.Replace('*', ' '));
                                body.AppendLine();
                                body.Append(" تاريخ الموعد : ");
                                body.Append(appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                                body.AppendLine();
                                body.Append(" العنوان ");
                                body.Append(adress);
                                body.AppendLine();
                                body.Append(" برجاء مراجعة جدول مواعيدك ");



                                await _notificationSrv.Sendreminder(title, body.ToString(), fcm, user.Id);

                            }
                        }


                        bll.CreateLog(outputEntity, null, EnumChange.Scheduele, outputEntity.Id, outputEntity.DoctorWorkingDay.HealthEntityDoctor.Doctor.UserId, "");

                        _unitOfWork.Commit();

                        response.Data = new OperationStatues { Statues = true };
                        response.Success = true;
                        response.MessageCode = 200;
                        response.Message = "";
                    }
                    // }

                    //_unitOfWork.Dispose();
                    //response.Data = new OperationStatues { Statues = false };
                    //response.Success = false;
                    //response.MessageCode = 500;
                    //response.Message = "There is Appointments in this Period";
                }
                else
                {
                    bll.CreateLog(outputEntity, null, EnumChange.Scheduele, outputEntity.Id, outputEntity.DoctorWorkingDay.HealthEntityDoctor.Doctor.UserId, "");

                    outputEntity.Inactive = true;
                    _unitOfWork.Commit();
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                    response.Message = "";
                }

            }
            catch
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }


        #region Doctor CS
        public async Task<IResponse<DoctorProfileStatusDto>> UpdateDoctorCSProfile(UpdateDoctorCSProfileDto doctorCSProfileDto, string imageUrl)
        {
            var response = new Response<DoctorProfileStatusDto>();

            try
            {
                var doctorEntity = await _doctorRepository.GetByIdAsync(doctorCSProfileDto.Id);
                doctorEntity = _mapper.Map(doctorCSProfileDto, doctorEntity);
                doctorEntity.FullName = doctorCSProfileDto.FirstName + "*" + doctorCSProfileDto.MiddelName + "*" + doctorCSProfileDto.LastName;
                doctorEntity.FullNameAr = doctorCSProfileDto.FirstNameAr + "*" + doctorCSProfileDto.MiddelNameAr + "*" + doctorCSProfileDto.LastNameAr;

                if (!string.IsNullOrEmpty(imageUrl))
                {
                    doctorEntity.Image = imageUrl;
                }
                List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
                if (doctorCSProfileDto.DoctorSubSpecialist != null)
                {

                    for (int i = 0; i < doctorCSProfileDto.DoctorSubSpecialist.Count; i++)
                    {

                        DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                        doctorSubSpecialist.SubSpecialistId = doctorCSProfileDto.DoctorSubSpecialist[i];
                        doctorSubSpecialist.DoctorId = doctorEntity.Id;
                        listDoctorSubSpecialist.Add(doctorSubSpecialist);
                    }


                }
                doctorEntity.User.Email = doctorCSProfileDto.Email;
                doctorEntity.User.Phone = doctorCSProfileDto.Phone;
                _doctorSubSpecialistRepository.UpdateCrossTable(listDoctorSubSpecialist, p => p.DoctorId == doctorEntity.Id, "DoctorSubSpecialists");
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

        public async Task<IResponse<List<GetDoctorWorkingSchedualDto>>> GetDoctorSchedualByServiceByCS(int doctorId, int medicalExaminationTypeId, string lang)
        {
            var response = new Response<List<GetDoctorWorkingSchedualDto>>();
            if (doctorId != null)
            {

                try
                {
                    var days = _dayRepository.GetAll();
                    var result = await days.SelectMany(p => p.DoctorWorkingDays.Where(sa => sa.DoctorMedicalExaminationType.DoctorId == doctorId && sa.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId).DefaultIfEmpty(), (p, b) => new GetDoctorWorkingSchedualDto
                    {
                        DayId = p.Id,
                        DayName = lang.ToLower() == "en" ? p.Name : p.NameAr,
                        Active = b != null ? true : false,
                        DayPeriodCount = b != null ? b.DoctorWorkingDayTimes != null ? b.DoctorWorkingDayTimes.Count : 0 : 0,
                        //    FixedFee = b != null ? b.HealthEntityDoctor != null ? b.HealthEntityDoctor.HealthEntity.FixedFee : 0 : 0
                    }).ToListAsync();

                    response.Data = result;

                }
                catch (Exception ex)
                {

                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }


        public async Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorSchedualByServiceDayIdByCS(int doctorId, int dayId, int medicalExaminationTypeId, string lang)
        {
            var response = new Response<List<GetDoctorServiceWorkingSchedualDto>>();
            if (doctorId != null)
            {
                try
                {

                    var clinicDays = await _doctorWorkingDayTimeRepository.GetManyAsync(da => da.DoctorWorkingDay.DayId == dayId && da.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId && da.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId == doctorId);
                    response.Data = _mapper.Map<List<GetDoctorServiceWorkingSchedualDto>>(clinicDays, opts => opts.Items["Lang"] = lang);

                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else

            {

                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;

        }


        public async Task<IResponse<OperationStatues>> CreateDoctorServicesWorkingSchedualByCS(HealthEntityDoctorWorkingSchedualByCSDto HealthEntityDoctorWorkingSchedualByCsDto, int medicalExaminationTypeId)
        {
            var response = new Response<OperationStatues>();
            //if (doctorId != null)
            //{     
            try
            {

                var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(HealthEntityDoctorWorkingSchedualByCsDto);

                if (!CheckSchedualOverLap(schedualOvelLapDto))

                {
                    var doctorExistService = await _doctorMedicalExaminationTypeRepository.GetAsync(doc => doc.MedicalExaminationTypeId == medicalExaminationTypeId);
                    if (doctorExistService != null)
                    {
                        HealthEntityDoctorWorkingDay = doctorExistService.DoctorWorkingDays.FirstOrDefault(wd => wd.DayId == HealthEntityDoctorWorkingSchedualByCsDto.DayId);
                        if (HealthEntityDoctorWorkingDay == null)
                        {
                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();

                            HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(HealthEntityDoctorWorkingSchedualByCsDto);
                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = doctorExistService.Id;
                            var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                        }
                        else
                        {

                        }



                    }
                    else
                    {
                        HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                        HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(HealthEntityDoctorWorkingSchedualByCsDto);
                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = new DoctorMedicalExaminationType();
                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = medicalExaminationTypeId;
                        var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);
                    }
                    DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                    doctorWorkingDayTime = _mapper.Map(HealthEntityDoctorWorkingSchedualByCsDto, doctorWorkingDayTime);
                    HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);
                    _unitOfWork.Commit();
                    response.Success = true;
                    response.Data = new OperationStatues { Statues = true };
                    response.MessageCode = 200;
                }
                else
                {
                    response.Data = new OperationStatues { Statues = false };
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = ErrorMessage.SchedualOverlap;
                }
            }
            catch (Exception ex)
            {


                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            //}

            //}
            //else
            //{
            //    response.Success = false;
            //    response.Message = ErrorMessage.CreateDoctorProfileFirst;
            //    response.MessageCode = 400;
            //}
            return response;

        }



        #endregion

        #region Private Methods
        public int? GetDoctorIdByUSerId(int userId)
        {
            var doctor = _doctorRepository.Get(doc => doc.UserId == userId);
            if (doctor != null)
            {
                return doctor.Id;

            }
            else
            {
                return null;
            }


        }



        private bool CheckSchedualOverLapClinic(SchedualOvelLapDto schedualOvelLapDto)
        {
            var existSchedualQ = _doctorWorkingDayTimeRepository.Where(sa =>
            //  (sa.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId == schedualOvelLapDto.DoctorId || (sa.DoctorWorkingDay.HealthEntityDoctor.DoctorId == schedualOvelLapDto.DoctorId))
            (sa.DoctorWorkingDay.HealthEntityDoctor != null && (sa.DoctorWorkingDay.HealthEntityDoctor.DoctorId == schedualOvelLapDto.DoctorId))
            && (sa.DoctorWorkingDay.DayId == schedualOvelLapDto.DayId)
           && (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && TimeSpan.Parse(schedualOvelLapDto.TimeFrom) <= sa.TimeTo)
           && (sa.Id != schedualOvelLapDto.SchedualId || schedualOvelLapDto.SchedualId == null)
           && (sa.Inactive == false) && (sa.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == schedualOvelLapDto.ClinicId)
          //   (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
          //(sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom < TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
          //(sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeTo))

          //     )
          );

            var existSchedual = existSchedualQ.ToList();
            if (existSchedual.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }



        }
        private bool CheckSchedualOverLap(SchedualOvelLapDto schedualOvelLapDto)
        {
            var existSchedualQ = _doctorWorkingDayTimeRepository.Where(sa =>
            //  (sa.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId == schedualOvelLapDto.DoctorId || (sa.DoctorWorkingDay.HealthEntityDoctor.DoctorId == schedualOvelLapDto.DoctorId))
            (sa.DoctorWorkingDay.HealthEntityDoctor != null && (sa.DoctorWorkingDay.HealthEntityDoctor.DoctorId == schedualOvelLapDto.DoctorId))
            && (sa.DoctorWorkingDay.DayId == schedualOvelLapDto.DayId)
           && (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && TimeSpan.Parse(schedualOvelLapDto.TimeFrom) <= sa.TimeTo)
           && (sa.Id != schedualOvelLapDto.SchedualId || schedualOvelLapDto.SchedualId == null)
           && (sa.Inactive == false) && (schedualOvelLapDto.Inactive == false)
           && (sa.DoctorWorkingDay.WorkingDate == schedualOvelLapDto.WorkingDate || schedualOvelLapDto.WorkingDate == null)
          //   (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
          //(sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom < TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
          //(sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeTo))

          //     )
          );
            var existSchedual = existSchedualQ.ToList();

            if (existSchedual.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }



        }
        private HealthEntity GetSchedualOverLap(SchedualOvelLapDto schedualOvelLapDto)
        {
            var existSchedualQ = _doctorWorkingDayTimeRepository.Where(sa =>
            //  (sa.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId == schedualOvelLapDto.DoctorId || (sa.DoctorWorkingDay.HealthEntityDoctor.DoctorId == schedualOvelLapDto.DoctorId))
            (sa.DoctorWorkingDay.HealthEntityDoctor != null && (sa.DoctorWorkingDay.HealthEntityDoctor.DoctorId == schedualOvelLapDto.DoctorId))
            && (sa.DoctorWorkingDay.DayId == schedualOvelLapDto.DayId)
           && (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && TimeSpan.Parse(schedualOvelLapDto.TimeFrom) <= sa.TimeTo)
           && (sa.Id != schedualOvelLapDto.SchedualId || schedualOvelLapDto.SchedualId == null)
           && (sa.Inactive == false)
            && (sa.DoctorWorkingDay.WorkingDate == schedualOvelLapDto.WorkingDate || schedualOvelLapDto.WorkingDate == null)
          //   (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
          //(sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo >= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom < TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo <= TimeSpan.Parse(schedualOvelLapDto.TimeTo)) ||
          // (sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeFrom)) ||
          //(sa.TimeFrom >= TimeSpan.Parse(schedualOvelLapDto.TimeFrom) && sa.TimeFrom <= TimeSpan.Parse(schedualOvelLapDto.TimeTo) && sa.TimeTo > TimeSpan.Parse(schedualOvelLapDto.TimeTo))

          //     )
          );
            var existSchedual = existSchedualQ.ToList();

            if (existSchedual.Count > 0)
            {
                return existSchedual[0].DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
            }
            else
            {
                return null;
            }



        }
        public async Task<IResponse<DoctorProfileStatusDto>> CreateDoctorToPolyClinic(createProfileDto createProfileDto, int userId, string imageUrl, int? clinicId = 0)
        {
            var response = new Response<DoctorProfileStatusDto>();
            var validator = new DoctorProfileValidationDto();
            var result = validator.Validate(createProfileDto);
            if (result.IsValid)
            {
                try
                {

                    var doctor = _mapper.Map<Doctor>(createProfileDto);
                    doctor.UserId = userId;
                    doctor.Image = imageUrl;
                    if (createProfileDto.DoctorSubSpecialist != null)
                    {
                        for (int i = 0; i < createProfileDto.DoctorSubSpecialist.Count; i++)
                        {
                            DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                            doctorSubSpecialist.SubSpecialistId = createProfileDto.DoctorSubSpecialist[i];
                            doctor.DoctorSubSpecialists.Add(doctorSubSpecialist);
                        }
                    }
                    doctor.FullName = createProfileDto.FirstName + "*" + createProfileDto.MiddelName + "*" + createProfileDto.LastName;
                    doctor.FullNameAr = createProfileDto.FirstNameAr + "*" + createProfileDto.MiddelNameAr + "*" + createProfileDto.LastNameAr;
                    doctor.Code = Guid.NewGuid().ToString();
                    doctor.StatusId = (int)DoctorStatus.InReview;
                    doctor.ProfileStatus = 1;
                    var outputEntity = await _doctorRepository.AddAsync(doctor);
                    if (clinicId != 0)
                    {
                        HealthEntityDoctor healthEntityDoctor = new HealthEntityDoctor();
                        healthEntityDoctor.DoctorId = doctorId ?? 0;
                        healthEntityDoctor.HealthEntityId = clinicId ?? 0;
                        doctor.HealthEntityDoctors.Add(healthEntityDoctor);
                    }
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<DoctorProfileStatusDto>(outputEntity.Entity);

                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }


        public async Task<IResponse<List<GetDoctorDto>>> GetDoctorByClinicId(int clinicId, string lang, int? specID, bool IsApproved)
        {
            var response = new Response<List<GetDoctorDto>>();
            try
            {
                var doctors = await _doctorRepository.Where(s => s.HealthEntityDoctors.Any(sp => sp.HealthEntityId == clinicId)).ToListAsync();
                if (IsApproved)
                    doctors = doctors.Where(a => a.StatusId == 1).ToList();
                if (specID.HasValue)
                {
                    var SpecDoctors = doctors.Where(a => a.SpecialistId == specID.Value).ToList();
                    doctors = doctors.Where(a => a.SpecialistId != specID.Value).ToList();
                    for (int i = 0; i < SpecDoctors.Count(); i++)
                    {
                        doctors.Insert(i, SpecDoctors[i]);
                    }


                }
                var data = _mapper.Map<List<GetDoctorDto>>(doctors);
                foreach (var item in data)
                {
                    item.ClinicID = clinicId;
                    var c = _healthEntityRepository.GetById(clinicId);
                    var clinicDto = _mapper.Map<GetDoctorClinicDto>(c, opts => opts.Items["Lang"] = lang);
                    item.AreaName = clinicDto.AreaName;
                    item.CityName = clinicDto.CityName;

                    List<MedicalExamationTypeDto> medicalExamationTypeDtos = new List<MedicalExamationTypeDto>();
                    var meds = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == item.Id).GroupBy(a => new { id = a.MedicalExaminationTypeId, name = lang == "en" ? a.MedicalExaminationType.Name : a.MedicalExaminationType.NameAr, image = a.MedicalExaminationType.Image }).Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = a.Key.name, Image = a.Key.image }).ToList();

                    item.MedicalExamationTypes = meds;
                    var doc = _doctorRepository.GetById(item.Id);
                    if (lang == "en")
                        item.SubSpecialistName = doc.DoctorSubSpecialists.Select(t => t.SubSpecialist.Name).ToList();
                    else
                        item.SubSpecialistName = doc.DoctorSubSpecialists.Select(t => t.SubSpecialist.NameAr).ToList();

                    try
                    {
                        item.Rate = doc.DoctorRates.Average(a => a.Rate);
                    }
                    catch (Exception ex)
                    {

                        item.Rate = 5;
                    }

                    try
                    {
                        item.RateCount = doc.DoctorRates.Count();
                    }
                    catch (Exception ex)
                    {

                        item.RateCount = 0;
                    }
                    try
                    {
                        item.Fees = 0;
                        var HD = doc.HealthEntityDoctors.Where(a => a.HealthEntityId == clinicId).FirstOrDefault();
                        if (HD != null)
                        {
                            var dwd = HD.DoctorWorkingDays.Where(a => a.DoctorWorkingDayTimes.Count() > 0).FirstOrDefault();
                            if (dwd != null)
                            {
                                var drdt = dwd.DoctorWorkingDayTimes.Where(a => a.Fees > 0).FirstOrDefault();
                                if (drdt != null)
                                {
                                    item.Fees = drdt.Fees;
                                }
                            }
                        }






                    }
                    catch (Exception ex)
                    {

                        item.Fees = 0;
                    }

                }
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

        public async Task<IResponse<OperationStatues>> DeleteClinic(int clinicId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _healthEntityDoctorRepository.GetByIdAsync(clinicId);
                if (outputEntity.DoctorWorkingDays.Count > 0)
                {
                    outputEntity.Inactive = true;
                }
                else
                {
                    response.Message = ErrorMessage.DataNotFound;

                }
                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "";
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetScheduale>> GetSchedualeById(int SchedualeId)
        {
            var response = new Response<GetScheduale>();
            try
            {
                var Scheduale = _doctorWorkingDayTimeRepository.GetAll().Where(s => s.Id == SchedualeId).FirstOrDefault();
                response.Data = _mapper.Map<GetScheduale>(Scheduale);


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




        #endregion

        #region Log
        public void CreateDoctorLog(UpdateDoctorProfileDto NewEntity, Doctor OldEntity, int PK, int UserID, string imageURL, string Email, int IsApproved)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now;
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.Doctor;
            createChange.TablePK = PK;
            createChange.ForignKeyMain = PK;
            createChange.userID = UserID;
            createChange.ChangeStatus = IsApproved;
            var changesLog = new List<ChangeLog_Details>();
            if (NewEntity.Birthday != OldEntity.Birthday)
            {

                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Birthday";
                log_DetailsDto.NewValue = NewEntity.Birthday.ToString("dd/MM/yyyy");
                log_DetailsDto.OldValue = OldEntity.Birthday.HasValue ? OldEntity.Birthday.Value.ToString("dd/MM/yyyy") : "";
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.NationalId != OldEntity.NationalId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "NationalID";
                log_DetailsDto.NewValue = NewEntity.NationalId;
                log_DetailsDto.OldValue = OldEntity.NationalId;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.LicenseNumber != OldEntity.LicenseNumber && !(string.IsNullOrWhiteSpace(OldEntity.LicenseNumber) && string.IsNullOrWhiteSpace(NewEntity.LicenseNumber)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "LicenseNumber";
                log_DetailsDto.NewValue = NewEntity.LicenseNumber;
                log_DetailsDto.OldValue = OldEntity.LicenseNumber;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }

            if (NewEntity.SyndicateId != OldEntity.SyndicateId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "SyndicateID";
                log_DetailsDto.NewValue = NewEntity.SyndicateId;
                log_DetailsDto.OldValue = OldEntity.SyndicateId;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.FacebookAccount != OldEntity.FacebookAccount && !(string.IsNullOrWhiteSpace(OldEntity.FacebookAccount) && string.IsNullOrWhiteSpace(NewEntity.FacebookAccount)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "FacebookAccount";
                log_DetailsDto.NewValue = NewEntity.FacebookAccount;
                log_DetailsDto.OldValue = OldEntity.FacebookAccount;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.SeniorityLevelId != OldEntity.SeniorityLevelId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "SeniorityLevelId";
                log_DetailsDto.NewValue = NewEntity.SeniorityLevelId.ToString();
                log_DetailsDto.OldValue = OldEntity.SeniorityLevelId.ToString();
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.SpecialistId != OldEntity.SpecialistId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "SpecialistId";
                log_DetailsDto.NewValue = NewEntity.SpecialistId.ToString();
                log_DetailsDto.OldValue = OldEntity.SpecialistId.ToString();
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.Website != OldEntity.Website && !(string.IsNullOrWhiteSpace(OldEntity.Website) && string.IsNullOrWhiteSpace(NewEntity.Website)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Website";
                log_DetailsDto.NewValue = NewEntity.Website;
                log_DetailsDto.OldValue = OldEntity.Website;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.DoctorInfo != OldEntity.DoctorInfo && !(string.IsNullOrWhiteSpace(OldEntity.DoctorInfo) && string.IsNullOrWhiteSpace(NewEntity.DoctorInfo)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "DoctorInfo";
                log_DetailsDto.NewValue = NewEntity.DoctorInfo;
                log_DetailsDto.OldValue = OldEntity.DoctorInfo;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }

            if (NewEntity.DoctorInfoAr != OldEntity.DoctorInfoAr && !(string.IsNullOrWhiteSpace(OldEntity.DoctorInfoAr) && string.IsNullOrWhiteSpace(NewEntity.DoctorInfoAr)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "DoctorInfoAr";
                log_DetailsDto.NewValue = NewEntity.DoctorInfoAr;
                log_DetailsDto.OldValue = OldEntity.DoctorInfoAr;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (imageURL != OldEntity.Image && !(string.IsNullOrWhiteSpace(OldEntity.Image) && string.IsNullOrWhiteSpace(imageURL)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Image";
                log_DetailsDto.NewValue = imageURL;
                log_DetailsDto.OldValue = OldEntity.Image;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (Email != NewEntity.Email)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Email";
                log_DetailsDto.NewValue = NewEntity.Email;
                log_DetailsDto.OldValue = Email;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            var names = OldEntity.FullName.Split('*');
            var namesAr = OldEntity.FullNameAr.Split('*');
            string newName = NewEntity.FirstName + "*" + NewEntity.MiddelName + "*" + NewEntity.LastName;
            string newNameAr = NewEntity.FirstNameAr + "*" + NewEntity.MiddelNameAr + "*" + NewEntity.LastNameAr;
            if (names[0] != null)
            {
                if (names[0] != NewEntity.FirstName)
                {
                    changesLog.Add(NameChanged(newName, OldEntity.FullName, 0));
                }
                else if (names[1] != NewEntity.MiddelName)
                {
                    changesLog.Add(NameChanged(newName, OldEntity.FullName, 0));

                }
                else if (names[2] != NewEntity.LastName)
                {
                    changesLog.Add(NameChanged(newName, OldEntity.FullName, 0));

                }
            }
            if (namesAr[0] != null)
            {
                if (namesAr[0] != NewEntity.FirstNameAr)
                {
                    NameChangedAR(newNameAr, OldEntity.FullNameAr, 0);
                    changesLog.Add(NameChangedAR(newNameAr, OldEntity.FullNameAr, 0));

                }
                else if (namesAr[1] != NewEntity.MiddelNameAr)
                {
                    changesLog.Add(NameChangedAR(newNameAr, OldEntity.FullNameAr, 0));

                }
                else if (namesAr[2] != NewEntity.LastNameAr)
                {
                    changesLog.Add(NameChangedAR(newNameAr, OldEntity.FullNameAr, 0));

                }
            }
            ChangeLog createSubChange = new ChangeLog();
            createSubChange.ChangeDate = DateTime.Now;
            createSubChange.ChangeTypeID = (int)ChangeType.Insert;
            createSubChange.TableEnumID = (int)EnumChange.DoctorSubSpecialist;
            createSubChange.TablePK = PK;
            createSubChange.userID = UserID;
            var changesSubLog = new List<ChangeLog_Details>();

            //List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
            if (NewEntity.DoctorSubSpecialist != null)
            {

                for (int i = 0; i < NewEntity.DoctorSubSpecialist.Count; i++)
                {
                    var exist = OldEntity.DoctorSubSpecialists.Where(a => a.SubSpecialistId == NewEntity.DoctorSubSpecialist[i]).ToList();
                    if (exist == null || exist.Count == 0)

                    {
                        ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                        log_DetailsDto.FieldName = "SubSpecialistId";
                        log_DetailsDto.NewValue = NewEntity.DoctorSubSpecialist[i].ToString();
                        log_DetailsDto.OldValue = "";
                        log_DetailsDto.status = IsApproved;
                        log_DetailsDto.ForignKeyMain = OldEntity.Id;
                        changesSubLog.Add(log_DetailsDto);
                    }

                }

            }
            //}
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);

                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _ChangeLog_DetailsRepository.AddAsync(item);
                }
            }
            if (changesSubLog.Count() > 0)
            {
                _changeLogRepository.AddAsync(createSubChange);
                foreach (var item in changesSubLog)
                {
                    item.ChangeID = createSubChange.id;
                    _ChangeLog_DetailsRepository.AddAsync(item);
                }
            }
            _unitOfWork.Commit();
        }
        private ChangeLog_Details NameChanged(string NewName, string OldName, int status)
        {
            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "FullName";
            log_DetailsDto.NewValue = NewName;
            log_DetailsDto.OldValue = OldName;
            log_DetailsDto.status = status;
            return log_DetailsDto;
        }
        private ChangeLog_Details NameChangedAR(string NewName, string OldName, int status)
        {
            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "FullNameAr";
            log_DetailsDto.NewValue = NewName;
            log_DetailsDto.OldValue = OldName;
            log_DetailsDto.status = status;
            return log_DetailsDto;
        }
        // Added change log
        public async Task<IResponse<GetDoctorClinicIdDto>> CreateExtraInfoInDoctorHealthEntity(CreateExtraInfoInHealthEntityDto createExtraInfoInHealthEntityDto, int userId)
        {
            var response = new Response<GetDoctorClinicIdDto>();
            var user = _userRepository.GetById(userId);
            var validator = new ExtraInfoInDoctorHealthEntityDtoValidation();
            var result = validator.Validate(createExtraInfoInHealthEntityDto);
            if (result.IsValid)
            {

                try
                {
                    var healthEntity = await _healthEntityRepository.GetByIdAsync(createExtraInfoInHealthEntityDto.ClinicId);
                    if (user.UserTypeId == 4)
                    {
                        healthEntity = _mapper.Map(createExtraInfoInHealthEntityDto, healthEntity);
                        response.Data = _mapper.Map<GetDoctorClinicIdDto>(healthEntity);
                        //response.Data.ClinicId = createExtraInfoInHealthEntityDto.ClinicId;
                        response.Success = true;
                        response.MessageCode = 200;
                        _unitOfWork.Commit();
                    }
                    else
                    {
                        var entDoc = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == createExtraInfoInHealthEntityDto.ClinicId);

                        var DocID = entDoc.ToList()[0].DoctorId;
                        var doctor = await _doctorRepository.GetAsync(doc => doc.Id == DocID);
                        if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1 || !(healthEntity.IsApproved ?? false))
                        {
                            //var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);


                            healthEntity = _mapper.Map(createExtraInfoInHealthEntityDto, healthEntity);
                            response.Data = _mapper.Map<GetDoctorClinicIdDto>(healthEntity);
                            //response.Data.ClinicId = createExtraInfoInHealthEntityDto.ClinicId;
                            response.Success = true;
                            response.MessageCode = 200;
                            _unitOfWork.Commit();


                        }
                        else
                        {

                            var updateHealthEntityDoctorDto = new UpdateHealthEntityDoctorDto()
                            {
                                BlockNo = createExtraInfoInHealthEntityDto.BlockNo,
                                Street = createExtraInfoInHealthEntityDto.Street,
                                Latitude = createExtraInfoInHealthEntityDto.Latitude,
                                Longitude = createExtraInfoInHealthEntityDto.Longitude,
                                CountryId = createExtraInfoInHealthEntityDto.CountryId,
                                CityId = createExtraInfoInHealthEntityDto.CityId,
                                AreaId = createExtraInfoInHealthEntityDto.AreaId,
                                SubAreaID = createExtraInfoInHealthEntityDto.SubAreaID,
                                Address = createExtraInfoInHealthEntityDto.Address,
                                ApartmentNo = createExtraInfoInHealthEntityDto.ApartmentNo,
                                ClinicId = createExtraInfoInHealthEntityDto.ClinicId,
                                FloorNo = createExtraInfoInHealthEntityDto.FloorNo
                            };

                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                            //  var EntityOld = await _healthEntityRepository.GetAsync(d => d.Id == createExtraInfoInHealthEntityDto.ClinicId);
                            bll.CreateLog(createExtraInfoInHealthEntityDto, healthEntity, EnumChange.Clinic, doctor.Id, userId, "");

                            response.Data = null;
                            response.Success = true;
                            response.MessageCode = 201;
                        }
                    }

                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }





            return response;
        }
        // Added change log
        public async Task<IResponse<GetDoctorDocumentDto>> UpdateDoctorDocument(updateDoctorDocumentDto updateDoctorDocumentDto, int userId, string documentUrl)
        {
            var response = new Response<GetDoctorDocumentDto>();
            var user = _userRepository.GetById(userId);

            try
            {
                var doctorDocumentEntity = await _doctorDocumentRepository.GetByIdAsync(updateDoctorDocumentDto.Id);
                var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorDocumentEntity.DoctorId);
                if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1)
                {
                    //var doctorDocumentEntity = await _doctorDocumentRepository.GetByIdAsync(updateDoctorDocumentDto.Id);
                    if (doctorDocumentEntity != null)
                    {
                        //  var doctor = await _doctorRepository.GetAsync(doc => doc.Id == doctorDocumentEntity.DoctorId);

                        doctorDocumentEntity = _mapper.Map(updateDoctorDocumentDto, doctorDocumentEntity);

                        if (!string.IsNullOrEmpty(documentUrl))
                        {
                            var _docUrl = documentUrl;
                            var idx = _docUrl.IndexOf("/Images", StringComparison.OrdinalIgnoreCase);
                            if (idx >= 0 && _docUrl.IndexOf("/wwwroot/Images", StringComparison.OrdinalIgnoreCase) < 0)
                            {
                                _docUrl = _docUrl.Substring(0, idx) + "/wwwroot" + _docUrl.Substring(idx);
                            }
                            doctorDocumentEntity.DocumentUrl = _docUrl;
                        }
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetDoctorDocumentDto>(doctorDocumentEntity);
                        response.Success = true;
                        response.MessageCode = 200;


                    }
                    else
                    {
                        string errorMessages = ErrorMessage.DataNotFound;
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = errorMessages;
                    }
                }
                else
                {
                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                    bll.CreateLog(updateDoctorDocumentDto, doctorDocumentEntity, EnumChange.DoctorDocuments, doctorDocumentEntity.Id, userId, documentUrl, "", 0);
                    // var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                    response.Success = true;
                    response.Data = new GetDoctorDocumentDto();
                    response.MessageCode = 201;
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<GetDoctorClinicIdDto>> UpdateDoctorHealthEntity2(UpdateDoctorClinicDto updateHealthEntityDoctorDto, string clinicLogo, int UserID)
        {
            var response = new Response<GetDoctorClinicIdDto>();
            var validator = new UpdateDoctorHealthEntity2DtoValidation();
            var result = validator.Validate(updateHealthEntityDoctorDto);
            var user = _userRepository.GetById(UserID);
            if (result.IsValid)
            {
                try
                {
                    if (user.UserTypeId == 4)
                    {

                        var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                        if (healthEntity.IsApproved.HasValue && healthEntity.IsApproved.Value)
                        {
                            UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto1 = new UpdateHealthEntityDoctorDto()
                            {
                                Name = updateHealthEntityDoctorDto.Name,
                                NameAr = updateHealthEntityDoctorDto.NameAr,
                                Inactive = updateHealthEntityDoctorDto.Inactive,
                                MedicalExaminationTypeId = updateHealthEntityDoctorDto.MedicalExaminationTypeId,
                                ClinicId = updateHealthEntityDoctorDto.ClinicId,
                                Email = updateHealthEntityDoctorDto.Email,
                                FixedFee = updateHealthEntityDoctorDto.FixedFee,
                                HealthEntityPhoneDtos = updateHealthEntityDoctorDto.HealthEntityPhoneDtos,
                                HealthEntityServiceDtos = updateHealthEntityDoctorDto.HealthEntityServiceDtos,
                                HealthEntityFeaturesDtos = updateHealthEntityDoctorDto.HealthEntityFeaturesDtos,
                                insurance_CompaniesIDDtos = updateHealthEntityDoctorDto.insurance_CompaniesDtos
                            };
                            //  var h = _mapper.Map(updateHealthEntityDoctorDto, updateHealthEntityDoctorDto1);
                            // var newClinic = (UpdateHealthEntityDoctorDto)NewEntity;
                            // var OldClinic = (HealthEntity)OldEntity;
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                            var healthEntityOld = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                            bll.CreateLog(updateHealthEntityDoctorDto1, healthEntityOld, EnumChange.Clinic, 0, UserID, clinicLogo);
                            response.Success = true;
                            response.MessageCode = 201;
                            response.Data = _mapper.Map<GetDoctorClinicIdDto>(healthEntity);
                        }
                        else
                        {
                            healthEntity = _mapper.Map(updateHealthEntityDoctorDto, healthEntity);
                            if (!string.IsNullOrEmpty(clinicLogo))
                            {
                                healthEntity.Logo = clinicLogo;
                            }



                            List<HealthEntityPhone> healthEntityPhones = new List<HealthEntityPhone>();
                            if (updateHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityPhoneDtos.Count; i++)
                                {

                                    HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                                    healthEntityPhone.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                                    healthEntityPhone.Phone = updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i];
                                    healthEntityPhones.Add(healthEntityPhone);
                                }

                                _healthEntityPhoneRepository.UpdateCrossTable(healthEntityPhones, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityPhones");
                            }
                            List<HealthEntityService> healthEntityServices = new List<HealthEntityService>();
                            if (updateHealthEntityDoctorDto.HealthEntityServiceDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityServiceDtos.Count; i++)
                                {

                                    HealthEntityService healthEntityService = new HealthEntityService();
                                    healthEntityService.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                                    healthEntityService.ClinicServiceId = updateHealthEntityDoctorDto.HealthEntityServiceDtos[i];
                                    healthEntityServices.Add(healthEntityService);
                                }

                            }
                            _healthEntityServiceRepository.UpdateCrossTable(healthEntityServices, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityServices");
                            _healthEntityFeaturesRepository.Delete(a => a.HealthEntityID == updateHealthEntityDoctorDto.ClinicId);
                            _healthEntity_InsuranceCompaniesRepository.Delete(a => a.HealthEntityID == updateHealthEntityDoctorDto.ClinicId);
                            if (updateHealthEntityDoctorDto.insurance_CompaniesDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.insurance_CompaniesDtos.Count; i++)
                                {

                                    HealthEntity_InsuranceCompanies c = new HealthEntity_InsuranceCompanies();
                                    c.HealthEntityID = updateHealthEntityDoctorDto.ClinicId;
                                    c.InsCompanyID = updateHealthEntityDoctorDto.insurance_CompaniesDtos[i];
                                    _healthEntity_InsuranceCompaniesRepository.Add(c);
                                }

                            }
                            if (updateHealthEntityDoctorDto.HealthEntityFeaturesDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityFeaturesDtos.Count; i++)
                                {

                                    HealthEntityFeatures c = new HealthEntityFeatures();
                                    c.HealthEntityID = updateHealthEntityDoctorDto.ClinicId;
                                    c.featureID = updateHealthEntityDoctorDto.HealthEntityFeaturesDtos[i];
                                    _healthEntityFeaturesRepository.Add(c);
                                }

                            }
                            _unitOfWork.Commit();
                            response.Data = _mapper.Map<GetDoctorClinicIdDto>(healthEntity);
                            response.Success = true;
                            response.MessageCode = 200;
                        }
                    }
                    else
                    {
                        var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                        var entDoc = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == updateHealthEntityDoctorDto.ClinicId);
                        var DocID = entDoc.ToList()[0].DoctorId;
                        var doctor = await _doctorRepository.GetAsync(doc => doc.Id == DocID);

                        if (doctor.StatusId == (int)DoctorStatus.InReview || user.UserTypeId == 1)
                        {
                            //var healthEntity = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                            healthEntity = _mapper.Map(updateHealthEntityDoctorDto, healthEntity);
                            if (!string.IsNullOrEmpty(clinicLogo))
                            {
                                healthEntity.Logo = clinicLogo;
                            }



                            List<HealthEntityPhone> healthEntityPhones = new List<HealthEntityPhone>();
                            if (updateHealthEntityDoctorDto.HealthEntityPhoneDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityPhoneDtos.Count; i++)
                                {

                                    HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                                    healthEntityPhone.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                                    healthEntityPhone.Phone = updateHealthEntityDoctorDto.HealthEntityPhoneDtos[i];
                                    healthEntityPhones.Add(healthEntityPhone);
                                }

                                _healthEntityPhoneRepository.UpdateCrossTable(healthEntityPhones, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityPhones");
                            }
                            List<HealthEntityService> healthEntityServices = new List<HealthEntityService>();
                            if (updateHealthEntityDoctorDto.HealthEntityServiceDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityServiceDtos.Count; i++)
                                {

                                    HealthEntityService healthEntityService = new HealthEntityService();
                                    healthEntityService.HealthEntityId = updateHealthEntityDoctorDto.ClinicId;
                                    healthEntityService.ClinicServiceId = updateHealthEntityDoctorDto.HealthEntityServiceDtos[i];
                                    healthEntityServices.Add(healthEntityService);
                                }

                            }
                            _healthEntityServiceRepository.UpdateCrossTable(healthEntityServices, p => p.HealthEntityId == updateHealthEntityDoctorDto.ClinicId, "HealthEntityServices");
                            _healthEntityFeaturesRepository.Delete(a => a.HealthEntityID == updateHealthEntityDoctorDto.ClinicId);
                            _healthEntity_InsuranceCompaniesRepository.Delete(a => a.HealthEntityID == updateHealthEntityDoctorDto.ClinicId);
                            if (updateHealthEntityDoctorDto.insurance_CompaniesDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.insurance_CompaniesDtos.Count; i++)
                                {

                                    HealthEntity_InsuranceCompanies c = new HealthEntity_InsuranceCompanies();
                                    c.HealthEntityID = updateHealthEntityDoctorDto.ClinicId;
                                    c.InsCompanyID = updateHealthEntityDoctorDto.insurance_CompaniesDtos[i];
                                    _healthEntity_InsuranceCompaniesRepository.Add(c);
                                }

                            }
                            if (updateHealthEntityDoctorDto.HealthEntityFeaturesDtos != null)
                            {

                                for (int i = 0; i < updateHealthEntityDoctorDto.HealthEntityFeaturesDtos.Count; i++)
                                {

                                    HealthEntityFeatures c = new HealthEntityFeatures();
                                    c.HealthEntityID = updateHealthEntityDoctorDto.ClinicId;
                                    c.featureID = updateHealthEntityDoctorDto.HealthEntityFeaturesDtos[i];
                                    _healthEntityFeaturesRepository.Add(c);
                                }

                            }
                            _unitOfWork.Commit();
                            response.Data = _mapper.Map<GetDoctorClinicIdDto>(healthEntity);
                            response.Success = true;
                            response.MessageCode = 200;
                        }
                        else
                        {
                            UpdateHealthEntityDoctorDto updateHealthEntityDoctorDto1 = new UpdateHealthEntityDoctorDto()
                            {
                                Name = updateHealthEntityDoctorDto.Name,
                                NameAr = updateHealthEntityDoctorDto.NameAr,
                                Inactive = updateHealthEntityDoctorDto.Inactive,
                                MedicalExaminationTypeId = updateHealthEntityDoctorDto.MedicalExaminationTypeId,
                                ClinicId = updateHealthEntityDoctorDto.ClinicId,
                                Email = updateHealthEntityDoctorDto.Email,
                                FixedFee = updateHealthEntityDoctorDto.FixedFee,
                                HealthEntityPhoneDtos = updateHealthEntityDoctorDto.HealthEntityPhoneDtos,
                                HealthEntityServiceDtos = updateHealthEntityDoctorDto.HealthEntityServiceDtos,
                                HealthEntityFeaturesDtos = updateHealthEntityDoctorDto.HealthEntityFeaturesDtos,
                                insurance_CompaniesIDDtos = updateHealthEntityDoctorDto.insurance_CompaniesDtos
                            };
                            //  var h = _mapper.Map(updateHealthEntityDoctorDto, updateHealthEntityDoctorDto1);
                            // var newClinic = (UpdateHealthEntityDoctorDto)NewEntity;
                            // var OldClinic = (HealthEntity)OldEntity;
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                            var healthEntityOld = await _healthEntityRepository.GetByIdAsync(updateHealthEntityDoctorDto.ClinicId);
                            bll.CreateLog(updateHealthEntityDoctorDto1, healthEntityOld, EnumChange.Clinic, DocID, UserID, clinicLogo);
                            response.Success = true;
                            response.MessageCode = 201;
                            response.Data = _mapper.Map<GetDoctorClinicIdDto>(healthEntity);
                        }

                    }
                    _unitOfWork.Commit();
                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }




            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }
            return response;
        }
        // Added change log
        public async Task<IResponse<DoctorProfileStatusDto>> UpdateDoctorProfile(UpdateDoctorProfileDto updateDoctorProfileDto, int userId, string imageUrl)
        {

            var response = new Response<DoctorProfileStatusDto>();
            try
            {
                var userEntity = await _userRepository.GetByIdAsync(userId);


                var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                var doctorOldEntity = _doctorRepository.Where(doc => doc.UserId == userId).AsNoTracking().FirstOrDefault();



                ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                 _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                 _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                 _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                                _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                                 _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                if (doctorEntity.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                {
                    var en = _mapper.Map(updateDoctorProfileDto, doctorEntity);
                    doctorEntity.FullNameAr = updateDoctorProfileDto.FirstNameAr + "*" + updateDoctorProfileDto.MiddelNameAr + "*" + updateDoctorProfileDto.LastNameAr;
                    doctorEntity.FullName = updateDoctorProfileDto.FirstName + "*" + updateDoctorProfileDto.MiddelName + "*" + updateDoctorProfileDto.LastName;

                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        doctorEntity.Image
                         = imageUrl;
                        doctorEntity.UpdatedDate = DateTime.Now;
                    }

                    response.Success = true;
                    response.Data = new DoctorProfileStatusDto();
                    response.MessageCode = 200;
                    //bll.CreateLog(updateDoctorProfileDto, doctorOldEntity, EnumChange.Doctor, doctorEntity.Id, userId, imageUrl, userEntity.Email, 1);

                }
                else
                {
                    //ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                    //        _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                    //        _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                    //        _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository,
                    //       _healthEntityPhoneRepository, _healthEntityServiceRepository,_healthEntityGalleryRepository,
                    //        _mapper, _unitOfWork);

                    //bll.CreateLog(updateDoctorProfileDto, doctorEntity, EnumChange.Doctor, doctorEntity.Id, userId, imageUrl, userEntity.Email, 0);
                    //// var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                    response.Success = true;
                    response.Data = new DoctorProfileStatusDto();
                    response.MessageCode = 201;
                    bll.CreateLog(updateDoctorProfileDto, doctorOldEntity, EnumChange.Doctor, doctorEntity.Id, userId, imageUrl, userEntity.Email, 0);

                }


                // bll.CreateLog(updateDoctorProfileDto, doctorOldEntity, EnumChange.Doctor, doctorEntity.Id, userId, imageUrl, userEntity.Email, 1);

                //var changes=  GetPropertyValues(doctorEntity, doctorEntit1y);
                //  if(changes.Count>0)
                //  {

                //  }
                _unitOfWork.Commit();
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message + " " + ex.InnerException.Message;
            }





            return response;
        }

        //public List<GetDoctorPopularDto> DoctorPopular(string lang)
        //{
        //    // return result;
        //    //var d = _doctorRepository.Where(doc => doc.HealthEntityDoctors.Any(a => a.DoctorWorkingDays.Any(m => m.DayId == dayNo))).ToList();

        //    //var pDoctor=(from d in )
        //    //var popularDoctor = await _doctorRepository.AllInclude(a=>a.DoctorRates).Where(doc => doc.StatusId==1 &&doc.DoctorRates!=null&&doc.DoctorRates.Count()>0)
        //    //    .OrderByDescending(a => a.DoctorRates.Select(a=>a.Rate)).Skip(0).Take(10).ToListAsync();
        //    //response.Data = _mapper.Map<List<GetDoctorPopularDto>>(popularDoctor, opts => opts.Items["Lang"] = lang);

        //    var doctorPopularDtos = (from d in _doctorRepository.Where(a => a.StatusId == 1).Include(a => a.Specialist).Include(a => a.DoctorRates)
        //                             where (d.DoctorRates != null && d.DoctorRates.Count() > 0)
        //                             select d)
        //      .Select(d => new GetDoctorPopularDto
        //      {
        //          DoctorId = d.Id,
        //          DoctorImage = d.Image,
        //          DoctorName = lang == "en" ? d.FullName.Replace('*', ' ') : d.FullNameAr.Replace('*', ' '),
        //          DoctorSpeciality = lang == "en" ? d.Specialist == null ? "" : d.Specialist.Name.Replace('*', ' ') : d.Specialist == null ? "" : d.Specialist.NameAr.Replace('*', ' '),
        //          DoctorNameAr = d.FullNameAr.Replace('*', ' '),
        //          DoctorNameEn = d.FullName.Replace('*', ' '),
        //          DoctorSpec = d.Specialist == null ? "" : d.Specialist.Name,
        //          DoctorSpecAr = d.Specialist == null ? "" : d.Specialist.NameAr,
        //          Rate = d.DoctorRates.Average(a => a.Rate)
        //      }).OrderByDescending(a => a.Rate).Skip(0).Take(10).ToList();
        //    //response.Data = doctorPopularDtos;
        //    // response.Data = _mapper.Map<List<GetDoctorPopularDto>>(doctorPopularDtos, opts => opts.Items["Lang"] = lang);
        //    //}
        //    //catch (Exception ex)
        //    //{
        //    //    _unitOfWork.Dispose();
        //    //    response.Success = false;
        //    //    response.MessageCode = 500;
        //    //    response.Message = ErrorMessage.InternalServerError;
        //    //}
        //    //return response;




        //    //  response.Data.TotalCount = list.Count();
        //    return doctorPopularDtos.ToList();




        //}
        public async Task<IResponse<List<GetDoctorPopularDto>>> DoctorPopularAsync(DoctorPopularFilterDto filter, string lang)
        {
            if (filter.SpecialityId == 0) filter.SpecialityId = null;
            if (filter.CityId == 0) filter.CityId = null;
            if (filter.AreaId == 0) filter.AreaId = null;

            var response = new Response<List<GetDoctorPopularDto>>();
            try
            {
                var query = _doctorRepository.GetAllAsNoTracking()
     .Where(doc => doc.StatusId == 1 &&
                  (!filter.SpecialityId.HasValue || doc.SpecialistId == filter.SpecialityId))
     .SelectMany(doc => _healthEntityDoctorRepository.GetAllAsNoTracking()
         .Where(h => h.DoctorId == doc.Id &&
                    h.HealthEntity.IsApproved == true &&
                    (!filter.CityId.HasValue || h.HealthEntity.CityId == filter.CityId) &&
                    (!filter.AreaId.HasValue || h.HealthEntity.AreaId == filter.AreaId))
         .OrderBy(h => h.Id) // ممكن تغير ده حسب ترتيب العيادات
         .Take(1),
         (doc, h) => new
         {
             DoctorId = doc.Id,

             DoctorName = (lang == "en"
                 ? (doc.FullName ?? "").Replace("*", " ")
                 : (doc.FullNameAr ?? "").Replace("*", " ")),
             doc.GenderId,
             doc.Image,
             doc.SpecialistId,
             NickName = lang == "en" ? (doc.NickName ?? string.Empty) : (doc.NickNameAr ?? string.Empty),
             SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
             SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
             ClinicId = h.HealthEntity.Id,
             h.HealthEntity.FixedFee,
             AverageRate = doc.DoctorRates.Average(r => (double?)r.Rate) ?? 0,
             ClinicName = lang == "en" ? h.HealthEntity.Name : (h.HealthEntity.NameAr ?? ""),
             ClinicPhone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? "",
             ClinicAddress = h.HealthEntity.Address ?? "",
             AreaName = h.HealthEntity.Area != null ? (lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr) : "",
             CityName = h.HealthEntity.City != null ? (lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr) : "",
             SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : "",
             Latitude = h.HealthEntity.Latitude != null ? h.HealthEntity.Latitude.ToString() : "",
             Longitude = h.HealthEntity.Longitude != null ? h.HealthEntity.Longitude.ToString() : ""
         });


                var doctors = await query
                    .OrderByDescending(d => d.AverageRate)
                    .Take(10)
                    .ToListAsync();



                var doctorIds = doctors.Select(d => d.DoctorId).ToList();
                var clinicIds = doctors.Select(d => d.ClinicId).Distinct().ToList();

                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Where(m => doctorIds.Contains(m.DoctorId))
                    .Select(m => new
                    {
                        m.DoctorId,
                        Type = new MedicalExamationTypeDto
                        {
                            Id = m.MedicalExaminationTypeId,
                            Name = lang == "en" ? m.MedicalExaminationType.Name : m.MedicalExaminationType.NameAr ?? m.MedicalExaminationType.Name,
                            Image = m.MedicalExaminationType.Image ?? ""
                        }
                    })
                    .ToListAsync();

                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Where(ds => doctorIds.Contains(ds.DoctorId))
                    .Join(_SpecialistRepository.GetAllAsNoTracking(),
                        ds => ds.SubSpecialistId,
                        s => s.Id,
                        (ds, s) => new
                        {
                            ds.DoctorId,
                            Sub = new Sub_SpecialistList
                            {
                                Id = s.Id,
                                Name = lang == "en" ? s.Name : (s.NameAr ?? s.Name)
                            }
                        })
                    .ToListAsync();

                var workingDayFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                    .Where(wdt => doctorIds.Contains(wdt.DoctorWorkingDay.HealthEntityDoctor.DoctorId)
                               && clinicIds.Contains(wdt.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId))
                    .GroupBy(wdt => new
                    {
                        wdt.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
                        wdt.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
                    })
                    .Select(g => new
                    {
                        g.Key.DoctorId,
                        g.Key.HealthEntityId,
                        MinFee = g.Min(wdt => wdt.Fees),
                        MaxFee = g.Max(wdt => wdt.Fees)
                    })
                    .ToListAsync();

                var result = doctors.Select(d =>
                {
                    var fees = workingDayFees.FirstOrDefault(f => f.DoctorId == d.DoctorId && f.HealthEntityId == d.ClinicId);

                    return new GetDoctorPopularDto
                    {
                        DoctorId = d.DoctorId,
                        GenderID = d.GenderId,
                        DoctorName = d.DoctorName,
                        NickName = d.NickName,
                        SpecialityId = d.SpecialistId ?? 0,
                        DoctorSpeciality = d.SpecialistName ?? "",
                        SeniortyLevelName = d.SeniortyLevelName ?? "",
                        ClinicId = d.ClinicId,
                        DoctorImage = d.Image ?? "",
                        FeesFrom = fees?.MinFee ?? 0,
                        FeesTo = fees?.MaxFee ?? 0,
                        Rate = (decimal)d.AverageRate,
                        IsFullyBooked = false,
                        MedicalExamationTypes = allMedTypes.Where(m => m.DoctorId == d.DoctorId).Select(m => m.Type).ToList(),
                        Sub_SpecialistList = allSubSpecs.Where(s => s.DoctorId == d.DoctorId).Select(s => s.Sub).ToList(),
                        clinicDto = new GetDoctorClinicDto
                        {
                            ClinicId = d.ClinicId,
                            Name = d.ClinicName,
                            AreaName = d.AreaName,
                            Phone = d.ClinicPhone,
                            Address = d.ClinicAddress,
                            FixedFee = d.FixedFee,
                            CityName = d.CityName,
                            SubAreaName = d.SubAreaName,
                            ClinicLatitude = d.Latitude,
                            ClinicLongitude = d.Longitude
                        }
                    };
                }).ToList();
                foreach (var item in result)
                {
                    if (!string.IsNullOrWhiteSpace(item.DoctorImage))
                    {
                        if (!item.DoctorImage.StartsWith("/wwwroot", StringComparison.OrdinalIgnoreCase)
                            && item.DoctorImage.StartsWith("/Images", StringComparison.OrdinalIgnoreCase))
                        {
                            item.DoctorImage = "/wwwroot" + item.DoctorImage;
                        }
                    }
                }

                response.Data = result;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Internal server error";
                // Optionally log ex
            }

            return response;
        }

        public async Task<IResponse<HealthEntityOffer>> CreateClinicOffer(CreateHealthEntityOffersDTO createHealthEntityOffersDTO)
        {
            var response = new Response<HealthEntityOffer>();


            var validator = new CreateHealthEntityOffersDTOValidation();
            var result = validator.Validate(createHealthEntityOffersDTO);
            if (result.IsValid)
            {

                try
                {
                    var offer = _mapper.Map<HealthEntity_Offers>(createHealthEntityOffersDTO);
                    offer.OfferStatus = (int)ClinicOfferEnum.InReview;
                    _healthEntity_OffersRepository.Add(offer);

                    //response.Data.ClinicId = createExtraInfoInHealthEntityDto.ClinicId;
                    _unitOfWork.Commit();
                    //response.Success = true;
                    //response.MessageCode = 200;
                    var data = _mapper.Map<HealthEntityOffer>(offer);
                    response.Data = data;





                }
                catch (Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }





            return response;
        }

        public async Task<IResponse<GetHealthEntityOfferGalleryDto>> CreateHealthEntityOfeerGallary(HealthEntityOfferGalleryDto offerGalleryDto, string dbPath, int userID)
        {
            var response = new Response<GetHealthEntityOfferGalleryDto>();
            // var validator = new HealthEntityGallaryDtoValidation();
            //var result = validator.Validate(createHealthEntityGalleryDto);
            //if (result.IsValid)
            //{
            try
            {
                //var doctorEntity = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == offerGalleryDto.ClinicOfferId).FirstOrDefault();
                //if (doctorEntity != null)
                //    doctorId = doctorEntity.DoctorId;
                //var doctor = _doctorRepository.Get(doc => doc.Id == doctorId);
                //var userEntity = _userRepository.GetById(userID);
                //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                //{
                var healthOffer = new HealthEntityOffer_Images();
                healthOffer.ImageURL = dbPath;
                healthOffer.HealthEntity_OffersId = offerGalleryDto.ClinicOfferId;

                var outputEntity = await _healthEntityOffer_ImagesRepository.AddAsync(healthOffer);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetHealthEntityOfferGalleryDto>(outputEntity.Entity);
                response.Success = true;
                //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)

                response.MessageCode = 200;
                //else response.MessageCode = 201;
                //}
                //else
                //{
                //    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                //        _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                //      _doctorWorkingDayTimeRepository, _mapper, _unitOfWork);

                //    bll.CreateLog(createHealthEntityGalleryDto, null, EnumChange.HealthEntityGallery, 0, userID, imageUrl);
                //    response.Data = _mapper.Map<GetHealthEntityGalleryDto>(new GetHealthEntityGalleryDto());
                //    response.Success = true;
                //    response.MessageCode = 201;
                //}
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = _mapper.Map<GetHealthEntityOfferGalleryDto>(new GetHealthEntityOfferGalleryDto());
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            //}
            //else
            //{
            //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //    response.Success = false;
            //    response.MessageCode = 400;
            //    response.Message = errorMessages;
            //}
            return response;
        }

        public async Task<IResponse<List<GetHealthEntityOffersDTO>>> GetHealthEntityOfeer(int userId, string lang, int doctorID)
        {
            var response = new Response<List<GetHealthEntityOffersDTO>>();
            if (doctorID == 0)
            {
                doctorID = _doctorRepository.Where(a => a.UserId == userId).FirstOrDefault().Id;
            }


            // var outputEntity = await _doctorRepository.GetAsync(us => us.UserId == userId);
            // var doctorOffers = await _healthEntity_OffersRepository.GetAsync(u => u.HealthEntityId == outputEntity.HealthEntityDoctors.);
            var offers = (from d in _doctorRepository.Where(a => a.Id == doctorID)
                          join he in _healthEntityDoctorRepository.GetAll()
                            on d.Id equals he.DoctorId
                          join o in _healthEntity_OffersRepository.GetAll()
                          on he.HealthEntityId equals o.HealthEntityId
                          select o).ToList();
            var ImageList = _healthEntityOffer_ImagesRepository.GetAll();
            var doctorOffers = _mapper.Map<List<GetHealthEntityOffersDTO>>(offers);
            foreach (var item in doctorOffers)
            {
                item.offerGalleryDtos = _mapper.Map<List<GetHealthEntityOfferGalleryDto>>(ImageList.Where(a => a.HealthEntity_OffersId == item.id).ToList());
                var cat = _offer_CategoriesRepository.GetById(item.Offer_Categoriesid);
                var L1 = _offer_CategoriesRepository.GetById(cat.ParentID == null ? 0 : cat.ParentID.Value);
                try
                {
                    item.OfferSubCategoryL1ID = cat.ParentID == null ? 0 : cat.ParentID.Value;
                    item.OfferMainCategoryID = L1.ParentID == null ? 0 : L1.ParentID.Value;
                    var Main = _offer_CategoriesRepository.GetById(L1.ParentID == null ? 0 : L1.ParentID.Value);

                    item.OfferMainCategoryName = lang == "en" ? Main.NameEn : Main.NameAr;
                    item.OfferSubCategoryL1Name = lang == "en" ? L1.NameEn : L1.NameAr;
                }
                catch (Exception ex)
                {

                    //throw;
                }

            }
            response.Data = doctorOffers;
            return response;

        }
        public async Task<IResponse<List<GetDoctorDto>>> GetDoctorswithOffers()
        {
            var response = new Response<List<GetDoctorDto>>();



            // var outputEntity = await _doctorRepository.GetAsync(us => us.UserId == userId);
            // var doctorOffers = await _healthEntity_OffersRepository.GetAsync(u => u.HealthEntityId == outputEntity.HealthEntityDoctors.);
            var Doctoroffers = (from d in _doctorRepository.GetAll()
                                join he in _healthEntityDoctorRepository.GetAll()
                                      on d.Id equals he.DoctorId
                                join o in _healthEntity_OffersRepository.GetAll()
                                on he.HealthEntityId equals o.HealthEntityId
                                join u in _userRepository.GetAll()
                                   on d.UserId equals u.Id
                                join h in _healthEntityRepository.Where(a => a.HealthEntityTypeId == 1)
                                on he.HealthEntityId equals h.Id
                                select new GetDoctorDto
                                {
                                    Phone = u.Phone,
                                    FullName = d.FullName,
                                    FullNameAr = d.FullNameAr,
                                    Id = d.Id,

                                }

                          );
            var Polyoffers = (from d in _doctorRepository.GetAll()
                              join he in _healthEntityDoctorRepository.GetAll()
                                    on d.Id equals he.DoctorId
                              join o in _healthEntity_OffersRepository.GetAll()
                              on he.HealthEntityId equals o.HealthEntityId
                              join u in _userRepository.GetAll()
                                 on d.UserId equals u.Id
                              join h in _healthEntityRepository.Where(a => a.HealthEntityTypeId == 6)
                              on he.HealthEntityId equals h.Id
                              select new GetDoctorDto
                              {
                                  Phone = u.Phone,
                                  FullName = h.Name,
                                  FullNameAr = h.NameAr,
                                  Id = d.Id,

                              }

                          );
            var of = Doctoroffers.Distinct().ToList();
            of.AddRange(Polyoffers);
            response.Data = of;
            return response;

        }
        public async Task<IResponse<GetHealthEntityOffersDTO>> GetHealthEntityOfferByOfferId(int offerId)
        {

            var response = new Response<GetHealthEntityOffersDTO>();
            try
            {
                var outputEntity = await _healthEntity_OffersRepository.GetByIdAsync(offerId);
                var data = _mapper.Map<GetHealthEntityOffersDTO>(outputEntity);

                //  data.offerGalleryDtos = _mapper.Map<List<GetHealthEntityOfferGalleryDto>>(ImageList.Where(a => a.HealthEntity_OffersId == item.id).ToList());
                var cat = _offer_CategoriesRepository.GetById(data.Offer_Categoriesid);
                var L1 = _offer_CategoriesRepository.GetById(cat.ParentID == null ? 0 : cat.ParentID.Value);
                try
                {
                    data.OfferSubCategoryL1ID = cat.ParentID == null ? 0 : cat.ParentID.Value;

                    data.OfferMainCategoryID = L1.ParentID == null ? 0 : L1.ParentID.Value;
                    data.OfferSubCategoryL1Name = L1.NameEn;
                    var Main = _offer_CategoriesRepository.GetById(L1.ParentID == null ? 0 : L1.ParentID.Value);
                    data.OfferMainCategoryName = Main.NameEn;


                }
                catch (Exception ex)
                {

                    //throw;
                }


                response.Data = data;
            }
            catch
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetHealthEntityOffersDTO>> UpdateHealthEntityOfferByOfferId(UpdateHealthEntityOffer updateHealthEntityOffer)
        {
            var response = new Response<GetHealthEntityOffersDTO>();

            try
            {
                var offer = await _healthEntity_OffersRepository.GetAsync(doc => doc.Id == updateHealthEntityOffer.OfferId);
                offer = _mapper.Map(updateHealthEntityOffer, offer);
                _unitOfWork.Commit();
                var data = _mapper.Map<GetHealthEntityOffersDTO>(offer);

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

        public async Task<IResponse<List<GetHealthEntityOfferGalleryDto>>> GetHealthEntityOfferGallary(int offerId)
        {
            var response = new Response<List<GetHealthEntityOfferGalleryDto>>();
            try
            {
                var clinicOfferGallary = await _healthEntityOffer_ImagesRepository.GetManyAsync(ga => ga.HealthEntity_OffersId == offerId);
                response.Data = _mapper.Map<List<GetHealthEntityOfferGalleryDto>>(clinicOfferGallary);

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

        public async Task<IResponse<OperationStatues>> DeleteOfferGallary(int offerGallary, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var doc = _doctorRepository.Where(a => a.UserId == userId).FirstOrDefault();
                var outputEntity = await _healthEntityOffer_ImagesRepository.GetByIdAsync(offerGallary);
                _healthEntityOffer_ImagesRepository.Delete(outputEntity);

                _unitOfWork.Commit();

            }
            catch
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> CreateDoctorClinicWorkingSchedualPolyClinic(CreateDoctorClinicWorkingSchedualPolyClinicDto createDoctorClinicWorkingSchedualDto, int userId, bool isCsUser = false)
        {

            var response = new Response<OperationStatues>();
            var validator = new CreateDoctorClinicWorkingSchedualDtoValidation();
            createDoctorClinicWorkingSchedualDto.TimeFrom = toEnglishNumber(createDoctorClinicWorkingSchedualDto.TimeFrom);
            createDoctorClinicWorkingSchedualDto.TimeTo = toEnglishNumber(createDoctorClinicWorkingSchedualDto.TimeTo);
            var TimeT = TimeSpan.Parse(createDoctorClinicWorkingSchedualDto.TimeTo);
            var TimeF = TimeSpan.Parse(createDoctorClinicWorkingSchedualDto.TimeFrom);
            var user = _userRepository.GetById(userId);
            if (TimeF >= TimeT)
            {
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 215;
                response.Message = ErrorMessage.InvalidScheduleTimes;
            }
            else
            {





                try
                {

                    createDoctorClinicWorkingSchedualDto.Inactive = false;
                    var schedualOvelLapDto = _mapper.Map<SchedualOvelLapDto>(createDoctorClinicWorkingSchedualDto);
                    schedualOvelLapDto.DoctorId = createDoctorClinicWorkingSchedualDto.DoctorId;
                    schedualOvelLapDto.ClinicId = createDoctorClinicWorkingSchedualDto.ClinicId;


                    var doctorClinic = await _healthEntityDoctorRepository.GetAsync(doc => doc.HealthEntityId == createDoctorClinicWorkingSchedualDto.ClinicId && doc.DoctorId == createDoctorClinicWorkingSchedualDto.DoctorId);





                    if (doctorClinic != null)
                    {

                        //if (doctor.StatusId == (int)DoctorStatus.InReview || isCsUser)
                        //{
                        DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                        doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                        int MedTypeID = 0;
                        var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == 1).ToList();
                        var medTyp = new DoctorMedicalExaminationType();
                        if (medType == null || medType.Count() == 0)
                        {

                            medTyp.DoctorId = createDoctorClinicWorkingSchedualDto.DoctorId;
                            medTyp.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId ?? 1;
                            _doctorMedicalExaminationTypeRepository.Add(medTyp);
                            _unitOfWork.Commit();
                            MedTypeID = medTyp.Id;
                        }
                        else
                        {
                            medTyp = medType.ToList()[0];
                            MedTypeID = medType.ToList()[0].Id;
                        }
                        var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId == createDoctorClinicWorkingSchedualDto.DayId).ToList();
                        if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                        {
                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                            HealthEntityDoctorWorkingDay = _mapper.Map<DoctorWorkingDay>(createDoctorClinicWorkingSchedualDto);
                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                            var outputEntity = await _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                        }
                        else
                        {
                            foreach (var item in HealthEntityDoctorWorkingDays)
                            {
                                if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId)
                                {
                                    HealthEntityDoctorWorkingDay = item;
                                }
                            }
                        }

                        if (HealthEntityDoctorWorkingDay == null)
                        {
                            HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                            HealthEntityDoctorWorkingDay.DayId = createDoctorClinicWorkingSchedualDto.DayId.Value;
                            HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                            HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                            _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                            //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                        }

                        HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                        HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                        _unitOfWork.Commit();
                        response.Data = new OperationStatues { Statues = true };
                        response.Success = true;
                        response.MessageCode = 200;
                        //}
                        //else
                        //{
                        if (!isCsUser)
                        {
                            ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                   _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                   _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                   _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                                  _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                                   _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);


                            bll.CreateCreticalLog(createDoctorClinicWorkingSchedualDto, null, EnumChange.Scheduele, createDoctorClinicWorkingSchedualDto.DoctorId, userId, "");
                        }
                        //response.Data = new OperationStatues { Statues = true };
                        //response.Success = true;
                        //response.MessageCode = 201;
                        //}


                    }
                    else
                    {
                        response.Data = new OperationStatues { Statues = false };
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = ErrorMessage.CreateClinicFirst;
                    }







                }
                catch (Exception ex)
                {


                    _unitOfWork.Dispose();
                    response.Data = new OperationStatues { Statues = false };
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }

                //}


            }
            //else
            //{
            //    response.Success = false;
            //    response.Message = ErrorMessage.CreateDoctorProfileFirst;
            //    response.MessageCode = 400;
            //}
            return response;
        }

        public async Task<IResponse<List<GetHealthEntityDoctorWorkingSchedualDto>>> GetPolyClinicSchedualByClinicId(int clinicId, int doctorID, string lang)
        {
            var response = new Response<List<GetHealthEntityDoctorWorkingSchedualDto>>();
            try
            {
                var clinicDays = await _doctorWorkingDayTimeRepository.GetManyAsync(da => da.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId);
                response.Data = _mapper.Map<List<GetHealthEntityDoctorWorkingSchedualDto>>(clinicDays, opts => opts.Items["Lang"] = lang);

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

        public async Task<IResponse<List<GetDoctorServiceWorkingSchedualDto>>> GetDoctorPolyClinicSchedualByClinicDayId(int doctorID, int clinicId, int dayId, string bookDate, string lang)
        {
            var response = new Response<List<GetDoctorServiceWorkingSchedualDto>>();
            try
            {
                var list = getPolySchedule(doctorID, clinicId, dayId, bookDate, lang);


                response.Data = list;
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

        public Task<IResponse<List<GetDoctorDocumentDto>>> GetAllDoctorDocument(int userId, string lang, bool csDoc = false)
        {
            throw new NotImplementedException();
        }

        public async Task<IResponse<List<GetDoctorClinicDto>>> GetFilteredPolyClinics(PolyClinicSearchDTO polyClinic, string lang)
        {
            var response = new Response<List<GetDoctorClinicDto>>();
            try
            {
                var clinicsLINQ = (from h in _healthEntityRepository.Where(a => a.HealthEntityTypeId == 6)
                                   join hd in _healthEntityDoctorRepository.GetAll()
                                   on h.Id equals hd.HealthEntityId
                                   join d in _doctorRepository.GetAll()
                                   on hd.DoctorId equals d.Id
                                   join Pinfo in _Poly_infoRepository.Where(a => a.Status == 1)
                                   on h.Poly_infoID equals Pinfo.Id
                                   select new { h, d });

                if (polyClinic.CityId.HasValue)
                    clinicsLINQ = clinicsLINQ.Where(a => a.h.CityId == polyClinic.CityId);
                if (polyClinic.SpecID.HasValue)
                    clinicsLINQ = clinicsLINQ.Where(a => a.d.SpecialistId == polyClinic.SpecID);
                var clinics = clinicsLINQ.Select(a => a.h).ToList().Distinct();
                var health = _mapper.Map<List<GetDoctorClinicDto>>(clinics, opts => opts.Items["Lang"] = lang);
                foreach (var item in health)
                {
                    item.Features = new List<string>();
                    var ft = from f in _featuresRepository.GetAll()
                             join hf in _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == item.ClinicId)
                             on f.Id equals hf.featureID
                             select f;
                    if (lang == "en")
                        item.Features.AddRange(ft.Select(a => a.Name).ToList());
                    else
                        item.Features.AddRange(ft.Select(a => a.NameAr).ToList());

                    item.Insurance = new List<string>();
                    var ft2 = from f in _insurance_CompaniesRepository.GetAll()
                              join hf in _healthEntity_InsuranceCompaniesRepository.Where(a => a.HealthEntityID == item.ClinicId)
                              on f.ID equals hf.InsCompanyID
                              select f;
                    if (lang == "en")
                        item.Insurance.AddRange(ft2.Select(a => a.Name).ToList());
                    else
                        item.Insurance.AddRange(ft.Select(a => a.NameAr).ToList());
                    var h = _healthEntityRepository.GetById(item.ClinicId);
                    if (h.Poly_infoID != null)
                    {
                        var info = _Poly_infoRepository.Where(a => a.Id == h.Poly_infoID).FirstOrDefault();
                        if (info != null)
                        {
                            if (lang == "en")
                                item.ClinicBio = info.BioEn;
                            else
                                item.ClinicBio = info.BioAr;
                        }
                    }

                }
                response.Data = health;
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception)
            {

                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<PolyClinicResponse> GetNewFilteredPolyClinics(PolyClinicSearchDTO polyClinic, string lang)
        {
            var response = new PolyClinicResponse();
            try
            {
                var clinicsLINQ = (from h in _healthEntityRepository.Where(a => a.HealthEntityTypeId == 6)
                                   join hd in _healthEntityDoctorRepository.GetAll()
                                   on h.Id equals hd.HealthEntityId
                                   join d in _doctorRepository.GetAll()
                                   on hd.DoctorId equals d.Id
                                   join Pinfo in _Poly_infoRepository.Where(a => a.Status == 1)
                                   on h.Poly_infoID equals Pinfo.Id
                                   select new { h, d });

                if (polyClinic.CityId.HasValue)
                    clinicsLINQ = clinicsLINQ.Where(a => a.h.CityId == polyClinic.CityId);
                if (polyClinic.SpecID.HasValue)
                    clinicsLINQ = clinicsLINQ.Where(a => a.d.SpecialistId == polyClinic.SpecID);

                var totalCount = await clinicsLINQ.Select(a => a.h).Distinct().CountAsync();

                var clinics = clinicsLINQ.Select(a => a.h).Distinct().ToList();

                var health = _mapper.Map<List<GetDoctorClinicDto>>(clinics, opts => opts.Items["Lang"] = lang);

                foreach (var item in health)
                {
                    item.Features = new List<string>();
                    var ft = from f in _featuresRepository.GetAll()
                             join hf in _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == item.ClinicId)
                             on f.Id equals hf.featureID
                             select f;
                    if (lang == "en")
                        item.Features.AddRange(ft.Select(a => a.Name).ToList());
                    else
                        item.Features.AddRange(ft.Select(a => a.NameAr).ToList());

                    item.Insurance = new List<string>();
                    var ft2 = from f in _insurance_CompaniesRepository.GetAll()
                              join hf in _healthEntity_InsuranceCompaniesRepository.Where(a => a.HealthEntityID == item.ClinicId)
                              on f.ID equals hf.InsCompanyID
                              select f;
                    if (lang == "en")
                        item.Insurance.AddRange(ft2.Select(a => a.Name).ToList());
                    else
                        item.Insurance.AddRange(ft2.Select(a => a.NameAr).ToList());

                    var h = _healthEntityRepository.GetById(item.ClinicId);
                    if (h.Poly_infoID != null)
                    {
                        var info = _Poly_infoRepository.Where(a => a.Id == h.Poly_infoID).FirstOrDefault();
                        if (info != null)
                        {
                            item.ClinicBio = (lang == "en") ? info.BioEn : info.BioAr;
                        }
                    }
                }

                response.Data = health;
                response.PolyClinicsCount = totalCount;
                response.Message = "Success";
                response.MessageCode = 200;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
                response.PolyClinicsCount = 0;
            }

            return response;
        }

        public async Task<IResponse<OperationStatues>> CreateDoctorClinicVideo(HealthEntityVideoDto videoDto, int UserID, string videoPath)
        {
            var response = new Response<OperationStatues>();
            // var validator = new HealthEntityGallaryDtoValidation();
            //var result = validator.Validate(createHealthEntityGalleryDto);
            //if (result.IsValid)
            //{
            try
            {
                var clinic = _healthEntityRepository.GetById(videoDto.ClinicId);
                if (clinic.Poly_infoID == null)
                {
                    var doctorEntity = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == videoDto.ClinicId).FirstOrDefault();
                    if (doctorEntity != null)
                        doctorId = doctorEntity.DoctorId;
                    var doctor = _doctorRepository.Get(doc => doc.Id == doctorId);
                    var userEntity = _userRepository.GetById(UserID);
                    //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                    //{

                    if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                    {
                        var healthEntityVideos = _mapper.Map<HealthEntityVideos>(videoDto);
                        healthEntityVideos.HealthEntityId = videoDto.ClinicId;
                        healthEntityVideos.VideoURL = videoPath;
                        var outputEntity = await _healthEntityVideosRepository.AddAsync(healthEntityVideos);
                        _unitOfWork.Commit();
                        //  response.Data = _mapper.Map<HealthEntityVideoDto>(outputEntity.Entity);
                        response.Data = new OperationStatues { Statues = true };
                        response.Success = true;
                        response.MessageCode = 200;
                    }
                    else
                    {
                        response.MessageCode = 201;
                        response.Data = new OperationStatues { Statues = true };
                        response.Success = true;
                        ////}
                        ////else
                        ////{
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                                 _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                                 _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                                 _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                                _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                                 _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                        bll.CreateLog(videoDto, null, EnumChange.ClinicVideo, 0, doctor.UserId, videoPath);
                        //var healthEntityVideos = _mapper.Map<HealthEntityVideos>(videoDto);
                        //healthEntityVideos.HealthEntityId = videoDto.ClinicId;
                        //var outputEntity = await _healthEntityVideosRepository.AddAsync(healthEntityVideos);
                        //_unitOfWork.Commit();
                        // response.Data = _mapper.Map<HealthEntityVideoDto>(outputEntity.Entity);

                        // response.MessageCode = 200;
                    }
                }
                else
                {
                    var healthEntityVideos = _mapper.Map<HealthEntityVideos>(videoDto);
                    healthEntityVideos.HealthEntityId = videoDto.ClinicId;
                    healthEntityVideos.VideoURL = videoPath;
                    var outputEntity = await _healthEntityVideosRepository.AddAsync(healthEntityVideos);
                    _unitOfWork.Commit();
                    // response.Data = _mapper.Map<HealthEntityVideoDto>(outputEntity.Entity);
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;

                }
                //    response.Data = _mapper.Map<GetHealthEntityGalleryDto>(new GetHealthEntityGalleryDto());
                //    response.Success = true;
                //    response.MessageCode = 201;
                //}
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                //  response.Data = _mapper.Map<HealthEntityVideoDto>(new HealthEntityVideoDto());
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            //}
            //else
            //{
            //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //    response.Success = false;
            //    response.MessageCode = 400;
            //    response.Message = errorMessages;
            //}
            return response;
        }

        public async Task<IResponse<OperationStatues>> CreateDoctorVideo(DoctorVideoDto videoDto, int UserID)
        {
            var response = new Response<OperationStatues>();
            // var validator = new HealthEntityGallaryDtoValidation();
            //var result = validator.Validate(createHealthEntityGalleryDto);
            //if (result.IsValid)
            //{
            try
            {
                var doctor = _doctorRepository.Get(doc => doc.Id == videoDto.DoctorID);
                var userEntity = _userRepository.GetById(UserID);
                //if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                //{

                if (doctor.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                {

                    var doctorVideos = new Doctor_Videos();

                    doctorVideos.DoctorID = videoDto.DoctorID;
                    doctorVideos.VideoURL = videoDto.VideoURL;
                    var outputEntity = await _doctor_VideosRepository.AddAsync(doctorVideos);
                    _unitOfWork.Commit();
                    //  response.Data = _mapper.Map<HealthEntityVideoDto>(outputEntity.Entity);
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    response.MessageCode = 201;
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    ////}
                    ////else
                    ////{
                    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                             _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                             _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                             _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                            _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                             _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork);

                    bll.CreateLog(videoDto, null, EnumChange.DoctorVideo, 0, doctor.UserId, "");
                }
                //    response.Data = _mapper.Map<GetHealthEntityGalleryDto>(new GetHealthEntityGalleryDto());
                //    response.Success = true;
                //    response.MessageCode = 201;
                //}
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                //  response.Data = _mapper.Map<HealthEntityVideoDto>(new HealthEntityVideoDto());
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            //}
            //else
            //{
            //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //    response.Success = false;
            //    response.MessageCode = 400;
            //    response.Message = errorMessages;
            //}
            return response;
        }
        public async Task<IResponse<List<GetHealthEntityVideoDto>>> GetHealthEntityVideo(int clinicID)
        {
            var response = new Response<List<GetHealthEntityVideoDto>>();
            try
            {
                var clinicGallary = await _healthEntityVideosRepository.GetManyAsync(ga => ga.HealthEntityId == clinicID);
                response.Data = _mapper.Map<List<GetHealthEntityVideoDto>>(clinicGallary);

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



        public async Task<IResponse<OperationStatues>> DeleteHealthEntityVideo(int healthEntityVideoID, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                // var doc = _doctorRepository.Where(a => a.UserId == userId).FirstOrDefault();
                var userEntity = _userRepository.GetById(userId);
                var outputEntity = await _healthEntityVideosRepository.GetByIdAsync(healthEntityVideoID);
                //if (doc.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                //{

                _healthEntityVideosRepository.Delete(outputEntity);
                _unitOfWork.Commit();
                //}
                //else
                //{
                //    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                //          _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                //          _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                //          _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                //        _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository,
                //          _mapper, _unitOfWork);

                //    bll.CreateLog(outputEntity, null, EnumChange.HealthEntityGallery, doc.Id, userId, outputEntity.ImageUrl);

                //}


            }
            catch
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<GetDoctorCertificateDto>> CreateDoctorCertificateCS(CreateDoctorCertificateDto createDoctorCertificateDto, string certificateUrl, int DoctorID)
        {
            var response = new Response<GetDoctorCertificateDto>();
            try
            {
                var doctorCertificate = _mapper.Map<DoctorCertificate>(createDoctorCertificateDto);
                doctorCertificate.DoctorId = DoctorID;
                doctorCertificate.CertificateUrl = certificateUrl;
                var outputEntity = await _doctorCertificateRepository.AddAsync(doctorCertificate);


                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetDoctorCertificateDto>(outputEntity.Entity);
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {

                response.Data = _mapper.Map<GetDoctorCertificateDto>(new DoctorCertificate());
                response.Success = false;
                response.MessageCode = 500;
            }

            return response;
        }

        public async Task<IResponse<List<GetDoctorVideoDto>>> GetDoctorVideo(int DoctorID)
        {
            var response = new Response<List<GetDoctorVideoDto>>();
            try
            {
                var Videos = await _doctor_VideosRepository.GetManyAsync(ga => ga.DoctorID == DoctorID);
                response.Data = _mapper.Map<List<GetDoctorVideoDto>>(Videos);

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
        public async Task<IResponse<List<GetDoctorVideoDto>>> GetPolyClinicDoctorsVideo(int PolyInfoID)
        {
            var response = new Response<List<GetDoctorVideoDto>>();
            try
            {
                var H = _healthEntityDoctorRepository.Where(a => a.HealthEntity.Poly_infoID == PolyInfoID).Select(a => a.DoctorId).ToList();
                var doctors = _doctorRepository.Where(a => H.Contains(a.Id));
                var Videos = await _doctor_VideosRepository.GetManyAsync(a => H.Contains(a.DoctorID));
                response.Data = _mapper.Map<List<GetDoctorVideoDto>>(Videos);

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
        public async Task<IResponse<OperationStatues>> DeleteDoctorVideo(int VideoID)
        {
            var response = new Response<OperationStatues>();
            try
            {

                var outputEntity = await _doctor_VideosRepository.GetByIdAsync(VideoID);
                //if (doc.StatusId == (int)DoctorStatus.InReview || userEntity.UserTypeId == 1)
                //{

                _doctor_VideosRepository.Delete(outputEntity);
                _unitOfWork.Commit();
                //}
                //else
                //{
                //    ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                //          _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                //          _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                //          _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                //        _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository,
                //          _mapper, _unitOfWork);

                //    bll.CreateLog(outputEntity, null, EnumChange.HealthEntityGallery, doc.Id, userId, outputEntity.ImageUrl);

                //}


            }
            catch
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<OperationStatues>> AnswerpatientQ(int id, int UserID, string answer)
        {
            var response = new Response<OperationStatues>();

            try
            {
                var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == UserID);
                if (doctorEntity != null)
                {

                    var QA = new QandA_Answers()
                    {
                        AnswerDate = DateTime.Now,
                        Answer = answer,
                        DoctorID = doctorEntity.Id,
                        IsCancelled = false,
                        QandAID = id
                    };
                    _qandaAnswersRepository.Add(QA);
                    _unitOfWork.Commit();


                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    _unitOfWork.Dispose();
                    response.Data = new OperationStatues { Statues = false };
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Invalid Doctor";
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }



            return response;
        }

        public async Task<IResponse<OperationStatues>> CancelQuestion(int userID, int QuestionID)
        {
            var response = new Response<OperationStatues>();

            try
            {
                var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userID);
                if (doctorEntity != null)
                {

                    var QA = new QandA_Answers()
                    {
                        AnswerDate = DateTime.Now,

                        DoctorID = doctorEntity.Id,
                        IsCancelled = true,
                        QandAID = QuestionID
                    };
                    _qandaAnswersRepository.Add(QA);
                    _unitOfWork.Commit();


                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    _unitOfWork.Dispose();
                    response.Data = new OperationStatues { Statues = false };
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Invalid Doctor";
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }



            return response;
        }


        //public async Task<IResponse<List<DoctorShortDTO>>> GetAllDoctors_ShortData()
        //{

        //    var response = new Response<List<DoctorShortDTO>>();
        //    try
        //    {
        //        var Doc =await _doctorRepository.Where(a=>a.StatusId==1).ToListAsync();
        //         response.Data = _mapper.Map<List<DoctorShortDTO>>(Doc);

        //    }
        //    catch (Exception ex)
        //    {
        //        _unitOfWork.Dispose();
        //        response.Success = false;
        //        response.MessageCode = 500;
        //        response.Message = ErrorMessage.InternalServerError;
        //    }
        //    return response;
        //}
        public async Task<IResponse<List<DoctorShortDTO>>> GetAllDoctors_ShortData(string lang)
        {
            var response = new Response<List<DoctorShortDTO>>();
            try
            {
                var doctors = await _doctorRepository.Where(a => a.StatusId == 1).ToListAsync();

                // بناء قائمة جديدة بدون استخدام AutoMapper
                var doctorDTOs = doctors.Select(doctor => new DoctorShortDTO
                {
                    Id = doctor.Id,
                    Fullname = doctor.FullName?.Replace('*', ' '),
                    FullNameAR = doctor.FullNameAr?.Replace('*', ' '),
                    DoctorSpeciality = doctor.Specialist != null
                ? (lang == "ar" ? doctor.Specialist.NameAr : doctor.Specialist.Name)
                : "Unknown"
                }).ToList();

                response.Data = doctorDTOs;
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


        public async Task<IResponse<List<DoctorClinicsShortDTO>>> GetDoctorClinics_ShortData(int DoctorID)
        {
            var response = new Response<List<DoctorClinicsShortDTO>>();
            var docData = _healthEntityDoctorRepository.Where(a => a.DoctorId == DoctorID).AsNoTracking().ToList(); ;
            var result = _mapper.Map<List<DoctorClinicsShortDTO>>(docData);
            //foreach (var item in result)
            //{
            //  item.Clinics=  _healthEntityDoctorRepository.Where(a => a.DoctorId == item.Id).Select(a => a.HealthEntityId).ToList();
            //}
            response.Data = result;
            return response;
        }







        #endregion
    }
}
