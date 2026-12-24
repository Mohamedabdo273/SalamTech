using AutoMapper;
using FluentValidation;
using Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Patient;
using SalamTech.DTO.PatientAccount;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Metadata.Edm;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class PatientBLL : BaseBLL, IPatientBLL
    {
        private readonly ILogger<PatientBLL> _logger;
        private readonly IPatientRelationshipTypeBLL patientRelationshipTypeBLL;
        private IRepository<Patient> _PatientRepository;
        private IRepository<Doctor> _DoctorRepository;

        private IRepository<PatientMedicalInfo> _patientMedicalInfoRepository;
        private IRepository<User> _userRepository;
        private IRepository<PatientFavoirtDoctor> _patientFavoirtDoctorRepository;
        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private IRepository<PatientEmr> _patientEmrRepository;
        private IRepository<PatientEmrdetail> _patientEmrDetailRepository;
        private IRepository<PatientEmrdocument> _patientEmrdocumentRepository;
        private IRepository<PatientFoodAllergy> _patientFoodAllergyRepository;
        private IRepository<PatientMedicineAllergy> _patientMedicineAllergyRepository;
        private IRepository<PatientAccount> _patientAccountRepository;
        private IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private IRepository<HealthEntity> _healthEntityRepository;
        private IRepository<HealthEntity_Offers> _healthEntity_OffersRepository;
        private IRepository<Invoice> _invoiceRepository;
        private IRepository<InvoiceItems> _invoiceItemRepository;
        private readonly INotificationService _notificationSrv;
        private IRepository<Symptoms> _symptomsRepository;
        private IRepository<PatientSymptoms> _patientSymptomsRepository;
        private IRepository<PatientSymptomDetails> _patientSymptomDetail;
        private IRepository<DoctorResponses> _doctorResponseRepository;

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        IDoctorBLL _doctorBLL;
        private readonly IZohoPatientService _zohoPatientService;
        private readonly IZohoPatientBookingService _zohoBookingService;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public PatientBLL(IRepository<Patient> patientRepository, IRepository<Doctor> doctorrepository, IMapper mapper, IUnitOfWork unitOfWork,
                    IRepository<PatientMedicalInfo> patientMedicalInfoRepository, IRepository<PatientFavoirtDoctor> patientFavoirtDoctorRepository
                    , IRepository<PatientAppointment> patientApointmentRepository, IRepository<PatientEmr> patientEmrRepository
                    , IRepository<PatientEmrdetail> patientEmrDetailRepository, IRepository<PatientAccount> patientAccountRepository, IRepository<PatientEmrdocument> patientEmrdocumentRepository,
                    IRepository<PatientFoodAllergy> patientFoodAllergyRepository, IRepository<PatientMedicineAllergy> patientMedicineAllergyRepository,
                    IDoctorBLL doctorBLL, IRepository<HealthEntity_Offers> healthEntity_OffersRepository, IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository, IRepository<HealthEntity> healthEntityRepository, IRepository<Invoice> invoiceRepository, IRepository<InvoiceItems> invoiceItemRepository, IRepository<Symptoms> symptomsRepository, IRepository<PatientSymptoms> patientSymptomsRepository,
                    IRepository<PatientSymptomDetails> patientSymptomDetailRepository, IRepository<DoctorResponses> doctorResponseRepository,

                    IRepository<User> userRepository, INotificationService notificationSrv, ILogger<PatientBLL> logger, IPatientRelationshipTypeBLL patientRelationshipTypeBLL,
                    IZohoPatientService zohoPatientService = null,
                    IZohoPatientBookingService zohoBookingService = null,
                    IServiceScopeFactory serviceScopeFactory = null
                    ) : base(mapper)
        {
            _DoctorRepository = doctorrepository;
            _PatientRepository = patientRepository;
            _patientMedicalInfoRepository = patientMedicalInfoRepository;
            _patientFavoirtDoctorRepository = patientFavoirtDoctorRepository;
            _patientAppointmentRepository = patientApointmentRepository;
            _patientEmrRepository = patientEmrRepository;
            _patientEmrDetailRepository = patientEmrDetailRepository;
            _patientEmrdocumentRepository = patientEmrdocumentRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _doctorBLL = doctorBLL;
            _patientFoodAllergyRepository = patientFoodAllergyRepository;
            _patientMedicineAllergyRepository = patientMedicineAllergyRepository;
            _patientAccountRepository = patientAccountRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _healthEntityRepository = healthEntityRepository;
            _healthEntity_OffersRepository = healthEntity_OffersRepository;
            _notificationSrv = notificationSrv;
            _userRepository = userRepository;
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _symptomsRepository = symptomsRepository;
            _patientSymptomsRepository = patientSymptomsRepository;
            _patientSymptomDetail = patientSymptomDetailRepository;
            _doctorResponseRepository = doctorResponseRepository;
            _logger = logger;
            this.patientRelationshipTypeBLL = patientRelationshipTypeBLL;
            _zohoPatientService = zohoPatientService;
            _zohoBookingService = zohoBookingService;
            _serviceScopeFactory = serviceScopeFactory;
        }


        public IResponse<PagedResultDto<GetPatientProfileDto>> GetALLPatient(PatienttSearch patienttSearch)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = patienttSearch.MaxResultCount;
            pagedDto.SkipCount = patienttSearch.SkipCount;

            var response = new Response<PagedResultDto<GetPatientProfileDto>>();

            var result = GetPagedList<GetPatientProfileDto, Patient, long>(pagedDto, _PatientRepository, x => x.Id,
                x => x.User.Inactive == false && ((x.FullName.Contains(patienttSearch.Search)) || (x.FullNameAr.Contains(patienttSearch.Search)) || (x.User.Phone.Contains(patienttSearch.Search))) || patienttSearch.Search == null);

            response.Data = result;
            return response;
        }


        /// <summary>
        /// create Patient profile
        /// </summary>
        /// <param name="createProfileDto"></param>
        /// <param name="userId"></param>
        /// <returns>DoctorProfileStatusDto</returns>
        public async Task<IResponse<PatientProfileStatusDto>> CreateProfile(CreateProfileDto createProfileDto, int userId, string imageUrl)
        {
            var response = new Response<PatientProfileStatusDto>();
            var validator = new PatientProfileValidationDto();
            var result = validator.Validate(createProfileDto);
            if (result.IsValid)
            {
                try
                {
                    var patient = _mapper.Map<Patient>(createProfileDto);
                    patient.UserId = userId;
                    patient.Image = imageUrl;
                    patient.FullName = createProfileDto.FirstName + "*" + createProfileDto.MiddelName + "*" + createProfileDto.FamilyName;
                    patient.FullNameAr = createProfileDto.FirstNameAr + "*" + createProfileDto.MiddelNameAr + "*" + createProfileDto.FamilyNameAr;
                    patient.ProfileStatus = 1;
                    patient.Code = "PAT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
                    var outputEntity = await _PatientRepository.AddAsync(patient);
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<PatientProfileStatusDto>(outputEntity.Entity);

                    // Auto-push new patient to Zoho CRM (fire and forget)
                    if (_zohoPatientService != null)
                        _ = Task.Run(() => _zohoPatientService.PushPatientByIdAsync(outputEntity.Entity.Id));

                    var patientFullName = outputEntity.Entity.FullName.Split("*");
                    var patientFullNameAr = outputEntity.Entity.FullNameAr.Split("*");
                    //response.Data.FirstName = patientFullName[0];
                    //response.Data.MiddelName = patientFullName[1];
                    //response.Data.FamilyName = patientFullName[2];
                    //response.Data.FirstNameAr = patientFullNameAr[0];
                    //response.Data.MiddelNameAr = patientFullNameAr[1];
                    //response.Data.FamilyNameAr = patientFullNameAr[2];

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
        /// Get Patient 
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>

        public async Task<IResponse<GetProfileDto>> GetPatient(int userId, string lang)
        {
            var response = new Response<GetProfileDto>();
            try
            {
                var outputEntity = await _PatientRepository.GetAsync(us => us.UserId == userId);
                response.Data = _mapper.Map<GetProfileDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                var patienFullName = outputEntity.FullName.Split(" ");
                var patientFullNameAr = outputEntity.FullNameAr.Split(" ");
                if (patienFullName.Length > 0)
                    response.Data.FirstName = patienFullName[0];
                if (patienFullName.Length > 1)
                    response.Data.MiddelName = patienFullName[1];
                if (patienFullName.Length > 2)
                    response.Data.FamilyName = patienFullName[2];
                if (patientFullNameAr.Length > 0)
                    response.Data.FirstNameAr = patientFullNameAr[0];
                if (patientFullNameAr.Length > 1)
                    response.Data.MiddelNameAr = patientFullNameAr[1];
                if (patientFullNameAr.Length > 2)
                    response.Data.FamilyNameAr = patientFullNameAr[2];
                response.Success = true;
                response.MessageCode = 200;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;

        }

        public async Task<IResponse<GetDoctorId>> GetDoctorId(int userId, string lang)
        {
            var response = new Response<GetDoctorId>();
            try
            {
                var outputEntity = await _DoctorRepository.GetAsync(us => us.UserId == userId);
                response.Data = _mapper.Map<GetDoctorId>(outputEntity, opts => opts.Items["Lang"] = lang);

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
        /// CreatePatientMedicallInfo
        /// </summary>
        /// <param name="createPatientMedicallInfoDto"></param>
        /// <param name="userId"></param>
        /// <returns>DoctorProfileStatusDto</returns>
        public async Task<IResponse<GetPatientMedicalInfoDto>> CreatePatientMedicallInfo(CreatePatientMedicallInfoDto createPatientMedicallInfoDto, int userId, string lang)
        {
            var response = new Response<GetPatientMedicalInfoDto>();
            var validator = new PatientMediacalInfoValidation();
            var result = validator.Validate(createPatientMedicallInfoDto);
            if (result.IsValid)
            {
                try
                {
                    var patient = await _PatientRepository.GetAsync(pa => pa.UserId == userId);
                    if (patient != null)
                    {
                        //patientMedicalInfo = _mapper.Map(updatePatientMedicalInfo, patientMedicalInfo);

                        var patientMedicalInfo = _patientMedicalInfoRepository.Where(a => a.PatientId == patient.Id).FirstOrDefault();
                        patientMedicalInfo = _mapper.Map(createPatientMedicallInfoDto, patientMedicalInfo);
                        patient.ProfileStatus = 3;
                        if (createPatientMedicallInfoDto.PatientFoodAllergiesDto != null)
                        {
                            for (int i = 0; i < createPatientMedicallInfoDto.PatientFoodAllergiesDto.Count; i++)
                            {
                                PatientFoodAllergy patientFood = new PatientFoodAllergy();
                                patientFood.FoodAllergiesId = createPatientMedicallInfoDto.PatientFoodAllergiesDto[i];
                                patient.PatientFoodAllergies.Add(patientFood);

                            }
                        }
                        if (createPatientMedicallInfoDto.PatientMedicineAllergiesDto != null)
                        {
                            for (int i = 0; i < createPatientMedicallInfoDto.PatientMedicineAllergiesDto.Count; i++)
                            {
                                PatientMedicineAllergy patientMedicineAllergy = new PatientMedicineAllergy();
                                patientMedicineAllergy.MedicineAllergiesId = createPatientMedicallInfoDto.PatientMedicineAllergiesDto[i];
                                patient.PatientMedicineAllergies.Add(patientMedicineAllergy);

                            }
                        }
                        // patient.PatientMedicalInfos.Add(patientMedicalIn);
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetPatientMedicalInfoDto>(patient.PatientMedicalInfos.FirstOrDefault(), opts => opts.Items["Lang"] = lang);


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



        public async Task<IResponse<GetProfileDto>> UpdatePatientProfile(UpdatePatientProfileDto updatePatientProfileDto, int userId)
        {


            var response = new Response<GetProfileDto>();
            var validator = new PatientUpdateProfileValidationDto();
            var result = validator.Validate(updatePatientProfileDto);
            if (result.IsValid)
            {
                try
                {
                    var patient = await _PatientRepository.GetAsync(doc => doc.UserId == userId);
                    patient = _mapper.Map(updatePatientProfileDto, patient);
                    patient.FullName = updatePatientProfileDto.FirstName + "*" + updatePatientProfileDto.MiddelName + "*" + updatePatientProfileDto.FamilyName;
                    patient.FullNameAr = updatePatientProfileDto.FirstNameAr + "*" + updatePatientProfileDto.MiddelNameAr + "*" + updatePatientProfileDto.FamilyNameAr;

                    _unitOfWork.Commit();
                    var data = _mapper.Map<GetProfileDto>(patient);
                    data.FirstName = updatePatientProfileDto.FirstName;
                    data.MiddelName = updatePatientProfileDto.MiddelName;
                    data.FamilyName = updatePatientProfileDto.FamilyName;
                    data.FirstNameAr = updatePatientProfileDto.FirstNameAr;
                    data.MiddelNameAr = updatePatientProfileDto.MiddelNameAr;
                    data.FamilyNameAr = updatePatientProfileDto.FamilyNameAr;
                    response.Data = data;


                    //response.Data = _mapper.Map<GetProfileDto>(patient);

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

        public async Task<IResponse<GetPatientMedicalInfoDto>> UpdatePatientMedicalInfo(UpdatePatientMedicalInfo updatePatientMedicalInfo, string UserID)
        {
            int userID = Convert.ToInt32(UserID);
            var response = new Response<GetPatientMedicalInfoDto>();
            var validator = new PatientUpdateMedicalInfoValidationDto();
            var result = validator.Validate(updatePatientMedicalInfo);
            if (result.IsValid)
            {
                try
                {
                    var patient = _PatientRepository.GetAll().Where(a => a.UserId == userID).FirstOrDefault();
                    var patientMedicalInfo = await _patientMedicalInfoRepository.GetByIdAsync(updatePatientMedicalInfo.Id);
                    //if (updatePatientMedicalInfo.Weight == null)
                    //{
                    //    updatePatientMedicalInfo.Weight = patientMedicalInfo.Weight;
                    //}
                    patientMedicalInfo = _mapper.Map(updatePatientMedicalInfo, patientMedicalInfo);
                    //  patientMedicalInfo.PatientId = updatePatientMedicalInfo.Id;
                    //  patientMedicalInfo.Patient = _PatientRepository.Where(a => a.Id == updatePatientMedicalInfo.Id).Include(a => a.PatientFoodAllergies).Include(a => a.PatientMedicineAllergies) .FirstOrDefault();
                    List<PatientFoodAllergy> listPatientFoodAllergy = new List<PatientFoodAllergy>();

                    if (updatePatientMedicalInfo.PatientFoodAllergiesDto != null)
                    {
                        for (int i = 0; i < updatePatientMedicalInfo.PatientFoodAllergiesDto.Count; i++)
                        {
                            PatientFoodAllergy patientFood = new PatientFoodAllergy();
                            patientFood.FoodAllergiesId = updatePatientMedicalInfo.PatientFoodAllergiesDto[i];
                            patientFood.Patient = patientMedicalInfo.PatientId;
                            listPatientFoodAllergy.Add(patientFood);
                        }
                    }
                    List<PatientMedicineAllergy> listPatientMedicineAllergy = new List<PatientMedicineAllergy>();
                    if (updatePatientMedicalInfo.PatientMedicineAllergiesDto != null)
                    {
                        for (int i = 0; i < updatePatientMedicalInfo.PatientMedicineAllergiesDto.Count; i++)
                        {
                            PatientMedicineAllergy patientMedicineAllergy = new PatientMedicineAllergy();
                            patientMedicineAllergy.MedicineAllergiesId = updatePatientMedicalInfo.PatientMedicineAllergiesDto[i];
                            patientMedicineAllergy.PatientId = patientMedicalInfo.PatientId;
                            listPatientMedicineAllergy.Add(patientMedicineAllergy);

                        }
                    }
                    _patientFoodAllergyRepository.UpdateCrossTable(listPatientFoodAllergy, p => p.Patient == patientMedicalInfo.PatientId, "PatientFoodAllergies");
                    _patientMedicineAllergyRepository.UpdateCrossTable(listPatientMedicineAllergy, p => p.PatientId == patientMedicalInfo.PatientId, "PatientMedicineAllergies");
                    if (patient != null)
                        patient.ProfileStatus = 3;
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<GetPatientMedicalInfoDto>(patientMedicalInfo, opts => opts.Items["Lang"] = "en");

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

        public async Task<IResponse<GetPatientMedicalInfoDto>> GetPatientMedicalInfo(int userId, string lang, bool IsPatientID = false)
        {

            int patientId = 0;
            if (IsPatientID)
            {
                patientId = userId;
            }
            else
            {
                patientId = GetPatientIdByUSerId(userId);
            }
            var response = new Response<GetPatientMedicalInfoDto>();
            try
            {
                var outputEntity = await _patientMedicalInfoRepository.GetAsync(us => us.PatientId == patientId);
                response.Data = _mapper.Map<GetPatientMedicalInfoDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                //if (outputEntity.Patient.PatientFoodAllergies != null)
                //{
                //    response.Data.PatientFoodAllergiesDto = new List<int>();
                //    for (int i = 0; i < outputEntity.Patient.PatientFoodAllergies.Count; i++)
                //    {
                //        response.Data.PatientFoodAllergiesDto.Add(outputEntity.Patient.PatientFoodAllergies.ElementAt(i).FoodAllergiesId);
                //    }
                //}
                //if (outputEntity.Patient.PatientMedicineAllergies != null)
                //{
                //    response.Data.PatientMedicineAllergiesDto = new List<int>();
                //    for (int i = 0; i < outputEntity.Patient.PatientMedicineAllergies.Count; i++)
                //    {
                //        response.Data.PatientMedicineAllergiesDto.Add(outputEntity.Patient.PatientMedicineAllergies.ElementAt(i).MedicineAllergiesId);
                //    }
                //}
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }



        //public async Task<IResponse<OperationStatues>> CreatePatientFavoirtDoctor(CreatePatientFavoirtDoctorDto createPatientFavoirtDoctorDto, int userId)
        //{
        //    var validator = new PatientFavoritDoctorValidation();
        //    var result = validator.Validate(createPatientFavoirtDoctorDto);
        //    var response = new Response<OperationStatues>();

        //    if (result.IsValid)
        //    {
        //        try
        //        {
        //            var patient = await _PatientRepository.GetAsync(pat => pat.UserId == userId);
        //            if (patient != null)
        //            {

        //                var exist = _patientFavoirtDoctorRepository.Where(a => a.DoctorId == createPatientFavoirtDoctorDto.DoctorId && a.PatientId== patient.Id);
        //                if (exist != null && exist.Count() > 0)
        //                {
        //                    var patientFavoriteDoctor = _mapper.Map<PatientFavoirtDoctor>(createPatientFavoirtDoctorDto);

        //                    var outputEntity = await _patientFavoirtDoctorRepository.AddAsync(patientFavoriteDoctor);
        //                    outputEntity.Entity.PatientId = patient.Id;
        //                    outputEntity.Entity.StatusId = 1;
        //                    _unitOfWork.Commit();
        //                    // response.Data = _mapper.Map<OperationStatues>(patientFavoriteDoctor);
        //                    response.Success = true;
        //                }
        //                else
        //                {
        //                    response.Success = true;
        //                }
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
        //    return response;

        //}
        public int GetPatientIdByUSerId(int userId)
        {
            var pat = _PatientRepository.Get(pat => pat.UserId == userId);
            if (pat == null)
                return 0;
            else
                return pat.Id;
        }

        private int GetpatientAgeByBirthday(DateTime birthday)
        {

            return (DateTime.Now.Year - birthday.Year);

        }

        public async Task<IResponse<GetPatientDetails>> GetPatientDetails(int appointmentId, string lang)
        {
            var response = new Response<GetPatientDetails>();
            try
            {
                var outputEntityList = _patientAppointmentRepository
    .Where(ga => ga.Id == appointmentId)
    .Include(pa => pa.Patient)
        .ThenInclude(p => p.City)
    .Include(pa => pa.Patient)
        .ThenInclude(p => p.Area)
    .FirstOrDefault();

                if (outputEntityList?.Patient == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Appointment not found";
                    return response;
                }

                var mapperOutput = _mapper.Map<GetPatientDetails>(outputEntityList, opts => opts.Items["Lang"] = lang);
                mapperOutput.PatientAge = GetpatientAgeByBirthday(outputEntityList.Patient.Birthdate);

                // Map address details
                mapperOutput.CityName = lang?.ToLower() == "ar" ? outputEntityList.Patient.City?.NameAr : outputEntityList.Patient.City?.Name;
                mapperOutput.AreaName = lang?.ToLower() == "ar" ? outputEntityList.Patient.Area?.NameAr : outputEntityList.Patient.Area?.Name;
                mapperOutput.BlockNo = outputEntityList.Patient.BlockNo;
                mapperOutput.FloorNo = outputEntityList.Patient.FloorNo?.ToString();
                
                var outputEntity = await _patientMedicalInfoRepository.GetAsync(us => us.PatientId == outputEntityList.PatientId);
                if (outputEntity != null)
                {
                    mapperOutput.getPatientMedicalInfoDto = _mapper.Map<GetPatientMedicalInfoDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                }

                response.Data = mapperOutput;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;


        }

        #region Patient Emr
        public async Task<IResponse<GetPatientEmrDto>> CreatePatientEmr(CreatePatientEmr createpatientEmr)
        {
            var response = new Response<GetPatientEmrDto>();


            try
            {
                //var existEntity = await _patientEmrRepository.GetAsync(ap => ap.AppointmentId == createpatientEmr.AppointmentId);
                //if (existEntity != null)
                //{
                //    existEntity.Instructions = createpatientEmr.Instructions;
                //    _unitOfWork.Commit();

                //    _unitOfWork.Commit();
                //    response.Data = _mapper.Map<GetPatientEmrDto>(existEntity);
                //}
                //else
                //{
                var patientEmr = _mapper.Map<PatientEmr>(createpatientEmr);
                var outputEntity = await _patientEmrRepository.AddAsync(patientEmr);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetPatientEmrDto>(outputEntity.Entity);
                //}

                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;

            }
            return response;



        }

        public async Task<IResponse<List<GetPatientEmrDetailsDto>>> GetPatientEmrDetails(int appointmentId)
        {
            var response = new Response<List<GetPatientEmrDetailsDto>>();
            try
            {
                var outputEntityList = _patientEmrRepository.GetAll().Where(o => o.AppointmentId == appointmentId);
                var mapperOutput = _mapper.Map<List<GetPatientEmrDetailsDto>>(outputEntityList);
                response.Data = mapperOutput;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;


        }

        public async Task<IResponse<OperationStatues>> DeletePatientDocumentEmr(int documentId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _patientEmrdocumentRepository.GetByIdAsync(documentId);
                _patientEmrdocumentRepository.Delete(outputEntity);
                _unitOfWork.Commit();
                response.Success = true;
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

        public async Task<IResponse<GetPatientEmrDetailDto>> CreatePatientEmrDetails(CreatePatientEmrDetailsDto createPatientEmrDetailsDto)
        {
            var validator = new PatientEmrDetailsValidation();
            var result = validator.Validate(createPatientEmrDetailsDto);
            var response = new Response<GetPatientEmrDetailDto>();
            if (result.IsValid)
            {
                try
                {
                    var patientEmrDetails = _mapper.Map<PatientEmrdetail>(createPatientEmrDetailsDto);
                    var patientEmrEntity = await _patientEmrRepository.GetAsync(sa => sa.AppointmentId == createPatientEmrDetailsDto.AppointmentId);
                    if (patientEmrEntity != null)
                    {
                        patientEmrDetails.PatientEmrid = patientEmrEntity.Id;
                        var outputEntity = await _patientEmrDetailRepository.AddAsync(patientEmrDetails);
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetPatientEmrDetailDto>(outputEntity.Entity);
                    }
                    else
                    {
                        patientEmrEntity = new PatientEmr();
                        patientEmrEntity.AppointmentId = createPatientEmrDetailsDto.AppointmentId;
                        patientEmrEntity.PatientEmrdetails.Add(patientEmrDetails);
                        var outputEntity = await _patientEmrRepository.AddAsync(patientEmrEntity);
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<GetPatientEmrDetailDto>(outputEntity.Entity);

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

        public async Task<IResponse<GetPatientEmrDocumentDto>> CreatePatientEmrDocumentDto(CreatePatientEmrDocumentDto createPatientEmrDocumentDto, string documentUrl)
        {
            //var validator = new PatientEmrDocumentValidation();
            //var result = validator.Validate(createPatientEmrDocumentDto);
            var response = new Response<GetPatientEmrDocumentDto>();
            //if (result.IsValid)
            //{

            try
            {

                var patientEmrDocument = _mapper.Map<PatientEmrdocument>(createPatientEmrDocumentDto);
                patientEmrDocument.DocumentUrl = documentUrl;
                var patientEmrEntity = await _patientEmrRepository.GetAsync(sa => sa.AppointmentId == createPatientEmrDocumentDto.AppointmentId);
                if (patientEmrEntity != null)
                {
                    patientEmrDocument.PatientEmrid = patientEmrEntity.Id;
                    var outputEntity = await _patientEmrdocumentRepository.AddAsync(patientEmrDocument);
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<GetPatientEmrDocumentDto>(outputEntity.Entity);
                }
                else
                {
                    patientEmrEntity = new PatientEmr();
                    patientEmrEntity.AppointmentId = createPatientEmrDocumentDto.AppointmentId;
                    patientEmrEntity.PatientEmrdocuments.Add(patientEmrDocument);
                    var outputEntity = await _patientEmrRepository.AddAsync(patientEmrEntity);
                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<GetPatientEmrDocumentDto>(outputEntity.Entity);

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
            //else
            //{
            //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //    response.Success = false;
            //    response.MessageCode = 400;
            //    response.Message = errorMessages;
            //}
            return response;
        }

        public async Task<IResponse<OperationStatues>> DeletePatientEmrDetails(int patientEmrDetailsId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _patientEmrDetailRepository.GetByIdAsync(patientEmrDetailsId);
                _patientEmrDetailRepository.Delete(outputEntity);
                _unitOfWork.Commit();
                response.Success = true;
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

        static string ComputeSha256Hash(string rawData)
        {
            // Create a SHA256   
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }



        public async Task<IResponse<GetBookingInformationDetails>> CreatePatientAppointment(CreatePatientAppointmentDto patientAppointmentDto, int userId, string lang)
        {
            var response = new Response<GetBookingInformationDetails>();
            try
            {

                var patient = await _PatientRepository.GetAsync(pa => pa.UserId == userId);
                if (patient != null)
                {
                    // Convert to local timezone (UTC+2 for Egypt)
                    var localTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Egypt Standard Time");
                    var serverNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, localTimeZone);
                    var appointmentLocalTime = patientAppointmentDto.AppointmentDate.Kind == DateTimeKind.Utc
                        ? TimeZoneInfo.ConvertTimeFromUtc(patientAppointmentDto.AppointmentDate, localTimeZone)
                        : patientAppointmentDto.AppointmentDate;

                    // Validate appointment date
                    if (appointmentLocalTime.Date < serverNow.Date)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 206;
                        response.Message = lang == "en"
                            ? $"Cannot book appointments for past dates: {appointmentLocalTime:dd-MM-yyyy}"
                            : $"لا يمكن حجز موعد في تاريخ سابق: {appointmentLocalTime:dd-MM-yyyy}";
                        return response;
                    }
                    // Validate DoctorWorkingDayTimeId exists and belongs to the doctor before insert to avoid FK errors
                    if (!patientAppointmentDto.DoctorWorkingDayTimeId.HasValue || patientAppointmentDto.DoctorWorkingDayTimeId.Value <= 0)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = lang == "en" ? "Time slot is required" : "يجب اختيار وقت الموعد";
                        return response;
                    }

                    var selectedSlot = _doctorWorkingDayTimeRepository.Where(a => a.Id == patientAppointmentDto.DoctorWorkingDayTimeId.Value)
                        .Include(a => a.DoctorWorkingDay.HealthEntityDoctor)
                        .Include(a => a.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType)
                        .FirstOrDefault();
                    if (selectedSlot == null)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 404;
                        response.Message = lang == "en" ? "Selected time slot not found" : "وقت الموعد المختار غير موجود";
                        return response;
                    }
                    if (selectedSlot.DoctorWorkingDay?.HealthEntityDoctor?.DoctorId != patientAppointmentDto.DoctorId)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = lang == "en" ? "Time slot does not belong to this doctor" : "الوقت المختار لا يخص هذا الطبيب";
                        return response;
                    }
                    if (selectedSlot.DoctorWorkingDay?.DoctorMedicalExaminationType?.MedicalExaminationType == null)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = lang == "en"
                            ? "This time slot is not configured with a medical examination type. Please contact support."
                            : "وقت الموعد المختار غير مرتبط بنوع كشف. برجاء التواصل مع الدعم الفني";
                        return response;
                    }
                    if (selectedSlot.DoctorWorkingDay?.HealthEntityDoctor?.HealthEntity == null)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 400;
                        response.Message = lang == "en"
                            ? "This time slot is not linked to a clinic. Please contact support."
                            : "وقت الموعد المختار غير مرتبط بعيادة. برجاء التواصل مع الدعم الفني";
                        return response;
                    }

                    // Validate appointment time for current date
                    if (appointmentLocalTime.Date == serverNow.Date &&
                        appointmentLocalTime.TimeOfDay <= serverNow.TimeOfDay)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 207;
                        response.Message = lang == "en"
                            ? $"Cannot book an appointment for a time that has already passed. Current time is {serverNow:hh}:{serverNow:mm} {(serverNow.Hour < 12 ? "AM" : "PM")}"
                            : $"لا يمكن حجز موعد في وقت سابق للوقت الحالي. الوقت الحالي هو {serverNow:hh}:{serverNow:mm} {(serverNow.Hour < 12 ? "ص" : "م")}";
                        return response;
                    }
                    if (patientAppointmentDto.IsBookingForAnotherPatient)
                    {
                        if (string.IsNullOrEmpty(patientAppointmentDto.AnotherPatientFullName)
                            )
                        {
                            _unitOfWork.Dispose();
                            response.Success = false;
                            response.MessageCode = 400;
                            response.Message = "Another patient name is required";
                            return response;
                        }

                        if (!patientAppointmentDto.RelationshipTypeId.HasValue || patientAppointmentDto.RelationshipTypeId.Value <= 0)
                        {
                            _unitOfWork.Dispose();
                            response.Success = false;
                            response.MessageCode = 400;
                            response.Message = lang == "en" ? "Relationship type is required" : "يجب اختيار صلة القرابة";
                            return response;
                        }

                        var relationshipTypeExists = (await this.patientRelationshipTypeBLL.GetById(patientAppointmentDto.RelationshipTypeId.Value))?.Data != null;
                        if (!relationshipTypeExists)
                        {
                            _unitOfWork.Dispose();
                            response.Success = false;
                            response.MessageCode = 400;
                            response.Message = lang == "en" ? "Relationship type not found" : "صلة القرابة غير موجودة";
                            return response;
                        }
                    }
                    var exist = _patientAppointmentRepository.Where(a => a.DoctorWorkingDayTimeId == patientAppointmentDto.DoctorWorkingDayTimeId
                           && a.AppointmentDate == patientAppointmentDto.AppointmentDate && a.IsCancel == false);
                    if (exist.Any())
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 208;
                        response.Message = "Already Booked";

                        return response;

                    }
                    var patientAppointment = _mapper.Map<PatientAppointment>(patientAppointmentDto);
                    patientAppointment.PatientId = patient.Id;
                    patientAppointment.Code = "APPT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
                    patientAppointment.IsBookingForAnotherPatient = patientAppointmentDto.IsBookingForAnotherPatient ? true : (bool?)null;

                    if (patientAppointmentDto.IsBookingForAnotherPatient)
                    {
                        patientAppointment.RelationshipTypeId = patientAppointmentDto.RelationshipTypeId;
                        patientAppointment.AnotherPatientFullName = patientAppointmentDto.AnotherPatientFullName;
                    }
                    else
                    {
                        patientAppointment.RelationshipTypeId = null;
                        patientAppointment.AnotherPatientFullName = null;
                        patientAppointment.AnotherPatientPhone = null;
                    }
                    if (patientAppointmentDto.IsBook)
                    {
                        var outputEntity = await _patientAppointmentRepository.AddAsync(patientAppointment);
                        patientAppointment.IsCancel = false;
                        patientAppointment.IsCompleted = false;
                        patientAppointment.IsNoShow = false;


                        var offer = patientAppointmentDto.HealthEntity_OffersID.HasValue && patientAppointmentDto.HealthEntity_OffersID.Value > 0
                            ? _healthEntity_OffersRepository.GetById(patientAppointmentDto.HealthEntity_OffersID.Value)
                            : null;
                        if (offer != null)
                        {
                            patientAppointment.Fees = offer.PriceAfter;
                            patientAppointment.MedicalExaminationTypeID = 1;
                        }
                        else
                        {
                            patientAppointment.Fees = selectedSlot.Fees;
                            patientAppointment.MedicalExaminationTypeID = selectedSlot.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                        }
                        var rowdata = "sassasaas==" + patientAppointmentDto.Fawryrefnum + "sasasasa" +
                         patientAppointment.Fees.ToString("0.00") + "ssaassasasasasasa";
                        patientAppointment.FawrySign = ComputeSha256Hash(rowdata);
                        _unitOfWork.Commit();
                        var currentAppointment = _patientAppointmentRepository.Where(s => s.Id == outputEntity.Entity.Id).Include(a => a.Doctor).Include(a => a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType).FirstOrDefault();
                        var Appointment = _mapper.Map<GetBookingInformationDetails>(currentAppointment);
                        var doc = _DoctorRepository.Where(a => a.Id == currentAppointment.DoctorId)
                            .Include(d => d.User)
                            .Include(d => d.Specialist)
                            .Include(d => d.SeniorityLevel)
                            .FirstOrDefault();
                        Appointment.MedicalExaminationTypeName =
                           lang == "en" ? patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name
                           : patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                        var doctorDto = _mapper.Map<GetDoctorDto>(doc);
                        // Set doctor name based on language
                        doctorDto.FullName = lang == "en" ? doc.FullName?.Replace("*", " ") : doc.FullNameAr?.Replace("*", " ") ?? doc.FullName?.Replace("*", " ");
                        // Set specialization based on language if available
                        if (doc.Specialist != null)
                        {
                            doctorDto.SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr;
                        }
                        // Set seniority level based on language if available
                        if (doc.SeniorityLevel != null)
                        {
                            doctorDto.SeniorityLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr;
                        }
                        Appointment.doctorDto = doctorDto;
                        Appointment.DoctorWorkingDayTimeId = patientAppointmentDto.DoctorWorkingDayTimeId;
                        Appointment.IsBook = patientAppointmentDto.IsBook;
                        Appointment.Fees = patientAppointment.DoctorWorkingDayTime.Fees;
                        var clinic = patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
                        var relationshipTypeName = "";
                        if (patientAppointment.RelationshipTypeId.HasValue)
                        {
                            var relationshipType = await this.patientRelationshipTypeBLL.GetById(patientAppointment.RelationshipTypeId.Value);
                            if (relationshipType != null)
                            {
                                relationshipTypeName = lang == "en" ? relationshipType.Data.Name : relationshipType.Data.NameAr;
                            }
                            else
                            {
                                relationshipTypeName = patientAppointment.RelationshipTypeId.ToString();
                            }
                        }
                        Appointment.Clinic = _mapper.Map<GetDoctorClinicDto>(clinic);
                        string title = "حجز موعد";
                        var fcm = doc?.User?.FCM;
                        if (fcm != null && fcm.Length > 10)
                        {
                            StringBuilder body = new StringBuilder();
                            if (lang == "en")
                            {
                                body.Append("New appointment ");
                                body.Append(patientAppointment.IsBookingForAnotherPatient == true ? "booked for another person" : "booked");
                                body.AppendLine();
                                body.Append("Patient: ");
                                body.Append(patientAppointment.IsBookingForAnotherPatient == true ? 
                                    $"{patientAppointment.AnotherPatientFullName} (Booked by: {patientAppointment.Patient.FullName})" : 
                                    patientAppointment.Patient.FullName);
                                body.AppendLine();
                                if (patientAppointment.IsBookingForAnotherPatient == true && patientAppointment.RelationshipTypeId.HasValue)
                                {
                                    body.Append("Relationship: ");
                                    // You might want to get the relationship type name from the database
                                    body.Append(relationshipTypeName);
                                    body.AppendLine();
                                }
                                body.Append("Appointment Date: ");
                                body.Append(patientAppointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                            }
                            else
                            {
                                body.Append(patientAppointment.IsBookingForAnotherPatient == true ? 
                                    "تم حجز موعد لشخص آخر" : "تم حجز موعد");
                                body.AppendLine();
                                body.Append("المريض : ");
                                body.Append(patientAppointment.IsBookingForAnotherPatient == true ? 
                                    $"{patientAppointment.AnotherPatientFullName} (تم الحجز بواسطة: {patientAppointment.Patient.FullNameAr})" : 
                                    patientAppointment.Patient.FullNameAr);
                                body.AppendLine();
                                if (patientAppointment.IsBookingForAnotherPatient == true && patientAppointment.RelationshipTypeId.HasValue)
                                {
                                    body.Append("صلة القرابة: ");
                                    // You might want to get the relationship type name from the database
                                    body.Append(relationshipTypeName);
                                    body.AppendLine();
                                }
                                body.Append("تاريخ الموعد : ");
                                body.Append(patientAppointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                            }
                            body.AppendLine();

                            await _notificationSrv.Sendreminder(
                                lang == "en" ? "New Appointment" : "حجز موعد جديد", 
                                body.ToString(), 
                                fcm, 
                                doc.User.Id
                            );

                        }
                        else
                        {
                            _logger?.LogWarning("Doctor FCM is missing. DoctorId={DoctorId}, UserId={UserId}", doc?.Id, doc?.User?.Id);
                        }
                        var Patfcm = patient.User.FCM;
                        if (Patfcm != null && Patfcm.Length > 10)
                        {
                            var he = patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
                            
                            // Build address based on language
                            string address;
                            if (lang == "en")
                            {
                                address = (he.City?.Name ?? "") + " - " + (he.Area?.Name ?? "") + "- ";
                                if (!string.IsNullOrEmpty(he.Address))
                                    address += "Address: " + he.Address + " ";
                                if (!string.IsNullOrEmpty(he.Street))
                                    address += "Street: " + he.Street + " ";
                                if (!string.IsNullOrEmpty(he.BlockNo))
                                    address += "Block: " + he.BlockNo + " ";
                                if (he.FloorNo.HasValue)
                                    address += "Floor: " + he.FloorNo.Value + " ";
                                if (!string.IsNullOrEmpty(he.ApartmentNo))
                                    address += "Apartment: " + he.ApartmentNo + " ";
                            }
                            else
                            {
                                address = (he.City?.NameAr ?? "") + " - " + (he.Area?.NameAr ?? "") + "- ";
                                if (!string.IsNullOrEmpty(he.Address))
                                    address += "العنوان: " + he.Address + " ";
                                if (!string.IsNullOrEmpty(he.Street))
                                    address += "الشارع " + he.Street + " ";
                                if (!string.IsNullOrEmpty(he.BlockNo))
                                    address += "رقم البلوك " + he.BlockNo + " ";
                                if (he.FloorNo.HasValue)
                                    address += "رقم الدور " + he.FloorNo.Value + " ";
                                if (!string.IsNullOrEmpty(he.ApartmentNo))
                                    address += "رقم الشقة " + he.ApartmentNo + " ";
                            }

                            StringBuilder Patbody = new StringBuilder();
                            if (lang == "en")
                            {
                                Patbody.Append(patientAppointment.IsBookingForAnotherPatient == true ? 
                                    "You have booked an appointment for someone else" : 
                                    "Your appointment has been booked");
                                Patbody.Append(" with Dr. ");
                                Patbody.Append(patientAppointment.Doctor.FullName?.Replace("*", " ") ?? string.Empty);
                                Patbody.AppendLine();
                                if (patientAppointment.IsBookingForAnotherPatient == true)
                                {
                                    Patbody.Append("Patient: ");
                                    Patbody.Append(patientAppointment.AnotherPatientFullName);
                                    Patbody.AppendLine();
                                    if (patientAppointment.RelationshipTypeId.HasValue)
                                    {
                                        Patbody.Append("Relationship: ");
                                        // You might want to get the relationship type name from the database
                                        Patbody.Append(relationshipTypeName);
                                        Patbody.AppendLine();
                                    }
                                }
                                Patbody.Append("Appointment Date: ");
                                Patbody.Append(patientAppointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                                Patbody.AppendLine();
                                Patbody.Append("Location: ");
                            }
                            else
                            {
                                Patbody.Append(patientAppointment.IsBookingForAnotherPatient == true ? 
                                    "لقد قمت بحجز موعد لشخص آخر مع د/ " : 
                                    "تم حجز موعد مع د/ ");
                                Patbody.Append(patientAppointment.Doctor.FullNameAr?.Replace("*", " ") ?? string.Empty);
                                Patbody.AppendLine();
                                if (patientAppointment.IsBookingForAnotherPatient == true)
                                {
                                    Patbody.Append("اسم المريض: ");
                                    Patbody.Append(patientAppointment.AnotherPatientFullName);
                                    Patbody.AppendLine();
                                    if (patientAppointment.RelationshipTypeId.HasValue)
                                    {
                                        Patbody.Append("صلة القرابة: ");
                                        // You might want to get the relationship type name from the database
                                        Patbody.Append(relationshipTypeName);
                                        Patbody.AppendLine();
                                    }
                                }
                                Patbody.Append("تاريخ الموعد : ");
                                Patbody.Append(patientAppointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                                Patbody.AppendLine();
                                Patbody.Append("العنوان: ");
                            }
                            Patbody.Append(address);
                            Patbody.AppendLine();

                            await _notificationSrv.Sendreminder(
                                lang == "en" ? "Appointment Booked" : "تم حجز الموعد", 
                                Patbody.ToString(), 
                                Patfcm, 
                                patient.User.Id
                            );
                        }
                        response.Data = Appointment;
                        response.Success = true;

                        // Auto-push new appointment to Zoho CRM CustomModule12 (fire and forget)
                        if (_zohoPatientService != null)
                        {
                            var apptId = outputEntity.Entity.Id;
                            _ = Task.Run(() => _zohoBookingService.PushAppointmentByIdAsync(apptId));
                        }

                    }
                    else
                    {


                        GetBookingInformationDetails det = new GetBookingInformationDetails();
                        det.AppointmentDate = patientAppointmentDto.AppointmentDate.ToString("dd-MM-yyyy HH:mm:ss");
                        var doctor = _DoctorRepository.Where(d => d.Id == patientAppointmentDto.DoctorId)
                            .Include(d => d.Specialist)
                            .Include(d => d.SeniorityLevel)
                            .FirstOrDefault();
                        det.DoctorName = doctor.FullName.Replace('*', ' ');
                        det.PatientName = patient.FullName.Replace('*', ' ');
                        det.PatientNumber = patient?.User?.Phone ?? string.Empty;
                        var offerForDetails = patientAppointmentDto.HealthEntity_OffersID.HasValue && patientAppointmentDto.HealthEntity_OffersID.Value > 0
                            ? _healthEntity_OffersRepository.GetById(patientAppointmentDto.HealthEntity_OffersID.Value)
                            : null;
                        if (offerForDetails != null)
                        {
                            det.Fees = offerForDetails.PriceAfter;

                        }
                        else
                        {
                            var schedule = _doctorWorkingDayTimeRepository.Where(a => a.Id == patientAppointmentDto.DoctorWorkingDayTimeId).FirstOrDefault();
                            if (schedule != null)
                            {
                                det.Fees = schedule.Fees;
                            }
                        }
                        var doctorDto = _mapper.Map<GetDoctorDto>(doctor);
                        // Set doctor name based on language
                        doctorDto.FullName = lang == "en" ? doctor.FullName?.Replace("*", " ") : doctor.FullNameAr?.Replace("*", " ") ?? doctor.FullName?.Replace("*", " ");
                        // Set specialization based on language if available
                        if (doctor.Specialist != null)
                        {
                            doctorDto.SpecialistName = lang == "en" ? doctor.Specialist.Name : doctor.Specialist.NameAr;
                        }
                        // Set seniority level based on language if available
                        if (doctor.SeniorityLevel != null)
                        {
                            doctorDto.SeniorityLevelName = lang == "en" ? doctor.SeniorityLevel.Name : doctor.SeniorityLevel.NameAr;
                        }
                        det.doctorDto = doctorDto;
                        var dt = _doctorWorkingDayTimeRepository.Where(a => a.Id == patientAppointmentDto.DoctorWorkingDayTimeId)
                               .Include(a => a.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType)
                               .Include(a => a.DoctorWorkingDay.HealthEntityDoctor.HealthEntity)
                               .FirstOrDefault();

                        // Add null checks for MedicalExaminationType
                        var medicalExaminationType = dt?.DoctorWorkingDay?.DoctorMedicalExaminationType?.MedicalExaminationType;
                        if (medicalExaminationType != null)
                        {
                            det.MedicalExaminationTypeName = lang == "en"
                                ? medicalExaminationType.Name
                                : medicalExaminationType.NameAr;
                            det.MedicalExaminationTypeId = medicalExaminationType.Id;
                        }
                        else
                        {
                            det.MedicalExaminationTypeName = lang == "en" ? "Not Specified" : "غير محدد";
                            det.MedicalExaminationTypeId = 0; // Using 0 as default value instead of null
                        }

                        det.DoctorWorkingDayTimeId = patientAppointmentDto.DoctorWorkingDayTimeId;
                        det.IsBook = patientAppointmentDto.IsBook;

                        // Add null checks for clinic
                        var clinic = dt?.DoctorWorkingDay?.HealthEntityDoctor?.HealthEntity;
                        if (clinic == null)
                        {
                            // Log warning if logger is available
                            _logger?.LogWarning("Clinic information is missing for the appointment");
                        }

                        det.Clinic = _mapper.Map<GetDoctorClinicDto>(clinic);

                        response.Data = det;
                        response.Success = true;
                    }

                }
                else
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Session Expired";

                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;

                // Safely get error message with null checks
                var errorMessage = !string.IsNullOrEmpty(ex.Message) ? ex.Message : "An error occurred";
                var innerMessage = ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)
                    ? ex.InnerException.Message
                    : "No additional details";

                response.Message = $"{errorMessage} - {innerMessage}";

                // Log the full exception for debugging
                _logger?.LogError(ex, "Error in CreatePatientAppointment");
            }
            return response;
        }

        public async Task<IResponse<List<GetPatientFavoirtDto>>> GetpatientFavoiritDoctor(int userId, string lang)
        {
            var patientId = GetPatientIdByUSerId(userId);
            var response = new Response<List<GetPatientFavoirtDto>>();
            try
            {
                var outputEntity = _patientFavoirtDoctorRepository.GetMany(us => us.PatientId == patientId && us.IsFavoirt == true).ToList();
                var data = _mapper.Map<List<GetPatientFavoirtDto>>(outputEntity, opts => opts.Items["Lang"] = lang);
                foreach (var item in data)
                {
                    var doc = _DoctorRepository.GetById(item.DoctorId);
                    item.getDoctor = _mapper.Map<GetDoctorProfileDto>(doc, opts => opts.Items["Lang"] = lang);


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

        public async Task<IResponse<List<GetPatientEmrHistoryByDoctor>>> GetPatientEmrHistoryByDoctor(int userId, int patientId, string lang)
        {
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetPatientEmrHistoryByDoctor>>();
            var outputEntity = await _patientEmrRepository.GetManyAsync(sa => sa.Appointment.DoctorId == doctorId && sa.Appointment.PatientId == patientId);
            response.Data = _mapper.Map<List<GetPatientEmrHistoryByDoctor>>(outputEntity, opts => opts.Items["Lang"] = lang);
            response.Success = true;
            return response;
        }

        public async Task<IResponse<List<GetPatientEmrHistoryDetail>>> GetPatientEmrHistoryWithDetails(int userId, int patientId, string lang)
        {
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetPatientEmrHistoryDetail>>();
            var outputEntity = await _patientEmrRepository.GetManyAsync(sa => sa.Appointment.DoctorId == doctorId && sa.Appointment.PatientId == patientId);
            response.Data = _mapper.Map<List<GetPatientEmrHistoryDetail>>(outputEntity, opts => opts.Items["Lang"] = lang);
            response.Success = true;
            return response;
        }




        #endregion


        #region patient By CS
        public async Task<IResponse<GetProfileDto>> UpdatePatientProfileByCS(UpdatePatientProfileDto updatePatientProfileDto, string imageUrl)
        {
            var response = new Response<GetProfileDto>();

            try
            {
                var doctorEntity = await _PatientRepository.GetByIdAsync(updatePatientProfileDto.Id);
                doctorEntity = _mapper.Map(updatePatientProfileDto, doctorEntity);
                doctorEntity.FullName = updatePatientProfileDto.FirstName + "*" + updatePatientProfileDto.MiddelName + "*" + updatePatientProfileDto.FamilyName;
                doctorEntity.FullNameAr = updatePatientProfileDto.FirstNameAr + "*" + updatePatientProfileDto.MiddelNameAr + "*" + updatePatientProfileDto.FamilyNameAr;

                if (!string.IsNullOrEmpty(imageUrl))
                {
                    doctorEntity.Image = imageUrl;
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



            return response;
        }

        public async Task<IResponse<GetProfileDto>> GetPatientProfileByPatientId(int patientId)
        {
            var response = new Response<GetProfileDto>();
            try
            {

                var outputEntity = await _PatientRepository.GetByIdAsync(patientId);
                response.Data = _mapper.Map<GetProfileDto>(outputEntity, opts => opts.Items["Lang"] = "en");
                string spliter = "*";
                if (!outputEntity.FullName.Contains("*"))
                    spliter = " ";
                var patientFullName = outputEntity.FullName.Split(spliter);
                var patientFullNameAr = outputEntity.FullNameAr.Split(spliter);

                response.Data.FirstName = patientFullName[0];
                response.Data.MiddelName = patientFullName[1];
                if (patientFullName.Length > 2)
                {
                    response.Data.FamilyName = patientFullName[2];
                }
                response.Data.FirstNameAr = patientFullNameAr[0];
                response.Data.MiddelNameAr = patientFullNameAr[1];
                if (patientFullNameAr.Length > 2)
                {
                    response.Data.FamilyNameAr = patientFullNameAr[2];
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



        #endregion
        public int? GetDoctorIdByUSerId(int userId)
        {
            var doctor = _DoctorRepository.Get(doc => doc.UserId == userId);
            if (doctor != null)
            {
                return doctor.Id;

            }
            else
            {
                return null;
            }


        }
        public async Task<IResponse<List<GetPatientAccountDto>>> GetPatientAccount(int patientId, int userId)
        {
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetPatientAccountDto>>();
            try
            {
                var patientAccounts = _patientAccountRepository.GetAll().Where(s => s.PatientId == patientId && (s.Deleted == false || s.Deleted == null) && s.DoctorId == doctorId);
                response.Data = _mapper.Map<List<GetPatientAccountDto>>(patientAccounts);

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
        public async Task<IResponse<OperationStatues>> DeletePatientAccount(int patientAccountId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _patientAccountRepository.GetByIdAsync(patientAccountId);
                outputEntity.Deleted = true;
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

        public async Task<IResponse<GetPatientAccountDto>> UpdatePatientAccount(UpdatePatientAccount updatePatientAccount, int userId)
        {
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<GetPatientAccountDto>();
            try
            {
                var account = await _patientAccountRepository.GetByIdAsync(updatePatientAccount.Id);
                account = _mapper.Map(updatePatientAccount, account);
                account.DoctorId = (int)doctorId;
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetPatientAccountDto>(account);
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

        public async Task<IResponse<GetPatientAccountDto>> CreatePatientAccount(CreatePatientAccount createPatientAccount, int userId)
        {


            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<GetPatientAccountDto>();
            try
            {
                createPatientAccount.Deleted = false;
                var outputEntity = await _patientAccountRepository.AddAsync(_mapper.Map<PatientAccount>(createPatientAccount));
                outputEntity.Entity.DoctorId = (int)doctorId;
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetPatientAccountDto>(outputEntity.Entity);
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

        public async Task<IResponse<GetPatientAccountDto>> GetPatientAccountById(int Id)
        {
            var response = new Response<GetPatientAccountDto>();
            try
            {

                var outputEntity = await _patientAccountRepository.GetAsync(o => o.Id == Id);
                response.Data = _mapper.Map<GetPatientAccountDto>(outputEntity, opts => opts.Items["Lang"] = "en");


            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }
        public async Task<IResponse<PatientAccountResponseDto>> GetAllPatientAccount(int userId, GetPatientAccountFilterDto filter, string lang)
        {
            var response = new Response<PatientAccountResponseDto>();
            try
            {
                var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);

                var query = _patientAccountRepository.GetAll().Where(pa => pa.DoctorId == doctorId);

                if (filter.DateFrom.HasValue)
                    query = query.Where(pa => pa.Date >= filter.DateFrom.Value);

                if (filter.DateTo.HasValue)
                    query = query.Where(pa => pa.Date <= filter.DateTo.Value);

                if (!string.IsNullOrEmpty(filter.PatientName))
                    query = query.Where(pa => pa.Patient.FullName.ToLower().Contains(filter.PatientName.ToLower()) ||
                                              pa.Patient.FullNameAr.ToLower().Contains(filter.PatientName.ToLower()));

                // Get the list of patient accounts
                var patientAccounts = await query.ToListAsync();

                // Calculate totals
                var totalServiceFee = patientAccounts.Sum(pa => pa.ServiceFee);
                var totalPaid = patientAccounts.Sum(pa => pa.Paid);

                // Map data to DTO
                var mappedData = _mapper.Map<List<GetPatientAccountDto>>(patientAccounts, opts => opts.Items["Lang"] = lang);

                // Prepare response
                response.Data = new PatientAccountResponseDto
                {
                    Data = mappedData,
                    TotalServiceFee = totalServiceFee,
                    TotalPaid = totalPaid
                };

                response.Success = true;
                response.MessageCode = 200;
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }


        public async Task<IResponse<OperationStatues>> CreatePatientEmrAllDTO(CreatePatientEmrAllDTO createPatientEmrAll, List<string> images)
        {
            var response = new Response<OperationStatues>();
            try
            {
                PatientEmr patientEmrEntity = new PatientEmr();
                patientEmrEntity.AppointmentId = createPatientEmrAll.AppointmentId;
                patientEmrEntity.Instructions = createPatientEmrAll.Instructions;
                var outputEntity = _patientEmrRepository.Add(patientEmrEntity);
                _unitOfWork.Commit();

                foreach (var img in images)
                {
                    var doc = new PatientEmrdocument();

                    doc.DocumentUrl = img;
                    doc.PatientEmrid = patientEmrEntity.Id;
                    _patientEmrdocumentRepository.Add(doc);
                    _unitOfWork.Commit();
                }
                if (createPatientEmrAll.MedicationTitle != null)
                {
                    for (int i = 0; i < createPatientEmrAll.MedicationTitle.Count(); i++)
                    {
                        var det = new PatientEmrdetail();
                        det.Title = createPatientEmrAll.MedicationTitle[i];

                        if (createPatientEmrAll.MedicationDescription != null)
                        {
                            if (i < createPatientEmrAll.MedicationDescription.Count())
                            {
                                det.Description = createPatientEmrAll.MedicationDescription[i];
                            }
                        }
                        det.PatientEmrid = patientEmrEntity.Id;
                        _patientEmrDetailRepository.Add(det);
                        _unitOfWork.Commit();
                    }
                }
                // 

                response.Success = true;


            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "AppointmentID=" + createPatientEmrAll.AppointmentId.ToString() + "-" + ex.Message + "-" + ex.InnerException == null ? "" : ex.InnerException.Message;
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
        public async Task<IResponse<OperationStatues>> CreatePatientFavoirtDoctor(CreatePatientFavoirtDoctorDto createPatientFavoirtDoctorDto, int userId)
        {
            var validator = new PatientFavoritDoctorValidation();
            var result = validator.Validate(createPatientFavoirtDoctorDto);
            var response = new Response<OperationStatues>();

            if (result.IsValid)
            {
                try
                {
                    var patient = await _PatientRepository.GetAsync(pat => pat.UserId == userId);
                    if (patient != null)
                    {
                        var favs = _patientFavoirtDoctorRepository.Where(a => a.PatientId == patient.Id && a.DoctorId == createPatientFavoirtDoctorDto.DoctorId).ToList();

                        if (createPatientFavoirtDoctorDto.IsFavoirt)
                        {
                            if (favs.Any())
                            {
                                if (favs[0].IsFavoirt)
                                {

                                }
                                else
                                {
                                    favs[0].IsFavoirt = true;
                                    _unitOfWork.Commit();
                                }
                            }
                            else
                            {
                                var patientFavoriteDoctor = _mapper.Map<PatientFavoirtDoctor>(createPatientFavoirtDoctorDto);
                                patientFavoriteDoctor.IsFavoirt = true;
                                var outputEntity = await _patientFavoirtDoctorRepository.AddAsync(patientFavoriteDoctor);
                                outputEntity.Entity.PatientId = patient.Id;

                                _unitOfWork.Commit();
                            }
                        }
                        else
                        {
                            if (favs.Any())
                            {
                                if (favs[0].IsFavoirt)
                                {
                                    favs[0].IsFavoirt = false;
                                    _unitOfWork.Commit();
                                }
                                else
                                {

                                }
                            }
                            else
                            {
                                var patientFavoriteDoctor = _mapper.Map<PatientFavoirtDoctor>(createPatientFavoirtDoctorDto);
                                patientFavoriteDoctor.IsFavoirt = false;
                                var outputEntity = await _patientFavoirtDoctorRepository.AddAsync(patientFavoriteDoctor);
                                outputEntity.Entity.PatientId = patient.Id;

                                _unitOfWork.Commit();
                            }

                        }

                        // response.Data = _mapper.Map<OperationStatues>(patientFavoriteDoctor);
                        response.Success = true;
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
        public async Task<IResponse<GetBookingInformationDetails>> CreatePatientAppointmentCS(CreatePatientAppointmentCSDto patientAppointmentDto, int UserId, string lang)
        {
            var patient = _PatientRepository.Where(a => a.Id == patientAppointmentDto.PatientID).FirstOrDefault();
            var response = new Response<GetBookingInformationDetails>();
            try
            {



                if (patientAppointmentDto.AppointmentDate.Date < DateTime.Now.Date)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 206;
                    response.Message = "Can not book old Dates";

                    return response;
                }
                if (patientAppointmentDto.AppointmentDate.Date == DateTime.Now.Date)
                {
                    if (patientAppointmentDto.AppointmentDate.TimeOfDay <= DateTime.Now.AddHours(3).TimeOfDay)
                    {
                        _unitOfWork.Dispose();
                        response.Success = false;
                        response.MessageCode = 207;
                        response.Message = "Can not book old Dates " + DateTime.Now.ToString();

                        return response;
                    }
                }
                // Validate DoctorWorkingDayTimeId exists and belongs to the doctor before insert to avoid FK errors
                if (!patientAppointmentDto.DoctorWorkingDayTimeId.HasValue || patientAppointmentDto.DoctorWorkingDayTimeId.Value <= 0)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = lang == "en" ? "Time slot is required" : "يجب اختيار وقت الموعد";
                    return response;
                }

                var selectedSlot = _doctorWorkingDayTimeRepository.Where(a => a.Id == patientAppointmentDto.DoctorWorkingDayTimeId.Value)
                    .Include(a => a.DoctorWorkingDay.HealthEntityDoctor)
                    .Include(a => a.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType)
                    .FirstOrDefault();
                if (selectedSlot == null)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = lang == "en" ? "Selected time slot not found" : "وقت الموعد المختار غير موجود";
                    return response;
                }
                if (selectedSlot.DoctorWorkingDay?.HealthEntityDoctor?.DoctorId != patientAppointmentDto.DoctorId)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 400;
                    response.Message = lang == "en" ? "Time slot does not belong to this doctor" : "الوقت المختار لا يخص هذا الطبيب";
                    return response;
                }

                var exist = _patientAppointmentRepository.Where(a => a.DoctorWorkingDayTimeId == patientAppointmentDto.DoctorWorkingDayTimeId
                       && a.AppointmentDate == patientAppointmentDto.AppointmentDate && a.IsCancel == false);
                if (exist.Any())
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 208;
                    response.Message = "Already Booked";

                    return response;

                }
                var patientAppointment = _mapper.Map<PatientAppointment>(patientAppointmentDto);
                patientAppointment.PatientId = patientAppointmentDto.PatientID;
                patientAppointment.Code = "APPT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
                if (patientAppointmentDto.IsBook)
                {
                    var outputEntity = await _patientAppointmentRepository.AddAsync(patientAppointment);
                    patientAppointment.IsCancel = false;
                    patientAppointment.IsCompleted = false;
                    patientAppointment.IsNoShow = false;
                    patientAppointment.BookedBy_UserID = UserId;
                    var offerForAppt = patientAppointmentDto.HealthEntity_OffersID.HasValue && patientAppointmentDto.HealthEntity_OffersID.Value > 0
                        ? _healthEntity_OffersRepository.GetById(patientAppointmentDto.HealthEntity_OffersID.Value)
                        : null;
                    if (offerForAppt != null)
                    {
                        patientAppointment.Fees = offerForAppt.PriceAfter;
                        patientAppointment.MedicalExaminationTypeID = 1;
                    }
                    else
                    {
                        patientAppointment.Fees = selectedSlot.Fees;
                        patientAppointment.MedicalExaminationTypeID = selectedSlot.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId;
                    }
                    var rowdata = "+/IAAY2notiBHP5krjVCyg==" + patientAppointmentDto.Fawryrefnum + "PAYATFAWRY" +
                        patientAppointment.Fees.ToString("0.00") + "26c56f1a-45aa-4fbd-8928-c11eca24d7a1";
                    patientAppointment.FawrySign = ComputeSha256Hash(rowdata);
                    _unitOfWork.Commit();
                    var currentAppointment = _patientAppointmentRepository.Where(s => s.Id == outputEntity.Entity.Id).Include(a => a.Doctor).Include(a => a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType).FirstOrDefault();
                    var Appointment = _mapper.Map<GetBookingInformationDetails>(currentAppointment);
                    var doc = _DoctorRepository.Where(a => a.Id == currentAppointment.DoctorId).Include(d => d.User).FirstOrDefault();
                    Appointment.MedicalExaminationTypeName =
                       lang == "en" ? patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name
                       : patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                    Appointment.doctorDto = _mapper.Map<GetDoctorDto>(doc);
                    Appointment.DoctorWorkingDayTimeId = patientAppointmentDto.DoctorWorkingDayTimeId;
                    Appointment.IsBook = patientAppointmentDto.IsBook;
                    Appointment.Fees = patientAppointment.DoctorWorkingDayTime.Fees;
                    var clinic = patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;

                    Appointment.Clinic = _mapper.Map<GetDoctorClinicDto>(clinic);
                    string title = "حجز موعد";
                    var fcm = doc?.User?.FCM;
                    if (fcm != null && fcm.Length > 10)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(" تم حجز موعد ");
                        body.Append(" المريض : ");
                        body.Append(patientAppointment.Patient.FullName);
                        body.AppendLine();
                        body.Append(" تاريخ الموعد : ");
                        body.Append(patientAppointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                        body.AppendLine();


                        await _notificationSrv.Sendreminder(title, body.ToString(), fcm, doc.User.Id);

                    }
                    else
                    {
                        _logger?.LogWarning("Doctor FCM is missing. DoctorId={DoctorId}, UserId={UserId}", doc?.Id, doc?.User?.Id);
                    }
                    var Patfcm = patient.User.FCM;
                    if (Patfcm != null && Patfcm.Length > 10)
                    {
                        var he = patientAppointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
                        var adress = he.City.NameAr + " - " + he.Area.NameAr + "- ";
                        if (he.Address != null)

                            adress += " الشارع " + he.Street + " ";
                        if (he.BlockNo != null)
                            adress += " رقم البلوك " + he.BlockNo + " ";
                        if (he.FloorNo != null)
                            adress += " رقم الدور " + he.FloorNo + " ";
                        if (he.ApartmentNo != null)
                            adress += " رقم الشقة " + he.ApartmentNo + " ";
                        StringBuilder Patbody = new StringBuilder();
                        Patbody.Append(" تم حجز موعد ");
                        Patbody.Append(" الطبيب : ");
                        Patbody.Append(patientAppointment.Doctor.FullName?.Replace("*", " ") ?? string.Empty);
                        Patbody.AppendLine();
                        Patbody.Append(" تاريخ الموعد : ");
                        Patbody.Append(patientAppointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                        Patbody.AppendLine();
                        Patbody.Append(" العنوان ");
                        Patbody.Append(adress);
                        Patbody.AppendLine();



                        await _notificationSrv.Sendreminder(title, Patbody.ToString(), Patfcm, patient.User.Id);
                    }
                    response.Data = Appointment;
                    response.Success = true;

                }
                else
                {


                    GetBookingInformationDetails det = new GetBookingInformationDetails();
                    det.AppointmentDate = patientAppointmentDto.AppointmentDate.ToString("yyyy-MM-dd HH:mm:ss");
                    var doctor = _DoctorRepository.GetById(patientAppointmentDto.DoctorId);
                    det.DoctorName = doctor.FullName.Replace('*', ' ');
                    det.PatientName = patient.FullName?.Replace('*', ' ') ?? string.Empty;
                    det.PatientNumber = patient?.User?.Phone ?? string.Empty;
                    det.Fees = _doctorWorkingDayTimeRepository.Where(a => a.Id == patientAppointmentDto.DoctorWorkingDayTimeId).FirstOrDefault().Fees;
                    det.doctorDto = _mapper.Map<GetDoctorDto>(doctor);
                    var dt = _doctorWorkingDayTimeRepository.Where(a => a.Id == patientAppointmentDto.DoctorWorkingDayTimeId)
                           .Include(a => a.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType)
                           .Include(a => a.DoctorWorkingDay.HealthEntityDoctor.HealthEntity)
                           .FirstOrDefault();

                    det.MedicalExaminationTypeName =
                      lang == "en" ? dt.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name
                      : dt.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                    det.MedicalExaminationTypeId = dt.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id;
                    det.DoctorWorkingDayTimeId = patientAppointmentDto.DoctorWorkingDayTimeId;
                    det.IsBook = patientAppointmentDto.IsBook;


                    var clinic = dt.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;

                    det.Clinic = _mapper.Map<GetDoctorClinicDto>(clinic);

                    response.Data = det;
                    response.Success = true;
                }


            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;

                // Safely get error message with null checks
                var errorMessage = !string.IsNullOrEmpty(ex.Message) ? ex.Message : "An error occurred";
                var innerMessage = ex.InnerException != null && !string.IsNullOrEmpty(ex.InnerException.Message)
                    ? ex.InnerException.Message
                    : "No additional details";

                response.Message = $"{errorMessage} - {innerMessage}";

                // Log the full exception for debugging
                _logger?.LogError(ex, "Error in CreatePatientAppointment");
            }
            return response;
        }

        public async Task<IResponse<InvoiceDto>> CreateInvoice(CreateInvoiceDto createInvoiceDto, string lang)
        {
            var response = new Response<InvoiceDto>();
            try
            {
                decimal totalAmount = createInvoiceDto.Items.Sum(item => item.ServiceFee);
                decimal paidAmount = createInvoiceDto.Items.Sum(item => item.Paid);
                var patient = await _PatientRepository.GetByIdAsync(createInvoiceDto.PatientId);
                string patientName = lang.ToLower() == "ar" ? patient.FullNameAr : patient.FullName;
                var invoice = new Invoice
                {
                    PatientId = createInvoiceDto.PatientId,
                    DoctorId = createInvoiceDto.DoctorId,
                    Date = createInvoiceDto.Date,
                    TotalAmount = totalAmount,
                    PaidAmount = paidAmount

                };

                var createdInvoiceEntry = await _invoiceRepository.AddAsync(invoice);
                _unitOfWork.Commit();

                var createdInvoice = createdInvoiceEntry.Entity;

                foreach (var item in createInvoiceDto.Items)
                {
                    var invoiceItem = new InvoiceItems
                    {
                        InvoiceId = createdInvoice.Id,
                        Service = item.Service,
                        Date = item.Date,
                        ServiceFee = item.ServiceFee,
                        Paid = item.Paid
                    };
                    await _invoiceItemRepository.AddAsync(invoiceItem);
                }
                _unitOfWork.Commit();

                var invoiceDto = new InvoiceDto
                {
                    Id = createdInvoice.Id,
                    PatientId = createdInvoice.PatientId,
                    DoctorId = createdInvoice.DoctorId,
                    Date = createdInvoice.Date,
                    TotalAmount = createdInvoice.TotalAmount,
                    PaidAmount = createdInvoice.PaidAmount,
                    PatientName = patientName,
                    Items = createInvoiceDto.Items.Select(item => new InvoiceItemDto
                    {
                        InvoiceId = createdInvoice.Id,
                        Service = item.Service,
                        Date = item.Date,
                        ServiceFee = item.ServiceFee,
                        Paid = item.Paid
                    }).ToList()
                };
                response.Message = "success";
                response.MessageCode = 200;
                response.Success = true;
                response.Data = invoiceDto;
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                response.Success = false;
                response.MessageCode = 500;
                response.Message = $"Internal Server Error: {innerException}";
            }
            return response;
        }


        public async Task<IResponse<InvoiceDto>> AddInvoiceItems(AddInvoiceItemsDto addInvoiceItemsDto, string lang)
        {
            var response = new Response<InvoiceDto>();
            try
            {
                var invoice = await _invoiceRepository.GetByIdAsync(addInvoiceItemsDto.InvoiceId);
                if (invoice == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Invoice not found";
                    return response;
                }

                decimal additionalTotalAmount = 0;
                decimal additionalPaidAmount = 0;

                foreach (var item in addInvoiceItemsDto.Items)
                {
                    var invoiceItem = new InvoiceItems
                    {
                        InvoiceId = addInvoiceItemsDto.InvoiceId,
                        Service = item.Service,
                        Date = item.Date,
                        ServiceFee = item.ServiceFee,
                        Paid = item.Paid
                    };

                    additionalTotalAmount += item.ServiceFee;
                    additionalPaidAmount += item.Paid;

                    await _invoiceItemRepository.AddAsync(invoiceItem);
                }

                invoice.TotalAmount += additionalTotalAmount;
                invoice.PaidAmount += additionalPaidAmount;

                _invoiceRepository.Update(invoice);
                _unitOfWork.Commit();

                var updatedInvoice = await _invoiceRepository.GetByIdAsync(addInvoiceItemsDto.InvoiceId);
                var patient = await _PatientRepository.GetByIdAsync(updatedInvoice.PatientId);
                string patientName = lang.ToLower() == "ar" ? patient.FullNameAr : patient.FullName;
                var invoiceDto = new InvoiceDto
                {
                    Id = updatedInvoice.Id,
                    PatientId = updatedInvoice.PatientId,
                    DoctorId = updatedInvoice.DoctorId,
                    PatientName = patientName,
                    Date = updatedInvoice.Date,
                    TotalAmount = updatedInvoice.TotalAmount,
                    PaidAmount = updatedInvoice.PaidAmount,
                    Items = updatedInvoice.InvoiceItems.Select(i => new InvoiceItemDto
                    {
                        Id = i.Id,
                        InvoiceId = i.InvoiceId,
                        Service = i.Service,
                        Date = i.Date,
                        ServiceFee = i.ServiceFee,
                        Paid = i.Paid
                    }).ToList()
                };
                response.Message = "success";
                response.MessageCode = 200;
                response.Data = invoiceDto;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Internal Server Error";
            }
            return response;
        }


        public async Task<IResponse<InvoiceDtoResponseDto>> GetInvoicesByPatientId(int patientId, string lang)
        {
            var response = new Response<InvoiceDtoResponseDto>();
            try
            {
                var invoices = await _invoiceRepository
                    .GetAll()
                    .Where(i => i.PatientId == patientId)
                    .ToListAsync();

                var invoiceDtos = new List<InvoiceDto>();
                var patient = await _PatientRepository.GetByIdAsync(patientId);
                string patientName = lang.ToLower() == "ar" ? patient.FullNameAr : patient.FullName;

                decimal totalServiceFee = 0m;
                decimal totalPaid = 0m;

                foreach (var invoice in invoices)
                {
                    var invoiceItems = await _invoiceItemRepository
                        .GetAll()
                        .Where(item => item.InvoiceId == invoice.Id)
                        .ToListAsync();

                    var invoiceDto = new InvoiceDto
                    {
                        Id = invoice.Id,
                        PatientId = invoice.PatientId,
                        DoctorId = invoice.DoctorId,
                        PatientName = patientName,
                        Date = invoice.Date,
                        TotalAmount = invoice.TotalAmount,
                        PaidAmount = invoice.PaidAmount,
                        Items = invoiceItems.Select(item => new InvoiceItemDto
                        {
                            Id = item.Id,
                            InvoiceId = item.InvoiceId,
                            Service = item.Service,
                            Date = item.Date,
                            ServiceFee = item.ServiceFee,
                            Paid = item.Paid
                        }).ToList()
                    };

                    invoiceDtos.Add(invoiceDto);

                    totalServiceFee += invoice.TotalAmount;
                    totalPaid += invoice.PaidAmount;
                }

                var responseDto = new InvoiceDtoResponseDto
                {
                    Data = invoiceDtos,
                    TotalServiceFee = totalServiceFee,
                    TotalPaid = totalPaid
                };

                response.Message = "success";
                response.MessageCode = 200;
                response.Data = responseDto;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Internal Server Error: " + ex.Message;
            }
            return response;
        }

        public async Task<IResponse<InvoiceDtoResponseDto>> GetAllInvoicesByDoctorId(
            int userId,
            GetPatientAccountFilterDto filter,
            string lang)
        {
            var response = new Response<InvoiceDtoResponseDto>();
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);

            try
            {
                // Build query
                var query = _invoiceRepository.GetAll()
                    .Where(i => i.DoctorId == doctorId);

                // Apply date filters
                if (filter.DateFrom.HasValue)
                {
                    query = query.Where(i => i.Date >= filter.DateFrom.Value);
                }

                if (filter.DateTo.HasValue)
                {
                    query = query.Where(i => i.Date <= filter.DateTo.Value);
                }

                // Apply patient name filter
                if (!string.IsNullOrEmpty(filter.PatientName))
                {
                    var patientNameLower = filter.PatientName.ToLower();
                    query = query
                        .Join(
                            _PatientRepository.GetAll(),
                            invoice => invoice.PatientId,
                            patient => patient.Id,
                            (invoice, patient) => new { invoice, patient })
                        .Where(x => x.patient.FullName.ToLower().Contains(patientNameLower) ||
                                    x.patient.FullNameAr.ToLower().Contains(patientNameLower))
                        .Select(x => x.invoice);
                }

                // Get the list of invoices based on query
                var invoices = await query.ToListAsync();

                var invoiceDtos = new List<InvoiceDto>();
                decimal totalServiceFee = 0m;
                decimal totalPaid = 0m;

                foreach (var invoice in invoices)
                {
                    var invoiceItems = await _invoiceItemRepository
                        .GetAll()
                        .Where(item => item.InvoiceId == invoice.Id)
                        .ToListAsync();

                    var patient = await _PatientRepository.GetByIdAsync(invoice.PatientId);
                    string patientName = lang.ToLower() == "ar" ? patient.FullNameAr : patient.FullName;

                    var invoiceDto = new InvoiceDto
                    {
                        Id = invoice.Id,
                        PatientId = invoice.PatientId,
                        DoctorId = invoice.DoctorId,
                        PatientName = patientName,
                        Date = invoice.Date,
                        TotalAmount = invoice.TotalAmount,
                        PaidAmount = invoice.PaidAmount,
                        Items = invoiceItems.Select(item => new InvoiceItemDto
                        {
                            Id = item.Id,
                            InvoiceId = item.InvoiceId,
                            Service = item.Service,
                            Date = item.Date,
                            ServiceFee = item.ServiceFee,
                            Paid = item.Paid
                        }).ToList()
                    };

                    invoiceDtos.Add(invoiceDto);

                    // جمع الإجماليات
                    totalServiceFee += invoice.TotalAmount;
                    totalPaid += invoice.PaidAmount;
                }

                // Prepare response DTO
                var responseDto = new InvoiceDtoResponseDto
                {
                    Data = invoiceDtos,
                    TotalServiceFee = totalServiceFee,
                    TotalPaid = totalPaid
                };

                response.Data = responseDto;
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "Success";
            }
            catch (Exception ex)
            {
                // Handle exceptions
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Internal Server Error: " + ex.Message;
            }

            return response;
        }

        public async Task<IResponse<List<InvoiceforPatientDto>>> GetAllInvoicesForPatient(int userId, string lang)
        {
            var response = new Response<List<InvoiceforPatientDto>>();
            var patient = await _PatientRepository.GetAsync(pat => pat.UserId == userId);

            try
            {
                var invoices = await _invoiceRepository
                    .GetAll()
                    .Where(i => i.PatientId == patient.Id)
                    .ToListAsync();

                var invoiceDtos = new List<InvoiceforPatientDto>();

                foreach (var invoice in invoices)
                {
                    var invoiceItems = await _invoiceItemRepository
                        .GetAll()
                        .Where(item => item.InvoiceId == invoice.Id)
                        .ToListAsync();
                    var Doctor = await _DoctorRepository.GetByIdAsync(invoice.DoctorId);
                    string DoctorName = (lang.ToLower() == "ar" ? Doctor.FullNameAr : Doctor.FullName)?.Replace("*", " ");
                    var invoiceDto = new InvoiceforPatientDto
                    {
                        Id = invoice.Id,
                        PatientId = invoice.PatientId,
                        DoctorId = invoice.DoctorId,
                        DoctorName = DoctorName,
                        Date = invoice.Date,
                        TotalAmount = invoice.TotalAmount,
                        PaidAmount = invoice.PaidAmount,
                        Items = invoiceItems.Select(item => new InvoiceItemDto
                        {
                            Id = item.Id,
                            InvoiceId = item.InvoiceId,
                            Service = item.Service,
                            Date = item.Date,
                            ServiceFee = item.ServiceFee,
                            Paid = item.Paid
                        }).ToList()
                    };

                    invoiceDtos.Add(invoiceDto);
                }
                response.Message = "success";
                response.MessageCode = 200;
                response.Data = invoiceDtos;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Internal Server Error: " + ex.Message;
            }
            return response;
        }

        public async Task<IResponse<InvoiceDto>> EditInvoiceItem(EditInvoiceItemDto editInvoiceItemDto, string lang)
        {
            var response = new Response<InvoiceDto>();
            var validator = new editInvoiceValidation();
            var result = validator.Validate(editInvoiceItemDto);
            if (result.IsValid)
            {
                try
                {
                    var invoiceItem = await _invoiceItemRepository.GetByIdAsync(editInvoiceItemDto.InvoiceItemId);
                    if (invoiceItem == null)
                    {
                        response.Success = false;
                        response.MessageCode = 404;
                        response.Message = "Invoice item not found";
                        return response;
                    }

                    var invoice = await _invoiceRepository.GetByIdAsync(invoiceItem.InvoiceId);
                    if (invoice == null)
                    {
                        response.Success = false;
                        response.MessageCode = 404;
                        response.Message = "Invoice not found";
                        return response;
                    }

                    invoiceItem.Service = editInvoiceItemDto.Service;
                    invoiceItem.ServiceFee = editInvoiceItemDto.ServiceFee;
                    invoiceItem.Paid = editInvoiceItemDto.Paid;
                    invoiceItem.Date = editInvoiceItemDto.Date;
                    _invoiceItemRepository.Update(invoiceItem);
                    _unitOfWork.Commit();

                    var allInvoiceItems = await _invoiceItemRepository.GetAll()
                        .Where(i => i.InvoiceId == invoice.Id)
                        .ToListAsync();

                    invoice.TotalAmount = allInvoiceItems.Sum(i => i.ServiceFee);
                    invoice.PaidAmount = allInvoiceItems.Sum(i => i.Paid);

                    _invoiceRepository.Update(invoice);
                    _unitOfWork.Commit();
                    var patient = await _PatientRepository.GetByIdAsync(invoice.PatientId);
                    string patientName = lang.ToLower() == "ar" ? patient.FullNameAr : patient.FullName;

                    var invoiceDto = new InvoiceDto
                    {
                        Id = invoice.Id,
                        PatientId = invoice.PatientId,
                        DoctorId = invoice.DoctorId,
                        PatientName = patientName,
                        Date = invoice.Date,
                        TotalAmount = invoice.TotalAmount,
                        PaidAmount = invoice.PaidAmount,
                        Items = allInvoiceItems.Select(i => new InvoiceItemDto
                        {
                            Id = i.Id,
                            InvoiceId = i.InvoiceId,
                            Service = i.Service,
                            Date = i.Date,
                            ServiceFee = i.ServiceFee,
                            Paid = i.Paid
                        }).ToList()
                    };
                    response.Message = "success";
                    response.MessageCode = 200;
                    response.Data = invoiceDto;
                    response.Success = true;
                }
                catch (Exception ex)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Internal Server Error: " + ex.Message;
                }
            }
            else
            {
                var errorMessages = result.Errors.Select(e => e.ErrorMessage).ToList();
                var formattedErrors = string.Join(", ", errorMessages);

                response.Message = formattedErrors;
                response.MessageCode = 400;
                response.Data = null;
                response.Success = false;
            }
            return response;
        }
        public async Task<IResponse<OperationStatues>> DeleteInvoiceItem(int invoiceItemId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var invoiceItem = await _invoiceItemRepository.GetByIdAsync(invoiceItemId);

                if (invoiceItem == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Invoice item not found.";
                    return response;
                }

                var invoice = await _invoiceRepository.GetByIdAsync(invoiceItem.InvoiceId);
                if (invoice == null)
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "Invoice not found.";
                    return response;
                }

                _invoiceItemRepository.Delete(invoiceItem);

                var invoiceItems = await _invoiceItemRepository
                   .GetAll()
                   .Where(ii => ii.InvoiceId == invoice.Id)
                   .ToListAsync();

                decimal newTotalAmount = invoiceItems.Sum(ii => ii.ServiceFee);
                decimal newTotalPaid = invoiceItems.Sum(ii => ii.Paid);

                invoice.TotalAmount = newTotalAmount;
                invoice.PaidAmount = newTotalPaid;

                _invoiceRepository.Update(invoice);

                _unitOfWork.Commit();

                // Update totals for all invoices
                await UpdateAllInvoicesTotal();

                response.Success = true;
                response.MessageCode = 200;
                response.Message = "success";
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Internal Server Error: " + ex.Message;
            }
            return response;
        }

        public async Task<IResponse<List<SymptomDto>>> GetSymptomsBySpecialityId(int specialityId, string lang)
        {
            var response = new Response<List<SymptomDto>>();

            try
            {
                var symptoms = await _symptomsRepository
                    .GetAll()
                    .Where(s => s.SpecialityId == specialityId)
                    .ToListAsync();

                var symptomDtos = symptoms.Select(s => new SymptomDto
                {
                    Id = s.Id,
                    Name = lang.ToLower() == "ar" ? s.NameAr : s.Name
                }).ToList();


                response.Message = "Success";
                response.MessageCode = 200;
                response.Data = symptomDtos;
                response.Success = true;

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Internal Server Error: " + ex.Message;
                response.MessageCode = 500;
            }

            return response;
        }

        private async Task UpdateAllInvoicesTotal()
        {
            var invoices = await _invoiceRepository.GetAll().ToListAsync();

            foreach (var invoice in invoices)
            {
                var invoiceItems = await _invoiceItemRepository
                    .GetAll()
                    .Where(ii => ii.InvoiceId == invoice.Id)
                    .ToListAsync();

                var totalServiceFee = invoiceItems.Sum(ii => ii.ServiceFee);
                var totalPaid = invoiceItems.Sum(ii => ii.Paid);

                invoice.TotalAmount = totalServiceFee;
                invoice.PaidAmount = totalPaid;

                _invoiceRepository.Update(invoice);
            }

            _unitOfWork.Commit();
        }


        #region PatientProfile
        public async Task<IResponse<PatientProfileStatusDto>> CreatePatientProfileFirstStep(CreatePatientProfileDto createProfileDto, int userId, string imageUrl)
        {
            var response = new Response<PatientProfileStatusDto>();
            var validator = new PatientProfileValidationFirstStepDto();
            var result = validator.Validate(createProfileDto);
            if (result.IsValid)
            {
                try
                {
                    var patientEntity = await _PatientRepository.GetAsync(doc => doc.UserId == userId);
                    if (patientEntity == null)
                    {

                        var patient = _mapper.Map<Patient>(createProfileDto);
                        patient.UserId = userId;
                        patient.Image = imageUrl;
                        patient.ProfileStatus = 1;
                        patient.Code = "PAT-" + Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant();
                        var outputEntity = await _PatientRepository.AddAsync(patient);
                        _unitOfWork.Commit();
                        response.Data = _mapper.Map<PatientProfileStatusDto>(outputEntity.Entity);
                        var patientFullName = outputEntity.Entity.FullName.Split("*");
                        var patientFullNameAr = outputEntity.Entity.FullNameAr.Split("*");

                        // Push new patient to Zoho CRM
                        var newPatientId = outputEntity.Entity.Id;
                        if (_serviceScopeFactory != null)
                        {
                            _ = Task.Run(async () =>
                            {
                                try
                                {
                                    using var scope = _serviceScopeFactory.CreateScope();
                                    var svc = scope.ServiceProvider.GetRequiredService<IZohoPatientService>();
                                    await svc.PushPatientByIdAsync(newPatientId);
                                }
                                catch { }
                            });
                        }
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

        public async Task<IResponse<PatientProfileStatusDto>> CreatePatientProfileSecondStep(CreateExtraInfoInPatientProfileDto createExtraInfo, int userId)
        {
            var response = new Response<PatientProfileStatusDto>();
            var validator = new PatientProfileValidationSecondStepDto();
            var result = validator.Validate(createExtraInfo);
            if (result.IsValid)
            {
                try
                {
                    var patientEntity = _PatientRepository.Where(doc => doc.UserId == userId).FirstOrDefault();
                    var en = _mapper.Map(createExtraInfo, patientEntity);
                    if (patientEntity.ProfileStatus < 2 || patientEntity.ProfileStatus == 2)
                        patientEntity.ProfileStatus = 2;

                    var patientMedicalIn = new PatientMedicalInfo();
                    patientMedicalIn.PatientId = patientEntity.Id;
                    //  patient.ProfileStatus = 3;

                    patientEntity.PatientMedicalInfos.Add(patientMedicalIn);
                    //_unitOfWork.Commit();
                    //response.Data = _mapper.Map<GetPatientMedicalInfoDto>(patient.PatientMedicalInfos.FirstOrDefault(), opts => opts.Items["Lang"] = lang);

                    ///ProfileStatus = 3

                    _unitOfWork.Commit();
                    response.Data = _mapper.Map<PatientProfileStatusDto>(patientEntity);
                    response.Success = true;
                    response.MessageCode = 200;
                    response.Message = "Success";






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

        public async Task<IResponse<OperationStatues>> UpdatePatientProfileFirstStep(UpdatePatientProfileFirstStepDto updatePatientProfileDto, int userId, string imageUrl)
        {

            var response = new Response<OperationStatues>();
            var validator = new PatientUpdateProfileFirstStepValidationDto();
            var result = validator.Validate(updatePatientProfileDto);
            if (result.IsValid)
            {
                try
                {
                    var patient = await _PatientRepository.GetAsync(doc => doc.UserId == userId);

                    string oldImage = patient.Image;
                    patient = _mapper.Map(updatePatientProfileDto, patient);
                    if (!string.IsNullOrEmpty(imageUrl))
                    {
                        patient.Image = imageUrl;
                    }
                    else
                        patient.Image = oldImage;

                    var patientFullName = patient.FullName.Split(" ");
                    var patientFullNameAr = patient.FullNameAr.Split(" ");
                    _unitOfWork.Commit();
                    var data = _mapper.Map<GetProfileDto>(patient);
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
                    response.Message = "";                    //response.Data = data;
                    //if (patientFullName.Length > 0)
                    //    response.Data.FirstName = patientFullName[0];
                    //if (patientFullName.Length > 1)
                    //    response.Data.MiddelName = patientFullName[1];
                    //if (patientFullName.Length > 2)
                    //    response.Data.FamilyName = patientFullName[2];
                    //if (patientFullNameAr.Length > 0)
                    //    response.Data.FirstNameAr = patientFullNameAr[0];
                    //if (patientFullNameAr.Length > 1)
                    //    response.Data.MiddelNameAr = patientFullNameAr[1];
                    //if (patientFullNameAr.Length > 2)
                    //    response.Data.FamilyNameAr = patientFullNameAr[2];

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
        public async Task<IResponse<OperationStatues>> RemovePatientFavoritDoctor(CreatePatientFavoirtDoctorDto patientFavoirtDoctorDto, int userId)
        {
            var validator = new PatientFavoritDoctorValidation();
            var result = validator.Validate(patientFavoirtDoctorDto);
            var response = new Response<OperationStatues>();

            if (result.IsValid)
            {
                try
                {
                    var patient = await _PatientRepository.GetAsync(pat => pat.UserId == userId);
                    if (patient != null)
                    {

                        var patientFavoriteDoctor = _mapper.Map<PatientFavoirtDoctor>(patientFavoirtDoctorDto);
                        var exist = _patientFavoirtDoctorRepository.Where(a => a.PatientId == patient.Id && a.DoctorId == patientFavoirtDoctorDto.DoctorId).ToList();
                        if (exist.Any())
                        {
                            foreach (var item in exist)
                            {

                                _patientFavoirtDoctorRepository.Delete(item);
                                _unitOfWork.Commit();
                            }

                        }
                        // response.Data = _mapper.Map<OperationStatues>(patientFavoriteDoctor);
                        response.Success = true;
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
        public async Task<IResponse<PatientSymptomsDto>> CreatePatientSymptomsAsync(CreatePatientSymptomsDto createPatientSymptomsDto, string lang)
        {
            var response = new Response<PatientSymptomsDto>();

            try
            {
                var patientSymptoms = new PatientSymptoms
                {
                    PatientId = createPatientSymptomsDto.PatientId,
                    DoctorId = createPatientSymptomsDto.DoctorId,
                    AppointmentId = createPatientSymptomsDto.AppointmentId,
                    Age = createPatientSymptomsDto.Age,
                    Comment = createPatientSymptomsDto.Comment,
                    CreatedAt = DateTime.UtcNow
                };

                await _patientSymptomsRepository.AddAsync(patientSymptoms);
                _unitOfWork.Commit();

                if (createPatientSymptomsDto.SymptomIds != null && createPatientSymptomsDto.SymptomIds.Any())
                {
                    if (_patientSymptomDetail == null)
                    {
                        throw new Exception("_patientSymptomDetail repository is not initialized.");
                    }

                    foreach (var symptomId in createPatientSymptomsDto.SymptomIds)
                    {
                        var patientSymptomDetail = new PatientSymptomDetails
                        {
                            PatientSymptomsId = patientSymptoms.Id,
                            SymptomId = symptomId
                        };

                        await _patientSymptomDetail.AddAsync(patientSymptomDetail);
                    }

                    _unitOfWork.Commit();
                }

                var symptomsDtoList = new List<SymptomDto>();
                if (createPatientSymptomsDto.SymptomIds != null && createPatientSymptomsDto.SymptomIds.Any())
                {
                    foreach (var symptomId in createPatientSymptomsDto.SymptomIds)
                    {
                        var symptom = await _symptomsRepository.GetByIdAsync(symptomId);
                        if (symptom == null)
                        {
                            throw new Exception($"Symptom with ID {symptomId} not found.");
                        }

                        symptomsDtoList.Add(new SymptomDto
                        {
                            Id = symptom.Id,
                            Name = lang.ToLower() == "ar" ? symptom.NameAr : symptom.Name
                        });
                    }
                }

                // إنشاء DTO الخاص بالاستجابة
                var patientSymptomsDto = new PatientSymptomsDto
                {
                    Id = patientSymptoms.Id,
                    PatientId = patientSymptoms.PatientId,
                    DoctorId = patientSymptoms.DoctorId,
                    AppointmentId = patientSymptoms.AppointmentId,
                    Age = patientSymptoms.Age,
                    Comment = patientSymptoms.Comment,
                    CreatedAt = patientSymptoms.CreatedAt,
                    Symptoms = symptomsDtoList
                };

                response.Message = "Success";
                response.Success = true;
                response.Data = patientSymptomsDto;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"An error occurred while creating patient symptoms: {ex.Message}";
                if (ex.InnerException != null)
                {
                    response.Message += $" Inner exception: {ex.InnerException.Message}";
                }
            }

            return response;
        }

        public async Task<IResponse<List<PatientAppointmentDetailsDto>>> GetPatientAppointmentDetailsAsync(int userId, string lang)
        {
            var response = new Response<List<PatientAppointmentDetailsDto>>();
            try
            {
                var patientId = await _PatientRepository.GetAll()
                    .Where(p => p.UserId == userId)
                    .Select(p => p.Id)
                    .FirstOrDefaultAsync();

                if (patientId == 0)
                {
                    response.Success = false;
                    response.Message = "Patient not found for the provided UserId.";
                    return response;
                }

                var appointments = await _patientAppointmentRepository.GetAll()
                    .Where(a => a.PatientId == patientId)
                    .ToListAsync();

                var appointmentDetailsList = new List<PatientAppointmentDetailsDto>();

                foreach (var appointment in appointments)
                {
                    var patientSymptoms = await _patientSymptomsRepository.GetAll()
                        .Where(ps => ps.AppointmentId == appointment.Id)
                        .Include(ps => ps.PatientSymptomDetails)
                        .ThenInclude(psd => psd.Symptoms)
                        .ToListAsync();

                    var doctorResponses = await _doctorResponseRepository.GetAll()
                        .Where(dr => dr.PatientSymptomId != null && patientSymptoms.Select(psd => psd.Id).Contains(dr.PatientSymptomId))
                        .ToListAsync();

                    var symptomsList = new List<SymptomDto>();
                    string comment = string.Empty;
                    string doctorResponse = string.Empty;

                    foreach (var ps in patientSymptoms)
                    {
                        symptomsList.AddRange(ps.PatientSymptomDetails.Select(psd => new SymptomDto
                        {
                            Id = psd.SymptomId,
                            Name = lang.ToLower() == "ar" ? psd.Symptoms.NameAr : psd.Symptoms.Name
                        }));

                        if (!string.IsNullOrEmpty(ps.Comment))
                        {
                            comment = ps.Comment;
                        }

                        var doctorResponseForSymptom = doctorResponses.FirstOrDefault(dr => dr.PatientSymptomId == ps.Id);
                        if (doctorResponseForSymptom != null)
                        {
                            doctorResponse = doctorResponseForSymptom.ResponseText;
                        }
                    }

                    appointmentDetailsList.Add(new PatientAppointmentDetailsDto
                    {
                        AppointmentId = appointment.Id,
                        AppointmentDate = appointment.AppointmentDate,
                        DoctorName = lang.ToLower() == "ar" ? appointment.Doctor.FullNameAr : appointment.Doctor.FullName,
                        Symptoms = symptomsList,
                        Comment = comment,
                        DoctorResponse = doctorResponse
                    });
                }

                response.Message = "Success";
                response.Success = true;
                response.Data = appointmentDetailsList;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while retrieving patient appointment details: " + ex.Message;
                if (ex.InnerException != null)
                {
                    response.Message += " Inner exception: " + ex.InnerException.Message;
                }
            }

            return response;
        }


        public async Task<IResponse<AppointmentSymptomsDetailsDto>> GetSymptomsByAppointmentIdAsync(int appointmentId, string lang)
        {
            var response = new Response<AppointmentSymptomsDetailsDto>();
            try
            {
                var patientSymptoms = await _patientSymptomsRepository.GetAll()
                    .Where(ps => ps.AppointmentId == appointmentId)
                    .Include(ps => ps.PatientSymptomDetails)
                    .ThenInclude(psd => psd.Symptoms)
                    .FirstOrDefaultAsync();

                if (patientSymptoms == null)
                {
                    response.Success = false;
                    response.Message = "No symptoms found for the provided AppointmentId.";
                    return response;
                }

                var patient = await _PatientRepository.GetAll()
                    .Where(p => p.Id == patientSymptoms.PatientId)
                    .FirstOrDefaultAsync();

                if (patient == null)
                {
                    response.Success = false;
                    response.Message = "Patient not found.";
                    return response;
                }

                // Check if the doctor has responded and get the ResponseText
                var doctorResponse = await _doctorResponseRepository.GetAll()
                    .Where(dr => dr.PatientSymptomId == patientSymptoms.Id)
                    .FirstOrDefaultAsync();

                var hasDoctorResponded = doctorResponse != null;
                var doctorResponseText = hasDoctorResponded ? doctorResponse.ResponseText : null;

                var symptomsList = patientSymptoms.PatientSymptomDetails.Select(psd => new SymptomDto
                {
                    Id = psd.SymptomId,
                    Name = lang.ToLower() == "ar" ? psd.Symptoms.NameAr : psd.Symptoms.Name
                }).ToList();

                var appointmentSymptomsDetails = new AppointmentSymptomsDetailsDto
                {
                    PatientSymptomId = patientSymptoms.Id,
                    PatientId = patient.Id,
                    PatientName = lang.ToLower() == "ar" ? patient.FullNameAr : patient.FullName,
                    Age = patientSymptoms.Age,
                    Symptoms = symptomsList,
                    Comment = patientSymptoms.Comment,
                    DoctorResponded = hasDoctorResponded,
                    DoctorResponseText = doctorResponseText
                };

                response.Message = "Success";
                response.Success = true;
                response.Data = appointmentSymptomsDetails;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while retrieving appointment symptoms details: " + ex.Message;
                if (ex.InnerException != null)
                {
                    response.Message += " Inner exception: " + ex.InnerException.Message;
                }
            }

            return response;
        }
        public async Task<IResponse<DoctorResponseDto>> CreateDoctorResponseAsync(CreateDoctorResponseDto createDoctorResponseDto, int userId)
        {
            var response = new Response<DoctorResponseDto>();
            try
            {
                // الحصول على DoctorId من UserId
                var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
                if (doctorId == null)
                {
                    response.Success = false;
                    response.Message = "Doctor not found for the provided UserId.";
                    return response;
                }

                var doctorResponse = new DoctorResponses
                {
                    PatientSymptomId = createDoctorResponseDto.PatientSymptomId,
                    DoctorId = doctorId.Value, // استخدام DoctorId
                    ResponseText = createDoctorResponseDto.ResponseText,
                    CreatedAt = DateTime.UtcNow,
                    IsNotified = true // تعيين القيمة الافتراضية إلى false
                };

                await _doctorResponseRepository.AddAsync(doctorResponse);
                _unitOfWork.Commit(); // استخدام الأسلوب غير المتزامن

                var doctorResponseDto = new DoctorResponseDto
                {
                    Id = doctorResponse.Id,
                    PatientSymptomId = doctorResponse.PatientSymptomId,
                    DoctorId = doctorResponse.DoctorId,
                    ResponseText = doctorResponse.ResponseText,
                    CreatedAt = doctorResponse.CreatedAt,
                    IsNotified = doctorResponse.IsNotified
                };

                response.Message = "Success";
                response.Success = true;
                response.Data = doctorResponseDto;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "An error occurred while creating doctor response: " + ex.Message;
                if (ex.InnerException != null)
                {
                    response.Message += " Inner exception: " + ex.InnerException.Message;
                }
            }

            return response;
        }


        public async Task<IResponse<DoctorResponseWithUnreadCountDto>> GetUnreadDoctorResponsesByUserIdAsync(int userId, string lang)
        {
            var response = new Response<DoctorResponseWithUnreadCountDto>();
            try
            {
                var patientId = GetPatientIdByUSerId(userId);

                var patientSymptoms = await _patientSymptomsRepository.GetAll()
                   .Where(ps => ps.PatientId == patientId)
                   .ToListAsync();

                var patientSymptomIds = patientSymptoms.Select(ps => ps.Id).ToList();

                var doctorResponses = await _doctorResponseRepository.GetAll()
                   .Where(dr => patientSymptomIds.Contains(dr.PatientSymptomId))
                   .ToListAsync();

                var unreadCount = doctorResponses.Count(dr => dr.IsNotified == true);

                var doctorIds = doctorResponses.Select(dr => dr.DoctorId).Distinct().ToList();
                var doctors = await _DoctorRepository.GetAll()
                    .Where(d => doctorIds.Contains(d.Id))
                    .ToListAsync();

                var doctorResponseDtos = doctorResponses.Select(dr => new DoctorResponseWithDoctorNameDto
                {
                    Id = dr.Id,
                    PatientSymptomId = dr.PatientSymptomId,
                    DoctorId = dr.DoctorId,
                    ResponseText = dr.ResponseText,
                    CreatedAt = dr.CreatedAt,
                    IsNotified = dr.IsNotified,

                    DoctorName = lang == "ar"
                       ? doctors.FirstOrDefault(d => d.Id == dr.DoctorId)?.FullNameAr
                       : doctors.FirstOrDefault(d => d.Id == dr.DoctorId)?.FullName
                }).ToList();

                var result = new DoctorResponseWithUnreadCountDto
                {
                    Responses = doctorResponseDtos,
                    UnreadCount = unreadCount
                };

                response.Data = result;
                response.Success = true;
                response.Message = "Success";
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error retrieving unread doctor responses: " + ex.Message;
            }

            return response;
        }


        public async Task<IResponse<MarkAllResponsesDto>> MarkAllDoctorResponsesAsReadAsync(int userId)
        {
            var response = new Response<MarkAllResponsesDto>();
            try
            {
                var patientId = GetPatientIdByUSerId(userId);
                if (patientId == null)
                {
                    response.Success = false;
                    response.Message = "Patient not found for the provided userId.";
                    return response;
                }

                var patientSymptoms = await _patientSymptomsRepository.GetAll()
                   .Where(ps => ps.PatientId == patientId)
                   .ToListAsync();

                var patientSymptomIds = patientSymptoms.Select(ps => ps.Id).ToList();

                var unreadResponses = await _doctorResponseRepository.GetAll()
                   .Where(dr => dr.IsNotified == true && patientSymptomIds.Contains(dr.PatientSymptomId))
                   .ToListAsync();

                if (unreadResponses.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No unread notifications found.";
                    return response;
                }

                foreach (var responseItem in unreadResponses)
                {
                    responseItem.IsNotified = false;
                    _doctorResponseRepository.Update(responseItem);
                }

                _unitOfWork.Commit();

                var dto = new MarkAllResponsesDto
                {
                    Success = true,
                    Message = "All notifications marked as read.",
                    Count = unreadResponses.Count
                };

                response.Data = dto;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = "Error marking notifications as read: " + ex.Message;
            }

            return response;
        }

        #endregion
    }
}
