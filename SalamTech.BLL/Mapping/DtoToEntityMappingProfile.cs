using AutoMapper;
using SalamTech.Core.Entities;

using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.Blog;
using SalamTech.DTO.CRM;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.DoctorVacations;
using SalamTech.DTO.Features;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.MailRequest;
using SalamTech.DTO.Offers;
using SalamTech.DTO.Patient;
using SalamTech.DTO.PatientAccount;
using SalamTech.DTO.QandA;
using SalamTech.DTO.SeniorityLevel;
using SalamTech.DTO.Services;
using SalamTech.DTO.SubArea;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Mapping
{
    public class DtoToEntityMappingProfile : Profile
    {
        public DtoToEntityMappingProfile()
        {


            #region Survey
            CreateMap<CreateSurvey, Survey>();
            #endregion
            #region City Dtos To City Entity  
            CreateMap<CreateCityDto,City>();
            CreateMap<UpdateCityDto, City>();
            #endregion
            #region PatientAcoountDtos to PatientAccount Entity 
            CreateMap<UpdatePatientAccount, PatientAccount>();
            CreateMap<CreatePatientAccount, PatientAccount>();
            #endregion
            #region Doctor Vacations
            CreateMap<CreateDoctorVacationsDto,DoctorVacations>();
            CreateMap<UpdateDoctorVacationsDtto, DoctorVacations>();
            #endregion

            #region Area Dtos To Area Entity 
            CreateMap<CreateAreaDto, Area>();
            CreateMap<UpdateAreaDto, Area>();
            #endregion

            #region SubArea
            CreateMap<CreateSubArea, SubArea>();
            CreateMap<UpdateSubAreaDto, SubArea>();

            #endregion
            #region User Dtos To User Entity 
            CreateMap<CreateUserDto, User>().ForMember(dest => dest.CreatedDate, opts => opts.MapFrom(aa => DateTime.UtcNow));
            CreateMap<CreateUserByCSDto, User>().ForMember(dest => dest.CreatedDate, opts => opts.MapFrom(aa => DateTime.UtcNow));
            CreateMap<CreateUserByCSDto, CreateUserDto>();
            #endregion



            #region Specialist Dtos To Specialist Entity
            CreateMap<CreateSpecialistDto,Specialist>();
            CreateMap<UpdateSpecialistDto, Specialist>();
            #endregion

            #region Doctor Dtos To Doctor Entity
            CreateMap<createProfileDto, Doctor>();
            CreateMap<CreateExtraInfo, Doctor>();

            CreateMap<UpdateDoctorProfileDto, Doctor>();
            //   .AfterMap((src, dest, context) => dest.User.Email=src.Email);
            CreateMap<UpdateDoctorProfile, Doctor>();
                // .AfterMap((src, dest, context) => dest.User.Email = src.Email);
            CreateMap<CreateDoctorCertificateDto, DoctorCertificate>();
            CreateMap<UpdateDoctorCertificateDto, DoctorCertificate>()
                .ForMember(dest => dest.CreatedDate, opts => opts.MapFrom(aa => DateTime.UtcNow))
                .ForMember(dest => dest.Year, opts => opts.Condition(src => src.Year.HasValue));
            CreateMap<CreateDoctorCertificatePolyclinicDto, DoctorCertificate>();
             CreateMap<DoctorDocumentDto, DoctorDocument>();
            CreateMap<CreateDoctorDocumentDto, DoctorDocument>();
            CreateMap<updateDoctorDocumentDto, DoctorDocument>();
            CreateMap<DoctorSubSpecialistDto, DoctorSubSpecialist>();
            CreateMap<UpdateDoctorCSProfileDto, Doctor>()
                .ForMember(d => d.SpecialistId, opt => opt.Condition((src, dest, srcMember) => srcMember != null))
                .ForMember(d => d.SeniorityLevelId, opt => opt.Condition((src, dest, srcMember) => srcMember != null));


            #endregion

            #region HealthEntity Dtos To HealthEntity Entity
            CreateMap<HealthEntityDto, HealthEntity>()
                .ForMember(dest => dest.Code, opt =>
                {
                    // PreCondition runs BEFORE the value is read (Condition runs after, so src.Code.Value threw on null).
                    opt.PreCondition(src => src.Code.HasValue && src.Code.Value != Guid.Empty); // Don't map a missing / empty GUID
                    opt.MapFrom(src => src.Code ?? Guid.Empty);
                });
            CreateMap<CreateHealthEntityDoctorDto, HealthEntityDoctor>();
             CreateMap<CreateExtraInfoInHealthEntityDto, HealthEntity>().ForMember(dest => dest.Id, opts => opts.MapFrom(o => o.ClinicId));
            CreateMap<UpdateHealthEntityDoctorDto, HealthEntityDoctor>().ForMember(dest => dest.Id, opts => opts.MapFrom(o => o.ClinicId));
            CreateMap<UpdateDoctorClinicDto, HealthEntity>().ForMember(dest => dest.Id, opts => opts.MapFrom(o => o.ClinicId));

            #endregion
            #region HealthEntityGallery Dtos To HealthEntityGallery Entity
            CreateMap<CreateHealthEntityGalleryDto, HealthEntityGallery>().ForMember(dest => dest.HealthEntityId, opts => opts.MapFrom(o => o.ClinicId));
            CreateMap<OwnerDTO, Poly_owner>();
            CreateMap<InfoDto, Poly_info>();
            CreateMap<DoctorVideoDto, Doctor_Videos>();
            #endregion

            #region DoctorWorkingDay Dtos To DoctorWorkingDay Entity
            CreateMap<CreateDoctorClinicWorkingSchedualDto, DoctorWorkingDay>()
               .ForMember(dest => dest.DoctorWorkingDayTimes, opts => opts.Ignore());
            CreateMap<CreateDoctorClinicWorkingSchedualDto, DoctorWorkingDayTime>();
            CreateMap<HealthEntityDoctorWorkingSchedualDto, DoctorWorkingDay>()
              .ForMember(dest => dest.DoctorWorkingDayTimes, opts => opts.Ignore());
            CreateMap<HealthEntityDoctorWorkingSchedualDto, DoctorWorkingDayTime>()
                .ForMember(dest => dest.DurationMedicalExaminationId, 
                    opts => opts.MapFrom(src => src.DurationMedicalExaminationId == 0 ? null : (int?)src.DurationMedicalExaminationId));


            CreateMap<HealthEntityDoctorWorkingSchedualByCSDto, DoctorWorkingDay>()
              .ForMember(dest => dest.DoctorWorkingDayTimes, opts => opts.Ignore());
            CreateMap<HealthEntityDoctorWorkingSchedualByCSDto, DoctorWorkingDayTime>();
            #endregion

            #region SeniorityLevel Dtos To SeniorityLevel Entity  
            CreateMap<CreateSeniorityLevelDto, SeniorityLevel>();
            CreateMap<UpdateSeniorityLevelDto, SeniorityLevel>();
            #endregion

            #region PatientAppointment Dtos  To PatientAppointment Entity
            CreateMap<DoctorSearchAppointmentInPutDto, PatientAppointment>();

            #endregion

            #region ServicesSpecialist Dtos  To ServicesSpecialistEntity Entity
            CreateMap<CreateServicesDto, Service>();
            CreateMap<CreateServicesSpecialistDto, ServiceSpecialist>();
            CreateMap<UpdateServicesDto, Service>();
            CreateMap<CreateFeatureDto, features>();

            #endregion

            #region Patient Dtos to Patient Entity 

            CreateMap<CreatePatientProfileDto, Patient>();
            CreateMap<CreateExtraInfoInPatientProfileDto, Patient>();
            CreateMap<UpdatePatientProfileFirstStepDto, Patient>();
            CreateMap<CreateProfileDto, Patient>();
            CreateMap<UpdatePatientProfileDto, Patient>();
            CreateMap<CreatePatientMedicallInfoDto, PatientMedicalInfo>();
            CreateMap<UpdatePatientMedicalInfo, PatientMedicalInfo>();
            CreateMap<CreatePatientFavoirtDoctorDto, PatientFavoirtDoctor>();
            CreateMap<CreatePatientEmr, PatientEmr>();
            CreateMap<PatientEmrDetailDto, PatientEmrdetail>();
            CreateMap<patientEmrDocumentDto, PatientEmrdocument>();
            CreateMap<CreatePatientEmrDetailsDto, PatientEmrdetail>();
                //.ForMember(dest => dest., opts => opts.MapFrom(o => o.EmrId));
            CreateMap<CreatePatientEmrDocumentDto, PatientEmrdocument>();
            // .ForMember(dest => dest.PatientEmrid, opts => opts.MapFrom(p => p.EmrId));
            CreateMap<CreatePatientAppointmentDto, PatientAppointment>().ForMember(dest => dest.DoctorWorkingDayTimeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTimeId));
            CreateMap<CreateDoctorRateDto, DoctorRate>();
            CreateMap<CreatePatientAppointmentCSDto, PatientAppointment>().ForMember(dest => dest.DoctorWorkingDayTimeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTimeId));





            #endregion
            #region PatientAccount
            CreateMap<CreatePatientAccount, PatientAccount>();
            CreateMap<Invoice, InvoiceDto>();
            #endregion


            #region DoctorRate DTos to DoctorRate Entity
           
            #endregion
            #region LookUp
            CreateMap<CreateHighlightDto, Highlights>();
            CreateMap<CreateContactDto, ContactUs>();

            CreateMap<UpdateHighlightDto, Highlights>();
            CreateMap<CreateBlog,Blog>();
            CreateMap<CreateQandADto, QandA>();
            CreateMap<CreateMedicalConsultationFormDto, MedicalConsultationForm>();
            CreateMap<UpdateMedicalConsultationFormDto, MedicalConsultationForm>();
            CreateMap<CreateMobileClinicFormDto, MobileClinicForm>();
            CreateMap<UpdateMobileClinicFormDto, MobileClinicForm>();
            CreateMap<CreateMonitoringDeviceLevelDto, MonitoringDeviceLevel>()
                .ForMember(dest => dest.Image, opts => opts.Ignore());
            CreateMap<CreateMonitoringDeviceDto, MonitoringDevice>();
            CreateMap<CreateDailyInformationDto, DailyInformation>();
            CreateMap<CreateMonitoringDeviceRequestDto, MonitoringDeviceRequest>();
            CreateMap<CreateNursingServiceDto, NursingService>()
                .ForMember(dest => dest.FromDay, opt => opt.Ignore())
                .ForMember(dest => dest.ToDay, opt => opt.Ignore())
                .ForMember(dest => dest.FromHour, opt => opt.Ignore())
                .ForMember(dest => dest.ToHour, opt => opt.Ignore());
            CreateMap<UpdateNursingServiceDto, NursingService>()
                .ForMember(dest => dest.FromDay, opt => opt.Ignore())
                .ForMember(dest => dest.ToDay, opt => opt.Ignore())
                .ForMember(dest => dest.FromHour, opt => opt.Ignore())
                .ForMember(dest => dest.ToHour, opt => opt.Ignore());
            #endregion
            #region Insurance
            CreateMap<CreateInsurance_CompaniesDto, Insurance_Companies>();
            CreateMap<Insurance_CompaniesDto, Insurance_Companies>();
            CreateMap<InsertHealthEntity_InsuranceCompaniesDTO, HealthEntity_InsuranceCompanies>();
            #endregion

            CreateMap<CreateInsurance_CompaniesDto, Insurance_Companies>();
            CreateMap<Insurance_CompaniesDto, Insurance_Companies>();
            CreateMap<InsertHealthEntity_InsuranceCompaniesDTO, HealthEntity_InsuranceCompanies>();
            CreateMap<GetPackageDTO, V_Packages>();
            CreateMap<CreatePatient_InsuranceDTO, Patient_Insurance>();
            CreateMap<CreateHealthEntityOffersDTO, HealthEntity_Offers>();
            CreateMap<UpdateHealthEntityOffer, HealthEntity_Offers>();
            CreateMap<CreateActivitiesDTO, CRM_Activities>();
            CreateMap<CreateTicketsDTO, CRM_Tickets>();
            CreateMap<HealthEntityVideoDto, HealthEntityVideos>();

            CreateMap<CreateRoyalMediaFormcsDto, RoyalMediaFormcs>();
            CreateMap<UpdateRoyalMediaFormcsDto, RoyalMediaFormcs>();
            CreateMap<CreateRequestTypeRoyalMediaDto, RequestTypeRoyalMedia>();
            CreateMap<UpdateRequestTypeRoyalMediaDto, RequestTypeRoyalMedia>();

            CreateMap<CreatePostSectionDto, PostSection>();
            CreateMap<UpdatePostSectionDto, PostSection>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => 
                    srcMember != null && 
                    (!(srcMember is string str) || !string.IsNullOrEmpty(str))));

            // ActiveOffers_Totals Mappings
            CreateMap<CreateActiveOffers_TotalsDto, ActiveOffers_Totals>();
            CreateMap<UpdateActiveOffers_TotalsDto, ActiveOffers_Totals>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => 
                    srcMember != null && 
                    (!(srcMember is string str) || !string.IsNullOrEmpty(str))));
            
        }
    }
}
