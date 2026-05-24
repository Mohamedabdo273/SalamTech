using AutoMapper;
using SalamTech.BLL.Extensions;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.Appointment;
using SalamTech.DTO.Day;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.DurationMedicalExamination;
using SalamTech.DTO.FoodAllergy;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.LegalDocumentType;
using SalamTech.DTO.MedicalExaminationType;
using SalamTech.DTO.MedicineAllergy;
using SalamTech.DTO.Occupation;
using SalamTech.DTO.Patient;
using SalamTech.DTO.SeniorityLevel;
using SalamTech.DTO.Service;
using SalamTech.DTO.Services;
using SalamTech.DTO.Status;
using SalamTech.DTO.Ads;
using SalamTech.DTO.AppVersion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SalamTech.DTO.DoctorDashboard;
using SalamTech.DTO.PatientAccount;
using SalamTech.DTO.NationalVacations;
using SalamTech.DTO.DoctorVacations;
using SalamTech.DTO.MailRequest;
using SalamTech.DTO.QandA;
using SalamTech.DTO.SalamtakGate;
using SalamTech.DTO.Offers;
using SalamTech.DTO.CRM;
using SalamTech.DTO.SubArea;
using SalamTech.DTO.Features;
using SalamTech.DTO.V_test;
using SalamTech.DTO.Blog;

namespace SalamTech.BLL.Mapping
{
    public class EntityToDtoMappingProfile : Profile
    {
        private class ImagePathConverter : IValueConverter<string, string>
        {
            public string Convert(string sourceMember, ResolutionContext context)
            {
                return ImagePathHelper.ToBlobImageUrl(sourceMember);
            }
        }
        public EntityToDtoMappingProfile()
        {
            // Apply the ImagePathConverter only when there is a source member to convert from.
            // This avoids AutoMapperConfigurationException when a destination "Image" property
            // is mapped from a custom expression (no single source member).
            ForAllPropertyMaps(
                pm => pm?.SourceMember != null
                      && pm?.DestinationMember is System.Reflection.PropertyInfo pi
                      && pi.PropertyType == typeof(string)
                      && (
                          pi.Name.Equals("Image", StringComparison.OrdinalIgnoreCase) ||
                          pi.Name.Equals("ImageUrl", StringComparison.OrdinalIgnoreCase) ||
                          pi.Name.Equals("ImageURL", StringComparison.OrdinalIgnoreCase) ||
                          pi.Name.Equals("DoctorImage", StringComparison.OrdinalIgnoreCase) ||
                          pi.Name.Equals("PatientImage", StringComparison.OrdinalIgnoreCase) ||
                          pi.Name.EndsWith("Image", StringComparison.OrdinalIgnoreCase)
                      ),
                (pm, cfg) =>
                {
                    cfg.ConvertUsing(new ImagePathConverter());
                }
            );

            #region
            CreateMap<BloodType, GetBloodTypeDto>();
            #endregion

            #region Survey
            CreateMap<Survey, GetSurveyDto>();
            #endregion

            #region ads
            CreateMap<Ads, GetAdsDto>();
            CreateMap<Ads, GetHomeAdsDto>();
            CreateMap<Ad_Images, GetAd_ImagesDto>();
            CreateMap<Ad_Periods, GetAd_periodDto>();
            #endregion

            #region PatientRelationshipType
            CreateMap<PatientRelationshipType, GetPatientRelationshipTypeDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom((src, dest, destMember, context) =>
                {
                    var lang = context.Items.TryGetValue("Lang", out var l) ? l?.ToString()?.ToLower() : "en";
                    return lang == "ar" ? src.NameAr : src.Name;
                }));
            #endregion

            CreateMap<MedicalConsultationForm, GetMedicalConsultationFormDto>()
                .ForMember(dest => dest.FullName, opts => opts.MapFrom(src =>
                    string.IsNullOrWhiteSpace(src.FullName)
                        ? string.Empty
                        : src.FullName.Replace("*", " ")));

            CreateMap<MobileClinicForm, GetMobileClinicFormDto>();
            CreateMap<NursingService, GetNursingServiceDto>();
            CreateMap<MonitoringDeviceLevel, GetMonitoringDeviceLevelDto>()
                .ForMember(dest => dest.DisplayName, opts => opts.MapFrom((src, dest, destMember, context) =>
                    context.Options.Items.ContainsKey("Lang") && context.Options.Items["Lang"].ToString().ToLower() == "ar"
                        ? src.Name : src.NameEn));
            CreateMap<MonitoringDevice, GetMonitoringDeviceDto>()
                .ForMember(dest => dest.DisplayName, opts => opts.MapFrom((src, dest, destMember, context) =>
                    context.Options.Items.ContainsKey("Lang") && context.Options.Items["Lang"].ToString().ToLower() == "ar"
                        ? src.NameAr : src.Name));
            CreateMap<DailyInformation, GetDailyInformationDto>()
                .ForMember(dest => dest.DisplayName, opts => opts.MapFrom((src, dest, destMember, context) =>
                    context.Options.Items.ContainsKey("Lang") && context.Options.Items["Lang"].ToString().ToLower() == "ar"
                        ? src.NameAr : src.Name));
            CreateMap<MonitoringDeviceRequest, GetMonitoringDeviceRequestDto>()
                .ForMember(dest => dest.CityName, opts => opts.MapFrom((src, dest, destMember, context) =>
                    context.Options.Items.ContainsKey("Lang") && context.Options.Items["Lang"].ToString().ToLower() == "ar"
                        ? (src.City != null ? src.City.NameAr : null)
                        : (src.City != null ? src.City.Name : null)))
                .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>
                    context.Options.Items.ContainsKey("Lang") && context.Options.Items["Lang"].ToString().ToLower() == "ar"
                        ? (src.Area != null ? src.Area.NameAr : null)
                        : (src.Area != null ? src.Area.Name : null)));

            #region MedicineAllergy Entity to MedicineAllergyDtos
            CreateMap<MedicineAllergy, GetMedicineAllergy>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            #endregion
            #region PatientAccount
            CreateMap<PatientAccount, GetPatientAccountDto>()
                            .ForMember(dest => dest.PatientFulltname, opts => opts.MapFrom((src, dest, destMember, context) =>
                            {
                                if (context.Options.Items.Count != 0)
                                {
                                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                    {
                                        return src.Patient.FullNameAr.Replace("*", " ");
                                    }
                                    else
                                    {

                                        return src.Patient.FullName.Replace("*", " ");
                                    }
                                }
                                else
                                {

                                    return src.Patient.FullName.Replace("*", " ");
                                }
                            }));
            CreateMap<CreatePatientAccount, PatientAccount>();
            CreateMap<Invoice, InvoiceDto>();
            #endregion
            #region FoodAllergy Entity to FoodAllergyDtos
            CreateMap<FoodAllergy, GetFoodAllergyDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            #endregion
            #region Doctor Entity To Doctor Dtos
            CreateMap<Doctor, GetDoctorDto>()
                 .ForMember(dest => dest.GenderName, opts => opts.MapFrom((src, dest, destMember, context) =>

                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {

                             return src.Gender.NameAr;
                         }
                         else
                         {
                             return src.Gender.Name;
                         }
                     }
                     else
                     {
                         return src.Gender.Name;
                     }
                 }))
                  .ForMember(dest => dest.CreatedByName, opts => opts.MapFrom(o => o.User.CreatedByNavigation.Name))
                   .ForMember(dest => dest.SeniorityLevelName, opts => opts.MapFrom((src, dest, destMember, context) =>

                   {
                       if (context.Options.Items.Count != 0)
                       {
                           if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                           {

                               return src.SeniorityLevel != null ? src.SeniorityLevel.NameAr : string.Empty;
                           }
                           else
                           {
                               return src.SeniorityLevel != null ? src.SeniorityLevel.Name : string.Empty;
                           }
                       }
                       else
                       {
                           return src.SeniorityLevel != null ? src.SeniorityLevel.NameAr : string.Empty;
                       }
                   }))
                   .ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>

                   {
                       if (context.Options.Items.Count != 0)
                       {
                           if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                           {

                               return src.Specialist != null ? src.Specialist.NameAr : string.Empty;
                           }
                           else
                           {
                               return src.Specialist != null ? src.Specialist.Name : string.Empty;
                           }
                       }
                       else
                       {
                           return src.Specialist != null ? src.Specialist.NameAr : string.Empty;
                       }
                   }))
             .ForMember(dest => dest.FullName, opts => opts.MapFrom(o => o.FullName.Replace('*', ' ')))
             .ForMember(dest => dest.FullNameAr, opts => opts.MapFrom(o => o.FullNameAr.Replace('*', ' ')))
             .ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.User.Phone))
             .ForMember(dest => dest.Email, opts => opts.MapFrom(o => o.User.Email))
             .ForMember(dest => dest.UserId, opts => opts.MapFrom(o => o.User.Id))
            .ForMember(dest => dest.StatusName, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {

                        return src.Status.NameAr;
                    }
                    else
                    {
                        return src.Status.Name;
                    }
                }
                else
                {
                    return src.Status.Name;
                }
            }));
            CreateMap<Doctor, DoctorProfileStatusDto>();
            CreateMap<HealthEntityDoctor, DoctorClinicsShortDTO>();
            CreateMap<Doctor_Videos, DoctorVideoDto>();
            CreateMap<Doctor_Videos, GetDoctorVideoDto>();
            CreateMap<DoctorCertificate, DoctorProfileStatusDto>();
            CreateMap<Doctor, GetDoctorProfileDto>()
                 .ForMember(dest => dest.Email, opts => opts.MapFrom(o => o.User != null ? o.User.Email : null))
                 .ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.User.Phone))
                 .ForMember(dest => dest.UserId, opts => opts.MapFrom(o => o.User.Id))
                  .ForMember(dest => dest.Image, opts => opts.MapFrom(o => ImagePathHelper.ToBlobImageUrl(o.Image)))
                 .ForMember(dest => dest.GenderName, opts => opts.MapFrom((src, dest, destMember, context) =>

                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {

                             return src.Gender.NameAr;
                         }
                         else
                         {
                             return src.Gender.Name;
                         }
                     }
                     else
                     {
                         return src.Gender.Name;
                     }
                 }))
                      .ForMember(dest => dest.StatusName, opts => opts.MapFrom((src, dest, destMember, context) =>

                      {
                          if (context.Options.Items.Count != 0)
                          {
                              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                              {

                                  return src.Status.NameAr;
                              }
                              else
                              {
                                  return src.Status.Name;
                              }
                          }
                          else
                          {
                              return src.Status.Name;
                          }
                      }))

                       .ForMember(dest => dest.SeniorityLevelName, opts => opts.MapFrom((src, dest, destMember, context) =>

                       {
                           if (context.Options.Items.Count != 0)
                           {
                               if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                               {

                                   return src.SeniorityLevel != null ? src.SeniorityLevel.NameAr : string.Empty;
                               }
                               else
                               {
                                   return src.SeniorityLevel != null ? src.SeniorityLevel.Name : string.Empty;
                               }
                           }
                           else
                           {
                               return src.SeniorityLevel != null ? src.SeniorityLevel.NameAr : string.Empty;
                           }
                       }))

                  .ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>

                  {
                      if (context.Options.Items.Count != 0)
                      {
                          if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                          {

                              return src.Specialist != null ? src.Specialist.NameAr : string.Empty;
                          }
                          else
                          {
                              return src.Specialist != null ? src.Specialist.Name : string.Empty;
                          }
                      }
                      else
                      {
                          return src.Specialist != null ? src.Specialist.Name : string.Empty;
                      }
                  }))
                    .ForMember(dest => dest.NationalityName, opts => opts.MapFrom((src, dest, destMember, context) =>

                    {
                        if (context.Options.Items.Count != 0)
                        {
                            if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                            {

                                return src.Nationality.NameAr;
                            }
                            else
                            {
                                return src.Nationality.Name;
                            }
                        }
                        else
                        {
                            return src.Nationality.Name;
                        }
                    }))
                    .AfterMap((src, dest, context) => dest.SubSpecialistName.AddRange(src.DoctorSubSpecialists.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.SubSpecialist.NameAr : s.SubSpecialist.Name).ToList()));


            CreateMap<Doctor, GetDoctorProfileAndClinicDto>()
                 .ForMember(dest => dest.Email, opts => opts.MapFrom(o => o.User != null ? o.User.Email : null))
                 .ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.User.Phone))
                   .ForMember(dest => dest.UserId, opts => opts.MapFrom(o => o.User.Id))
                 .ForMember(dest => dest.GenderName, opts => opts.MapFrom((src, dest, destMember, context) =>

                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {

                             return src.Gender.NameAr;
                         }
                         else
                         {
                             return src.Gender.Name;
                         }
                     }
                     else
                     {
                         return src.Gender.Name;
                     }
                 }))
                      .ForMember(dest => dest.StatusName, opts => opts.MapFrom((src, dest, destMember, context) =>

                      {
                          if (context.Options.Items.Count != 0)
                          {
                              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                              {

                                  return src.Status.NameAr;
                              }
                              else
                              {
                                  return src.Status.Name;
                              }
                          }
                          else
                          {
                              return src.Status.Name;
                          }
                      }))

                       .ForMember(dest => dest.SeniorityLevelName, opts => opts.MapFrom((src, dest, destMember, context) =>

                       {
                           if (context.Options.Items.Count != 0)
                           {
                               if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                               {

                                   return src.SeniorityLevel != null ? src.SeniorityLevel.NameAr : string.Empty;
                               }
                               else
                               {
                                   return src.SeniorityLevel != null ? src.SeniorityLevel.Name : string.Empty;
                               }
                           }
                           else
                           {
                               return src.SeniorityLevel != null ? src.SeniorityLevel.NameAr : string.Empty;
                           }
                       }))

                  .ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>

                  {
                      if (context.Options.Items.Count != 0)
                      {
                          if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                          {

                              return src.Specialist != null ? src.Specialist.NameAr : string.Empty;
                          }
                          else
                          {
                              return src.Specialist != null ? src.Specialist.Name : string.Empty;
                          }
                      }
                      else
                      {
                          return src.Specialist != null ? src.Specialist.Name : string.Empty;
                      }
                  }))
                    .ForMember(dest => dest.NationalityName, opts => opts.MapFrom((src, dest, destMember, context) =>

                    {
                        if (context.Options.Items.Count != 0)
                        {
                            if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                            {

                                return src.Nationality.NameAr;
                            }
                            else
                            {
                                return src.Nationality.Name;
                            }
                        }
                        else
                        {
                            return src.Nationality.Name;
                        }
                    }))
                    .AfterMap((src, dest, context) => dest.SubSpecialistName.AddRange(src.DoctorSubSpecialists.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.SubSpecialist.NameAr : s.SubSpecialist.Name).ToList()));


            CreateMap<DoctorDocument, GetDoctorDocumentDto>().ForMember(dest => dest.ProfileStatus, opts => opts.MapFrom(o => o.Doctor.ProfileStatus));
            CreateMap<DoctorCertificate, GetDoctorCertificateDto>().ForMember(dest => dest.ProfileStatus, opts => opts.MapFrom(o => o.Doctor.ProfileStatus));
            // CreateMap<DoctorMedicalExaminationType, GetDoctorDashboardDto>().ForMember(dest => dest.getMedicalEximationListDtos, opts => opts.MapFrom(s => s.MedicalExaminationType.Name.ToLower()));
            CreateMap<Doctor, GetDoctorDashboardDto>().ForMember(dest => dest.StatusId, opts => opts.MapFrom(o => o.Status.Id));
            #endregion

            #region City Entity To City Dtos
            CreateMap<City, CityDto>();
            CreateMap<City, GetCityDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            CreateMap<City, GetAllCitiesDto>().ForMember(dest => dest.CountryName, opts => opts.MapFrom(o => o.Country.Name));
            #endregion

            #region Area Entity To Area Dtos
            CreateMap<Area, AreaDto>();
            CreateMap<Area, GetAreaDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;

                    }
                    else
                    {
                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            CreateMap<Area, GetAllAreaDto>().ForMember(dest => dest.CityName, opts => opts.MapFrom(o => o.City.Name));
            CreateMap<SubArea, GetSubAreaDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;

                    }
                    else
                    {
                        return src.NameEn;
                    }
                }
                else
                {
                    return src.NameEn;
                }
            }));
            CreateMap<SubArea, GetAllSubAreaDto>().ForMember(dest => dest.AreaName, opts => opts.MapFrom(o => o.Area.Name))
                .ForMember(dest => dest.CityName, opts => opts.MapFrom(o => o.Area.City.Name));
            #endregion

            #region User Entity To User Dtos
            CreateMap<User, GetUserDto>()
               .ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.Phone))
               .ForMember(dest => dest.Email, opts => opts.MapFrom(o => o.Email));

            CreateMap<User, GetUserInfoDto>();
            CreateMap<User, GetUSerNotVerify>();
            CreateMap<User, GetAllCSUser>();
            CreateMap<UserTypes, GetAllUserTypesDto>()
                .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.NameAr;

                        }
                        else
                        {
                            return src.Name;
                        }
                    }
                    else
                    {
                        return src.Name;
                    }
                }));

            #endregion

            #region Specialist Entity To Specialist Dtos
            CreateMap<Specialist, GetListOfSpecialistDto>();
            CreateMap<Specialist, GetListOfSubSpecialistDto>().ForMember(dest => dest.MainSpeciality, opts => opts.MapFrom(a => a.Parent.Name))
                .ForMember(dest => dest.MainSpecialityAr, opts => opts.MapFrom(a => a.Parent.NameAr));
            CreateMap<Specialist, GetSpecialistDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;

                    }
                    else
                    {
                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            CreateMap<Specialist, GetAllSpecialistsDto>();
            CreateMap<Specialist, GetSpecialist>().ForMember(dest => dest.ParentName, opts => opts.MapFrom(o => o.Parent.Name))
                .ForMember(dest => dest.ParentNameAr, opts => opts.MapFrom(o => o.Parent.NameAr));



            #endregion

            #region HealthEntity Entity HealthEntity  Dtos
            CreateMap<HealthEntity, GetHealthEntityDoctorDto>()
                .ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.Id))
                .ForMember(dest => dest.Name, opts => opts.MapFrom(o => o.Name ?? string.Empty))
                .ForMember(dest => dest.NameAr, opts => opts.MapFrom(o => o.NameAr ?? string.Empty))
                .ForMember(dest => dest.Address, opts => opts.MapFrom(o => o.Address ?? string.Empty))
                .ForMember(dest => dest.Logo, opts => opts.MapFrom(o => o.Logo ?? string.Empty))
                .ForMember(dest => dest.Email, opts => opts.MapFrom(o => o.Email ?? string.Empty))
                .ForMember(dest => dest.Latitude, opts => opts.MapFrom(o => o.Latitude ?? string.Empty))
                .ForMember(dest => dest.Longitude, opts => opts.MapFrom(o => o.Longitude ?? string.Empty))
                .ForMember(dest => dest.BlockNo, opts => opts.MapFrom(o => o.BlockNo ?? string.Empty))
                .ForMember(dest => dest.ApartmentNo, opts => opts.MapFrom(o => o.ApartmentNo ?? string.Empty))
                .ForMember(dest => dest.Street, opts => opts.MapFrom(o => o.Street ?? string.Empty))
                 // .ForMember(dest => dest.HealthEntityPhoneDtos, opts => opts.MapFrom(o => o.HealthEntityPhones.Select(s => s.Phone.Trim().Split("-"))))
                 .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {

                             return src.Area?.NameAr;
                             //return "";
                         }
                         else
                         {
                             return src.Area?.Name;
                             //return "";
                         }
                     }
                     else
                     {
                         //return "";
                         return src.Area?.Name;
                     }
                 }))
                         .ForMember(dest => dest.SubAreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

                         {
                             if (context.Options.Items.Count != 0)
                             {
                                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                 {

                                     return src.SubArea?.NameAr;
                                     //return "";
                                 }
                                 else
                                 {
                                     return src.SubArea?.NameEn;
                                     //return "";
                                 }
                             }
                             else
                             {
                                 //return "";
                                 return src.SubArea?.NameEn;
                             }
                         }))
                  .ForMember(dest => dest.HealthEntityPhoneDtos, opts => opts.MapFrom((src, dest, destMember, context) =>

                  {


                      var phones = new List<string>();
                      foreach (var item in src.HealthEntityPhones)
                      {
                          if (!string.IsNullOrWhiteSpace(item.Phone))
                          {
                              var p = item.Phone.Split('-');
                              foreach (var ph in p)
                              {
                                  var cleaned = ph?.Replace("'", "").Replace(" ", "").Trim();
                                  if (!string.IsNullOrEmpty(cleaned))
                                  {
                                      phones.Add(cleaned);
                                  }
                              }
                          }
                      }

                      return phones;


                  }))
                 .ForMember(dest => dest.CityName, opts => opts.MapFrom((src, dest, destMember, context) =>

                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {

                             return src.City?.NameAr;
                             //return "";
                         }
                         else
                         {
                             return src.City?.Name;
                             //return "";
                         }
                     }
                     else
                     {
                         return src.City?.Name;
                         //return "";
                     }
                 }))
            .ForMember(dest => dest.HealthEntityServiceName, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                var ServiceName = new List<string>();

                if (src.HealthEntityServices != null)
                {
                    foreach (var item in src.HealthEntityServices)
                    {
                        if (item?.ClinicService != null)
                        {
                            var isAr = context.Options.Items.Count != 0
                                       && context.Options.Items.ContainsKey("Lang")
                                       && context.Options.Items["Lang"]?.ToString()?.ToLower() == "ar";
                            if (isAr)
                            {
                                ServiceName.Add(item.ClinicService.NameAr ?? string.Empty);
                            }
                            else
                            {
                                ServiceName.Add(item.ClinicService.Name ?? string.Empty);
                            }
                        }

                    }
                }
                return ServiceName;
            }))
            .ForMember(dest => dest.HealthEntityServices, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                var Serviceid = new List<int>();

                if (src.HealthEntityServices != null)
                {
                    foreach (var item in src.HealthEntityServices)
                    {
                        if (item?.ClinicService != null)
                        {
                            Serviceid.Add(item.ClinicService.Id);
                        }

                    }
                }
                return Serviceid.Distinct().ToList();
            }))

            .ForMember(dest => dest.HealthEntityFeaturesDtos, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                var featureID = new List<int>();

                if (src.HealthEntityFeatures != null)
                {
                    foreach (var item in src.HealthEntityFeatures)
                    {

                        featureID.Add(item.featureID);


                    }
                }
                return featureID.Distinct().ToList();
            }))
            ;
            //.ForMember(dest => dest.HealthEntityServiceName, opt => opt.MapFrom(so => so.HealthEntityServices.Select(t => t.ClinicService.Name).ToList()));
            //.ForMember(dest => dest.HealthEntity_InsuranceCompanies, opt => opt.MapFrom(so => so.HealthEntity_InsuranceCompanies.Select(t => t.InsCompanyID ).ToList()))
            // .ForMember(dest => dest.HealthEntityInsName, opt => opt.MapFrom(so => so.HealthEntity_InsuranceCompanies.Select(t => t.Insurance_Company.Name).ToList()))
            //.ForMember(dest => dest.HealthEntityServiceName, opts => opts.MapFrom((src, dest, destMember, context) =>

            //{
            //    if (context.Options.Items.Count != 0)
            //    {
            //        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
            //        {

            //            return src.HealthEntityServices.ToList().Select(s => s.ClinicService.NameAr.First());
            //        }
            //        else
            //        {
            //            return src.HealthEntityServices.First().ClinicService.Name;
            //        }
            //    }
            //    else
            //    {
            //        return src.HealthEntityServices.First().ClinicService.Name;
            //    }
            //}))
            //.ForMember(dest => dest.HealthEntityServices, opts => opts.MapFrom(o => o.HealthEntityServices.Select(s => s.ClinicServiceId)));
            CreateMap<HealthEntityPhone, HealthEntityPhoneDto>().ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.Phone)); ;
            CreateMap<HealthEntity, GetDoctorClinicIdDto>().ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.Id));
            CreateMap<HealthEntity, GetDoctorClinicDto>()
                .ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.Id))
                .ForMember(dest => dest.Logo, opts => opts.MapFrom((src, dest, destMember, context) => ImagePathHelper.ToBlobImageUrl(src.Logo)))
                .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {

                            return src.NameAr;
                        }
                        else
                        {
                            return src.Name;
                        }
                    }
                    else
                    {
                        return src.Name;
                    }
                }))
                //.ForMember(dest => dest.HealthEntityPhoneDtos, opts => opts.MapFrom(o => o.HealthEntityPhones.Select(s => s.Phone)))
                .ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.HealthEntityPhones.FirstOrDefault().Phone))
                .ForMember(dest => dest.ClinicLatitude, opts => opts.MapFrom(o => o.Latitude))
                .ForMember(dest => dest.ClinicLongitude, opts => opts.MapFrom(o => o.Longitude))
.ForMember(dest => dest.Services, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        var lang = context.Options.Items["Lang"].ToString().ToLower();

        return src.HealthEntityServices.Select(a =>
            lang == "ar" ? a.ClinicService.NameAr : a.ClinicService.Name
        ).ToList();
    }
    else
    {
        return src.HealthEntityServices.Select(a => a.ClinicService.Name).ToList();
    }
}))
                .ForMember(dest => dest.Gallary, opts => opts.MapFrom(o => o.HealthEntityGalleries.Select(a => ImagePathHelper.ToBlobImageUrl(a.ImageUrl))))
                .ForMember(dest => dest.Videos, opts => opts.MapFrom(o => o.HealthEntityVideos.Select(a => a.VideoURL)))


              .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

              {
                  if (context.Options.Items.Count != 0)
                  {
                      if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                      {

                          return src.Area == null ? "" : src.Area.NameAr;
                      }
                      else
                      {
                          return src.Area == null ? "" : src.Area.Name;
                      }
                  }
                  else
                  {
                      return src.Area == null ? "" : src.Area.Name;
                  }
              }))

            .ForMember(dest => dest.SubAreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {

                        return src.SubArea == null ? "" : src.SubArea.NameAr;
                    }
                    else
                    {
                        return src.SubArea == null ? "" : src.SubArea.NameEn;
                    }
                }
                else
                {
                    return src.SubArea == null ? "" : src.SubArea.NameEn;
                }
            }))
                      .ForMember(dest => dest.CityName, opts => opts.MapFrom((src, dest, destMember, context) =>

                      {
                          if (context.Options.Items.Count != 0)
                          {
                              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                              {

                                  return src.City == null ? "" : src.City.NameAr;
                              }
                              else
                              {
                                  return src.City == null ? "" : src.City.Name;
                              }
                          }
                          else
                          {
                              return src.City == null ? "" : src.City.Name;

                          }
                      }))
            ;

            CreateMap<HealthEntity, GetDoctorClinicDtoWithDetails>().ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.Id))
      .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

      {
          if (context.Options.Items.Count != 0)
          {
              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
              {

                  return src.NameAr;
              }
              else
              {
                  return src.Name;
              }
          }
          else
          {
              return src.Name;
          }
      }))
      .ForMember(dest => dest.HealthEntityPhoneDtos, opts => opts.MapFrom(o => o.HealthEntityPhones.Select(s => s.Phone)))
      //.ForMember(dest => dest.Phone, opts => opts.MapFrom(o => o.HealthEntityPhones.FirstOrDefault().Phone))
      .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

      {
          if (context.Options.Items.Count != 0)
          {
              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
              {

                  return src.Area == null ? "" : src.Area.NameAr;
                  //  return "";
              }
              else
              {

                  return src.Area == null ? "" : src.Area.Name;
                  //    return "";
              }
          }
          else
          {
              return src.Area == null ? "" : src.Area.Name;
              //  return "";

          }
      }))
      .ForMember(dest => dest.SubAreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

      {
          if (context.Options.Items.Count != 0)
          {
              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
              {

                  return src.SubArea == null ? "" : src.SubArea.NameAr;
                  //  return "";
              }
              else
              {

                  return src.SubArea == null ? "" : src.SubArea.NameEn;
                  //    return "";
              }
          }
          else
          {
              return src.SubArea == null ? "" : src.SubArea.NameEn;
              //  return "";

          }
      }))
                .ForMember(dest => dest.CityName, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.City == null ? "" : src.City.NameAr;
                            // return "";

                        }
                        else
                        {

                            return src.City == null ? "" : src.City.Name;
                            // return "";
                        }
                    }
                    else
                    {
                        return src.City == null ? "" : src.City.Name;
                        //return "";

                    }
                }))
                .ForMember(dest => dest.Logo, opts => opts.MapFrom(src => src.Logo ?? ""))
                .ForMember(dest => dest.Address, opts => opts.MapFrom(src => src.Address ?? ""))
                .ForMember(dest => dest.BlockNo, opts => opts.MapFrom(src => src.BlockNo ?? ""))
                .ForMember(dest => dest.ApartmentNo, opts => opts.MapFrom(src => src.ApartmentNo ?? ""))
                .ForMember(dest => dest.Email, opts => opts.MapFrom(src => src.Email ?? ""))
  ;
            CreateMap<Poly_owner, OwnerDTO>();
            CreateMap<Poly_info, InfoDto>();

            #endregion

            #region HealthEntityGallary Entity HealthEntityGallary Dtos
            CreateMap<HealthEntityGallery, GetHealthEntityGalleryDto>();
            CreateMap<HealthEntityVideos, GetHealthEntityVideoDto>();
            CreateMap<HealthEntityVideos, HealthEntityVideoDto>();
            CreateMap<HealthEntityOffer_Images, GetHealthEntityOfferGalleryDto>();
            CreateMap<HealthEntityOffer_Images, HealthEntityOfferGalleryDto>();
            CreateMap<HealthEntity_Offers, HealthEntityOffer>().ForMember(dest => dest.offerId, opts => opts.MapFrom(o => o.Id));


            #endregion

            #region DoctorWorkingDay Entity DoctorWorkingDay Dtos
            //CreateMap<DoctorWorkingDayTime, OperationStatues>();
            CreateMap<HealthEntityDoctorWorkingSchedualDto, SchedualOvelLapDto>();
            CreateMap<UpdateDoctorClinicWorkingSchedualDto, SchedualOvelLapDto>();
            CreateMap<DoctorWorkingDayTime, GetHealthEntityDoctorWorkingSchedualDto>()
                .ForMember(dest => dest.SchedualId, opts => opts.MapFrom(o => o.Id))
                .ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Id))
               .ForMember(dest => dest.DayId, opts => opts.MapFrom(o => o.DoctorWorkingDay.Day.Id))
               .ForMember(dest => dest.DayName, opts => opts.MapFrom((src, dest, destMember, context) =>

               {
                   if (context.Options.Items.Count != 0)
                   {
                       if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                       {

                           return src.DoctorWorkingDay.Day.NameAr;
                       }
                       else
                       {
                           return src.DoctorWorkingDay.Day.Name;
                       }
                   }
                   else
                   {
                       return src.DoctorWorkingDay.Day.Name;
                   }
               }));



            CreateMap<DoctorWorkingDayTime, GetDoctorServiceWorkingSchedualDto>()
               .ForMember(dest => dest.SchedualId, opts => opts.MapFrom(o => o.Id))
              .ForMember(dest => dest.DayId, opts => opts.MapFrom(o => o.DoctorWorkingDay.Day.Id))
              .ForMember(dest => dest.WorkingDate, opts => opts.MapFrom(o => o.DoctorWorkingDay.WorkingDate))
              .ForMember(dest => dest.DayName, opts => opts.MapFrom((src, dest, destMember, context) =>

              {
                  if (context.Options.Items.Count != 0)
                  {
                      if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                      {

                          return src.DoctorWorkingDay.Day.NameAr;
                      }
                      else
                      {
                          return src.DoctorWorkingDay.Day.Name;
                      }
                  }
                  else
                  {
                      return src.DoctorWorkingDay.Day.Name;
                  }
              }))
              .ForMember(dest => dest.TimeInterval, opts => opts.MapFrom(o => o.DurationMedicalExamination.Duration))
                  .ForMember(dest => dest.TimeFrom, opts => opts.MapFrom(o => o.TimeFrom.ToString(@"hh\:mm")))
                    .ForMember(dest => dest.TimeTo, opts => opts.MapFrom(o => o.TimeTo.ToString(@"hh\:mm")));

            CreateMap<Day, GetDoctorWorkingSchedualDto>();
            CreateMap<HealthEntityDoctorWorkingSchedualByCSDto, SchedualOvelLapDto>();
            CreateMap<DoctorWorkingDayTime, GetScheduale>()
                .ForMember(dest => dest.DurationMedicalExaminationId, opts => opts.MapFrom(o => o.DurationMedicalExamination.Duration))
                .ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId))
                 .ForMember(dest => dest.MaxNoOfPatients, opts => opts.MapFrom(o => o.MaxNoOfPatients))
                 .ForMember(dest => dest.FollowUp_Fees, opts => opts.MapFrom(o => o.FollowUp_Fees));





            #endregion

            #region SeniorityLevel Entity To SeniorityLevel Dtos
            CreateMap<SeniorityLevel, GetSeniorityLevelDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {

                        return src.NameAr;
                    }
                    else
                    {
                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            CreateMap<SeniorityLevel, GetSeniorityLevel>();

            CreateMap<SeniorityLevel, GetAllseniorityLevel>();

            #endregion

            #region PatientAppointment Entity To PatientAppointment Dtos
            CreateMap<PatientAppointment, DoctorSearchAppointmentOutPutDto>()
                .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id))
                 .ForMember(dest => dest.AppointmentDate, opts => opts.MapFrom(o => o.AppointmentDate.ToString()))
                 .ForMember(dest => dest.AppointmentTime, opts => opts.MapFrom(o => o.AppointmentDate.ToString(@"hh\:mm")))
                 .ForMember(dest => dest.IntervalTime, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DurationMedicalExamination.Duration))
                 .ForMember(dest => dest.MaxNumberOfPatient, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.MaxNoOfPatients))
                 .ForMember(dest => dest.PatientImage, opts => opts.MapFrom(o => o.Patient.Image))
                 .ForMember(dest => dest.MedicalExaminationTypeImage, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image))
                  .ForMember(dest => dest.CanCancel, source => source.MapFrom(source => source.AppointmentDate > DateTime.Now ? true : false))
                  .ForMember(dest => dest.PatientPhone, opts => opts.MapFrom(o => o.Patient.User.Phone))
                .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {

                            return src.Patient.FullNameAr.Replace('*', ' ');
                        }
                        else
                        {
                            return src.Patient.FullName.Replace('*', ' ');
                        }
                    }
                    else
                    {
                        return src.Patient.FullName.Replace('*', ' ');
                    }
                }))
                .ForMember(dest => dest.ClinicName, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {

                            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.NameAr : null;
                        }
                        else
                        {
                            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : null;
                        }
                    }
                    else
                    {
                        return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ?
                        src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : null;
                    }
                }))
                               //.ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>

                               //{
                               //    if (context.Options.Items.Count != 0)
                               //    {
                               //        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                               //        {

                               //            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                               //        }
                               //        else
                               //        {
                               //            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                               //        }
                               //    }
                               //    else
                               //    {
                               //        return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                               //    }
                               //}))
                               .ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>

                               {
                                   if (context.Options.Items.Count != 0)
                                   {
                                       if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                       {

                                           return src.medicalExaminationType?.NameAr;
                                       }
                                       else
                                       {
                                           return src.medicalExaminationType?.Name;
                                       }
                                   }
                                   else
                                   {
                                       return src.medicalExaminationType?.Name;
                                   }
                               }))
                .ForMember(dest => dest.HaveEMR, opts => opts.MapFrom(o => o.PatientEmrs.Count() > 0 ? true : false))
                .ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId))
                .ForMember(dest => dest.ClinicAddress, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Address))
                .ForMember(dest => dest.ClinicPhone, opts => opts.MapFrom(aa => aa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityPhones.Select(s => s.Phone)))
                .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id));

            #endregion

            #region PatientAppointment Entity To PatientAppointment Dtos
            CreateMap<PatientAppointment, DoctorSearchAppointmentOutPutPolyClinicDto>()
                .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id))
                 .ForMember(dest => dest.AppointmentDate, opts => opts.MapFrom(o => o.AppointmentDate.ToString()))
                 .ForMember(dest => dest.AppointmentTime, opts => opts.MapFrom(o => o.AppointmentDate.ToString(@"hh\:mm")))
                 .ForMember(dest => dest.IntervalTime, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DurationMedicalExamination.Duration))
                 .ForMember(dest => dest.MaxNumberOfPatient, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.MaxNoOfPatients))
                 .ForMember(dest => dest.PatientImage, opts => opts.MapFrom(o => o.Patient.Image))
                 .ForMember(dest => dest.MedicalExaminationTypeImage, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image))
                  .ForMember(dest => dest.CanCancel, source => source.MapFrom(source => source.AppointmentDate > DateTime.Now ? true : false))

                .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {

                            return src.Patient.FullNameAr.Replace('*', ' ');
                        }
                        else
                        {
                            return src.Patient.FullName.Replace('*', ' ');
                        }
                    }
                    else
                    {
                        return src.Patient.FullName.Replace('*', ' ');
                    }
                }))
                 .ForMember(dest => dest.SpecName, opts => opts.MapFrom((src, dest, destMember, context) =>

                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {

                             return src.Doctor.Specialist.NameAr;
                         }
                         else
                         {
                             return src.Doctor.Specialist.Name;
                         }
                     }
                     else
                     {
                         return src.Doctor.Specialist.Name;
                     }
                 }))
                  .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>

                  {
                      if (context.Options.Items.Count != 0)
                      {
                          if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                          {

                              return src.Doctor.FullNameAr.Replace('*', ' ');
                          }
                          else
                          {
                              return src.Doctor.FullName.Replace('*', ' ');
                          }
                      }
                      else
                      {
                          return src.Doctor.FullName.Replace('*', ' ');
                      }
                  }))
                .ForMember(dest => dest.ClinicName, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {

                            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.NameAr : null;
                        }
                        else
                        {
                            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : null;
                        }
                    }
                    else
                    {
                        return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ?
                        src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : null;
                    }
                }))
                               //.ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>

                               //{
                               //    if (context.Options.Items.Count != 0)
                               //    {
                               //        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                               //        {

                               //            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                               //        }
                               //        else
                               //        {
                               //            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                               //        }
                               //    }
                               //    else
                               //    {
                               //        return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                               //    }
                               //}))
                               .ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>

                               {
                                   if (context.Options.Items.Count != 0)
                                   {
                                       if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                       {

                                           return src.medicalExaminationType?.NameAr;
                                       }
                                       else
                                       {
                                           return src.medicalExaminationType?.Name;
                                       }
                                   }
                                   else
                                   {
                                       return src.medicalExaminationType?.Name;
                                   }
                               }))
                .ForMember(dest => dest.HaveEMR, opts => opts.MapFrom(o => o.PatientEmrs.Count() > 0 ? true : false))
                .ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId))
                .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id));

            #endregion


            #region Day Entity To Day Dtos
            CreateMap<V_test, V_testDto>();
            CreateMap<Day, GetDaysDto>()
            .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {

                        return src.NameAr;
                    }
                    else
                    {
                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            #endregion

            #region Country Entity To Country Dtos
            CreateMap<Country, GetCountryDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {

                        return src.NameAr;
                    }
                    else
                    {
                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));

            #endregion
            #region LegalDocumentType Entity To LegalDocumentType Dtos
            CreateMap<LegalDocumentType, GetLegalDocumentTypeDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));

            #endregion

            #region DurationMedicalExamination Entity To DurationMedicalExamination Dtos
            CreateMap<DurationMedicalExamination, GetDurationMedicalExaminationDto>();

            #endregion

            #region Occupation Entity to Occupation Dtos
            CreateMap<Occupation, GetOccupationDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {

                        return src.NameAr;
                    }
                    else
                    {
                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));

            #endregion
            #region NationalVacations
            CreateMap<NationalVacations, GetNationalVacationsDto>();
            CreateMap<DoctorVacations, GetDoctorVacationsDto>();
            #endregion

            #region Status Entity to Status Dtos
            CreateMap<AppVersion, List<GetAppVersion>>();
            CreateMap<Status, GetStatusDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            #endregion
            #region MedicalExminationType Entity to MedicalExminationType Dtos
            CreateMap<MedicalExaminationType, GetMedicalExaminationTypeDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            })).ForMember(dest => dest.description, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.descriptionAr;
                    }
                    else
                    {

                        return src.description;
                    }
                }
                else
                {
                    return src.description;
                }
            }));
            #endregion
            #region service entity to serviceDto
            CreateMap<Service, ServiceDto>();
            CreateMap<ServiceSpecialist, GetServicesDto>()
                .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.Service.NameAr;
                        }
                        else
                        {

                            return src.Service.Name;
                        }
                    }
                    else
                    {
                        return src.Service.Name;
                    }

                }))
                 .ForMember(dest => dest.Id, opts => opts.MapFrom(o => o.Service.Id));
            CreateMap<Service, GetServicesDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }

            }));
            CreateMap<Service, GetServices>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }

            })).ForMember(dest => dest.SpecialityID, opts => opts.MapFrom((src, dest, destMember, context) =>
            {


                if (src.ServiceSpecialists != null && src.ServiceSpecialists.Count() > 0)
                    return src.ServiceSpecialists.FirstOrDefault().SpecialistId;
                else
                    return 0;


            })).ForMember(dest => dest.SpecialityName, opts => opts.MapFrom((src, dest, destMember, context) =>
            {


                if (src.ServiceSpecialists != null && src.ServiceSpecialists.Count() > 0)

                    return src.ServiceSpecialists.FirstOrDefault().Specialist.Name;
                else
                    return "";


            })).ForMember(dest => dest.SpecialityNameAr, opts => opts.MapFrom((src, dest, destMember, context) =>
            {


                if (src.ServiceSpecialists != null && src.ServiceSpecialists.Count() > 0)

                    return src.ServiceSpecialists.FirstOrDefault().Specialist.NameAr;
                else
                    return "";


            }));
            CreateMap<features, GetFeaturesDto>()
               .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
               {
                   if (context.Options.Items.Count != 0)
                   {
                       if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                       {
                           return src.NameAr;
                       }
                       else
                       {

                           return src.Name;
                       }
                   }
                   else
                   {
                       return src.Name;
                   }

               }));
            #endregion

            #region ServicesSpecialist Entity  To ServicesSpecialist Dtos
            CreateMap<ServiceSpecialist, CreateServicesSpecialistDto>();
            CreateMap<Service, GetAllServicesDto>();


            #endregion
            #region Patient Entity to Patient Dtos 
            CreateMap<Patient, PatientProfileStatusDto>();
            CreateMap<Patient, GetPatientProfileDto>()
                .ForMember(dest => dest.FullName, opts => opts.MapFrom(o => o.FullName.Replace('*', ' ')))
            .ForMember(dest => dest.FullNameAr, opts => opts.MapFrom(o => o.FullNameAr.Replace('*', ' ')))
              .ForMember(dest => dest.PatientPhone, opts => opts.MapFrom(o => o.User.Phone))
               .ForMember(dest => dest.Address, opts => opts.MapFrom(o => o.Address))
               .ForMember(dest => dest.PatientBirthDate, opts => opts.MapFrom(o => o.Birthdate))

                .ForMember(dest => dest.GenderName, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {

                            return src.Gender.NameAr;
                        }
                        else
                        {
                            return src.Gender.Name;
                        }
                    }
                    else
                    {
                        return src.Gender.Name;
                    }
                }))
                .ForMember(dest => dest.Image, opts => opts.MapFrom(o => o.Image));



            CreateMap<Doctor, GetDoctorId>()
                            .ForMember(dest => dest.DoctorId, opts => opts.MapFrom(o => o.Id));

            CreateMap<Patient, GetProfileDto>()
                //  .ForMember(dest => dest.OccupationName, opts => opts.MapFrom(o => o.OccupationId))
                .ForMember(dest => dest.UserId, opts => opts.MapFrom(o => o.User.Id))

        //.ForMember(dest => dest.OccupationName, opts => opts.MapFrom((src, dest, destMember, context) =>
        //{
        //    if (context.Options.Items.Count != 0)
        //    {
        //        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        //        {
        //            return src.Occupation != null ? src.Occupation.NameAr : string.Empty;
        //        }
        //        else
        //        {
        //            return src.Occupation != null ? src.Occupation.Name : string.Empty;
        //        }
        //    }
        //    else
        //    {
        //        return src.Occupation != null ? src.Occupation.Name : string.Empty;

        //    }
        //}))
        .ForMember(dest => dest.NationalityName, opts => opts.MapFrom((src, dest, destMember, context) =>
        {
            if (context.Options.Items.Count != 0)
            {
                if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                {
                    return src.Nationality != null ? src.Nationality.NameAr : string.Empty;
                }
                else
                {
                    return src.Nationality != null ? src.Nationality.Name : string.Empty;
                }
            }
            else
            {
                return src.Nationality != null ? src.Nationality.Name : string.Empty;

            }
        }))
         .ForMember(dest => dest.CountryName, opts => opts.MapFrom((src, dest, destMember, context) =>
         {
             if (context.Options.Items.Count != 0)
             {
                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                 {
                     return src.Country != null ? src.Country.NameAr : string.Empty;
                 }
                 else
                 {
                     return src.Country != null ? src.Country.Name : string.Empty;
                 }
             }
             else
             {
                 return src.Country != null ? src.Country.Name : string.Empty;
             }
         }))
         .ForMember(dest => dest.CityName, opts => opts.MapFrom((src, dest, destMember, context) =>
         {
             if (context.Options.Items.Count != 0)
             {
                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                 {
                     return src.City != null ? src.City.NameAr : string.Empty;
                 }
                 else
                 {
                     return src.City != null ? src.City.Name : string.Empty;
                 }
             }
             else
             {
                 return src.City != null ? src.City.Name : string.Empty;
             }
         }))
          .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>
          {
              if (context.Options.Items.Count != 0)
              {
                  if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                  {
                      return src.Area != null ? src.Area.NameAr : string.Empty;
                  }
                  else
                  {
                      return src.Area != null ? src.Area.Name : string.Empty;
                  }
              }
              else
              {
                  return src.Area != null ? src.Area.Name : string.Empty;
              }
          }));


            CreateMap<PatientMedicalInfo, GetPatientMedicalInfoDto>()
                .ForMember(dest => dest.BloodName, opts => opts.MapFrom(o => o.BloodType.Name))
                .ForMember(dest => dest.PatientFoodAllergiesDto, opts => opts.MapFrom(o => o.Patient.PatientFoodAllergies.Select(sa => sa.FoodAllergiesId).ToList()))
.ForMember(dest => dest.PatientMedicineAllergiesDto, opts => opts.MapFrom(o => o.Patient.PatientMedicineAllergies.Select(sa => sa.MedicineAllergiesId).ToList()))
 .AfterMap((src, dest, context) => dest.PatientFoodAllergiesName.AddRange(src.Patient.PatientFoodAllergies.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.FoodAllergies != null ? s.FoodAllergies.NameAr : string.Empty : s.FoodAllergies != null ? s.FoodAllergies.Name : string.Empty).ToList()))
 .AfterMap((src, dest, context) => dest.PatientMedicineAllergiesName.AddRange(src.Patient.PatientMedicineAllergies.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.MedicineAllergies != null ? s.MedicineAllergies.NameAr : string.Empty : s.MedicineAllergies != null ? s.MedicineAllergies.Name : string.Empty).ToList()));


            CreateMap<Patient, GetPatientMedicalInfoDto>()

.ForMember(dest => dest.PatientFoodAllergiesDto, opts => opts.MapFrom(o => o.PatientFoodAllergies.Select(sa => sa.FoodAllergiesId).ToList()))
.ForMember(dest => dest.PatientMedicineAllergiesDto, opts => opts.MapFrom(o => o.PatientMedicineAllergies.Select(sa => sa.MedicineAllergiesId).ToList()))
 .AfterMap((src, dest, context) => dest.PatientFoodAllergiesName.AddRange(src.PatientFoodAllergies.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.FoodAllergies != null ? s.FoodAllergies.NameAr : string.Empty : s.FoodAllergies != null ? s.FoodAllergies.Name : string.Empty).ToList()))
 .AfterMap((src, dest, context) => dest.PatientMedicineAllergiesName.AddRange(src.PatientMedicineAllergies.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.MedicineAllergies != null ? s.MedicineAllergies.NameAr : string.Empty : s.MedicineAllergies != null ? s.MedicineAllergies.Name : string.Empty).ToList()));




            CreateMap<PatientFavoirtDoctor, GetPatientFavoirtDto>()
                 //.ForMember(dest => dest.DoctorName, opts => opts.MapFrom(o => o.Doctor.FullName.Replace('*', ' ')))
                 //.ForMember(dest => dest.DoctorName, opts => opts.MapFrom(o => o.Doctor.FullNameAr.Replace('*', ' ')))

                 .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {
                             return src.Doctor.FullNameAr.Replace('*', ' ');
                         }
                         else
                         {
                             return src.Doctor.FullName.Replace('*', ' ');
                         }
                     }
                     else
                     {
                         return src.Doctor.FullName.Replace('*', ' ');
                     }
                 }))
                 .ForMember(dest => dest.DoctorId, opts => opts.MapFrom(o => o.Doctor.Id))
                //.ForMember(dest => dest.SpecialistName, opts => opts.MapFrom(o => o.Doctor.Specialist.Name))

                .ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.Doctor.Specialist.NameAr;
                        }
                        else
                        {
                            return src.Doctor.Specialist.Name;
                        }
                    }
                    else
                    {
                        return src.Doctor.Specialist.Name;
                    }
                }))
                 ;
            CreateMap<PatientFavoirtDoctor, OperationStatues>();
            CreateMap<PatientEmr, OperationStatues>();
            CreateMap<PatientEmr, GetPatientEmrHistoryDetail>()
                             .ForMember(dest => dest.ClinicName, opts => opts.MapFrom(o => o.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name))
                             .ForMember(dest => dest.ClinicAddress, opts => opts.MapFrom(o => o.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Address))
                             .ForMember(dest => dest.ClinicPhone, opts => opts.MapFrom(aa => aa.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityPhones.Select(s => s.Phone)))
                             .ForMember(dest => dest.DoctorSpeciality, opts => opts.MapFrom((src, dest, destMember, context) =>
                             {
                                 if (context.Options.Items.Count != 0)
                                 {
                                     if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                     {
                                         return src.Appointment.Doctor.Specialist.NameAr;
                                     }
                                     else
                                     {
                                         return src.Appointment.Doctor.Specialist.Name;
                                     }
                                 }
                                 else
                                 {
                                     return src.Appointment.Doctor.Specialist.Name;
                                 }
                             }))
                             .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
                             {
                                 if (context.Options.Items.Count != 0)
                                 {
                                     if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                     {
                                         return src.Appointment.Doctor.FullNameAr;
                                     }
                                     else
                                     {
                                         return src.Appointment.Doctor.FullName;
                                     }
                                 }
                                 else
                                 {
                                     return src.Appointment.Doctor.FullName;
                                 }
                             }))
                               .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>
                               {
                                   if (context.Options.Items.Count != 0)
                                   {
                                       if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                       {
                                           return src.Appointment.Patient.FullNameAr;
                                       }
                                       else
                                       {
                                           return src.Appointment.Patient.FullName;
                                       }
                                   }
                                   else
                                   {
                                       return src.Appointment.Patient.FullName;
                                   }
                               }))
                             .ForMember(dest => dest.PatientPhone, opts => opts.MapFrom(aa => aa.Appointment.Patient.User.Phone))

                            .ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>
                            {
                                if (context.Options.Items.Count != 0)
                                {
                                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                    {
                                        return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                                    }
                                    else
                                    {
                                        return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                                    }
                                }
                                else
                                {
                                    return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                                }
                            }))
            .ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id))
            .ForMember(dest => dest.EmrId, opts => opts.MapFrom(o => o.Id))
             .ForMember(dest => dest.AppountmentDate, opts => opts.MapFrom(o => o.Appointment.AppointmentDate))

           .ForMember(dest => dest.PatientEmrdetails, opts => opts.MapFrom(o => o.PatientEmrdetails))
           .ForMember(dest => dest.PatientEmrdocuments, opts => opts.MapFrom(o => o.PatientEmrdocuments));



            #endregion 
            #region PatientAppointment Entity to PatientDetails Dtos
            CreateMap<PatientAppointment, GetPatientDetails>()
                .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id))
                .ForMember(dest => dest.PatientPhone, opts => opts.MapFrom(o => o.Patient.User.Phone))
                .ForMember(dest => dest.PatientComplain, opts => opts.MapFrom(o => o.Comment))
                .ForMember(dest => dest.PatientAddress, opts => opts.MapFrom(o => o.Patient.Address))
                .ForMember(dest => dest.PatientBirthDate, opts => opts.MapFrom(o => o.Patient.Birthdate))
                .ForMember(dest => dest.Image, opts => opts.MapFrom(o => o.Patient.Image))
                .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.Patient.FullNameAr.Replace('*', ' ');
                        }
                        else
                        {
                            return src.Patient.FullName.Replace('*', ' ');
                        }
                    }
                    else
                    {
                        return src.Patient.FullName.Replace('*', ' ');
                    }
                }));
            CreateMap<PatientEmrdetail, GetPatientEmrDetailDto>();
            CreateMap<PatientEmrdocument, GetPatientEmrDocumentDto>();
            CreateMap<PatientEmr, GetPatientEmrDetailsDto>();
            CreateMap<PatientEmr, GetPatientEmrDto>();
            CreateMap<PatientAppointment, GetBookingInformationDetails>()
                .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(s => s.Id))
                .ForMember(dest => dest.Clinic, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity))
                .ForMember(dest => dest.doctorDto, opts => opts.MapFrom(o => o.Doctor))
                     .ForMember(dest => dest.PatientNumber, opts => opts.MapFrom(o => o.Patient.User.Phone))
                     .ForMember(dest => dest.PatientArea, opts => opts.MapFrom(o => o.Patient.Area.Name))
                     .ForMember(dest => dest.TimeInterval, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DurationMedicalExamination.Duration))
                     .ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id))
                     .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>
                     {
                         if (context.Options.Items.Count != 0)
                         {
                             if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                             {
                                 return src.Patient.FullNameAr.Replace('*', ' ');
                             }
                             else
                             {
                                 return src.Patient.FullName.Replace('*', ' ');
                             }
                         }
                         else
                         {
                             return src.Patient.FullName.Replace('*', ' ');
                         }
                     }))

                     .ForMember(dest => dest.Fees, opts => opts.MapFrom(o => o.Fees))
                     .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
                     {
                         if (context.Options.Items.Count != 0)
                         {
                             if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                             {
                                 return src.Doctor.FullNameAr.Replace('*', ' ');
                             }
                             else
                             {
                                 return src.Doctor.FullName.Replace('*', ' ');
                             }
                         }
                         else
                         {
                             return src.Doctor.FullName.Replace('*', ' ');
                         }
                     }))
                     .ForMember(dest => dest.AppointmentDate, opts => opts.MapFrom(o => o.AppointmentDate))
                     .ForMember(dest => dest.DurationMedicalExaminationId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DurationMedicalExaminationId))
                     .ForMember(dest => dest.HealthentityAddress, opts => opts.MapFrom(aa => aa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Address))
                     .ForMember(dest => dest.HealthEntityPhoneDtos, opts => opts.MapFrom(aa => aa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityPhones.Select(s => s.Phone)))
                     .ForMember(dest => dest.HealthentityName, opts => opts.MapFrom((src, dest, destMember, context) =>
                     {
                         if (context.Options.Items.Count != 0)
                         {
                             if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                             {
                                 return src.DoctorWorkingDayTime != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name.Replace('*', ' ') : null;
                             }
                             else
                             {
                                 return src.DoctorWorkingDayTime != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name.Replace('*', ' ') : null;
                             }
                         }
                         else
                         {
                             return src.DoctorWorkingDayTime != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name.Replace('*', ' ') : null;
                         }
                     }));
            CreateMap<PatientAppointment, GetPatientAppointmentDto>()
                .ForMember(dest => dest.AppointmentDate, opts => opts.MapFrom(o => o.AppointmentDate.ToString(@"yyyy-MM-dd'T'HH:mm:ss")))
            .ForMember(dest => dest.DoctorId, opts => opts.MapFrom(o => o.Doctor.Id))
             .ForMember(dest => dest.PatientId, opts => opts.MapFrom(o => o.Patient.Id))
            .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id))
            .ForMember(dest => dest.Fees, opts => opts.MapFrom(o => o.Fees))
            .ForMember(dest => dest.ClinicAddress, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Address))
            .ForMember(dest => dest.ClinicPhone, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone))
            .ForMember(dest => dest.ApartmentNo, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.ApartmentNo))
            .ForMember(dest => dest.FloorNo, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.FloorNo))
            .ForMember(dest => dest.BlockNo, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.BlockNo))
            .ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Id))
             .ForMember(dest => dest.CanRate, opts => opts.MapFrom(o => o.AppointmentDate < DateTime.Now ? true : false))
           .ForMember(dest => dest.DoctorImage, opts => opts.MapFrom(o => o.Doctor.Image))
           .ForMember(dest => dest.AvgRate, opts => opts.MapFrom(o => o.Doctor.DoctorRates == null || o.Doctor.DoctorRates.Count == 0 ? 0 : o.Doctor.DoctorRates.Average(a => a.Rate)))
           .ForMember(dest => dest.rateCount, opts => opts.MapFrom(o => o.Doctor.DoctorRates.Count()))
           .ForMember(dest => dest.PriceBefore, opts => opts.MapFrom(o => o.healthEntity_Offers.PriceBefore))
           .ForMember(dest => dest.DiscountPerc, opts => opts.MapFrom(o => o.healthEntity_Offers.DiscountPerc))
           .ForMember(dest => dest.PriceAfter, opts => opts.MapFrom(o => o.healthEntity_Offers.PriceAfter))
           .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
           {
               if (context.Options.Items.Count != 0)
               {
                   if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                   {
                       return src.Doctor.FullNameAr.Replace('*', ' ');
                   }
                   else
                   {
                       return src.Doctor.FullName.Replace('*', ' ');
                   }
               }
               else
               {
                   return src.Doctor.FullName.Replace('*', ' ');
               }
           }))

.ForMember(dest => dest.SeniorityLevelName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.Doctor.SeniorityLevel?.NameAr;
        }
        else
        {
            return src.Doctor.SeniorityLevel?.Name;
        }
    }
    else
    {
        return src.Doctor.SeniorityLevel?.Name;
    }
}))
.ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.Doctor.Specialist?.NameAr;
        }
        else
        {
            return src.Doctor.Specialist?.Name;
        }
    }
    else
    {
        return src.Doctor.Specialist?.Name;
    }
}))

.ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
        }
        else
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
        }
    }
    else
    {
        return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
    }
}))
.ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId))
.ForMember(dest => dest.ClinicName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.NameAr : string.Empty;
        }
        else
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : string.Empty;
        }
    }
    else
    {
        return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : string.Empty;
    }
}))
.ForMember(dest => dest.ClinicLatitude, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Latitude : string.Empty))
.ForMember(dest => dest.ClinicLongitude, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Longitude : string.Empty))
            //.ForMember(dest => dest.SubSpecialistName, opt => opt.MapFrom(so => so.Doctor.DoctorSubSpecialists.Select(t => t.SubSpecialist.Name).ToList()))
                              .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

                              {
                                  if (context.Options.Items.Count != 0)
                                  {
                                      if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                      {

                                          return src.Doctor.HealthEntityDoctors.Select(s => s.HealthEntity.Area?.NameAr).FirstOrDefault();
                                      }
                                      else
                                      {
                                          return src.Doctor.HealthEntityDoctors.Select(s => s.HealthEntity.Area?.Name).FirstOrDefault();
                                      }
                                  }
                                  else
                                  {
                                      return src.Doctor.HealthEntityDoctors.Select(s => s.HealthEntity.Area?.Name).FirstOrDefault();
                                  }
                              }))
                  .AfterMap((src, dest, context) => dest.SubSpecialistName.AddRange(src.Doctor.DoctorSubSpecialists.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.SubSpecialist?.NameAr : s.SubSpecialist?.Name).ToList()));


            CreateMap<PatientAppointment, GetPatientAppointmentCSDto>()
              .ForMember(dest => dest.AppointmentDate, opts => opts.MapFrom(o => o.AppointmentDate.ToString(@"yyyy-MM-dd'T'HH:mm:ss")))
          .ForMember(dest => dest.DoctorId, opts => opts.MapFrom(o => o.Doctor.Id))
           .ForMember(dest => dest.PatientId, opts => opts.MapFrom(o => o.Patient.Id))
          .ForMember(dest => dest.AppointmentId, opts => opts.MapFrom(o => o.Id))
          .ForMember(dest => dest.Fees, opts => opts.MapFrom(o => o.Fees))
          .ForMember(dest => dest.ClinicAddress, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Address))
          .ForMember(dest => dest.ClinicPhone, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone))
          .ForMember(dest => dest.ApartmentNo, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.ApartmentNo))
          .ForMember(dest => dest.FloorNo, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.FloorNo))
          .ForMember(dest => dest.BlockNo, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.BlockNo))
          .ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Id))
           .ForMember(dest => dest.CanRate, opts => opts.MapFrom(o => o.AppointmentDate < DateTime.Now ? true : false))
         .ForMember(dest => dest.DoctorImage, opts => opts.MapFrom(o => o.Doctor.Image))
         .ForMember(dest => dest.AvgRate, opts => opts.MapFrom(o => o.Doctor.DoctorRates == null || o.Doctor.DoctorRates.Count == 0 ? 0 : o.Doctor.DoctorRates.Average(a => a.Rate)))
         .ForMember(dest => dest.rateCount, opts => opts.MapFrom(o => o.Doctor.DoctorRates.Count()))
         .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
         {
             if (context.Options.Items.Count != 0)
             {
                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                 {
                     return src.Doctor.FullNameAr.Replace('*', ' ');
                 }
                 else
                 {
                     return src.Doctor.FullName.Replace('*', ' ');
                 }
             }
             else
             {
                 return src.Doctor.FullName.Replace('*', ' ');
             }
         }))

.ForMember(dest => dest.SeniorityLevelName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.Doctor.SeniorityLevel?.NameAr;
        }
        else
        {
            return src.Doctor.SeniorityLevel?.Name;
        }
    }
    else
    {
        return src.Doctor.SeniorityLevel?.Name;
    }
}))
.ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.Doctor.Specialist?.NameAr;
        }
        else
        {
            return src.Doctor.Specialist?.Name;
        }
    }
    else
    {
        return src.Doctor.Specialist?.Name;
    }
}))

.ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
        }
        else
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
        }
    }
    else
    {
        return src.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
    }
}))
.ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationTypeId))
.ForMember(dest => dest.ClinicName, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (context.Options.Items.Count != 0)
    {
        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.NameAr : string.Empty;
        }
        else
        {
            return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : string.Empty;
        }
    }
    else
    {
        return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name : string.Empty;
    }
}))
.ForMember(dest => dest.ClinicLatitude, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Latitude : string.Empty))
.ForMember(dest => dest.ClinicLongitude, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor != null ? o.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Longitude : string.Empty))
                            //.ForMember(dest => dest.SubSpecialistName, opt => opt.MapFrom(so => so.Doctor.DoctorSubSpecialists.Select(t => t.SubSpecialist.Name).ToList()))
                            .ForMember(dest => dest.AreaName, opts => opts.MapFrom((src, dest, destMember, context) =>

                            {
                                if (context.Options.Items.Count != 0)
                                {
                                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                    {

                                        return src.Doctor.HealthEntityDoctors.Select(s => s.HealthEntity.Area?.NameAr).FirstOrDefault();
                                    }
                                    else
                                    {
                                        return src.Doctor.HealthEntityDoctors.Select(s => s.HealthEntity.Area?.Name).FirstOrDefault();
                                    }
                                }
                                else
                                {
                                    return src.Doctor.HealthEntityDoctors.Select(s => s.HealthEntity.Area?.Name).FirstOrDefault();
                                }
                            }))
                .AfterMap((src, dest, context) => dest.SubSpecialistName.AddRange(src.Doctor.DoctorSubSpecialists.Select(s => context.Options.Items["Lang"].ToString().ToLower() == "ar" ? s.SubSpecialist?.NameAr : s.SubSpecialist?.Name).ToList()));






            //CreateMap<PatientAppointment, GetBookingInformationDetails>()
            //       .ForMember(dest => dest.PatientNumber, opts => opts.MapFrom(o => o.Patient.User.Phone))
            //         .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>
            //         {
            //             if (context.Options.Items.Count != 0)
            //             {
            //                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
            //                 {
            //                     return src.Patient.FullNameAr.Replace('*', ' ');
            //                 }
            //                 else
            //                 {
            //                     return src.Patient.FullName.Replace('*', ' ');
            //                 }
            //             }
            //             else
            //             {
            //                 return src.Patient.FullName.Replace('*', ' ');
            //             }
            //         }))
            //         .ForMember(dest => dest.Fees, opts => opts.MapFrom(o => o.Fees))
            //         .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
            //         {
            //             if (context.Options.Items.Count != 0)
            //             {
            //                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
            //                 {
            //                     return src.Doctor.FullNameAr.Replace('*', ' ');
            //                 }
            //                 else
            //                 {
            //                     return src.Doctor.FullName.Replace('*', ' ');
            //                 }
            //             }
            //             else
            //             {
            //                 return src.Doctor.FullName.Replace('*', ' ');
            //             }
            //         }))
            //         .ForMember(dest => dest.AppointmentDate, opts => opts.MapFrom(o => o.AppointmentDate))
            //         .ForMember(dest => dest.DurationMedicalExaminationId, opts => opts.MapFrom(o => o.DoctorWorkingDayTime.DurationMedicalExaminationId))
            //         .ForMember(dest => dest.HealthentityAddress, opts => opts.MapFrom(aa => aa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Address))
            //         .ForMember(dest => dest.HealthEntityPhoneDtos, opts => opts.MapFrom(aa => aa.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.HealthEntityPhones.Select(s => s.Phone)))
            //         .ForMember(dest => dest.HealthentityName, opts => opts.MapFrom((src, dest, destMember, context) =>
            //         {
            //             if (context.Options.Items.Count != 0)
            //             {
            //                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
            //                 {
            //                     return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name.Replace('*', ' ');
            //                 }
            //                 else
            //                 {
            //                     return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name.Replace('*', ' ');
            //                 }
            //             }
            //             else
            //             {
            //                 return src.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name.Replace('*', ' ');
            //             }
            //         }));

            #endregion

            #region DoctorRate Entity to DoctorRate Dtos
            CreateMap<DoctorRate, GetDoctorRateDto>()
                     .ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>
                     {
                         if (context.Options.Items.Count != 0)
                         {
                             if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                             {
                                 return src.Patient.FullNameAr;
                             }
                             else
                             {
                                 return src.Patient.FullName;
                             }
                         }
                         else
                         {
                             return src.Patient.FullName;
                         }
                     }))
                       .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
                       {
                           if (context.Options.Items.Count != 0)
                           {
                               if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                               {
                                   return src.Doctor.FullNameAr.Replace('*', ' ');
                               }
                               else
                               {
                                   return src.Doctor.FullName.Replace('*', ' ');
                               }
                           }
                           else
                           {
                               return src.Doctor.FullName.Replace('*', ' ');
                           }
                       }))
                           .ForMember(dest => dest.PatientImage, opts => opts.MapFrom(o => o.Patient.Image))
                     .ForMember(dest => dest.Comment, opts => opts.MapFrom(o => o.Comment))
                     .ForMember(dest => dest.Clinic_Comment, opts => opts.MapFrom(o => o.Clinic_Comment))
                     .ForMember(dest => dest.Rate, opts => opts.MapFrom(o => o.Rate))
                     .ForMember(dest => dest.RateId, opts => opts.MapFrom(o => o.Id))
                        ;

            CreateMap<DoctorRate, GetDoctorReviews>().ForMember(dest => dest.PatientName, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.Patient.FullNameAr;
                    }
                    else
                    {
                        return src.Patient.FullName;
                    }
                }
                else
                {
                    return src.Patient.FullName;
                }
            }))

                     .ForMember(dest => dest.Comment, opts => opts.MapFrom(o => o.Comment))
                     .ForMember(dest => dest.Clinic_Comment, opts => opts.MapFrom(o => o.Clinic_Comment))
                     .ForMember(dest => dest.Rate, opts => opts.MapFrom(o => o.Rate))
                     .ForMember(dest => dest.PatientImage, opts => opts.MapFrom(o => o.Patient.Image));

            CreateMap<Doctor, GetDoctorPopularDto>().ForMember(dest => dest.DoctorId, opts => opts.MapFrom(o => o.Id))
                .ForMember(dest => dest.DoctorImage, opts => opts.MapFrom(o => o.Image))
                                .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
                                {
                                    if (context.Options.Items.Count != 0)
                                    {
                                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                        {
                                            return src.FullNameAr;
                                        }
                                        else
                                        {
                                            return src.FullName;
                                        }
                                    }
                                    else
                                    {
                                        return src.FullName;
                                    }
                                }))
                .ForMember(dest => dest.DoctorSpeciality, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.Specialist.NameAr;
                        }
                        else
                        {
                            return src.Specialist.Name;
                        }
                    }
                    else
                    {
                        return src.Specialist.Name;
                    }
                }));



            #endregion

            #region Lookup
            CreateMap<Highlights, GetHighlightDto>();
            CreateMap<ContactUs, ContactUsDto>();
            CreateMap<RoyalMediaFormcs, GetRoyalMediaFormcsDto>()
                .ForMember(dest => dest.RequestTypeName, opts => opts.MapFrom(o => o.RequestTypeRoyalMedia != null ? o.RequestTypeRoyalMedia.Name : null))
                .ForMember(dest => dest.RequestTypeNameAr, opts => opts.MapFrom(o => o.RequestTypeRoyalMedia != null ? o.RequestTypeRoyalMedia.NameAr : null));
            CreateMap<Blog, GetBlogDto>();
            // Explicitly configure the QandA to GetQandADto mapping
            CreateMap<QandA, GetQandADto>()
                .ForMember(dest => dest.SpecialityName, opts => opts.MapFrom(o => o.Specialist != null ? o.Specialist.NameAr : null))
                .ForMember(dest => dest.SpecialityImage, opts => opts.MapFrom(o => o.Specialist != null ? o.Specialist.Image : null))
                .ForMember(dest => dest.DoctorImage, opts =>
                {
                    opts.MapFrom((src, dest, member, context) =>
                        src.Specialist?.DoctorSubSpecialists?.FirstOrDefault()?.Doctor?.Image);
                    opts.DoNotUseDestinationValue();
                })
                .ForMember(dest => dest.PatientFirstname, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (src.Patient == null)
                    {
                        return string.Empty;
                    }

                    string fullName;

                    if (context.Options.Items.Count != 0 && context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        fullName = src.Patient.FullNameAr ?? string.Empty;
                    }
                    else
                    {
                        fullName = src.Patient.FullName ?? string.Empty;
                    }

                    string[] nameParts = fullName.Contains("*") ? fullName.Split('*')[0].Split(" ") : fullName.Split(" ");

                    return nameParts.Length > 0 ? nameParts[0] : string.Empty;
                }))
            .ForMember(dest => dest.PatientFulltname, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (src.Patient == null)
                {
                    return string.Empty;
                }

                string fullName;

                if (context.Options.Items.Count != 0 && context.Options.Items["Lang"].ToString().ToLower() == "ar")
                {
                    fullName = src.Patient.FullNameAr ?? string.Empty;
                }
                else
                {
                    fullName = src.Patient.FullName ?? string.Empty;
                }

                return fullName.Replace("*", " ");
            }))
            .ForMember(dest => dest.Chronic_disease, opts => opts.MapFrom((src, dest, destMember, context) =>
            {


                return string.IsNullOrEmpty(src.Chronic_disease) ? string.Empty : src.Chronic_disease;


            }))
            .ForMember(dest => dest.PrevSurgery, opts => opts.MapFrom((src, dest, destMember, context) =>
            {


                return string.IsNullOrEmpty(src.PrevSurgery) ? string.Empty : src.PrevSurgery;


            }))
.ForMember(dest => dest.PatientFulltname, opts => opts.MapFrom((src, dest, destMember, context) =>
{
    if (src.Patient == null)
    {
        return string.Empty;
    }

    string fullName;

    if (context.Options.Items.Count != 0 && context.Options.Items["Lang"].ToString().ToLower() == "ar")
    {
        fullName = src.Patient.FullNameAr ?? string.Empty;
    }
    else
    {
        fullName = src.Patient.FullName ?? string.Empty;
    }

    return fullName.Replace("*", " ");
}))

;


            CreateMap<QandA_Answers, GetQandADto>().ForMember(dest => dest.SpecialityName, opts => opts.MapFrom(o => o.Doctor.Specialist.NameAr)

        ).ForMember(dest => dest.PatientFirstname, opts => opts.MapFrom((src, dest, destMember, context) =>
        {
            if (context.Options.Items.Count != 0)
            {
                if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                {
                    return src.Qand.Patient.FullNameAr.Split("*")[0].Split(" ")[0];
                }
                else
                {
                    return src.Qand.Patient.FullName.Split("*")[0].Split(" ")[0];
                }
            }
            else
            {
                return src.Qand.Patient.FullName.Split("*")[0].Split(" ")[0];
            }
        })).ForMember(dest => dest.PatientFulltname, opts => opts.MapFrom((src, dest, destMember, context) =>
        {
            if (context.Options.Items.Count != 0)
            {
                if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                {
                    return src.Qand.Patient.FullNameAr.Replace("*", " ");
                }
                else
                {

                    return src.Qand.Patient.FullName.Replace("*", " ");
                }
            }
            else
            {

                return src.Qand.Patient.FullName.Replace("*", " ");
            }
        })).ForMember(dest => dest.Chronic_disease, opts => opts.MapFrom((src, dest, destMember, context) =>
        {


            return string.IsNullOrEmpty(src.Qand.Chronic_disease) ? string.Empty : src.Qand.Chronic_disease;


        }))
            .ForMember(dest => dest.PrevSurgery, opts => opts.MapFrom((src, dest, destMember, context) =>
            {


                return string.IsNullOrEmpty(src.Qand.PrevSurgery) ? string.Empty : src.Qand.PrevSurgery;


            }));


            CreateMap<QandA_Answers, getAnswerQandADto>().
                ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.Doctor.FullNameAr.Split("*")[0].Split(" ")[0];
                        }
                        else
                        {
                            return src.Doctor.FullName.Split("*")[0].Split(" ")[0];
                        }
                    }
                    else
                    {
                        return src.Doctor.FullName.Split("*")[0].Split(" ")[0];
                    }
                }))
                 .ForMember(dest => dest.ClinicID, opts => opts.MapFrom((src, dest, destMember, context) =>
                 {


                     return src.Doctor.HealthEntityDoctors.FirstOrDefault()?.HealthEntityId;


                 }))

                ;
            CreateMap<SalamtakGate, GetSalamtakGateDto>();
            CreateMap<Doctor, DoctorShortDTO>();
            CreateMap<HomeService, GetHomeServiceDto>()
                .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.NameAr;
                        }
                        else
                        {
                            return src.Name;
                        }
                    }
                    else
                    {
                        return src.Name;
                    }
                }));


            #endregion

            #region PatientEmr Entity to PatientEmr Dtos
            CreateMap<PatientEmr, GetPatientEmrHistoryByDoctor>()
                     .ForMember(dest => dest.MedicalExaminationTypeName, opts => opts.MapFrom((src, dest, destMember, context) =>
                     {
                         if (context.Options.Items.Count != 0)
                         {
                             if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                             {
                                 return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.NameAr;
                             }
                             else
                             {
                                 return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                             }
                         }
                         else
                         {
                             return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Name;
                         }
                     }))
                      .ForMember(dest => dest.ClinicName, opts => opts.MapFrom((src, dest, destMember, context) =>
                      {
                          if (context.Options.Items.Count != 0)
                          {
                              if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                              {
                                  return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.NameAr;
                              }
                              else
                              {
                                  return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name;
                              }
                          }
                          else
                          {
                              return src.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Name;
                          }
                      }))
 .ForMember(dest => dest.MedicalExaminationTypeId, opts => opts.MapFrom(o => o.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Id))
  .ForMember(dest => dest.MedicalExaminationTypeImage, opts => opts.MapFrom(o => o.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.DoctorMedicalExaminationType.MedicalExaminationType.Image))
    .ForMember(dest => dest.ClinicImage, opts => opts.MapFrom(o => o.Appointment.DoctorWorkingDayTime.DoctorWorkingDay.HealthEntityDoctor.HealthEntity.Logo))
 .ForMember(dest => dest.EmrId, opts => opts.MapFrom(o => o.Id))
  .ForMember(dest => dest.AppountmentDate, opts => opts.MapFrom(o => o.Appointment.AppointmentDate));






            #endregion
            #region ChangeLog
            CreateMap<ChangeLog, GetChangeTypeDto>();
            CreateMap<ChangeLog_Details, GetChangeLog_DetailsDto>();

            #endregion

            #region DoctorMedicalEximation To DoctorSearchOutputDto
            CreateMap<DoctorMedicalExaminationType, DoctorSearchOutputDto>()
            .ForMember(dest => dest.DoctorName, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.Doctor.FullNameAr.Replace('*', ' ');
                    }
                    else
                    {
                        return src.Doctor.FullName.Replace('*', ' ');
                    }
                }
                else
                {
                    return src.Doctor.FullName.Replace('*', ' ');
                }
            }))
                        .ForMember(dest => dest.NickName, opts => opts.MapFrom((src, dest, destMember, context) =>
                        {
                            if (context.Options.Items.Count != 0)
                            {
                                if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                {
                                    return src.Doctor.NickNameAr;
                                }
                                else
                                {
                                    return src.Doctor.NickName;
                                }
                            }
                            else
                            {
                                return src.Doctor.NickName;
                            }
                        }))
                        .ForMember(dest => dest.SpecialityId, opts => opts.MapFrom(o => o.Doctor.Specialist.Id))
             .ForMember(dest => dest.SpecialistName, opts => opts.MapFrom((src, dest, destMember, context) =>
             {
                 if (context.Options.Items.Count != 0)
                 {
                     if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                     {
                         return src.Doctor.Specialist.NameAr;
                     }
                     else
                     {
                         return src.Doctor.Specialist.Name;
                     }
                 }
                 else
                 {
                     return src.Doctor.Specialist.Name;
                 }
             }))
             .ForMember(dest => dest.SeniortyLevelName, opts => opts.MapFrom((src, dest, destMember, context) =>
             {
                 if (context.Options.Items.Count != 0)
                 {
                     if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                     {
                         return src.Doctor.SeniorityLevel.NameAr;
                     }
                     else
                     {
                         return src.Doctor.SeniorityLevel.Name;
                     }
                 }
                 else
                 {
                     return src.Doctor.SeniorityLevel.Name;
                 }
             }))
                 .ForMember(dest => dest.ClinicName, opts => opts.MapFrom((src, dest, destMember, context) =>
                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {
                             return src.Doctor.HealthEntityDoctors.FirstOrDefault().HealthEntity.NameAr;
                         }
                         else
                         {
                             return src.Doctor.HealthEntityDoctors.FirstOrDefault().HealthEntity.Name;
                         }
                     }
                     else
                     {
                         return src.Doctor.HealthEntityDoctors.FirstOrDefault().HealthEntity.Name;
                     }
                 }))
                 .ForMember(dest => dest.ClinicId, opts => opts.MapFrom(o => o.Doctor.HealthEntityDoctors.FirstOrDefault().HealthEntityId))
            .ForMember(dest => dest.Image, opts => opts.MapFrom(o => o.Doctor.Image))
            // .ForMember(dest => dest.AvailableFrom, opts => opts.MapFrom(o => o.DoctorWorkingDays.FirstOrDefault(sa=>sa.DayId==DateTime.Now.DayOfWeek)))
            //.ForMember(dest => dest.WaitingTime, opts => opts.MapFrom(o => o.DoctorWorkingDays.FirstOrDefault(ss=>ss.DoctorWorkingDayTimes.FirstOrDefault().DurationMedicalExamination.))
            //.ForMember(dest => dest.ClinicAddress, opts => opts.MapFrom(o => o.DoctorWorkingDays.FirstOrDefault().HealthEntityDoctor!=null? o.DoctorWorkingDays.FirstOrDefault().HealthEntityDoctor.HealthEntity.Address:null))
            .ForMember(dest => dest.FeesFrom, opts => opts.MapFrom(o => o.DoctorWorkingDays.Select(sa => sa.DoctorWorkingDayTimes.Min(ss => ss.Fees)).FirstOrDefault()))
            .ForMember(dest => dest.FeesTo, opts => opts.MapFrom(o => o.DoctorWorkingDays.Select(sa => sa.DoctorWorkingDayTimes.Max(ss => ss.Fees)).FirstOrDefault()))
            .ForMember(dest => dest.SubSpecialistName, opt => opt.MapFrom(so => so.Doctor.DoctorSubSpecialists.Select(t => t.SubSpecialist.Name).ToList()))
             .ForMember(dest => dest.SumRate, opts => opts.MapFrom(o => o.Doctor.DoctorRates.Sum(ss => ss.Rate)))
             .ForMember(dest => dest.Rate, opts => opts.MapFrom(o => o.Doctor.DoctorRates.Select(s => s.Rate)))
            .ForMember(dest => dest.NumVisites, opts => opts.MapFrom(o => o.Doctor.DoctorRates.Count))
            .ForMember(dest => dest.MedicalExamationTypes, opts => opts.MapFrom(o => o.Doctor.DoctorMedicalExaminationTypes.Select(sa => sa.MedicalExaminationType).ToList()))
            .AfterMap((src, dest) => dest.Rate = dest.SumRate / (dest.NumVisites > 0 ? dest.NumVisites : 1));


            CreateMap<DoctorMedicalExaminationType, DoctorDetailsDto>()

                .ForMember(dest => dest.DoctorInfo, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.Doctor.DoctorInfoAr;
                        }
                        else
                        {
                            return src.Doctor.DoctorInfo;
                        }
                    }
                    else
                    {
                        return src.Doctor.DoctorInfo;
                    }
                }))
                .ForMember(dest => dest.DoctorRate, opts => opts.MapFrom(o => o.Doctor.DoctorRates.Take(10).ToList()));


            CreateMap<DoctorWorkingDayTime, DoctorSchedualDto>()
             .ForMember(dest => dest.ScheduleId, opts => opts.MapFrom(o => o.Id))
             .ForMember(dest => dest.TimeFrom, opts => opts.MapFrom(o => o.TimeFrom.ToString()))
             .ForMember(dest => dest.TimeTo, opts => opts.MapFrom(o => o.TimeTo.ToString()));

            CreateMap<MedicalExaminationType, MedicalExamationTypeDto>()
                .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.NameAr;
                        }
                        else
                        {

                            return src.Name;
                        }
                    }
                    else
                    {
                        return src.Name;
                    }
                }));
            CreateMap<Specialist, Sub_SpecialistList>()
    .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

    {
        if (context.Options.Items.Count != 0)
        {
            if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
            {
                return src.NameAr;
            }
            else
            {

                return src.Name;
            }
        }
        else
        {
            return src.Name;
        }
    }));
            CreateMap<Insurance_Companies, CreateInsurance_CompaniesDto>();
            CreateMap<Insurance_Companies, Insurance_CompaniesDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));

            CreateMap<Insurance_Companies, CreateInsurance_CompaniesDto>();
            CreateMap<Insurance_Companies, Insurance_CompaniesDto>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>

            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {

                        return src.Name;
                    }
                }
                else
                {
                    return src.Name;
                }
            }));
            #endregion
            CreateMap<V_Packages, GetPackageDTO>().ForMember(dest => dest.PackageName, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.PackageNameAr;
                    }
                    else
                    {
                        return src.PackageName;
                    }
                }
                else
                {
                    return src.PackageName;
                }
            })); ;
            CreateMap<Patient_Insurance, getPatient_InsuranceDTO>().ForMember(dest => dest.InsCompanyName, opts => opts.MapFrom(o => o.Insurance_Company.Name));

            CreateMap<Notifications, NotificationsDto>();
            //CreateMap<Offer_Categories, Offer_CategoriesDTO>();
            CreateMap<Offer_Categories, Offer_CategoriesMainDTO>()
                .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.NameAr;
                        }
                        else
                        {
                            return src.NameEn;
                        }
                    }
                    else
                    {
                        return src.NameEn;
                    }
                }));
            CreateMap<Offer_Categories, Offer_CategoriesSubDTO>()
                         .ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
                         {
                             if (context.Options.Items.Count != 0)
                             {
                                 if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                                 {
                                     return src.NameAr;
                                 }
                                 else
                                 {
                                     return src.NameEn;
                                 }
                             }
                             else
                             {
                                 return src.NameEn;
                             }
                         }));

            CreateMap<CRM_Inqury, GetInquryDTO>().ForMember(dest => dest.ParentInqury, opts => opts.MapFrom(a => a.Parent_Inqury));
            CreateMap<CRM_Activities, GetActivitiesDTO>();
            CreateMap<CRM_Tickets, GetTicketsDTO>();
            CreateMap<HealthEntityOffer_Images, GetHealthEntityOfferGalleryDto>();
            CreateMap<HealthEntity_Offers, GetHealthEntityOffersDTO>()
                .ForMember(dest => dest.offerGalleryDtos, op => op.MapFrom(a => a.HealthEntityOffer_Images))
                .ForMember(dest => dest.HealthEntityName, opts => opts.MapFrom((src, dest, destMember, context) =>
                {
                    if (context.Options.Items.Count != 0)
                    {
                        if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                        {
                            return src.HealthEntity.NameAr;
                        }
                        else
                        {
                            return src.HealthEntity.Name;
                        }
                    }
                    else
                    {
                        return src.HealthEntity.Name;
                    }
                }))
                .ForMember(s => s.OfferSubCategoryL1ID, opt => opt.MapFrom(a => a.Offer_Categories.ParentID))

                ;


            ;
            CreateMap<ActiveOffers_Totals, ActiveOffersCountDTO>().ForMember(dest => dest.Name, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.NameAr;
                    }
                    else
                    {
                        return src.NameEn;
                    }
                }
                else
                {
                    return src.NameEn;
                }
            }));

            CreateMap<ActiveOffers_Totals, GetActiveOffers_TotalsDto>();

            CreateMap<ActiveOffers, ActiveOffersDTO>()
                 .ForMember(dest => dest.DeviceName, opts => opts.MapFrom((src, dest, destMember, context) =>
                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {
                             return src.DeviceNameAr;
                         }
                         else
                         {
                             return src.DeviceNameEn;
                         }
                     }
                     else
                     {
                         return src.DeviceNameEn;
                     }
                 }))
                 .ForMember(dest => dest.Desc, opts => opts.MapFrom((src, dest, destMember, context) =>
                 {
                     if (context.Options.Items.Count != 0)
                     {
                         if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                         {
                             return src.DescAr;
                         }
                         else
                         {
                             return src.DescEn;
                         }
                     }
                     else
                     {
                         return src.DescEn;
                     }
                 }))
            .ForMember(dest => dest.L1name, opts => opts.MapFrom((src, dest, destMember, context) =>
            {
                if (context.Options.Items.Count != 0)
                {
                    if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                    {
                        return src.L1NameAr;
                    }
                    else
                    {
                        return src.L1nameEn;
                    }
                }
                else
                {
                    return src.L1nameEn;
                }
            }))
             .ForMember(dest => dest.L2Name, opts => opts.MapFrom((src, dest, destMember, context) =>
             {
                 if (context.Options.Items.Count != 0)
                 {
                     if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                     {
                         return src.L2NameAr;
                     }
                     else
                     {
                         return src.L2nameEn;
                     }
                 }
                 else
                 {
                     return src.L2nameEn;
                 }
             }))
              .ForMember(dest => dest.L3name, opts => opts.MapFrom((src, dest, destMember, context) =>
              {
                  if (context.Options.Items.Count != 0)
                  {
                      if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                      {
                          return src.L3NameAr;
                      }
                      else
                      {
                          return src.L3nameEn;
                      }
                  }
                  else
                  {
                      return src.L3nameEn;
                  }
              }))
               .ForMember(dest => dest.ServiceName, opts => opts.MapFrom((src, dest, destMember, context) =>
               {
                   if (context.Options.Items.Count != 0)
                   {
                       if (context.Options.Items["Lang"].ToString().ToLower() == "ar")
                       {
                           return src.ServiceNameAr;
                       }
                       else
                       {
                           return src.ServiceNameEn;
                       }
                   }
                   else
                   {
                       return src.ServiceNameEn;
                   }
               }))


            ;


            // Blog and Post mappings
            // Entity → DTO
            CreateMap<PostSection, PostSectionDto>()
                .ForMember(dest => dest.BlogId, opts => opts.MapFrom(src => src.BlogId))
                .ForMember(dest => dest.Order, opts => opts.MapFrom(src => src.Order ?? 0));
        }
    }
}


