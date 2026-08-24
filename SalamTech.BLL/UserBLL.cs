using AutoMapper;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Localization;
using Helper.Secuirty;
using SalamTech.BLL.Validation;
using System.Linq;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Interfaces;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SalamTech.BLL
{
    public class UserBLL : BaseBLL, IUserBLL
    {
        // OTP Rate Limiting: Track last OTP send time per phone number
        private static Dictionary<string, DateTime> _otpSendTracker = new Dictionary<string, DateTime>();
        private static readonly object _lockObject = new object();
        private const int OTP_COOLDOWN_MINUTES = 30; // Allow resend after 30 minutes


        private IRepository<Patient> _patRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IDoctorBLL _doctorBLL;
        private IRepository<Notifications> _notificationsRepository;
        /// <summary>
        /// Change Log 
        /// </summary>
        private IRepository<Doctor> _doctorRepository;
        private IRepository<User> _userRepository;
        private IRepository<UserTypes> _userTypesRepository;
        private IRepository<ChangeLog> _changeLogRepository;
        private IRepository<ChangeLog_Details> _ChangeLog_DetailsRepository;
        private IRepository<DoctorCertificate> _doctorCertificateRepository;
        private IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private IRepository<DoctorDocument> _doctorDocumentRepository;
        private IRepository<HealthEntity> _healthEntityRepository;
        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private IRepository<Specialist> _SpecialistRepository;
        private IRepository<SeniorityLevel> _seniorityLevelRepository;
        private IRepository<LegalDocumentType> _legalDocumentTypeRepository;
        private IRepository<Area> _areaRepository;
        private IRepository<City> _cityRepository;
        private IRepository<Country> _countryRepository;
        private IRepository<Service> _serviceRepository;
        private IRepository<Insurance_Companies> _insurance_CompaniesRepository;
        private IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private IRepository<HealthEntityService> _healthEntityServiceRepository;
        private IRepository<HealthEntityGallery> _healthEntityGalleryRepository;
        private IRepository<Poly_info> _Poly_infoRepository;
        private IRepository<Poly_owner> _Poly_ownerRepository;
        private IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private IRepository<features> _featuresRepository;
        private IRepository<HealthEntity_InsuranceCompanies> _healthEntity_InsuranceCompaniesRepository;
        private IRepository<DoctorResponses> _doctorResponseRepository;
        private IRepository<Patient> _PatientRepository;
        private IRepository<PatientSymptoms> _patientSymptomsRepository;

        private IRepository<HealthEntityVideos> _healthEntityVideosRepository;
        private IRepository<Doctor_Videos> _doctor_VideosRepository;
        private IRepository<LabOwner> _labOwnerRepository;
        private readonly IZohoPatientService _zohoPatientService;
        private IRepository<Hospital_Owner> _hospitalOwnerRepository;
        private IRepository<Hospital_Info> _hospitalInfoRepository;
        /// <summary>
        /// End Change Log
        /// </summary>

        public UserBLL(
            ///Change Log
            IRepository<User> userRepository,
            IRepository<UserTypes> userTypesRepository,
            IRepository<Doctor> doctorRepository,
            IRepository<ChangeLog> changeLogRepository,
            IRepository<ChangeLog_Details> ChangeLog_DetailsRepository,
            IRepository<DoctorCertificate> doctorCertificateRepository,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository,
            IRepository<DoctorDocument> doctorDocumentRepository,
            IRepository<HealthEntity> healthEntityRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IRepository<Specialist> SpecialistRepository,
            IRepository<SeniorityLevel> seniorityLevelRepository,
            IRepository<LegalDocumentType> legalDocumentTypeRepository,
            IRepository<Area> areaRepository,
            IRepository<City> cityRepository,
            IRepository<Country> countryRepository,
            IRepository<Service> serviceRepository,
         IRepository<Insurance_Companies> insurance_CompaniesRepository,
         IRepository<HealthEntityGallery> healthEntityGalleryRepository,
        IRepository<HealthEntity_InsuranceCompanies> healthEntity_InsuranceCompaniesRepository,
         IRepository<features> featuresRepository,
         IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<HealthEntityService> healthEntityServiceRepository,
            IRepository<Poly_info> Poly_infoRepository,
            IRepository<Poly_owner> Poly_ownerRepository,
              IRepository<HealthEntityVideos> healthEntityVideosRepository,
         IRepository<Doctor_Videos> doctor_VideosRepository,
                  IRepository<DoctorResponses> doctorResponseRepository,
         IRepository<Patient> patientRepository,
         IRepository<PatientSymptoms> patientSymptomsRepository,
        /// End Change Log
        IMapper mapper, IUnitOfWork unitOfWork,
             IRepository<Patient> patRepository,
            IPasswordHasher passwordHasher,
            IRepository<Notifications> notificationsRepository,
            IRepository<LabOwner> labOwnerRepository,
            IDoctorBLL doctorBLL,
            IRepository<Hospital_Owner> hospitalOwnerRepository,
            IRepository<Hospital_Info> hospitalInfoRepository,
            IZohoPatientService zohoPatientService = null) : base(mapper)
        {
            ///Change Log
            _userRepository = userRepository;

            _doctorRepository = doctorRepository;
            _changeLogRepository = changeLogRepository;
            _ChangeLog_DetailsRepository = ChangeLog_DetailsRepository;
            _doctorCertificateRepository = doctorCertificateRepository;
            _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
            _doctorDocumentRepository = doctorDocumentRepository;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _SpecialistRepository = SpecialistRepository;
            _seniorityLevelRepository = seniorityLevelRepository;
            _legalDocumentTypeRepository = legalDocumentTypeRepository;
            _areaRepository = areaRepository;
            _cityRepository = cityRepository;
            _countryRepository = countryRepository;
            _serviceRepository = serviceRepository;
            _insurance_CompaniesRepository = insurance_CompaniesRepository;
            _healthEntityGalleryRepository = healthEntityGalleryRepository;
            _healthEntity_InsuranceCompaniesRepository = healthEntity_InsuranceCompaniesRepository;
            /// End Change Log
            _mapper = mapper;
            _patRepository = patRepository;
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
            _notificationsRepository = notificationsRepository;
            _doctorBLL = doctorBLL;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _Poly_infoRepository = Poly_infoRepository;
            _Poly_ownerRepository = Poly_ownerRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
            _featuresRepository = featuresRepository;
            _healthEntityVideosRepository = healthEntityVideosRepository;
            _doctorResponseRepository = doctorResponseRepository;
            _PatientRepository = patientRepository;
            _patientSymptomsRepository = patientSymptomsRepository;
            _doctor_VideosRepository = doctor_VideosRepository;
            _userTypesRepository = userTypesRepository;
            _labOwnerRepository = labOwnerRepository;
            _hospitalOwnerRepository = hospitalOwnerRepository;
            _hospitalInfoRepository = hospitalInfoRepository;
            _zohoPatientService = zohoPatientService;
        }

        public async Task<IResponse<GetUserDto>> Login(UserLoginDto userLoginDto, string lang)
        {
            //ErrorMessage.Culture = new System.Globalization.CultureInfo("ar-EG");
            var response = new Response<GetUserDto>();
            var existUser = await _userRepository.GetAsync(us => us.Phone == userLoginDto.Phone && us.UserTypeId == userLoginDto.UserTypeId && us.Inactive == false);
            if (existUser != null)
            {
                var verifyPass = _passwordHasher.VerifyHashedPassword(userLoginDto.Password, existUser.Password);
                if (verifyPass)
                {
                    if (existUser.IsVerified)
                    {
                        response.Data = _mapper.Map<GetUserDto>(existUser);
                        if (userLoginDto.UserTypeId == 2)
                        {
                            var doc = await _doctorRepository.GetAsync(a => a.UserId == existUser.Id);
                            if (doc != null)
                            {

                                //  var doctor = existUser.Doctors.FirstOrDefault();
                                response.Data.Image = doc.Image;
                                response.Data.ProfileStatus = doc.ProfileStatus;
                                response.Data.Name = doc.FullName.Replace('*', ' ');
                                response.Data.NameAR = doc.FullNameAr.Replace('*', ' ');
                            }
                            else
                            {
                                response.Data.ProfileStatus = 0;
                            }





                        }
                        else if (userLoginDto.UserTypeId == 3)
                        {
                            // var p = _patRepository.Where(a => a.UserId == existUser.Id).FirstOrDefault();
                            var p = await _patRepository.GetAsync(a => a.UserId == existUser.Id);
                            if (p != null)
                            {
                                response.Data.Image = p.Image;
                                response.Data.ProfileStatus = p.ProfileStatus;
                                response.Data.Name = p.FullName.Replace('*', ' ');
                                response.Data.NameAR = p.FullNameAr.Replace('*', ' ');
                            }
                        }
                        else if (userLoginDto.UserTypeId == 4)
                        {
                            // var p = _patRepository.Where(a => a.UserId == existUser.Id).FirstOrDefault();
                            var owner = await _Poly_ownerRepository.GetAsync(a => a.UserID == existUser.Id);
                            if (owner != null)
                            {
                                response.Data.OwnerID = owner.Id;
                                var info = await _Poly_infoRepository.GetAsync(a => a.OwnerID == owner.Id);
                                if (info != null)
                                {
                                    response.Data.InfoID = info.Id;
                                    response.Data.ProfileStatus = 2;
                                    response.Data.Name = info.Name;
                                    response.Data.NameAR = info.NameAr;
                                }
                                else
                                {
                                    response.Data.ProfileStatus = 1;

                                }
                            }
                        }
                        else if (userLoginDto.UserTypeId == 7)
                        {
                            var owner = await _hospitalOwnerRepository.GetAsync(a => a.UserID == existUser.Id);
                            if (owner != null)
                            {
                                response.Data.OwnerID = owner.Id;
                                var info = await _hospitalInfoRepository.GetAsync(a => a.OwnerID == owner.Id);
                                if (info != null)
                                {
                                    response.Data.InfoID = info.Id;
                                    response.Data.ProfileStatus = 2;
                                    response.Data.Name = info.Name;
                                    response.Data.NameAR = info.NameAr;
                                    response.Data.Email = existUser.Email;
                                }
                                else
                                {
                                    response.Data.ProfileStatus = 1;
                                }
                            }
                        }
                        else if (userLoginDto.UserTypeId == 5)
                        {
                             var labOwner = await _labOwnerRepository.GetAsync(lo => lo.UserId == existUser.Id);
                            if (labOwner != null)
                            {
                                 response.Data = _mapper.Map<GetUserDto>(existUser);
                                response.Data.LabOwner = new LabOwnerDto
                                {
                                    LabId = labOwner.LabId,
                                    BranchId = labOwner.BranchId,
                                    RoleId = labOwner.RoleId
                                };
                                response.Data.ProfileStatus = 4; 

                            }
                        }
                        else if (userLoginDto.UserTypeId == 6)  
                        {
                            var radiologyOwner = await _labOwnerRepository.GetAsync(ro => ro.UserId == existUser.Id);
                            if (radiologyOwner != null)
                            {
                                response.Data = _mapper.Map<GetUserDto>(existUser);
                                response.Data.LabOwner = new LabOwnerDto
                                {
                                    LabId = radiologyOwner.LabId,
                                    BranchId = radiologyOwner.BranchId,
                                    RoleId = radiologyOwner.RoleId
                                };
                                response.Data.ProfileStatus = 4;  
                            }
                        }

                        existUser.FCM = userLoginDto.FCM;
                        _unitOfWork.Commit();
                        return response;
                    }
                    else
                    {
                        response.Success = false;
                        response.MessageCode = 404;
                        response.Message = ErrorMessage.NotVerified;
                        return response;
                    }
                }
                else
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.IncorrectPassword_pleaseTryAgain;
                    return response;
                }



            }
            else
            {

                response.Success = false;
                response.MessageCode = 404;
                response.Message = ErrorMessage.PhoneIsNotRegisteredPleaseCreateNewAccount;
                return response;
            }
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new User. </summary>
        ///
        /// <param name="userDto">  The user dto. </param>
        ///
        /// <returns>   Created User. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetUserDto>> Create(CreateUserDto userDto, bool IsVerified)
        {
            var response = new Response<GetUserDto>();
            var checkuser = await CheckUniquessUser(userDto);
            var user = _userRepository.Where(a => a.Phone == userDto.Phone && a.UserTypeId == userDto.UserTypeId
                                       && a.Inactive == false).FirstOrDefault();
            if (user == null)
            {
                var validator = new CreateUserDtoValidation();
                var result = validator.Validate(userDto);
                if (result.IsValid)
                {
                    try
                    {
                        userDto.Password = _passwordHasher.HashPassword(userDto.Password);

                        var userEntity = _mapper.Map<User>(userDto);
                        userEntity.IsVerified = IsVerified;
                        userEntity.Inactive = false;
                        var createUser = await _userRepository.AddAsync(userEntity);
                        _unitOfWork.Commit();

                        response.Data = _mapper.Map<GetUserDto>(createUser.Entity);

                    }
                    catch (Exception)
                    {

                        response.Message = ErrorMessage.InternalServerError;
                        response.Success = false;
                        response.MessageCode = 500; ;
                    }


                }
                else
                {
                    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = errorMessages;
                }
            }
            else
            {
                user.IsVerified
                    = IsVerified;
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetUserDto>(user);
            }
            //else if (checkuser.Success && checkuser.Data != null && isVerified)
            //{
            //    var userEntity = await _userRepository.GetAsync(doc => doc.Id == checkuser.Data.Id);
            //    userDto.Password = _passwordHasher.HashPassword(userDto.Password);
            //    userEntity = _mapper.Map(userDto, userEntity);
            //    userEntity.IsVerified = true;

            //    _unitOfWork.Commit();
            //    response.Data = _mapper.Map<GetUserDto>(userEntity);
            //    response.Success = true;
            //}

            //else
            //{
            //    response.Message = checkuser.Message;
            //    response.Success = false;
            //    response.MessageCode = checkuser.MessageCode;

            //}
            return response;
        }
        public async Task<IResponse<GetUserDto>> CreateUserByCs(CreateUserByCSDto createUserByCSDto)
        {
            var response = new Response<GetUserDto>();

            var userDto = _mapper.Map<CreateUserDto>(createUserByCSDto);
            var checkuser = await CheckUniquessUser(userDto);
            if (checkuser.Success)
            {
                var validator = new CreateUserByCSDtoValidation();
                //var result = validator.Validate(createUserByCSDto);
                //if (result.IsValid)
                //{
                try
                {
                    createUserByCSDto.Password = _passwordHasher.HashPassword(createUserByCSDto.Password);
                    var userEntity = _mapper.Map<User>(createUserByCSDto);
                    var createUser = await _userRepository.AddAsync(userEntity);
                    _unitOfWork.Commit();

                    response.Data = _mapper.Map<GetUserDto>(createUser.Entity);

                }
                catch (Exception)
                {

                    response.Message = ErrorMessage.InternalServerError;
                    response.Success = false;
                    response.MessageCode = 500; ;
                }


                //}
                //else
                //{
                //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                //    response.Success = false;
                //    response.MessageCode = 404;
                //    response.Message = errorMessages;
                //}
            }
            else if (checkuser.Success && checkuser.Data != null && createUserByCSDto.IsVerified)
            {
                var userEntity = await _userRepository.GetAsync(doc => doc.Id == checkuser.Data.Id);
                createUserByCSDto.Password = _passwordHasher.HashPassword(createUserByCSDto.Password);
                userEntity = _mapper.Map(createUserByCSDto, userEntity);
                userEntity.IsVerified = true;

                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetUserDto>(userEntity);
                response.Success = true;
            }

            else
            {
                response.Message = checkuser.Message;
                response.Success = true;
                response.MessageCode = checkuser.MessageCode;

            }
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Check User email or phone exist. </summary>
        ///
        /// <param name="userDto">  The user dto. </param>
        ///
        /// <returns>   Check uniquness for email or phone for User. </returns>
        ///-------------------------------------------------------------------------------------------------
        public async Task<IResponse<GetUserDto>> CheckUniquessUser(CreateUserDto userDto)
        {

            var response = new Response<GetUserDto>();
            var validator = new CreateUserDtoValidation();
            var result = validator.Validate(userDto);
            if (result.IsValid)
            {
                var user = await _userRepository.GetAsync(us => us.Phone == userDto.Phone && us.UserTypeId == userDto.UserTypeId && us.Inactive == false && us.IsVerified == true);
                string errorMessages = string.Empty;
                if (user != null)
                {

                    if (user.Phone == userDto.Phone && user.Email == userDto.Email && user.IsVerified == true)
                    {
                        errorMessages = ErrorMessage.PhoneAndEmailAlreadyRegisted;


                    }
                    else if (user.Phone == userDto.Phone && user.IsVerified == true)
                    {
                        errorMessages = ErrorMessage.PhoneAlreadyRegisted;


                    }
                    else if (!string.IsNullOrWhiteSpace(user.Email)
                             && !string.IsNullOrWhiteSpace(userDto.Email)
                             && string.Equals(user.Email, userDto.Email, StringComparison.OrdinalIgnoreCase)
                             && user.IsVerified == true)
                    {
                        errorMessages = ErrorMessage.EmailAlreadyRegisted;


                    }
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = errorMessages;



                }
                else
                {
                    response.Data = new GetUserDto();

                    response.Success = true;
                    response.MessageCode = 200;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 404;
                response.Message = errorMessages;
            }
            return response;
        }

        public async Task<IResponse<VerificationCodeDto>> SendVerification()
        {
            var response = new Response<VerificationCodeDto>();
            //VerificationMessageDto verificationMessageDto = new VerificationMessageDto();
            //verificationMessageDto.AccountId = "200001222";
            //verificationMessageDto.Password = "Vodafone.1";
            //verificationMessageDto.SecureHash = "4BFDB34E30CB466396CD88A2005E7113";
            //verificationMessageDto.SMSList = new SMSList();
            //verificationMessageDto.SMSList.SenderName = "SALAMTECH";
            //verificationMessageDto.SMSList.ReceiverMSISDN =  GenerateVerifyCode();
            //verificationMessageDto.SMSList.SMSText = "Phone verification code:" + verificationMessageDto.SMSList.ReceiverMSISDN.ToString();
            //return new VerificationCodeDto() { Code = verificationMessageDto.SMSList.ReceiverMSISDN };
            response.Data = new VerificationCodeDto();
            response.Data.Code = GenerateVerifyCode();
            response.Data.ReSendCounter = 900;
            return response;

        }

        private int GenerateVerifyCode()
        {
            Random random = new Random();
            return random.Next(1000, 9999);
        }

        public async Task<IResponse<VerificationCodeDto>> RestPassword(UserForgetPasswordDto userForgetPasswordDto)
        {
            var response = new Response<VerificationCodeDto>();
            if (userForgetPasswordDto.ResetMethod == 1)
            {
                var existUser = await _userRepository.GetAsync(sa => sa.Email == userForgetPasswordDto.Email && sa.UserTypeId == userForgetPasswordDto.UserTypeId && sa.Inactive == false);
                if (existUser != null)
                {
                    var verification = SendVerification();
                    response.Data = new VerificationCodeDto();
                    response.Data.Code = verification.Result.Data.Code;
                    response.Data.ReSendCounter = 900;
                    response.Data.UserId = existUser.Id;
                    return response;
                }
                else
                {

                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.EmailNotRegisted;
                }
            }
            else
            {
                var existUser = await _userRepository.GetAsync(sa => sa.Phone == userForgetPasswordDto.Phone && sa.UserTypeId == userForgetPasswordDto.UserTypeId && sa.Inactive == false);
                if (existUser != null)
                {
                    var verification = SendVerification();
                    response.Data = new VerificationCodeDto();
                    response.Data.Code = verification.Result.Data.Code;
                    response.Data.ReSendCounter = 900;
                    response.Data.UserId = existUser.Id;
                    return response;
                }
                else
                {

                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.PhoneIsNotRegisteredPleaseCreateNewAccount;
                }
            }
            return response;
        }

        public async Task<IResponse<GetUserDto>> UpdateUserPassword(UserUpdatePasswordDto userUpdatePasswordDto)
        {
            var response = new Response<GetUserDto>();
            try
            {


                var user = await _userRepository.GetByIdAsync(userUpdatePasswordDto.UserId ?? 0);
                if (user != null)
                {
                    user.Password = _passwordHasher.HashPassword(userUpdatePasswordDto.Password);

                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<GetUserDto>(user);
                }
                else
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.UserIdInvalid;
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
        public async Task<IResponse<GetUserDto>> ChangeserPassword(UserUpdatePasswordDto userUpdatePasswordDto)
        {
            var response = new Response<GetUserDto>();
            try
            {


                var user = await _userRepository.GetByIdAsync(userUpdatePasswordDto.UserId ?? 0);


                var verifyPass = _passwordHasher.VerifyHashedPassword(userUpdatePasswordDto.OldPassword, user.Password);
                if (verifyPass)
                {
                    if (user != null)
                    {

                        user.Password = _passwordHasher.HashPassword(userUpdatePasswordDto.Password);

                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetUserDto>(user);
                    }
                    else
                    {
                        response.Success = false;
                        response.MessageCode = 404;
                        response.Message = ErrorMessage.UserIdInvalid;
                    }
                }
                else
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.IncorrectPassword_pleaseTryAgain;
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

        public async Task<IResponse<PagedResultDto<GetDoctorDto>>> GetAllInActiveDoctors(PagedResultRequestDto pagedResultRequestDto, string lang)
        {
            var doctors = from u in _userRepository.Where(a => a.Inactive == true)
                          join d in _doctorRepository.GetAll()
                          on u.Id equals d.UserId
                          where d.StatusId == 1
                          select d;


            int TotalCount = doctors.Count();

            //var list = new List<DoctorSearchOutputDto>();
            // var list2 = new List<DoctorSearchOutputDtoWithRelatedArea>();

            var list = doctors.Skip(pagedResultRequestDto.SkipCount).Take(pagedResultRequestDto.MaxResultCount).ToList();
            //FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            //pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            //pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            //pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<GetDoctorDto>>();

            //    var result = GetPagedList<DoctorSearchAppointmentOutPutDto, PatientAppointment, string>(pagedDto, _patientAppointmentRepository, x => x.AppointmentDate.ToString(),null
            //           , "DESC");
            var data = _mapper.Map<List<GetDoctorDto>>(list, opts => opts.Items["Lang"] = lang);
            var res = new PagedResultDto<GetDoctorDto>();

            res.Items = data.ToList();
            res.TotalCount = TotalCount;
            response.Data = res;

            return response;
        }
        public async Task<IResponse<PagedResultDto<GetUserInfoDto>>> GetAllCSUsers(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetUserInfoDto>>();
            var result = GetPagedList<GetUserInfoDto, User, long>(pagedDto, _userRepository, x => x.Id, x => x.UserTypeId == 1);
            response.Data = result;
            return response;


            // var doctorList = await _userRepository.GetAll().Where(o=>o.UserTypeId==1).ToListAsync();
            //  var response = new Response<List<GetUserInfoDto>>();
            //response.Data = _mapper.Map<List<GetUserInfoDto>>(doctorList);
            //return response;

        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Set user verified . </summary>
        ///
        /// <param name="userDto">  The user dto. </param>
        ///
        /// <returns>   GetUserDto. </returns>
        ///-------------------------------------------------------------------------------------------------
        public async Task<IResponse<GetUserDto>> CheckExist(ResendCodeDTO userDto)
        {
            var response = new Response<GetUserDto>();
            var userEntity = await _userRepository.GetAsync(us => us.Phone == userDto.Phone && us.Inactive == false);
            if (userEntity == null)
            {

                response.Success = false;
                response.MessageCode = 500;
            }
            else
            {
                response.Success = true;
                response.MessageCode = 200;

            }
            return response;
        }
        public async Task<IResponse<GetUserDto>> VerifyUser(CreateUserDto userDto)
        {
            var response = new Response<GetUserDto>();
            var userEntity = await _userRepository.GetAsync(us => us.Phone == userDto.Phone && us.UserTypeId == userDto.UserTypeId && us.Inactive == false);
            if (userEntity == null)
            {
                return await Create(userDto, true);
            }
            else
            {
                userEntity.IsVerified = true;
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetUserDto>(userEntity);
                return response;
            }

        }


        public async Task<IResponse<OperationStatues>> DeleteUser(int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _userRepository.GetByIdAsync(userId);
                outputEntity.Inactive = true;
                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                              _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                              _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                              _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                             _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                              _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork, null);

                bll.CreateLog(outputEntity, null, EnumChange.User, userId, userId, "", "", 0);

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

        public async Task<IResponse<OperationStatues>> DeleteUserWithRelations(int userId)
        {
            var userResponse = await GetUser(userId);
            if (userResponse == null || userResponse.Data == null)
            {
                return new Response<OperationStatues>
                {
                    Data = new OperationStatues { Statues = false },
                    Success = false,
                    MessageCode = 404,
                    Message = ErrorMessage.DataNotFound
                };
            }

            // If this user is a doctor user, reuse the existing full doctor relation deletion flow.
            var doctor = await _doctorRepository.GetAsync(x => x.UserId == userId);
            if (doctor != null)
            {
                return await _doctorBLL.DeleteDoctorWithRelations(doctor.Id);
            }

            // Remove simple user-bound relations where repositories are available.
            _notificationsRepository.Delete(x => x.UserID == userId);

            var owner = await _Poly_ownerRepository.GetAsync(x => x.UserID == userId);
            if (owner != null)
            {
                _Poly_infoRepository.Delete(x => x.OwnerID == owner.Id);
                _Poly_ownerRepository.Delete(owner);
            }

            var labOwner = await _labOwnerRepository.GetAsync(x => x.UserId == userId);
            if (labOwner != null)
            {
                _labOwnerRepository.Delete(labOwner);
            }

            // Keep existing behavior for other user types to avoid breaking unknown FK chains.
            return await DeleteUser(userId);
        }

        public async Task<IResponse<OperationStatues>> RemoveUserByPhone(string phone, int userTypeId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var user = _userRepository.Where(u => u.Phone == phone && u.UserTypeId == userTypeId).FirstOrDefault();
                if (user == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.DataNotFound;
                    return response;
                }

                return await DeleteUser(user.Id);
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

        public async Task<IResponse<OperationStatues>> DoctorStatus(DoctorStatus doctorStatus, int userId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _doctorRepository.GetAsync(s => s.UserId == userId);
                outputEntity.StatusId = (int)doctorStatus;
                _unitOfWork.Commit();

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

        public Task<IResponse<OperationStatues>> CheckToken()
        {
            throw new NotImplementedException();
        }

        public async Task<IResponse<OperationStatues>> Signout(int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _userRepository.GetAsync(a => a.Id == UserID);
                outputEntity.FCM = null;
                _unitOfWork.Commit();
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

        public async Task<IResponse<NotificationDTO>> Getnotifications(int UserID)
        {
            var response = new Response<NotificationDTO>();
            try
            {
                var patientId = GetPatientIdByUSerId(UserID);

                // Count for unread notifications
                var notificationCount = _notificationsRepository.Where(a => a.IsSeen == false && a.UserID == UserID).Count();

                // Count for unread doctor responses
                var patientSymptomIds = _patientSymptomsRepository
                    .Where(ps => ps.PatientId == patientId)
                    .Select(ps => ps.Id)
                    .ToList();

                var doctorResponseCount = _doctorResponseRepository
                    .Where(dr => dr.IsNotified == true && patientSymptomIds.Contains(dr.PatientSymptomId))
                    .Count();



                // Create and populate the DTO
                NotificationDTO notification = new NotificationDTO();
                notification.NotificationCount = notificationCount;  // Assign the notification count
                notification.DoctorResponseCount = doctorResponseCount;  // Assign the doctor responses count

                // Set response details
                response.Data = notification;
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

        public int GetPatientIdByUSerId(int userId)
        {
            var pat = _PatientRepository.Get(pat => pat.UserId == userId);
            if (pat == null)
                return 0;
            else
                return pat.Id;
        }
        public async Task<IResponse<OperationStatues>> UpdateNotification(int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = _notificationsRepository.Where(a => a.IsSeen == false && a.UserID == UserID).ToList();


                response.Success = true;
                response.MessageCode = 200;

                outputEntity.ForEach(a => a.IsSeen = true);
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

        public async Task<IResponse<PagedResultDto<GetUSerNotVerify>>> GetAllUserNotVerified(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetUSerNotVerify>>();
            var result = GetPagedList<GetUSerNotVerify, User, long>(pagedDto, _userRepository, x => x.Id, x => x.UserTypeId == 2 && x.IsVerified == false);
            response.Data = result;
            return response;
        }

        public async Task<IResponse<GetUSerNotVerify>> MakeUserVerify(int userId)
        {
            var response = new Response<GetUSerNotVerify>();
            try
            {
                var outputEntity = await _userRepository.GetByIdAsync(userId);
                outputEntity.IsVerified = true;
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetUSerNotVerify>(outputEntity);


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

        public async Task<IResponse<GetUserDto>> CreateAnonymosPatient(CreateUserDto userDto)
        {
            var response = new Response<GetUserDto>();
            var checkuser = await CheckUniquessUser(userDto);
            var user = _userRepository.Where(a => a.Phone == userDto.Phone && a.UserTypeId == userDto.UserTypeId
                                       && a.Inactive == false).FirstOrDefault();
            if (user == null)
            {
                 
                    try
                    {
                        userDto.Password = _passwordHasher.HashPassword("123456");

                        var userEntity = _mapper.Map<User>(userDto);
                        userEntity.IsVerified = false;
                        userEntity.Inactive = false;
                        var createUser = await _userRepository.AddAsync(userEntity);
                        _unitOfWork.Commit();


                        var patientEntity = await _patRepository.GetAsync(doc => doc.UserId == userEntity.Id);
                        if (patientEntity == null)
                        {

                            Patient patient = new Patient();
                            patient.UserId = userEntity.Id;
                            patient.Image = "";
                            patient.ProfileStatus = 1;
                            patient.FullName = userDto.Name;
                            patient.FullNameAr = userDto.Name;
                            patient.Code = "PAT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();

                            var outputEntity = await _patRepository.AddAsync(patient);
                            _unitOfWork.Commit();

                            // Auto-push new patient to Zoho CRM (fire and forget)
                            if (_zohoPatientService != null)
                                _ = Task.Run(() => _zohoPatientService.PushPatientByIdAsync(outputEntity.Entity.Id));
                        }







                        response.Data = _mapper.Map<GetUserDto>(createUser.Entity);

                    }
                    catch (Exception ex)
                    {

                        response.Message = ErrorMessage.InternalServerError;
                        response.Success = false;
                        response.MessageCode = 500; ;
                    }


                 
            }
            else
            {
                user.IsVerified
                    = false;
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetUserDto>(user);
            }

            return response;
        }

        public async Task<IResponse<List<GetAllUserTypesDto>>> GetAllUserTypes(string lang)
        {
            var response = new Response<List<GetAllUserTypesDto>>();
            var services = await _userTypesRepository.GetAll().Where(a=>a.active==true).ToListAsync();

            response.Data = _mapper.Map<List<GetAllUserTypesDto>>(services, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<User>> GetUser(int UserId)
        {
            var response = new Response<User>();
            try
            {
                var user = await _userRepository.GetAllAsNoTracking().Where(x => x.Id == UserId).FirstOrDefaultAsync();
                if (user != null)
                {
                    response.Data = user;
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = ErrorMessage.UserIdInvalid;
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

        /// <summary>
        /// Format phone number to +20 format (e.g., 01212353202 -> +201212353202)
        /// </summary>
        private string FormatPhoneNumber(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return phone;

            // Remove any spaces or dashes
            phone = phone.Trim().Replace(" ", "").Replace("-", "");

            // Remove leading + if exists
            if (phone.StartsWith("+"))
                phone = phone.Substring(1);

            // If starts with 20 (after removing +), return with +20
            if (phone.StartsWith("20"))
            {
                return "+20" + phone.Substring(2);
            }

            // If starts with 0, replace with +20
            if (phone.StartsWith("0"))
            {
                return "+20" + phone.Substring(1);
            }

            // Otherwise, add +20
            return "+20" + phone;
        }

        /// <summary>
        /// Check if OTP can be sent to this phone number (rate limiting)
        /// </summary>
        private string CheckOTPRateLimit(string phone)
        {
            lock (_lockObject)
            {
                if (_otpSendTracker.ContainsKey(phone))
                {
                    var lastSendTime = _otpSendTracker[phone];
                    var timeSinceLastSend = DateTime.Now - lastSendTime;

                    if (timeSinceLastSend.TotalMinutes < OTP_COOLDOWN_MINUTES)
                    {
                        return "OTP already sent to this number. Please wait 30 minutes before requesting again.";
                    }
                }

                // Update the last send time
                _otpSendTracker[phone] = DateTime.Now;
                return null; // No error, can send OTP
            }
        }

        /// <summary>
        /// Send OTP via WhatsApp using Plink1 API
        /// </summary>
        public async Task<IResponse<VerificationCodeDto>> SendOTPByWhatsApp(string phone)
        {
            var response = new Response<VerificationCodeDto>();
            
            // Check rate limiting first
            //var rateLimitError = CheckOTPRateLimit(phone);
            //if (!string.IsNullOrEmpty(rateLimitError))
            //{
            //    response.Success = false;
            //    response.MessageCode = 429; // Too Many Requests
            //    response.Message = rateLimitError;
            //    return response;
            //}

            HttpClient client = null;
            try
            {
                string formattedPhone = FormatPhoneNumber(phone);

                // Create HttpClientHandler to bypass SSL certificate validation
                var handler = new System.Net.Http.HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(30);

                // Add headers
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                var requestBody = new { phone = formattedPhone };
                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] Sending to: https://salamtakapi.salamtakgroup.com/otp1/sendotp");
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] Formatted Phone: {formattedPhone}");
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] Request Body: {json}");

                var result = await client.PostAsync("https://salamtakapi.salamtakgroup.com/otp1/sendotp", content);

                var responseContent = await result.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] Response Status: {result.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] Response Body: {responseContent}");

                if (result.IsSuccessStatusCode)
                {
                    try
                    {
                        string apiMessage = null;

                        // Parse the API response to extract the OTP code
                        var apiResponse = JsonConvert.DeserializeObject<dynamic>(responseContent);
                        if (!string.IsNullOrWhiteSpace(responseContent))
                        {
                            try
                            {
                                var obj = JObject.Parse(responseContent);
                                apiMessage = obj["message"]?.ToString()
                                    ?? obj["msg"]?.ToString()
                                    ?? obj["status"]?.ToString();
                            }
                            catch
                            {
                                // Ignore parse issues for message extraction; OTP parsing below still applies.
                            }
                        }

                        string otpCodeStr = apiResponse?.code?.ToString();

                        if (!string.IsNullOrEmpty(otpCodeStr) && int.TryParse(otpCodeStr, out int otpCode))
                        {
                            response.Data = new VerificationCodeDto();
                            response.Data.Code = otpCode;
                            response.Data.ReSendCounter = 900;
                            response.Success = true;
                            response.MessageCode = 200;
                            response.Message = string.IsNullOrWhiteSpace(apiMessage)
                                ? "OTP sent successfully"
                                : apiMessage;
                            System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] OTP Code extracted: {otpCode}");
                        }
                        else
                        {
                            response.Success = false;
                            response.MessageCode = 400;
                            response.Message = string.IsNullOrWhiteSpace(apiMessage)
                                ? "OTP code not found in API response or invalid format"
                                : apiMessage;
                        }
                    }
                    catch (JsonException jex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] JSON Parse Error: {jex.Message}");
                        response.Success = false;
                        response.MessageCode = 500;
                        response.Message = $"Failed to parse OTP response: {jex.Message}";
                    }
                }
                else
                {
                    string apiMessage = null;
                    if (!string.IsNullOrWhiteSpace(responseContent))
                    {
                        try
                        {
                            var obj = JObject.Parse(responseContent);
                            apiMessage = obj["message"]?.ToString()
                                ?? obj["msg"]?.ToString()
                                ?? obj["error"]?.ToString()
                                ?? obj["status"]?.ToString();
                        }
                        catch
                        {
                            // Keep fallback message below.
                        }
                    }

                    response.Success = false;
                    response.MessageCode = (int)result.StatusCode;
                    response.Message = string.IsNullOrWhiteSpace(apiMessage)
                        ? $"Failed to send OTP: {result.StatusCode}"
                        : apiMessage;
                }
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] HttpRequestException: {ex.Message}");
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Network error: {ex.InnerException?.Message ?? ex.Message}";
            }
            catch (TaskCanceledException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] TaskCanceledException: {ex.Message}");
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Request timeout while sending OTP";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[SendOTPByWhatsApp] Exception: {ex.Message}");
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Error: {ex.Message}";
            }
            finally
            {
                client?.Dispose();
            }
            return response;
        }

        /// <summary>
        /// Verify OTP via Plink1 API and set IsVerified = true if successful
        /// </summary>
        public async Task<IResponse<bool>> VerifyOTP(string phone, string otp)
        {
            var response = new Response<bool>();
            HttpClient client = null;
            try
            {
                string formattedPhone = FormatPhoneNumber(phone);

                // Create HttpClientHandler to bypass SSL certificate validation
                var handler = new System.Net.Http.HttpClientHandler();
                handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

                client = new HttpClient(handler);
                client.Timeout = TimeSpan.FromSeconds(30);

                // Add headers
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                var requestBody = new { phone = formattedPhone, otp = otp };
                var json = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] Sending to:https://salamtakapi.salamtakgroup.com/otp1/verifyotp");
                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] Formatted Phone: {formattedPhone}");

                var result = await client.PostAsync("https://salamtakapi.salamtakgroup.com/otp1/verifyotp", content);

                var responseContent = await result.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] Response Status: {result.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] Response Body: {responseContent}");

                if (result.IsSuccessStatusCode)
                {
                    // Find user by phone and set IsVerified = true
                    var user = await _userRepository.GetAsync(u => u.Phone == phone && u.Inactive == false);
                    if (user != null)
                    {
                        user.IsVerified = true;
                        _unitOfWork.Commit();
                        System.Diagnostics.Debug.WriteLine($"[VerifyOTP] User {phone} verified successfully");
                    }

                    response.Data = true;
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    response.Success = false;
                    response.MessageCode = (int)result.StatusCode;
                    response.Message = "Invalid OTP";
                }
            }
            catch (HttpRequestException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] HttpRequestException: {ex.Message}");
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Network error: {ex.InnerException?.Message ?? ex.Message}";
            }
            catch (TaskCanceledException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] TaskCanceledException: {ex.Message}");
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Request timeout while verifying OTP";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VerifyOTP] Exception: {ex.Message}");
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Error: {ex.Message}";
            }
            finally
            {
                client?.Dispose();
            }
            return response;
        }
    }
}
