using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Extensions;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.DoctorVacations;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class ChangeLogBLL : BaseBLL, IChangeLogBLL
    {
        private IRepository<ChangeLog> _changeLogRepository;
        private IRepository<ChangeLog_Details> _changeLogDetRepository;
        private readonly IMapper _mapper;
        private IRepository<Doctor> _doctorRepository;
        private IRepository<User> _userRepository;
        private IRepository<DoctorCertificate> _doctorCertificateRepository;
        private IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private IRepository<DoctorDocument> _doctordocumentsRepository;
        private IRepository<HealthEntity> _healthEntityRepository;
        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private IRepository<Specialist> _specialistRepository;
        private IRepository<SeniorityLevel> _seniorityLevelRepository;
        private IRepository<LegalDocumentType> _legalDocumentTypeRepository;
        private IRepository<Area> _areaRepository;
        private IRepository<City> _cityRepository;
        private IRepository<Country> _countryRepository;
        private IRepository<Service> _serviceRepository;
        private IRepository<Insurance_Companies> _insurance_CompaniesRepository;
        private IRepository<HealthEntity_InsuranceCompanies> _healthEntity_InsuranceCompanies;
        private IRepository<HealthEntityPhone> _healthEntityPhoneRepository;
        private IRepository<HealthEntityService> _healthEntityServiceRepository;
        private IRepository<HealthEntityGallery> _healthEntityGalleryRepository;
        private IRepository<features> _FeaturesRepository;
        private IRepository<HealthEntityFeatures> _healthEntityFeaturesRepository;
        IRepository<HealthEntityVideos> _healthEntityVideosRepository;
        IRepository<Doctor_Videos> _doctor_VideosRepository;
        private readonly IUnitOfWork _unitOfWork;
        public ChangeLogBLL(IRepository<ChangeLog> changeLogRepository, IRepository<ChangeLog_Details> changeLogDetRepository,
            IRepository<Doctor> doctorRepository, IRepository<User> userRepository,
            IRepository<DoctorCertificate> doctorCertificateRepository,
            IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository, IRepository<DoctorDocument> doctordocumentsRepository,
            IRepository<HealthEntity> healthEntityRepository, IRepository<HealthEntityDoctor> healthEntityDoctorRepository,
            IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository,
            IRepository<Specialist> specialistRepository,
            IRepository<SeniorityLevel> seniorityLevelRepository,
            IRepository<LegalDocumentType> legalDocumentTypeRepository,
            IRepository<Area> areaRepository,
             IRepository<City> cityRepository,
            IRepository<Country> countryRepository,
            IRepository<Service> serviceRepository,
         IRepository<Insurance_Companies> insurance_CompaniesRepository,
         IRepository<HealthEntity_InsuranceCompanies> healthEntity_InsuranceCompanies,
         IRepository<HealthEntityPhone> healthEntityPhoneRepository,
         IRepository<HealthEntityService> healthEntityServiceRepository,
         IRepository<HealthEntityGallery> healthEntityGalleryRepository,
             IRepository<features> FeaturesRepository,
          IRepository<HealthEntityFeatures> healthEntityFeaturesRepository,
              IRepository<HealthEntityVideos> healthEntityVideosRepository,
          IRepository<Doctor_Videos> doctor_VideosRepository,


                 IMapper mapper, IUnitOfWork unitOfWork) : base(mapper)
        {
            _changeLogRepository = changeLogRepository;
            _changeLogDetRepository = changeLogDetRepository;
            _doctorRepository = doctorRepository;
            _userRepository = userRepository;
            _doctorCertificateRepository = doctorCertificateRepository;
            _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
            _doctordocumentsRepository = doctordocumentsRepository;
            _healthEntityRepository = healthEntityRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _specialistRepository = specialistRepository;
            _seniorityLevelRepository = seniorityLevelRepository;
            _legalDocumentTypeRepository = legalDocumentTypeRepository;
            _areaRepository = areaRepository;
            _countryRepository = countryRepository;
            _serviceRepository = serviceRepository;
            _cityRepository = cityRepository;
            _insurance_CompaniesRepository = insurance_CompaniesRepository;
            _healthEntityPhoneRepository = healthEntityPhoneRepository;
            _healthEntityServiceRepository = healthEntityServiceRepository;
            _healthEntityGalleryRepository = healthEntityGalleryRepository;
            _healthEntity_InsuranceCompanies = healthEntity_InsuranceCompanies;
            _FeaturesRepository = FeaturesRepository;
            _healthEntityFeaturesRepository = healthEntityFeaturesRepository;
            _doctor_VideosRepository = doctor_VideosRepository;
            _healthEntityVideosRepository = healthEntityVideosRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        //status = 0 New
        //Status=1 Approve
        // Status=2 Reject
        public void CreateLog(object NewEntity, object OldEntity, EnumChange EntityType, int PK, int UserID, string imageURL, string Email = "", int IsApproved = 0)
        {
            if (EntityType == EnumChange.Doctor)
            {

                if (OldEntity != null)
                {
                    if (NewEntity is CreateExtraInfo)
                    {
                        var newDoctor = (CreateExtraInfo)NewEntity;
                        var OldDoctor = (Doctor)OldEntity;
                        var doctorEntityOld = _doctorRepository.Get(doc => doc.UserId == UserID);
                        CreateDoctorLogExtraInfo(newDoctor, OldDoctor, PK, UserID, imageURL, Email, IsApproved);
                    }
                    else
                    {
                        var newDoctor = (UpdateDoctorProfileDto)NewEntity;
                        var OldDoctor = (Doctor)OldEntity;
                        var doctorEntityOld = _doctorRepository.Get(doc => doc.UserId == UserID);
                        CreateDoctorLog(newDoctor, OldDoctor, PK, UserID, imageURL, Email, IsApproved);
                    }
                }
                else
                {
                    if (NewEntity is UpdateDoctorProfileDto)
                    {

                    }
                    else
                    {
                        var newDoctor = (createProfileDto)NewEntity;
                        CreateDoctorLog_insert(newDoctor, UserID, imageURL);

                    }
                }
            }
            if (EntityType == EnumChange.Clinic)
            {

                if (OldEntity != null)
                {
                    if (NewEntity is CreateExtraInfoInHealthEntityDto)
                    {
                        var newClinic = (CreateExtraInfoInHealthEntityDto)NewEntity;
                        var OldClinic = (HealthEntity)OldEntity;
                        CreateClinicExtraLog(newClinic, OldClinic, PK, UserID, imageURL);
                    }

                    else
                    {
                        var newClinic = (UpdateHealthEntityDoctorDto)NewEntity;
                        var OldClinic = (HealthEntity)OldEntity;
                        CreateClinicLog(newClinic, OldClinic, PK, UserID, imageURL);
                    }
                }
                else
                {

                    var newClinic = (CreateHealthEntityDoctorDto)NewEntity;
                    CreateClinicLog_insert(newClinic, PK, UserID, imageURL);
                }

            }

            if (EntityType == EnumChange.Scheduele)
            {


                if (OldEntity != null)
                {
                    var newSchedule = (UpdateDoctorClinicWorkingSchedualDto)NewEntity;

                    var OldSchedule = (DoctorWorkingDayTime)OldEntity;
                    CreateScheduleLog(newSchedule, OldSchedule, PK, UserID);
                }
                else
                {
                    if (NewEntity is DoctorWorkingDayTime)
                    {
                        var newSchedule = (DoctorWorkingDayTime)NewEntity;
                        CreateSchedule_delete(newSchedule, PK, UserID);
                    }
                    else
                    {
                        var newSchedule = (CreateDoctorClinicWorkingSchedualDto)NewEntity;
                        CreateSchedule_insert(newSchedule, PK, UserID);
                    }
                }
            }
            if (EntityType == EnumChange.DoctorCertificate)
            {


                if (OldEntity != null)
                {
                    var newCertificate = (UpdateDoctorCertificateDto)NewEntity;
                    var OldCertificate = (DoctorCertificate)OldEntity;
                    CreateCertificateLog(newCertificate, OldCertificate, PK, UserID, imageURL);
                }
                else
                {
                    if (NewEntity is DoctorCertificate)
                    {
                        var certificate = (DoctorCertificate)NewEntity;
                        CreateCertificate_Delete(certificate, UserID, imageURL, PK);
                    }
                    else
                    {
                        var newCertificate = (CreateDoctorCertificateDto)NewEntity;
                        CreateCertificate_insert(newCertificate, UserID, imageURL, PK);
                    }

                }
            }
            if (EntityType == EnumChange.HealthEntityGallery)
            {
                if (OldEntity != null)
                {

                }
                else
                {
                    if (NewEntity is CreateHealthEntityGalleryDto)
                    {
                        var NewClinicGallary = (CreateHealthEntityGalleryDto)NewEntity;

                        CreateClinicGallaryLog_insert(NewClinicGallary, UserID, imageURL, PK);
                    }
                    else
                    {
                        var ClinicGallary = (HealthEntityGallery)NewEntity;

                        CreateClinicGallaryLog_Delete(ClinicGallary, UserID, imageURL, PK);
                    }
                }
            }
            if (EntityType == EnumChange.DoctorDocuments)
            {
                if (OldEntity != null)
                {
                    var newDocument = (updateDoctorDocumentDto)NewEntity;
                    var OldDocument = (DoctorDocument)OldEntity;
                    CreateDoctorDocumentLog(newDocument, OldDocument, PK, UserID, imageURL);
                }
                else
                {
                    var document = (CreateDoctorDocumentDto)NewEntity;

                    CreateDoctorDocumentLog_insert(document, UserID, imageURL, PK);

                }


            }
            if (EntityType == EnumChange.User)
            {
                if (OldEntity == null)
                {
                    var user = (User)NewEntity;

                    CreateLogDeleteUser(user);
                }
            }
            if (EntityType == EnumChange.ClinicVideo)
            {
                if (OldEntity == null)
                {
                    var video = (HealthEntityVideoDto)NewEntity;

                    CreateLogClinicVideo(video, UserID, imageURL);
                }
            }
            if (EntityType == EnumChange.DoctorVideo)
            {
                if (OldEntity == null)
                {
                    var video = (DoctorVideoDto)NewEntity;

                    CreateLogDoctorVideo(video, UserID);
                }
            }
        }
        private void CreateLogClinicVideo(HealthEntityVideoDto video, int userID, string videoURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.ClinicVideo;

            createChange.ForignKeyMain = video.ClinicId;
            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "HealthEntityId";
            log_DetailsDto.NewValue = video.ClinicId.ToString();
            changesLog.Add(log_DetailsDto);

            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "VideoURL";
            log_DetailsDto2.NewValue = videoURL;
            changesLog.Add(log_DetailsDto2);

            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Clinic";

            var clinic = _healthEntityRepository.GetById(video.ClinicId);
            log_DetailsDto3.NewValue = clinic.Name;

            changesLog.Add(log_DetailsDto3);

            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();

        }
        private void CreateLogDoctorVideo(DoctorVideoDto video, int userID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.DoctorVideo;

            createChange.ForignKeyMain = video.DoctorID;
            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "DoctorID";
            log_DetailsDto.NewValue = video.DoctorID.ToString();
            changesLog.Add(log_DetailsDto);

            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "VideoURL";
            log_DetailsDto2.NewValue = video.VideoURL;
            changesLog.Add(log_DetailsDto2);



            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();

        }
        private void CreateCertificate_Delete(DoctorCertificate certificate, int userID, string imageURL, int pK)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Delete;
            createChange.TableEnumID = (int)EnumChange.DoctorCertificate;
            createChange.TablePK = certificate.Id;
            createChange.ChangeStatus = 1;
            createChange.ForignKeyMain = certificate.DoctorId;
            createChange.userID = userID;
            var changesLog = new List<ChangeLog_Details>();
            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "Title";
            log_DetailsDto.NewValue = "";
            log_DetailsDto.OldValue = certificate.Title;
            log_DetailsDto.status = 0;
            changesLog.Add(log_DetailsDto);



            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "CertificateUrl";
            log_DetailsDto2.OldValue = certificate.CertificateUrl;
            log_DetailsDto2.NewValue = "";
            log_DetailsDto2.status = 0;
            changesLog.Add(log_DetailsDto2);


            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Description";
            log_DetailsDto3.OldValue = certificate.Description;
            log_DetailsDto3.NewValue = "";
            log_DetailsDto3.status = 0;
            changesLog.Add(log_DetailsDto3);


            ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            log_DetailsDto4.FieldName = "DescriptionAr";
            log_DetailsDto4.OldValue = certificate.DescriptionAr;
            log_DetailsDto4.NewValue = "";
            log_DetailsDto4.status = 0;
            changesLog.Add(log_DetailsDto4);




            ChangeLog_Details log_DetailsDto9 = new ChangeLog_Details();
            log_DetailsDto9.FieldName = "Title";
            log_DetailsDto9.OldValue = certificate.Title;
            log_DetailsDto9.NewValue = "";
            log_DetailsDto9.status = 0;
            changesLog.Add(log_DetailsDto9);

            ChangeLog_Details log_DetailsDto7 = new ChangeLog_Details();
            log_DetailsDto7.FieldName = "TitleAr";
            log_DetailsDto7.OldValue = certificate.TitleAr;
            log_DetailsDto7.NewValue = "";
            log_DetailsDto7.status = 0;
            changesLog.Add(log_DetailsDto7);

            ChangeLog_Details log_DetailsDto8 = new ChangeLog_Details();
            log_DetailsDto8.FieldName = "Year";
            log_DetailsDto8.OldValue = certificate.Year.ToString();
            log_DetailsDto8.NewValue = "";
            log_DetailsDto8.status = 0;
            changesLog.Add(log_DetailsDto8);





            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();
        }

        private void CreateSchedule_delete(DoctorWorkingDayTime newSchedule, int pK, int userID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Delete;
            createChange.TableEnumID = (int)EnumChange.Scheduele;
            createChange.IsCritical = 1;
            createChange.TablePK = newSchedule.Id;
            createChange.ChangeStatus = 1;
            createChange.ForignKeyMain = pK;
            createChange.userID = userID;
            var changesLog = new List<ChangeLog_Details>();
            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "TimeFrom";
            log_DetailsDto.NewValue = "";
            log_DetailsDto.OldValue = newSchedule.TimeFrom.ToString();
            log_DetailsDto.status = 1;
            changesLog.Add(log_DetailsDto);



            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "DayId";
            log_DetailsDto2.OldValue = newSchedule.DoctorWorkingDay.DayId.ToString();
            log_DetailsDto2.OldValueName = dayname(newSchedule.DoctorWorkingDay.DayId.Value);
            log_DetailsDto2.NewValue = "";
            log_DetailsDto2.status = 1;
            changesLog.Add(log_DetailsDto2);


            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Fees";
            log_DetailsDto3.OldValue = newSchedule.Fees.ToString();
            log_DetailsDto3.NewValue = "";
            log_DetailsDto3.status = 1;
            changesLog.Add(log_DetailsDto3);


            ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            log_DetailsDto4.FieldName = "FollowUp_Fees";
            log_DetailsDto4.OldValue = newSchedule.FollowUp_Fees?.ToString();
            log_DetailsDto4.NewValue = "";
            log_DetailsDto4.status = 1;
            changesLog.Add(log_DetailsDto4);


            ChangeLog_Details log_DetailsDto5 = new ChangeLog_Details();
            log_DetailsDto5.FieldName = "MedicalExaminationTypeId";
            log_DetailsDto5.OldValue = newSchedule.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId.ToString();
            log_DetailsDto5.OldValueName = MedicalExaminationTypeName(newSchedule.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId);
            log_DetailsDto5.NewValue = "";
            log_DetailsDto5.status = 1;
            changesLog.Add(log_DetailsDto5);

            ChangeLog_Details log_DetailsDto9 = new ChangeLog_Details();
            log_DetailsDto9.FieldName = "MaxNoOfPatients";
            log_DetailsDto9.OldValue = newSchedule.MaxNoOfPatients?.ToString();
            log_DetailsDto9.NewValue = "";
            log_DetailsDto9.status = 1;
            changesLog.Add(log_DetailsDto9);

            ChangeLog_Details log_DetailsDto7 = new ChangeLog_Details();
            log_DetailsDto7.FieldName = "TimeTo";
            log_DetailsDto7.OldValue = newSchedule.TimeTo.ToString();
            log_DetailsDto7.NewValue = "";
            log_DetailsDto7.status = 1;
            changesLog.Add(log_DetailsDto7);
            if (newSchedule.DoctorWorkingDay.WorkingDate != null)
            {
                ChangeLog_Details log_DetailsDto8 = new ChangeLog_Details();
                log_DetailsDto8.FieldName = "Date";
                log_DetailsDto8.OldValue = newSchedule.DoctorWorkingDay.WorkingDate.Value.ToString("yyyy-MM-dd");
                log_DetailsDto8.NewValue = "";
                log_DetailsDto8.status = 1;
                changesLog.Add(log_DetailsDto8);
            }
            ChangeLog_Details log_DetailsDto1 = new ChangeLog_Details();
            log_DetailsDto1.FieldName = "Clinic";
            log_DetailsDto1.OldValue = _healthEntityRepository.GetById(newSchedule.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId).Name;
            log_DetailsDto1.NewValue = "";
            log_DetailsDto1.status = 1;
            changesLog.Add(log_DetailsDto1);



            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();
        }

        private void CreateClinicGallaryLog_Delete(HealthEntityGallery clinicGallary, int userID, string imageURL, int pK)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Delete;
            createChange.TableEnumID = (int)EnumChange.HealthEntityGallery;
            createChange.TablePK = clinicGallary.Id;
            createChange.ForignKeyMain = pK;
            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "Image";
            log_DetailsDto.OldValue = imageURL;
            changesLog.Add(log_DetailsDto);




            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();
        }

        public void CreateCreticalLog(object NewEntity, object OldEntity, EnumChange EntityType, int PK, int UserID, string imageURL, string Email = "", int IsApproved = 0)
        {
            if (EntityType == EnumChange.CancelAppointment)
            {



                var PatientAppointment = (GetBookingInformationDetails)NewEntity;
                CreateLog_cancelAppointment(PatientAppointment, UserID, PK);



            }
            if (EntityType == EnumChange.Vacation)
            {

                if (OldEntity != null)
                {

                    var newVacation = (UpdateDoctorVacationsDtto)NewEntity;
                    var OldVacation = (DoctorVacations)OldEntity;
                    CreateLog_UpdateVacation(newVacation, OldVacation, PK, UserID, imageURL);

                }
                else
                {
                    if (NewEntity is CreateDoctorVacationsDto)
                    {
                        var newVacation = (CreateDoctorVacationsDto)NewEntity;
                        CreateLog_NewVacation(newVacation, PK, UserID, imageURL);
                    }
                    else
                    {
                        var newVacation = (DoctorVacations)NewEntity;
                        CreateLog_DeleteVacation(newVacation, PK, UserID, imageURL);
                    }
                }

            }



        }

        private void CreateLog_DeleteVacation(DoctorVacations newVacation, int pK, int userID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Delete;
            createChange.TableEnumID = (int)EnumChange.Vacation;
            createChange.IsCritical = 1;
            createChange.ForignKeyMain = pK;

            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();

            log_DetailsDto.FieldName = "Date From";
            log_DetailsDto.OldValue = newVacation.FromDate.ToString("yyyy-MM-dd");

            changesLog.Add(log_DetailsDto);

            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "Date To";
            log_DetailsDto2.OldValue = newVacation.ToDate.ToString("yyyy-MM-dd");

            changesLog.Add(log_DetailsDto2);


            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Clinic";
            if (newVacation.ClinicID.HasValue && newVacation.ClinicID != 0)
            {
                var clinic = _healthEntityRepository.GetById(newVacation.ClinicID.Value);
                log_DetailsDto3.OldValue = clinic.Name;
            }
            else
            {
                log_DetailsDto3.OldValue = "All Clinics";

            }
            changesLog.Add(log_DetailsDto3);



            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            // var outputEntity = _changeLogRepository.AddAsync(createChange);

            //_unitOfWork.Commit();
            //foreach (var item in changesLog)
            //{
            //    item.ChangeID = createChange.id;
            //    _changeLogDetRepository.AddAsync(item);
            //}


            _unitOfWork.Commit();
        }

        private void CreateLog_UpdateVacation(UpdateDoctorVacationsDtto newVacation, DoctorVacations oldVacation, int pK, int userID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.Vacation;
            createChange.IsCritical = 1;
            createChange.ForignKeyMain = pK;

            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            if (newVacation.FromDate != oldVacation.FromDate)
            {
                log_DetailsDto.FieldName = "Date From";
                log_DetailsDto.NewValue = newVacation.FromDate.ToString("yyyy-MM-dd");
                log_DetailsDto.OldValue = oldVacation.FromDate.ToString("yyyy-MM-dd");
                changesLog.Add(log_DetailsDto);
            }
            if (newVacation.ToDate != oldVacation.ToDate)
            {
                ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                log_DetailsDto2.FieldName = "Date To";
                log_DetailsDto2.NewValue = newVacation.ToDate.ToString("yyyy-MM-dd");
                log_DetailsDto2.OldValue = oldVacation.ToDate.ToString("yyyy-MM-dd");
                changesLog.Add(log_DetailsDto2);
            }

            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Clinic";
            if (newVacation.ClinicID.HasValue && newVacation.ClinicID != 0)
            {
                var clinic = _healthEntityRepository.GetById(newVacation.ClinicID.Value);
                log_DetailsDto3.NewValue = newVacation.ClinicID.Value.ToString();
                log_DetailsDto3.NewValueName = clinic.Name;
            }
            else
            {
                log_DetailsDto3.NewValue = "";
                log_DetailsDto3.NewValueName = "All Clinics";

            }
            if (oldVacation.ClinicID.HasValue && oldVacation.ClinicID != 0)
            {
                var clinic = _healthEntityRepository.GetById(oldVacation.ClinicID.Value);
                log_DetailsDto3.OldValue = oldVacation.ClinicID.Value.ToString();
                log_DetailsDto3.OldValueName = clinic.Name;
            }
            else
            {
                log_DetailsDto3.OldValue = "";
                log_DetailsDto3.OldValueName = "All Clinics";

            }
            changesLog.Add(log_DetailsDto3);


            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);

                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
            }

            // var outputEntity = _changeLogRepository.AddAsync(createChange);

            //_unitOfWork.Commit();
            //foreach (var item in changesLog)
            //{
            //    item.ChangeID = createChange.id;
            //    _changeLogDetRepository.AddAsync(item);
            //}


            _unitOfWork.Commit();
        }
        private void CreateLogDeleteUser(User user)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Delete;
            createChange.TableEnumID = (int)EnumChange.User;
            createChange.IsCritical = 1;
            createChange.userID = user.Id;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "User Name";
            log_DetailsDto.NewValue = user.Name;
            changesLog.Add(log_DetailsDto);

            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "Phone";
            log_DetailsDto2.NewValue = user.Phone;
            changesLog.Add(log_DetailsDto2);


            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();
        }

        private void CreateLog_NewVacation(CreateDoctorVacationsDto newVacation, int pK, int userID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.Vacation;
            createChange.IsCritical = 1;
            createChange.ForignKeyMain = pK;
            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "FromDate";
            log_DetailsDto.NewValue = newVacation.FromDate.ToString("yyyy-MM-dd");
            changesLog.Add(log_DetailsDto);

            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "ToDate";
            log_DetailsDto2.NewValue = newVacation.ToDate.ToString("yyyy-MM-dd");
            changesLog.Add(log_DetailsDto2);

            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Clinic";
            if (newVacation.ClinicID.HasValue && newVacation.ClinicID != 0)
            {
                var clinic = _healthEntityRepository.GetById(newVacation.ClinicID.Value);
                log_DetailsDto3.NewValue = clinic.Name;
            }
            else
            {
                log_DetailsDto3.NewValue = "All Clinics";

            }
            changesLog.Add(log_DetailsDto3);
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);

                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }


                _unitOfWork.Commit();
            }
        }

        private void CreateLog_cancelAppointment(GetBookingInformationDetails patientAppointment, int userID, int pk)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Delete;
            createChange.TableEnumID = (int)EnumChange.CancelAppointment;
            createChange.IsCritical = 1;
            createChange.ForignKeyMain = pk;
            createChange.userID = userID;

            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "Patient";
            log_DetailsDto.OldValue = patientAppointment.PatientName;
            changesLog.Add(log_DetailsDto);

            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "Appointment Date";
            log_DetailsDto2.OldValue = patientAppointment.AppointmentDate;
            changesLog.Add(log_DetailsDto2);

            ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            log_DetailsDto4.FieldName = "Clinic";

            // patientAppointment.
            log_DetailsDto4.OldValue = patientAppointment.HealthentityName;

            changesLog.Add(log_DetailsDto4);

            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Clinic Address";
            log_DetailsDto3.OldValue = patientAppointment.HealthentityAddress;
            changesLog.Add(log_DetailsDto3);


            var outputEntity = _changeLogRepository.AddAsync(createChange);

            _unitOfWork.Commit();
            foreach (var item in changesLog)
            {
                item.ChangeID = createChange.id;
                _changeLogDetRepository.AddAsync(item);
            }


            _unitOfWork.Commit();
        }

        private void CreateDoctorLogExtraInfo(CreateExtraInfo newDoctor, Doctor oldDoctor, int pK, int userID, string imageURL, string email, int isApproved)
        {

            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.Doctor;
            createChange.TablePK = pK;
            createChange.ForignKeyMain = pK;
            createChange.userID = userID;
            createChange.ChangeStatus = isApproved;
            var changesLog = new List<ChangeLog_Details>();

            if (newDoctor.SpecialistId != oldDoctor.SpecialistId)
            {

                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "SpecialistId";
                var newVal = _specialistRepository.Where(a => a.Id == newDoctor.SpecialistId).FirstOrDefault();
                if (newVal != null)
                    log_DetailsDto.NewValueName = newVal.Name;
                log_DetailsDto.NewValue = newDoctor.SpecialistId.ToString();
                var oldVal = _specialistRepository.Where(a => a.Id == oldDoctor.SpecialistId).FirstOrDefault();
                if (oldVal != null)
                    log_DetailsDto.OldValueName = oldVal.Name;
                log_DetailsDto.OldValue = oldDoctor.SpecialistId.HasValue ? oldDoctor.SpecialistId.Value.ToString() : "";
                log_DetailsDto.status = isApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (newDoctor.SeniorityLevelId != oldDoctor.SeniorityLevelId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "SeniorityLevelId";
                log_DetailsDto.NewValue = newDoctor.SeniorityLevelId.ToString();
                log_DetailsDto.OldValue = oldDoctor.SeniorityLevelId.ToString();
                var newVal = _seniorityLevelRepository.Where(a => a.Id == newDoctor.SeniorityLevelId).FirstOrDefault();
                if (newVal != null)
                    log_DetailsDto.NewValueName = newVal.Name;

                var oldVal = _seniorityLevelRepository.Where(a => a.Id == oldDoctor.SeniorityLevelId).FirstOrDefault();
                if (oldVal != null)
                    log_DetailsDto.OldValueName = oldVal.Name;
                log_DetailsDto.status = isApproved;
                changesLog.Add(log_DetailsDto);
            }

            if (newDoctor.DoctorInfo != oldDoctor.DoctorInfo)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "DoctorInfo";
                log_DetailsDto.NewValue = newDoctor.DoctorInfo;
                log_DetailsDto.OldValue = oldDoctor.DoctorInfo;

                log_DetailsDto.status = isApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (newDoctor.DoctorInfoAr != oldDoctor.DoctorInfoAr)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "DoctorInfoAr";
                log_DetailsDto.NewValue = newDoctor.DoctorInfoAr;
                log_DetailsDto.OldValue = oldDoctor.DoctorInfoAr;

                log_DetailsDto.status = isApproved;
                changesLog.Add(log_DetailsDto);
            }
            ChangeLog createSubChange = new ChangeLog();
            createSubChange.ChangeDate = DateTime.Now.AddHours(3);
            createSubChange.ChangeTypeID = (int)ChangeType.Insert;
            createSubChange.TableEnumID = (int)EnumChange.DoctorSubSpecialist;
            createSubChange.TablePK = pK;
            createSubChange.userID = userID;
            var changesSubLog = new List<ChangeLog_Details>();

            //List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();


            if (newDoctor.DoctorSubSpecialist != null)
            {
                var subSpec = _doctorSubSpecialistRepository.Where(a => a.DoctorId == oldDoctor.Id);
                for (int i = 0; i < newDoctor.DoctorSubSpecialist.Count; i++)
                {

                    var exist = subSpec.Where(a => a.SubSpecialistId == newDoctor.DoctorSubSpecialist[i]).ToList();
                    if (exist == null || exist.Count == 0)

                    {
                        ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                        log_DetailsDto.FieldName = "SubSpecialistId";
                        log_DetailsDto.NewValue = newDoctor.DoctorSubSpecialist[i].ToString();
                        var newVal = _specialistRepository.Where(a => a.Id == newDoctor.DoctorSubSpecialist[i]).FirstOrDefault();
                        if (newVal != null)
                            log_DetailsDto.NewValueName = newVal.Name;
                        log_DetailsDto.OldValue = "";
                        log_DetailsDto.status = isApproved;
                        log_DetailsDto.ForignKeyMain = oldDoctor.Id;
                        changesSubLog.Add(log_DetailsDto);
                    }


                }
                foreach (var item in subSpec)
                {
                    if (!newDoctor.DoctorSubSpecialist.Contains(item.SubSpecialistId))
                    {
                        ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                        log_DetailsDto.FieldName = "SubSpecialistId";
                        log_DetailsDto.OldValue = item.SubSpecialistId.ToString();
                        //var oldVal = _specialistRepository.Where(a => a.Id == item.SubSpecialistId).FirstOrDefault();
                        //if (oldVal != null)
                        log_DetailsDto.OldValueName = item.SubSpecialist.Name;
                        log_DetailsDto.NewValue = "";
                        log_DetailsDto.status = isApproved;
                        log_DetailsDto.ForignKeyMain = oldDoctor.Id;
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
                    _changeLogDetRepository.AddAsync(item);
                }
            }
            if (changesSubLog.Count() > 0)
            {
                _changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesSubLog)
                {
                    item.ChangeID = createSubChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
            }
            _unitOfWork.Commit();

        }

        private void CreateDoctorDocumentLog(updateDoctorDocumentDto newDocument, DoctorDocument oldDocument, int pK, int userID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.DoctorDocuments;
            createChange.TablePK = pK;
            createChange.ChangeStatus = 0;
            createChange.userID = userID;
            createChange.ForignKeyMain = oldDocument.DoctorId;
            var changesLog = new List<ChangeLog_Details>();
            if (imageURL != null && imageURL != "")
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "DocumentUrl";
                log_DetailsDto.NewValue = imageURL;
                log_DetailsDto.OldValue = oldDocument.DocumentUrl;

                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }

        private void CreateDoctorDocumentLog_insert(CreateDoctorDocumentDto document, int userID, string imageURL, int DoctorID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.DoctorDocuments;
            createChange.ChangeStatus = 0;
            createChange.ForignKeyMain = DoctorID;
            createChange.userID = userID;
            var changesLog = new List<ChangeLog_Details>();



            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "LegalDocumentTypeId";
            log_DetailsDto.NewValue = document.LegalDocumentTypeId.ToString();
            var newVal = _legalDocumentTypeRepository.Where(a => a.Id == document.LegalDocumentTypeId).FirstOrDefault();
            if (newVal != null)
                log_DetailsDto.NewValueName = newVal.Name;
            log_DetailsDto.OldValue = "";
            log_DetailsDto.status = 0;
            changesLog.Add(log_DetailsDto);


            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "DocumentUrl";
            log_DetailsDto2.NewValue = imageURL;
            log_DetailsDto2.OldValue = "";
            log_DetailsDto2.status = 0;
            changesLog.Add(log_DetailsDto2);




            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }
        #region Doctor
        public void CreateDoctorLog(UpdateDoctorProfileDto NewEntity, Doctor OldEntity, int PK, int UserID, string imageURL, string Email, int IsApproved)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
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
            if (NewEntity.LicenseNumber != OldEntity.LicenseNumber)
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
            if (NewEntity.GenderId != OldEntity.GenderId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "GenderId";
                log_DetailsDto.NewValue = NewEntity.GenderId.ToString();
                log_DetailsDto.NewValueName = NewEntity.GenderId == 1 ? "Male" : "Female";

                log_DetailsDto.OldValue = OldEntity.GenderId.ToString();
                log_DetailsDto.OldValueName = OldEntity.GenderId == 1 ? "Male" : "Female";
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.FacebookAccount != OldEntity.FacebookAccount)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "FacebookAccount";
                log_DetailsDto.NewValue = NewEntity.FacebookAccount;
                log_DetailsDto.OldValue = OldEntity.FacebookAccount;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.NickName != OldEntity.NickName)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "NickName";
                log_DetailsDto.NewValue = NewEntity.NickName;
                log_DetailsDto.OldValue = OldEntity.NickName;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            if (NewEntity.NickNameAr != OldEntity.NickNameAr)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "NickNameAr";
                log_DetailsDto.NewValue = NewEntity.NickNameAr;
                log_DetailsDto.OldValue = OldEntity.NickNameAr;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            //if (NewEntity.SeniorityLevelId != OldEntity.SeniorityLevelId)
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "SeniorityLevelId";

            //    log_DetailsDto.NewValue = NewEntity.SeniorityLevelId.ToString();
            //    log_DetailsDto.OldValue = OldEntity.SeniorityLevelId.ToString();
            //    var newVal = _seniorityLevelRepository.Where(a => a.Id == NewEntity.SeniorityLevelId).FirstOrDefault();
            //    if (newVal != null)
            //        log_DetailsDto.NewValueName = newVal.Name;

            //    var oldVal = _seniorityLevelRepository.Where(a => a.Id == OldEntity.SeniorityLevelId).FirstOrDefault();
            //    if (oldVal != null)
            //        log_DetailsDto.OldValueName = oldVal.Name;
            //    log_DetailsDto.status = IsApproved;
            //    changesLog.Add(log_DetailsDto);
            //}
            //if (NewEntity.SpecialistId != OldEntity.SpecialistId)
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "SpecialistId";
            //    log_DetailsDto.NewValue = NewEntity.SpecialistId.ToString();
            //    log_DetailsDto.OldValue = OldEntity.SpecialistId.ToString();
            //    var newVal = _specialistRepository.Where(a => a.Id == NewEntity.SpecialistId).FirstOrDefault();
            //    if (newVal != null)
            //        log_DetailsDto.NewValueName = newVal.Name;

            //    var oldVal = _specialistRepository.Where(a => a.Id == OldEntity.SpecialistId).FirstOrDefault();
            //    if (oldVal != null)
            //        log_DetailsDto.OldValueName = oldVal.Name;
            //    log_DetailsDto.status = IsApproved;
            //    changesLog.Add(log_DetailsDto);
            //}
            if (NewEntity.Website != OldEntity.Website)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Website";
                log_DetailsDto.NewValue = NewEntity.Website;
                log_DetailsDto.OldValue = OldEntity.Website;
                log_DetailsDto.status = IsApproved;
                changesLog.Add(log_DetailsDto);
            }
            //if (NewEntity.DoctorInfo != OldEntity.DoctorInfo )
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "DoctorInfo";
            //    log_DetailsDto.NewValue = NewEntity.DoctorInfo;
            //    log_DetailsDto.OldValue = OldEntity.DoctorInfo;
            //    log_DetailsDto.status = IsApproved;
            //    changesLog.Add(log_DetailsDto);
            //}

            //if (NewEntity.DoctorInfoAr != OldEntity.DoctorInfoAr )
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "DoctorInfoAr";
            //    log_DetailsDto.NewValue = NewEntity.DoctorInfoAr;
            //    log_DetailsDto.OldValue = OldEntity.DoctorInfoAr;
            //    log_DetailsDto.status = IsApproved;
            //    changesLog.Add(log_DetailsDto);
            //}
            if (!string.IsNullOrWhiteSpace(imageURL))
            {
                if (!OldEntity.Image.Contains(imageURL))
                {
                    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                    log_DetailsDto.FieldName = "Image";
                    log_DetailsDto.NewValue = imageURL;
                    log_DetailsDto.OldValue = OldEntity.Image;
                    log_DetailsDto.status = IsApproved;
                    changesLog.Add(log_DetailsDto);
                }
            }
            //if (OldEntity.e != NewEntity.Email)
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "Email";
            //    log_DetailsDto.NewValue = NewEntity.Email;
            //    log_DetailsDto.OldValue = Email;
            //    log_DetailsDto.status = IsApproved;
            //    changesLog.Add(log_DetailsDto);
            //}
            var names = OldEntity.FullName.Split('*');
            var namesAr = OldEntity.FullNameAr.Split('*');
            string newName = NewEntity.FirstName + "" + NewEntity.MiddelName + "" + NewEntity.LastName;
            string newNameAr = NewEntity.FirstNameAr + "" + NewEntity.MiddelNameAr + "" + NewEntity.LastNameAr;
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
            //ChangeLog createSubChange = new ChangeLog();
            //createSubChange.ChangeDate = DateTime.Now.AddHours(3);
            //createSubChange.ChangeTypeID = (int)ChangeType.Insert;
            //createSubChange.TableEnumID = (int)EnumChange.DoctorSubSpecialist;
            //createSubChange.TablePK = PK;
            //createSubChange.userID = UserID;
            //var changesSubLog = new List<ChangeLog_Details>();

            //List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
            //if (NewEntity.DoctorSubSpecialist != null)
            //{
            //    var subSpec = _doctorSubSpecialistRepository.Where(a => a.DoctorId == OldEntity.Id);
            //    for (int i = 0; i < NewEntity.DoctorSubSpecialist.Count; i++)
            //    {

            //        var exist = subSpec.Where(a => a.SubSpecialistId == NewEntity.DoctorSubSpecialist[i]).ToList();
            //        if (exist == null || exist.Count == 0)

            //        {
            //            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //            log_DetailsDto.FieldName = "SubSpecialistId";
            //            log_DetailsDto.NewValue = NewEntity.DoctorSubSpecialist[i].ToString();
            //            var newVal = _specialistRepository.Where(a => a.Id == NewEntity.DoctorSubSpecialist[i]).FirstOrDefault();
            //            if (newVal != null)
            //                log_DetailsDto.NewValueName = newVal.Name;
            //            log_DetailsDto.OldValue = "";
            //            log_DetailsDto.status = IsApproved;
            //            log_DetailsDto.ForignKeyMain = OldEntity.Id;
            //            changesSubLog.Add(log_DetailsDto);
            //        }

            //    }

            //}
            //}
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);

                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                _unitOfWork.Commit();
            }
            //if (changesSubLog.Count() > 0)
            //{
            //    _changeLogRepository.AddAsync(createSubChange);
            //    _unitOfWork.Commit();
            //    foreach (var item in changesSubLog)
            //    {
            //        item.ChangeID = createSubChange.id;
            //        _changeLogDetRepository.AddAsync(item);
            //    }
            //}

        }
        public void CreateDoctorLog_insert(createProfileDto NewEntity, int UserID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.Doctor;
            createChange.ChangeStatus = 0;
            createChange.userID = UserID;
            var changesLog = new List<ChangeLog_Details>();


            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "Birthday";
            log_DetailsDto.NewValue = NewEntity.Birthday.ToString("dd/MM/yyyy");
            log_DetailsDto.OldValue = "";
            log_DetailsDto.status = 1;
            changesLog.Add(log_DetailsDto);


            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "NationalID";
            log_DetailsDto2.NewValue = NewEntity.NationalId;
            log_DetailsDto2.OldValue = "";
            log_DetailsDto2.status = 1;
            changesLog.Add(log_DetailsDto2);


            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "LicenseNumber";
            log_DetailsDto3.NewValue = NewEntity.LicenseNumber;
            log_DetailsDto3.OldValue = "";
            log_DetailsDto3.status = 1;
            changesLog.Add(log_DetailsDto3);



            ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            log_DetailsDto4.FieldName = "SyndicateID";
            log_DetailsDto4.NewValue = NewEntity.SyndicateId;
            log_DetailsDto4.OldValue = "";
            log_DetailsDto4.status = 1;
            changesLog.Add(log_DetailsDto4);

            ChangeLog_Details log_DetailsDto5 = new ChangeLog_Details();
            log_DetailsDto5.FieldName = "FacebookAccount";
            log_DetailsDto5.NewValue = NewEntity.FacebookAccount;
            log_DetailsDto5.OldValue = "";
            log_DetailsDto5.status = 1;
            changesLog.Add(log_DetailsDto5);


            ChangeLog_Details log_DetailsDto6 = new ChangeLog_Details();
            log_DetailsDto6.FieldName = "SeniorityLevelId";
            log_DetailsDto6.NewValue = NewEntity.SeniorityLevelId.ToString();
            var newValS = _seniorityLevelRepository.Where(a => a.Id == NewEntity.SeniorityLevelId).FirstOrDefault();
            if (newValS != null)
                log_DetailsDto6.NewValueName = newValS.Name;
            log_DetailsDto6.OldValue = "";
            log_DetailsDto6.status = 1;
            changesLog.Add(log_DetailsDto6);

            ChangeLog_Details log_DetailsDto7 = new ChangeLog_Details();
            log_DetailsDto7.FieldName = "SpecialistId";
            log_DetailsDto7.NewValue = NewEntity.SpecialistId.ToString();
            var newVal = _specialistRepository.Where(a => a.Id == NewEntity.SpecialistId).FirstOrDefault();
            if (newVal != null)
                log_DetailsDto7.NewValueName = newVal.Name;
            log_DetailsDto7.OldValue = "";
            log_DetailsDto7.status = 1;
            changesLog.Add(log_DetailsDto7);


            ChangeLog_Details log_DetailsDto8 = new ChangeLog_Details();
            log_DetailsDto8.FieldName = "Website";
            log_DetailsDto8.NewValue = NewEntity.Website;
            log_DetailsDto8.OldValue = "";
            log_DetailsDto8.status = 1;
            changesLog.Add(log_DetailsDto8);


            ChangeLog_Details log_DetailsDto9 = new ChangeLog_Details();
            log_DetailsDto9.FieldName = "DoctorInfo";
            log_DetailsDto9.NewValue = NewEntity.DoctorInfo;
            log_DetailsDto9.OldValue = "";
            log_DetailsDto9.status = 1;
            changesLog.Add(log_DetailsDto9);


            ChangeLog_Details log_DetailsDto10 = new ChangeLog_Details();
            log_DetailsDto10.FieldName = "DoctorInfoAr";
            log_DetailsDto10.NewValue = NewEntity.DoctorInfoAr;
            log_DetailsDto10.OldValue = "";
            log_DetailsDto10.status = 1;
            changesLog.Add(log_DetailsDto10);


            ChangeLog_Details log_DetailsDto11 = new ChangeLog_Details();
            log_DetailsDto11.FieldName = "Image";
            log_DetailsDto11.NewValue = imageURL;
            log_DetailsDto11.OldValue = "";
            log_DetailsDto11.status = 1;
            changesLog.Add(log_DetailsDto11);


            string newName = NewEntity.FirstName + " " + NewEntity.MiddelName + " " + NewEntity.LastName;
            string newNameAr = NewEntity.FirstNameAr + " " + NewEntity.MiddelNameAr + " " + NewEntity.LastNameAr;


            NameChanged(newName, "", 1);


            NameChangedAR(newNameAr, "", 1);

            //ChangeLog createSubChange = new ChangeLog();
            //createSubChange.ChangeDate = DateTime.Now.AddHours(3);
            //createSubChange.ChangeTypeID = (int)ChangeType.Insert;
            //createSubChange.TableEnumID = (int)EnumChange.DoctorSubSpecialist;
            //createSubChange.TablePK = 0;
            //createSubChange.userID = UserID;
            //var changesSubLog = new List<ChangeLog_Details>();
            //List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();
            //if (NewEntity.DoctorSubSpecialist != null)
            //{

            //    for (int i = 0; i < NewEntity.DoctorSubSpecialist.Count; i++)
            //    {
            //        ChangeLog_Details Sublog_DetailsDto = new ChangeLog_Details();
            //        Sublog_DetailsDto.FieldName = "SubSpecialistId";
            //        Sublog_DetailsDto.NewValue = NewEntity.DoctorSubSpecialist[i].ToString();
            //        Sublog_DetailsDto.OldValue = "";
            //        Sublog_DetailsDto.status = 1;
            //        changesSubLog.Add(Sublog_DetailsDto);
            //        ChangeLog_Details Sublog_DetailsDto2 = new ChangeLog_Details();
            //        Sublog_DetailsDto2.FieldName = "DoctorId";
            //        Sublog_DetailsDto2.NewValue = OldEntity.Id.ToString();
            //        Sublog_DetailsDto2.OldValue = "";
            //        Sublog_DetailsDto2.status = 1;
            //        changesSubLog.Add(Sublog_DetailsDto2);

            //    }

            //}
            //}
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                // _changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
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
        #endregion

        #region Doctor Certificate
        private void CreateCertificateLog(UpdateDoctorCertificateDto newCertificate, DoctorCertificate oldCertificate, int pK, int userID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.DoctorCertificate;
            createChange.TablePK = pK;
            createChange.ChangeStatus = 0;
            createChange.userID = userID;
            createChange.ForignKeyMain = oldCertificate.DoctorId;
            var changesLog = new List<ChangeLog_Details>();
            if (imageURL != null && imageURL != "")
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "CertificateUrl";
                log_DetailsDto.NewValue = imageURL;
                log_DetailsDto.OldValue = oldCertificate.CertificateUrl;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newCertificate.Description != oldCertificate.Description && !(string.IsNullOrWhiteSpace(newCertificate.Description) && string.IsNullOrWhiteSpace(oldCertificate.Description)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Description";
                log_DetailsDto.NewValue = newCertificate.Description;
                log_DetailsDto.OldValue = oldCertificate.Description;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }


            if (newCertificate.DescriptionAr != oldCertificate.DescriptionAr && !(string.IsNullOrWhiteSpace(newCertificate.DescriptionAr) && string.IsNullOrWhiteSpace(oldCertificate.DescriptionAr)))
            {

                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "DescriptionAr";
                log_DetailsDto.NewValue = newCertificate.DescriptionAr;
                log_DetailsDto.OldValue = oldCertificate.DescriptionAr;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);

            }
            if (newCertificate.Title != oldCertificate.Title && !(string.IsNullOrWhiteSpace(newCertificate.Title) && string.IsNullOrWhiteSpace(oldCertificate.Title)))
            {

                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Title";
                log_DetailsDto.NewValue = newCertificate.Title;
                log_DetailsDto.OldValue = oldCertificate.Title;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);

            }
            if (newCertificate.TitleAr != oldCertificate.TitleAr && !(string.IsNullOrWhiteSpace(newCertificate.TitleAr) && string.IsNullOrWhiteSpace(oldCertificate.TitleAr)))
            {

                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "TitleAr";
                log_DetailsDto.NewValue = newCertificate.TitleAr;
                log_DetailsDto.OldValue = oldCertificate.TitleAr;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);

            }
            if (newCertificate.Year != oldCertificate.Year && !(string.IsNullOrWhiteSpace(newCertificate.Year.ToString()) && string.IsNullOrWhiteSpace(oldCertificate.Year.ToString())))
            {

                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Year";
                log_DetailsDto.NewValue = newCertificate.Year.ToString();
                log_DetailsDto.OldValue = oldCertificate.Year.ToString();
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);

            }
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }
        private void CreateCertificate_insert(CreateDoctorCertificateDto newCertificate, int userID, string imageURL, int doctorID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.DoctorCertificate;
            createChange.ChangeStatus = 0;
            createChange.ForignKeyMain = doctorID;
            createChange.userID = userID;
            var changesLog = new List<ChangeLog_Details>();



            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "Title";
            log_DetailsDto.NewValue = newCertificate.Title;
            log_DetailsDto.OldValue = "";
            log_DetailsDto.status = 0;
            changesLog.Add(log_DetailsDto);


            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "Description";
            log_DetailsDto2.NewValue = newCertificate.Description;
            log_DetailsDto2.OldValue = "";
            log_DetailsDto2.status = 0;
            changesLog.Add(log_DetailsDto2);


            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "DescriptionAr";
            log_DetailsDto3.NewValue = newCertificate.DescriptionAr;
            log_DetailsDto3.OldValue = "";
            log_DetailsDto3.status = 0;
            changesLog.Add(log_DetailsDto3);


            ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            log_DetailsDto4.FieldName = "Year";
            log_DetailsDto4.NewValue = newCertificate.Year.ToString();
            log_DetailsDto4.OldValue = "";
            log_DetailsDto4.status = 0;
            changesLog.Add(log_DetailsDto4);


            ChangeLog_Details log_DetailsDto5 = new ChangeLog_Details();
            log_DetailsDto5.FieldName = "TitleAr";
            log_DetailsDto5.NewValue = newCertificate.TitleAr;
            log_DetailsDto5.OldValue = "";
            log_DetailsDto5.status = 0;
            changesLog.Add(log_DetailsDto5);

            ChangeLog_Details log_DetailsDto6 = new ChangeLog_Details();
            log_DetailsDto6.FieldName = "CertificateUrl";
            log_DetailsDto6.NewValue = imageURL;
            log_DetailsDto6.OldValue = "";
            log_DetailsDto6.status = 0;
            changesLog.Add(log_DetailsDto6);

            //ChangeLog_Details log_DetailsDto7 = new ChangeLog_Details();
            //log_DetailsDto7.FieldName = "DoctorId";
            //log_DetailsDto7.NewValue = doctorID.ToString();
            //log_DetailsDto7.OldValue = "";
            //log_DetailsDto7.status = 0;
            //changesLog.Add(log_DetailsDto7);
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }
        #endregion

        #region Doctor Legal Documents
        #endregion

        #region Clinic
        private void CreateClinicLog_insert(CreateHealthEntityDoctorDto newClinic, int ClinicID, int userID, string imageURL)
        {
            int doctorId = 0;
            var doc = _healthEntityDoctorRepository.Where(a => a.HealthEntityId == ClinicID).FirstOrDefault();
            if (doc != null)
                doctorId = doc.DoctorId;
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.Clinic;
            createChange.ChangeStatus = 0;
            createChange.userID = userID;
            createChange.ForignKeyMain = doctorId;
            createChange.TablePK = ClinicID;

            var changesLog = new List<ChangeLog_Details>();
            //if (!string.IsNullOrWhiteSpace(newClinic.Address))
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "Address";
            //    log_DetailsDto.NewValue = newClinic.Address;
            //    log_DetailsDto.OldValue = "";
            //    log_DetailsDto.status = 0;
            //    changesLog.Add(log_DetailsDto);
            //}
            //if (!string.IsNullOrWhiteSpace(newClinic.ApartmentNo))
            //{
            //    ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            //    log_DetailsDto2.FieldName = "ApartmentNo";
            //    log_DetailsDto2.NewValue = newClinic.ApartmentNo;
            //    log_DetailsDto2.OldValue = "";
            //    log_DetailsDto2.status = 0;
            //    changesLog.Add(log_DetailsDto2);

            //}
            //ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            //log_DetailsDto3.FieldName = "AreaId";
            //log_DetailsDto3.NewValue = newClinic.AreaId.ToString();
            //var newVal = _areaRepository.Where(a => a.Id == newClinic.AreaId).FirstOrDefault();
            //if (newVal != null)
            //    log_DetailsDto3.NewValueName = newVal.Name;
            //log_DetailsDto3.OldValue = "";
            //log_DetailsDto3.status = 0;
            //changesLog.Add(log_DetailsDto3);

            //if (!string.IsNullOrWhiteSpace(newClinic.BlockNo))
            //{
            //    ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            //    log_DetailsDto4.FieldName = "BlockNo";
            //    log_DetailsDto4.NewValue = newClinic.BlockNo;
            //    log_DetailsDto4.OldValue = "";
            //    log_DetailsDto4.status = 0;
            //    changesLog.Add(log_DetailsDto4);
            //}

            //ChangeLog_Details log_DetailsDto5 = new ChangeLog_Details();
            //log_DetailsDto5.FieldName = "CityId";
            //log_DetailsDto5.NewValue = newClinic.CityId.ToString();
            //var newValC = _cityRepository.Where(a => a.Id == newClinic.CityId).FirstOrDefault();
            //if (newValC != null)
            //    log_DetailsDto5.NewValueName = newValC.Name;
            //log_DetailsDto5.OldValue = "";
            //log_DetailsDto5.status = 0;
            //changesLog.Add(log_DetailsDto5);


            //ChangeLog_Details log_DetailsDto6 = new ChangeLog_Details();
            //log_DetailsDto6.FieldName = "CountryId";
            //log_DetailsDto6.NewValue = newClinic.CountryId.ToString();
            //var newValC2 = _countryRepository.Where(a => a.Id == newClinic.CountryId).FirstOrDefault();
            //if (newValC2 != null)
            //    log_DetailsDto6.NewValueName = newValC2.Name;
            //log_DetailsDto6.OldValue = "";
            //log_DetailsDto6.status = 0;
            //changesLog.Add(log_DetailsDto6);

            //if (!string.IsNullOrWhiteSpace(newClinic.Street))
            //{
            //    ChangeLog_Details log_DetailsDto7 = new ChangeLog_Details();
            //    log_DetailsDto7.FieldName = "Street";
            //    log_DetailsDto7.NewValue = newClinic.Street;
            //    log_DetailsDto7.OldValue = "";
            //    log_DetailsDto7.status = 0;
            //    changesLog.Add(log_DetailsDto7);
            //}

            //ChangeLog_Details log_DetailsDto8 = new ChangeLog_Details();
            //log_DetailsDto8.FieldName = "FixedFee";
            //log_DetailsDto8.NewValue = newClinic.FixedFee.HasValue ? newClinic.FixedFee.Value.ToString() : "";
            //log_DetailsDto8.OldValue = "";
            //log_DetailsDto8.status = 0;
            //changesLog.Add(log_DetailsDto8);

            //if (newClinic.FloorNo.HasValue)
            //{
            //    ChangeLog_Details log_DetailsDto9 = new ChangeLog_Details();
            //    log_DetailsDto9.FieldName = "FloorNo";
            //    log_DetailsDto9.NewValue = newClinic.FloorNo.HasValue ? newClinic.FloorNo.Value.ToString() : "";
            //    log_DetailsDto9.OldValue = "";
            //    log_DetailsDto9.status = 0;
            //    changesLog.Add(log_DetailsDto9);

            //}
            //if (!string.IsNullOrWhiteSpace(newClinic.Latitude))
            //{
            //    ChangeLog_Details log_DetailsDto10 = new ChangeLog_Details();
            //    log_DetailsDto10.FieldName = "Latitude";
            //    log_DetailsDto10.NewValue = newClinic.Latitude;
            //    log_DetailsDto10.OldValue = "";
            //    log_DetailsDto10.status = 0;
            //    changesLog.Add(log_DetailsDto10);
            //}
            //if (!string.IsNullOrWhiteSpace(newClinic.Longitude))
            //{
            //    ChangeLog_Details log_DetailsDto11 = new ChangeLog_Details();
            //    log_DetailsDto11.FieldName = "Longitude";
            //    log_DetailsDto11.NewValue = newClinic.Longitude;
            //    log_DetailsDto11.OldValue = "";
            //    log_DetailsDto11.status = 0;
            //    changesLog.Add(log_DetailsDto11);
            //}
            if (!string.IsNullOrWhiteSpace(newClinic.Name))
            {
                ChangeLog_Details log_DetailsDto12 = new ChangeLog_Details();
                log_DetailsDto12.FieldName = "Name";
                log_DetailsDto12.NewValue = newClinic.Name;
                log_DetailsDto12.OldValue = "";
                log_DetailsDto12.status = 0;
                changesLog.Add(log_DetailsDto12);
            }
            if (!string.IsNullOrWhiteSpace(newClinic.NameAr))
            {
                ChangeLog_Details log_DetailsDto13 = new ChangeLog_Details();
                log_DetailsDto13.FieldName = "NameAr";
                log_DetailsDto13.NewValue = newClinic.NameAr;
                log_DetailsDto13.OldValue = "";
                log_DetailsDto13.status = 0;
                changesLog.Add(log_DetailsDto13);
            }

            if (!string.IsNullOrWhiteSpace(newClinic.Email))
            {
                ChangeLog_Details log_DetailsDto13 = new ChangeLog_Details();
                log_DetailsDto13.FieldName = "Email";
                log_DetailsDto13.NewValue = newClinic.Email;
                log_DetailsDto13.OldValue = "";
                log_DetailsDto13.status = 0;
                changesLog.Add(log_DetailsDto13);
            }
            if (!string.IsNullOrWhiteSpace(imageURL))
            {
                ChangeLog_Details log_DetailsDto15 = new ChangeLog_Details();
                log_DetailsDto15.FieldName = "Logo";
                log_DetailsDto15.NewValue = imageURL;
                log_DetailsDto15.OldValue = "";
                log_DetailsDto15.status = 0;
                changesLog.Add(log_DetailsDto15);
            }
            if (newClinic.HealthEntityPhoneDtos != null)
            {
                foreach (var item in newClinic.HealthEntityPhoneDtos)
                {
                    ChangeLog_Details log_DetailsDto16 = new ChangeLog_Details();
                    log_DetailsDto16.FieldName = "Phone";
                    log_DetailsDto16.NewValue = item;
                    log_DetailsDto16.OldValue = "";
                    log_DetailsDto16.status = 0;
                    changesLog.Add(log_DetailsDto16);
                }

            }
            if (newClinic.HealthEntityServiceDtos != null)
            {
                foreach (var item in newClinic.HealthEntityServiceDtos)
                {
                    ChangeLog_Details log_DetailsDto16 = new ChangeLog_Details();
                    log_DetailsDto16.FieldName = "Service";
                    log_DetailsDto16.NewValue = item.ToString();
                    var newValS = _serviceRepository.Where(a => a.Id == item).FirstOrDefault();
                    if (newValS != null)
                        log_DetailsDto16.NewValueName = newValS.Name;
                    log_DetailsDto16.OldValue = "";
                    log_DetailsDto16.status = 0;
                    changesLog.Add(log_DetailsDto16);
                }
                //foreach (var item in subSpec)
                //{
                //    if (!newDoctor.DoctorSubSpecialist.Contains(item.Id))
                //    {
                //        ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                //        log_DetailsDto.FieldName = "SubSpecialistId";
                //        log_DetailsDto.OldValue = item.Id.ToString();
                //        var oldVal = _specialistRepository.Where(a => a.Id == item.SubSpecialistId).FirstOrDefault();
                //        if (oldVal != null)
                //            log_DetailsDto.OldValueName = oldVal.Name;
                //        log_DetailsDto.NewValue = "";
                //        log_DetailsDto.status = isApproved;
                //        log_DetailsDto.ForignKeyMain = oldDoctor.Id;
                //        changesSubLog.Add(log_DetailsDto);
                //    }
                //}
            }

            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }

        private void CreateClinicLog(UpdateHealthEntityDoctorDto newClinic, HealthEntity oldClinic, int PK, int UserID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.Clinic;
            createChange.ForignKeyMain = PK;
            createChange.ForignKeySub = newClinic.ClinicId;
            createChange.ChangeStatus = 0;
            createChange.userID = UserID;
            createChange.TablePK = newClinic.ClinicId;
            var changesLog = new List<ChangeLog_Details>();






            if (newClinic.Email != oldClinic.Email)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Email";
                log_DetailsDto.NewValue = newClinic.Email;
                log_DetailsDto.OldValue = oldClinic.Email;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            //if (newClinic.FixedFee != oldClinic.FixedFee)
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "FixedFee";
            //    log_DetailsDto.NewValue = newClinic.FixedFee.HasValue ? newClinic.FixedFee.Value.ToString() : "";
            //    log_DetailsDto.OldValue = oldClinic.FixedFee.ToString();
            //    log_DetailsDto.status = 0;
            //    changesLog.Add(log_DetailsDto);
            //}
            //if (newClinic.FloorNo != oldClinic.FloorNo)
            //{
            //    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            //    log_DetailsDto.FieldName = "FloorNo";
            //    log_DetailsDto.NewValue = newClinic.FloorNo.HasValue ? newClinic.FloorNo.Value.ToString() : "";
            //    log_DetailsDto.OldValue = oldClinic.FloorNo.ToString();
            //    log_DetailsDto.status = 0;
            //    changesLog.Add(log_DetailsDto);
            //}

            if (newClinic.Name != oldClinic.Name)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Name";
                log_DetailsDto.NewValue = newClinic.Name;
                log_DetailsDto.OldValue = oldClinic.Name;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.NameAr != oldClinic.NameAr)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "NameAr";
                log_DetailsDto.NewValue = newClinic.NameAr;
                log_DetailsDto.OldValue = oldClinic.NameAr;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (imageURL != null)
            {
                if (!oldClinic.Logo.Contains(imageURL))
                {
                    ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                    log_DetailsDto.FieldName = "Logo";
                    log_DetailsDto.NewValue = imageURL;
                    log_DetailsDto.OldValue = oldClinic.Logo;
                    log_DetailsDto.status = 0;
                    changesLog.Add(log_DetailsDto);
                }
            }
            //ChangeLog createSubChange = new ChangeLog();
            //createSubChange.ChangeDate = DateTime.Now.AddHours(3);
            //createSubChange.ChangeTypeID = (int)ChangeType.Update;
            //createSubChange.TableEnumID = (int)EnumChange.HealthEntityPhone;
            //createSubChange.TablePK = PK;
            //createSubChange.userID = UserID;
            //var changesSubLog = new List<ChangeLog_Details>();


            if (newClinic.HealthEntityPhoneDtos != null)
            {

                for (int i = 0; i < newClinic.HealthEntityPhoneDtos.Count; i++)
                {
                    var exist = _healthEntityPhoneRepository.Where(a => a.HealthEntityId == newClinic.ClinicId && a.Phone == newClinic.HealthEntityPhoneDtos[i]).FirstOrDefault();
                    if (exist == null)
                    {
                        //ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                        //log_DetailsDto.FieldName = "HealthEntityId";
                        //log_DetailsDto.NewValue = newClinic.ClinicId.ToString();
                        //log_DetailsDto.OldValue = newClinic.ClinicId.ToString();
                        //log_DetailsDto.status = 0;
                        //changesLog.Add(log_DetailsDto);
                        if (!string.IsNullOrWhiteSpace(newClinic.HealthEntityPhoneDtos[i]))
                        {
                            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                            log_DetailsDto2.FieldName = "Phone";
                            log_DetailsDto2.NewValue = newClinic.HealthEntityPhoneDtos[i];
                            log_DetailsDto2.NewValueName = newClinic.HealthEntityPhoneDtos[i];
                            log_DetailsDto2.OldValue = "";
                            log_DetailsDto2.status = 0;
                            changesLog.Add(log_DetailsDto2);
                        }
                    }

                }

                var OldPhones = _healthEntityPhoneRepository.Where(a => a.HealthEntityId == newClinic.ClinicId);
                foreach (var item in OldPhones)
                {
                    if (!newClinic.HealthEntityPhoneDtos.Contains(item.Phone) && !string.IsNullOrWhiteSpace(item.Phone))
                    {
                        ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                        log_DetailsDto2.FieldName = "Phone";
                        log_DetailsDto2.NewValue = "";
                        log_DetailsDto2.OldValue = item.Phone;
                        log_DetailsDto2.OldValueName = item.Phone;
                        log_DetailsDto2.status = 0;
                        changesLog.Add(log_DetailsDto2);
                    }
                }
            }
            if (newClinic.HealthEntityServiceDtos != null)
            {

                for (int i = 0; i < newClinic.HealthEntityServiceDtos.Count; i++)
                {
                    var exist = _healthEntityServiceRepository.Where(a => a.HealthEntityId == newClinic.ClinicId && a.ClinicServiceId == newClinic.HealthEntityServiceDtos[i]).FirstOrDefault();
                    if (exist == null)
                    {
                        //ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                        //log_DetailsDto.FieldName = "HealthEntityId";
                        //log_DetailsDto.NewValue = newClinic.ClinicId.ToString();
                        //log_DetailsDto.OldValue = newClinic.ClinicId.ToString();
                        //log_DetailsDto.status = 0;
                        //changesLog.Add(log_DetailsDto);
                        ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                        log_DetailsDto2.FieldName = "ClinicServiceId";
                        log_DetailsDto2.NewValue = newClinic.HealthEntityServiceDtos[i].ToString();
                        var newValS = _serviceRepository.Where(a => a.Id == newClinic.HealthEntityServiceDtos[i]).FirstOrDefault();
                        if (newValS != null)
                            log_DetailsDto2.NewValueName = newValS.Name;
                        log_DetailsDto2.OldValue = "";
                        log_DetailsDto2.status = 0;
                        changesLog.Add(log_DetailsDto2);
                    }

                }
                var OldServices = _healthEntityServiceRepository.Where(a => a.HealthEntityId == newClinic.ClinicId);
                foreach (var item in OldServices)
                {
                    if (!newClinic.HealthEntityServiceDtos.Contains(item.ClinicServiceId))
                    {
                        ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                        log_DetailsDto2.FieldName = "Service";
                        log_DetailsDto2.NewValue = "";
                        log_DetailsDto2.OldValue = item.ClinicService.Name;
                        log_DetailsDto2.status = 0;
                        changesLog.Add(log_DetailsDto2);
                    }
                }

            }
            if (newClinic.insurance_CompaniesIDDtos != null)
            {

                for (int i = 0; i < newClinic.insurance_CompaniesIDDtos.Count; i++)
                {

                    //ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                    //log_DetailsDto.FieldName = "HealthEntityId";
                    //log_DetailsDto.NewValue = newClinic.ClinicId.ToString();
                    //log_DetailsDto.OldValue = newClinic.ClinicId.ToString();
                    //log_DetailsDto.status = 0;
                    //changesLog.Add(log_DetailsDto);
                    ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                    log_DetailsDto2.FieldName = "InsCompanyID";
                    log_DetailsDto2.NewValue = newClinic.insurance_CompaniesIDDtos[i];
                    var newValS = _insurance_CompaniesRepository.Where(a => a.ID == newClinic.insurance_CompaniesIDDtos[i]).FirstOrDefault();
                    if (newValS != null)
                        log_DetailsDto2.NewValueName = newValS.Name;
                    log_DetailsDto2.OldValue = "";
                    log_DetailsDto2.status = 0;
                    changesLog.Add(log_DetailsDto2);

                }
                //var OldInsurance = _healthEntity_InsuranceCompanies.Where(a => a.HealthEntityID == newClinic.ClinicId);
                //foreach (var item in OldInsurance)
                //{
                //    if (newClinic.insurance_CompaniesDtos.Contains(item.InsCompanyID))
                //    {
                //        ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                //        log_DetailsDto2.FieldName = "Service";
                //        log_DetailsDto2.NewValue = "";
                //        log_DetailsDto2.OldValue = item.ClinicService.Name;
                //        log_DetailsDto2.status = 0;
                //        changesLog.Add(log_DetailsDto2);
                //    }
                //}

            }
            if (newClinic.HealthEntityFeaturesDtos != null)
            {

                for (int i = 0; i < newClinic.HealthEntityFeaturesDtos.Count; i++)
                {

                    //ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                    //log_DetailsDto.FieldName = "HealthEntityId";
                    //log_DetailsDto.NewValue = newClinic.ClinicId.ToString();
                    //log_DetailsDto.OldValue = newClinic.ClinicId.ToString();
                    //log_DetailsDto.status = 0;
                    //changesLog.Add(log_DetailsDto);
                    ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                    log_DetailsDto2.FieldName = "featureID";
                    log_DetailsDto2.NewValue = newClinic.HealthEntityFeaturesDtos[i].ToString();
                    var newValS = _FeaturesRepository.Where(a => a.Id == newClinic.HealthEntityFeaturesDtos[i]).FirstOrDefault();
                    if (newValS != null)
                        log_DetailsDto2.NewValueName = newValS.Name;
                    log_DetailsDto2.OldValue = "";
                    log_DetailsDto2.status = 0;
                    changesLog.Add(log_DetailsDto2);

                }
                //var OldInsurance = _healthEntity_InsuranceCompanies.Where(a => a.HealthEntityID == newClinic.ClinicId);
                //foreach (var item in OldInsurance)
                //{
                //    if (newClinic.insurance_CompaniesDtos.Contains(item.InsCompanyID))
                //    {
                //        ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
                //        log_DetailsDto2.FieldName = "Service";
                //        log_DetailsDto2.NewValue = "";
                //        log_DetailsDto2.OldValue = item.ClinicService.Name;
                //        log_DetailsDto2.status = 0;
                //        changesLog.Add(log_DetailsDto2);
                //    }
                //}

            }
            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                // _changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }


        private void CreateClinicExtraLog(CreateExtraInfoInHealthEntityDto newClinic, HealthEntity oldClinic, int PK, int UserID, string imageURL)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.Clinic;
            createChange.ForignKeyMain = PK;
            createChange.ForignKeySub = newClinic.ClinicId;
            createChange.TablePK = newClinic.ClinicId;
            createChange.ChangeStatus = 0;
            createChange.userID = UserID;
            var changesLog = new List<ChangeLog_Details>();
            if (newClinic.Address != oldClinic.Address && !(string.IsNullOrWhiteSpace(oldClinic.Address) && string.IsNullOrWhiteSpace(newClinic.Address)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Address";
                log_DetailsDto.NewValue = newClinic.Address;
                log_DetailsDto.OldValue = oldClinic.Address;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.ApartmentNo != oldClinic.ApartmentNo && !(string.IsNullOrWhiteSpace(oldClinic.ApartmentNo) && string.IsNullOrWhiteSpace(newClinic.ApartmentNo)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "ApartmentNo";
                log_DetailsDto.NewValue = newClinic.ApartmentNo;
                log_DetailsDto.OldValue = oldClinic.ApartmentNo;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.AreaId != oldClinic.AreaId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "AreaId";
                log_DetailsDto.NewValue = newClinic.AreaId.ToString();
                var newVal = _areaRepository.Where(a => a.Id == newClinic.AreaId).FirstOrDefault();
                if (newVal != null)
                    log_DetailsDto.NewValueName = newVal.Name;
                log_DetailsDto.OldValue = oldClinic.AreaId.ToString();
                var OLDVal = _areaRepository.Where(a => a.Id == oldClinic.AreaId).FirstOrDefault();
                if (OLDVal != null)
                    log_DetailsDto.OldValueName = OLDVal.Name;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.BlockNo != oldClinic.BlockNo && !(string.IsNullOrWhiteSpace(oldClinic.BlockNo) && string.IsNullOrWhiteSpace(newClinic.BlockNo)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "BlockNo";
                log_DetailsDto.NewValue = newClinic.BlockNo;
                log_DetailsDto.OldValue = oldClinic.BlockNo;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.CityId != oldClinic.CityId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "CityId";
                if (newClinic.CityId != null)
                {
                    log_DetailsDto.NewValue = newClinic.CityId.ToString();
                    var newVal = _cityRepository.Where(a => a.Id == newClinic.CityId).FirstOrDefault();
                    if (newVal != null)
                        log_DetailsDto.NewValueName = newVal.Name;
                }
                if (oldClinic.CityId != null)
                {
                    log_DetailsDto.OldValue = oldClinic.CityId.ToString();
                    var oldVal = _cityRepository.Where(a => a.Id == oldClinic.CityId).FirstOrDefault();
                    if (oldVal != null)
                        log_DetailsDto.OldValueName = oldVal.Name;
                }
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.CountryId != oldClinic.CountryId)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "CountryId";

                if (newClinic.CountryId != null)
                {
                    log_DetailsDto.NewValue = newClinic.CountryId.ToString();
                    var newVal = _countryRepository.Where(a => a.Id == newClinic.CountryId).FirstOrDefault();
                    if (newVal != null)
                        log_DetailsDto.NewValueName = newVal.Name;
                }
                if (oldClinic.CountryId != null)
                {
                    log_DetailsDto.OldValue = oldClinic.CountryId.ToString();
                    var oldVal = _countryRepository.Where(a => a.Id == oldClinic.CountryId).FirstOrDefault();
                    if (oldVal != null)
                        log_DetailsDto.NewValueName = oldVal.Name;
                }
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }

            if (newClinic.FloorNo != oldClinic.FloorNo)
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "FloorNo";
                log_DetailsDto.NewValue = newClinic.FloorNo.HasValue ? newClinic.FloorNo.Value.ToString() : "";
                log_DetailsDto.OldValue = oldClinic.FloorNo.ToString();
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.Latitude != oldClinic.Latitude && !(string.IsNullOrWhiteSpace(oldClinic.Latitude) && string.IsNullOrWhiteSpace(newClinic.Latitude)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Latitude";
                log_DetailsDto.NewValue = newClinic.Latitude;
                log_DetailsDto.OldValue = oldClinic.Latitude;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }
            if (newClinic.Longitude != oldClinic.Longitude && !(string.IsNullOrWhiteSpace(oldClinic.Longitude) && string.IsNullOrWhiteSpace(newClinic.Longitude)))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Longitude";
                log_DetailsDto.NewValue = newClinic.Longitude;
                log_DetailsDto.OldValue = oldClinic.Longitude;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }

            if (newClinic.Street != oldClinic.Street && !string.IsNullOrWhiteSpace(newClinic.Street))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "Street";
                log_DetailsDto.NewValue = newClinic.Street;
                log_DetailsDto.OldValue = oldClinic.Street;
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);
            }

            //ChangeLog createSubChange = new ChangeLog();
            //createSubChange.ChangeDate = DateTime.Now.AddHours(3);
            //createSubChange.ChangeTypeID = (int)ChangeType.Update;
            //createSubChange.TableEnumID = (int)EnumChange.HealthEntityPhone;
            //createSubChange.TablePK = PK;
            //createSubChange.userID = UserID;
            //var changesSubLog = new List<ChangeLog_Details>();
            if (changesLog.Count() > 0)
            {
                ChangeLog_Details log_DetailsDto1 = new ChangeLog_Details();
                log_DetailsDto1.FieldName = "Clinic";
                log_DetailsDto1.NewValue = _healthEntityRepository.GetById(newClinic.ClinicId).Name;

                log_DetailsDto1.status = 0;
                changesLog.Add(log_DetailsDto1);
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //  _changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }
        #endregion

        #region Clinic Schedule
        private string dayname(int dayID)
        {
            string dayName = "";
            switch (dayID)
            {
                case 0:
                    dayName = "Special Day";
                    break;
                case 1:
                    dayName = "Sunday";
                    break;
                case 2:
                    dayName = "Monday";
                    break;
                case 3:
                    dayName = "Tuesday";
                    break;
                case 4:
                    dayName = "Wednesday";
                    break;
                case 5:
                    dayName = "Thursday";
                    break;
                case 6:
                    dayName = "Friday";
                    break;
                case 7:
                    dayName = "Saturday";
                    break;

            }
            return dayName;
        }
        private string MedicalExaminationTypeName(int MedicalExaminationTypeId)
        {
            string MedicalExaminationTypename = "";
            switch (MedicalExaminationTypeId)
            {

                case 1:
                    MedicalExaminationTypename = "In-Clinic Booking";
                    break;
                case 2:
                    MedicalExaminationTypename = "Home visit";
                    break;
                case 3:
                    MedicalExaminationTypename = "Video Call";
                    break;
                case 4:
                    MedicalExaminationTypename = "Call";
                    break;


            }
            return MedicalExaminationTypename;
        }
        private void CreateSchedule_insert(CreateDoctorClinicWorkingSchedualDto newSchedule, int DoctorID, int userID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.Scheduele;
            createChange.ChangeStatus = 0;
            createChange.IsCritical = 1;
            createChange.userID = userID;
            createChange.ForignKeyMain = DoctorID;
            createChange.ForignKeySub = newSchedule.ClinicId;
            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "TimeFrom";
            log_DetailsDto.NewValue = newSchedule.TimeFrom;
            log_DetailsDto.OldValue = "";
            log_DetailsDto.status = 0;
            changesLog.Add(log_DetailsDto);



            ChangeLog_Details log_DetailsDto2 = new ChangeLog_Details();
            log_DetailsDto2.FieldName = "DayId";
            log_DetailsDto2.NewValue = newSchedule.DayId.ToString();
            log_DetailsDto2.NewValueName = dayname(newSchedule.DayId.Value);
            log_DetailsDto2.OldValue = "";
            log_DetailsDto2.status = 0;
            changesLog.Add(log_DetailsDto2);


            ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
            log_DetailsDto3.FieldName = "Fees";
            log_DetailsDto3.NewValue = newSchedule.Fees.ToString();
            log_DetailsDto3.OldValue = "";
            log_DetailsDto3.status = 0;
            changesLog.Add(log_DetailsDto3);


            ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
            log_DetailsDto4.FieldName = "FollowUp_Fees";
            log_DetailsDto4.NewValue = newSchedule.FollowUp_Fees?.ToString();
            log_DetailsDto4.OldValue = "";
            log_DetailsDto4.status = 0;
            changesLog.Add(log_DetailsDto4);


            ChangeLog_Details log_DetailsDto5 = new ChangeLog_Details();
            log_DetailsDto5.FieldName = "MedicalExaminationTypeId";
            log_DetailsDto5.NewValue = newSchedule.MedicalExaminationTypeId?.ToString();
            log_DetailsDto5.NewValueName = MedicalExaminationTypeName(newSchedule.MedicalExaminationTypeId.Value);
            log_DetailsDto5.OldValue = "";
            log_DetailsDto5.status = 0;
            changesLog.Add(log_DetailsDto5);

            ChangeLog_Details log_DetailsDto9 = new ChangeLog_Details();
            log_DetailsDto9.FieldName = "MaxNoOfPatients";
            log_DetailsDto9.NewValue = newSchedule.MaxNoOfPatients?.ToString();
            log_DetailsDto9.OldValue = "";
            log_DetailsDto9.status = 0;
            changesLog.Add(log_DetailsDto9);

            ChangeLog_Details log_DetailsDto7 = new ChangeLog_Details();
            log_DetailsDto7.FieldName = "TimeTo";
            log_DetailsDto7.NewValue = newSchedule.TimeTo;
            log_DetailsDto7.OldValue = "";
            log_DetailsDto7.status = 0;
            changesLog.Add(log_DetailsDto7);
            if (newSchedule.WorkingDate != null)
            {
                ChangeLog_Details log_DetailsDto8 = new ChangeLog_Details();
                log_DetailsDto8.FieldName = "Date";
                log_DetailsDto8.NewValue = newSchedule.WorkingDate.Value.ToString("yyyy-MM-dd");
                log_DetailsDto8.OldValue = "";
                log_DetailsDto8.status = 0;
                changesLog.Add(log_DetailsDto8);
            }


            //ChangeLog_Details log_DetailsDto6 = new ChangeLog_Details();
            //log_DetailsDto6.FieldName = "DurationMedicalExaminationId";
            //log_DetailsDto6.NewValue = newSchedule.DurationMedicalExaminationId?.ToString();
            //log_DetailsDto6.OldValue = "";
            //log_DetailsDto6.status = 0;
            //changesLog.Add(log_DetailsDto6);
            if (changesLog.Count() > 0)
            {
                ChangeLog_Details log_DetailsDto10 = new ChangeLog_Details();
                log_DetailsDto10.FieldName = "Clinic";
                log_DetailsDto10.NewValue = _healthEntityRepository.GetById(newSchedule.ClinicId).Name;
                log_DetailsDto10.OldValue = "";
                log_DetailsDto10.status = 0;
                changesLog.Add(log_DetailsDto10);
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }

        private void CreateScheduleLog(UpdateDoctorClinicWorkingSchedualDto newSchedule, DoctorWorkingDayTime oldSchedule, int pK, int userID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Update;
            createChange.TableEnumID = (int)EnumChange.Scheduele;
            createChange.TablePK = pK;
            createChange.ChangeStatus = 1;
            createChange.IsCritical = 1;
            createChange.userID = userID;
            createChange.ForignKeyMain = pK;
            createChange.ForignKeySub = newSchedule.ClinicId;
            createChange.userID = userID;
            var changesLog = new List<ChangeLog_Details>();
            if (newSchedule.TimeFrom != new DateTime(oldSchedule.TimeFrom.Ticks).ToString("HH:mm"))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "TimeFrom";
                log_DetailsDto.NewValue = newSchedule.TimeFrom;
                log_DetailsDto.OldValue = oldSchedule.TimeFrom.ToString();
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);

            }
            if (newSchedule.TimeTo != new DateTime(oldSchedule.TimeTo.Ticks).ToString("HH:mm"))
            {
                ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
                log_DetailsDto.FieldName = "TimeTo";
                log_DetailsDto.NewValue = newSchedule.TimeTo;
                log_DetailsDto.OldValue = oldSchedule.TimeTo.ToString();
                log_DetailsDto.status = 0;
                changesLog.Add(log_DetailsDto);

            }


            if (newSchedule.Fees != oldSchedule.Fees)
            {
                ChangeLog_Details log_DetailsDto3 = new ChangeLog_Details();
                log_DetailsDto3.FieldName = "Fees";
                log_DetailsDto3.NewValue = newSchedule.Fees.ToString();
                log_DetailsDto3.OldValue = oldSchedule.Fees.ToString();
                log_DetailsDto3.status = 0;
                changesLog.Add(log_DetailsDto3);
            }
            if (newSchedule.FollowUp_Fees != oldSchedule.FollowUp_Fees)
            {
                ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
                log_DetailsDto4.FieldName = "FollowUp_Fees";
                log_DetailsDto4.NewValue = newSchedule.FollowUp_Fees?.ToString() ?? string.Empty;
                log_DetailsDto4.OldValue = oldSchedule?.FollowUp_Fees?.ToString() ?? string.Empty;
                log_DetailsDto4.status = 0;
                changesLog.Add(log_DetailsDto4);
            }
            if (newSchedule.MaxNoOfPatients != oldSchedule.MaxNoOfPatients)
            {
                ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
                log_DetailsDto4.FieldName = "MaxNoOfPatients";
                log_DetailsDto4.NewValue = newSchedule.MaxNoOfPatients?.ToString() ?? string.Empty;
                log_DetailsDto4.OldValue = oldSchedule?.MaxNoOfPatients?.ToString() ?? string.Empty;
                log_DetailsDto4.status = 0;
                changesLog.Add(log_DetailsDto4);
            }
            if (newSchedule.MedicalExaminationTypeId.HasValue &&
                oldSchedule?.DoctorWorkingDay?.DoctorMedicalExaminationType != null &&
                newSchedule.MedicalExaminationTypeId != oldSchedule.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId)
            {
                ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
                log_DetailsDto4.FieldName = "MedicalExaminationType";
                log_DetailsDto4.NewValue = newSchedule.MedicalExaminationTypeId.HasValue ?
                    MedicalExaminationTypeName(newSchedule.MedicalExaminationTypeId.Value) : string.Empty;
                log_DetailsDto4.OldValue = oldSchedule?.DoctorWorkingDay?.DoctorMedicalExaminationType?.MedicalExaminationTypeId != null ?
                    MedicalExaminationTypeName(oldSchedule.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId) : string.Empty;
                log_DetailsDto4.status = 0;
                changesLog.Add(log_DetailsDto4);
            }

            if (newSchedule.ClinicId.HasValue)
            {
                var clinic = _healthEntityRepository.GetById(newSchedule.ClinicId.Value);
                if (clinic != null)
                {
                    ChangeLog_Details log_DetailsDto9 = new ChangeLog_Details();
                    log_DetailsDto9.FieldName = "Clinic";
                    log_DetailsDto9.NewValue = clinic.Name ?? string.Empty;
                    log_DetailsDto9.status = 0;
                    changesLog.Add(log_DetailsDto9);
                }
            }

            if (newSchedule.WorkingDate.HasValue)
            {
                var oldWorkingDate = oldSchedule?.DoctorWorkingDay?.WorkingDate;
                if (newSchedule.WorkingDate != oldWorkingDate)
                {
                    ChangeLog_Details log_DetailsDto4 = new ChangeLog_Details();
                    log_DetailsDto4.FieldName = "WorkingDate";
                    log_DetailsDto4.NewValue = newSchedule.WorkingDate.Value.ToString("yyyy-MM-dd");
                    log_DetailsDto4.OldValue = oldWorkingDate?.ToString("yyyy-MM-dd") ?? string.Empty;
                    log_DetailsDto4.status = 0;
                    changesLog.Add(log_DetailsDto4);
                }
            }


            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }

        #endregion

        #region Clinic Gallary
        private void CreateClinicGallaryLog_insert(CreateHealthEntityGalleryDto newClinicGallary, int userID, string imageURL, int DoctorID)
        {
            ChangeLog createChange = new ChangeLog();
            createChange.ChangeDate = DateTime.Now.AddHours(3);
            createChange.ChangeTypeID = (int)ChangeType.Insert;
            createChange.TableEnumID = (int)EnumChange.HealthEntityGallery;
            createChange.ChangeStatus = 0;

            createChange.userID = userID;
            createChange.ForignKeyMain = DoctorID;
            createChange.ForignKeySub = newClinicGallary.ClinicId;
            var changesLog = new List<ChangeLog_Details>();

            ChangeLog_Details log_DetailsDto = new ChangeLog_Details();
            log_DetailsDto.FieldName = "HealthEntityId";
            log_DetailsDto.NewValue = newClinicGallary.ClinicId.ToString();
            log_DetailsDto.OldValue = "";
            log_DetailsDto.status = 0;
            changesLog.Add(log_DetailsDto);




            ChangeLog_Details log_DetailsDto6 = new ChangeLog_Details();
            log_DetailsDto6.FieldName = "ImageUrl";
            log_DetailsDto6.NewValue = imageURL;
            log_DetailsDto6.OldValue = "";
            log_DetailsDto6.status = 0;
            changesLog.Add(log_DetailsDto6);

            if (changesLog.Count() > 0)
            {
                var outputEntity = _changeLogRepository.AddAsync(createChange);
                //_changeLogRepository.AddAsync(createSubChange);
                _unitOfWork.Commit();
                foreach (var item in changesLog)
                {
                    item.ChangeID = createChange.id;
                    _changeLogDetRepository.AddAsync(item);
                }
                //foreach (var item in changesSubLog)
                //{
                //    item.ChangeID = createSubChange.id;
                //    _changeLogDetRepository.AddAsync(item);
                //}
                _unitOfWork.Commit();
            }
        }

        #endregion






        public void update(int ChangeDetID, int UserID, int NewStatus)
        {

            var ChangeDet = _changeLogDetRepository.Get(doc => doc.id == ChangeDetID);
            var Change = _changeLogRepository.Get(doc => doc.id == ChangeDet.ChangeID);

            if (Change.TableEnumID == (int)EnumChange.Doctor)
            {
                var doctorEntity = _doctorRepository.Get(doc => doc.Id == Change.TablePK);
                var UserEntity = _userRepository.Get(doc => doc.Id == doctorEntity.UserId);
                if (NewStatus == 1)
                {
                    if (ChangeDet.FieldName == "Birthday")
                    {
                        doctorEntity.Birthday = Convert.ToDateTime(ChangeDet.NewValue);
                    }
                    if (ChangeDet.FieldName == "NationalID")
                    {
                        doctorEntity.NationalId = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "LicenseNumber")
                    {
                        doctorEntity.LicenseNumber = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "SyndicateID")
                    {
                        doctorEntity.SyndicateId = ChangeDet.NewValue;
                    }

                    if (ChangeDet.FieldName == "FacebookAccount")
                    {
                        doctorEntity.FacebookAccount = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "NickName")
                    {
                        doctorEntity.NickName = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "NickNameAr")
                    {
                        doctorEntity.NickNameAr = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "SeniorityLevelId")
                    {
                        doctorEntity.SeniorityLevelId = Convert.ToInt32(ChangeDet.NewValue);
                    }
                    if (ChangeDet.FieldName == "SpecialistId")
                    {
                        doctorEntity.SpecialistId = Convert.ToInt32(ChangeDet.NewValue);
                    }

                    if (ChangeDet.FieldName == "Website")
                    {
                        doctorEntity.Website = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "DoctorInfo")
                    {
                        doctorEntity.DoctorInfo = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "DoctorInfoAr")
                    {
                        doctorEntity.DoctorInfoAr = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "Image")
                    {
                        doctorEntity.Image = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "Email")
                    {
                        UserEntity.Email = ChangeDet.NewValue;
                    }

                    if (ChangeDet.FieldName == "FullName")
                    {
                        doctorEntity.FullName = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "FullNameAr")
                    {
                        doctorEntity.FullNameAr = ChangeDet.NewValue;
                    }
                    if (ChangeDet.FieldName == "GenderId")
                    {
                        doctorEntity.GenderId = Convert.ToInt32(ChangeDet.NewValue);
                    }
                }
                else
                {
                    if (ChangeDet.FieldName == "Birthday")
                    {
                        doctorEntity.Birthday = Convert.ToDateTime(ChangeDet.OldValue);
                    }

                    if (ChangeDet.FieldName == "NationalID")
                    {
                        doctorEntity.NationalId = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "LicenseNumber")
                    {
                        doctorEntity.LicenseNumber = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "SyndicateID")
                    {
                        doctorEntity.SyndicateId = ChangeDet.OldValue;
                    }

                    if (ChangeDet.FieldName == "FacebookAccount")
                    {
                        doctorEntity.FacebookAccount = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "SeniorityLevelId")
                    {
                        doctorEntity.SeniorityLevelId = Convert.ToInt32(ChangeDet.OldValue);
                    }
                    if (ChangeDet.FieldName == "SpecialistId")
                    {
                        doctorEntity.SpecialistId = Convert.ToInt32(ChangeDet.OldValue);
                    }

                    if (ChangeDet.FieldName == "Website")
                    {
                        doctorEntity.Website = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "DoctorInfo")
                    {
                        doctorEntity.DoctorInfo = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "DoctorInfoAr")
                    {
                        doctorEntity.DoctorInfoAr = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "Image")
                    {
                        doctorEntity.Image = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "Email")
                    {
                        UserEntity.Email = ChangeDet.OldValue;
                    }

                    if (ChangeDet.FieldName == "FullName")
                    {
                        doctorEntity.FullName = ChangeDet.OldValue;
                    }
                    if (ChangeDet.FieldName == "FullNameAr")
                    {
                        doctorEntity.FullNameAr = ChangeDet.OldValue;
                    }
                }

            }
            else if (Change.TableEnumID == (int)EnumChange.DoctorCertificate)
            {
                if (NewStatus == 1)
                {
                    var doctorEntity = _doctorRepository.Get(doc => doc.Id == Change.ForignKeyMain);
                    var allCertChanges = _changeLogDetRepository.Where(a => a.ChangeID == Change.id);
                    var doctorCertificate = _doctorCertificateRepository.GetById(Change.TablePK);


                    foreach (var item in allCertChanges)
                    {


                        if (item.FieldName == "Title")
                        {
                            doctorCertificate.Title = item.NewValue;
                        }
                        if (item.FieldName == "CertificateUrl")
                        {
                            doctorCertificate.CertificateUrl = item.NewValue;
                        }
                        if (item.FieldName == "Description")
                        {
                            doctorCertificate.Description = item.NewValue;
                        }
                        if (item.FieldName == "DescriptionAr")
                        {
                            doctorCertificate.DescriptionAr = item.NewValue;
                        }
                        if (item.FieldName == "TitleAr")
                        {
                            doctorCertificate.TitleAr = item.NewValue;
                        }
                        if (item.FieldName == "Year")
                        {
                            doctorCertificate.Year = Convert.ToInt32(item.NewValue);
                        }





                    }
                }

            }
            else if (Change.TableEnumID == (int)EnumChange.DoctorSubSpecialist)
            {



                List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();




                var allChanges = _changeLogDetRepository.Where(a => a.ChangeID == Change.id);
                foreach (var item in allChanges)
                {
                    var doctorEntity = _doctorRepository.Get(doc => doc.Id == Change.userID);
                    DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                    doctorSubSpecialist.SubSpecialistId = Convert.ToInt32(item.NewValue);
                    doctorSubSpecialist.DoctorId = Convert.ToInt32(doctorEntity.Id);
                    _doctorSubSpecialistRepository.Add(doctorSubSpecialist);
                }


                // _doctorSubSpecialistRepository.UpdateCrossTable(listDoctorSubSpecialist, p => p.DoctorId == doctorEntity.Id, "DoctorSubSpecialists");

            }
            else if (Change.TableEnumID == (int)EnumChange.Scheduele)
            {
                if (NewStatus == 1)
                {
                    var doctorEntity = _doctorRepository.Get(doc => doc.Id == Change.ForignKeyMain);
                    var allChanges = _changeLogDetRepository.Where(a => a.ChangeID == Change.id);
                    var Schedule = _doctorWorkingDayTimeRepository.GetById(Change.TablePK);
                    var ScheduleMain = Schedule.DoctorWorkingDay;
                    foreach (var item in allChanges)
                    {


                        if (item.FieldName == "TimeFrom")
                        {
                            TimeSpan time;
                            if (!TimeSpan.TryParse(item.NewValue, out time))
                            {
                                // handle validation error
                            }

                            Schedule.TimeFrom = time;
                        }
                        if (item.FieldName == "TimeTo")
                        {
                            TimeSpan time;
                            if (!TimeSpan.TryParse(item.NewValue, out time))
                            {
                                // handle validation error
                            }

                            Schedule.TimeTo = time;
                        }
                        if (item.FieldName == "Fees")
                        {
                            Schedule.Fees = Convert.ToDecimal(item.NewValue);
                        }
                        if (item.FieldName == "FollowUp_Fees")
                        {
                            Schedule.FollowUp_Fees = Convert.ToDecimal(item.NewValue);
                        }


                        if (item.FieldName == "MaxNoOfPatients")
                        {
                            Schedule.MaxNoOfPatients = Convert.ToInt32(item.NewValue);
                        }
                        if (item.FieldName == "WorkingDate")
                        {
                            ScheduleMain.WorkingDate = Convert.ToDateTime(item.NewValue);
                        }


                    }


                }

            }
            else if (Change.TableEnumID == (int)EnumChange.Clinic)
            {
                if (NewStatus == 1)
                {
                    //var doctorEntity = _doctorRepository.Get(doc => doc.Id == Change.ForignKeyMain);
                    var allChanges = _changeLogDetRepository.Where(a => a.ChangeID == Change.id);
                    var clinic = _healthEntityRepository.GetById(Convert.ToInt32(Change.ForignKeySub));
                    var phones = _healthEntityPhoneRepository.Where(a => a.HealthEntityId == clinic.Id).ToList();

                    var services = _healthEntityServiceRepository.Where(a => a.HealthEntityId == clinic.Id).ToList();

                    var insu = _healthEntity_InsuranceCompanies.Where(a => a.HealthEntityID == clinic.Id).ToList();
                    var fea = _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == clinic.Id).ToList();
                    foreach (var item in insu)
                    {
                        _healthEntity_InsuranceCompanies.Delete(item);
                    }
                    foreach (var item in fea)
                    {
                        _healthEntityFeaturesRepository.Delete(item);
                    }
                    foreach (var item in allChanges)
                    {


                        if (item.FieldName == "Email")
                        {


                            clinic.Email = item.NewValue;
                        }
                        if (item.FieldName == "Name")
                        {

                            clinic.Name = item.NewValue;
                        }
                        if (item.FieldName == "NameAr")
                        {
                            clinic.NameAr = item.NewValue;
                        }
                        if (item.FieldName == "Logo")
                        {
                            clinic.Logo = item.NewValue;
                        }
                        if (item.FieldName == "FloorNo")
                        {
                            clinic.FloorNo = Convert.ToInt32(item.NewValue);
                        }
                        if (item.FieldName == "CityId")
                        {
                            clinic.CityId = Convert.ToInt32(item.NewValue);
                        }
                        if (item.FieldName == "BlockNo")
                        {
                            clinic.BlockNo = item.NewValue;
                        }
                        if (item.FieldName == "AreaId")
                        {
                            clinic.AreaId = Convert.ToInt32(item.NewValue);
                        }
                        if (item.FieldName == "ApartmentNo")
                        {
                            clinic.ApartmentNo = item.NewValue;
                        }
                        if (item.FieldName == "Address")
                        {
                            clinic.Address = item.NewValue;
                        }
                        if (item.FieldName == "Phone")
                        {
                            //foreach (var ph in phones)
                            //{
                            //    _healthEntityPhoneRepository.Delete(ph);
                            //}
                            //_healthEntityPhoneRepository.Add(new HealthEntityPhone { HealthEntityId = clinic.Id, Phone = item.NewValue });
                            if (!string.IsNullOrWhiteSpace(item.NewValue))
                            {
                                _healthEntityPhoneRepository.Add(new HealthEntityPhone { HealthEntityId = clinic.Id, Phone = item.NewValue });
                            }
                            else if (!string.IsNullOrWhiteSpace(item.OldValue))
                            {
                                var OldPhones = _healthEntityPhoneRepository.Where(a => a.HealthEntityId == clinic.Id && a.Phone == item.OldValue).FirstOrDefault();
                                if (OldPhones != null)
                                {
                                    _healthEntityPhoneRepository.Delete(OldPhones);
                                }
                            }
                        }
                        if (item.FieldName == "ClinicServiceId")
                        {
                            //foreach (var srv in services)
                            //{
                            //    _healthEntityServiceRepository.Delete(srv);
                            //}
                            //_healthEntityServiceRepository.Add(new HealthEntityService { HealthEntityId = clinic.Id, ClinicServiceId = Convert.ToInt32(item.NewValue) });

                            if (!string.IsNullOrWhiteSpace(item.NewValue))
                            {
                                _healthEntityServiceRepository.Add(new HealthEntityService { HealthEntityId = clinic.Id, ClinicServiceId = Convert.ToInt32(item.NewValue) });
                            }
                            else if (!string.IsNullOrWhiteSpace(item.OldValue))
                            {
                                var Old = _healthEntityServiceRepository.Where(a => a.HealthEntityId == clinic.Id && a.ClinicServiceId == Convert.ToInt32(item.OldValue)).FirstOrDefault();
                                if (Old != null)
                                {
                                    _healthEntityServiceRepository.Delete(Old);
                                }
                            }
                        }
                        if (item.FieldName == "featureID")
                        {
                            //foreach (var srv in services)
                            //{
                            //    _healthEntityServiceRepository.Delete(srv);
                            //}
                            //_healthEntityServiceRepository.Add(new HealthEntityService { HealthEntityId = clinic.Id, ClinicServiceId = Convert.ToInt32(item.NewValue) });

                            if (!string.IsNullOrWhiteSpace(item.NewValue))
                            {
                                _healthEntityFeaturesRepository.Add(new HealthEntityFeatures
                                {
                                    HealthEntityID = clinic.Id,
                                    featureID = Convert.ToInt32(item.NewValue)
                                });
                            }
                            else if (!string.IsNullOrWhiteSpace(item.OldValue))
                            {
                                var Old = _healthEntityFeaturesRepository.Where(a => a.HealthEntityID == clinic.Id
                                && a.featureID == Convert.ToInt32(item.OldValue)).FirstOrDefault();
                                if (Old != null)
                                {
                                    _healthEntityFeaturesRepository.Delete(Old);
                                }
                            }
                        }



                    }


                }

            }

            ChangeDet.UserID = UserID;
            ChangeDet.status = NewStatus;
            ChangeDet.updateDate = DateTime.Now.AddHours(3);
            var detList = GetAllChangesByID(ChangeDet.ChangeID).Result.Data.Where(a => a.status == 0);
            if (detList.Count() == 0)
            {
                Change.ChangeStatus = 1;
            }
            _unitOfWork.Commit();

        }
        public async Task<IResponse<GetChangeTypeDto>> Create(CreateChangeTypeDto createChangeTypeDto)
        {
            // var validator = new AreaDtoValidation();
            // var result = validator.Validate(areaDto);

            var response = new Response<GetChangeTypeDto>();
            //  if (result.IsValid)
            // {

            var outputEntity = await _changeLogRepository.AddAsync(_mapper.Map<ChangeLog>(createChangeTypeDto));

            _unitOfWork.Commit();
            var data = _mapper.Map<GetChangeTypeDto>(outputEntity.Entity);
            response.Data = data;
            //}
            //else
            //{
            //    string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
            //    response.Success = false;
            //    response.Message = errorMessages;
            //}
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given areadto. </summary>
        ///
        /// <param name="areadto">  The area dto. </param>
        ///
        /// <returns>   AreaDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetChangeTypeDto>> Update(UpdateChangeTypeDto updateChangeTypeDto)
        {
            var response = new Response<GetChangeTypeDto>();
            if (updateChangeTypeDto.ChangeTypeID == 0 || updateChangeTypeDto.ChangeTypeID == 1)
            {
                Insert(updateChangeTypeDto);
            }
            else if (updateChangeTypeDto.ChangeTypeID == 2)
            {
                update(updateChangeTypeDto.id, updateChangeTypeDto.userID ?? 0, updateChangeTypeDto.NewStatus ?? 0);
            }
            else if (updateChangeTypeDto.ChangeTypeID == 3)
            {
                Delete(updateChangeTypeDto.id, updateChangeTypeDto.userID ?? 0, updateChangeTypeDto.NewStatus ?? 0);
            }
            return response;
        }

        private void Delete(int Changeid, int UserID, int NewStatus)
        {
            var change = _changeLogRepository.GetById(Changeid);
            if (NewStatus == 1)
            {

                if (change.TableEnumID == (int)EnumChange.Scheduele)
                {

                }
                else if (change.TableEnumID == (int)EnumChange.DoctorCertificate)
                {
                    var certificate = _doctorCertificateRepository.GetById(change.TablePK);
                    if (certificate != null)
                        _doctorCertificateRepository.Delete(certificate);
                }
                else if (change.TableEnumID == (int)EnumChange.HealthEntityGallery)
                {
                    var image = _healthEntityGalleryRepository.GetById(change.TablePK);
                    if (image != null)
                        _healthEntityGalleryRepository.Delete(image);
                }

            }

            var ChangeDet = GetAllChangesByID(Changeid).Result.Data;
            foreach (var item in ChangeDet)
            {
                var det = _changeLogDetRepository.GetById(item.id);
                det.UserID = UserID;
                det.status = NewStatus;
                det.updateDate = DateTime.Now.AddHours(3);
            }
            change.ChangeStatus = NewStatus;

            _unitOfWork.Commit();

        }

        private void Insert(UpdateChangeTypeDto updateChangeTypeDto)
        {
            var change = _changeLogRepository.GetById(updateChangeTypeDto.id);
            if (updateChangeTypeDto.NewStatus == 1)
            {
                if (change.TableEnumID == (int)EnumChange.DoctorDocuments)
                {

                    var doctorDocument = new DoctorDocument();
                    doctorDocument.DoctorId = change.ForignKeyMain.Value;
                    doctorDocument.DocumentUrl = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "DocumentUrl").FirstOrDefault().NewValue;
                    doctorDocument.LegalDocumentTypeId = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "LegalDocumentTypeId").FirstOrDefault().NewValue);
                    var outputEntity = _doctordocumentsRepository.Add(doctorDocument);
                    var doctorEntity = _doctorRepository.Get(doc => doc.Id == doctorDocument.DoctorId);
                    if (doctorEntity.ProfileStatus <= 2)
                    {
                        doctorEntity.ProfileStatus = 3;
                    }


                }
                if (change.TableEnumID == (int)EnumChange.HealthEntityGallery)
                {

                    var galary = new HealthEntityGallery();
                    galary.HealthEntityId = change.ForignKeySub.Value;
                    galary.ImageUrl = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "ImageUrl").FirstOrDefault().NewValue;
                    var outputEntity = _healthEntityGalleryRepository.Add(galary);



                }
                if (change.TableEnumID == (int)EnumChange.ClinicVideo)
                {

                    var galary = new HealthEntityVideos();
                    galary.HealthEntityId = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "HealthEntityId").
                        FirstOrDefault().NewValue);
                    galary.VideoURL = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "VideoURL").FirstOrDefault().NewValue;
                    var outputEntity = _healthEntityVideosRepository.Add(galary);
                }
                if (change.TableEnumID == (int)EnumChange.DoctorVideo)
                {

                    var galary = new Doctor_Videos();
                    galary.DoctorID = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "DoctorID").
                        FirstOrDefault().NewValue);
                    galary.VideoURL = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "VideoURL").FirstOrDefault().NewValue;
                    var outputEntity = _doctor_VideosRepository.Add(galary);
                }
                if (change.TableEnumID == (int)EnumChange.DoctorCertificate)
                {

                    var doctorcert = new DoctorCertificate();
                    doctorcert.DoctorId = change.ForignKeyMain.Value;
                    doctorcert.Title = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Title").FirstOrDefault().NewValue;
                    doctorcert.TitleAr = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "TitleAr").FirstOrDefault().NewValue;
                    doctorcert.Description = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Description").FirstOrDefault().NewValue;
                    doctorcert.DescriptionAr = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "DescriptionAr").FirstOrDefault().NewValue;
                    doctorcert.CertificateUrl = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "CertificateUrl").FirstOrDefault().NewValue;
                    doctorcert.Year = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Year").FirstOrDefault().NewValue);
                    var outputEntity = _doctorCertificateRepository.Add(doctorcert);
                    var doctorEntity = _doctorRepository.Get(doc => doc.Id == doctorcert.DoctorId);
                    if (doctorEntity.ProfileStatus <= 1)
                    {
                        doctorEntity.ProfileStatus = 2;
                    }


                }
                if (change.TableEnumID == (int)EnumChange.Clinic)
                {

                    //var healthEntity = new HealthEntity();


                    //healthEntity.Logo = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Logo").FirstOrDefault()?.NewValue;
                    //healthEntity.Address = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Address").FirstOrDefault()?.NewValue;
                    //healthEntity.ApartmentNo = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "ApartmentNo").FirstOrDefault()?.NewValue;
                    //healthEntity.AreaId = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "AreaId").FirstOrDefault()?.NewValue);
                    //healthEntity.BlockNo = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "BlockNo").FirstOrDefault()?.NewValue;

                    //healthEntity.CityId = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "CityId").FirstOrDefault()?.NewValue);
                    //healthEntity.CountryId = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "CountryId").FirstOrDefault()?.NewValue);
                    //healthEntity.Street = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Street").FirstOrDefault()?.NewValue;

                    //healthEntity.FloorNo = Convert.ToInt32(_changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "FloorNo").FirstOrDefault()?.NewValue);

                    //healthEntity.Latitude = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Latitude").FirstOrDefault()?.NewValue;
                    //healthEntity.Longitude = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Longitude").FirstOrDefault()?.NewValue;
                    //healthEntity.Name = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Name").FirstOrDefault()?.NewValue;
                    //healthEntity.NameAr = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "NameAr").FirstOrDefault()?.NewValue;
                    //healthEntity.HealthEntityTypeId = 1;

                    //var phones = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Phone").ToList();
                    //foreach (var item in phones)
                    //{
                    //    HealthEntityPhone healthEntityPhone = new HealthEntityPhone();
                    //    healthEntityPhone.Phone = item.NewValue;
                    //    healthEntity.HealthEntityPhones.Add(healthEntityPhone);
                    //}
                    //var Service = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "Service").ToList();
                    //foreach (var item in Service)
                    //{
                    //    HealthEntityService healthEntityserv = new HealthEntityService();
                    //    healthEntityserv.ClinicServiceId = Convert.ToInt32(item.NewValue);
                    //    healthEntity.HealthEntityServices.Add(healthEntityserv);
                    //}






                    // HealthEntityDoctor healthEntityDoctor = new HealthEntityDoctor();

                    //healthEntityDoctor.DoctorId = change.ForignKeyMain.Value;
                    //healthEntity.HealthEntityDoctors.Add(healthEntityDoctor);
                    //var outputEntity = _healthEntityRepository.AddAsync(healthEntity);
                    var clinc = _healthEntityRepository.GetById(change.TablePK);
                    if (clinc != null)
                    {
                        clinc.IsApproved = true;
                        _unitOfWork.Commit();
                    }

                }
                if (change.TableEnumID == (int)EnumChange.Scheduele)
                {
                    //  var doctorClinic =  _healthEntityDoctorRepository.Get(doc => doc.HealthEntityId == change.ForignKeySub && doc.DoctorId == change.ForignKeyMain);
                    //var DayID =     _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "DayId").FirstOrDefault()?.NewValue;
                    //  var DoctorMedicalExaminationTypeId = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "DoctorMedicalExaminationTypeId").FirstOrDefault()?.NewValue;

                    //  var HealthEntityDoctorWorkingDays = doctorClinic.DoctorWorkingDays.Where(wd => wd.DayId ==Convert.ToInt32( DayID)).ToList();
                    //  var HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                    //  if (HealthEntityDoctorWorkingDays == null || HealthEntityDoctorWorkingDays.Count() == 0)
                    //  {


                    //      HealthEntityDoctorWorkingDay.DayId =Convert.ToInt32( DayID);
                    //      HealthEntityDoctorWorkingDay.Inactive = false;
                    //      HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId =Convert.ToInt32( DoctorMedicalExaminationTypeId);


                    //      HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;

                    //      var outputEntity =   _doctorWorkingDayRepository.AddAsync(HealthEntityDoctorWorkingDay);

                    //  }
                    //  else
                    //  {
                    //      foreach (var item in HealthEntityDoctorWorkingDays)
                    //      {
                    //          if (item.DoctorMedicalExaminationType.MedicalExaminationTypeId ==Convert.ToInt32( DoctorMedicalExaminationTypeId))
                    //          {
                    //              HealthEntityDoctorWorkingDay = item;
                    //          }
                    //      }
                    //  }
                    //  DoctorWorkingDayTime doctorWorkingDayTime = new DoctorWorkingDayTime();
                    //  var DurationMedicalExaminationId = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.FieldName == "DurationMedicalExaminationId").FirstOrDefault()?.NewValue;

                    //  doctorWorkingDayTime.DurationMedicalExaminationId = Convert.ToInt32(DurationMedicalExaminationId);
                    //  doctorWorkingDayTime = _mapper.Map(createDoctorClinicWorkingSchedualDto, doctorWorkingDayTime);
                    //  int MedTypeID = 0;
                    //  var medType = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == doctorId && a.MedicalExaminationTypeId == createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value).ToList();
                    //  var medTyp = new DoctorMedicalExaminationType();
                    //  if (medType == null || medType.Count() == 0)
                    //  {

                    //      medTyp.DoctorId = doctorId.Value;
                    //      medTyp.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;
                    //      _doctorMedicalExaminationTypeRepository.Add(medTyp);
                    //      _unitOfWork.Commit();
                    //      MedTypeID = medTyp.Id;
                    //  }
                    //  else
                    //  {
                    //      medTyp = medType.ToList()[0];
                    //      MedTypeID = medType.ToList()[0].Id;
                    //  }
                    //  if (HealthEntityDoctorWorkingDay == null)
                    //  {
                    //      HealthEntityDoctorWorkingDay = new DoctorWorkingDay();
                    //      HealthEntityDoctorWorkingDay.DayId = createDoctorClinicWorkingSchedualDto.DayId;
                    //      HealthEntityDoctorWorkingDay.HealthEntityDoctorId = doctorClinic.Id;
                    //      HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                    //      _doctorWorkingDayRepository.Add(HealthEntityDoctorWorkingDay);
                    //      //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType = medTyp;
                    //      //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.DoctorId = doctorId ?? 0;
                    //      //HealthEntityDoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId = createDoctorClinicWorkingSchedualDto.MedicalExaminationTypeId.Value;

                    //  }

                    //  HealthEntityDoctorWorkingDay.DoctorMedicalExaminationTypeId = MedTypeID;
                    //  HealthEntityDoctorWorkingDay.DoctorWorkingDayTimes.Add(doctorWorkingDayTime);

                    //  _unitOfWork.Commit();
                }
                if (change.TableEnumID == (int)EnumChange.DoctorSubSpecialist)
                {



                    List<DoctorSubSpecialist> listDoctorSubSpecialist = new List<DoctorSubSpecialist>();




                    var allChanges = _changeLogDetRepository.Where(a => a.ChangeID == change.id);
                    var doctorEntity = _doctorRepository.Get(doc => doc.UserId == change.userID);
                    foreach (var item in allChanges)
                    {
                        if (!string.IsNullOrWhiteSpace(item.NewValue))
                        {

                            DoctorSubSpecialist doctorSubSpecialist = new DoctorSubSpecialist();
                            doctorSubSpecialist.SubSpecialistId = Convert.ToInt32(item.NewValue);
                            doctorSubSpecialist.DoctorId = Convert.ToInt32(doctorEntity.Id);
                            _doctorSubSpecialistRepository.Add(doctorSubSpecialist);
                        }
                        else if (!string.IsNullOrWhiteSpace(item.OldValue))
                        {
                            var oldInt = Convert.ToInt32(item.OldValue);
                            var old = _doctorSubSpecialistRepository.Where(a => a.DoctorId == doctorEntity.Id && a.SubSpecialistId == oldInt).FirstOrDefault();
                            if (old != null)
                            {
                                _doctorSubSpecialistRepository.Delete(old);
                            }
                        }
                    }


                    // _doctorSubSpecialistRepository.UpdateCrossTable(listDoctorSubSpecialist, p => p.DoctorId == doctorEntity.Id, "DoctorSubSpecialists");

                }
            }
            var ChangeDet = GetAllChangesByID(updateChangeTypeDto.id).Result.Data;
            foreach (var item in ChangeDet)
            {
                var det = _changeLogDetRepository.GetById(item.id);
                det.UserID = updateChangeTypeDto.userID.Value;
                det.status = updateChangeTypeDto.NewStatus.Value;
                det.updateDate = DateTime.Now.AddHours(3);

            }



            change.ChangeStatus = updateChangeTypeDto.NewStatus.Value;

            _unitOfWork.Commit();
        }

        public async Task<IResponse<List<GetChangeTypeDto>>> GetAllChanges(int StatusID)
        {
            var response = new Response<List<GetChangeTypeDto>>();
            var list = new List<ChangeLog>();
            if (StatusID == 0)
                list = await _changeLogRepository.GetAll().Where(a => a.IsCritical == 0 || a.IsCritical == null).ToListAsync();
            else
                list = await _changeLogRepository.GetAll().Where(a => a.IsCritical == 1).ToListAsync();

            // var changeLog = await _changeLogRepository.GetAll().Where(A=>A.IsCritical == StatusID).ToListAsync();
            var data = _mapper.Map<List<GetChangeTypeDto>>(list);
            foreach (var item in data)
            {
                var doc = _doctorRepository.GetById(item.TablePK ?? 0);
                if (doc != null)
                {
                    item.Docname = doc.FullName.Replace("*", " ");
                }

            }
            response.Data = data;
            return response;

        }

        public async Task<IResponse<List<GetChangeLog_DetailsDto>>> GetAllChangesByID(int ChangeLogID)
        {
            var response = new Response<List<GetChangeLog_DetailsDto>>();
            var changeLog = await _changeLogDetRepository.GetAll().Where(a => a.ChangeID == ChangeLogID).ToListAsync();
            response.Data = _mapper.Map<List<GetChangeLog_DetailsDto>>(changeLog);

            // Normalize image paths to blob URL
            foreach (var item in response.Data)
            {
                item.OldValue = ImagePathHelper.ToBlobImageUrl(item.OldValue);
                item.NewValue = ImagePathHelper.ToBlobImageUrl(item.NewValue);
            }

            return response;
        }
        public async Task<IResponse<PagedResultDto<GetDoctorDto>>> GetDoctorsWithNotifications(LogSearchInput input)
        {
            var response = new Response<PagedResultDto<GetDoctorDto>>();
            response.Data = new PagedResultDto<GetDoctorDto>();

            //var list = await _changeLogRepository.GetAll().Where(a => a.TableEnumID == (int)EnumChange.Doctor && a.IsCritical == StatusID).ToListAsync();
            //var listDocDoc = await _changeLogRepository.GetAll().Where(a => a.TableEnumID == (int)EnumChange.DoctorDocuments && a.IsCritical == StatusID).ToListAsync();
            //list.AddRange(listDocDoc);
            //var listDocCert = await _changeLogRepository.GetAll().Where(a => a.TableEnumID == (int)EnumChange.DoctorDocuments && a.IsCritical == StatusID).ToListAsync();
            //list.AddRange(listDocCert);
            //var listClinic = await _changeLogRepository.GetAll().Where(a => a.TableEnumID == (int)EnumChange.Clinic && a.IsCritical == StatusID).ToListAsync();
            //list.AddRange(listClinic);
            //var listClinicSch = await _changeLogRepository.GetAll().Where(a => a.TableEnumID == (int)EnumChange.Scheduele && a.IsCritical == StatusID).ToListAsync();
            //list.AddRange(listClinicSch);
            //var listClinicGal = await _changeLogRepository.GetAll().Where(a => a.TableEnumID == (int)EnumChange.HealthEntityGallery && a.IsCritical == StatusID).ToListAsync();
            //list.AddRange(listClinicGal);
            //
            try
            {
                var list = new List<ChangeLog>();
                var Q = _changeLogRepository.GetAll();
                //.OrderByDescending(a => a.id)

                //.Where(a => a.id > 0
                //& ((input.TableEnumID == null) || (a.TableEnumID == input.TableEnumID))
                //& ((input.ChangeType == null) || (a.ChangeTypeID == input.ChangeType))
                // & ((input.ChangeDate == null) || (a.ChangeDate.Date == input.ChangeDate.Value.Date))
                // )
                //;
                if (input.TableEnumID != null)

                    Q = Q.Where(a => a.TableEnumID == input.TableEnumID);
                if (input.ChangeType != null)
                    Q = Q.Where(a => a.ChangeTypeID == input.ChangeType);
                if (input.ChangeDate != null)
                    Q = Q.Where(a => a.ChangeDate.Date == input.ChangeDate.Value.Date);

                if (input.FromDate != null)
                    Q = Q.Where(a => a.ChangeDate.Date >= input.FromDate.Value.Date);

                if (input.ToDate != null)
                    Q = Q.Where(a => a.ChangeDate.Date <= input.ToDate.Value.Date);

                if (input.StatusID == 0)
                {
                    Q = Q.Where(a => a.IsCritical == 0 || a.IsCritical == null).OrderByDescending(a => a.ChangeDate);

                    response.Data.TotalCount = Q.Select(a => a.userID).Distinct().Count();


                    var dataList = new List<GetDoctorDto>();

                    var docIDList = new List<int>();
                    foreach (var item in Q)
                    {
                        if (!docIDList.Contains(item.userID.Value))
                            docIDList.Add(item.userID.Value);

                    }
                    var ret = docIDList.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();
                    foreach (var item in ret)
                    {
                        var doctor = _doctorRepository.Where(t => t.UserId == item).FirstOrDefault();
                        if (doctor != null)
                        {



                            var data = _mapper.Map<GetDoctorDto>(doctor);
                            var no = Q.Where(a => a.userID == item).Max(a => a.ChangeDate);
                            data.LastNotification = no;

                            //if (StatusID == 0)
                            //{
                            var seen = true;
                            var changes = Q.Where(a => a.userID == data.UserId && (a.IsCritical == 0 || a.IsCritical == null)).ToList();
                            foreach (var change in changes)
                            {
                                var seenLst = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.status == 0).ToList();
                                if (seenLst.Any())
                                    seen = false;
                            }
                            data.IsSeen = seen;
                            //}
                            //else
                            //    list = await _changeLogRepository.GetAll().Where(a => a.userID == userID && a.IsCritical == 1).ToListAsync();
                            dataList.Add(data);

                        }
                        response.Data.Items = dataList.OrderByDescending(a => a.ChangeDate).ToList();
                    }

                }
                else
                {
                    Q = Q.Where(a => a.IsCritical.HasValue && a.IsCritical.Value == 1).OrderByDescending(a => a.ChangeDate);
                    response.Data.TotalCount = Q.Count();
                    var docIDList = new List<int>();
                    foreach (var item in Q)
                    {
                        if (!docIDList.Contains(item.userID.Value))
                            docIDList.Add(item.userID.Value);

                    }
                    //Query = Query.OrderByDescending(a => a.ChangeDate);
                    var ret = docIDList.Skip(input.SkipCount).Take(input.MaxResultCount).ToList();
                    var dataList = new List<GetDoctorDto>();

                    foreach (var item in ret)
                    {
                        var doctor = _doctorRepository.Where(t => t.UserId == item).FirstOrDefault();
                        if (doctor != null)
                        {



                            var data = _mapper.Map<GetDoctorDto>(doctor);
                            var no = Q.Where(a => a.userID == item).Max(a => a.ChangeDate);
                            data.LastNotification = no;

                            //if (StatusID == 0)
                            //{
                            var seen = true;
                            var changes = Q.Where(a => a.userID == data.UserId && (a.IsCritical == 0 || a.IsCritical == null)).ToList();
                            foreach (var change in changes)
                            {
                                var seenLst = _changeLogDetRepository.Where(a => a.ChangeID == change.id && a.status == 0).ToList();
                                if (seenLst.Any())
                                    seen = false;
                            }
                            data.IsSeen = seen;
                            //}
                            //else
                            //    list = await _changeLogRepository.GetAll().Where(a => a.userID == userID && a.IsCritical == 1).ToListAsync();
                            dataList.Add(data);

                        }
                        response.Data.Items = dataList.OrderByDescending(a => a.ChangeDate).ToList();
                        //}
                        //else
                        //    list = await _changeLogRepository.GetAll().Where(a => a.userID == userID && a.IsCritical == 1).ToListAsync();

                    }
                    response.Data.Items = dataList.OrderByDescending(a => a.LastNotification).ToList();
                }



            }
            catch (Exception ex)
            {

                throw;
            }
            //var response = new Response<List<ChangeLog>>();



            return response;
        }

        public async Task<IResponse<List<ChangeLog>>> GetAllChangesByDoctorID(int doctorID, int StatusID)
        {
            var response = new Response<List<ChangeLog>>();
            var userID = _doctorRepository.Where(a => a.Id == doctorID).FirstOrDefault().UserId;
            var list = new List<ChangeLog>();
            if (StatusID == 0)
            {
                var seen = true;
                list = await _changeLogRepository.GetAll().Where(a => a.userID == userID && (a.IsCritical == 0 || a.IsCritical == null)).ToListAsync();
                foreach (var item in list)
                {
                    var seenLst = _changeLogDetRepository.Where(a => a.ChangeID == item.id && a.status == 0).ToList();
                    if (seenLst.Any())
                        seen = false;
                    item.IsSeen = seen;
                }

            }
            else
                list = await _changeLogRepository.GetAll().Where(a => a.userID == userID && a.IsCritical == 1).ToListAsync();

            //var list = await _changeLogRepository.GetAll().Where(a => a.userID == userID&& a.IsCritical== StatusID).ToListAsync();
            //var listDocDoc = await _changeLogRepository.GetAll().Where(a => a.ForignKeyMain == doctorID && a.TableEnumID == (int)EnumChange.DoctorDocuments && a.ChangeStatus == 0).ToListAsync();
            //list.AddRange(listDocDoc);
            //var listDocCert = await _changeLogRepository.GetAll().Where(a => a.ForignKeyMain == doctorID && a.TableEnumID == (int)EnumChange.DoctorCertificate && a.ChangeStatus == 0).ToListAsync();
            //list.AddRange(listDocCert);
            //var listClinic = await _changeLogRepository.GetAll().Where(a => a.ForignKeyMain == doctorID && a.TableEnumID == (int)EnumChange.Clinic && a.ChangeStatus == 0).ToListAsync();
            //list.AddRange(listClinic);
            //var listClinicSch = await _changeLogRepository.GetAll().Where(a => a.ForignKeyMain == doctorID && a.TableEnumID == (int)EnumChange.Scheduele && a.ChangeStatus == 0).ToListAsync();
            //list.AddRange(listClinicSch);
            //var listClinicGal = await _changeLogRepository.GetAll().Where(a => a.ForignKeyMain == doctorID && a.TableEnumID == (int)EnumChange.HealthEntityGallery && a.ChangeStatus == 0).ToListAsync();
            //list.AddRange(listClinicGal);
            //var listClinicSubSpec = await _changeLogRepository.GetAll().Where(a => a.TablePK == doctorID && a.TableEnumID == (int)EnumChange.HealthEntityGallery && a.ChangeStatus == 0).ToListAsync();
            //list.AddRange(listClinicGal);
            response.Data = list.OrderByDescending(a => a.ChangeDate).ToList();


            return response;
        }

        public Task<IResponse<GetChangeTypeDto>> CreateCreticalLog(CreateChangeTypeDto createChangeTypeDto)
        {
            throw new NotImplementedException();
        }


    }
}
