using AutoMapper;
using Castle.Core.Internal;
using Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using Org.BouncyCastle.Utilities.Net;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Patient;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class AppointmentBLL : BaseBLL, IAppointmentBLL
    {
        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private IRepository<Doctor> _doctorRepository;
        private IRepository<DoctorRate> _rateRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDoctorBLL _doctorBLL;
        private readonly IUserBLL _userBLL;
        private readonly INotificationService _notificationSrv;
        private IRepository<Patient> _patientRepository;
        private IRepository<User> _userRepository;

        private IRepository<PatientFavoirtDoctor> _patientFavoirtDoctorRepository;

        private IRepository<DoctorCertificate> _doctorCertificateRepository;
        private IRepository<DoctorDocument> _doctorDocumentRepository;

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
        private IRepository<Country> _countryRepository;
        private IRepository<Service> _serviceRepository;
        INotificationService notificationSrv;
        
        private IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        private IRepository<features> _featuresRepository;
         
        private IRepository<HealthEntityVideos> _healthEntityVideosRepository;
        private IRepository<Doctor_Videos> _doctor_VideosRepository;
        public AppointmentBLL(IMapper mapper, IRepository<PatientAppointment> patientAppointmentRepository, IUnitOfWork unitOfWork, IDoctorBLL doctorBLL,
            IRepository<Patient> patientRepository,
            INotificationService notificationSrv, IUserBLL userBLL, IRepository<Doctor> doctorRepository
            , IRepository<DoctorRate> rateRepository, IRepository<User> userRepository

              , IRepository<DoctorCertificate> doctorCertificateRepository,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository,
            IRepository<Specialist> SpecialistRepository,

            IRepository<HealthEntity> healthEntityRepository,
            IRepository<HealthEntityGallery> healthEntityGalleryRepository,
            IRepository<DoctorWorkingDay> doctorWorkingDayRepository,
            IRepository<DoctorMedicalExaminationType> doctorMedicalExaminationTypeRepository,
            IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<Day> dayRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IRepository<LegalDocumentType> legalDocumentTypeRepository,
            IRepository<HealthEntityPhone> healthEntityPhoneRepository,
            IRepository<HealthEntityService> healthEntityServiceRepository,
             IRepository<User> UserRepository,
            IRepository<ChangeLog> changeLogRepository,
            IRepository<ChangeLog_Details> changeLog_DetailsRepository,

            IRepository<HealthEntity_Offers> healthEntity_OffersRepository
            , IRepository<PatientFavoirtDoctor> patientFavoirtDoctorRepository
            , IRepository<Insurance_Companies> insurance_CompaniesRepository
            , IRepository<HealthEntity_InsuranceCompanies> healthEntity_InsuranceCompaniesRepository
            , IRepository<HealthEntityOffer_Images> healthEntityOffer_ImagesRepository,
            
          IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
         IRepository<SeniorityLevel> seniorityLevelRepository,

         IRepository<Area> areaRepository,
         IRepository<City> cityRepository,
         IRepository<Country> countryRepository,
         IRepository<Service> serviceRepository,
              IRepository<features> featuresRepository,
          IRepository<HealthEntityVideos> healthEntityVideosRepository,
         IRepository<Doctor_Videos> doctor_VideosRepository

            )
            : base(mapper)
        {
            _patientAppointmentRepository = patientAppointmentRepository;
            _doctorRepository = doctorRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _doctorBLL = doctorBLL;
            _userBLL = userBLL;

            _patientRepository = patientRepository;
            _rateRepository = rateRepository;
            _userRepository = userRepository;
            _changeLogRepository = changeLogRepository;
            _ChangeLog_DetailsRepository = changeLog_DetailsRepository;
            _SpecialistRepository = SpecialistRepository;
            _patientRepository = patientRepository;
            _patientFavoirtDoctorRepository = patientFavoirtDoctorRepository;
            _insurance_CompaniesRepository = insurance_CompaniesRepository;
            _healthEntity_InsuranceCompaniesRepository = healthEntity_InsuranceCompaniesRepository;
            _healthEntity_OffersRepository = healthEntity_OffersRepository;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _healthEntityGalleryRepository = healthEntityGalleryRepository;

            _seniorityLevelRepository = seniorityLevelRepository;
            _areaRepository = areaRepository;
            _cityRepository = cityRepository;
            _countryRepository = countryRepository;
            _serviceRepository = serviceRepository;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _notificationSrv = notificationSrv;
            _healthEntityVideosRepository = healthEntityVideosRepository;
           
            _featuresRepository = featuresRepository;
            _doctor_VideosRepository = doctor_VideosRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
        }


        public IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> GetDoctorSearchAppointment(DoctorSearchAppointmentInPutDto doctorSearchAppointmentInPutDto, string lang, int userId)
        {
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<PagedResultDto<DoctorSearchAppointmentOutPutDto>>();
            if (doctorId != null)
            {
                var FromDate = new DateTime(2000, 01, 01);
                var ToDate = new DateTime(2200, 01, 01);
                if (doctorSearchAppointmentInPutDto.FromDate != null && doctorSearchAppointmentInPutDto.FromDate != "")
                    FromDate = Convert.ToDateTime(doctorSearchAppointmentInPutDto.FromDate);
                if (doctorSearchAppointmentInPutDto.ToDate != null && doctorSearchAppointmentInPutDto.ToDate != "")
                    ToDate = Convert.ToDateTime(doctorSearchAppointmentInPutDto.ToDate);
                FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
                pagedDto.MaxResultCount = doctorSearchAppointmentInPutDto.MaxResultCount;
                pagedDto.SkipCount = doctorSearchAppointmentInPutDto.SkipCount;
                pagedDto.Lang = lang;
                pagedDto.Filter = "{";
                // pagedDto.Filter += "'doctorWorkingDayTime.doctorWorkingDay.healthEntityDoctor.healthEntityId' : {'value':'" + doctorSearchAppointmentInPutDto.ClinicId + "','operator':'Equals'},";

                if (doctorSearchAppointmentInPutDto.ClinicId != null && doctorSearchAppointmentInPutDto.ClinicId != 0)
                {
                    pagedDto.Filter += "'doctorWorkingDayTime.doctorWorkingDay.healthEntityDoctor.healthEntityId' : {'value':'" + doctorSearchAppointmentInPutDto.ClinicId + "','operator':'Equals'},";
                }
                if (!string.IsNullOrEmpty(doctorSearchAppointmentInPutDto.PatientName))
                {
                    doctorSearchAppointmentInPutDto.PatientName = doctorSearchAppointmentInPutDto.PatientName.Replace(' ', '*');
                    pagedDto.Filter += "'Patient.FullName' : {'value':'" + doctorSearchAppointmentInPutDto.PatientName + "','operator':'Contains'},";
                }
                if (doctorSearchAppointmentInPutDto.MedicalExaminationTypeId != null && doctorSearchAppointmentInPutDto.MedicalExaminationTypeId != 0)
                {

                    pagedDto.Filter += "'doctorWorkingDayTime.doctorWorkingDay.doctorMedicalExaminationType.medicalExaminationTypeId' : {'value':'" + doctorSearchAppointmentInPutDto.MedicalExaminationTypeId + "','operator':'Equals'},";
                }
                if (pagedDto.Filter.Length > 1)
                {
                    pagedDto.Filter += "}";
                }
                else
                {
                    pagedDto.Filter = null;
                }

                var result = GetPagedList<DoctorSearchAppointmentOutPutDto, PatientAppointment, string>(pagedDto, _patientAppointmentRepository, x => x.AppointmentDate.ToString(),
                       x => x.DoctorId == doctorId && (x.AppointmentDate >= FromDate && x.AppointmentDate <= ToDate), "ASC");

                response.Data = result;
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;

        }


        public IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> GetDoctorHistoryAppointment(PagedResultRequestDto pagedResultRequestDto, string lang, int userId)
        {
            var Ap2 = (from ap in _patientAppointmentRepository.GetAll()
                       join d in _doctorRepository.GetAll()
                       on ap.DoctorId equals d.Id
                       join wT in _doctorWorkingDayTimeRepository.GetAll()
                       on ap.DoctorWorkingDayTimeId equals wT.Id
                       join w in _doctorWorkingDayRepository.GetAll()
                       on wT.DoctorWorkingDayId equals w.Id
                       join HD in _healthEntityDoctorRepository.GetAll()
                       on d.Id equals HD.DoctorId
                       join H in _healthEntityRepository.GetAll()
                       on HD.HealthEntityId equals H.Id
                       join Du in _userRepository.GetAll()
                       on d.UserId equals Du.Id
                       join P in _patientRepository.GetAll()
                       on ap.PatientId equals P.Id
                       join Pu in _userRepository.GetAll()
                       on P.UserId equals Pu.Id
                       join HCity in _cityRepository.GetAll()
                       on H.CityId equals HCity.Id
                       join HArea in _areaRepository.GetAll()
                       on H.AreaId equals HArea.Id
                       join PCity in _cityRepository.GetAll() on P.CityId equals PCity.Id into PC
                       from PatCity in PC.DefaultIfEmpty()
                       join PArea in _areaRepository.GetAll() on P.AreaId equals PArea.Id into PA
                       from PatArea in PA.DefaultIfEmpty()
                       join CU in _userRepository.GetAll() on ap.CanceledBy_UserID equals CU.Id into Cuser
                       from Canceluser in Cuser.DefaultIfEmpty()
                       where w.HealthEntityDoctorId == HD.Id
                       select new TrafficReportDTO
                       {
                           AppointmentCancelDate = ap.IsCancel ? ap.ChangeStatusDate.Value.ToString("yyyy-MM-dd") : null,
                           AppointmentCanceledBy = ap.IsCancel ? Canceluser.Name : null,
                           AppointmentCancelTime = ap.IsCancel ? ap.ChangeStatusDate.Value.ToString("HH:mm") : null,
                           AppointmentDate = ap.AppointmentDate.ToString("yyyy-MM-dd"),
                           AppointmentId = ap.Id,
                           DoctorName = lang == "en" ? d.FullName.Replace("*", " ") : d.FullNameAr.Replace("*", " "),
                           ClinicCity = lang == "en" ? HCity.Name : HCity.NameAr,
                           ClinicArea = lang == "en" ? HArea.Name : HArea.NameAr,
                           DoctorPhone = Du.Phone,
                           PatientName = lang == "en" ? P.FullName.Replace("*", " ") : P.FullNameAr.Replace("*", " "),
                           PatientCity = lang == "en" ? PatCity.Name : PatCity.NameAr,
                           AppointmentTime = ap.AppointmentDate.ToString("HH:mm"),
                           ClinicName = lang == "en" ? H.Name : H.NameAr,
                           PatientArea = lang == "en" ? PatArea.Name : PatArea.NameAr,
                           Fees = wT.Fees,
                           Patientgender = lang == "en" ? P.Gender.Name : P.Gender.NameAr,
                           PatientPhone = Pu.Phone,
                           AppointmentType = lang == "en" ?
                           w.DoctorMedicalExaminationType.MedicalExaminationType.Name :
                           w.DoctorMedicalExaminationType.MedicalExaminationType.NameAr,

                           //AppointmentStatus=


                       }).ToList();



            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<DoctorSearchAppointmentOutPutDto>>();
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            if (doctorId != null)
            {
                var result = GetPagedList<DoctorSearchAppointmentOutPutDto, PatientAppointment, string>(pagedDto, _patientAppointmentRepository, x => x.AppointmentDate.ToString(),
                       x => x.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId == doctorId && (x.AppointmentDate < DateTime.Now.Date), "ASC");

                response.Data = result;
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;

        }

        public IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>> GetDoctorCurrentAppointment(PagedResultRequestDto pagedResultRequestDto, string lang, int userId, DateTime DateFrom, DateTime DateTo, int clinicId, int medicalTypeId, string PatientName, int DoctorID)
        {

            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<DoctorSearchAppointmentOutPutDto>>();
            int doctorId = 0;
            // var ToDate = DateTime.Now.Date.AddDays(1).AddMinutes(-1);
            if (DoctorID == 0)
                doctorId = _doctorBLL.GetDoctorIdByUSerId(userId).Value;
            else
                doctorId = DoctorID;
            if (doctorId != null)
            {
                var result = GetPagedList<DoctorSearchAppointmentOutPutDto, PatientAppointment, DateTime>(pagedDto, _patientAppointmentRepository, x => x.AppointmentDate,
                       x => (x.AppointmentDate.Date >= DateFrom && x.AppointmentDate.Date <= DateTo)
                       && x.DoctorId == doctorId
                       && (x.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == clinicId || clinicId == 0)
                       && (x.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalTypeId || medicalTypeId == 0)
                       && (string.IsNullOrWhiteSpace(PatientName) || (x.Patient.FullName.ToLower().Contains(PatientName.Trim().ToLower()) || x.Patient.FullNameAr.Contains(PatientName.Trim())))
                       , "DESC");

                response.Data = result;
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;

        }


        private bool CheckCanInactiveSchedual(SchedualCheckInputDto schedualCheckInputDto)
        {
            var haveAppointment = false;
            if (schedualCheckInputDto.SchedualId != null)
            {
                var existSchedual = _patientAppointmentRepository.Where(sa => sa.DoctorWorkingDayTimeId == schedualCheckInputDto.SchedualId && sa.AppointmentDate >= DateTime.Now && sa.IsCancel == false).ToList();
                if (existSchedual.Count > 0)
                {
                    haveAppointment = true;
                }

            }
            else
            {

            }
            return haveAppointment;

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
        public async Task<IResponse<OperationStatues>> CancelAppointment(CancelAppointmentDto cancelAppointmentDto, int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetByIdAsync(cancelAppointmentDto.AppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment Does not exist";
                }
                //else if (appointment.AppointmentDate < DateTime.Now.AddHours(3))
                //{
                //    response.Success = true;
                //    response.MessageCode = 201;
                //    response.Message = "Can not Cancel Appointment - only one hour remain till the Appointment";
                //}
                else
                {
                    //if (!string.IsNullOrWhiteSpace(appointment.Fawryrefnum))
                    //{
                    //    var rowdata = "+/IAAY2notiBHP5krjVCyg==" + appointment.Fawryrefnum +
                    //          appointment.Fees.ToString("0.00") + "26c56f1a-45aa-4fbd-8928-c11eca24d7a1";
                    //    var signature = ComputeSha256Hash(rowdata);

                    //    PostJson(_fawry_Setting.URL, new Fawrypay_Refund
                    //    {
                    //        merchantCode = _fawry_Setting.merchantCode,
                    //        referenceNumber = appointment.Fawryrefnum,
                    //        refundAmount = appointment.Fees.ToString("0.00"),
                    //        reason = cancelAppointmentDto.CancelReason ?? "",
                    //        signature = signature
                    //    });
                    //}
                    appointment.CancelReason = cancelAppointmentDto.CancelReason;
                    appointment.IsCancel = true;
                    appointment.CanceledBy_UserID = UserID;
                    appointment.CancelBy = (int)CancelBy.Doctor;
                    appointment.ChangeStatusDate = DateTime.Now.AddHours(3);

                    string title = " الغاء الموعد";
                    var user = _patientRepository.Where(a => a.Id == appointment.PatientId).FirstOrDefault().User;
                    var fcm = user.FCM;
                    var he = appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
                    var adress = he.City.NameAr + " - " + he.Area.NameAr + "- ";
                    if (he.Address != null)

                        adress += " الشارع " + he.Street + " ";
                    if (he.BlockNo != null)
                        adress += " رقم البلوك " + he.BlockNo + " ";
                    if (he.FloorNo != null)
                        adress += " رقم الدور " + he.FloorNo + " ";
                    if (he.ApartmentNo != null)
                        adress += " رقم الشقة " + he.ApartmentNo + " ";

                    if (fcm != null && fcm.Length > 10)
                    {
                        StringBuilder body = new StringBuilder();
                        body.Append(" لقد تم الغاء موعدك مع  ");
                        body.Append(" الدكتور : ");
                        body.Append(appointment.Doctor.FullNameAr);
                        body.AppendLine();
                        body.Append(" تاريخ الموعد : ");
                        body.Append(appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                        body.AppendLine();
                        body.Append(" العنوان ");
                        body.Append(adress);
                        body.Append(" برجاء اعادة الحجز ");



                        await _notificationSrv.Sendreminder(title, body.ToString(), fcm, user.Id);

                    }

                    response.Success = true;
                    response.MessageCode = 200;
                    if (user.UserTypeId == 2)
                    {
                        ChangeLogBLL bll = new ChangeLogBLL(_changeLogRepository, _ChangeLog_DetailsRepository, _doctorRepository, _userRepository, _doctorCertificateRepository,
                               _doctorSubSpecialistRepository, _doctorDocumentRepository, _healthEntityRepository, _healthEntityDoctorRepository,
                               _doctorWorkingDayTimeRepository, _SpecialistRepository, _seniorityLevelRepository, _legalDocumentTypeRepository,
                               _areaRepository, _cityRepository, _countryRepository, _serviceRepository, _insurance_CompaniesRepository, _healthEntity_InsuranceCompaniesRepository,
                              _healthEntityPhoneRepository, _healthEntityServiceRepository, _healthEntityGalleryRepository, _featuresRepository, _healthEntityFeaturesRepository,
                               _healthEntityVideosRepository, _doctor_VideosRepository, _mapper, _unitOfWork, null);

                        var AppointmentDTO = _mapper.Map<GetBookingInformationDetails>(appointment);
                        bll.CreateCreticalLog(AppointmentDTO, null, EnumChange.CancelAppointment, appointment.Id, UserID, "", "", 0);
                    }
                    _unitOfWork.Commit();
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
        public async Task<IResponse<OperationStatues>> CancelPatientAppointment(CancelPatientAppointment cancelAppointmentDto, int UserID, string lang)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetByIdAsync(cancelAppointmentDto.AppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment Does not exist";
                    return response;
                }

                var app = _patientAppointmentRepository
                    .Where(a => a.Id == appointment.Id)
                    .Include(a => a.Patient)
                    .ThenInclude(p => p.User)
                    .FirstOrDefault();

                if (app == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment details not found";
                    return response;
                }

                var he = app.DoctorWorkingDayTime?.DoctorWorkingDay?.HealthEntityDoctor?.HealthEntity;
                if (he == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Health entity details not found";
                    return response;
                }

                // Get doctor and patient with their user details
                var doctor = await _doctorRepository
                    .Where(d => d.Id == appointment.DoctorId)
                    .Include(d => d.User)
                    .FirstOrDefaultAsync();

                if (doctor?.User == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Doctor details not found";
                    return response;
                }

                var patient = app.Patient;
                if (patient?.User == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Patient details not found";
                    return response;
                }

                // Get language preferences
                bool isDoctorEnglish = lang == "en";
                bool isPatientEnglish = lang == "en";

                // Format address for notifications
                string FormatAddress(HealthEntity healthEntity, bool isEnglish)
                {
                    var cityName = isEnglish ? healthEntity.City?.Name : healthEntity.City?.NameAr;
                    var areaName = isEnglish ? healthEntity.Area?.Name : healthEntity.Area?.NameAr;
                    var address = $"{cityName} - {areaName} - ";

                    if (!string.IsNullOrEmpty(healthEntity.Address))
                    {
                        if (isEnglish)
                        {
                            if (!string.IsNullOrEmpty(healthEntity.Street))
                                address += healthEntity.Street;
                            if (!string.IsNullOrEmpty(healthEntity.BlockNo))
                                address += $", Block {healthEntity.BlockNo}";
                            if (healthEntity.FloorNo.HasValue)
                                address += $", Floor {healthEntity.FloorNo.Value}";
                            if (!string.IsNullOrEmpty(healthEntity.ApartmentNo))
                                address += $", Apartment {healthEntity.ApartmentNo}";
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(healthEntity.Street))
                                address += " الشارع " + healthEntity.Street + " ";
                            if (!string.IsNullOrEmpty(healthEntity.BlockNo))
                                address += " رقم البلوك " + healthEntity.BlockNo + " ";
                            if (healthEntity.FloorNo.HasValue)
                                address += " الدور " + healthEntity.FloorNo.Value + " ";
                            if (!string.IsNullOrEmpty(healthEntity.ApartmentNo))
                                address += " رقم الشقة " + healthEntity.ApartmentNo + " ";
                        }
                    }
                    return address;
                }

                string address = FormatAddress(he, isDoctorEnglish);

                // Update appointment status
                appointment.IsCancel = true;
                appointment.CanceledBy_UserID = UserID;
                appointment.CancelBy = (int)CancelBy.Patient;
                appointment.CancelReason = cancelAppointmentDto.CancelReason;
                appointment.ChangeStatusDate = DateTime.Now.AddHours(3);

                // Send notification to doctor
                if (!string.IsNullOrEmpty(doctor.User.FCM) && doctor.User.FCM.Length > 10)
                {
                    string doctorTitle = isDoctorEnglish ? "Appointment Cancellation" : "إلغاء الموعد";
                    var doctorBody = new StringBuilder();

                    if (isDoctorEnglish)
                    {
                        doctorBody.Append("The patient has canceled the appointment. ");
                        doctorBody.Append("Patient: ");
                        doctorBody.Append(patient.FullName.Replace("*"," "));
                        doctorBody.AppendLine();
                        doctorBody.Append("Appointment Date: ");
                        doctorBody.Append(appointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                        doctorBody.AppendLine();
                        doctorBody.Append("Address: ");
                        doctorBody.Append(address);
                        doctorBody.AppendLine();
                        doctorBody.Append("Please check your schedule.");
                    }
                    else
                    {
                        doctorBody.Append("لقد قام المريض بإلغاء الموعد. ");
                        doctorBody.Append("المريض: ");
                        doctorBody.Append(patient.FullNameAr.Replace("*", " "));
                        doctorBody.AppendLine();
                        doctorBody.Append("تاريخ الموعد: ");
                        doctorBody.Append(appointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                        doctorBody.AppendLine();
                        doctorBody.Append("العنوان: ");
                        doctorBody.Append(address);
                        doctorBody.AppendLine();
                        doctorBody.Append("برجاء مراجعة جدول مواعيدك.");
                    }

                    await _notificationSrv.Sendreminder(doctorTitle, doctorBody.ToString(), doctor.User.FCM, doctor.User.Id);
                }

                // Send notification to patient
                if (!string.IsNullOrEmpty(patient.User.FCM) && patient.User.FCM.Length > 10)
                {
                    string patientTitle = isPatientEnglish ? "Appointment Cancellation" : "إلغاء الموعد";
                    var patientBody = new StringBuilder();

                    if (isPatientEnglish)
                    {
                        patientBody.Append("Your appointment has been canceled. ");
                        patientBody.Append("Doctor: ");
                        patientBody.Append(doctor.FullName.Replace("*", " "));
                        patientBody.AppendLine();
                        patientBody.Append("Appointment Date: ");
                        patientBody.Append(appointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                        patientBody.AppendLine();
                        patientBody.Append("Address: ");
                        patientBody.Append(address);
                        patientBody.AppendLine();
                        patientBody.Append("Thank you for using our service.");
                    }
                    else
                    {
                        patientBody.Append("تم إلغاء موعدك. ");
                        patientBody.Append("الدكتور: ");
                        patientBody.Append(doctor.FullNameAr.Replace("*", " "));
                        patientBody.AppendLine();
                        patientBody.Append("تاريخ الموعد: ");
                        patientBody.Append(appointment.AppointmentDate.ToString("dd-MM-yyyy hh:mm tt"));
                        patientBody.AppendLine();
                        patientBody.Append("العنوان: ");
                        patientBody.Append(address);
                        patientBody.AppendLine();
                        patientBody.Append("شكراً لاستخدامك خدمتنا.");
                    }

                    await _notificationSrv.Sendreminder(patientTitle, patientBody.ToString(), patient.User.FCM, patient.User.Id);
                }

                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.Message = "Appointment cancelled successfully";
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
        private static bool PostJson(string uri, Fawrypay_Refund postParameters)
        {
            string payload = JsonConvert.SerializeObject(postParameters);


            var content = new StringContent(payload, Encoding.UTF8, "application/json");


            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, uri);// 
            request.Headers.Add("Accept", "application/json");
            request.Content = content;
            var response = client.SendAsync(request);

            if (response.Result.StatusCode == HttpStatusCode.OK)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public async Task<IResponse<GetBookingInformationDetails>> GetBookingdetails(int appointmentId)
        {
            var response = new Response<GetBookingInformationDetails>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetByIdAsync(appointmentId);
                response.Data = _mapper.Map<GetBookingInformationDetails>(appointment);

                _unitOfWork.Commit();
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


        public async Task<IResponse<List<GetPatientAppointmentDto>>> GetPatientAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null)
        {
            var response = new Response<List<GetPatientAppointmentDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.Patient.UserId == userId &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0));
                var output = new GetPatientAppointmentDto();


                response.Data = _mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang).OrderByDescending(a => a.AppointmentDate).ToList();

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
        public async Task<IResponse<GetPatientAppointmentDto>> GetLatestPatientAppointment(int userId, string lang)
        {
            var response = new Response<GetPatientAppointmentDto>();
            try
            {
                var latestAppointment = default(PatientAppointment);
                var latestDate = DateTime.MinValue;

                var appointments = await _patientAppointmentRepository.GetManyAsync(
           sa => sa.Patient.UserId == userId && sa.IsCancel == false && sa.IsCompleted == false
                 && sa.AppointmentDate > DateTime.Now
       );

                await foreach (var appointment in appointments)
                {
                    if (appointment.AppointmentDate > latestDate)
                    {
                        latestAppointment = appointment;
                        latestDate = appointment.AppointmentDate;
                    }
                }

                if (latestAppointment != null)
                {
                    response.Data = _mapper.Map<GetPatientAppointmentDto>(latestAppointment, opts => opts.Items["Lang"] = lang);
                    response.Success = true;
                    response.MessageCode = 200;
                }
                else
                {
                    response.Success = false;
                    response.MessageCode = 404;
                    response.Message = "No appointments found.";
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

        public async Task<IResponse<OperationStatues>> SendPatientAppointmentesForNotifications(string lang = "ar")
        {
            var response = new Response<OperationStatues>();
            try
            {
                var CompleteappointmentList = _patientAppointmentRepository.Where(a => a.IsCancel == false && (a.IsNoShow == false)
               && (a.IsCompleted == null || a.IsCompleted == false)
               && a.AppointmentDate < DateTime.Now.AddDays(-2));
                foreach (var item in CompleteappointmentList)
                {
                    item.IsCompleted = true;
                }

                _unitOfWork.Commit();
                var ReminderappointmentList = await _patientAppointmentRepository.GetManyAsync(a => a.NotifiedBefore24H == null
                     && (a.IsCancel == false) && (a.IsNoShow == false) && (a.IsCompleted == null || a.IsCompleted == false) && a.AppointmentDate < DateTime.Now.AddHours(26) && a.AppointmentDate > DateTime.Now);

                string arTitle = "تذكير بالموعد";
                string enTitle = "Appointment Reminder";

                var appointments = _mapper.Map<List<GetPatientAppointmentDto>>(ReminderappointmentList, opts => opts.Items["Lang"] = lang);

                foreach (var item in appointments)
                {
                    var patient = _patientRepository.Where(a => a.Id == item.PatientId).FirstOrDefault();
                    var user = patient?.User;
                    var isEnglish = lang?.ToLower() == "en";

                    var app = _patientAppointmentRepository
                        .Where(a => a.Id == item.AppointmentId)
                        .Include(a => a.DoctorWorkingDayTime)
                            .ThenInclude(d => d.DoctorWorkingDay)
                                .ThenInclude(d => d.HealthEntityDoctor)
                                    .ThenInclude(h => h.HealthEntity)
                                        .ThenInclude(h => h.City)
                        .Include(a => a.DoctorWorkingDayTime)
                            .ThenInclude(d => d.DoctorWorkingDay)
                                .ThenInclude(d => d.HealthEntityDoctor)
                                    .ThenInclude(h => h.HealthEntity)
                                        .ThenInclude(h => h.Area)
                        .FirstOrDefault();

                    if (app?.DoctorWorkingDayTime?.DoctorWorkingDay?.HealthEntityDoctor?.HealthEntity == null)
                        continue;

                    var he = app.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;

                    // Format address based on language
                    var address = isEnglish
                        ? $"{he.City?.Name} - {he.Area?.Name}"
                        : $"{he.City?.NameAr} - {he.Area?.NameAr}";

                    if (!string.IsNullOrEmpty(he.Street))
                        address += isEnglish
                            ? $", {he.Street}"
                            : $" - الشارع {he.Street}";
                    if (!string.IsNullOrEmpty(he.BlockNo))
                        address += isEnglish
                            ? $", Block {he.BlockNo}"
                            : $" - بلوك {he.BlockNo}";
                    if (he.FloorNo.HasValue)
                        address += isEnglish
                            ? $", Floor {he.FloorNo}"
                            : $" - الدور {he.FloorNo}";
                    if (!string.IsNullOrEmpty(he.ApartmentNo))
                        address += isEnglish
                            ? $", Apartment {he.ApartmentNo}"
                            : $" - شقة {he.ApartmentNo}";

                    if (user != null)
                    {
                        var fcm = user.FCM;
                        if (fcm != null && fcm.Length > 10)
                        {
                            StringBuilder body = new StringBuilder();
                            string titleToUse = isEnglish ? enTitle : arTitle;

                            if (isEnglish)
                            {
                                body.AppendLine("Dear Patient,");
                                body.Append("You have an appointment with Dr. ");
                                body.AppendLine(item.DoctorName);
                                body.Append("Date: ");
                                body.AppendLine(item.AppointmentDate.ToString("dddd, MMMM dd, yyyy hh:mm tt", CultureInfo.InvariantCulture));
                                body.Append("Address: ");
                                body.AppendLine(address);
                                body.Append("Please arrive 15 minutes before your appointment time.");
                            }
                            else
                            {
                                body.AppendLine("عزيزي/عزيزتي المريض،");
                                body.Append("لديك موعد مع د. ");
                                body.AppendLine(item.DoctorName);
                                body.Append("التاريخ: ");
                                body.AppendLine(item.AppointmentDate.ToString("dddd, dd MMMM yyyy hh:mm tt", CultureInfo.InvariantCulture));
                                body.Append("العنوان: ");
                                body.AppendLine(address);
                                body.Append("نرجو الحضور قبل الموعد بربع ساعة");
                            }

                            await _notificationSrv.Sendreminder(titleToUse, body.ToString(), fcm, user.Id);

                            var appointmentToUpdate = await _patientAppointmentRepository.GetByIdAsync(item.AppointmentId);
                            if (appointmentToUpdate != null)
                            {
                                appointmentToUpdate.NotifiedBefore24H = true;
                                 _unitOfWork.Commit();
                            }
                        }
                    }
                }

                // Handle the second set of notifications (3-hour reminder)
                var ReminderappointmentList2 = await _patientAppointmentRepository.GetManyAsync(a =>
                    (a.IsCancel == false) &&
                    (a.IsNoShow == false) &&
                    (a.IsCompleted == null || a.IsCompleted == false) &&
                    a.AppointmentDate <= DateTime.Now.AddHours(3).AddMinutes(-5) &&
                    (a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationTypeId == 3 ||
                     a.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationTypeId == 4));

                appointments = _mapper.Map<List<GetPatientAppointmentDto>>(ReminderappointmentList2, opts => opts.Items["Lang"] = lang);

                foreach (var item in appointments)
                {
                    var patient = _patientRepository.Where(a => a.Id == item.PatientId).FirstOrDefault();
                    var user = patient?.User;
                    var isEnglish = lang?.ToLower() == "en";

                    var app = _patientAppointmentRepository
                        .Where(a => a.Id == item.AppointmentId)
                        .Include(a => a.DoctorWorkingDayTime)
                            .ThenInclude(d => d.DoctorWorkingDay)
                                .ThenInclude(d => d.HealthEntityDoctor)
                                    .ThenInclude(h => h.HealthEntity)
                                        .ThenInclude(h => h.City)
                        .Include(a => a.DoctorWorkingDayTime)
                            .ThenInclude(d => d.DoctorWorkingDay)
                                .ThenInclude(d => d.HealthEntityDoctor)
                                    .ThenInclude(h => h.HealthEntity)
                                        .ThenInclude(h => h.Area)
                        .FirstOrDefault();

                    if (app?.DoctorWorkingDayTime?.DoctorWorkingDay?.HealthEntityDoctor?.HealthEntity == null)
                        continue;

                    var he = app.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;

                    // Format address based on language
                    var address = isEnglish
                        ? $"{he.City?.Name} - {he.Area?.Name}"
                        : $"{he.City?.NameAr} - {he.Area?.NameAr}";

                    if (!string.IsNullOrEmpty(he.Street))
                        address += isEnglish
                            ? $", {he.Street}"
                            : $" - الشارع {he.Street}";
                    if (!string.IsNullOrEmpty(he.BlockNo))
                        address += isEnglish
                            ? $", Block {he.BlockNo}"
                            : $" - بلوك {he.BlockNo}";
                    if (he.FloorNo.HasValue)
                        address += isEnglish
                            ? $", Floor {he.FloorNo}"
                            : $" - الدور {he.FloorNo}";
                    if (!string.IsNullOrEmpty(he.ApartmentNo))
                        address += isEnglish
                            ? $", Apartment {he.ApartmentNo}"
                            : $" - شقة {he.ApartmentNo}";

                    if (user != null)
                    {
                        var fcm = user.FCM;
                        if (fcm != null && fcm.Length > 10)
                        {
                            StringBuilder body = new StringBuilder();
                            string titleToUse = isEnglish ? enTitle : arTitle;

                            if (isEnglish)
                            {
                                body.AppendLine("Reminder: Your appointment is in 3 hours");
                                body.Append("Doctor: Dr. ");
                                body.AppendLine(item.DoctorName);
                                body.Append("Date: ");
                                body.AppendLine(item.AppointmentDate.ToString("dddd, MMMM dd, yyyy hh:mm tt", CultureInfo.InvariantCulture));
                                body.Append("Address: ");
                                body.AppendLine(address);
                                body.Append("Please don't be late.");
                            }
                            else
                            {
                                body.AppendLine("تذكير: موعدك بعد 3 ساعات");
                                body.Append("الدكتور: د. ");
                                body.AppendLine(item.DoctorName);
                                body.Append("التاريخ: ");
                                body.AppendLine(item.AppointmentDate.ToString("dddd, dd MMMM yyyy hh:mm tt", CultureInfo.InvariantCulture));
                                body.Append("العنوان: ");
                                body.AppendLine(address);
                                body.Append("نرجو عدم التأخير");
                            }

                            await _notificationSrv.Sendreminder(titleToUse, body.ToString(), fcm, user.Id);
                        }
                    }
                }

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
        public async Task<IResponse<List<GetPatientAppointmentDto>>> GetPatientAppointmentIsSeen(int userId)
        {

            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<List<GetPatientAppointmentDto>>();
            if (doctorId != null)
            {
                var appointment = _patientAppointmentRepository.GetAll().Where(s => s.DoctorId == doctorId).OrderByDescending(a => a.Id).ToList();
                response.Data = _mapper.Map<List<GetPatientAppointmentDto>>(appointment);
                foreach (var item in appointment)
                {
                    item.IsSeen = true;
                }
                _unitOfWork.Commit();

            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }
        public async Task<IResponse<GetNewPatientAppointment>> GetNewNotificationCount(int userId)
        {

            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId);
            var response = new Response<GetNewPatientAppointment>();

            if (doctorId != null)
            {
                var appointment = _patientAppointmentRepository.GetAll().Where(s => s.DoctorId == doctorId).Where(a => a.IsSeen == null || a.IsSeen == false).Count();
                var count = new GetNewPatientAppointment();
                count.NewNotificationCount = appointment;
                response.Data = _mapper.Map<GetNewPatientAppointment>(count);
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }


        public async Task<IResponse<List<GetPatientAppointmentDto>>> GetBookedAppointmentes(int doctorWorkingDayTimeId, string lang, DateTime bookingDate)
        {
            var response = new Response<List<GetPatientAppointmentDto>>();
            try
            {
                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.DoctorWorkingDayTimeId == doctorWorkingDayTimeId && (sa.AppointmentDate.Date == bookingDate.Date));
                response.Data = _mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang);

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


        public async Task<IResponse<OperationStatues>> ChangeAppointmentStatus(AppointmentStatusDto appointmentStatusDto)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetByIdAsync(appointmentStatusDto.AppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment Does not exist";
                }
                else
                {
                    if (appointmentStatusDto.StatusID == (int)AppointmentStatus.NoShow)
                    {
                        appointment.IsNoShow = true;
                    }
                    else if (appointmentStatusDto.StatusID == (int)AppointmentStatus.Completed)
                    {
                        appointment.IsCompleted = true;
                        appointment.CompleteAction = 1;
                    }
                    appointment.ChangeStatusDate = DateTime.Now.AddHours(3);

                    _unitOfWork.Commit();
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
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

        public async Task<IResponse<List<GetPatientAppointmentDto>>> GetUpcomingAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null)
        {
            var response = new Response<List<GetPatientAppointmentDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.Patient.UserId == userId &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0) && sa.AppointmentDate > DateTime.Now && sa.IsCancel == false);
                var output = new GetPatientAppointmentDto();


                var list = _mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang).OrderByDescending(a => a.AppointmentDate).ToList();
                //foreach (var item in list)
                //{ 
                //    var doctID = item.DoctorId;
                //    var rateAvg = _rateRepository.Where(a => a.DoctorId == doctID).ToList();

                //    .Average(a => a.Rate);
                //    item.AvgRate = rateAvg;
                //}
                response.Data = list;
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

        public async Task<IResponse<List<GetPatientAppointmentDto>>> GetMedicalHistoryAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null)
        {
            var response = new Response<List<GetPatientAppointmentDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.Patient.UserId == userId &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0) && sa.IsCompleted == true);
                var output = new GetPatientAppointmentDto();


                response.Data = _mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang);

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

        public async Task<IResponse<List<GetPatientAppointmentDto>>> GetCanceledAppointmentes(int userId, string lang, int? medicalExaminationTypeId = null)
        {
            var response = new Response<List<GetPatientAppointmentDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.Patient.UserId == userId &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0) && sa.IsCancel == true);
                var output = new GetPatientAppointmentDto();


                response.Data = _mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang);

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

        public async Task<IResponse<PagedResultDto<DoctorSearchAppointmentOutPutDto>>> GetDoctorCurrentAppointmentByCs(GetCurrentAppointmentByCsDto currentAppointmentByCsDto, string lang, int userId)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = currentAppointmentByCsDto.MaxResultCount;
            pagedDto.SkipCount = currentAppointmentByCsDto.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<DoctorSearchAppointmentOutPutDto>>();
            // var ToDate = DateTime.Now.Date.AddDays(1).AddMinutes(-1);
            var doctorId = _doctorBLL.GetDoctorIdByUSerId(userId).Value;

            if (doctorId != null)
            {
                var result = GetPagedList<DoctorSearchAppointmentOutPutDto, PatientAppointment, DateTime>(pagedDto, _patientAppointmentRepository, x => x.AppointmentDate,
                       x => (x.AppointmentDate.Date >= currentAppointmentByCsDto.DateFrom && x.AppointmentDate.Date <= currentAppointmentByCsDto.DateTo)
                       && x.DoctorId == doctorId
                       && (x.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == currentAppointmentByCsDto.clinicId || currentAppointmentByCsDto.clinicId == 0 || currentAppointmentByCsDto.clinicId == null)
                       && (x.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == currentAppointmentByCsDto.medicalTypeId || currentAppointmentByCsDto.medicalTypeId == 0 || currentAppointmentByCsDto.medicalTypeId == null)
                       && (string.IsNullOrWhiteSpace(currentAppointmentByCsDto.PatientName) || (x.Patient.FullName.ToLower().Contains(currentAppointmentByCsDto.PatientName.Trim().ToLower()) || x.Patient.FullNameAr.Contains(currentAppointmentByCsDto.PatientName.Trim())))
                       , "DESC");

                response.Data = result;
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.CreateDoctorProfileFirst;
                response.MessageCode = 400;
            }
            return response;
        }

        public async Task<IResponse<PagedResultDto<DoctorSearchAppointmentOutPutPolyClinicDto>>> GetDoctorCurrentAppointmentPolyclinic(GetCurrentAppointmentPolyClinicDto currentAppointmentDto, string lang)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = currentAppointmentDto.MaxResultCount;
            pagedDto.SkipCount = currentAppointmentDto.SkipCount;
            pagedDto.Lang = lang;

            var response = new Response<PagedResultDto<DoctorSearchAppointmentOutPutPolyClinicDto>>();
           
            var FromDate = new DateTime(2000, 01, 01);
            var ToDate = new DateTime(2200, 01, 01);
            if (currentAppointmentDto.DateFrom != null)
                FromDate = Convert.ToDateTime(currentAppointmentDto.DateFrom);
            if (currentAppointmentDto.DateTo != null)
                ToDate = Convert.ToDateTime(currentAppointmentDto.DateTo);






            var App = from app in _patientAppointmentRepository.Where(sa => sa.AppointmentDate.Date >= FromDate
                      && sa.AppointmentDate.Date <= ToDate &&
                      (string.IsNullOrWhiteSpace(currentAppointmentDto.PatientName) || 
                      sa.Patient.FullName.ToLower().Contains(currentAppointmentDto.PatientName.Trim().ToLower())))
                      join doc in _doctorRepository.GetAll() on app.DoctorId equals doc.Id
                      join hd in _healthEntityDoctorRepository.GetAll() on doc.Id equals hd.DoctorId
                      join h in _healthEntityRepository.Where(a => a.Poly_infoID == currentAppointmentDto.PolyInfoID)
                      on hd.HealthEntityId equals h.Id
                      select new { app, doc, h, hd };
            if (currentAppointmentDto.clinicId.HasValue)
                App = App.Where(a => a.h.Id == currentAppointmentDto.clinicId.Value);
            if (currentAppointmentDto.DoctorID.HasValue)
                App = App.Where(a => a.doc.Id == currentAppointmentDto.DoctorID.Value);


            var list = App.Select(a=>a.app) .Skip(currentAppointmentDto.SkipCount).Take(currentAppointmentDto.MaxResultCount).ToList();
           var res= _mapper.Map<List<DoctorSearchAppointmentOutPutPolyClinicDto>>
                   (list, opts => opts.Items["Lang"] = lang);


            //ret.ClinicId = clinicID;

            response.Data = new PagedResultDto<DoctorSearchAppointmentOutPutPolyClinicDto>();
            response.Data.Items = res;
            response.Data.TotalCount = App.Count();


            

            return response;
        }

        public async Task<IResponse<OperationStatues>> EditPatientAppointment(EditPatientAppointment editAppointmentDto, int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetByIdAsync(editAppointmentDto.AppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment Does not exist";
                }
                else
                {
                    appointment.IsCancel = false;
                    appointment.DoctorWorkingDayTimeId = editAppointmentDto.DoctorWorkingDayTimeId;
                    appointment.AppointmentDate = editAppointmentDto.AppointmentDate;
                    appointment.EditedBy_UserID = UserID;
                    _unitOfWork.Commit();
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.MessageCode = 200;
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
        public async Task<IResponse<List<GetPatientAppointmentCSDto>>> GetUpcomingAppointmentesCS(int patientID, string lang, int? medicalExaminationTypeId)
        {
            var response = new Response<List<GetPatientAppointmentCSDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.PatientId == patientID &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0) && sa.AppointmentDate > DateTime.Now && sa.IsCancel == false);
                var output = new GetPatientAppointmentCSDto();


                var list = _mapper.Map<List<GetPatientAppointmentCSDto>>(appointmentList, opts => opts.Items["Lang"] = lang).OrderByDescending(a => a.AppointmentDate).ToList();
                foreach (var item in list)
                {
                    if (item.BookedBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.BookedBy_UserID).FirstOrDefault();

                        item.BookedBy_UserName = user.Name.Replace("*", " ");

                    }
                    if (item.EditedBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.EditedBy_UserID).FirstOrDefault();

                        item.EditedBy_UserName = user.Name.Replace("*", " ");

                    }
                    if (item.CanceledBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.CanceledBy_UserID).FirstOrDefault();

                        item.CanceledBy_UserName = user.Name.Replace("*", " ");

                    }

                }
                response.Data = list;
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

        public async Task<IResponse<List<GetPatientAppointmentCSDto>>> GetCanceledAppointmentesCS(int patientID, string lang, int? medicalExaminationTypeId)
        {
            var response = new Response<List<GetPatientAppointmentCSDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.PatientId == patientID &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0) && sa.IsCancel == true);
                var output = new GetPatientAppointmentCSDto();
                var list = _mapper.Map<List<GetPatientAppointmentCSDto>>(appointmentList, opts => opts.Items["Lang"] = lang).OrderByDescending(a => a.AppointmentDate).ToList();
                foreach (var item in list)
                {
                    if (item.BookedBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.BookedBy_UserID).FirstOrDefault();

                        item.BookedBy_UserName = user.Name.Replace("*", " ");

                    }
                    if (item.EditedBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.EditedBy_UserID).FirstOrDefault();

                        item.EditedBy_UserName = user.Name.Replace("*", " ");

                    }
                    if (item.CanceledBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.CanceledBy_UserID).FirstOrDefault();

                        item.CanceledBy_UserName = user.Name.Replace("*", " ");

                    }

                }

                response.Data = list; //_mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang);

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

        public async Task<IResponse<List<GetPatientAppointmentCSDto>>> GetMedicalHistoryAppointmentesCS(int patientID, string lang, int? medicalExaminationTypeId)
        {
            var response = new Response<List<GetPatientAppointmentCSDto>>();
            try
            {

                var appointmentList = await _patientAppointmentRepository.GetManyAsync(sa => sa.PatientId == patientID &&
                (sa.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId == medicalExaminationTypeId
                || medicalExaminationTypeId == null || medicalExaminationTypeId == 0) && sa.IsCompleted == true);
                var output = new GetPatientAppointmentCSDto();
                var list = _mapper.Map<List<GetPatientAppointmentCSDto>>(appointmentList, opts => opts.Items["Lang"] = lang).OrderByDescending(a => a.AppointmentDate).ToList();
                foreach (var item in list)
                {
                    if (item.BookedBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.BookedBy_UserID).FirstOrDefault();

                        item.BookedBy_UserName = user.Name.Replace("*", " ");

                    }
                    if (item.EditedBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.EditedBy_UserID).FirstOrDefault();

                        item.EditedBy_UserName = user.Name.Replace("*", " ");

                    }
                    if (item.CanceledBy_UserID != null)
                    {
                        var user = _userRepository.Where(a => a.Id == item.CanceledBy_UserID).FirstOrDefault();

                        item.CanceledBy_UserName = user.Name.Replace("*", " ");

                    }

                }

                response.Data = list; //_mapper.Map<List<GetPatientAppointmentDto>>(appointmentList, opts => opts.Items["Lang"] = lang);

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

        public async Task<IResponse<OperationStatues>> CancelPatientAppointmentCS(CancelPatientAppointmentCS cancelAppointmentDto, int UserID)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var appointment = await _patientAppointmentRepository.GetByIdAsync(cancelAppointmentDto.AppointmentId);
                if (appointment == null)
                {
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Appointment Does not exist";
                }
                //else if (appointment.AppointmentDate < DateTime.Now.AddHours(3))
                //{
                //    response.Success = false;
                //    response.MessageCode = 400;
                //    response.Message = "Can not Cancel Appointment - only one hour remain till the Appointment";
                //}
                else
                {
                    var app = _patientAppointmentRepository.Where(a => a.Id == appointment.Id).FirstOrDefault();
                    var he = app.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity;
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
                    appointment.CanceledBy_UserID = UserID;
                    appointment.CancelBy = (int)CancelBy.CS;
                    appointment.CancelReason = cancelAppointmentDto.CancelReason;
                    appointment.ChangeStatusDate = DateTime.Now.AddHours(3);
                    string title = " الغاء الموعد";
                    User user = null;
                    StringBuilder body = new StringBuilder();
                    if (cancelAppointmentDto.CancelOnBehafeOf == 1)
                    {
                        user = _patientRepository.Where(a => a.Id == appointment.PatientId).FirstOrDefault().User;
                        body.Append(" لقد تم الغاء موعدك مع  ");
                        body.Append(" الدكتور : ");
                        body.Append(appointment.Doctor.FullNameAr);
                        body.AppendLine();
                        body.Append(" تاريخ الموعد : ");
                        body.Append(appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                        body.AppendLine();
                        body.Append(" العنوان ");
                        body.Append(adress);
                        body.Append(" برجاء اعادة الحجز ");
                    }
                    else
                    {
                        user = _doctorRepository.Where(a => a.Id == appointment.DoctorId).FirstOrDefault().User;
                        body.Append("لقد قام المريض بالغاء الموعد   ");
                        body.Append(" المريض ");

                        body.Append(appointment.Patient.FullNameAr);
                        body.AppendLine();
                        body.Append(" تاريخ الموعد : ");
                        body.Append(appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt"));
                        body.AppendLine();

                        body.Append(" العنوان ");
                        body.Append(adress);
                        body.AppendLine();
                        body.Append(" برجاء مراجعة جدول مواعيدك ");
                    }
                    var fcm = user.FCM;

                    if (fcm != null && fcm.Length > 10)
                    {
                        await _notificationSrv.Sendreminder(title, body.ToString(), fcm, user.Id);

                    }



                    _unitOfWork.Commit();
                    response.Data = new OperationStatues { Statues = true };
                    response.Success = true;
                    response.Message = "App Date=" + appointment.AppointmentDate.ToString("yyyy-MM-dd hh:mm tt") + "Date now=" + DateTime.Now.ToString("yyyy-MM-dd hh:mm tt");
                    response.MessageCode = 200;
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

        public IResponse<PagedResultDto<GetBookingInformationDetails>> GetAllAppointments(PagedResultRequestDto pagedResultRequestDto, string lang)
        {
            var Appointments = _patientAppointmentRepository.GetAll().OrderByDescending(a => a.AppointmentDate);


            int TotalCount = Appointments.Count();

            //var list = new List<DoctorSearchOutputDto>();
            // var list2 = new List<DoctorSearchOutputDtoWithRelatedArea>();

            var list = Appointments.Skip(pagedResultRequestDto.SkipCount).Take(pagedResultRequestDto.MaxResultCount);
            //FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            //pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            //pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            //pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<GetBookingInformationDetails>>();

            //    var result = GetPagedList<DoctorSearchAppointmentOutPutDto, PatientAppointment, string>(pagedDto, _patientAppointmentRepository, x => x.AppointmentDate.ToString(),null
            //           , "DESC");
            var data = _mapper.Map<List<GetBookingInformationDetails>>(list, opts => opts.Items["Lang"] = lang);
            var res = new PagedResultDto<GetBookingInformationDetails>();

            res.Items = data.ToList();
            res.TotalCount = TotalCount;
            response.Data = res;

            return response;
        }

        public async Task<IResponse<PagedResultDto<GetBookingInformationDetails>>> GetAllAppointmentss(GetAllAppointmentCS getAllAppointmentCS, string lang)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = getAllAppointmentCS.MaxResultCount;
            pagedDto.SkipCount = getAllAppointmentCS.SkipCount;
            var response = new Response<PagedResultDto<GetBookingInformationDetails>>();
            var result = GetPagedList<GetBookingInformationDetails, PatientAppointment, long>(pagedDto, _patientAppointmentRepository, x => x.Id, x => (x.Patient.AreaId == getAllAppointmentCS.PatientAreaId || getAllAppointmentCS.PatientAreaId == null || getAllAppointmentCS.PatientAreaId == 0)
            && (x.MedicalExaminationTypeID == getAllAppointmentCS.MedicalService || getAllAppointmentCS.MedicalService == null || getAllAppointmentCS.MedicalService == 0)
            && (x.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.AreaId == getAllAppointmentCS.ClinicAreaId || getAllAppointmentCS.ClinicAreaId == null || getAllAppointmentCS.ClinicAreaId == 0)
            && (x.Doctor.SpecialistId == getAllAppointmentCS.DoctorSpeciality || getAllAppointmentCS.DoctorSpeciality == null || getAllAppointmentCS.DoctorSpeciality == 0)
            && (x.Doctor.SeniorityLevelId == getAllAppointmentCS.DoctorSeniority || getAllAppointmentCS.DoctorSeniority == null || getAllAppointmentCS.DoctorSeniority == 0)
           && (string.IsNullOrWhiteSpace(getAllAppointmentCS.Search) || (x.Doctor.FullName.ToLower().Contains(getAllAppointmentCS.Search.Trim().ToLower()) || x.Doctor.FullNameAr.Contains(getAllAppointmentCS.Search.Trim())))
           && (string.IsNullOrWhiteSpace(getAllAppointmentCS.DoctorPhone) || (x.Doctor.User.Phone.Contains(getAllAppointmentCS.DoctorPhone)))
           && (string.IsNullOrWhiteSpace(getAllAppointmentCS.PatientPhone) || (x.Patient.User.Phone.Contains(getAllAppointmentCS.PatientPhone)))
           , "DESC");

            

            response.Data = result;
            return response;
        }


    }
}
