using AutoMapper;
using FuzzySharp;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Org.BouncyCastle.Asn1.X509.Qualified;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.DBQueriesDto;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
namespace SalamTech.BLL
{
    public class DoctorSearchBLL : BaseBLL, IDoctorSearchBLL
    {
        private const string DoctorImagesBlobBaseUrl = "https://salamtak.blob.core.windows.net/images/";

        private IRepository<Doctor> _doctorRepository;
        private IRepository<HealthEntity> _healthEntityrepository;
        private IRepository<DoctorWorkingDayTime> _doctorWorkingDayTimeRepository;
        private IRepository<DoctorWorkingDay> _doctorWorkingDayRepository;
        private IRepository<DoctorMedicalExaminationType> _doctorMedicalExaminationTypeRepository;
        private IRepository<HealthEntityDoctor> _healthEntityDoctorRepository;
        private IRepository<DoctorSubSpecialist> _doctorSubSpecialistRepository;
        private IRepository<PatientAppointment> _patientAppointmentRepository;
        private IRepository<DoctorRate> _docRateRepository;
        private IRepository<Related_Areas> _related_AreasRepository;
        private IRepository<Related_Spec> _related_SpecRepository;
        private readonly IRepository<AreaOrderOverride> _areaOrderOverride;
        private readonly IRepository<Day> _dayRepository;
        private readonly IMemoryCache _memoryCache;
        private IRepository<Specialist> _SpecialistRepository;
        private IRepository<SeniorityLevel> _SeniorityLevelRepository;
        private IRepository<DoctorVacations> _doctorVacationsRepository;

        private readonly IMapper _mapper;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private IRepository<User> _userRepository;

        private bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

        private async Task<int?> GetCurrentUserTypeIdAsync()
        {
            if (!IsAuthenticated) return null;
            var nameId = _httpContextAccessor.HttpContext?.User?.FindFirst("nameid")?.Value
                      ?? _httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(nameId, out var userId)) return null;
            var user = await _userRepository.GetAllAsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => new { u.RoleID })
                .FirstOrDefaultAsync();
            return user?.RoleID;
        }

        public DoctorSearchBLL(IRepository<Area> areaRepository, IUnitOfWork unitOfWork, IMapper mapper, IRepository<Doctor> doctorRepository
            , IRepository<DoctorWorkingDayTime> doctorWorkingDayTimeRepository
            , IRepository<DoctorWorkingDay> doctorWorkingDayRepository
            , IRepository<DoctorMedicalExaminationType> doctorMedicalExaminationTypeRepository
            , IRepository<HealthEntityDoctor> healthEntityDoctorRepository
            , IRepository<HealthEntity> healthEntityrepository
            , IRepository<DoctorSubSpecialist> doctorSubSpecialistRepository
            , IRepository<PatientAppointment> patientAppointmentRepository
            , IRepository<Specialist> SpecialistRepository
            , IRepository<DoctorRate> docRateRepository
            , IRepository<SeniorityLevel> SeniorityLevelRepository
            , IRepository<DoctorVacations> doctorVacationsRepository
        , IRepository<Related_Areas> related_AreasRepository
        , IRepository<Related_Spec> related_SpecRepository
        , IRepository<AreaOrderOverride> areaOrderOverride,
            IRepository<Day> dayRepository,
            IMemoryCache memoryCache,
            IHttpContextAccessor httpContextAccessor,
            IRepository<User> userRepository
            ) : base(mapper)
        {
            _httpContextAccessor = httpContextAccessor;
            _userRepository = userRepository;
            this._areaRepository = areaRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _doctorRepository = doctorRepository;
            _doctorWorkingDayTimeRepository = doctorWorkingDayTimeRepository;
            _doctorWorkingDayRepository = doctorWorkingDayRepository;
            _doctorMedicalExaminationTypeRepository = doctorMedicalExaminationTypeRepository;
            _healthEntityDoctorRepository = healthEntityDoctorRepository;
            _healthEntityrepository = healthEntityrepository;
            _doctorSubSpecialistRepository = doctorSubSpecialistRepository;
            _patientAppointmentRepository = patientAppointmentRepository;
            _docRateRepository = docRateRepository;
            _SpecialistRepository = SpecialistRepository;
            _related_AreasRepository = related_AreasRepository;
            _related_SpecRepository = related_SpecRepository;
            this._areaOrderOverride = areaOrderOverride;
            this._dayRepository = dayRepository;
            this._memoryCache = memoryCache;
            _SeniorityLevelRepository = SeniorityLevelRepository;
            _doctorVacationsRepository = doctorVacationsRepository;

        }
        private int GetDayNo(DateTime AvalibleDate)
        {
            var dayNo = Convert.ToInt32(AvalibleDate.DayOfWeek) + 1;

            return dayNo;
        }

        private static string BuildDoctorImageUrl(string imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath))
                return string.Empty;

            var normalized = imagePath.Trim();

            var lastHttpsIndex = normalized.LastIndexOf("https://", StringComparison.OrdinalIgnoreCase);
            var lastHttpIndex = normalized.LastIndexOf("http://", StringComparison.OrdinalIgnoreCase);
            var nestedUrlIndex = Math.Max(lastHttpsIndex, lastHttpIndex);
            if (nestedUrlIndex > 0)
            {
                normalized = normalized.Substring(nestedUrlIndex);
            }

            if (Uri.TryCreate(normalized, UriKind.Absolute, out var absoluteUri))
            {
                normalized = absoluteUri.AbsolutePath;
            }

            normalized = normalized.Replace("\\", "/");
            normalized = normalized.TrimStart('/');

            if (normalized.StartsWith("wwwroot/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("wwwroot/".Length);

            if (normalized.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
                normalized = normalized.Substring("images/".Length);

            return DoctorImagesBlobBaseUrl + normalized;
        }

        //public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(DoctorSearchInputDto doctorSearchInputDto, string lang)
        //{
        //    var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
        //    try
        //    {


        //        // var dayNo = 0;

        //        //if(doctorSearchInputDto.AvalibleDate==null)
        //        //    doctorSearchInputDto.AvalibleDate=DateTime.Now;

        //        //dayNo = GetDayNo(doctorSearchInputDto.AvalibleDate.Value);

        //        //var vacsDoc = (from vac in _doctorVacationsRepository.Where
        //        //           (a => a.FromDate <= doctorSearchInputDto.AvalibleDate
        //        //           && a.ToDate >= doctorSearchInputDto.AvalibleDate && a.ClinicID == null
        //        //           )
        //        //               select vac.DoctorID

        //        //           ).ToList();

        //        //var vacsClinic = (from vac in _doctorVacationsRepository.Where
        //        //          (a => a.FromDate <= doctorSearchInputDto.AvalibleDate
        //        //          && a.ToDate >= doctorSearchInputDto.AvalibleDate  && a.ClinicID != null
        //        //          )
        //        //               select vac.ClinicID

        //        //          ).ToList();

        //        var Search2 = from d in _doctorRepository.Where(doc => doc.StatusId == 1 && (doctorSearchInputDto.DoctorName == null || doctorSearchInputDto.DoctorName == "" || doc.FullName.Replace("أ", "ا").Replace("*", "").Replace(" ", "")
        //        .Replace("ي", "ى")
        //        .Replace("ة", "ه")
        //        .Replace("إ", "ا")
        //        .Contains(doctorSearchInputDto.DoctorName.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //            .Replace(" ", "")
        //            .Replace("ة", "ه")
        //            .Replace("إ", "ا")) || doc.NickNameAr.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //        .Replace(" ", "")
        //        .Replace("ة", "ه")
        //        .Replace("إ", "ا")
        //        .Contains(doctorSearchInputDto.DoctorName.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //            .Replace(" ", "")
        //            .Replace("ة", "ه")
        //            .Replace("إ", "ا")) || doc.NickName.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //        .Replace(" ", "")
        //        .Replace("ة", "ه")
        //        .Replace("إ", "ا")
        //        .Contains(doctorSearchInputDto.DoctorName.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //            .Replace(" ", "")
        //            .Replace("ة", "ه")
        //            .Replace("إ", "ا")) || doc.FullNameAr.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //        .Replace(" ", "")
        //        .Replace("ة", "ه")
        //        .Replace("إ", "ا")
        //        .Contains(doctorSearchInputDto.DoctorName.Replace("أ", "ا").Replace("*", "").Replace("ي", "ى")
        //            .Replace(" ", "")
        //            .Replace("ة", "ه")
        //            .Replace("إ", "ا")) || doctorSearchInputDto.DoctorName == null || doctorSearchInputDto.DoctorName == "") && (doc.SeniorityLevelId == doctorSearchInputDto.SeniortyLevelId || doctorSearchInputDto.SeniortyLevelId == null || doctorSearchInputDto.SeniortyLevelId == (int?)0) && ((int?)doc.GenderId == doctorSearchInputDto.GenderId || doctorSearchInputDto.GenderId == null || doctorSearchInputDto.GenderId == (int?)0))
        //                      join hd in _healthEntityDoctorRepository.GetAll()
        //         on d.Id equals hd.DoctorId
        //                      join h in _healthEntityrepository.GetAll().Where(a => a.IsApproved != false)



        //                      .Where(a => a.CityId == doctorSearchInputDto.CityId ||
        //               doctorSearchInputDto.CityId == null || doctorSearchInputDto.CityId == 0)




        //                  on hd.HealthEntityId equals h.Id
        //                      //join vac_C in _doctorVacationsRepository.GetAll().Where(v => v.FromDate <= doctorSearchInputDto.AvalibleDate.Value.Date
        //                      // && v.ToDate >= doctorSearchInputDto.AvalibleDate.Value.Date
        //                      // )on hd.Id equals vac_C.ClinicID into Cvacs
        //                      //from vac_C2 in Cvacs.DefaultIfEmpty()

        //                      join Med in _doctorMedicalExaminationTypeRepository.Where(t => t.MedicalExaminationTypeId == doctorSearchInputDto.MedicalExaminationTypeId || doctorSearchInputDto.MedicalExaminationTypeId == 0 || doctorSearchInputDto.MedicalExaminationTypeId == null)
        //                      on d.Id equals Med.DoctorId


        //                      join s in _doctorSubSpecialistRepository.Where(a => doctorSearchInputDto.SubSpecialistId.Contains(a.SubSpecialistId) ||
        //                                           doctorSearchInputDto.SubSpecialistId == null || doctorSearchInputDto.SubSpecialistId.Count == 0)
        //                                            on d.Id equals s.DoctorId

        //                      //join vac in _doctorVacationsRepository.GetAll().Where(v => v.FromDate <= doctorSearchInputDto.AvalibleDate.Value.Date
        //                      // && v.ToDate >= doctorSearchInputDto.AvalibleDate.Value.Date && v.ClinicID==null
        //                      // ) on d.Id equals vac.DoctorID into Dvacs
        //                      //from Docvacs in Dvacs.DefaultIfEmpty()

        //                      join Dday in _doctorWorkingDayRepository.GetAll()
        //                      on new { MedicalID = Med.Id, HealthEntityID = hd.Id } equals new { MedicalID = Dday.DoctorMedicalExaminationTypeId.Value, HealthEntityID = Dday.HealthEntityDoctorId.Value }
        //                      join DdayTime in _doctorWorkingDayTimeRepository.Where(a => a.Inactive == false &&
        //                      (doctorSearchInputDto.FeesFrom == null || a.Fees >= doctorSearchInputDto.FeesFrom)
        //                      && (a.Fees <= doctorSearchInputDto.FeesTo || (doctorSearchInputDto.FeesTo == null || doctorSearchInputDto.FeesFrom == null))
        //                                                 )

        //                      on Dday.Id equals DdayTime.DoctorWorkingDayId
        //                      join spec in _related_SpecRepository.GetAll().
        //                     Where(a => a.MainSpecID == doctorSearchInputDto.SpecialistId
        //                     || doctorSearchInputDto.SpecialistId == 0
        //                     || doctorSearchInputDto.SpecialistId == null
        //                     )
        //                     on d.SpecialistId equals spec.RelatedSpecID

        //                      //orderby ar.SubAreaOrder
        //                      select new
        //                      {
        //                          d,
        //                          h,
        //                          // s,
        //                          //Med,
        //                          //Dday,
        //                          spec,
        //                          area = new Related_Areas()
        //                          {
        //                              Id = 0,
        //                              MainAreaID = 0,
        //                              SubAreaID = 0,
        //                              SubAreaOrder = 0
        //                          }


        //                      };


        //        if (doctorSearchInputDto.AreaId != null && doctorSearchInputDto.AreaId != 0
        //            && (doctorSearchInputDto.DoctorName == "" && doctorSearchInputDto.DoctorName == null))
        //        {
        //            Search2 = (from s in Search2
        //                       join ar in _related_AreasRepository.Where(a => a.MainAreaID == doctorSearchInputDto.AreaId.Value)

        // //  relatedAreas
        // on s.h.AreaId equals ar.SubAreaID
        //                       orderby ar.SubAreaOrder

        //                       select new
        //                       {
        //                           d = s.d,
        //                           h = s.h,
        //                           //s=s.s,
        //                           //  Med = s.Med,
        //                           //Dday = s.Dday,
        //                           spec = s.spec,
        //                           area = ar


        //                       }).OrderBy(a => a.area.SubAreaOrder);


        //        }
        //        else
        //        {
        //            if (doctorSearchInputDto.AreaId != null && doctorSearchInputDto.AreaId != 0)
        //                Search2 = Search2.Where(a => a.h.AreaId == doctorSearchInputDto.AreaId);
        //        }

        //        Search2 = Search2.Distinct();




        //        var list = new List<DoctorSearchOutputDto>();
        //        // var list2 = new List<DoctorSearchOutputDtoWithRelatedArea>();
        //        Search2 = Search2.OrderBy(a => a.spec.OrderId).ThenBy(a => a.area.SubAreaOrder).ThenByDescending(a => a.d.SeniorityLevelId);
        //        Search2 = Search2.Skip(doctorSearchInputDto.SkipCount).Take(doctorSearchInputDto.MaxResultCount);
        //        int TotalCount = Search2.Select(a => a.h.Id).Distinct().Count();
        //        foreach (var item in Search2)
        //        {
        //            var exist = list.Where(a => a.ClinicId == item.h.Id).ToList();
        //            if (exist == null || exist.Count == 0)
        //            {
        //                var output = new DoctorSearchOutputDtoWithRelatedArea();
        //                var filterMax = doctorSearchInputDto.FeesTo == 0 ? 10000 : doctorSearchInputDto.FeesTo;
        //                var clinicDTO = _mapper.Map<GetDoctorClinicDto>(item.h, opts => opts.Items["Lang"] = lang);
        //                output.clinicDto = clinicDTO;
        //                output.GenderID = item.d.GenderId;
        //                output.ClinicId = item.h.Id;
        //                output.DoctorId = item.d.Id;
        //                //output.SubSpecID = item.s.SubSpecialistId;
        //                output.DoctorName = lang == "en" ? item.d.FullName.Replace("*", " ") : item.d.FullNameAr.Replace("*", " ");
        //                output.SeniortyLevelName = lang == "en" ? item.d?.SeniorityLevel?.Name : item.d?.SeniorityLevel?.NameAr;
        //                output.SpecialistName = lang == "en" ? item.d?.Specialist?.Name : item.d?.Specialist?.NameAr;
        //                output.SpecialityId = item.d.Specialist.Id;
        //                output.NickName = lang == "en" ? item.d?.NickName : item.d?.NickNameAr;
        //                output.Image = item.d.Image;
        //                //if (relatedAreas.Count > 0)
        //                //   output.AreaOrder = relatedAreas.Where(a=>a.SubAreaID== item.h. AreaId.Value).FirstOrDefault().SubAreaOrder;

        //                List<MedicalExamationTypeDto> medicalExamationTypeDtos = new List<MedicalExamationTypeDto>();
        //                var meds = _doctorMedicalExaminationTypeRepository.Where(a => a.DoctorId == item.d.Id).GroupBy(a => new { id = a.MedicalExaminationTypeId, name = lang == "en" ? a.MedicalExaminationType.Name : a.MedicalExaminationType.NameAr, image = a.MedicalExaminationType.Image }).Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = a.Key.name, Image = a.Key.image }).ToList();
        //                output.SubSpecialistName =
        //                     lang == "en" ?
        //                    _doctorSubSpecialistRepository.Where(a => a.DoctorId == item.d.Id).Select(a => a.SubSpecialist.Name).ToList()
        //               :
        //                     _doctorSubSpecialistRepository.Where(a => a.DoctorId == item.d.Id).Select(a => a.SubSpecialist.NameAr).ToList();

        //                output.MedicalExamationTypes = meds;
        //                var Sub_spec = _doctorSubSpecialistRepository.Where(a => a.DoctorId == item.d.Id).GroupBy(a => new { id = a.SubSpecialistId, name = lang == "en" ? a.SubSpecialist.Name : a.SubSpecialist.NameAr }).Select(a => new Sub_SpecialistList { Id = a.Key.id, Name = a.Key.name }).ToList();


        //                output.Sub_SpecialistList = Sub_spec;
        //                var Schedules = _doctorWorkingDayRepository.Where(a => a.HealthEntityDoctor.DoctorId == item.d.Id && a.HealthEntityDoctor.HealthEntityId == item.h.Id && a.DoctorWorkingDayTimes.Count > 0).Select(a => a.DoctorWorkingDayTimes.Where(a => (a.Fees >= doctorSearchInputDto.FeesFrom || doctorSearchInputDto.FeesFrom == null) && (a.Fees <= filterMax || filterMax == null))).FirstOrDefault();
        //                //if (doctorSearchInputDto.AvalibleDate.HasValue)
        //                //{
        //                //if (doctorSearchInputDto.AvalibleDate.Value.Date == DateTime.Now.Date)
        //                //{
        //                //    Schedules = Schedules.Where(a => a.TimeTo > DateTime.Now.TimeOfDay);
        //                //}
        //                Schedules = Schedules.OrderBy(a => a.TimeFrom);
        //                if (Schedules.Count() > 0)

        //                {

        //                    int MaxPatients = 0;
        //                    int RemainPatients = 0;
        //                    bool IsfullyBooked = true;
        //                    decimal MaxFees = 0;
        //                    decimal MinFees = 0;
        //                    foreach (var sch in Schedules)
        //                    {

        //                        if (sch.Fees > MaxFees)
        //                            MaxFees = sch.Fees;
        //                        if (MinFees == 0)
        //                            MinFees = sch.Fees;
        //                        else
        //                        if (sch.Fees < MinFees)
        //                            MinFees = sch.Fees;
        //                        int PeriodMaxPatients = 0;
        //                        //bool PeriodIsfullyBooked = true;
        //                        var schDet = _doctorWorkingDayTimeRepository.FindByInclude(a => a.Id == sch.Id, ss => ss.DurationMedicalExamination).FirstOrDefault();
        //                        //if (output.AvailableFrom == "" || output.AvailableFrom == null)
        //                        //{
        //                        //    output.AvailableFrom = doctorSearchInputDto.AvalibleDate.Value.Date.ToString("yyyy-MM-dd") + " " + Schedules.ToList()[0].TimeTo.ToString();

        //                        //}
        //                        output.FeesFrom = schDet.Fees;
        //                        output.FeesTo = schDet.Fees;
        //                        if (sch.MaxNoOfPatients == null || sch.MaxNoOfPatients == 0)
        //                        {
        //                            var interval = schDet.DurationMedicalExamination?.Duration;
        //                            var periodMin = (schDet.TimeTo - schDet.TimeFrom).TotalMinutes;
        //                            MaxPatients += (int)periodMin / interval ?? (int)periodMin;
        //                            PeriodMaxPatients = (int)periodMin / interval ?? (int)periodMin;
        //                        }
        //                        else
        //                        {
        //                            MaxPatients += schDet.MaxNoOfPatients ?? 0;
        //                            PeriodMaxPatients = schDet.MaxNoOfPatients ?? 0;
        //                        }
        //                        //var PeriodBooked = _patientAppointmentRepository.Where(a => a.DoctorWorkingDayTimeId == schDet.Id && a.IsCancel == false && a.AppointmentDate.Date == doctorSearchInputDto.AvalibleDate.Value.Date).Count();
        //                        //if (PeriodBooked >= PeriodMaxPatients)
        //                        //{
        //                        //    PeriodIsfullyBooked = true;
        //                        //}
        //                        //else
        //                        //{
        //                        //    PeriodIsfullyBooked = false;
        //                        //    IsfullyBooked = false;
        //                        //    RemainPatients += (PeriodMaxPatients - PeriodBooked);
        //                        //}
        //                    }
        //                    //  output.IsFullyBooked = IsfullyBooked;
        //                    //output.RemainBooked = RemainPatients;
        //                    var RateList = _docRateRepository.GetAll().Where(a => a.DoctorId == item.d.Id).ToList();
        //                    if (RateList.Count > 0)
        //                    {
        //                        output.Rate = Convert.ToDecimal(RateList.Average(a => a.Rate));
        //                        output.RateCount = RateList.Count;
        //                    }
        //                    else
        //                    {
        //                        output.Rate = 5;
        //                        output.RateCount = 0;
        //                    }

        //                    output.FeesFrom = MinFees;
        //                    output.FeesTo = MaxFees;
        //                }


        //                list.Add(output);
        //            }
        //            // }

        //        }

        //        response.Data = new PagedResultDto<DoctorSearchOutputDto>();
        //        response.Data.Items = list.Distinct().ToList();
        //        //    response.Data.TotalCount = list.Count();

        //        response.Data.TotalCount = TotalCount;

        //    }
        //    catch (Exception ex)
        //    {

        //        response.Success = false;
        //        response.Message = ex.Message + "-" + ex.StackTrace;
        //    }

        //    return response;

        //}

        /// <summary>
        /// ////////////////////////////////////////////////////////////////////////////
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        //   public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(DoctorSearchInputDto input, string lang)
        //   {
        //       var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
        //       if (input.SpecialistId == 0) input.SpecialistId = null;
        //       if (input.CityId == 0) input.CityId = null;
        //       if (input.AreaId == 0) input.AreaId = null;
        //       if (input.GenderId == 0) input.GenderId = null;
        //       if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;
        //       if (input.MedicalExaminationTypeId == 0) input.MedicalExaminationTypeId = null;

        //       try
        //       {
        //           var cleanedName = NormalizeName(input.DoctorName);
        //           var mainSpecialistId = input.SpecialistId ?? 0;
        //           List<int> validSpecIds = new List<int>();
        //           if (input.SpecialistId.HasValue)
        //           {
        //               validSpecIds = _related_SpecRepository.GetAllAsNoTracking()
        //                   .Where(rs => rs.MainSpecID == input.SpecialistId.Value || rs.RelatedSpecID == input.SpecialistId.Value)
        //                   .Select(rs => rs.RelatedSpecID)
        //                   .Distinct()
        //                   .ToList();
        //               validSpecIds.Add(input.SpecialistId.Value);
        //           }
        //           var doctorsQuery = from doc in _doctorRepository.GetAllAsNoTracking()
        //                              where doc.StatusId == 1 &&
        //                                    (string.IsNullOrWhiteSpace(input.DoctorName) ||
        //                                     doc.FullName.Contains(cleanedName) ||
        //                                     doc.NickNameAr.Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                                         .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي").Replace(" ", "")
        //                                         .Contains(cleanedName) ||
        //                                     doc.NickName.Contains(input.DoctorName) ||
        //                                     doc.FullNameAr.Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                                         .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي").Replace(" ", "")
        //                                         .Contains(cleanedName)) &&
        //                                    (!input.SeniortyLevelId.HasValue || doc.SeniorityLevelId == input.SeniortyLevelId) &&
        //                                    (!input.GenderId.HasValue || doc.GenderId == input.GenderId) &&
        //                                     (input.SpecialistId == null || input.SpecialistId == doc.SpecialistId ||
        //                                      (doc.SpecialistId.HasValue && validSpecIds.Contains(doc.SpecialistId.Value))) &&
        //                                    (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
        //                                        _doctorSubSpecialistRepository.GetAllAsNoTracking()
        //                                            .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)) &&
        //                                    (!input.MedicalExaminationTypeId.HasValue ||
        //                                        _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
        //                                         .Any(m => m.DoctorId == doc.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId))                                       
        //                              select new
        //                              {
        //                                  doc.Id,
        //                                  doc.FullName,
        //                                  doc.FullNameAr,
        //                                  doc.NickName,
        //                                  doc.NickNameAr,
        //                                  doc.SeniorityLevelId,
        //                                  doc.GenderId,
        //                                  doc.StatusId,
        //                                  doc.SpecialistId,
        //                                  doc.Image,
        //                                  SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
        //                                  SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
        //                              };
        //           var topDoctorIds = await doctorsQuery
        //                .Select(d => d.Id)
        //                .Distinct()
        //                .ToListAsync();
        //           var relatedSpecs = _related_SpecRepository.GetAllAsNoTracking()
        //               .Where(rs => input.SpecialistId == null || rs.MainSpecID == input.SpecialistId).OrderBy(x => x.Id);
        //           var targetDate = input.AvalibleDate?.Date;
        //           var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
        //           var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
        //               .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
        //               .Select(v => v.DoctorID);
        //           var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
        //               .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
        //               .Select(v => v.ClinicID);
        //           doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
        //           IQueryable<int> availableDoctorIdsQuery = null;
        //           if (targetDate.HasValue)
        //           {
        //               availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
        //                                         join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
        //                                         where d.Id == dayNo
        //                                             && wd.HealthEntityDoctor != null
        //                                         select wd.HealthEntityDoctor.DoctorId;
        //           }
        //           var query = from d in doctorsQuery
        //                       join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
        //                       where topDoctorIds.Contains(d.Id)
        //                       && h.HealthEntity.IsApproved == true
        //                       && (input.CityId == null || h.HealthEntity.CityId == input.CityId)
        //                       && (!input.AreaId.HasValue || input.AreaId == 0 ||
        //                           (h.HealthEntity.AreaId.HasValue &&
        //                            _related_AreasRepository.GetAllAsNoTracking()
        //                                .Where(a => a.MainAreaID == input.AreaId.Value)
        //                                .Select(a => a.SubAreaID)
        //                                .Contains(h.HealthEntity.AreaId.Value)))
        //                       && !_doctorVacationsRepository.GetAllAsNoTracking()
        //                           .Any(v => v.ClinicID == h.HealthEntityId
        //                                  && v.FromDate <= targetDate
        //                                  && v.ToDate >= targetDate)
        //                       where !targetDate.HasValue || (availableDoctorIdsQuery != null && availableDoctorIdsQuery.Contains(d.Id))
        //                       select new
        //                       {
        //                           d.Id,
        //                           DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
        //                           d.GenderId,
        //                           d.Image,
        //                           d.SpecialistId,
        //                           NickName = lang == "en" ? d.NickName ?? string.Empty : d.NickNameAr ?? string.Empty,
        //                           SpecialistName = d.SpecialistName,
        //                           SeniortyLevelName = d.SeniortyLevelName,
        //                           ClinicId = h.HealthEntity.Id,
        //                           h.HealthEntity.FixedFee,
        //                           Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
        //                           Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
        //                           Address = h.HealthEntity.Address ?? string.Empty,
        //                           AreaId = h.HealthEntity.AreaId,
        //                           AreaName = h.HealthEntity.Area != null ? h.HealthEntity.Area.Name : string.Empty,
        //                           CityName = h.HealthEntity.City != null ? h.HealthEntity.City.Name : string.Empty,
        //                           SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
        //                           ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
        //                           ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty
        //                       };
        //           if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
        //           {
        //               var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
        //                   .Where(t => !t.Inactive &&
        //                               t.DoctorWorkingDay != null &&
        //                               t.DoctorWorkingDay.HealthEntityDoctor != null)
        //                   .GroupBy(t => new {
        //                       t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
        //                       t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
        //                   })
        //                   .Select(g => new
        //                   {
        //                       g.Key.DoctorId,
        //                       g.Key.HealthEntityId,
        //                       MinFees = g.Min(t => t.Fees),
        //                       MaxFees = g.Max(t => t.Fees)
        //                   })
        //                   .Where(x =>
        //                  (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
        //                  (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
        //                    )
        //                   .ToListAsync();

        //               var validPairs = doctorClinicFees
        //                   .Select(x => new { x.DoctorId, x.HealthEntityId })
        //                   .ToList();

        //               var queryResult = await query.ToListAsync();

        //               var filteredQuery = from item in queryResult
        //                                   join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
        //                                   select item;

        //               query = filteredQuery.AsQueryable();
        //           }
        //           var orderedQuery = input.SpecialistId.HasValue
        //               ? query.OrderByDescending(x => x.SpecialistId == input.SpecialistId)
        //               : query.OrderBy(x => x.Id);  
        //           var result = orderedQuery
        //               .Skip(input.SkipCount)
        //               .Take(input.MaxResultCount)
        //               .AsEnumerable() 
        //               .Select(x =>
        //               {
        //                   decimal minFees = 0;
        //                   decimal maxFees = 0;

        //                   if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
        //                   {
        //                       var fees = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
        //                           .Where(t => !t.Inactive &&
        //                                      t.DoctorWorkingDay != null &&
        //                                      t.DoctorWorkingDay.HealthEntityDoctor != null &&
        //                                      t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == x.Id &&
        //                                      t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == x.ClinicId)
        //                           .Select(t => t.Fees)
        //                           .ToList();
        //                       if (fees.Any())
        //                       {
        //                           minFees = fees.Min();
        //                           maxFees = fees.Max();
        //                       }
        //                   }
        //                   return new
        //                   {
        //                       x.Id,
        //                       x.ClinicId,
        //                       x.DoctorName,
        //                       x.GenderId,
        //                       x.Image,
        //                       x.NickName,
        //                       x.SpecialistId,
        //                       x.SpecialistName,
        //                       x.SeniortyLevelName,
        //                       x.Name,
        //                       x.FixedFee,
        //                       x.Phone,
        //                       x.Address,
        //                       x.AreaId,
        //                       x.AreaName,
        //                       x.CityName,
        //                       x.SubAreaName,
        //                       x.ClinicLatitude,
        //                       x.ClinicLongitude,
        //                       MinFees = minFees,
        //                       MaxFees = maxFees
        //                   };
        //               })
        //               .ToList();
        //           if (input.SpecialistId.HasValue)
        //               result = result.OrderByDescending(x => x.SpecialistId == input.SpecialistId).ToList();
        //           else
        //               result = result.OrderBy(x => x.Id).ToList();
        //           var doctorIds = result.Select(x => x.Id).ToList();
        //           var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
        //           var doctorIdSet = new HashSet<int>(doctorIds);
        //           var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
        //               .Where(m => doctorIdSet.Contains(m.DoctorId) && m.MedicalExaminationType != null)
        //               .Select(m => new
        //               {
        //                   m.DoctorId,
        //                   Type = new MedicalExamationTypeDto
        //                   {
        //                       Id = m.MedicalExaminationType.Id,
        //                       Name = m.MedicalExaminationType.Name ?? string.Empty,
        //                       Image = m.MedicalExaminationType.Image ?? string.Empty
        //                   }
        //               })
        //               .ToListAsync();
        //           var specIdSet = new HashSet<int>(specIds);
        //           var allSubSpecs = await _related_SpecRepository.GetAllAsNoTracking()
        //               .Where(rs => specIdSet.Contains(rs.MainSpecID))
        //               .Join(_SpecialistRepository.GetAllAsNoTracking(),
        //                   rs => rs.RelatedSpecID,
        //                   sp => sp.Id,
        //                   (rs, sp) => new
        //                   {
        //                       MainSpecId = rs.MainSpecID,
        //                       Sub = new Sub_SpecialistList
        //                       {
        //                           Id = rs.RelatedSpecID,
        //                           Name = lang == "en"
        //                               ? (sp.Name ?? string.Empty)
        //                               : (sp.NameAr ?? string.Empty)
        //                       }
        //                   })
        //               .ToListAsync();
        //           var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
        //               .Where(r => doctorIdSet.Contains(r.DoctorId))
        //               .GroupBy(r => r.DoctorId)
        //               .Select(g => new
        //               {
        //                   DoctorId = g.Key,
        //                   AverageRate = g.Average(x => x.Rate),
        //                   RateCount = g.Count()
        //               })
        //               .ToListAsync();
        //           var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
        //               .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null)
        //               .SelectMany(wd => wd.DoctorWorkingDayTimes
        //                   .Where(t => !t.Inactive &&
        //                               (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
        //                               (input.FeesTo == null || t.Fees <= input.FeesTo))
        //                   .Select(t => new
        //                   {
        //                       DoctorId = wd.HealthEntityDoctor.DoctorId,
        //                       ClinicId = wd.HealthEntityDoctor.HealthEntityId,
        //                       t.Fees
        //                   }))
        //               .ToListAsync();
        //           var doctorClinicDayKeys = result
        //.Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
        //.ToHashSet();
        //           var doctorWorkingFees = workingDayData
        //               .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
        //               .GroupBy(x => (x.DoctorId, x.ClinicId))
        //               .ToDictionary(g => g.Key, g => new
        //               {
        //                   MinFee = g.Min(f => f.Fees),
        //                   MaxFee = g.Max(f => f.Fees)
        //               });               
        //           var finalList = result
        //.Select(item =>
        //{
        //    var subSpecialists = allSubSpecs
        //        .Where(x => x.MainSpecId == item.SpecialistId)
        //        .Select(x => x.Sub)
        //        .ToList();
        //    var doctorRate = doctorRatings
        //        .FirstOrDefault(x => x.DoctorId == item.Id);
        //    var clinicFees = workingDayData
        //        .Where(x => x.ClinicId == item.ClinicId)
        //        .Select(x => x.Fees)
        //        .ToList();
        //    decimal minFee, maxFee;
        //    if (!clinicFees.Any())
        //    {
        //        var defaultFee = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
        //            .Join(
        //                _doctorWorkingDayRepository.GetAllAsNoTracking(),
        //                dwt => dwt.DoctorWorkingDayId,
        //                wd => wd.Id,
        //                (dwt, wd) => new { dwt, wd }
        //            )
        //            .Where(x => x.wd.HealthEntityDoctor != null
        //                && x.wd.HealthEntityDoctor.DoctorId == item.Id
        //                && x.wd.HealthEntityDoctor.HealthEntityId == item.ClinicId)
        //            .Select(x => x.dwt.Fees)
        //            .FirstOrDefault();

        //        minFee = maxFee = defaultFee;
        //    }
        //    else
        //    {
        //        minFee = clinicFees.Min();
        //        maxFee = clinicFees.Max();
        //    }
        //    return new DoctorSearchOutputDto
        //    {
        //        DoctorId = item.Id,
        //        GenderID = item.GenderId,
        //        DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
        //        NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
        //        SpecialityId = item.SpecialistId ?? 0,
        //        SpecialistName = item.SpecialistName ?? string.Empty,
        //        SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
        //        ClinicId = item.ClinicId,
        //        Image = item.Image ?? string.Empty,
        //        FeesFrom = minFee,
        //        FeesTo = maxFee,
        //        Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
        //        IsFullyBooked = false,
        //        MedicalExamationTypes = allMedTypes
        //        .Where(x => x.DoctorId == item.Id && x.Type != null)
        //        .Select(x => x.Type)
        //        .ToList(),
        //        Sub_SpecialistList = subSpecialists,
        //        SubSpecialistName = subSpecialists
        //            .Select(x => x.Name ?? string.Empty)
        //            .ToList(),
        //        clinicDto = new GetDoctorClinicDto
        //        {
        //            ClinicId = item.ClinicId,
        //            Name = item.Name ?? string.Empty,
        //            AreaName = item.AreaName ?? string.Empty,
        //            Phone = item.Phone?.ToString() ?? string.Empty,
        //            Address = item.Address ?? string.Empty,
        //            FixedFee = item.FixedFee,
        //            CityName = item.CityName ?? string.Empty,
        //            SubAreaName = item.SubAreaName ?? string.Empty,
        //            ClinicLatitude = item.ClinicLatitude ?? string.Empty,
        //            ClinicLongitude = item.ClinicLongitude ?? string.Empty
        //        }
        //    };
        //})
        //.ToList();
        //           response.Data = new PagedResultDto<DoctorSearchOutputDto>
        //           {
        //               Items = finalList,
        //               TotalCount = result.Count
        //           };

        //       }
        //       catch (Exception ex)
        //       {
        //           response.Success = false;
        //           response.Message = ex.Message + " - " + ex.StackTrace;
        //       }
        //       return response;
        //   }


        //        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(DoctorSearchInputDto input, string lang)
        //        {
        //            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
        //            if (input.SpecialistId == 0) input.SpecialistId = null;
        //            if (input.CityId == 0) input.CityId = null;
        //            if (input.AreaId == 0) input.AreaId = null;
        //            if (input.GenderId == 0) input.GenderId = null;
        //            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;
        //            if (input.MedicalExaminationTypeId == 0) input.MedicalExaminationTypeId = null;

        //            try
        //            {
        //                var cleanedName = NormalizeName(input.DoctorName);
        //                var inputEnStar = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", "*");
        //                var inputEnNoSpace = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", string.Empty);
        //                var inputArStar = (input.DoctorName ?? string.Empty)
        //                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
        //                    .Replace(" ", "*");
        //                var inputArNoSpace = (input.DoctorName ?? string.Empty)
        //                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
        //                    .Replace(" ", string.Empty);
        //                var searchLen = (input.DoctorName ?? "")
        //      .Replace(" ", "")
        //      .Length;
        //                var rawInput = (input.DoctorName ?? "").ToUpper().Replace(" ", "");

        //                var inputWithE = rawInput.Replace("I", "E");
        //                var inputWithI = rawInput.Replace("E", "I");
        //                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);
        //                var mainSpecialistId = input.SpecialistId ?? 0;
        //                List<int> validSpecIds = new List<int>();
        //                if (input.SpecialistId.HasValue)
        //                {
        //                    validSpecIds = await _related_SpecRepository.GetAllAsNoTracking()
        //                        .Where(rs => rs.MainSpecID == input.SpecialistId.Value || rs.RelatedSpecID == input.SpecialistId.Value)
        //                        .Select(rs => rs.RelatedSpecID)
        //                        .Distinct()
        //                        .ToListAsync();
        //                    validSpecIds.Add(input.SpecialistId.Value);
        //                }

        //                // Execute sequentially because repositories share the same DbContext instance.
        //                // Running these queries concurrently can trigger "A second operation was started on this context...".
        //                var specViaSubSpecDoctorIdsList = (input.SpecialistId.HasValue && validSpecIds.Count > 0)
        //                    ? await _doctorSubSpecialistRepository.GetAllAsNoTracking()
        //                        .Where(s => validSpecIds.Contains(s.SubSpecialistId))
        //                        .Select(s => s.DoctorId)
        //                        .Distinct()
        //                        .ToListAsync()
        //                    : new List<int>();

        //                var subSpecFilterIdsList = (input.SubSpecialistId != null && input.SubSpecialistId.Count > 0)
        //                    ? await _doctorSubSpecialistRepository.GetAllAsNoTracking()
        //                        .Where(s => input.SubSpecialistId.Contains(s.SubSpecialistId))
        //                        .Select(s => s.DoctorId)
        //                        .Distinct()
        //                        .ToListAsync()
        //                    : new List<int>();

        //                var medExamFilterIdsList = input.MedicalExaminationTypeId.HasValue
        //                    ? await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
        //                        .Where(m => m.MedicalExaminationTypeId == input.MedicalExaminationTypeId.Value)
        //                        .Select(m => m.DoctorId)
        //                        .Distinct()
        //                        .ToListAsync()
        //                    : new List<int>();

        //                HashSet<int> specViaSubSpecDoctorIds = specViaSubSpecDoctorIdsList.Count > 0
        //                    ? new HashSet<int>(specViaSubSpecDoctorIdsList)
        //                    : null;

        //                HashSet<int> subSpecFilterIds = subSpecFilterIdsList.Count > 0
        //                    ? new HashSet<int>(subSpecFilterIdsList)
        //                    : null;

        //                HashSet<int> medExamFilterIds = medExamFilterIdsList.Count > 0
        //                    ? new HashSet<int>(medExamFilterIdsList)
        //                    : null;

        //                var normSearch = cleanedName;



        //                IQueryable<int> doctorsQuery =
        //       from doc in _doctorRepository.GetAllAsNoTracking()

        //       where doc.StatusId == 1 &&
        //       (
        //           string.IsNullOrWhiteSpace(input.DoctorName)
        //           ||
        //           (
        //               hasToken && (
        //                   ((doc.FullNameArNormalizedAll ?? "")
        //                       .ToUpper()
        //                       .Replace(" ", "*")
        //                        .Replace(" ", "")
        //                       .Trim()
        //                       .StartsWith(inputEnStar)) ||

        //        (doc.FullName ?? "")
        //        .ToUpper()
        //        .Replace(" ", "")
        //        .StartsWith(inputWithE)
        //    ||
        //    (doc.FullName ?? "")
        //        .ToUpper()
        //        .Replace(" ", "")
        //        .StartsWith(inputWithI)
        //        ||


        //                   ((doc.NickName ?? "")
        //                       .ToUpper()
        //                       .Replace(" ", "*")
        //                        .Replace(" ", "")
        //                       .Trim()
        //                       .StartsWith(inputEnStar))
        //                       ||
        //                         ((doc.FullName)
        //                       == cleanedName)
        //                        ||

        //                        ((doc.FullName)
        //                       .StartsWith(cleanedName)) ||

        //                   ((doc.FullName.Replace(" ", ""))
        //                       == cleanedName) ||

        //                        ((doc.NickName)
        //                       .StartsWith(cleanedName)) ||

        //                         ((doc.NickName)
        //                       == cleanedName)
        //                        ||


        //                         ((doc.NickName)
        //                       == cleanedName)
        //                        ||

        //                          ((doc.NickName)
        //                      .Contains(cleanedName))
        //                        ||
        //                        ((doc.NickName)
        //                      .Contains(inputEnStar))
        //                        ||

        //                        ((doc.NickName)
        //                       .StartsWith(inputEnStar))
        //                        ||

        //                        ((doc.NickName)
        //                       .StartsWith(input.DoctorName))
        //                        ||

        //                        ((doc.NickName)
        //                       .Contains(input.DoctorName))
        //                        ||
        //                          ((doc.NickName)
        //                       .StartsWith(input.DoctorName))
        //                        ||

        //                        ((doc.NickName)
        //                       .Contains(input.DoctorName))
        //                        ||

        //                        ((doc.NickName)
        //                       == input.DoctorName) ||

        //                   ((doc.FullNameAr ?? "")
        //                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
        //                       .Replace(" ", "*")
        //                       .Replace(" ", "")
        //                       .Trim()
        //                       .StartsWith(inputArStar)) ||

        //                   ((doc.FullNameAr)
        //                       == cleanedName)
        //                        ||

        //                        ((doc.FullNameAr)
        //                       .StartsWith(cleanedName)) ||

        //                   ((doc.FullNameAr.Replace(" ", ""))
        //                       == cleanedName) ||

        //                        ((doc.NickNameAr)
        //                       .StartsWith(cleanedName)) ||

        //                         ((doc.NickNameAr)
        //                       == cleanedName)
        //                        ||


        //                         ((doc.NickNameAr)
        //                       == cleanedName)
        //                        ||

        //                          ((doc.NickNameAr)
        //                      .Contains(cleanedName))
        //                        ||
        //                        ((doc.NickNameAr)
        //                      .Contains(inputArStar))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       .StartsWith(inputArStar))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       .StartsWith(input.DoctorName))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       .Contains(input.DoctorName))
        //                        ||
        //                          ((doc.NickNameAr)
        //                       .StartsWith(input.DoctorName))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       .Contains(input.DoctorName))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       == input.DoctorName)
        //                        ||
        //                   ((doc.NickNameAr ?? "")
        //                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
        //                       .Replace(" ", "*")
        //                        .Replace(" ", "")
        //                       .Trim()
        //                       .StartsWith(inputArStar))
        //               )
        //           )
        //           ||
        //           (
        //               !hasToken && (
        //                   ((doc.FullName ?? "")
        //                       .ToUpper()
        //                       .Replace(" ", "")
        //                       .StartsWith(inputEnNoSpace)) ||

        //                   ((doc.NickName ?? "")
        //                       .ToUpper()
        //                       .Replace(" ", "")
        //                       .StartsWith(inputEnNoSpace)) ||

        //                   ((doc.FullNameAr ?? "")
        //                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
        //                       .Replace(" ", "")
        //                       .Replace("*", "")
        //                       .Replace(" ", "")
        //                       .StartsWith(inputArNoSpace)) ||

        //                   ((doc.FullNameAr)
        //                       == cleanedName) ||

        //                        ((doc.FullNameAr)
        //                       .Contains(cleanedName)) ||
        //                       ((doc.NickNameAr)
        //                       .StartsWith(cleanedName)) ||

        //                         ((doc.NickNameAr)
        //                       == cleanedName)
        //                        ||


        //                         ((doc.NickNameAr)
        //                       == cleanedName)
        //                        ||

        //                          ((doc.NickNameAr)
        //                      .Contains(cleanedName))
        //                        ||
        //                        ((doc.NickNameAr)
        //                      .Contains(inputArStar))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       .StartsWith(inputArStar))
        //                        ||
        //                          ((doc.NickNameAr)
        //                       .StartsWith(input.DoctorName))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       .Contains(input.DoctorName))
        //                        ||

        //                        ((doc.NickNameAr)
        //                       == input.DoctorName)
        //                        ||
        //                   ((doc.NickNameAr ?? "")
        //                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
        //                       .Replace(" ", "*")
        //                        .Replace(" ", "")
        //                       .Trim()
        //                       .StartsWith(inputArStar))
        //               )
        //           )
        //       )
        //       &&
        //       (!input.GenderId.HasValue || doc.GenderId == input.GenderId)
        //       &&
        //       (
        //           input.SpecialistId == null ||
        //           doc.SpecialistId == input.SpecialistId ||
        //           (specViaSubSpecDoctorIds != null && specViaSubSpecDoctorIds.Contains(doc.Id))
        //       )
        //       &&
        //       (
        //           input.SubSpecialistId == null ||
        //           input.SubSpecialistId.Count == 0 ||
        //           (subSpecFilterIds != null && subSpecFilterIds.Contains(doc.Id))
        //       )
        //       &&
        //       (
        //           !input.MedicalExaminationTypeId.HasValue ||
        //           (medExamFilterIds != null && medExamFilterIds.Contains(doc.Id))
        //       )
        //       select doc.Id;

        //                var hasDoctorsQueryResult = await doctorsQuery.AnyAsync();
        //                if (!hasDoctorsQueryResult && !string.IsNullOrWhiteSpace(input.DoctorName))
        //                {
        //                    string rawName = input.DoctorName.Trim();
        //                    int spaceIndex = rawName.IndexOf(' ');
        //                    if (spaceIndex > 0)
        //                    {
        //                        string firstToken = rawName.Substring(0, spaceIndex);

        //                        var cleanedFirst = NormalizeName(firstToken);

        //                        var inputEnStarFirst = firstToken.ToUpper().Replace(" ", "*");
        //                        var inputEnNoSpaceFirst = firstToken.ToUpper().Replace(" ", "");
        //                        var inputArStarFirst = firstToken
        //                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                            .Replace("ى", "ي").Replace("ة", "ه")
        //                            .Replace("ؤ", "و").Replace("ئ", "ي")
        //                            .Replace(" ", "*");
        //                        var inputArNoSpaceFirst = firstToken
        //                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                            .Replace("ى", "ي").Replace("ة", "ه")
        //                            .Replace("ؤ", "و").Replace("ئ", "ي")
        //                            .Replace(" ", "");

        //                        bool hasTokenFirst = !string.IsNullOrWhiteSpace(cleanedFirst);

        //                        doctorsQuery =
        //                            from doc in _doctorRepository.GetAllAsNoTracking()
        //                            where doc.StatusId == 1
        //                            && (
        //                                ((doc.FullName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
        //                                ((doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
        //                                ((doc.FullNameAr ?? "")
        //                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                                    .Replace("ى", "ي").Replace("ة", "ه")
        //                                    .Replace("ؤ", "و").Replace("ئ", "ي")
        //                                    .Replace(" ", "*")
        //                                    .StartsWith(inputArStarFirst)) ||
        //                                ((doc.NickNameAr ?? "")
        //                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
        //                                    .Replace("ى", "ي").Replace("ة", "ه")
        //                                    .Replace("ؤ", "و").Replace("ئ", "ي")
        //                                    .Replace(" ", "*")
        //                                    .StartsWith(inputArStarFirst))
        //                            )
        //                            && (!input.GenderId.HasValue || doc.GenderId == input.GenderId)
        //                            && (
        //                                input.SpecialistId == null ||
        //                                doc.SpecialistId == input.SpecialistId ||
        //                                (specViaSubSpecDoctorIds != null && specViaSubSpecDoctorIds.Contains(doc.Id))
        //                            )
        //                            && (
        //                                input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
        //                                (subSpecFilterIds != null && subSpecFilterIds.Contains(doc.Id))
        //                            )
        //                            && (
        //                                !input.MedicalExaminationTypeId.HasValue ||
        //                                (medExamFilterIds != null && medExamFilterIds.Contains(doc.Id))
        //                            )
        //                            select doc.Id;
        //                    }
        //                }






        //                hasDoctorsQueryResult = await doctorsQuery.AnyAsync();
        //                if (!hasDoctorsQueryResult && !string.IsNullOrWhiteSpace(input.DoctorName))
        //                {
        //                    var fuzzyKey = NormalizeForFuzzy(input.DoctorName);
        //                    var allDoctors = (await _doctorRepository.GetAllAsNoTracking()
        //     .Where(d => d.StatusId == 1)
        //     .Select(d => new { d.Id, d.FullName, d.NickName, d.NickNameAr, d.FullNameAr })
        //     .ToListAsync()).AsEnumerable();

        //                    var matchedIds = allDoctors
        //      .SelectMany(d => new[]
        //      {
        //        new { d.Id, Name = NormalizeForFuzzy(d.FullName) },
        //        new { d.Id, Name = NormalizeForFuzzy(d.NickName) },
        //        new { d.Id, Name = NormalizeForFuzzy(d.FullNameAr) },
        //        new { d.Id, Name = NormalizeForFuzzy(d.NickNameAr) }
        //      })
        //      .Where(x => !string.IsNullOrEmpty(x.Name))
        //      .GroupBy(x => x.Id)
        //      .Select(g => new
        //      {
        //          Id = g.Key,
        //          Score = g.Max(x => Fuzz.TokenSetRatio(fuzzyKey, x.Name))
        //      })
        //      .Where(x => x.Score >= 65) // ⭐ 60–70 مناسب للعربي
        //      .OrderByDescending(x => x.Score)
        //      .Select(x => x.Id)
        //      .ToList();


        //                    if (matchedIds.Any())
        //                    {
        //                        doctorsQuery = _doctorRepository.GetAllAsNoTracking().Where(d => d.StatusId == 1 &&
        //                         matchedIds.Contains(d.Id)
        //            && (!input.GenderId.HasValue || d.GenderId == input.GenderId)
        //            && (input.SpecialistId == null || input.SpecialistId == d.SpecialistId
        //                || (d.SpecialistId.HasValue && validSpecIds.Contains(d.SpecialistId.Value)))
        //            && (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
        //                (subSpecFilterIds != null && subSpecFilterIds.Contains(d.Id)))
        //            && (!input.MedicalExaminationTypeId.HasValue ||
        //                (medExamFilterIds != null && medExamFilterIds.Contains(d.Id)))
        //)
        //                            .Select(doc => doc.Id)
        //                            ;
        //                    }
        //                }
        //                var targetDate = input.AvalibleDate?.Date;
        //                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
        //                //var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
        //                //     .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
        //                //     .Select(v => v.DoctorID);
        //                //var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
        //                //    .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
        //                //    .Select(v => v.ClinicID);
        //               // doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
        //                IQueryable<int> availableDoctorIdsQuery = null;
        //                //if (targetDate.HasValue)
        //                //{
        //                //    availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
        //                //                              join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
        //                //                              where d.Id == dayNo
        //                //                                  && wd.HealthEntityDoctor != null
        //                //                              select wd.HealthEntityDoctor.DoctorId;
        //                //}
        //                int? effectiveCityId = input.CityId;
        //                bool hasOverrides = false;
        //                List<int> cityAreaIds = null;
        //                List<int> overrideAreaIds = null;
        //                if (input.AreaId.HasValue)
        //                {
        //                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
        //                        .AnyAsync(o => o.IsActive && o.RequestAreaId == input.AreaId.Value);

        //                    if (hasOverrides)
        //                    {
        //                        var overrideAreasData = await _areaOrderOverride.GetAllAsNoTracking()
        //                            .Where(o => o.IsActive && o.RequestAreaId == input.AreaId.Value)
        //                            .Select(o => new { o.AreaId, o.Rank })
        //                            .ToListAsync();
        //                        overrideAreaIds = overrideAreasData.Select(o => o.AreaId).ToList();

        //                        var areaIds = new List<int> { input.AreaId.Value };
        //                        areaIds.AddRange(overrideAreaIds);
        //                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
        //                            .Where(a => areaIds.Contains(a.Id))
        //                            .Select(a => (int?)a.CityId)
        //                            .FirstOrDefaultAsync();
        //                    }
        //                    else
        //                    {
        //                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
        //                            .Where(a => a.Id == input.AreaId.Value)
        //                            .Select(a => (int?)a.CityId)
        //                            .FirstOrDefaultAsync();

        //                        if (effectiveCityId.HasValue)
        //                        {
        //                            cityAreaIds = await _areaRepository.GetAllAsNoTracking()
        //                                .Where(a => a.CityId == effectiveCityId.Value)
        //                                .Select(a => a.Id)
        //                                .ToListAsync();
        //                        }
        //                    }
        //                }

        //                int? specialAreaId = input.AreaId;
        //                var raw = (input.DoctorName ?? "").Trim();



        //                var query =
        //                    from doctorId in doctorsQuery
        //                    join d in _doctorRepository.GetAllAsNoTracking() on doctorId equals d.Id
        //                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
        //                    where h.HealthEntity.IsApproved == true
        //                          && (
        //                              effectiveCityId == null ||
        //                              (
        //                                  input.AreaId.HasValue
        //                                      ? (
        //                                          hasOverrides
        //                                              ? (h.HealthEntity.AreaId.HasValue && overrideAreaIds != null && overrideAreaIds.Contains(h.HealthEntity.AreaId.Value))
        //                                              : (h.HealthEntity.AreaId.HasValue && cityAreaIds != null && cityAreaIds.Contains(h.HealthEntity.AreaId.Value))
        //                                        )
        //                                      : (
        //                                          (effectiveCityId == 1 || effectiveCityId == 2)
        //                                              ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
        //                                              : h.HealthEntity.CityId == effectiveCityId
        //                                        )
        //                              )
        //                            )
        //                    select new
        //                    {
        //                        d.Id,
        //                        d.FullNameAr,
        //                        d.FullName,
        //                        d.SpecialistId,
        //                        SeniorityOrder = d.SeniorityLevel.SeniorityOrder,
        //                        ClinicId = h.HealthEntity.Id,
        //                        AreaRank = hasOverrides && input.AreaId.HasValue
        //                            ? (_areaOrderOverride.GetAllAsNoTracking()
        //                                   .Where(o => o.IsActive
        //                                            && o.RequestAreaId == input.AreaId.Value
        //                                            && h.HealthEntity.AreaId.HasValue
        //                                            && o.AreaId == h.HealthEntity.AreaId.Value)
        //                                   .Select(o => (int?)o.Rank)
        //                                   .FirstOrDefault() ?? 999)
        //                            : 999
        //                    };

        //                // Will be populated inside the fees-filter block for use in result projection
        //                Dictionary<(int, int), (decimal MinFees, decimal MaxFees)> doctorClinicFeesDict = null;

        //                if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
        //                {
        //                    var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
        //                        .Where(t => !t.Inactive &&
        //                                    t.DoctorWorkingDay != null &&
        //                                    t.DoctorWorkingDay.HealthEntityDoctor != null)
        //                        .GroupBy(t => new
        //                        {
        //                            t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
        //                            t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
        //                        })
        //                        .Select(g => new
        //                        {
        //                            g.Key.DoctorId,
        //                            g.Key.HealthEntityId,
        //                            MinFees = g.Min(t => t.Fees),
        //                            MaxFees = g.Max(t => t.Fees)
        //                        })
        //                        .Where(x =>
        //                       (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
        //                       (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
        //                         )
        //                        .ToListAsync();

        //                    doctorClinicFeesDict = doctorClinicFees
        //                        .ToDictionary(
        //                            x => (x.DoctorId, x.HealthEntityId),
        //                            x => (x.MinFees, x.MaxFees)
        //                        );

        //                    var validPairs = doctorClinicFees
        //                        .Select(x => new { x.DoctorId, x.HealthEntityId })
        //                        .ToList();

        //                    var queryResult = await query.ToListAsync();

        //                    var filteredQuery = from item in queryResult
        //                                        join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
        //                                        select item;

        //                    query = filteredQuery.AsQueryable();
        //                }
        //                bool hasDoctorName = !string.IsNullOrWhiteSpace(input.DoctorName);

        //                var isArabicInput = Regex.IsMatch(raw, @"\p{IsArabic}");

        //                var orderedQuery = hasDoctorName
        //                    ? query
        //                        .OrderByDescending(x =>
        //                            input.SpecialistId.HasValue &&
        //                            x.SpecialistId == input.SpecialistId.Value)
        //                        .ThenBy(x =>
        //                            Math.Abs(
        //                                ((isArabicInput ? x.FullNameAr : x.FullName) ?? "")
        //                                    .Replace(" ", "")
        //                                    .Length
        //                                - searchLen
        //                            )
        //                        )
        //                    : query
        //                        .OrderByDescending(x =>
        //                            input.SpecialistId.HasValue &&
        //                            x.SpecialistId == input.SpecialistId.Value)
        //                        .ThenBy(x => x.SeniorityOrder ?? 999)
        //                        .ThenBy(x => x.AreaRank)
        //                        .ThenBy(x => x.FullName ?? x.FullNameAr);

        //                var totalCount = orderedQuery.Count();

        //                var pagedKeys = orderedQuery
        //                    .Skip(input.SkipCount)
        //                    .Take(input.MaxResultCount)
        //                    .Select(x => new
        //                    {
        //                        x.Id,
        //                        x.ClinicId
        //                    })
        //                    .ToList();

        //                var pagedDoctorIds = pagedKeys.Select(x => x.Id).Distinct().ToList();
        //                var pagedClinicIds = pagedKeys.Select(x => x.ClinicId).Distinct().ToList();
        //                var pagedKeySet = pagedKeys.Select(x => (x.Id, x.ClinicId)).ToHashSet();

        //                var pageDetailsRaw = await (
        //                    from d in _doctorRepository.GetAllAsNoTracking()
        //                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
        //                    where pagedDoctorIds.Contains(d.Id)
        //                          && pagedClinicIds.Contains(h.HealthEntity.Id)
        //                    select new
        //                    {
        //                        d.Id,
        //                        DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
        //                        d.FullNameAr,
        //                        d.FullName,
        //                        d.GenderId,
        //                        d.Image,
        //                        d.SpecialistId,
        //                        d.NickName,
        //                        d.NickNameAr,
        //                        SpecialistName = lang == "en" ? d.Specialist.Name : d.Specialist.NameAr,
        //                        SeniortyLevelName = lang == "en" ? d.SeniorityLevel.Name : d.SeniorityLevel.NameAr,
        //                        ClinicId = h.HealthEntity.Id,
        //                        h.HealthEntity.FixedFee,
        //                        Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
        //                        Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
        //                        Address = h.HealthEntity.Address ?? string.Empty,
        //                        AreaId = h.HealthEntity.AreaId,
        //                        AreaName = lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr,
        //                        CityName = lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr,
        //                        SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
        //                        ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
        //                        ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty
        //                    })
        //                    .ToListAsync();

        //                var pageDetailsByKey = pageDetailsRaw
        //                    .Where(x => pagedKeySet.Contains((x.Id, x.ClinicId)))
        //                    .GroupBy(x => (x.Id, x.ClinicId))
        //                    .ToDictionary(g => g.Key, g => g.First());

        //                var result = pagedKeys
        //                    .Select(k =>
        //                    {
        //                        if (!pageDetailsByKey.TryGetValue((k.Id, k.ClinicId), out var x))
        //                        {
        //                            return null;
        //                        }

        //                        decimal minFees = 0;
        //                        decimal maxFees = 0;
        //                        string nickName;

        //                        if (x.NickName == null || x.NickName == "")
        //                        {
        //                            nickName = lang == "en" ? x.FullName : x.FullNameAr;
        //                        }
        //                        else
        //                        {
        //                            nickName = lang == "en" ? x.NickName : x.NickNameAr;
        //                        }

        //                        if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
        //                        {
        //                            if (doctorClinicFeesDict != null &&
        //                                doctorClinicFeesDict.TryGetValue((x.Id, x.ClinicId), out var feeRange))
        //                            {
        //                                minFees = feeRange.MinFees;
        //                                maxFees = feeRange.MaxFees;
        //                            }
        //                        }

        //                        return new
        //                        {
        //                            x.Id,
        //                            x.ClinicId,
        //                            x.DoctorName,
        //                            x.GenderId,
        //                            x.Image,
        //                            NickName = nickName,
        //                            x.SpecialistId,
        //                            x.SpecialistName,
        //                            x.SeniortyLevelName,
        //                            x.Name,
        //                            x.FixedFee,
        //                            x.Phone,
        //                            x.Address,
        //                            x.AreaId,
        //                            x.AreaName,
        //                            x.CityName,
        //                            x.SubAreaName,
        //                            x.ClinicLatitude,
        //                            x.ClinicLongitude,
        //                            MinFees = minFees,
        //                            MaxFees = maxFees
        //                        };
        //                    })
        //                    .Where(x => x != null)
        //                    .ToList();

        //                var doctorIds = result.Select(x => x.Id).ToList();
        //                //var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
        //                var doctorIdSet = new HashSet<int>(doctorIds);
        //                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
        //                    .Where(m => doctorIdSet.Contains(m.DoctorId) && m.MedicalExaminationType != null)
        //                    .Select(m => new
        //                    {
        //                        m.DoctorId,
        //                        Type = new MedicalExamationTypeDto
        //                        {
        //                            Id = m.MedicalExaminationType.Id,
        //                            Name = m.MedicalExaminationType.Name ?? string.Empty,
        //                            Image = m.MedicalExaminationType.Image ?? string.Empty
        //                        }
        //                    })
        //                    .ToListAsync();
        //                // var specIdSet = new HashSet<int>(specIds);
        //                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
        //                     .Where(ss => doctorIdSet.Contains(ss.DoctorId))
        //                     .Select(ss => new
        //                     {
        //                         DoctorId = ss.DoctorId,
        //                         Sub = new Sub_SpecialistList
        //                         {
        //                             Id = ss.SubSpecialistId,
        //                             Name = lang == "en"
        //                                 ? (ss.SubSpecialist.Name ?? string.Empty)
        //                                 : (ss.SubSpecialist.NameAr ?? string.Empty)
        //                         }
        //                     })
        //                     .ToListAsync();
        //                var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
        //                    .Where(r => doctorIdSet.Contains(r.DoctorId))
        //                    .GroupBy(r => r.DoctorId)
        //                    .Select(g => new
        //                    {
        //                        DoctorId = g.Key,
        //                        AverageRate = g.Average(x => x.Rate),
        //                        RateCount = g.Count()
        //                    })
        //                    .ToListAsync();
        //                var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
        //                    .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null
        //                                 && doctorIdSet.Contains(wd.HealthEntityDoctor.DoctorId))
        //                    .SelectMany(wd => wd.DoctorWorkingDayTimes
        //                        .Where(t => !t.Inactive &&
        //                                    (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
        //                                    (input.FeesTo == null || t.Fees <= input.FeesTo))
        //                        .Select(t => new
        //                        {
        //                            DoctorId = wd.HealthEntityDoctor.DoctorId,
        //                            ClinicId = wd.HealthEntityDoctor.HealthEntityId,
        //                            t.Fees
        //                        }))
        //                    .ToListAsync();
        //                var doctorClinicDayKeys = result
        //     .Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
        //     .ToHashSet();
        //                var doctorWorkingFees = workingDayData
        //                    .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
        //                    .GroupBy(x => (x.DoctorId, x.ClinicId))
        //                    .ToDictionary(g => g.Key, g => new
        //                    {
        //                        MinFee = g.Min(f => f.Fees),
        //                        MaxFee = g.Max(f => f.Fees)
        //                    });

        //                // Batch-fetch all fees for result doctor-clinic pairs to avoid N+1 fallback queries
        //                var batchFeeData = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
        //                    .Where(t => !t.Inactive &&
        //                                t.DoctorWorkingDay != null &&
        //                                t.DoctorWorkingDay.HealthEntityDoctor != null &&
        //                                doctorIdSet.Contains(t.DoctorWorkingDay.HealthEntityDoctor.DoctorId))
        //                    .Select(t => new
        //                    {
        //                        DoctorId = t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
        //                        ClinicId = t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId,
        //                        t.Fees
        //                    })
        //                    .ToListAsync();
        //                var batchFeeDict = batchFeeData
        //                    .GroupBy(x => (x.DoctorId, x.ClinicId))
        //                    .ToDictionary(g => g.Key, g => (Min: g.Min(f => f.Fees), Max: g.Max(f => f.Fees)));

        //                var finalList = result
        //     .Select(item =>
        //     {
        //         var subSpecialists = allSubSpecs
        //              .Where(x => x.DoctorId == item.Id)
        //               .Select(x => x.Sub)
        //             .ToList();
        //         var doctorRate = doctorRatings
        //             .FirstOrDefault(x => x.DoctorId == item.Id);
        //         var clinicFees = workingDayData
        //             .Where(x => x.DoctorId == item.Id && x.ClinicId == item.ClinicId)
        //             .Select(x => x.Fees)
        //             .ToList();
        //         decimal minFee, maxFee;
        //         if (!clinicFees.Any())
        //         {
        //             if (batchFeeDict.TryGetValue((item.Id, item.ClinicId), out var bfr))
        //             {
        //                 minFee = bfr.Min;
        //                 maxFee = bfr.Max;
        //             }
        //             else
        //             {
        //                 minFee = maxFee = 0;
        //             }
        //         }
        //         else
        //         {
        //             minFee = clinicFees.Min();
        //             maxFee = clinicFees.Max();
        //         }
        //         return new DoctorSearchOutputDto
        //         {
        //             DoctorId = item.Id,
        //             GenderID = item.GenderId,
        //             DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
        //             NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
        //             SpecialityId = item.SpecialistId ?? 0,
        //             SpecialistName = item.SpecialistName ?? string.Empty,
        //             SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
        //             ClinicId = item.ClinicId,
        //             Image = BuildDoctorImageUrl(item.Image),
        //             FeesFrom = minFee,
        //             FeesTo = maxFee,
        //             Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
        //             IsFullyBooked = false,
        //             MedicalExamationTypes = allMedTypes
        //             .Where(x => x.DoctorId == item.Id && x.Type != null)
        //             .Select(x => new MedicalExamationTypeDto
        //             {
        //                 Id = x.Type.Id,
        //                 Name = x.Type.Name,
        //                 Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(x.Type.Image)
        //             })
        //             .ToList(),
        //             Sub_SpecialistList = subSpecialists,
        //             SubSpecialistName = subSpecialists
        //                 .Select(x => x.Name ?? string.Empty)
        //                 .ToList(),
        //             clinicDto = new GetDoctorClinicDto
        //             {
        //                 ClinicId = item.ClinicId,
        //                 Name = item.Name ?? string.Empty,
        //                 AreaName = item.AreaName ?? string.Empty,
        //                 Phone = item.Phone?.ToString() ?? string.Empty,
        //                 Address = item.Address ?? string.Empty,
        //                 FixedFee = minFee,
        //                 CityName = item.CityName ?? string.Empty,
        //                 SubAreaName = item.SubAreaName ?? string.Empty,
        //                 ClinicLatitude = item.ClinicLatitude ?? string.Empty,
        //                 ClinicLongitude = item.ClinicLongitude ?? string.Empty
        //             }
        //         };
        //     })
        //     .ToList();
        //                response.Data = new PagedResultDto<DoctorSearchOutputDto>
        //                {
        //                    Items = finalList,
        //                    TotalCount = totalCount
        //                };

        //            }
        //            catch (Exception ex)
        //            {
        //                response.Success = false;
        //                response.Message = ex.Message + " - " + ex.StackTrace;
        //            }
        //            return response;
        //        }

        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(
    DoctorSearchInputDto input, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();

            if (input.SpecialistId == 0) input.SpecialistId = null;
            if (input.CityId == 0) input.CityId = null;
            if (input.AreaId == 0) input.AreaId = null;
            if (input.GenderId == 0) input.GenderId = null;
            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;
            if (input.MedicalExaminationTypeId == 0) input.MedicalExaminationTypeId = null;

            try
            {
                var raw = (input.DoctorName ?? "").Trim();
                var hasDrName = !string.IsNullOrWhiteSpace(raw);
                var isArabic = hasDrName && Regex.IsMatch(raw, @"\p{IsArabic}");
                var searchLen = raw.Replace(" ", "").Length;

                var rawUpper = raw.ToUpper().Replace(" ", "");
                var inputWithE = rawUpper.Replace("I", "E");
                var inputWithI = rawUpper.Replace("E", "I");
                var inputEnStar = raw.ToUpper().Replace(" ", "*");
                var inputEnNoSp = raw.ToUpper().Replace(" ", "");
                // star-form E↔I variants for multi-word literal matching (e.g. "Karem Hany" → "KARIM*HANY")
                var inputWithIStar = raw.ToUpper().Replace("E", "I").Replace(" ", "*");
                var inputWithEStar = raw.ToUpper().Replace("I", "E").Replace(" ", "*");
                // normalize digraphs & sound-alikes, then strip vowels, then dedupe
                // e.g. Yousef/Youseph → YSF, Ghalib/Galib → GLB, Tharwat/Tarwat → TRT
                static string PhoneticSkeleton(string s) =>
                    new System.Text.StringBuilder(
                        s.Replace("PH","F")          // Youseph → Yousef
                         .Replace("DH","D")          // Dhulfiqar → Dulfiqar
                         .Replace("CK","K")          // Jack → Jak
                         .Replace("GH","G")          // Ghalib → Galib
                         .Replace("TH","T")          // Tharwat → Tarwat
                         .Replace("SH","S")          // Sherin → Serin
                         .Replace("KH","K")          // Khaled → Kaled skeleton
                         .Replace("WH","W")          // rare
                         .Replace("Q","K")           // Qassem → Kassem, Qasim → Kasim
                         .Replace("C","K")           // Carine → Karine
                         .Replace("X","KS")          // rare
                         .Replace("V","B")           // Arabic has no V
                         .Replace("A","").Replace("E","").Replace("I","")
                         .Replace("O","").Replace("U","").Replace("Y","")
                    )
                    .ToString()
                    // dedupe consecutive identical letters: MM→M, SS→S
                    is var raw2 ? string.Concat(raw2.Where((c, i) => i == 0 || raw2[i - 1] != c)) : "";

                var inputNoVowels        = PhoneticSkeleton(rawUpper);
                var inputNoVowelsDeduped = inputNoVowels; // already deduped inside PhoneticSkeleton
                // phonetic: ≥3 chars → full match; ==2 chars → only match longer doc skeletons (avoids SF=Safaa short match)
                var usePhonetic  = inputNoVowelsDeduped.Length >= 3;  // disabled below for multi-word
                var usePhonetic2 = inputNoVowelsDeduped.Length == 2; // Seif(SF)→Saiefeldein(SFLDN) but not Safaa(SF)
                // keep-A variant: strips E/I/O/U/Y but keeps A so Hessin(HSN) ≠ Hassan(HASN)
                static string PhoneticSkeletonKeepA(string s) =>
                    new System.Text.StringBuilder(
                        s.Replace("PH","F").Replace("DH","D").Replace("CK","K")
                         .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                         .Replace("KH","K").Replace("WH","W")
                         .Replace("Q","K").Replace("C","K").Replace("X","KS").Replace("V","B")
                         .Replace("E","").Replace("I","").Replace("O","").Replace("U","")
                         // Y intentionally kept: it's a consonant at word-start (Youhana, Yasser)
                    )
                    .ToString()
                    is var raw3 ? string.Concat(raw3.Where((c, i) => i == 0 || raw3[i - 1] != c)) : "";
                var inputSkelKeepA   = PhoneticSkeletonKeepA(rawUpper);
                // disable ALL phonetic for multi-word inputs: "aya yasser" concatenated gives AASR which over-matches
                var isMultiWord      = raw.Contains(' ');
                if (isMultiWord) { usePhonetic = false; usePhonetic2 = false; }
                // disable keepA when usePhonetic2 is active: "saif"→SAF(keepA) over-matches Safaa/Shafik;
                // usePhonetic2 already handles this case via single-word NickName guard
                var usePhoneticKeepA = !isMultiWord && !usePhonetic2 && inputSkelKeepA.Length >= 3;
                // per-word phonetic skeleton for multi-word inputs (keepA, * preserved as word separator)
                // e.g. "aya yaser" → "A*ASR", "aya yasser" → "A*ASR" — same skeleton, so both match
                var inputMultiWordSkel = isMultiWord
                    ? string.Join("*", raw.ToUpper().Split(' ')
                        .Select(w => {
                            var s2 = w.Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                       .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                       .Replace("KH","K").Replace("WH","W")
                                       .Replace("Q","K").Replace("C","K").Replace("V","B")
                                       .Replace("E","").Replace("I","").Replace("O","").Replace("U","");
                            return string.Concat(s2.Where((c, i) => i == 0 || s2[i-1] != c));
                        })
                        .Where(w => w.Length > 0))
                    : "";
                var usePhoneticMultiWord = isMultiWord && inputMultiWordSkel.Length >= 3;
                // terminal vowel substitution: Hani/Hane → also search HANY; Hany → also search HANI
                var rawUpperTerminalY = rawUpper.Length > 1 && (rawUpper.EndsWith("I") || rawUpper.EndsWith("E"))
                    ? rawUpper[..^1] + "Y" : "";
                var useTerminalY = rawUpperTerminalY.Length > 0;
                var rawUpperTerminalI = rawUpper.Length > 1 && rawUpper.EndsWith("Y")
                    ? rawUpper[..^1] + "I" : "";
                var useTerminalI = rawUpperTerminalI.Length > 0;

                string ArNorm(string s) => (s ?? "")
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه")
                    .Replace("ؤ", "و").Replace("ئ", "ي");

                var inputArStar = ArNorm(raw).Replace(" ", "*");
                var inputArNoSp = ArNorm(raw).Replace(" ", "");
                var cleanedName = NormalizeName(raw);
                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);

                List<int> validSpecIds = new();
                if (input.SpecialistId.HasValue)
                {
                    validSpecIds = await _related_SpecRepository.GetAllAsNoTracking()
                        .Where(rs => rs.MainSpecID == input.SpecialistId.Value
                                  || rs.RelatedSpecID == input.SpecialistId.Value)
                        .Select(rs => rs.RelatedSpecID)
                        .Distinct()
                        .ToListAsync();

                    validSpecIds.Add(input.SpecialistId.Value);
                }

                int? effectiveCityId = input.CityId;
                bool hasOverrides = false;
                var requestAreaId = input.AreaId ?? 0;
                List<int> cityAreaIds = new();
                List<int> overrideAreaIds = new();

                if (input.AreaId.HasValue)
                {
                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
                        .AnyAsync(o => o.IsActive && o.RequestAreaId == requestAreaId);

                    if (hasOverrides)
                    {
                        overrideAreaIds = await _areaOrderOverride.GetAllAsNoTracking()
                            .Where(o => o.IsActive && o.RequestAreaId == requestAreaId)
                            .Select(o => o.AreaId)
                            .ToListAsync();

                        var areaIds = new List<int> { requestAreaId };
                        areaIds.AddRange(overrideAreaIds);

                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => areaIds.Contains(a.Id))
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();
                    }
                    else
                    {
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => a.Id == requestAreaId)
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();

                        if (effectiveCityId.HasValue)
                        {
                            cityAreaIds = await _areaRepository.GetAllAsNoTracking()
                                .Where(a => a.CityId == effectiveCityId.Value)
                                .Select(a => a.Id)
                                .ToListAsync();
                        }
                    }
                }

                var targetDate = input.AvalibleDate?.Date;
                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;

                var vacDocIdsQ = _doctorVacationsRepository.GetAllAsNoTracking()
                    .Where(v => v.FromDate <= targetDate
                             && v.ToDate >= targetDate
                             && v.ClinicID == null)
                    .Select(v => v.DoctorID);

                IQueryable<int> availDrIdsQ = null;
                if (targetDate.HasValue)
                {
                    availDrIdsQ =
                        from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
                        join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
                        where d.Id == dayNo && wd.HealthEntityDoctor != null
                        select wd.HealthEntityDoctor.DoctorId;
                }

                var hasFeesFilter = input.FeesFrom.HasValue || input.FeesTo.HasValue;

                var feeAggQ = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                    .Where(t => !t.Inactive
                             && t.DoctorWorkingDay != null
                             && t.DoctorWorkingDay.HealthEntityDoctor != null
                             && EF.Property<int?>(t.DoctorWorkingDay.HealthEntityDoctor, nameof(HealthEntityDoctor.DoctorId)).HasValue
                             && EF.Property<int?>(t.DoctorWorkingDay.HealthEntityDoctor, nameof(HealthEntityDoctor.HealthEntityId)).HasValue)
                    .GroupBy(t => new
                    {
                        DoctorId = EF.Property<int?>(t.DoctorWorkingDay.HealthEntityDoctor, nameof(HealthEntityDoctor.DoctorId)) ?? 0,
                        ClinicId = EF.Property<int?>(t.DoctorWorkingDay.HealthEntityDoctor, nameof(HealthEntityDoctor.HealthEntityId)) ?? 0
                    })
                    .Select(g => new
                    {
                        g.Key.DoctorId,
                        g.Key.ClinicId,
                        MinFee = g.Min(t => (decimal?)t.Fees) ?? 0m,
                        MaxFee = g.Max(t => (decimal?)t.Fees) ?? 0m
                    });

                if (input.FeesFrom.HasValue)
                {
                    feeAggQ = feeAggQ.Where(x => x.MinFee >= input.FeesFrom.Value);
                }

                if (input.FeesTo.HasValue)
                {
                    feeAggQ = feeAggQ.Where(x => x.MaxFee <= input.FeesTo.Value);
                }

                var mainQ =
                    from doc in _doctorRepository.GetAllAsNoTracking()
                    from h in _healthEntityDoctorRepository.GetAllAsNoTracking()
                    where
                        EF.Property<int?>(h, nameof(HealthEntityDoctor.DoctorId)) == doc.Id
                        && EF.Property<int?>(h, nameof(HealthEntityDoctor.HealthEntityId)).HasValue
                        && doc.StatusId == 1 
                        && h.HealthEntity.HealthEntityTypeId == 1
                        && (!hasDrName || (
                            hasToken ? (
                                ((doc.FullNameArNormalizedAll ?? "")
                                    .ToUpper().Replace(" ", "*").Replace(" ", "").Trim()
                                    .StartsWith(inputEnStar))
                                || (doc.FullName ?? "").ToUpper().Replace(" ", "").StartsWith(inputWithE)
                                || (doc.FullName ?? "").ToUpper().Replace(" ", "").StartsWith(inputWithI)
                                || (usePhoneticKeepA && (doc.FullName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                    .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                    .Replace("KH","K").Replace("WH","W")
                                    .Replace("Q","K").Replace("C","K").Replace("V","B")
                                    .Replace("E","").Replace("I","")
                                    .Replace("O","").Replace("U","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                    .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                    .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                    .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(inputSkelKeepA))
                                || (usePhoneticKeepA && (doc.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                    .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                    .Replace("KH","K").Replace("WH","W")
                                    .Replace("Q","K").Replace("C","K").Replace("V","B")
                                    .Replace("E","").Replace("I","")
                                    .Replace("O","").Replace("U","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                    .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                    .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                    .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(inputSkelKeepA))
                                || (usePhonetic2 && !(doc.NickName ?? "").Contains(" ")
                                    && (doc.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                        .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                        .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                        .Replace("KH","K").Replace("WH","W")
                                        .Replace("Q","K").Replace("C","K").Replace("V","B")
                                        .Replace("A","").Replace("E","").Replace("I","")
                                        .Replace("O","").Replace("U","").Replace("Y","")
                                        .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                        .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                        .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                        .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                        .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                        .StartsWith(inputNoVowelsDeduped)
                                    && (doc.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                        .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                        .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                        .Replace("KH","K").Replace("WH","W")
                                        .Replace("Q","K").Replace("C","K").Replace("V","B")
                                        .Replace("A","").Replace("E","").Replace("I","")
                                        .Replace("O","").Replace("U","").Replace("Y","")
                                        .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                        .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                        .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                        .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                        .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                        .Length > 2)
                                || (doc.NickName ?? "").ToUpper().Replace(" ", "*").Replace(" ", "").Trim()
                                    .StartsWith(inputEnStar)
                                || (doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputWithIStar)
                                || (doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputWithEStar)
                                || (doc.FullName ?? "").ToUpper().StartsWith(inputWithIStar)
                                || (doc.FullName ?? "").ToUpper().StartsWith(inputWithEStar)
                                || (usePhoneticMultiWord && (doc.FullName ?? "").ToUpper()
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                    .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                    .Replace("KH","K").Replace("WH","W")
                                    .Replace("Q","K").Replace("C","K").Replace("V","B")
                                    .Replace("E","").Replace("I","").Replace("O","").Replace("U","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                    .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                    .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                    .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(inputMultiWordSkel))
                                || (usePhoneticMultiWord && (doc.NickName ?? "").ToUpper().Replace(" ","*")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                    .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                    .Replace("KH","K").Replace("WH","W")
                                    .Replace("Q","K").Replace("C","K").Replace("V","B")
                                    .Replace("E","").Replace("I","").Replace("O","").Replace("U","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                    .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                    .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                    .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(inputMultiWordSkel))
                                || doc.FullName == cleanedName
                                || doc.FullName.StartsWith(cleanedName)
                                || doc.FullName.Replace(" ", "") == cleanedName
                                || doc.NickName.StartsWith(cleanedName)
                                || doc.NickName == cleanedName
                                || doc.NickName.StartsWith(inputEnStar)
                                || doc.NickName.StartsWith(raw)
                                || doc.NickName == raw
                                || (useTerminalY && (doc.NickName ?? "").ToUpper().StartsWith(rawUpperTerminalY))
                                || (useTerminalY && (doc.FullName ?? "").ToUpper().Replace("*","").Replace(" ","").StartsWith(rawUpperTerminalY))
                                || (useTerminalI && (doc.NickName ?? "").ToUpper().StartsWith(rawUpperTerminalI))
                                || (useTerminalI && (doc.FullName ?? "").ToUpper().Replace("*","").Replace(" ","").StartsWith(rawUpperTerminalI))
                                || (doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*").Replace(" ", "").Trim()
                                    .StartsWith(inputArStar)
                                || doc.FullNameAr == cleanedName
                                || doc.FullNameAr.StartsWith(cleanedName)
                                || doc.FullNameAr.Replace(" ", "") == cleanedName
                                || doc.NickNameAr.StartsWith(cleanedName)
                                || doc.NickNameAr == cleanedName
                                || doc.NickNameAr.StartsWith(inputArStar)
                                || doc.NickNameAr.StartsWith(raw)
                                || doc.NickNameAr == raw
                                || (doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*").Replace(" ", "").Trim()
                                    .StartsWith(inputArStar)
                                // no-space compare: handles "عبد الحميد" (2 words) matching "عبدالحميد*شمس الدين" (DB format)
                                || (doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace("*", "").Replace(" ", "")
                                    .StartsWith(inputArNoSp)
                                || (doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace("*", "").Replace(" ", "")
                                    .StartsWith(inputArNoSp)
                            ) : (
                                (doc.FullName ?? "").ToUpper().Replace(" ", "").StartsWith(inputEnNoSp)
                                || (doc.NickName ?? "").ToUpper().Replace(" ", "").StartsWith(inputEnNoSp)
                                || (useTerminalY && (doc.NickName ?? "").ToUpper().StartsWith(rawUpperTerminalY))
                                || (useTerminalY && (doc.FullName ?? "").ToUpper().Replace("*","").Replace(" ","").StartsWith(rawUpperTerminalY))
                                || (useTerminalI && (doc.NickName ?? "").ToUpper().StartsWith(rawUpperTerminalI))
                                || (useTerminalI && (doc.FullName ?? "").ToUpper().Replace("*","").Replace(" ","").StartsWith(rawUpperTerminalI))
                                || (usePhoneticKeepA && (doc.FullName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                    .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                    .Replace("KH","K").Replace("WH","W")
                                    .Replace("Q","K").Replace("C","K").Replace("V","B")
                                    .Replace("E","").Replace("I","")
                                    .Replace("O","").Replace("U","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                    .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                    .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                    .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(inputSkelKeepA))
                                || (usePhoneticKeepA && (doc.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                    .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                    .Replace("KH","K").Replace("WH","W")
                                    .Replace("Q","K").Replace("C","K").Replace("V","B")
                                    .Replace("E","").Replace("I","")
                                    .Replace("O","").Replace("U","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                    .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                    .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                    .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(inputSkelKeepA))
                                || (usePhonetic2 && !(doc.NickName ?? "").Contains(" ")
                                    && (doc.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                        .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                        .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                        .Replace("KH","K").Replace("WH","W")
                                        .Replace("Q","K").Replace("C","K").Replace("V","B")
                                        .Replace("A","").Replace("E","").Replace("I","")
                                        .Replace("O","").Replace("U","").Replace("Y","")
                                        .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                        .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                        .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                        .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                        .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                        .StartsWith(inputNoVowelsDeduped)
                                    && (doc.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                        .Replace("PH","F").Replace("DH","D").Replace("CK","K")
                                        .Replace("GH","G").Replace("TH","T").Replace("SH","S")
                                        .Replace("KH","K").Replace("WH","W")
                                        .Replace("Q","K").Replace("C","K").Replace("V","B")
                                        .Replace("A","").Replace("E","").Replace("I","")
                                        .Replace("O","").Replace("U","").Replace("Y","")
                                        .Replace("BB","B").Replace("CC","C").Replace("DD","D")
                                        .Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                        .Replace("KK","K").Replace("LL","L").Replace("MM","M")
                                        .Replace("NN","N").Replace("PP","P").Replace("RR","R")
                                        .Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                        .Length > 2)
                                || (doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "").Replace("*", "")
                                    .StartsWith(inputArNoSp)
                                || doc.FullNameAr == cleanedName
                                || doc.FullNameAr.StartsWith(cleanedName)
                                || doc.NickNameAr.StartsWith(cleanedName)
                                || doc.NickNameAr == cleanedName
                                || doc.NickNameAr.StartsWith(inputArStar)
                                || doc.NickNameAr.StartsWith(raw)
                                || doc.NickNameAr == raw
                                || (doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*").Replace(" ", "").Trim()
                                    .StartsWith(inputArStar)
                            )
                        ))
                        && !vacDocIdsQ.Contains(doc.Id)
                        && !_doctorVacationsRepository.GetAllAsNoTracking()
                            .Any(v => v.ClinicID == (EF.Property<int?>(h, nameof(HealthEntityDoctor.HealthEntityId)) ?? 0)
                                   && v.FromDate <= targetDate
                                   && v.ToDate >= targetDate)
                        && (!targetDate.HasValue
                            || (availDrIdsQ != null && availDrIdsQ.Contains(doc.Id)))
                        && (!input.GenderId.HasValue
                            || EF.Property<int?>(doc, nameof(Doctor.GenderId)) == input.GenderId)
                        && (input.SpecialistId == null
                            || doc.SpecialistId == input.SpecialistId
                            || _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                .Any(s => s.DoctorId == doc.Id
                                       && validSpecIds.Contains(s.SubSpecialistId)))
                        && (input.SubSpecialistId == null
                            || !input.SubSpecialistId.Any()
                            || _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                .Any(s => s.DoctorId == doc.Id
                                       && input.SubSpecialistId.Contains(s.SubSpecialistId)))
                        && (!input.MedicalExaminationTypeId.HasValue
                            || _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                                .Any(m => m.DoctorId == doc.Id
                                       && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId
                                       && m.DoctorWorkingDays.Any(wd =>
                                           wd.DoctorMedicalExaminationTypeId == m.Id
                                           && wd.DoctorWorkingDayTimes.Any())))
                        && (effectiveCityId == null || (
                                (effectiveCityId == 1 || effectiveCityId == 2)
                                    ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
                                    : h.HealthEntity.CityId == effectiveCityId
                            ))
                    select new
                    {
                        doc.Id,
                        DoctorName = lang == "en"
                            ? ((doc.FullName == null || doc.FullName == "") ? null : doc.FullName)
                            : ((doc.FullNameAr == null || doc.FullNameAr == "") ? null : doc.FullNameAr),
                        FullName = (doc.FullName == null || doc.FullName == "") ? null : doc.FullName,
                        FullNameAr = (doc.FullNameAr == null || doc.FullNameAr == "") ? null : doc.FullNameAr,
                        NickName = (doc.NickName == null || doc.NickName == "") ? null : doc.NickName,
                        NickNameAr = (doc.NickNameAr == null || doc.NickNameAr == "") ? null : doc.NickNameAr,
                        GenderId = EF.Property<int?>(doc, nameof(Doctor.GenderId)) ?? 0,
                        Image = (doc.Image == null || doc.Image == "") ? null : doc.Image,
                        doc.SpecialistId,
                        SeniorityOrder = doc.SeniorityLevel != null
                            ? (int?)doc.SeniorityLevel.SeniorityOrder
                            : null,
                        SpecialistName = lang == "en"
                            ? (doc.Specialist != null
                                ? ((doc.Specialist.Name == null || doc.Specialist.Name == "") ? null : doc.Specialist.Name)
                                : null)
                            : (doc.Specialist != null
                                ? ((doc.Specialist.NameAr == null || doc.Specialist.NameAr == "") ? null : doc.Specialist.NameAr)
                                : null),
                        SeniortyLvlName = lang == "en"
                            ? (doc.SeniorityLevel != null
                                ? ((doc.SeniorityLevel.Name == null || doc.SeniorityLevel.Name == "") ? null : doc.SeniorityLevel.Name)
                                : null)
                            : (doc.SeniorityLevel != null
                                ? ((doc.SeniorityLevel.NameAr == null || doc.SeniorityLevel.NameAr == "") ? null : doc.SeniorityLevel.NameAr)
                                : null),
                        ClinicId = EF.Property<int?>(h, nameof(HealthEntityDoctor.HealthEntityId)) ?? 0,
                        ClinicName = lang == "en"
                            ? ((h.HealthEntity.Name == null || h.HealthEntity.Name == "") ? null : h.HealthEntity.Name)
                            : ((h.HealthEntity.NameAr == null || h.HealthEntity.NameAr == "") ? null : h.HealthEntity.NameAr),
                        Phone = h.HealthEntity.HealthEntityPhones
                            .Select(p => p.Phone)
                            .Select(p => (p == null || p == "") ? null : p)
                            .FirstOrDefault(),
                        Address = (h.HealthEntity.Address == null || h.HealthEntity.Address == "")
                            ? null
                            : h.HealthEntity.Address,
                        AreaId = h.HealthEntity.AreaId,
                        AreaName = lang == "en"
                            ? (h.HealthEntity.Area != null
                                ? ((h.HealthEntity.Area.Name == null || h.HealthEntity.Area.Name == "") ? null : h.HealthEntity.Area.Name)
                                : null)
                            : (h.HealthEntity.Area != null
                                ? ((h.HealthEntity.Area.NameAr == null || h.HealthEntity.Area.NameAr == "") ? null : h.HealthEntity.Area.NameAr)
                                : null),
                        CityName = lang == "en"
                            ? (h.HealthEntity.City != null
                                ? ((h.HealthEntity.City.Name == null || h.HealthEntity.City.Name == "") ? null : h.HealthEntity.City.Name)
                                : null)
                            : (h.HealthEntity.City != null
                                ? ((h.HealthEntity.City.NameAr == null || h.HealthEntity.City.NameAr == "") ? null : h.HealthEntity.City.NameAr)
                                : null),
                        SubAreaName = h.HealthEntity.SubArea != null
                            ? (lang == "en"
                                ? ((h.HealthEntity.SubArea.NameEn == null || h.HealthEntity.SubArea.NameEn == "") ? null : h.HealthEntity.SubArea.NameEn)
                                : ((h.HealthEntity.SubArea.NameAr == null || h.HealthEntity.SubArea.NameAr == "") ? null : h.HealthEntity.SubArea.NameAr))
                            : null,
                        ClinicLat = (h.HealthEntity.Latitude == null || h.HealthEntity.Latitude == "")
                            ? null
                            : h.HealthEntity.Latitude,
                        ClinicLng = (h.HealthEntity.Longitude == null || h.HealthEntity.Longitude == "")
                            ? null
                            : h.HealthEntity.Longitude,
                        AreaRank = hasOverrides
                            ? (_areaOrderOverride.GetAllAsNoTracking()
                                .Where(o => o.IsActive
                                         && o.RequestAreaId == requestAreaId
                                         && h.HealthEntity.AreaId.HasValue
                                         && o.AreaId == (h.HealthEntity.AreaId ?? 0))
                                .Select(o => (int?)o.Rank)
                                .FirstOrDefault() ?? 999)
                            : 999
                    };

                if (mainQ == null)
                {
                    response.Data = new PagedResultDto<DoctorSearchOutputDto>
                    {
                        Items = new List<DoctorSearchOutputDto>(),
                        TotalCount = 0
                    };
                    return response;
                }

                   
                var  filteredQ =
                        from item in mainQ
                        join fee in feeAggQ
                            on new { DoctorId = item.Id, item.ClinicId }
                            equals new { fee.DoctorId, fee.ClinicId }
                        select new
                        {
                            item.Id,
                            item.DoctorName,
                            item.FullName,
                            item.FullNameAr,
                            item.NickName,
                            item.NickNameAr,
                            item.GenderId,
                            item.Image,
                            item.SpecialistId,
                            item.SeniorityOrder,
                            item.SpecialistName,
                            item.SeniortyLvlName,
                            item.ClinicId,
                            item.ClinicName,
                            item.Phone,
                            item.Address,
                            item.AreaId,
                            item.AreaName,
                            item.CityName,
                            item.SubAreaName,
                            item.ClinicLat,
                            item.ClinicLng,
                            item.AreaRank,
                            MinFee = (decimal?)fee.MinFee ?? 0m,
                            MaxFee = (decimal?)fee.MaxFee ?? 0m,
                            HasFeeMatch = true
                        };


                var specialistIdFilter = input.SpecialistId;

                var orderedQ = hasDrName
                    ? filteredQ
                        .OrderByDescending(x =>
                            specialistIdFilter.HasValue && x.SpecialistId == specialistIdFilter)
                        .ThenByDescending(x =>
                            isArabic
                                ? (((x.FullNameAr ?? "").Replace("*", " ").StartsWith(raw))
                                   || ((x.NickNameAr ?? "").Replace("*", " ").StartsWith(raw)))
                                : (((x.FullName ?? "").Replace("*", " ").ToUpper().StartsWith(rawUpper))
                                   || ((x.NickName ?? "").Replace("*", " ").ToUpper().StartsWith(rawUpper))))
                        .ThenByDescending(x => !isArabic && (usePhoneticKeepA || usePhonetic2) && (
                                ((x.FullName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K").Replace("GH","G").Replace("TH","T")
                                    .Replace("SH","S").Replace("KH","K").Replace("WH","W").Replace("Q","K").Replace("C","K")
                                    .Replace("V","B").Replace("E","").Replace("I","").Replace("O","").Replace("U","").Replace("Y","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D").Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M").Replace("NN","N").Replace("PP","P")
                                    .Replace("RR","R").Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(usePhoneticKeepA ? inputSkelKeepA : inputNoVowelsDeduped)
                                    && (!usePhonetic2 || (x.FullName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                        .Replace("PH","F").Replace("DH","D").Replace("CK","K").Replace("GH","G").Replace("TH","T")
                                        .Replace("SH","S").Replace("KH","K").Replace("WH","W").Replace("Q","K").Replace("C","K")
                                        .Replace("V","B").Replace("A","").Replace("E","").Replace("I","").Replace("O","").Replace("U","").Replace("Y","")
                                        .Replace("BB","B").Replace("CC","C").Replace("DD","D").Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                        .Replace("KK","K").Replace("LL","L").Replace("MM","M").Replace("NN","N").Replace("PP","P")
                                        .Replace("RR","R").Replace("SS","S").Replace("TT","T").Replace("ZZ","Z").Length > 2))
                                || ((x.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                    .Replace("PH","F").Replace("DH","D").Replace("CK","K").Replace("GH","G").Replace("TH","T")
                                    .Replace("SH","S").Replace("KH","K").Replace("WH","W").Replace("Q","K").Replace("C","K")
                                    .Replace("V","B").Replace("E","").Replace("I","").Replace("O","").Replace("U","").Replace("Y","")
                                    .Replace("BB","B").Replace("CC","C").Replace("DD","D").Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                    .Replace("KK","K").Replace("LL","L").Replace("MM","M").Replace("NN","N").Replace("PP","P")
                                    .Replace("RR","R").Replace("SS","S").Replace("TT","T").Replace("ZZ","Z")
                                    .StartsWith(usePhoneticKeepA ? inputSkelKeepA : inputNoVowelsDeduped)
                                    && (!usePhonetic2 || (x.NickName ?? "").ToUpper().Replace("*","").Replace(" ","")
                                        .Replace("PH","F").Replace("DH","D").Replace("CK","K").Replace("GH","G").Replace("TH","T")
                                        .Replace("SH","S").Replace("KH","K").Replace("WH","W").Replace("Q","K").Replace("C","K")
                                        .Replace("V","B").Replace("A","").Replace("E","").Replace("I","").Replace("O","").Replace("U","").Replace("Y","")
                                        .Replace("BB","B").Replace("CC","C").Replace("DD","D").Replace("FF","F").Replace("GG","G").Replace("HH","H")
                                        .Replace("KK","K").Replace("LL","L").Replace("MM","M").Replace("NN","N").Replace("PP","P")
                                        .Replace("RR","R").Replace("SS","S").Replace("TT","T").Replace("ZZ","Z").Length > 2))))
                        .ThenByDescending(x =>
                            isArabic
                                ? (((x.FullNameAr ?? "").ToUpper().Contains("*" + raw))
                                   || ((x.NickNameAr ?? "").ToUpper().Contains("*" + raw)))
                                : (((x.FullName ?? "").ToUpper().Contains("*" + rawUpper))
                                   || ((x.NickName ?? "").ToUpper().Contains("*" + rawUpper))))
                        .ThenBy(x =>
                            Math.Abs(
                                ((isArabic ? x.FullNameAr : x.FullName) ?? "")
                                    .Replace(" ", "").Length - searchLen))
                        .ThenBy(x => x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                    : filteredQ
                        .OrderByDescending(x =>
                            specialistIdFilter.HasValue && x.SpecialistId == specialistIdFilter)
                        .ThenBy(x => x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                        .ThenBy(x => x.AreaId ?? 0)
                        .ThenBy(x => x.DoctorName ?? x.FullName ?? x.FullNameAr);

                var page = await orderedQ
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .ToListAsync();

                var totalCount =  page.Count();


                if (!page.Any())
                {
                    response.Data = new PagedResultDto<DoctorSearchOutputDto>
                    {
                        Items = new List<DoctorSearchOutputDto>(),
                        TotalCount = totalCount
                    };
                    return response;
                }

                var drIds = page.Select(x => x.Id).Distinct().ToList();
                var drIdSet = drIds.ToHashSet();
                var clinicIds = page.Select(x => x.ClinicId).Distinct().ToList();

                var ratings = await _docRateRepository.GetAllAsNoTracking()
                    .Where(r => drIdSet.Contains(r.DoctorId))
                    .GroupBy(r => r.DoctorId)
                    .Select(g => new
                    {
                        DoctorId = g.Key,
                        Avg = g.Average(x => x.Rate)
                    })
                    .ToListAsync();

                var subSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Where(ss => drIdSet.Contains(ss.DoctorId))
                    .Select(ss => new
                    {
                        ss.DoctorId,
                        Sub = new Sub_SpecialistList
                        {
                            Id = ss.SubSpecialistId,
                            Name = lang == "en"
                                ? (ss.SubSpecialist.Name ?? "")
                                : (ss.SubSpecialist.NameAr ?? "")
                        }
                    })
                    .ToListAsync();

                var medTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Where(m => drIdSet.Contains(m.DoctorId)
                        && m.MedicalExaminationType != null
                        && m.DoctorWorkingDays.Any(wd =>
                            wd.DoctorMedicalExaminationTypeId == m.Id
                            && wd.DoctorWorkingDayTimes.Any()))
                    .Select(m => new
                    {
                        m.DoctorId,
                        Type = new MedicalExamationTypeDto
                        {
                            Id = m.MedicalExaminationType.Id,
                            Name = m.MedicalExaminationType.Name ?? "",
                            Image = m.MedicalExaminationType.Image ?? ""
                        }
                    })
                    .ToListAsync();

                var fees = await _doctorWorkingDayRepository.GetAllAsNoTracking()
                    .Where(wd => wd.DayId == dayNo
                              && wd.HealthEntityDoctor != null
                              && EF.Property<int?>(wd.HealthEntityDoctor, nameof(HealthEntityDoctor.DoctorId)).HasValue
                              && EF.Property<int?>(wd.HealthEntityDoctor, nameof(HealthEntityDoctor.HealthEntityId)).HasValue
                              && drIdSet.Contains(EF.Property<int?>(wd.HealthEntityDoctor, nameof(HealthEntityDoctor.DoctorId)) ?? 0)
                              && clinicIds.Contains(EF.Property<int?>(wd.HealthEntityDoctor, nameof(HealthEntityDoctor.HealthEntityId)) ?? 0))
                    .SelectMany(wd => wd.DoctorWorkingDayTimes
                        .Where(t => !t.Inactive
                                 && (input.FeesFrom == null || t.Fees >= input.FeesFrom)
                                 && (input.FeesTo == null || t.Fees <= input.FeesTo))
                        .Select(t => new
                        {
                            DoctorId = EF.Property<int?>(wd.HealthEntityDoctor, nameof(HealthEntityDoctor.DoctorId)) ?? 0,
                            ClinicId = EF.Property<int?>(wd.HealthEntityDoctor, nameof(HealthEntityDoctor.HealthEntityId)) ?? 0,
                            t.Fees
                        }))
                    .ToListAsync();

                var ratingsMap = ratings.ToDictionary(x => x.DoctorId);
                var subSpecsMap = subSpecs.ToLookup(x => x.DoctorId);
                var medTypesMap = medTypes.ToLookup(x => x.DoctorId);
                var feesMap = fees
                    .GroupBy(x => (x.DoctorId, x.ClinicId))
                    .ToDictionary(
                        g => g.Key,
                        g => (Min: g.Min(f => f.Fees), Max: g.Max(f => f.Fees)));

                var finalList = page.Select(item =>
                {
                    var drId = item.Id;
                    var clinicId = item.ClinicId;
                    var key = (drId, clinicId);

                    decimal minFee = item.MinFee;
                    decimal maxFee = item.MaxFee;

                    if (feesMap.TryGetValue(key, out var workingFees))
                    {
                        minFee = workingFees.Min;
                        maxFee = workingFees.Max;
                    }

                    var allSubSpecs = subSpecsMap[drId].Select(x => x.Sub).ToList();
                    List<Sub_SpecialistList> subSpecs;
                    if (input.SubSpecialistId != null && input.SubSpecialistId.Any())
                    {
                        var selected = allSubSpecs.Where(x => input.SubSpecialistId.Contains(x.Id)).ToList();
                        var others   = allSubSpecs.Where(x => !input.SubSpecialistId.Contains(x.Id)).Take(1).ToList();
                        subSpecs = selected.Concat(others).ToList();
                    }
                    else
                    {
                        subSpecs = allSubSpecs;
                    }

                    var nickNameRaw = lang == "en" ? item.NickName : item.NickNameAr;
                    var fullNameRaw = lang == "en" ? item.FullName : item.FullNameAr;
                    var nickName = string.IsNullOrEmpty(nickNameRaw) ? fullNameRaw : nickNameRaw;

                    return new DoctorSearchOutputDto
                    {
                        DoctorId = drId,
                        GenderID = item.GenderId,
                        DoctorName = (item.DoctorName ?? "").Replace("*", " "),
                        NickName = (nickName ?? "").Replace("*", " "),
                        SpecialityId = item.SpecialistId ?? 0,
                        SpecialistName = item.SpecialistName ?? "",
                        SeniortyLevelName = item.SeniortyLvlName ?? "",
                        ClinicId = clinicId,
                        Image = BuildDoctorImageUrl(item.Image),
                        FeesFrom = minFee,
                        FeesTo = maxFee,
                        Rate = ratingsMap.TryGetValue(drId, out var r)
                            ? Convert.ToDecimal(r.Avg)
                            : Convert.ToDecimal(8.0),
                        IsFullyBooked = false,
                        MedicalExamationTypes = medTypesMap[drId]
                            .Select(x => new MedicalExamationTypeDto
                            {
                                Id = x.Type.Id,
                                Name = x.Type.Name,
                                Image = SalamTech.BLL.Extensions.ImagePathHelper
                                    .ToBlobImageUrl(x.Type.Image)
                            })
                            .ToList(),
                        Sub_SpecialistList = subSpecs,
                        SubSpecialistName = subSpecs
                            .Select(x => x.Name ?? "")
                            .ToList(),
                        clinicDto = new GetDoctorClinicDto
                        {
                            ClinicId = clinicId,
                            Name = item.ClinicName ?? "",
                            AreaName = item.AreaName ?? "",
                            Phone = item.Phone ?? "",
                            Address = item.Address ?? "",
                            FixedFee = minFee,
                            CityName = item.CityName ?? "",
                            SubAreaName = item.SubAreaName ?? "",
                            ClinicLatitude = item.ClinicLat ?? "",
                            ClinicLongitude = item.ClinicLng ?? ""
                        }
                    };
                }).ToList();

                var userTypeId = await GetCurrentUserTypeIdAsync();
                var items = (userTypeId == 1)
                    ? FlattenForCS(finalList)
                    : finalList;

                response.Data = new PagedResultDto<DoctorSearchOutputDto>
                {
                    Items = items,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + " — " + ex.StackTrace;
            }

            return response;
        }

        private static List<DoctorSearchOutputDto> FlattenForCS(List<DoctorSearchOutputDto> doctors)
        {
            var result = new List<DoctorSearchOutputDto>();
            foreach (var doc in doctors)
            {
                var subSpecs = doc.Sub_SpecialistList?.Count > 0
                    ? doc.Sub_SpecialistList
                    : new List<Sub_SpecialistList> { null };

                foreach (var sub in subSpecs)
                {
                    result.Add(new DoctorSearchOutputDto
                    {
                        DoctorId           = doc.DoctorId,
                        GenderID           = doc.GenderID,
                        DoctorName         = doc.DoctorName,
                        NickName           = doc.NickName,
                        SpecialityId       = doc.SpecialityId,
                        SpecialistName     = doc.SpecialistName,
                        SeniortyLevelName  = doc.SeniortyLevelName,
                        ClinicId           = doc.ClinicId,
                        ClinicName         = doc.ClinicName,
                        Image              = doc.Image,
                        FeesFrom           = doc.FeesFrom,
                        FeesTo             = doc.FeesTo,
                        Rate               = doc.Rate,
                        RateCount          = doc.RateCount,
                        NumVisites         = doc.NumVisites,
                        SumRate            = doc.SumRate,
                        WaitingTime        = doc.WaitingTime,
                        AvailableFrom      = doc.AvailableFrom,
                        IsFullyBooked      = doc.IsFullyBooked,
                        RemainBooked       = doc.RemainBooked,
                        MedicalExamationTypes = doc.MedicalExamationTypes,
                        HealthEntities     = doc.HealthEntities,
                        clinicDto          = doc.clinicDto,
                        Sub_SpecialistList = sub != null ? new List<Sub_SpecialistList> { sub } : new List<Sub_SpecialistList>(),
                        SubSpecialistName  = sub != null ? new List<string> { sub.Name ?? "" } : new List<string>(),
                    });
                }
            }
            return result;
        }

        private string NormalizeName(string name, bool keepSpaces = false)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";

            name = name.Trim();

            if (Regex.IsMatch(name, @"\p{IsArabic}"))
            {
                name = name
                    .Replace("أ", "ا")
                    .Replace("إ", "ا")
                    .Replace("آ", "ا")
                    .Replace("ى", "ي")
                    .Replace("ة", "ه")
                    .Replace("ؤ", "و")
                    .Replace("ئ", "ي");

                // 1) توحيد المسافات
                name = Regex.Replace(name, @"\s+", " ");

                // ✅ 2) احمي "X الدين" عشان تفضل مسافة
                const string EldinToken = "<<ELDIN>>";
                name = Regex.Replace(
                    name,
                    @"\b(\p{IsArabic}+)\s+(ال)?دين\b",
                    m => $"{m.Groups[1].Value}{EldinToken}{(m.Groups[2].Success ? "ال" : "")}دين"
                );

                // ✅ 2.5) دمج "عبد + كلمة" (تشيل المسافة بينهم)
                const string AbdToken = "<<ABD>>";
                name = Regex.Replace(
                    name,
                    @"\bعبد\s+(\p{IsArabic}+)\b",
                    m => $"عبد{AbdToken}{m.Groups[1].Value}"
                );

                // 3) إزالة "ال" لو محتاجاها (سيبيها زي ما هي عندك)
                name = Regex.Replace(name, @"(^ال|\sال)", match =>
                {
                    return match.Value.StartsWith(" ") ? " " : "";
                });

                // 4) تحويل باقي المسافات لـ *
                if (!keepSpaces)
                {
                    name = Regex.Replace(name, @"\s+", "*");
                }

                // 5) رجّعي الدين لمسافة
                name = name.Replace(EldinToken, " ");

                // ✅ رجّعي عبد ملتصقة (تشيل التوكن)
                name = name.Replace(AbdToken, "");
            }
            else
            {
                name = name.ToUpper();
                if (!keepSpaces)
                {
                    name = Regex.Replace(name, @"\s+", "*");
                }
            }

            return name;
        }


        private string NormalizeForFuzzy(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return "";

            return name
                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                .Replace("ى", "ي").Replace("ة", "ه")
                .Replace("ؤ", "و").Replace("ئ", "ي")
                .Replace(" ", "").Replace("*", "")
                .ToUpper();
        }


        private static readonly HashSet<string> TitleTokens =
       new HashSet<string>(StringComparer.OrdinalIgnoreCase)
   {
    "DR","DR.","DOCTOR","PROF","PROF.","MR","MRS","MS"
   };

        // بعد التطبيع العربي في NormalizeName بتصير "دكتور" -> "دكتور" بدون همزات
        private static readonly HashSet<string> TitleTokensAr =
            new HashSet<string>
        {
    "د","د.","دكتور","بروف","استاذ","استاذد","ا.د","أ.د","ا د"
        };

        private static string FirstMeaningfulToken(string cleanedName)
        {
            if (string.IsNullOrWhiteSpace(cleanedName)) return "";

            var tokens = cleanedName.Split('*', StringSplitOptions.RemoveEmptyEntries);
            foreach (var t in tokens)
            {
                var T = t.Trim();
                if (T.Length == 0) continue;
                if (!TitleTokens.Contains(T) && !TitleTokensAr.Contains(T))
                    return T; // أول كلمة ليست لقب
            }
            // لو كله ألقاب، خذ أول توكن كحل أخير
            return tokens.FirstOrDefault() ?? "";
        }

        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched3(DoctorSearchInputDto3 doctorSearchInputDto, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
            try
            {

                if (!doctorSearchInputDto.MedicalExaminationTypeId.HasValue)
                    doctorSearchInputDto.MedicalExaminationTypeId = 1;

                var Search2 = from d in _doctorRepository.Where(doc => doc.StatusId == 1)
                              join spec in _related_SpecRepository.
                              Where(a => a.MainSpecID == doctorSearchInputDto.SpecialistId
                              )
                              on d.SpecialistId equals spec.RelatedSpecID



                              join hd in _healthEntityDoctorRepository.GetAll()
                              on d.Id equals hd.DoctorId
                              join h in _healthEntityrepository.GetAll().Where(a => a.IsApproved != false)
                               .Where(a => a.CityId == doctorSearchInputDto.CityId)




                          on hd.HealthEntityId equals h.Id
                              //join vac_C in _doctorVacationsRepository.GetAll().Where(v => v.FromDate <= doctorSearchInputDto.AvalibleDate.Value.Date
                              // && v.ToDate >= doctorSearchInputDto.AvalibleDate.Value.Date
                              // )on hd.Id equals vac_C.ClinicID into Cvacs
                              //from vac_C2 in Cvacs.DefaultIfEmpty()

                              join Med in _doctorMedicalExaminationTypeRepository.Where
                              (t => t.MedicalExaminationTypeId == doctorSearchInputDto.MedicalExaminationTypeId)
                              on d.Id equals Med.DoctorId


                              join area in _related_AreasRepository.Where(a => a.MainAreaID ==
                              doctorSearchInputDto.AreaId || doctorSearchInputDto.AreaId == null)
                              on h.AreaId equals area.SubAreaID

                              //orderby ar.SubAreaOrder
                              select new
                              {
                                  d,
                                  h,
                                  spec,
                                  area
                                  //Med,



                              };

                Search2 = Search2.Distinct();


                int TotalCount = Search2.Count();

                var list = new List<DoctorSearchOutputDto>();
                // var list2 = new List<DoctorSearchOutputDtoWithRelatedArea>();
                Search2 = Search2.OrderBy(a => a.spec.OrderId).ThenBy(a => a.area.SubAreaOrder).
                    ThenByDescending(a => a.d.SeniorityLevelId);
                Search2 = Search2.Skip(doctorSearchInputDto.SkipCount).Take(doctorSearchInputDto.MaxResultCount);
                foreach (var item in Search2)
                {

                    var output = new DoctorSearchOutputDtoWithRelatedArea();
                    // var filterMax = doctorSearchInputDto.FeesTo == 0 ? 10000 : doctorSearchInputDto.FeesTo;
                    var clinicDTO = _mapper.Map<GetDoctorClinicDto>(item.h, opts => opts.Items["Lang"] = lang);
                    output.clinicDto = clinicDTO;
                    output.GenderID = item.d.GenderId;
                    output.ClinicId = item.h.Id;
                    output.DoctorId = item.d.Id;

                    output.DoctorName = lang == "en" ? item.d.FullName.Replace("*", " ") : item.d.FullNameAr.Replace("*", " ");
                    output.SeniortyLevelName = lang == "en" ? item.d?.SeniorityLevel?.Name : item.d?.SeniorityLevel?.NameAr;
                    output.SpecialistName = lang == "en" ? item.d?.Specialist?.Name : item.d?.Specialist?.NameAr;
                    output.Image = BuildDoctorImageUrl(item.d.Image);
                    //if (relatedAreas.Count > 0)
                    //   output.AreaOrder = relatedAreas.Where(a=>a.SubAreaID== item.h. AreaId.Value).FirstOrDefault().SubAreaOrder;

                    List<MedicalExamationTypeDto> medicalExamationTypeDtos = new List<MedicalExamationTypeDto>();
                    var meds = _doctorMedicalExaminationTypeRepository
                        .Where(a => a.DoctorId == item.d.Id
                            && a.DoctorWorkingDays.Any(wd =>
                                wd.DoctorMedicalExaminationTypeId == a.Id
                                && wd.DoctorWorkingDayTimes.Any()))
                        .GroupBy(a => new { id = a.MedicalExaminationTypeId, name = lang == "en" ? a.MedicalExaminationType.Name : a.MedicalExaminationType.NameAr, image = a.MedicalExaminationType.Image })
                        .Select(a => new MedicalExamationTypeDto { Id = a.Key.id, Name = a.Key.name, Image = a.Key.image })
                        .ToList();
                    meds.ForEach(m => m.Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(m.Image));
                    output.SubSpecialistName =
                         lang == "en" ?
                        _doctorSubSpecialistRepository.Where(a => a.DoctorId == item.d.Id).Select(a => a.SubSpecialist.Name).ToList()
                   :
                         _doctorSubSpecialistRepository.Where(a => a.DoctorId == item.d.Id).Select(a => a.SubSpecialist.NameAr).ToList();

                    output.MedicalExamationTypes = meds;
                    try
                    {
                        output.FeesFrom = output.FeesTo = _doctorWorkingDayRepository.Where(a => a.HealthEntityDoctor.DoctorId == item.d.Id && a.HealthEntityDoctor.HealthEntityId == item.h.Id).Where(a => a.DoctorWorkingDayTimes.Count > 0).FirstOrDefault().DoctorWorkingDayTimes.FirstOrDefault().Fees;
                    }
                    catch (Exception ex)
                    {
                        output.FeesFrom = output.FeesTo = 0;
                    }
                    var RateList = await _docRateRepository.GetAllAsNoTracking()
                        .Where(a => a.DoctorId == item.d.Id)
                        .ToListAsync();

                    if (RateList.Any())
                    {
                        var totalRate = RateList.Sum(r => r.Rate);
                        var totalReviews = RateList.Count;
                        var averageRate = totalRate / totalReviews;
                        output.Rate = Math.Round((decimal)averageRate, 1);
                        output.RateCount = totalReviews;
                    }
                    else
                    {
                        output.Rate = 5;
                        output.RateCount = 0;
                    }
                    //if (doctorSearchInputDto.AvalibleDate.HasValue)
                    //{
                    //if (doctorSearchInputDto.AvalibleDate.Value.Date == DateTime.Now.Date)
                    //{
                    //    Schedules = Schedules.Where(a => a.TimeTo > DateTime.Now.TimeOfDay);
                    //}
                    //Schedules = Schedules.OrderBy(a => a.TimeFrom);
                    //if (Schedules.Count() > 0)

                    //{

                    //    int MaxPatients = 0;
                    //    int RemainPatients = 0;
                    //    bool IsfullyBooked = true;
                    //    decimal MaxFees = 0;
                    //    decimal MinFees = 0;
                    //    foreach (var sch in Schedules)
                    //    {

                    //        if (sch.Fees > MaxFees)
                    //            MaxFees = sch.Fees;
                    //        if (MinFees == 0)
                    //            MinFees = sch.Fees;
                    //        else
                    //        if (sch.Fees < MinFees)
                    //            MinFees = sch.Fees;
                    //        int PeriodMaxPatients = 0;
                    //        //bool PeriodIsfullyBooked = true;
                    //        var schDet = _doctorWorkingDayTimeRepository.FindByInclude(a => a.Id == sch.Id, ss => ss.DurationMedicalExamination).FirstOrDefault();
                    //        //if (output.AvailableFrom == "" || output.AvailableFrom == null)
                    //        //{
                    //        //    output.AvailableFrom = doctorSearchInputDto.AvalibleDate.Value.Date.ToString("yyyy-MM-dd") + " " + Schedules.ToList()[0].TimeTo.ToString();

                    //        //}
                    //        output.FeesFrom = schDet.Fees;
                    //        output.FeesTo = schDet.Fees;
                    //        if (sch.MaxNoOfPatients == null || sch.MaxNoOfPatients == 0)
                    //        {
                    //            var interval = schDet.DurationMedicalExamination?.Duration;
                    //            var periodMin = (schDet.TimeTo - schDet.TimeFrom).TotalMinutes;
                    //            MaxPatients += (int)periodMin / interval ?? (int)periodMin;
                    //            PeriodMaxPatients = (int)periodMin / interval ?? (int)periodMin;
                    //        }
                    //        else
                    //        {
                    //            MaxPatients += schDet.MaxNoOfPatients ?? 0;
                    //            PeriodMaxPatients = schDet.MaxNoOfPatients ?? 0;
                    //        }
                    //        //var PeriodBooked = _patientAppointmentRepository.Where(a => a.DoctorWorkingDayTimeId == schDet.Id && a.IsCancel == false && a.AppointmentDate.Date == doctorSearchInputDto.AvalibleDate.Value.Date).Count();
                    //        //if (PeriodBooked >= PeriodMaxPatients)
                    //        //{
                    //        //    PeriodIsfullyBooked = true;
                    //        //}
                    //        //else
                    //        //{
                    //        //    PeriodIsfullyBooked = false;
                    //        //    IsfullyBooked = false;
                    //        //    RemainPatients += (PeriodMaxPatients - PeriodBooked);
                    //        //}
                    //    }
                    //    //  output.IsFullyBooked = IsfullyBooked;
                    //    //output.RemainBooked = RemainPatients;
                    //    var RateList = _docRateRepository.GetAll().Where(a => a.DoctorId == item.d.Id).ToList();
                    //    if (RateList.Count > 0)
                    //    {
                    //        output.Rate = Convert.ToDecimal(RateList.Average(a => a.Rate));
                    //        output.RateCount = RateList.Count;
                    //    }
                    //    else
                    //    {
                    //        output.Rate = 5;
                    //        output.RateCount = 0;
                    //    }

                    //    output.FeesFrom = MinFees;
                    //    output.FeesTo = MaxFees;
                    //}


                    list.Add(output);
                    // }

                }

                response.Data = new PagedResultDto<DoctorSearchOutputDto>();
                response.Data.Items = list;
                //    response.Data.TotalCount = list.Count();

                response.Data.TotalCount = TotalCount;

            }
            catch (Exception ex)
            {

                response.Success = false;
                response.Message = ex.Message + "-" + ex.StackTrace;
            }

            return response;

        }



        public async Task<IResponse<DoctorDetailsDto>> GetDoctorDetails(DoctorDetailInputDto doctorDetailInputDto, string lang)
        {

            var response = new Response<DoctorDetailsDto>();
            if (doctorDetailInputDto.SchedualDate != null && doctorDetailInputDto.SchedualDate < DateTime.Now.Date && doctorDetailInputDto.SchedualDate != DateTime.MinValue)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Wrong Date";
                return response;
            }
            var outputEntity = await _doctorMedicalExaminationTypeRepository.GetAsync(sa => sa.MedicalExaminationTypeId == doctorDetailInputDto.MedicalExaminationTypeId && sa.DoctorId == doctorDetailInputDto.DoctorId
            && (sa.Doctor.HealthEntityDoctors.Any(ss => ss.HealthEntityId == doctorDetailInputDto.ClinicId || doctorDetailInputDto.ClinicId == null)));
            if (outputEntity == null)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = "Schedule does not exist";

            }
            else
            {
                response.Data = _mapper.Map<DoctorDetailsDto>(outputEntity, opts => opts.Items["Lang"] = lang);
                var outputSchedual = outputEntity.DoctorWorkingDays.FirstOrDefault(sa => sa.Day.Name == doctorDetailInputDto.SchedualDate.DayOfWeek.ToString());

                response.Data.DoctorScheduals = new List<DoctorSchedualDto>();
                if (outputSchedual != null)
                {

                    foreach (var item in outputSchedual.DoctorWorkingDayTimes)
                    {


                        DoctorSchedualDto doctorSchedualDto = new DoctorSchedualDto();
                        doctorSchedualDto.DoctorSchedualSlots = new List<DoctorSchedualSlots>();
                        doctorSchedualDto.TimeFrom = item.TimeFrom.ToString();
                        doctorSchedualDto.TimeTo = item.TimeTo.ToString();
                        doctorSchedualDto.Fees = item.Fees;
                        doctorSchedualDto.ScheduleId = item.Id;
                        var diffTime = item.TimeTo - item.TimeFrom;
                        double Duration = diffTime.TotalMinutes;
                        if (item.DurationMedicalExamination != null)
                        {
                            if (item.DurationMedicalExamination.Duration != 0)
                                Duration = item.DurationMedicalExamination.Duration;
                        }
                        var slotsCount = diffTime.TotalMinutes / Duration;
                        for (int i = 0; i < slotsCount; i++)
                        {
                            DoctorSchedualSlots doctorSchedualSlot = new DoctorSchedualSlots();
                            var addminutes = TimeSpan.FromMinutes(i * Duration);
                            var addminutes2 = TimeSpan.FromMinutes((i * Duration) + Duration);
                            var SlotTime = item.TimeFrom.Add(addminutes);
                            var SlotTime2 = item.TimeFrom.Add(addminutes2);

                            DateTime combinedF = doctorDetailInputDto.SchedualDate.Date.Add(SlotTime);
                            DateTime combinedT = doctorDetailInputDto.SchedualDate.Date.Add(SlotTime2);
                            var Appointments = await _patientAppointmentRepository.GetAsync(sa => sa.AppointmentDate >= combinedF
                                           && sa.AppointmentDate <= combinedT && sa.DoctorId == doctorDetailInputDto.DoctorId);

                            doctorSchedualSlot.SlotTime = item.TimeFrom.Add(addminutes).ToString();
                            doctorSchedualSlot.SlotId = i + 1;
                            if (Appointments == null)
                                doctorSchedualDto.DoctorSchedualSlots.Add(doctorSchedualSlot);
                        }

                        response.Data.DoctorScheduals.Add(doctorSchedualDto);


                    }
                }
            }


            return response;

        }

        //public async Task<IResponse<List<DoctorSchedualSlots>>> GetDoctorScheduleSlots(DateTime schedualDay,int doctorId)
        //{

        //    var response = new Response<List<DoctorSchedualSlots>>();
        //    var day = schedualDay.DayOfWeek;
        //    var outputEntity = await _doctorWorkingDayTimeRepository.GetAsync(sa =>  sa.DoctorWorkingDay.Day.Name==day.ToString() && sa.DoctorWorkingDay.DoctorMedicalExaminationType.DoctorId==doctorId);
        //    List<DoctorSchedualSlots> doctorSchedualSlots = new List<DoctorSchedualSlots>();
        //    var diffTime = outputEntity.TimeFrom - outputEntity.TimeTo;


        //    response.Data = doctorSchedualSlots;
        //    return response;

        //}

        public async Task<IResponse<GetFilteredFeesDto>> FillterByFees()
        {
            var response = new Response<GetFilteredFeesDto>();
            var filterFees = _doctorWorkingDayTimeRepository.GetAll().GroupBy(o => o.DurationMedicalExaminationId).Select(g => new GetFilteredFeesDto { MaximumFees = g.Max(r => r.Fees), MinimumFees = g.Min(e => e.Fees) }).FirstOrDefault();
            response.Data = filterFees;
            return response;

        }

        public Task<IResponse<List<GetDoctorProfiole>>> GetDoctorProfile(int doctorId, int healthEntityId, int medicalExaminationTypeId)
        {
            //var response = new Response<List<GetDoctorProfiole>>();
            //var doctorProfile = _doctorRepository.GetAll().Where(o => o.Id == doctorId).Select(o =>new GetDoctorProfiole {DoctorName=o.FullName,SpecialistName = o.Specialist.Name,SeniorityLevelName=o.SeniorityLevel.Name,DoctorInfo=o.DoctorInfo
            //,)} )
            throw new NotImplementedException();
        }
    }
}