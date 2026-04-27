using AutoMapper;
using FuzzySharp;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.DoctorSearchOutput;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SalamTech.BLL
{

    public class Phase2 : IPhase2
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
        private readonly IRepository<Specialist> _specialistRepository;
        private IRepository<Specialist> _SpecialistRepository;
        private IRepository<SeniorityLevel> _SeniorityLevelRepository;
        private IRepository<DoctorVacations> _doctorVacationsRepository;

        private readonly IMapper _mapper;
        private readonly IRepository<Area> _areaRepository;
        private readonly IUnitOfWork _unitOfWork;
        public Phase2(IRepository<Area> areaRepository, IUnitOfWork unitOfWork, IMapper mapper, IRepository<Doctor> doctorRepository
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
            IRepository<Specialist> specialistRepository


            )
        {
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
            this._specialistRepository = specialistRepository;
            _SeniorityLevelRepository = SeniorityLevelRepository;
            _doctorVacationsRepository = doctorVacationsRepository;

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
        public async Task<IResponse<List<GetSpecialistDto>>> GetSpecialist(string lang)
        {
            var response = new Response<List<GetSpecialistDto>>();
                var excludedSpecialistIds = new[] { 54, 58, 18, 912 };
            var specialists = await _specialistRepository.GetAllAsNoTracking()
                    .Where(o => o.ParentId == null && o.Inactive == false && !excludedSpecialistIds.Contains(o.Id))
                .OrderBy(o => lang == "ar" ? o.NameAr : o.Name)
                .ToListAsync();

            response.Data = _mapper.Map<List<GetSpecialistDto>>(specialists, opts => opts.Items["Lang"] = lang);
            return response;

        }
        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(DoctorSearchInputDtoPhase2 input, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
            if (input.SpecialistId == 0) input.SpecialistId = null;
            if (input.CityId == 0) input.CityId = null;
            if (input.AreaId == 0) input.AreaId = null;
            if (input.GenderId == 0) input.GenderId = null;
            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;

            try
            {
                var cleanedName = NormalizeName(input.DoctorName);
                var inputEnStar = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", "*");
                var inputEnNoSpace = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", string.Empty);
                var inputArStar = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", "*");
                var inputArNoSpace = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", string.Empty);
                var searchLen = (input.DoctorName ?? "")
      .Replace(" ", "")
      .Length;
                var rawInput = (input.DoctorName ?? "").ToUpper().Replace(" ", "");

                var inputWithE = rawInput.Replace("I", "E");
                var inputWithI = rawInput.Replace("E", "I");
                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);
                var mainSpecialistId = input.SpecialistId ?? 0;
                List<int> validSpecIds = new List<int>();
                if (input.SpecialistId.HasValue)
                {
                    validSpecIds = _related_SpecRepository.GetAllAsNoTracking()
                        .Where(rs => rs.MainSpecID == input.SpecialistId.Value || rs.RelatedSpecID == input.SpecialistId.Value)
                        .Select(rs => rs.RelatedSpecID)
                        .Distinct()
                        .ToList();
                    validSpecIds.Add(input.SpecialistId.Value);
                }
                var normSearch = cleanedName;



                var excludeSpecialistIds = new[] { 54, 58, 18, 912 };
                var doctorsQuery =
       from doc in _doctorRepository.GetAllAsNoTracking()

       where doc.StatusId == 1 && 
       !excludeSpecialistIds.Contains(doc.SpecialistId ?? 0) &&
       (
           string.IsNullOrWhiteSpace(input.DoctorName)
           ||
           (
               hasToken && (
                   ((doc.FullNameArNormalizedAll ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar)) ||

        (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithE)
    ||
    (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithI)
        ||


                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar))
                       ||
                         ((doc.FullName)
                       == cleanedName)
                        ||

                        ((doc.FullName)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullName.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickName)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickName)
                       == cleanedName)
                        ||


                         ((doc.NickName)
                       == cleanedName)
                        ||

                          ((doc.NickName)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickName)
                      .Contains(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickName)
                       == input.DoctorName) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                       .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar)) ||

                   ((doc.FullNameAr)
                       == cleanedName)
                        ||

                        ((doc.FullNameAr)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullNameAr.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
           ||
           (
               !hasToken && (
                   ((doc.FullName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "")
                       .Replace("*", "")
                       .Replace(" ", "")
                       .StartsWith(inputArNoSpace)) ||

                   ((doc.FullNameAr)
                       == cleanedName) ||

                        ((doc.FullNameAr)
                       .Contains(cleanedName)) ||
                       ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
       )
       &&
       (!input.GenderId.HasValue || doc.GenderId == input.GenderId)
       &&
       (
           input.SpecialistId == null ||
           doc.SpecialistId == input.SpecialistId ||
           _doctorSubSpecialistRepository.GetAllAsNoTracking()
               .Any(s => s.DoctorId == doc.Id && validSpecIds.Contains(s.SubSpecialistId))
       )
       &&
       (
           input.SubSpecialistId == null ||
           input.SubSpecialistId.Count == 0 ||
           _doctorSubSpecialistRepository.GetAllAsNoTracking()
               .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
       )
      
       select new
       {
           doc.Id,
           doc.FullName,
           doc.FullNameAr,
           doc.NickName,
           doc.NickNameAr,
           doc.SeniorityLevelId,
           doc.GenderId,
           doc.StatusId,
           doc.SpecialistId,
           doc.Image,
           SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
           SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
           SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
       };

                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    string rawName = input.DoctorName.Trim();
                    int spaceIndex = rawName.IndexOf(' ');
                    if (spaceIndex > 0)
                    {
                        string firstToken = rawName.Substring(0, spaceIndex);

                        var cleanedFirst = NormalizeName(firstToken);

                        var inputEnStarFirst = firstToken.ToUpper().Replace(" ", "*");
                        var inputEnNoSpaceFirst = firstToken.ToUpper().Replace(" ", "");
                        var inputArStarFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "*");
                        var inputArNoSpaceFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "");

                        bool hasTokenFirst = !string.IsNullOrWhiteSpace(cleanedFirst);

                        doctorsQuery =
                            from doc in _doctorRepository.GetAllAsNoTracking()
                            where doc.StatusId == 1
                            && !excludeSpecialistIds.Contains(doc.SpecialistId ?? 0)
                            && (
                                ((doc.FullName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst)) ||
                                ((doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst))
                            )
                            && (!input.GenderId.HasValue || doc.GenderId == input.GenderId)
                            && (
                                input.SpecialistId == null ||
                                doc.SpecialistId == input.SpecialistId ||
                                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                    .Any(s => s.DoctorId == doc.Id && validSpecIds.Contains(s.SubSpecialistId))
                            )
                            && (
                                input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
                            )
                         
                            select new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            };
                    }
                }






                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    var fuzzyKey = NormalizeForFuzzy(input.DoctorName);
                    var allDoctors = (await _doctorRepository.GetAllAsNoTracking()
     .Where(d => d.StatusId == 1)
     .Select(d => new { d.Id, d.FullName, d.NickName, d.NickNameAr, d.FullNameAr })
     .ToListAsync()).AsEnumerable();

                    var matchedIds = allDoctors
      .SelectMany(d => new[]
      {
        new { d.Id, Name = NormalizeForFuzzy(d.FullName) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickName) },
        new { d.Id, Name = NormalizeForFuzzy(d.FullNameAr) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickNameAr) }
      })
      .Where(x => !string.IsNullOrEmpty(x.Name))
      .GroupBy(x => x.Id)
      .Select(g => new
      {
          Id = g.Key,
          Score = g.Max(x => Fuzz.TokenSetRatio(fuzzyKey, x.Name))
      })
      .Where(x => x.Score >= 65) // ⭐ 60–70 مناسب للعربي
      .OrderByDescending(x => x.Score)
      .Select(x => x.Id)
      .ToList();


                    if (matchedIds.Any())
                    {
                        doctorsQuery = _doctorRepository.GetAllAsNoTracking().Where(d => d.StatusId == 1 &&
                         matchedIds.Contains(d.Id)
                         && !excludeSpecialistIds.Contains(d.SpecialistId ?? 0)
            && (!input.GenderId.HasValue || d.GenderId == input.GenderId)
            && (input.SpecialistId == null || input.SpecialistId == d.SpecialistId
                || (d.SpecialistId.HasValue && validSpecIds.Contains(d.SpecialistId.Value)))
            && (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == d.Id))
          )
                            .Select(doc => new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            })
                            ;
                    }
                }
                var topDoctorIds = await doctorsQuery
                     .Select(d => d.Id)
                     .Distinct()
                     .ToListAsync();
                //var relatedSpecs = _related_SpecRepository.GetAllAsNoTracking()
                //    .Where(rs => input.SpecialistId == null || rs.MainSpecID == input.SpecialistId).OrderBy(x => x.Id);
                var targetDate = input.AvalibleDate?.Date;
                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
                var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                     .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
                     .Select(v => v.DoctorID);
                //var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                //    .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
                //    .Select(v => v.ClinicID);
                doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
                IQueryable<int> availableDoctorIdsQuery = null;
                if (targetDate.HasValue)
                {
                    availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
                                              join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
                                              where d.Id == dayNo
                                                  && wd.HealthEntityDoctor != null
                                              select wd.HealthEntityDoctor.DoctorId;
                }
                int? effectiveCityId = input.CityId;
                bool hasOverrides = false;
                List<int> cityAreaIds = null;
                List<int> overrideAreaIds = null;
                if (input.AreaId.HasValue)
                {
                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
                        .AnyAsync(o => o.IsActive && o.RequestAreaId == input.AreaId.Value);

                    if (hasOverrides)
                    {
                        overrideAreaIds = await _areaOrderOverride.GetAllAsNoTracking()
                            .Where(o => o.IsActive && o.RequestAreaId == input.AreaId.Value)
                            .Select(o => o.AreaId)
                            .ToListAsync();

                        var areaIds = new List<int> { input.AreaId.Value };
                        areaIds.AddRange(overrideAreaIds);
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => areaIds.Contains(a.Id))
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();
                    }
                    else
                    {
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => a.Id == input.AreaId.Value)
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

                int? specialAreaId = input.AreaId;
                var raw = (input.DoctorName ?? "").Trim();



                var query =
                    from d in doctorsQuery
                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
                    where topDoctorIds.Contains(d.Id)
                          && h.HealthEntity.IsApproved == true
                          && (
                              effectiveCityId == null ||
                              (
                                  input.AreaId.HasValue
                                      ? (
                                          hasOverrides
                                              ? (h.HealthEntity.AreaId.HasValue && overrideAreaIds != null && overrideAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                              : (h.HealthEntity.AreaId.HasValue && cityAreaIds != null && cityAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                        )
                                      : (
                                          (effectiveCityId == 1 || effectiveCityId == 2)
                                              ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
                                              : h.HealthEntity.CityId == effectiveCityId
                                        )
                              )
                            )
                          && !_doctorVacationsRepository.GetAllAsNoTracking()
                              .Any(v => v.ClinicID == h.HealthEntityId
                                     && v.FromDate <= targetDate
                                     && v.ToDate >= targetDate)
                          && (!targetDate.HasValue || (availableDoctorIdsQuery != null && availableDoctorIdsQuery.Contains(d.Id)))
                    select new
                    {
                        d.Id,
                        DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
                        d.FullNameAr,
                        d.FullName,
                        d.GenderId,
                        d.Image,
                        d.SpecialistId,
                        d.SeniorityOrder,
                        d.NickName,
                        d.NickNameAr,

                        SpecialistName = d.SpecialistName,
                        SeniortyLevelName = d.SeniortyLevelName,
                        ClinicId = h.HealthEntity.Id,
                        h.HealthEntity.FixedFee,
                        Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
                        Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
                        Address = h.HealthEntity.Address ?? string.Empty,
                        AreaId = h.HealthEntity.AreaId,
                        AreaName = lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr,
                        CityName = lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr,
                        SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
                        ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
                        ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty,

                        AreaRank = hasOverrides
                            ? (_areaOrderOverride.GetAllAsNoTracking()
                                   .Where(o => o.IsActive
                                            && o.RequestAreaId == input.AreaId.Value
                                            && h.HealthEntity.AreaId.HasValue
                                            && o.AreaId == h.HealthEntity.AreaId.Value)
                                   .Select(o => (int?)o.Rank)
                                   .FirstOrDefault() ?? 999)
                            : 999,

                        NormDoctorName = (lang == "en"
                            ? (d.FullName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.FullNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*"))),
                        NormNickName = (lang == "en"
                            ? (d.NickName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.NickNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*")))

                    };



                if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                {
                    var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                        .Where(t => !t.Inactive &&
                                    t.DoctorWorkingDay != null &&
                                    t.DoctorWorkingDay.HealthEntityDoctor != null)
                        .GroupBy(t => new
                        {
                            t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
                            t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
                        })
                        .Select(g => new
                        {
                            g.Key.DoctorId,
                            g.Key.HealthEntityId,
                            MinFees = g.Min(t => t.Fees),
                            MaxFees = g.Max(t => t.Fees)
                        })
                        .Where(x =>
                       (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
                       (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
                         )
                        .ToListAsync();

                    var validPairs = doctorClinicFees
                        .Select(x => new { x.DoctorId, x.HealthEntityId })
                        .ToList();

                    var queryResult = await query.ToListAsync();

                    var filteredQuery = from item in queryResult
                                        join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
                                        select item;

                    query = filteredQuery.AsQueryable();
                }
                bool hasDoctorName = !string.IsNullOrWhiteSpace(input.DoctorName);

                var isArabicInput = Regex.IsMatch(raw, @"\p{IsArabic}");

                var orderedQuery = hasDoctorName
                    ? query
                        .OrderByDescending(x =>
                            input.SpecialistId.HasValue &&
                            x.SpecialistId == input.SpecialistId.Value)
                        .ThenBy(x =>
                            Math.Abs(
                                ((isArabicInput ? x.FullNameAr : x.FullName) ?? "")
                                    .Replace(" ", "")
                                    .Length
                                - searchLen
                            )
                        )
                    : query
                        .OrderByDescending(x =>
                            input.SpecialistId.HasValue &&
                            x.SpecialistId == input.SpecialistId.Value)
                        .ThenBy(x => x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                        .ThenBy(x => x.DoctorName ?? x.FullName ?? x.FullNameAr);


                var result = orderedQuery
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .AsEnumerable()
                    .Select(x =>
                    {
                        decimal minFees = 0;
                        decimal maxFees = 0;
                        string nickName;

                        if (x.NickName == null || x.NickName == "")
                        {
                            nickName = lang == "en" ? x.FullName : x.FullNameAr;
                        }
                        else
                        {
                            nickName = lang == "en" ? x.NickName : x.NickNameAr;
                        }

                        if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                        {
                            var fees = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                                .Where(t => !t.Inactive &&
                                           t.DoctorWorkingDay != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == x.Id &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == x.ClinicId)
                                .Select(t => t.Fees)
                                .ToList();
                            if (fees.Any())
                            {
                                minFees = fees.Min();
                                maxFees = fees.Max();
                            }
                        }
                        return new
                        {
                            x.Id,
                            x.ClinicId,
                            x.DoctorName,
                            x.GenderId,
                            x.Image,
                            NickName = nickName,
                            x.SpecialistId,
                            x.SpecialistName,
                            x.SeniortyLevelName,
                            x.Name,
                            x.FixedFee,
                            x.Phone,
                            x.Address,
                            x.AreaId,
                            x.AreaName,
                            x.CityName,
                            x.SubAreaName,
                            x.ClinicLatitude,
                            x.ClinicLongitude,
                            MinFees = minFees,
                            MaxFees = maxFees
                        };
                    })
                    .ToList();

                var doctorIds = result.Select(x => x.Id).ToList();
                //var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
                var doctorIdSet = new HashSet<int>(doctorIds);
                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Where(m => doctorIdSet.Contains(m.DoctorId) && m.MedicalExaminationType != null && m.MedicalExaminationType.Id == 2)
                    .Select(m => new
                    {
                        m.DoctorId,
                        Type = new MedicalExamationTypeDto
                        {
                            Id = m.MedicalExaminationType.Id,
                            Name = m.MedicalExaminationType.Name ?? string.Empty,
                            Image = m.MedicalExaminationType.Image ?? string.Empty
                        }
                    })
                    .ToListAsync();
                // var specIdSet = new HashSet<int>(specIds);
                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                     .Where(ss => doctorIdSet.Contains(ss.DoctorId))
                     .Select(ss => new
                     {
                         DoctorId = ss.DoctorId,
                         Sub = new Sub_SpecialistList
                         {
                             Id = ss.SubSpecialistId,
                             Name = lang == "en"
                                 ? (ss.SubSpecialist.Name ?? string.Empty)
                                 : (ss.SubSpecialist.NameAr ?? string.Empty)
                         }
                     })
                     .ToListAsync();
                var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
                    .Where(r => doctorIdSet.Contains(r.DoctorId))
                    .GroupBy(r => r.DoctorId)
                    .Select(g => new
                    {
                        DoctorId = g.Key,
                        AverageRate = g.Average(x => x.Rate),
                        RateCount = g.Count()
                    })
                    .ToListAsync();
                var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
                    .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null)
                    .SelectMany(wd => wd.DoctorWorkingDayTimes
                        .Where(t => !t.Inactive &&
                                    (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
                                    (input.FeesTo == null || t.Fees <= input.FeesTo))
                        .Select(t => new
                        {
                            DoctorId = wd.HealthEntityDoctor.DoctorId,
                            ClinicId = wd.HealthEntityDoctor.HealthEntityId,
                            t.Fees
                        }))
                    .ToListAsync();
                var doctorClinicDayKeys = result
     .Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
     .ToHashSet();
                var doctorWorkingFees = workingDayData
                    .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
                    .GroupBy(x => (x.DoctorId, x.ClinicId))
                    .ToDictionary(g => g.Key, g => new
                    {
                        MinFee = g.Min(f => f.Fees),
                        MaxFee = g.Max(f => f.Fees)
                    });
                var finalList = result
     .Select(item =>
     {
         var subSpecialists = allSubSpecs
              .Where(x => x.DoctorId == item.Id)
               .Select(x => x.Sub)
             .ToList();
         var doctorRate = doctorRatings
             .FirstOrDefault(x => x.DoctorId == item.Id);
         var clinicFees = workingDayData
             .Where(x => x.ClinicId == item.ClinicId)
             .Select(x => x.Fees)
             .ToList();
         decimal minFee, maxFee;
         if (!clinicFees.Any())
         {
             var defaultFee = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                 .Join(
                     _doctorWorkingDayRepository.GetAllAsNoTracking(),
                     dwt => dwt.DoctorWorkingDayId,
                     wd => wd.Id,
                     (dwt, wd) => new { dwt, wd }
                 )
                 .Where(x => x.wd.HealthEntityDoctor != null
                     && x.wd.HealthEntityDoctor.DoctorId == item.Id
                     && x.wd.HealthEntityDoctor.HealthEntityId == item.ClinicId)
                 .Select(x => x.dwt.Fees)
                 .FirstOrDefault();

             minFee = maxFee = defaultFee;
         }
         else
         {
             minFee = clinicFees.Min();
             maxFee = clinicFees.Max();
         }
         return new DoctorSearchOutputDto
         {
             DoctorId = item.Id,
             GenderID = item.GenderId,
             DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
             NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
             SpecialityId = item.SpecialistId ?? 0,
             SpecialistName = item.SpecialistName ?? string.Empty,
             SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
             ClinicId = item.ClinicId,
             Image = BuildDoctorImageUrl(item.Image),
             FeesFrom = minFee,
             FeesTo = maxFee,
             Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
             IsFullyBooked = false,
             MedicalExamationTypes = allMedTypes
             .Where(x => x.DoctorId == item.Id && x.Type != null)
             .Select(x => new MedicalExamationTypeDto
             {
                 Id = x.Type.Id,
                 Name = x.Type.Name,
                 Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(x.Type.Image)
             })
             .ToList(),
             Sub_SpecialistList = subSpecialists,
             SubSpecialistName = subSpecialists
                 .Select(x => x.Name ?? string.Empty)
                 .ToList(),
             clinicDto = new GetDoctorClinicDto
             {
                 ClinicId = item.ClinicId,
                 Name = item.Name ?? string.Empty,
                 AreaName = item.AreaName ?? string.Empty,
                 Phone = item.Phone?.ToString() ?? string.Empty,
                 Address = item.Address ?? string.Empty,
                 FixedFee = minFee,
                 CityName = item.CityName ?? string.Empty,
                 SubAreaName = item.SubAreaName ?? string.Empty,
                 ClinicLatitude = item.ClinicLatitude ?? string.Empty,
                 ClinicLongitude = item.ClinicLongitude ?? string.Empty
             }
         };
     })
     .ToList();
                response.Data = new PagedResultDto<DoctorSearchOutputDto>
                {
                    Items = finalList,
                    TotalCount = result.Count
                };

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + " - " + ex.StackTrace;
            }
            return response;
        }
        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> lifeCoach(DoctorSearchInputDtoDocotorSpecialist input, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
            if (input.CityId == 0) input.CityId = null;
            if (input.AreaId == 0) input.AreaId = null;
            if (input.GenderId == 0) input.GenderId = null;
            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;
            if (input.MedicalExaminationTypeId == 0) input.MedicalExaminationTypeId = null;

            try
            {
                var cleanedName = NormalizeName(input.DoctorName);
                var inputEnStar = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", "*");
                var inputEnNoSpace = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", string.Empty);
                var inputArStar = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", "*");
                var inputArNoSpace = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", string.Empty);
                var searchLen = (input.DoctorName ?? "")
      .Replace(" ", "")
      .Length;
                var rawInput = (input.DoctorName ?? "").ToUpper().Replace(" ", "");

                var inputWithE = rawInput.Replace("I", "E");
                var inputWithI = rawInput.Replace("E", "I");
                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);
                
                List<int> validSpecIds = new List<int>();
              
                var normSearch = cleanedName;



                var excludeSpecialistIds = new[] { 54, 58, 18, 912 };
                var doctorsQuery =
       from doc in _doctorRepository.GetAllAsNoTracking()

       where doc.StatusId == 1 && doc.SpecialistId== 912 &&
       !excludeSpecialistIds.Contains(doc.SpecialistId ?? 0) &&
       (
           string.IsNullOrWhiteSpace(input.DoctorName)
           ||
           (
               hasToken && (
                   ((doc.FullNameArNormalizedAll ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar)) ||

        (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithE)
    ||
    (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithI)
        ||


                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar))
                       ||
                         ((doc.FullName)
                       == cleanedName)
                        ||

                        ((doc.FullName)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullName.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickName)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickName)
                       == cleanedName)
                        ||


                         ((doc.NickName)
                       == cleanedName)
                        ||

                          ((doc.NickName)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickName)
                      .Contains(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickName)
                       == input.DoctorName) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                       .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar)) ||

                   ((doc.FullNameAr)
                       == cleanedName)
                        ||

                        ((doc.FullNameAr)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullNameAr.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
           ||
           (
               !hasToken && (
                   ((doc.FullName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "")
                       .Replace("*", "")
                       .Replace(" ", "")
                       .StartsWith(inputArNoSpace)) ||

                   ((doc.FullNameAr)
                       == cleanedName) ||

                        ((doc.FullNameAr)
                       .Contains(cleanedName)) ||
                       ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
       )
       &&
       (!input.GenderId.HasValue || doc.GenderId == input.GenderId)
      
       &&
       (
           input.SubSpecialistId == null ||
           input.SubSpecialistId.Count == 0 ||
           _doctorSubSpecialistRepository.GetAllAsNoTracking()
               .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
       )
         &&
       (
           !input.MedicalExaminationTypeId.HasValue ||
           _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
               .Any(m => m.DoctorId == doc.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId)
       )

       select new
       {
           doc.Id,
           doc.FullName,
           doc.FullNameAr,
           doc.NickName,
           doc.NickNameAr,
           doc.SeniorityLevelId,
           doc.GenderId,
           doc.StatusId,
           doc.SpecialistId,
           doc.Image,
           SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
           SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
           SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
       };

                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    string rawName = input.DoctorName.Trim();
                    int spaceIndex = rawName.IndexOf(' ');
                    if (spaceIndex > 0)
                    {
                        string firstToken = rawName.Substring(0, spaceIndex);

                        var cleanedFirst = NormalizeName(firstToken);

                        var inputEnStarFirst = firstToken.ToUpper().Replace(" ", "*");
                        var inputEnNoSpaceFirst = firstToken.ToUpper().Replace(" ", "");
                        var inputArStarFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "*");
                        var inputArNoSpaceFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "");

                        bool hasTokenFirst = !string.IsNullOrWhiteSpace(cleanedFirst);

                        doctorsQuery =
                            from doc in _doctorRepository.GetAllAsNoTracking()
                            where doc.StatusId == 1
                            && !excludeSpecialistIds.Contains(doc.SpecialistId ?? 0)
                            && (
                                ((doc.FullName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst)) ||
                                ((doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst))
                            )
                            && (!input.GenderId.HasValue || doc.GenderId == input.GenderId)
                           
                            && (
                                input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
                            )
                              &&
       (
           !input.MedicalExaminationTypeId.HasValue ||
           _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
               .Any(m => m.DoctorId == doc.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId)
       )

                            select new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            };
                    }
                }






                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    var fuzzyKey = NormalizeForFuzzy(input.DoctorName);
                    var allDoctors = (await _doctorRepository.GetAllAsNoTracking()
     .Where(d => d.StatusId == 1 && d.SpecialistId== 912)
     .Select(d => new { d.Id, d.FullName, d.NickName, d.NickNameAr, d.FullNameAr })
     .ToListAsync()).AsEnumerable();

                    var matchedIds = allDoctors
      .SelectMany(d => new[]
      {
        new { d.Id, Name = NormalizeForFuzzy(d.FullName) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickName) },
        new { d.Id, Name = NormalizeForFuzzy(d.FullNameAr) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickNameAr) }
      })
      .Where(x => !string.IsNullOrEmpty(x.Name))
      .GroupBy(x => x.Id)
      .Select(g => new
      {
          Id = g.Key,
          Score = g.Max(x => Fuzz.TokenSetRatio(fuzzyKey, x.Name))
      })
      .Where(x => x.Score >= 65) // ⭐ 60–70 مناسب للعربي
      .OrderByDescending(x => x.Score)
      .Select(x => x.Id)
      .ToList();


                    if (matchedIds.Any())
                    {
                        doctorsQuery = _doctorRepository.GetAllAsNoTracking().Where(d => d.StatusId == 1 && d.SpecialistId== 912 &&
                         matchedIds.Contains(d.Id)
                         && !excludeSpecialistIds.Contains(d.SpecialistId ?? 0)
            && (!input.GenderId.HasValue || d.GenderId == input.GenderId)
         
            && (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == d.Id))
            && (!input.MedicalExaminationTypeId.HasValue ||
                _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Any(m => m.DoctorId == d.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId))
          )
                            .Select(doc => new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            })
                            ;
                    }
                }
                var topDoctorIds = await doctorsQuery
                     .Select(d => d.Id)
                     .Distinct()
                     .ToListAsync();
                //var relatedSpecs = _related_SpecRepository.GetAllAsNoTracking()
                //    .Where(rs => input.SpecialistId == null || rs.MainSpecID == input.SpecialistId).OrderBy(x => x.Id);
                var targetDate = input.AvalibleDate?.Date;
                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
                var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                     .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
                     .Select(v => v.DoctorID);
                //var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                //    .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
                //    .Select(v => v.ClinicID);
                doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
                IQueryable<int> availableDoctorIdsQuery = null;
                if (targetDate.HasValue)
                {
                    availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
                                              join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
                                              where d.Id == dayNo
                                                  && wd.HealthEntityDoctor != null
                                              select wd.HealthEntityDoctor.DoctorId;
                }
                int? effectiveCityId = input.CityId;
                bool hasOverrides = false;
                List<int> cityAreaIds = null;
                List<int> overrideAreaIds = null;
                if (input.AreaId.HasValue)
                {
                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
                        .AnyAsync(o => o.IsActive && o.RequestAreaId == input.AreaId.Value);

                    if (hasOverrides)
                    {
                        overrideAreaIds = await _areaOrderOverride.GetAllAsNoTracking()
                            .Where(o => o.IsActive && o.RequestAreaId == input.AreaId.Value)
                            .Select(o => o.AreaId)
                            .ToListAsync();

                        var areaIds = new List<int> { input.AreaId.Value };
                        areaIds.AddRange(overrideAreaIds);
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => areaIds.Contains(a.Id))
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();
                    }
                    else
                    {
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => a.Id == input.AreaId.Value)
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

                int? specialAreaId = input.AreaId;
                var raw = (input.DoctorName ?? "").Trim();



                var query =
                    from d in doctorsQuery
                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
                    where topDoctorIds.Contains(d.Id)
                          && h.HealthEntity.IsApproved == true
                          && (
                              effectiveCityId == null ||
                              (
                                  input.AreaId.HasValue
                                      ? (
                                          hasOverrides
                                              ? (h.HealthEntity.AreaId.HasValue && overrideAreaIds != null && overrideAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                              : (h.HealthEntity.AreaId.HasValue && cityAreaIds != null && cityAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                        )
                                      : (
                                          (effectiveCityId == 1 || effectiveCityId == 2)
                                              ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
                                              : h.HealthEntity.CityId == effectiveCityId
                                        )
                              )
                            )
                          && !_doctorVacationsRepository.GetAllAsNoTracking()
                              .Any(v => v.ClinicID == h.HealthEntityId
                                     && v.FromDate <= targetDate
                                     && v.ToDate >= targetDate)
                          && (!targetDate.HasValue || (availableDoctorIdsQuery != null && availableDoctorIdsQuery.Contains(d.Id)))
                    select new
                    {
                        d.Id,
                        DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
                        d.FullNameAr,
                        d.FullName,
                        d.GenderId,
                        d.Image,
                        d.SpecialistId,
                        d.SeniorityOrder,
                        d.NickName,
                        d.NickNameAr,

                        SpecialistName = d.SpecialistName,
                        SeniortyLevelName = d.SeniortyLevelName,
                        ClinicId = h.HealthEntity.Id,
                        h.HealthEntity.FixedFee,
                        Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
                        Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
                        Address = h.HealthEntity.Address ?? string.Empty,
                        AreaId = h.HealthEntity.AreaId,
                        AreaName = lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr,
                        CityName = lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr,
                        SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
                        ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
                        ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty,

                        AreaRank = hasOverrides
                            ? (_areaOrderOverride.GetAllAsNoTracking()
                                   .Where(o => o.IsActive
                                            && o.RequestAreaId == input.AreaId.Value
                                            && h.HealthEntity.AreaId.HasValue
                                            && o.AreaId == h.HealthEntity.AreaId.Value)
                                   .Select(o => (int?)o.Rank)
                                   .FirstOrDefault() ?? 999)
                            : 999,

                        NormDoctorName = (lang == "en"
                            ? (d.FullName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.FullNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*"))),
                        NormNickName = (lang == "en"
                            ? (d.NickName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.NickNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*")))

                    };



                if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                {
                    var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                        .Where(t => !t.Inactive &&
                                    t.DoctorWorkingDay != null &&
                                    t.DoctorWorkingDay.HealthEntityDoctor != null)
                        .GroupBy(t => new
                        {
                            t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
                            t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
                        })
                        .Select(g => new
                        {
                            g.Key.DoctorId,
                            g.Key.HealthEntityId,
                            MinFees = g.Min(t => t.Fees),
                            MaxFees = g.Max(t => t.Fees)
                        })
                        .Where(x =>
                       (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
                       (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
                         )
                        .ToListAsync();

                    var validPairs = doctorClinicFees
                        .Select(x => new { x.DoctorId, x.HealthEntityId })
                        .ToList();

                    var queryResult = await query.ToListAsync();

                    var filteredQuery = from item in queryResult
                                        join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
                                        select item;

                    query = filteredQuery.AsQueryable();
                }
                bool hasDoctorName = !string.IsNullOrWhiteSpace(input.DoctorName);

                var isArabicInput = Regex.IsMatch(raw, @"\p{IsArabic}");

                var orderedQuery = query
                        .OrderByDescending(x =>                         
                       x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                        .ThenBy(x => x.DoctorName ?? x.FullName ?? x.FullNameAr);


                var result = orderedQuery
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .AsEnumerable()
                    .Select(x =>
                    {
                        decimal minFees = 0;
                        decimal maxFees = 0;
                        string nickName;

                        if (x.NickName == null || x.NickName == "")
                        {
                            nickName = lang == "en" ? x.FullName : x.FullNameAr;
                        }
                        else
                        {
                            nickName = lang == "en" ? x.NickName : x.NickNameAr;
                        }

                        if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                        {
                            var fees = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                                .Where(t => !t.Inactive &&
                                           t.DoctorWorkingDay != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == x.Id &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == x.ClinicId)
                                .Select(t => t.Fees)
                                .ToList();
                            if (fees.Any())
                            {
                                minFees = fees.Min();
                                maxFees = fees.Max();
                            }
                        }
                        return new
                        {
                            x.Id,
                            x.ClinicId,
                            x.DoctorName,
                            x.GenderId,
                            x.Image,
                            NickName = nickName,
                            x.SpecialistId,
                            x.SpecialistName,
                            x.SeniortyLevelName,
                            x.Name,
                            x.FixedFee,
                            x.Phone,
                            x.Address,
                            x.AreaId,
                            x.AreaName,
                            x.CityName,
                            x.SubAreaName,
                            x.ClinicLatitude,
                            x.ClinicLongitude,
                            MinFees = minFees,
                            MaxFees = maxFees
                        };
                    })
                    .ToList();

                var doctorIds = result.Select(x => x.Id).ToList();
                //var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
                var doctorIdSet = new HashSet<int>(doctorIds);
                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                     .Where(m => doctorIdSet.Contains(m.DoctorId) && m.MedicalExaminationType != null)
                     .Select(m => new
                     {
                         m.DoctorId,
                         Type = new MedicalExamationTypeDto
                         {
                             Id = m.MedicalExaminationType.Id,
                             Name = m.MedicalExaminationType.Name ?? string.Empty,
                             Image = m.MedicalExaminationType.Image ?? string.Empty
                         }
                     })
                     .ToListAsync();
                // var specIdSet = new HashSet<int>(specIds);
                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                     .Where(ss => doctorIdSet.Contains(ss.DoctorId))
                     .Select(ss => new
                     {
                         DoctorId = ss.DoctorId,
                         Sub = new Sub_SpecialistList
                         {
                             Id = ss.SubSpecialistId,
                             Name = lang == "en"
                                 ? (ss.SubSpecialist.Name ?? string.Empty)
                                 : (ss.SubSpecialist.NameAr ?? string.Empty)
                         }
                     })
                     .ToListAsync();
                var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
                    .Where(r => doctorIdSet.Contains(r.DoctorId))
                    .GroupBy(r => r.DoctorId)
                    .Select(g => new
                    {
                        DoctorId = g.Key,
                        AverageRate = g.Average(x => x.Rate),
                        RateCount = g.Count()
                    })
                    .ToListAsync();
                var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
                    .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null)
                    .SelectMany(wd => wd.DoctorWorkingDayTimes
                        .Where(t => !t.Inactive &&
                                    (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
                                    (input.FeesTo == null || t.Fees <= input.FeesTo))
                        .Select(t => new
                        {
                            DoctorId = wd.HealthEntityDoctor.DoctorId,
                            ClinicId = wd.HealthEntityDoctor.HealthEntityId,
                            t.Fees
                        }))
                    .ToListAsync();
                var doctorClinicDayKeys = result
     .Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
     .ToHashSet();
                var doctorWorkingFees = workingDayData
                    .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
                    .GroupBy(x => (x.DoctorId, x.ClinicId))
                    .ToDictionary(g => g.Key, g => new
                    {
                        MinFee = g.Min(f => f.Fees),
                        MaxFee = g.Max(f => f.Fees)
                    });
                var finalList = result
     .Select(item =>
     {
         var subSpecialists = allSubSpecs
              .Where(x => x.DoctorId == item.Id)
               .Select(x => x.Sub)
             .ToList();
         var doctorRate = doctorRatings
             .FirstOrDefault(x => x.DoctorId == item.Id);
         var clinicFees = workingDayData
             .Where(x => x.ClinicId == item.ClinicId)
             .Select(x => x.Fees)
             .ToList();
         decimal minFee, maxFee;
         if (!clinicFees.Any())
         {
             var defaultFee = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                 .Join(
                     _doctorWorkingDayRepository.GetAllAsNoTracking(),
                     dwt => dwt.DoctorWorkingDayId,
                     wd => wd.Id,
                     (dwt, wd) => new { dwt, wd }
                 )
                 .Where(x => x.wd.HealthEntityDoctor != null
                     && x.wd.HealthEntityDoctor.DoctorId == item.Id
                     && x.wd.HealthEntityDoctor.HealthEntityId == item.ClinicId)
                 .Select(x => x.dwt.Fees)
                 .FirstOrDefault();

             minFee = maxFee = defaultFee;
         }
         else
         {
             minFee = clinicFees.Min();
             maxFee = clinicFees.Max();
         }
         return new DoctorSearchOutputDto
         {
             DoctorId = item.Id,
             GenderID = item.GenderId,
             DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
             NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
             SpecialityId = item.SpecialistId ?? 0,
             SpecialistName = item.SpecialistName ?? string.Empty,
             SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
             ClinicId = item.ClinicId,
             Image = BuildDoctorImageUrl(item.Image),
             FeesFrom = minFee,
             FeesTo = maxFee,
             Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
             IsFullyBooked = false,
             MedicalExamationTypes = allMedTypes
             .Where(x => x.DoctorId == item.Id && x.Type != null)
             .Select(x => new MedicalExamationTypeDto
             {
                 Id = x.Type.Id,
                 Name = x.Type.Name,
                 Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(x.Type.Image)
             })
             .ToList(),
             Sub_SpecialistList = subSpecialists,
             SubSpecialistName = subSpecialists
                 .Select(x => x.Name ?? string.Empty)
                 .ToList(),
             clinicDto = new GetDoctorClinicDto
             {
                 ClinicId = item.ClinicId,
                 Name = item.Name ?? string.Empty,
                 AreaName = item.AreaName ?? string.Empty,
                 Phone = item.Phone?.ToString() ?? string.Empty,
                 Address = item.Address ?? string.Empty,
                 FixedFee = minFee,
                 CityName = item.CityName ?? string.Empty,
                 SubAreaName = item.SubAreaName ?? string.Empty,
                 ClinicLatitude = item.ClinicLatitude ?? string.Empty,
                 ClinicLongitude = item.ClinicLongitude ?? string.Empty
             }
         };
     })
     .ToList();
                response.Data = new PagedResultDto<DoctorSearchOutputDto>
                {
                    Items = finalList,
                    TotalCount = result.Count
                };

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + " - " + ex.StackTrace;
            }
            return response;
        }
        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> physicalTherapy(DoctorSearchInputDtoDocotorSpecialist input, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
            if (input.CityId == 0) input.CityId = null;
            if (input.AreaId == 0) input.AreaId = null;
            if (input.GenderId == 0) input.GenderId = null;
            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;
            if (input.MedicalExaminationTypeId == 0) input.MedicalExaminationTypeId = null;

            try
            {
                var cleanedName = NormalizeName(input.DoctorName);
                var inputEnStar = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", "*");
                var inputEnNoSpace = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", string.Empty);
                var inputArStar = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", "*");
                var inputArNoSpace = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", string.Empty);
                var searchLen = (input.DoctorName ?? "")
      .Replace(" ", "")
      .Length;
                var rawInput = (input.DoctorName ?? "").ToUpper().Replace(" ", "");

                var inputWithE = rawInput.Replace("I", "E");
                var inputWithI = rawInput.Replace("E", "I");
                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);

                List<int> validSpecIds = new List<int>();

                var normSearch = cleanedName;



                
                var doctorsQuery =
       from doc in _doctorRepository.GetAllAsNoTracking()

       where doc.StatusId == 1 && doc.SpecialistId == 54 &&
      
       (
           string.IsNullOrWhiteSpace(input.DoctorName)
           ||
           (
               hasToken && (
                   ((doc.FullNameArNormalizedAll ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar)) ||

        (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithE)
    ||
    (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithI)
        ||


                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar))
                       ||
                         ((doc.FullName)
                       == cleanedName)
                        ||

                        ((doc.FullName)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullName.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickName)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickName)
                       == cleanedName)
                        ||


                         ((doc.NickName)
                       == cleanedName)
                        ||

                          ((doc.NickName)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickName)
                      .Contains(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickName)
                       == input.DoctorName) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                       .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar)) ||

                   ((doc.FullNameAr)
                       == cleanedName)
                        ||

                        ((doc.FullNameAr)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullNameAr.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
           ||
           (
               !hasToken && (
                   ((doc.FullName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "")
                       .Replace("*", "")
                       .Replace(" ", "")
                       .StartsWith(inputArNoSpace)) ||

                   ((doc.FullNameAr)
                       == cleanedName) ||

                        ((doc.FullNameAr)
                       .Contains(cleanedName)) ||
                       ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
       )
       &&
       (!input.GenderId.HasValue || doc.GenderId == input.GenderId)

       &&
       (
           input.SubSpecialistId == null ||
           input.SubSpecialistId.Count == 0 ||
           _doctorSubSpecialistRepository.GetAllAsNoTracking()
               .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
       )

       select new
       {
           doc.Id,
           doc.FullName,
           doc.FullNameAr,
           doc.NickName,
           doc.NickNameAr,
           doc.SeniorityLevelId,
           doc.GenderId,
           doc.StatusId,
           doc.SpecialistId,
           doc.Image,
           SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
           SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
           SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
       };

                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    string rawName = input.DoctorName.Trim();
                    int spaceIndex = rawName.IndexOf(' ');
                    if (spaceIndex > 0)
                    {
                        string firstToken = rawName.Substring(0, spaceIndex);

                        var cleanedFirst = NormalizeName(firstToken);

                        var inputEnStarFirst = firstToken.ToUpper().Replace(" ", "*");
                        var inputEnNoSpaceFirst = firstToken.ToUpper().Replace(" ", "");
                        var inputArStarFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "*");
                        var inputArNoSpaceFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "");

                        bool hasTokenFirst = !string.IsNullOrWhiteSpace(cleanedFirst);

                        doctorsQuery =
                            from doc in _doctorRepository.GetAllAsNoTracking()
                            where doc.StatusId == 1
                            && (
                                ((doc.FullName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst)) ||
                                ((doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst))
                            )
                            && (!input.GenderId.HasValue || doc.GenderId == input.GenderId)

                            && (
                                input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
                            )

                            select new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            };
                    }
                }






                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    var fuzzyKey = NormalizeForFuzzy(input.DoctorName);
                    var allDoctors = (await _doctorRepository.GetAllAsNoTracking()
     .Where(d => d.StatusId == 1 && d.SpecialistId == 912)
     .Select(d => new { d.Id, d.FullName, d.NickName, d.NickNameAr, d.FullNameAr })
     .ToListAsync()).AsEnumerable();

                    var matchedIds = allDoctors
      .SelectMany(d => new[]
      {
        new { d.Id, Name = NormalizeForFuzzy(d.FullName) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickName) },
        new { d.Id, Name = NormalizeForFuzzy(d.FullNameAr) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickNameAr) }
      })
      .Where(x => !string.IsNullOrEmpty(x.Name))
      .GroupBy(x => x.Id)
      .Select(g => new
      {
          Id = g.Key,
          Score = g.Max(x => Fuzz.TokenSetRatio(fuzzyKey, x.Name))
      })
      .Where(x => x.Score >= 65) // ⭐ 60–70 مناسب للعربي
      .OrderByDescending(x => x.Score)
      .Select(x => x.Id)
      .ToList();


                    if (matchedIds.Any())
                    {
                        doctorsQuery = _doctorRepository.GetAllAsNoTracking().Where(d => d.StatusId == 1 && d.SpecialistId == 54 &&
                         matchedIds.Contains(d.Id)
            && (!input.GenderId.HasValue || d.GenderId == input.GenderId)

            && (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == d.Id))
          )
                            .Select(doc => new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            })
                            ;
                    }
                }
                doctorsQuery = doctorsQuery.Where(d =>
                    !input.MedicalExaminationTypeId.HasValue ||
                    _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                        .Any(m => m.DoctorId == d.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId));

                var topDoctorIds = await doctorsQuery
                     .Select(d => d.Id)
                     .Distinct()
                     .ToListAsync();
                //var relatedSpecs = _related_SpecRepository.GetAllAsNoTracking()
                //    .Where(rs => input.SpecialistId == null || rs.MainSpecID == input.SpecialistId).OrderBy(x => x.Id);
                var targetDate = input.AvalibleDate?.Date;
                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
                var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                     .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
                     .Select(v => v.DoctorID);
                //var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                //    .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
                //    .Select(v => v.ClinicID);
                doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
                IQueryable<int> availableDoctorIdsQuery = null;
                if (targetDate.HasValue)
                {
                    availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
                                              join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
                                              where d.Id == dayNo
                                                  && wd.HealthEntityDoctor != null
                                              select wd.HealthEntityDoctor.DoctorId;
                }
                int? effectiveCityId = input.CityId;
                bool hasOverrides = false;
                List<int> cityAreaIds = null;
                List<int> overrideAreaIds = null;
                if (input.AreaId.HasValue)
                {
                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
                        .AnyAsync(o => o.IsActive && o.RequestAreaId == input.AreaId.Value);

                    if (hasOverrides)
                    {
                        overrideAreaIds = await _areaOrderOverride.GetAllAsNoTracking()
                            .Where(o => o.IsActive && o.RequestAreaId == input.AreaId.Value)
                            .Select(o => o.AreaId)
                            .ToListAsync();

                        var areaIds = new List<int> { input.AreaId.Value };
                        areaIds.AddRange(overrideAreaIds);
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => areaIds.Contains(a.Id))
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();
                    }
                    else
                    {
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => a.Id == input.AreaId.Value)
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

                int? specialAreaId = input.AreaId;
                var raw = (input.DoctorName ?? "").Trim();



                var query =
                    from d in doctorsQuery
                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
                    where topDoctorIds.Contains(d.Id)
                          && h.HealthEntity.IsApproved == true
                          && (
                              effectiveCityId == null ||
                              (
                                  input.AreaId.HasValue
                                      ? (
                                          hasOverrides
                                              ? (h.HealthEntity.AreaId.HasValue && overrideAreaIds != null && overrideAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                              : (h.HealthEntity.AreaId.HasValue && cityAreaIds != null && cityAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                        )
                                      : (
                                          (effectiveCityId == 1 || effectiveCityId == 2)
                                              ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
                                              : h.HealthEntity.CityId == effectiveCityId
                                        )
                              )
                            )
                          && !_doctorVacationsRepository.GetAllAsNoTracking()
                              .Any(v => v.ClinicID == h.HealthEntityId
                                     && v.FromDate <= targetDate
                                     && v.ToDate >= targetDate)
                          && (!targetDate.HasValue || (availableDoctorIdsQuery != null && availableDoctorIdsQuery.Contains(d.Id)))
                    select new
                    {
                        d.Id,
                        DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
                        d.FullNameAr,
                        d.FullName,
                        d.GenderId,
                        d.Image,
                        d.SpecialistId,
                        d.SeniorityOrder,
                        d.NickName,
                        d.NickNameAr,

                        SpecialistName = d.SpecialistName,
                        SeniortyLevelName = d.SeniortyLevelName,
                        ClinicId = h.HealthEntity.Id,
                        h.HealthEntity.FixedFee,
                        Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
                        Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
                        Address = h.HealthEntity.Address ?? string.Empty,
                        AreaId = h.HealthEntity.AreaId,
                        AreaName = lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr,
                        CityName = lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr,
                        SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
                        ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
                        ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty,

                        AreaRank = hasOverrides
                            ? (_areaOrderOverride.GetAllAsNoTracking()
                                   .Where(o => o.IsActive
                                            && o.RequestAreaId == input.AreaId.Value
                                            && h.HealthEntity.AreaId.HasValue
                                            && o.AreaId == h.HealthEntity.AreaId.Value)
                                   .Select(o => (int?)o.Rank)
                                   .FirstOrDefault() ?? 999)
                            : 999,

                        NormDoctorName = (lang == "en"
                            ? (d.FullName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.FullNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*"))),
                        NormNickName = (lang == "en"
                            ? (d.NickName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.NickNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*")))

                    };



                if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                {
                    var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                        .Where(t => !t.Inactive &&
                                    t.DoctorWorkingDay != null &&
                                    t.DoctorWorkingDay.HealthEntityDoctor != null)
                        .GroupBy(t => new
                        {
                            t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
                            t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
                        })
                        .Select(g => new
                        {
                            g.Key.DoctorId,
                            g.Key.HealthEntityId,
                            MinFees = g.Min(t => t.Fees),
                            MaxFees = g.Max(t => t.Fees)
                        })
                        .Where(x =>
                       (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
                       (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
                         )
                        .ToListAsync();

                    var validPairs = doctorClinicFees
                        .Select(x => new { x.DoctorId, x.HealthEntityId })
                        .ToList();

                    var queryResult = await query.ToListAsync();

                    var filteredQuery = from item in queryResult
                                        join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
                                        select item;

                    query = filteredQuery.AsQueryable();
                }
                bool hasDoctorName = !string.IsNullOrWhiteSpace(input.DoctorName);

                var isArabicInput = Regex.IsMatch(raw, @"\p{IsArabic}");

                var orderedQuery = query
                        .OrderByDescending(x =>
                       x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                        .ThenBy(x => x.DoctorName ?? x.FullName ?? x.FullNameAr);


                var result = orderedQuery
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .AsEnumerable()
                    .Select(x =>
                    {
                        decimal minFees = 0;
                        decimal maxFees = 0;
                        string nickName;

                        if (x.NickName == null || x.NickName == "")
                        {
                            nickName = lang == "en" ? x.FullName : x.FullNameAr;
                        }
                        else
                        {
                            nickName = lang == "en" ? x.NickName : x.NickNameAr;
                        }

                        if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                        {
                            var fees = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                                .Where(t => !t.Inactive &&
                                           t.DoctorWorkingDay != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == x.Id &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == x.ClinicId)
                                .Select(t => t.Fees)
                                .ToList();
                            if (fees.Any())
                            {
                                minFees = fees.Min();
                                maxFees = fees.Max();
                            }
                        }
                        return new
                        {
                            x.Id,
                            x.ClinicId,
                            x.DoctorName,
                            x.GenderId,
                            x.Image,
                            NickName = nickName,
                            x.SpecialistId,
                            x.SpecialistName,
                            x.SeniortyLevelName,
                            x.Name,
                            x.FixedFee,
                            x.Phone,
                            x.Address,
                            x.AreaId,
                            x.AreaName,
                            x.CityName,
                            x.SubAreaName,
                            x.ClinicLatitude,
                            x.ClinicLongitude,
                            MinFees = minFees,
                            MaxFees = maxFees
                        };
                    })
                    .ToList();

                var doctorIds = result.Select(x => x.Id).ToList();
                //var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
                var doctorIdSet = new HashSet<int>(doctorIds);
                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Where(m => doctorIdSet.Contains(m.DoctorId)
                                && m.MedicalExaminationType != null
                                && (!input.MedicalExaminationTypeId.HasValue || m.MedicalExaminationTypeId == input.MedicalExaminationTypeId.Value))
                    .Select(m => new
                    {
                        m.DoctorId,
                        Type = new MedicalExamationTypeDto
                        {
                            Id = m.MedicalExaminationType.Id,
                            Name = m.MedicalExaminationType.Name ?? string.Empty,
                            Image = m.MedicalExaminationType.Image ?? string.Empty
                        }
                    })
                    .ToListAsync();
                // var specIdSet = new HashSet<int>(specIds);
                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                     .Where(ss => doctorIdSet.Contains(ss.DoctorId))
                     .Select(ss => new
                     {
                         DoctorId = ss.DoctorId,
                         Sub = new Sub_SpecialistList
                         {
                             Id = ss.SubSpecialistId,
                             Name = lang == "en"
                                 ? (ss.SubSpecialist.Name ?? string.Empty)
                                 : (ss.SubSpecialist.NameAr ?? string.Empty)
                         }
                     })
                     .ToListAsync();
                var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
                    .Where(r => doctorIdSet.Contains(r.DoctorId))
                    .GroupBy(r => r.DoctorId)
                    .Select(g => new
                    {
                        DoctorId = g.Key,
                        AverageRate = g.Average(x => x.Rate),
                        RateCount = g.Count()
                    })
                    .ToListAsync();
                var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
                    .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null)
                    .SelectMany(wd => wd.DoctorWorkingDayTimes
                        .Where(t => !t.Inactive &&
                                    (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
                                    (input.FeesTo == null || t.Fees <= input.FeesTo))
                        .Select(t => new
                        {
                            DoctorId = wd.HealthEntityDoctor.DoctorId,
                            ClinicId = wd.HealthEntityDoctor.HealthEntityId,
                            t.Fees
                        }))
                    .ToListAsync();
                var doctorClinicDayKeys = result
     .Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
     .ToHashSet();
                var doctorWorkingFees = workingDayData
                    .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
                    .GroupBy(x => (x.DoctorId, x.ClinicId))
                    .ToDictionary(g => g.Key, g => new
                    {
                        MinFee = g.Min(f => f.Fees),
                        MaxFee = g.Max(f => f.Fees)
                    });
                var finalList = result
     .Select(item =>
     {
         var subSpecialists = allSubSpecs
              .Where(x => x.DoctorId == item.Id)
               .Select(x => x.Sub)
             .ToList();
         var doctorRate = doctorRatings
             .FirstOrDefault(x => x.DoctorId == item.Id);
         var clinicFees = workingDayData
             .Where(x => x.ClinicId == item.ClinicId)
             .Select(x => x.Fees)
             .ToList();
         decimal minFee, maxFee;
         if (!clinicFees.Any())
         {
             var defaultFee = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                 .Join(
                     _doctorWorkingDayRepository.GetAllAsNoTracking(),
                     dwt => dwt.DoctorWorkingDayId,
                     wd => wd.Id,
                     (dwt, wd) => new { dwt, wd }
                 )
                 .Where(x => x.wd.HealthEntityDoctor != null
                     && x.wd.HealthEntityDoctor.DoctorId == item.Id
                     && x.wd.HealthEntityDoctor.HealthEntityId == item.ClinicId)
                 .Select(x => x.dwt.Fees)
                 .FirstOrDefault();

             minFee = maxFee = defaultFee;
         }
         else
         {
             minFee = clinicFees.Min();
             maxFee = clinicFees.Max();
         }
         return new DoctorSearchOutputDto
         {
             DoctorId = item.Id,
             GenderID = item.GenderId,
             DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
             NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
             SpecialityId = item.SpecialistId ?? 0,
             SpecialistName = item.SpecialistName ?? string.Empty,
             SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
             ClinicId = item.ClinicId,
             Image = BuildDoctorImageUrl(item.Image),
             FeesFrom = minFee,
             FeesTo = maxFee,
             Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
             IsFullyBooked = false,
             MedicalExamationTypes = allMedTypes
             .Where(x => x.DoctorId == item.Id && x.Type != null)
             .Select(x => new MedicalExamationTypeDto
             {
                 Id = x.Type.Id,
                 Name = x.Type.Name,
                 Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(x.Type.Image)
             })
             .ToList(),
             Sub_SpecialistList = subSpecialists,
             SubSpecialistName = subSpecialists
                 .Select(x => x.Name ?? string.Empty)
                 .ToList(),
             clinicDto = new GetDoctorClinicDto
             {
                 ClinicId = item.ClinicId,
                 Name = item.Name ?? string.Empty,
                 AreaName = item.AreaName ?? string.Empty,
                 Phone = item.Phone?.ToString() ?? string.Empty,
                 Address = item.Address ?? string.Empty,
                 FixedFee = minFee,
                 CityName = item.CityName ?? string.Empty,
                 SubAreaName = item.SubAreaName ?? string.Empty,
                 ClinicLatitude = item.ClinicLatitude ?? string.Empty,
                 ClinicLongitude = item.ClinicLongitude ?? string.Empty
             }
         };
     })
     .ToList();
                response.Data = new PagedResultDto<DoctorSearchOutputDto>
                {
                    Items = finalList,
                    TotalCount = result.Count
                };

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + " - " + ex.StackTrace;
            }
            return response;
        }
        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> Psychotherapy(DoctorSearchInputDtoDocotorSpecialist input, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
            if (input.CityId == 0) input.CityId = null;
            if (input.AreaId == 0) input.AreaId = null;
            if (input.GenderId == 0) input.GenderId = null;
            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;
            if (input.MedicalExaminationTypeId == 0) input.MedicalExaminationTypeId = null;

            try
            {
                var cleanedName = NormalizeName(input.DoctorName);
                var inputEnStar = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", "*");
                var inputEnNoSpace = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", string.Empty);
                var inputArStar = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", "*");
                var inputArNoSpace = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", string.Empty);
                var searchLen = (input.DoctorName ?? "")
      .Replace(" ", "")
      .Length;
                var rawInput = (input.DoctorName ?? "").ToUpper().Replace(" ", "");

                var inputWithE = rawInput.Replace("I", "E");
                var inputWithI = rawInput.Replace("E", "I");
                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);

                List<int> validSpecIds = new List<int>();

                var normSearch = cleanedName;




                var doctorsQuery =
       from doc in _doctorRepository.GetAllAsNoTracking()

       where doc.StatusId == 1 && doc.SpecialistId == 58 &&

       (
           string.IsNullOrWhiteSpace(input.DoctorName)
           ||
           (
               hasToken && (
                   ((doc.FullNameArNormalizedAll ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar)) ||

        (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithE)
    ||
    (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithI)
        ||


                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar))
                       ||
                         ((doc.FullName)
                       == cleanedName)
                        ||

                        ((doc.FullName)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullName.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickName)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickName)
                       == cleanedName)
                        ||


                         ((doc.NickName)
                       == cleanedName)
                        ||

                          ((doc.NickName)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickName)
                      .Contains(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickName)
                       == input.DoctorName) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                       .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar)) ||

                   ((doc.FullNameAr)
                       == cleanedName)
                        ||

                        ((doc.FullNameAr)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullNameAr.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
           ||
           (
               !hasToken && (
                   ((doc.FullName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "")
                       .Replace("*", "")
                       .Replace(" ", "")
                       .StartsWith(inputArNoSpace)) ||

                   ((doc.FullNameAr)
                       == cleanedName) ||

                        ((doc.FullNameAr)
                       .Contains(cleanedName)) ||
                       ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
       )
       &&
       (!input.GenderId.HasValue || doc.GenderId == input.GenderId)

       &&
       (
           input.SubSpecialistId == null ||
           input.SubSpecialistId.Count == 0 ||
           _doctorSubSpecialistRepository.GetAllAsNoTracking()
               .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
       )

       select new
       {
           doc.Id,
           doc.FullName,
           doc.FullNameAr,
           doc.NickName,
           doc.NickNameAr,
           doc.SeniorityLevelId,
           doc.GenderId,
           doc.StatusId,
           doc.SpecialistId,
           doc.Image,
           SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
           SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
           SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
       };

                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    string rawName = input.DoctorName.Trim();
                    int spaceIndex = rawName.IndexOf(' ');
                    if (spaceIndex > 0)
                    {
                        string firstToken = rawName.Substring(0, spaceIndex);

                        var cleanedFirst = NormalizeName(firstToken);

                        var inputEnStarFirst = firstToken.ToUpper().Replace(" ", "*");
                        var inputEnNoSpaceFirst = firstToken.ToUpper().Replace(" ", "");
                        var inputArStarFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "*");
                        var inputArNoSpaceFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "");

                        bool hasTokenFirst = !string.IsNullOrWhiteSpace(cleanedFirst);

                        doctorsQuery =
                            from doc in _doctorRepository.GetAllAsNoTracking()
                            where doc.StatusId == 1
                            && (
                                ((doc.FullName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst)) ||
                                ((doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst))
                            )
                            && (!input.GenderId.HasValue || doc.GenderId == input.GenderId)

                            && (
                                input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
                            )

                            select new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            };
                    }
                }






                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    var fuzzyKey = NormalizeForFuzzy(input.DoctorName);
                    var allDoctors = (await _doctorRepository.GetAllAsNoTracking()
     .Where(d => d.StatusId == 1 && d.SpecialistId == 912)
     .Select(d => new { d.Id, d.FullName, d.NickName, d.NickNameAr, d.FullNameAr })
     .ToListAsync()).AsEnumerable();

                    var matchedIds = allDoctors
      .SelectMany(d => new[]
      {
        new { d.Id, Name = NormalizeForFuzzy(d.FullName) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickName) },
        new { d.Id, Name = NormalizeForFuzzy(d.FullNameAr) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickNameAr) }
      })
      .Where(x => !string.IsNullOrEmpty(x.Name))
      .GroupBy(x => x.Id)
      .Select(g => new
      {
          Id = g.Key,
          Score = g.Max(x => Fuzz.TokenSetRatio(fuzzyKey, x.Name))
      })
      .Where(x => x.Score >= 65) // ⭐ 60–70 مناسب للعربي
      .OrderByDescending(x => x.Score)
      .Select(x => x.Id)
      .ToList();


                    if (matchedIds.Any())
                    {
                        doctorsQuery = _doctorRepository.GetAllAsNoTracking().Where(d => d.StatusId == 1 && d.SpecialistId == 58 &&
                         matchedIds.Contains(d.Id)
            && (!input.GenderId.HasValue || d.GenderId == input.GenderId)

            && (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == d.Id))
          )
                            .Select(doc => new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            })
                            ;
                    }
                }
                doctorsQuery = doctorsQuery.Where(d =>
                    !input.MedicalExaminationTypeId.HasValue ||
                    _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                        .Any(m => m.DoctorId == d.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId));

                var topDoctorIds = await doctorsQuery
                     .Select(d => d.Id)
                     .Distinct()
                     .ToListAsync();
                //var relatedSpecs = _related_SpecRepository.GetAllAsNoTracking()
                //    .Where(rs => input.SpecialistId == null || rs.MainSpecID == input.SpecialistId).OrderBy(x => x.Id);
                var targetDate = input.AvalibleDate?.Date;
                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
                var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                     .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
                     .Select(v => v.DoctorID);
                //var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                //    .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
                //    .Select(v => v.ClinicID);
                doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
                IQueryable<int> availableDoctorIdsQuery = null;
                if (targetDate.HasValue)
                {
                    availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
                                              join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
                                              where d.Id == dayNo
                                                  && wd.HealthEntityDoctor != null
                                              select wd.HealthEntityDoctor.DoctorId;
                }
                int? effectiveCityId = input.CityId;
                bool hasOverrides = false;
                List<int> cityAreaIds = null;
                List<int> overrideAreaIds = null;
                if (input.AreaId.HasValue)
                {
                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
                        .AnyAsync(o => o.IsActive && o.RequestAreaId == input.AreaId.Value);

                    if (hasOverrides)
                    {
                        overrideAreaIds = await _areaOrderOverride.GetAllAsNoTracking()
                            .Where(o => o.IsActive && o.RequestAreaId == input.AreaId.Value)
                            .Select(o => o.AreaId)
                            .ToListAsync();

                        var areaIds = new List<int> { input.AreaId.Value };
                        areaIds.AddRange(overrideAreaIds);
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => areaIds.Contains(a.Id))
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();
                    }
                    else
                    {
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => a.Id == input.AreaId.Value)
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

                int? specialAreaId = input.AreaId;
                var raw = (input.DoctorName ?? "").Trim();



                var query =
                    from d in doctorsQuery
                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
                    where topDoctorIds.Contains(d.Id)
                          && h.HealthEntity.IsApproved == true
                          && (
                              effectiveCityId == null ||
                              (
                                  input.AreaId.HasValue
                                      ? (
                                          hasOverrides
                                              ? (h.HealthEntity.AreaId.HasValue && overrideAreaIds != null && overrideAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                              : (h.HealthEntity.AreaId.HasValue && cityAreaIds != null && cityAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                        )
                                      : (
                                          (effectiveCityId == 1 || effectiveCityId == 2)
                                              ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
                                              : h.HealthEntity.CityId == effectiveCityId
                                        )
                              )
                            )
                          && !_doctorVacationsRepository.GetAllAsNoTracking()
                              .Any(v => v.ClinicID == h.HealthEntityId
                                     && v.FromDate <= targetDate
                                     && v.ToDate >= targetDate)
                          && (!targetDate.HasValue || (availableDoctorIdsQuery != null && availableDoctorIdsQuery.Contains(d.Id)))
                    select new
                    {
                        d.Id,
                        DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
                        d.FullNameAr,
                        d.FullName,
                        d.GenderId,
                        d.Image,
                        d.SpecialistId,
                        d.SeniorityOrder,
                        d.NickName,
                        d.NickNameAr,

                        SpecialistName = d.SpecialistName,
                        SeniortyLevelName = d.SeniortyLevelName,
                        ClinicId = h.HealthEntity.Id,
                        h.HealthEntity.FixedFee,
                        Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
                        Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
                        Address = h.HealthEntity.Address ?? string.Empty,
                        AreaId = h.HealthEntity.AreaId,
                        AreaName = lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr,
                        CityName = lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr,
                        SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
                        ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
                        ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty,

                        AreaRank = hasOverrides
                            ? (_areaOrderOverride.GetAllAsNoTracking()
                                   .Where(o => o.IsActive
                                            && o.RequestAreaId == input.AreaId.Value
                                            && h.HealthEntity.AreaId.HasValue
                                            && o.AreaId == h.HealthEntity.AreaId.Value)
                                   .Select(o => (int?)o.Rank)
                                   .FirstOrDefault() ?? 999)
                            : 999,

                        NormDoctorName = (lang == "en"
                            ? (d.FullName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.FullNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*"))),
                        NormNickName = (lang == "en"
                            ? (d.NickName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.NickNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*")))

                    };



                if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                {
                    var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                        .Where(t => !t.Inactive &&
                                    t.DoctorWorkingDay != null &&
                                    t.DoctorWorkingDay.HealthEntityDoctor != null)
                        .GroupBy(t => new
                        {
                            t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
                            t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
                        })
                        .Select(g => new
                        {
                            g.Key.DoctorId,
                            g.Key.HealthEntityId,
                            MinFees = g.Min(t => t.Fees),
                            MaxFees = g.Max(t => t.Fees)
                        })
                        .Where(x =>
                       (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
                       (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
                         )
                        .ToListAsync();

                    var validPairs = doctorClinicFees
                        .Select(x => new { x.DoctorId, x.HealthEntityId })
                        .ToList();

                    var queryResult = await query.ToListAsync();

                    var filteredQuery = from item in queryResult
                                        join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
                                        select item;

                    query = filteredQuery.AsQueryable();
                }
                bool hasDoctorName = !string.IsNullOrWhiteSpace(input.DoctorName);

                var isArabicInput = Regex.IsMatch(raw, @"\p{IsArabic}");

                var orderedQuery = query
                        .OrderByDescending(x =>
                       x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                        .ThenBy(x => x.DoctorName ?? x.FullName ?? x.FullNameAr);


                var result = orderedQuery
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .AsEnumerable()
                    .Select(x =>
                    {
                        decimal minFees = 0;
                        decimal maxFees = 0;
                        string nickName;

                        if (x.NickName == null || x.NickName == "")
                        {
                            nickName = lang == "en" ? x.FullName : x.FullNameAr;
                        }
                        else
                        {
                            nickName = lang == "en" ? x.NickName : x.NickNameAr;
                        }

                        if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                        {
                            var fees = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                                .Where(t => !t.Inactive &&
                                           t.DoctorWorkingDay != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == x.Id &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == x.ClinicId)
                                .Select(t => t.Fees)
                                .ToList();
                            if (fees.Any())
                            {
                                minFees = fees.Min();
                                maxFees = fees.Max();
                            }
                        }
                        return new
                        {
                            x.Id,
                            x.ClinicId,
                            x.DoctorName,
                            x.GenderId,
                            x.Image,
                            NickName = nickName,
                            x.SpecialistId,
                            x.SpecialistName,
                            x.SeniortyLevelName,
                            x.Name,
                            x.FixedFee,
                            x.Phone,
                            x.Address,
                            x.AreaId,
                            x.AreaName,
                            x.CityName,
                            x.SubAreaName,
                            x.ClinicLatitude,
                            x.ClinicLongitude,
                            MinFees = minFees,
                            MaxFees = maxFees
                        };
                    })
                    .ToList();

                var doctorIds = result.Select(x => x.Id).ToList();
                //var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
                var doctorIdSet = new HashSet<int>(doctorIds);
                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Where(m => doctorIdSet.Contains(m.DoctorId)
                                && m.MedicalExaminationType != null
                                && (!input.MedicalExaminationTypeId.HasValue || m.MedicalExaminationTypeId == input.MedicalExaminationTypeId.Value))
                    .Select(m => new
                    {
                        m.DoctorId,
                        Type = new MedicalExamationTypeDto
                        {
                            Id = m.MedicalExaminationType.Id,
                            Name = m.MedicalExaminationType.Name ?? string.Empty,
                            Image = m.MedicalExaminationType.Image ?? string.Empty
                        }
                    })
                    .ToListAsync();
                // var specIdSet = new HashSet<int>(specIds);
                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                     .Where(ss => doctorIdSet.Contains(ss.DoctorId))
                     .Select(ss => new
                     {
                         DoctorId = ss.DoctorId,
                         Sub = new Sub_SpecialistList
                         {
                             Id = ss.SubSpecialistId,
                             Name = lang == "en"
                                 ? (ss.SubSpecialist.Name ?? string.Empty)
                                 : (ss.SubSpecialist.NameAr ?? string.Empty)
                         }
                     })
                     .ToListAsync();
                var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
                    .Where(r => doctorIdSet.Contains(r.DoctorId))
                    .GroupBy(r => r.DoctorId)
                    .Select(g => new
                    {
                        DoctorId = g.Key,
                        AverageRate = g.Average(x => x.Rate),
                        RateCount = g.Count()
                    })
                    .ToListAsync();
                var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
                    .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null)
                    .SelectMany(wd => wd.DoctorWorkingDayTimes
                        .Where(t => !t.Inactive &&
                                    (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
                                    (input.FeesTo == null || t.Fees <= input.FeesTo))
                        .Select(t => new
                        {
                            DoctorId = wd.HealthEntityDoctor.DoctorId,
                            ClinicId = wd.HealthEntityDoctor.HealthEntityId,
                            t.Fees
                        }))
                    .ToListAsync();
                var doctorClinicDayKeys = result
     .Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
     .ToHashSet();
                var doctorWorkingFees = workingDayData
                    .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
                    .GroupBy(x => (x.DoctorId, x.ClinicId))
                    .ToDictionary(g => g.Key, g => new
                    {
                        MinFee = g.Min(f => f.Fees),
                        MaxFee = g.Max(f => f.Fees)
                    });
                var finalList = result
     .Select(item =>
     {
         var subSpecialists = allSubSpecs
              .Where(x => x.DoctorId == item.Id)
               .Select(x => x.Sub)
             .ToList();
         var doctorRate = doctorRatings
             .FirstOrDefault(x => x.DoctorId == item.Id);
         var clinicFees = workingDayData
             .Where(x => x.ClinicId == item.ClinicId)
             .Select(x => x.Fees)
             .ToList();
         decimal minFee, maxFee;
         if (!clinicFees.Any())
         {
             var defaultFee = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                 .Join(
                     _doctorWorkingDayRepository.GetAllAsNoTracking(),
                     dwt => dwt.DoctorWorkingDayId,
                     wd => wd.Id,
                     (dwt, wd) => new { dwt, wd }
                 )
                 .Where(x => x.wd.HealthEntityDoctor != null
                     && x.wd.HealthEntityDoctor.DoctorId == item.Id
                     && x.wd.HealthEntityDoctor.HealthEntityId == item.ClinicId)
                 .Select(x => x.dwt.Fees)
                 .FirstOrDefault();

             minFee = maxFee = defaultFee;
         }
         else
         {
             minFee = clinicFees.Min();
             maxFee = clinicFees.Max();
         }
         return new DoctorSearchOutputDto
         {
             DoctorId = item.Id,
             GenderID = item.GenderId,
             DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
             NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
             SpecialityId = item.SpecialistId ?? 0,
             SpecialistName = item.SpecialistName ?? string.Empty,
             SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
             ClinicId = item.ClinicId,
             Image = BuildDoctorImageUrl(item.Image),
             FeesFrom = minFee,
             FeesTo = maxFee,
             Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
             IsFullyBooked = false,
             MedicalExamationTypes = allMedTypes
             .Where(x => x.DoctorId == item.Id && x.Type != null)
             .Select(x => new MedicalExamationTypeDto
             {
                 Id = x.Type.Id,
                 Name = x.Type.Name,
                 Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(x.Type.Image)
             })
             .ToList(),
             Sub_SpecialistList = subSpecialists,
             SubSpecialistName = subSpecialists
                 .Select(x => x.Name ?? string.Empty)
                 .ToList(),
             clinicDto = new GetDoctorClinicDto
             {
                 ClinicId = item.ClinicId,
                 Name = item.Name ?? string.Empty,
                 AreaName = item.AreaName ?? string.Empty,
                 Phone = item.Phone?.ToString() ?? string.Empty,
                 Address = item.Address ?? string.Empty,
                 FixedFee = minFee,
                 CityName = item.CityName ?? string.Empty,
                 SubAreaName = item.SubAreaName ?? string.Empty,
                 ClinicLatitude = item.ClinicLatitude ?? string.Empty,
                 ClinicLongitude = item.ClinicLongitude ?? string.Empty
             }
         };
     })
     .ToList();
                response.Data = new PagedResultDto<DoctorSearchOutputDto>
                {
                    Items = finalList,
                    TotalCount = result.Count
                };

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + " - " + ex.StackTrace;
            }
            return response;
        }

        public async Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> therapeuticNutrition(DoctorSearchInputDtoDocotorSpecialist input, string lang)
        {
            var response = new Response<PagedResultDto<DoctorSearchOutputDto>>();
            if (input.CityId == 0) input.CityId = null;
            if (input.AreaId == 0) input.AreaId = null;
            if (input.GenderId == 0) input.GenderId = null;
            if (input.SeniortyLevelId == 0) input.SeniortyLevelId = null;

            try
            {
                var cleanedName = NormalizeName(input.DoctorName);
                var inputEnStar = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", "*");
                var inputEnNoSpace = (input.DoctorName ?? string.Empty).Trim().ToUpper().Replace(" ", string.Empty);
                var inputArStar = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", "*");
                var inputArNoSpace = (input.DoctorName ?? string.Empty)
                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                    .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                    .Replace(" ", string.Empty);
                var searchLen = (input.DoctorName ?? "")
      .Replace(" ", "")
      .Length;
                var rawInput = (input.DoctorName ?? "").ToUpper().Replace(" ", "");

                var inputWithE = rawInput.Replace("I", "E");
                var inputWithI = rawInput.Replace("E", "I");
                var hasToken = !string.IsNullOrWhiteSpace(cleanedName);

                List<int> validSpecIds = new List<int>();

                var normSearch = cleanedName;




                var doctorsQuery =
       from doc in _doctorRepository.GetAllAsNoTracking()

       where doc.StatusId == 1 && doc.SpecialistId == 18 &&

       (
           string.IsNullOrWhiteSpace(input.DoctorName)
           ||
           (
               hasToken && (
                   ((doc.FullNameArNormalizedAll ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar)) ||

        (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithE)
    ||
    (doc.FullName ?? "")
        .ToUpper()
        .Replace(" ", "")
        .StartsWith(inputWithI)
        ||


                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputEnStar))
                       ||
                         ((doc.FullName)
                       == cleanedName)
                        ||

                        ((doc.FullName)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullName.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickName)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickName)
                       == cleanedName)
                        ||


                         ((doc.NickName)
                       == cleanedName)
                        ||

                          ((doc.NickName)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickName)
                      .Contains(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(inputEnStar))
                        ||

                        ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickName)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickName)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickName)
                       == input.DoctorName) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                       .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar)) ||

                   ((doc.FullNameAr)
                       == cleanedName)
                        ||

                        ((doc.FullNameAr)
                       .StartsWith(cleanedName)) ||

                   ((doc.FullNameAr.Replace(" ", ""))
                       == cleanedName) ||

                        ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
           ||
           (
               !hasToken && (
                   ((doc.FullName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.NickName ?? "")
                       .ToUpper()
                       .Replace(" ", "")
                       .StartsWith(inputEnNoSpace)) ||

                   ((doc.FullNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "")
                       .Replace("*", "")
                       .Replace(" ", "")
                       .StartsWith(inputArNoSpace)) ||

                   ((doc.FullNameAr)
                       == cleanedName) ||

                        ((doc.FullNameAr)
                       .Contains(cleanedName)) ||
                       ((doc.NickNameAr)
                       .StartsWith(cleanedName)) ||

                         ((doc.NickNameAr)
                       == cleanedName)
                        ||


                         ((doc.NickNameAr)
                       == cleanedName)
                        ||

                          ((doc.NickNameAr)
                      .Contains(cleanedName))
                        ||
                        ((doc.NickNameAr)
                      .Contains(inputArStar))
                        ||

                        ((doc.NickNameAr)
                       .StartsWith(inputArStar))
                        ||
                          ((doc.NickNameAr)
                       .StartsWith(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       .Contains(input.DoctorName))
                        ||

                        ((doc.NickNameAr)
                       == input.DoctorName)
                        ||
                   ((doc.NickNameAr ?? "")
                       .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                       .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                       .Replace(" ", "*")
                        .Replace(" ", "")
                       .Trim()
                       .StartsWith(inputArStar))
               )
           )
       )
       &&
       (!input.GenderId.HasValue || doc.GenderId == input.GenderId)

       &&
       (
           input.SubSpecialistId == null ||
           input.SubSpecialistId.Count == 0 ||
           _doctorSubSpecialistRepository.GetAllAsNoTracking()
               .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
       )
          && (!input.MedicalExaminationTypeId.HasValue ||
                _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Any(m => m.DoctorId == doc.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId))

       select new
       {
           doc.Id,
           doc.FullName,
           doc.FullNameAr,
           doc.NickName,
           doc.NickNameAr,
           doc.SeniorityLevelId,
           doc.GenderId,
           doc.StatusId,
           doc.SpecialistId,
           doc.Image,
           SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
           SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
           SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
       };

                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    string rawName = input.DoctorName.Trim();
                    int spaceIndex = rawName.IndexOf(' ');
                    if (spaceIndex > 0)
                    {
                        string firstToken = rawName.Substring(0, spaceIndex);

                        var cleanedFirst = NormalizeName(firstToken);

                        var inputEnStarFirst = firstToken.ToUpper().Replace(" ", "*");
                        var inputEnNoSpaceFirst = firstToken.ToUpper().Replace(" ", "");
                        var inputArStarFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "*");
                        var inputArNoSpaceFirst = firstToken
                            .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                            .Replace("ى", "ي").Replace("ة", "ه")
                            .Replace("ؤ", "و").Replace("ئ", "ي")
                            .Replace(" ", "");

                        bool hasTokenFirst = !string.IsNullOrWhiteSpace(cleanedFirst);

                        doctorsQuery =
                            from doc in _doctorRepository.GetAllAsNoTracking()
                            where doc.StatusId == 1
                            && (
                                ((doc.FullName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.NickName ?? "").ToUpper().Replace(" ", "*").StartsWith(inputEnStarFirst)) ||
                                ((doc.FullNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst)) ||
                                ((doc.NickNameAr ?? "")
                                    .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                    .Replace("ى", "ي").Replace("ة", "ه")
                                    .Replace("ؤ", "و").Replace("ئ", "ي")
                                    .Replace(" ", "*")
                                    .StartsWith(inputArStarFirst))
                            )
                            && (!input.GenderId.HasValue || doc.GenderId == input.GenderId)

                            && (
                                input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == doc.Id)
                            )
                               && (!input.MedicalExaminationTypeId.HasValue ||
                _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Any(m => m.DoctorId == doc.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId))

                            select new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            };
                    }
                }






                if (!doctorsQuery.Any() && !string.IsNullOrWhiteSpace(input.DoctorName))
                {
                    var fuzzyKey = NormalizeForFuzzy(input.DoctorName);
                    var allDoctors = (await _doctorRepository.GetAllAsNoTracking()
     .Where(d => d.StatusId == 1 && d.SpecialistId == 912)
     .Select(d => new { d.Id, d.FullName, d.NickName, d.NickNameAr, d.FullNameAr })
     .ToListAsync()).AsEnumerable();

                    var matchedIds = allDoctors
      .SelectMany(d => new[]
      {
        new { d.Id, Name = NormalizeForFuzzy(d.FullName) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickName) },
        new { d.Id, Name = NormalizeForFuzzy(d.FullNameAr) },
        new { d.Id, Name = NormalizeForFuzzy(d.NickNameAr) }
      })
      .Where(x => !string.IsNullOrEmpty(x.Name))
      .GroupBy(x => x.Id)
      .Select(g => new
      {
          Id = g.Key,
          Score = g.Max(x => Fuzz.TokenSetRatio(fuzzyKey, x.Name))
      })
      .Where(x => x.Score >= 65) // ⭐ 60–70 مناسب للعربي
      .OrderByDescending(x => x.Score)
      .Select(x => x.Id)
      .ToList();


                    if (matchedIds.Any())
                    {
                        doctorsQuery = _doctorRepository.GetAllAsNoTracking().Where(d => d.StatusId == 1 && d.SpecialistId == 18 &&
                         matchedIds.Contains(d.Id)
            && (!input.GenderId.HasValue || d.GenderId == input.GenderId)

            && (input.SubSpecialistId == null || input.SubSpecialistId.Count == 0 ||
                _doctorSubSpecialistRepository.GetAllAsNoTracking()
                    .Any(s => input.SubSpecialistId.Contains(s.SubSpecialistId) && s.DoctorId == d.Id))
                       && (!input.MedicalExaminationTypeId.HasValue ||
                _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                    .Any(m => m.DoctorId == d.Id && m.MedicalExaminationTypeId == input.MedicalExaminationTypeId))

          )

                            .Select(doc => new
                            {
                                doc.Id,
                                doc.FullName,
                                doc.FullNameAr,
                                doc.NickName,
                                doc.NickNameAr,
                                doc.SeniorityLevelId,
                                doc.GenderId,
                                doc.StatusId,
                                doc.SpecialistId,
                                doc.Image,
                                SpecialistName = lang == "en" ? doc.Specialist.Name : doc.Specialist.NameAr,
                                SeniortyLevelName = lang == "en" ? doc.SeniorityLevel.Name : doc.SeniorityLevel.NameAr,
                                SeniorityOrder = doc.SeniorityLevel.SeniorityOrder
                            })
                            ;
                    }
                }
                var topDoctorIds = await doctorsQuery
                     .Select(d => d.Id)
                     .Distinct()
                     .ToListAsync();
                //var relatedSpecs = _related_SpecRepository.GetAllAsNoTracking()
                //    .Where(rs => input.SpecialistId == null || rs.MainSpecID == input.SpecialistId).OrderBy(x => x.Id);
                var targetDate = input.AvalibleDate?.Date;
                var dayNo = targetDate.HasValue ? (int)targetDate.Value.DayOfWeek : -1;
                var vacsDocQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                     .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID == null)
                     .Select(v => v.DoctorID);
                //var vacsClinicQuery = _doctorVacationsRepository.GetAllAsNoTracking()
                //    .Where(a => a.FromDate <= targetDate && a.ToDate >= targetDate && a.ClinicID != null)
                //    .Select(v => v.ClinicID);
                doctorsQuery = doctorsQuery.Where(d => !vacsDocQuery.Contains(d.Id));
                IQueryable<int> availableDoctorIdsQuery = null;
                if (targetDate.HasValue)
                {
                    availableDoctorIdsQuery = from wd in _doctorWorkingDayRepository.GetAllAsNoTracking()
                                              join d in _dayRepository.GetAllAsNoTracking() on wd.DayId equals d.Id
                                              where d.Id == dayNo
                                                  && wd.HealthEntityDoctor != null
                                              select wd.HealthEntityDoctor.DoctorId;
                }
                int? effectiveCityId = input.CityId;
                bool hasOverrides = false;
                List<int> cityAreaIds = null;
                List<int> overrideAreaIds = null;
                if (input.AreaId.HasValue)
                {
                    hasOverrides = await _areaOrderOverride.GetAllAsNoTracking()
                        .AnyAsync(o => o.IsActive && o.RequestAreaId == input.AreaId.Value);

                    if (hasOverrides)
                    {
                        overrideAreaIds = await _areaOrderOverride.GetAllAsNoTracking()
                            .Where(o => o.IsActive && o.RequestAreaId == input.AreaId.Value)
                            .Select(o => o.AreaId)
                            .ToListAsync();

                        var areaIds = new List<int> { input.AreaId.Value };
                        areaIds.AddRange(overrideAreaIds);
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => areaIds.Contains(a.Id))
                            .Select(a => (int?)a.CityId)
                            .FirstOrDefaultAsync();
                    }
                    else
                    {
                        effectiveCityId = await _areaRepository.GetAllAsNoTracking()
                            .Where(a => a.Id == input.AreaId.Value)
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

                int? specialAreaId = input.AreaId;
                var raw = (input.DoctorName ?? "").Trim();



                var query =
                    from d in doctorsQuery
                    join h in _healthEntityDoctorRepository.GetAllAsNoTracking() on d.Id equals h.DoctorId
                    where topDoctorIds.Contains(d.Id)
                          && h.HealthEntity.IsApproved == true
                          && (
                              effectiveCityId == null ||
                              (
                                  input.AreaId.HasValue
                                      ? (
                                          hasOverrides
                                              ? (h.HealthEntity.AreaId.HasValue && overrideAreaIds != null && overrideAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                              : (h.HealthEntity.AreaId.HasValue && cityAreaIds != null && cityAreaIds.Contains(h.HealthEntity.AreaId.Value))
                                        )
                                      : (
                                          (effectiveCityId == 1 || effectiveCityId == 2)
                                              ? (h.HealthEntity.CityId == 1 || h.HealthEntity.CityId == 2)
                                              : h.HealthEntity.CityId == effectiveCityId
                                        )
                              )
                            )
                          && !_doctorVacationsRepository.GetAllAsNoTracking()
                              .Any(v => v.ClinicID == h.HealthEntityId
                                     && v.FromDate <= targetDate
                                     && v.ToDate >= targetDate)
                          && (!targetDate.HasValue || (availableDoctorIdsQuery != null && availableDoctorIdsQuery.Contains(d.Id)))
                    select new
                    {
                        d.Id,
                        DoctorName = lang == "en" ? d.FullName : d.FullNameAr,
                        d.FullNameAr,
                        d.FullName,
                        d.GenderId,
                        d.Image,
                        d.SpecialistId,
                        d.SeniorityOrder,
                        d.NickName,
                        d.NickNameAr,

                        SpecialistName = d.SpecialistName,
                        SeniortyLevelName = d.SeniortyLevelName,
                        ClinicId = h.HealthEntity.Id,
                        h.HealthEntity.FixedFee,
                        Name = lang == "en" ? h.HealthEntity.Name ?? string.Empty : h.HealthEntity.NameAr ?? string.Empty,
                        Phone = h.HealthEntity.HealthEntityPhones.FirstOrDefault().Phone ?? string.Empty,
                        Address = h.HealthEntity.Address ?? string.Empty,
                        AreaId = h.HealthEntity.AreaId,
                        AreaName = lang == "en" ? h.HealthEntity.Area.Name : h.HealthEntity.Area.NameAr,
                        CityName = lang == "en" ? h.HealthEntity.City.Name : h.HealthEntity.City.NameAr,
                        SubAreaName = h.HealthEntity.SubArea != null ? (lang == "en" ? h.HealthEntity.SubArea.NameEn : h.HealthEntity.SubArea.NameAr) : string.Empty,
                        ClinicLatitude = h.HealthEntity.Latitude ?? string.Empty,
                        ClinicLongitude = h.HealthEntity.Longitude ?? string.Empty,

                        AreaRank = hasOverrides
                            ? (_areaOrderOverride.GetAllAsNoTracking()
                                   .Where(o => o.IsActive
                                            && o.RequestAreaId == input.AreaId.Value
                                            && h.HealthEntity.AreaId.HasValue
                                            && o.AreaId == h.HealthEntity.AreaId.Value)
                                   .Select(o => (int?)o.Rank)
                                   .FirstOrDefault() ?? 999)
                            : 999,

                        NormDoctorName = (lang == "en"
                            ? (d.FullName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.FullNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*"))),
                        NormNickName = (lang == "en"
                            ? (d.NickName ?? string.Empty).Trim().ToUpper().Replace(" ", "*")
                            : ((d.NickNameAr ?? string.Empty)
                                .Replace("أ", "ا").Replace("إ", "ا").Replace("آ", "ا")
                                .Replace("ى", "ي").Replace("ة", "ه").Replace("ؤ", "و").Replace("ئ", "ي")
                                .Replace(" ", "*")))

                    };



                if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                {
                    var doctorClinicFees = await _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                        .Where(t => !t.Inactive &&
                                    t.DoctorWorkingDay != null &&
                                    t.DoctorWorkingDay.HealthEntityDoctor != null)
                        .GroupBy(t => new
                        {
                            t.DoctorWorkingDay.HealthEntityDoctor.DoctorId,
                            t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId
                        })
                        .Select(g => new
                        {
                            g.Key.DoctorId,
                            g.Key.HealthEntityId,
                            MinFees = g.Min(t => t.Fees),
                            MaxFees = g.Max(t => t.Fees)
                        })
                        .Where(x =>
                       (input.FeesFrom == null || x.MinFees >= input.FeesFrom.Value) &&
                       (input.FeesTo == null || x.MaxFees <= input.FeesTo.Value)
                         )
                        .ToListAsync();

                    var validPairs = doctorClinicFees
                        .Select(x => new { x.DoctorId, x.HealthEntityId })
                        .ToList();

                    var queryResult = await query.ToListAsync();

                    var filteredQuery = from item in queryResult
                                        join valid in validPairs on new { item.Id, item.ClinicId } equals new { Id = valid.DoctorId, ClinicId = valid.HealthEntityId }
                                        select item;

                    query = filteredQuery.AsQueryable();
                }
                bool hasDoctorName = !string.IsNullOrWhiteSpace(input.DoctorName);

                var isArabicInput = Regex.IsMatch(raw, @"\p{IsArabic}");

                var orderedQuery = query
                        .OrderByDescending(x =>
                       x.SeniorityOrder ?? 999)
                        .ThenBy(x => x.AreaRank)
                        .ThenBy(x => x.DoctorName ?? x.FullName ?? x.FullNameAr);


                var result = orderedQuery
                    .Skip(input.SkipCount)
                    .Take(input.MaxResultCount)
                    .AsEnumerable()
                    .Select(x =>
                    {
                        decimal minFees = 0;
                        decimal maxFees = 0;
                        string nickName;

                        if (x.NickName == null || x.NickName == "")
                        {
                            nickName = lang == "en" ? x.FullName : x.FullNameAr;
                        }
                        else
                        {
                            nickName = lang == "en" ? x.NickName : x.NickNameAr;
                        }

                        if (input.FeesFrom.HasValue || input.FeesTo.HasValue)
                        {
                            var fees = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                                .Where(t => !t.Inactive &&
                                           t.DoctorWorkingDay != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor != null &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.DoctorId == x.Id &&
                                           t.DoctorWorkingDay.HealthEntityDoctor.HealthEntityId == x.ClinicId)
                                .Select(t => t.Fees)
                                .ToList();
                            if (fees.Any())
                            {
                                minFees = fees.Min();
                                maxFees = fees.Max();
                            }
                        }
                        return new
                        {
                            x.Id,
                            x.ClinicId,
                            x.DoctorName,
                            x.GenderId,
                            x.Image,
                            NickName = nickName,
                            x.SpecialistId,
                            x.SpecialistName,
                            x.SeniortyLevelName,
                            x.Name,
                            x.FixedFee,
                            x.Phone,
                            x.Address,
                            x.AreaId,
                            x.AreaName,
                            x.CityName,
                            x.SubAreaName,
                            x.ClinicLatitude,
                            x.ClinicLongitude,
                            MinFees = minFees,
                            MaxFees = maxFees
                        };
                    })
                    .ToList();

                var doctorIds = result.Select(x => x.Id).ToList();
                //var specIds = result.Select(x => x.SpecialistId ?? 0).ToList();
                var doctorIdSet = new HashSet<int>(doctorIds);
                var allMedTypes = await _doctorMedicalExaminationTypeRepository.GetAllAsNoTracking()
                     .Where(m => doctorIdSet.Contains(m.DoctorId) && m.MedicalExaminationType != null)
                     .Select(m => new
                     {
                         m.DoctorId,
                         Type = new MedicalExamationTypeDto
                         {
                             Id = m.MedicalExaminationType.Id,
                             Name = m.MedicalExaminationType.Name ?? string.Empty,
                             Image = m.MedicalExaminationType.Image ?? string.Empty
                         }
                     })
                     .ToListAsync();
                // var specIdSet = new HashSet<int>(specIds);
                var allSubSpecs = await _doctorSubSpecialistRepository.GetAllAsNoTracking()
                     .Where(ss => doctorIdSet.Contains(ss.DoctorId))
                     .Select(ss => new
                     {
                         DoctorId = ss.DoctorId,
                         Sub = new Sub_SpecialistList
                         {
                             Id = ss.SubSpecialistId,
                             Name = lang == "en"
                                 ? (ss.SubSpecialist.Name ?? string.Empty)
                                 : (ss.SubSpecialist.NameAr ?? string.Empty)
                         }
                     })
                     .ToListAsync();
                var doctorRatings = await _docRateRepository.GetAllAsNoTracking()
                    .Where(r => doctorIdSet.Contains(r.DoctorId))
                    .GroupBy(r => r.DoctorId)
                    .Select(g => new
                    {
                        DoctorId = g.Key,
                        AverageRate = g.Average(x => x.Rate),
                        RateCount = g.Count()
                    })
                    .ToListAsync();
                var workingDayData = await _doctorWorkingDayRepository.GetAllAsNoTracking()
                    .Where(wd => wd.DayId == dayNo && wd.HealthEntityDoctor != null)
                    .SelectMany(wd => wd.DoctorWorkingDayTimes
                        .Where(t => !t.Inactive &&
                                    (input.FeesFrom == null || t.Fees >= input.FeesFrom) &&
                                    (input.FeesTo == null || t.Fees <= input.FeesTo))
                        .Select(t => new
                        {
                            DoctorId = wd.HealthEntityDoctor.DoctorId,
                            ClinicId = wd.HealthEntityDoctor.HealthEntityId,
                            t.Fees
                        }))
                    .ToListAsync();
                var doctorClinicDayKeys = result
     .Select(r => (DoctorId: r.Id, ClinicId: r.ClinicId))
     .ToHashSet();
                var doctorWorkingFees = workingDayData
                    .Where(x => doctorClinicDayKeys.Contains((x.DoctorId, x.ClinicId)))
                    .GroupBy(x => (x.DoctorId, x.ClinicId))
                    .ToDictionary(g => g.Key, g => new
                    {
                        MinFee = g.Min(f => f.Fees),
                        MaxFee = g.Max(f => f.Fees)
                    });
                var finalList = result
     .Select(item =>
     {
         var subSpecialists = allSubSpecs
              .Where(x => x.DoctorId == item.Id)
               .Select(x => x.Sub)
             .ToList();
         var doctorRate = doctorRatings
             .FirstOrDefault(x => x.DoctorId == item.Id);
         var clinicFees = workingDayData
             .Where(x => x.ClinicId == item.ClinicId)
             .Select(x => x.Fees)
             .ToList();
         decimal minFee, maxFee;
         if (!clinicFees.Any())
         {
             var defaultFee = _doctorWorkingDayTimeRepository.GetAllAsNoTracking()
                 .Join(
                     _doctorWorkingDayRepository.GetAllAsNoTracking(),
                     dwt => dwt.DoctorWorkingDayId,
                     wd => wd.Id,
                     (dwt, wd) => new { dwt, wd }
                 )
                 .Where(x => x.wd.HealthEntityDoctor != null
                     && x.wd.HealthEntityDoctor.DoctorId == item.Id
                     && x.wd.HealthEntityDoctor.HealthEntityId == item.ClinicId)
                 .Select(x => x.dwt.Fees)
                 .FirstOrDefault();

             minFee = maxFee = defaultFee;
         }
         else
         {
             minFee = clinicFees.Min();
             maxFee = clinicFees.Max();
         }
         return new DoctorSearchOutputDto
         {
             DoctorId = item.Id,
             GenderID = item.GenderId,
             DoctorName = item.DoctorName?.Replace("*", " ") ?? string.Empty,
             NickName = item.NickName?.Replace("*", " ") ?? string.Empty,
             SpecialityId = item.SpecialistId ?? 0,
             SpecialistName = item.SpecialistName ?? string.Empty,
             SeniortyLevelName = item.SeniortyLevelName ?? string.Empty,
             ClinicId = item.ClinicId,
             Image = BuildDoctorImageUrl(item.Image),
             FeesFrom = minFee,
             FeesTo = maxFee,
             Rate = doctorRate != null ? Convert.ToDecimal(doctorRate.AverageRate) : 5,
             IsFullyBooked = false,
             MedicalExamationTypes = allMedTypes
             .Where(x => x.DoctorId == item.Id && x.Type != null)
             .Select(x => new MedicalExamationTypeDto
             {
                 Id = x.Type.Id,
                 Name = x.Type.Name,
                 Image = SalamTech.BLL.Extensions.ImagePathHelper.ToBlobImageUrl(x.Type.Image)
             })
             .ToList(),
             Sub_SpecialistList = subSpecialists,
             SubSpecialistName = subSpecialists
                 .Select(x => x.Name ?? string.Empty)
                 .ToList(),
             clinicDto = new GetDoctorClinicDto
             {
                 ClinicId = item.ClinicId,
                 Name = item.Name ?? string.Empty,
                 AreaName = item.AreaName ?? string.Empty,
                 Phone = item.Phone?.ToString() ?? string.Empty,
                 Address = item.Address ?? string.Empty,
                 FixedFee = minFee,
                 CityName = item.CityName ?? string.Empty,
                 SubAreaName = item.SubAreaName ?? string.Empty,
                 ClinicLatitude = item.ClinicLatitude ?? string.Empty,
                 ClinicLongitude = item.ClinicLongitude ?? string.Empty
             }
         };
     })
     .ToList();
                response.Data = new PagedResultDto<DoctorSearchOutputDto>
                {
                    Items = finalList,
                    TotalCount = result.Count
                };

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message + " - " + ex.StackTrace;
            }
            return response;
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
    }
}
