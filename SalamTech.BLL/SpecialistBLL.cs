using AutoMapper;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Localization;
using System.Text;
using System.Threading.Tasks;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;

namespace SalamTech.BLL
{
    public class SpecialistBLL : BaseBLL, ISpecialistBLL
    {

        private IRepository<Specialist> _specialistRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public SpecialistBLL(IRepository<Specialist> specialistRepository, IMapper mapper, IUnitOfWork unitOfWork) : base(mapper)
        {
            _specialistRepository = specialistRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<IResponse<List<GetSpecialistDto>>> GetSpecialist(string lang)
        {
            var response = new Response<List<GetSpecialistDto>>();
            var specialists = await _specialistRepository.GetAllAsNoTracking()
                .Where(o => o.ParentId == null && o.Inactive == false)
                .OrderBy(o => lang == "ar" ? o.NameAr : o.Name)
                .ToListAsync();

            response.Data = _mapper.Map<List<GetSpecialistDto>>(specialists, opts => opts.Items["Lang"] = lang);
            return response;

        }
        public async Task<IResponse<List<GetSubSpecialistDto>>> GetSubSpecialist(string lang)
        {
            var response = new Response<List<GetSubSpecialistDto>>();
            try
            {
                // جلب كل التخصصات الفرعية
                var specialists = await _specialistRepository
                    .GetAll()
                    .Where(o => o.ParentId != null && o.Inactive == false)
                    .ToListAsync();

                // بناء قائمة GetSubSpecialistDto بدون استخدام AutoMapper
                var subSpecialists = specialists.Select(specialist =>
                {
                    // جلب التخصص الرئيسي باستخدام ParentId
                    var mainSpeciality = _specialistRepository.GetById(specialist.ParentId.Value);

                    return new GetSubSpecialistDto
                    {
                        Id = specialist.Id,
                        Name = lang == "ar" ? specialist.NameAr : specialist.Name,
                        MainSpeciality = mainSpeciality != null
                            ? (lang == "ar" ? mainSpeciality.NameAr : mainSpeciality.Name)
                            : "Unknown", // أو أي قيمة افتراضية في حال عدم وجود تخصص رئيسي
                        Image = specialist.Image,
                        inactive = specialist.Inactive
                    };
                })
                .OrderBy(a => a.Name) // ترتيب حسب الاسم
                .ToList();

                response.Data = subSpecialists;
            }
            catch (Exception ex)
            {
                // التعامل مع الأخطاء
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }


        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new Specialist. </summary>
        ///
        /// <param name="specialistDto">  The specialist dto. </param>
        ///
        /// <returns>    SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetSpecialistDto>> Create(CreateSpecialistDto specialistDto)
        {
            var validator = new SpecialistDtoValidation();
            var result = validator.Validate(specialistDto);

            var response = new Response<GetSpecialistDto>();
            if (result.IsValid)
            {
                specialistDto.Inactive = false;

                var outputEntity = await _specialistRepository.AddAsync(_mapper.Map<Specialist>(specialistDto));

                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetSpecialistDto>(outputEntity.Entity);
            }
            else
            {
                response.Success = false;
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.MessageCode = 404;
                response.Message = errorMessages;
            }
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given specialistdto. </summary>
        ///
        /// <param name="specialistdto">  The specialist dto. </param>
        ///
        /// <returns>   SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetSpecialistDto>> Update(UpdateSpecialistDto specialistDto)
        {
            var response = new Response<GetSpecialistDto>();
            var validator = new UpdateSpecialistDtoValidation();
            var result = validator.Validate(specialistDto);

            if (result.IsValid)
            {
                _specialistRepository.DisableFilter("InActive");
                var specialist = await _specialistRepository.GetByIdAsync(specialistDto.Id);
                specialist = _mapper.Map(specialistDto, specialist);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetSpecialistDto>(specialist);
            }
            else
            {
                response.Success = false;
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Message = errorMessages;
            }
            return response;
        }

        public async Task<IResponse<List<GetSpecialistDto>>> GetSubSpecialistBySpecial(int specialId, int? usertypeID, string lang)
        {
            var response = new Response<List<GetSpecialistDto>>();
            _specialistRepository.DisableFilter("InActive");
            var specialists =  _specialistRepository.Where(sp => sp.ParentId != null);
            if (usertypeID.HasValue)
            {
                if (usertypeID.Value == 3)
                {
                    specialists =  _specialistRepository.Where(sp => sp.Inactive == false && sp.ShowToPatient==true);

                }
                if (specialId > 0)
                    specialists = specialists.Where(sp => sp.ParentId == specialId);
                response.Data = _mapper.Map<List<GetSpecialistDto>>(specialists, opts => opts.Items["Lang"] = lang).OrderBy(a => a.Name).ToList();
            }
            return response;
        }

        /// <summary>   Creates a new SubSpecialist. </summary>
        ///
        /// <param name="specialistDto">  The specialist dto. </param>
        ///
        /// <returns>    SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetSpecialistDto>> CreateSubSpecialist(CreateSpecialistDto specialistDto)
        {
            var validator = new SubSpecialistDtoValidation();
            var result = validator.Validate(specialistDto);

            var response = new Response<GetSpecialistDto>();
            if (result.IsValid)
            {
                specialistDto.Inactive = false;
                var outputEntity = await _specialistRepository.AddAsync(_mapper.Map<Specialist>(specialistDto));

                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetSpecialistDto>(outputEntity.Entity);
            }
            else
            {
                response.Success = false;
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.MessageCode = 404;
                response.Message = errorMessages;
            }
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given specialistdto. </summary>
        ///
        /// <param name="specialistdto">  The specialist dto. </param>
        ///
        /// <returns>   SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetSpecialistDto>> UpdateSubSpecialist(UpdateSpecialistDto specialistDto)
        {
            var response = new Response<GetSpecialistDto>();
            var validator = new UpdateSubSpecialistDtoValidation();
            var result = validator.Validate(specialistDto);

            if (result.IsValid)
            {
                _specialistRepository.DisableFilter("InActive");
                var specialist = await _specialistRepository.GetByIdAsync(specialistDto.Id);
                specialist = _mapper.Map(specialistDto, specialist);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetSpecialistDto>(specialist);
            }
            else
            {
                response.Success = false;
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Message = errorMessages;
            }
            return response;
        }

        public async Task<IResponse<PagedResultDto<GetAllSpecialistsDto>>> GetAllSpecialistsPagedList(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetAllSpecialistsDto>>();
            var result = GetPagedList<GetAllSpecialistsDto, Specialist, long>(pagedDto, _specialistRepository, x => x.Id, x => x.ParentId == null && x.Inactive == false);
            response.Data = result;
            return response;
        }

        public async Task<IResponse<GetSpecialist>> GetSpecialistById(int Id)
        {
            var response = new Response<GetSpecialist>();
            try
            {
                var outputEntity = await _specialistRepository.GetAsync(us => us.Id == Id && us.Inactive == false);
                response.Data = _mapper.Map<GetSpecialist>(outputEntity);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<PagedResultDto<GetSpecialist>>> GetAllSubSpecialistsPagedList(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetSpecialist>>();
            var result = GetPagedList<GetSpecialist, Specialist, long>(pagedDto, _specialistRepository, x => x.Id, x => x.ParentId != null && x.Inactive == false);
            response.Data = result;
            return response;
        }

        public async Task<IResponse<List<GetSpecialistDto>>> GetTop10Specialist(string lang)
        {
            var response = new Response<List<GetSpecialistDto>>();
            try
            {
                var roles = Enum.GetValues(typeof(mainSpec)).Cast<mainSpec>()
          .Select(r => new { Value = (int)r, Name = r.ToString() }).OrderBy(a => a.Name).ToList();
                // var sp= roles.Select(a=>a.Value).ToList();
                var Spec = (from s in _specialistRepository.GetAll().ToList()
                            join r in roles on s.Id equals r.Value
                            select new { s, r }).OrderBy(a => a.r.Name).Select(a => a.s).ToList();
                var lst = _mapper.Map<List<GetSpecialistDto>>(Spec, opts => opts.Items["Lang"] = lang).ToList();
                lst.Add(new GetSpecialistDto
                {
                    Id = -1,
                    Name = lang == "en" ? "More" : "المزيد",
                    Image = "/Images/Specialist/More.png"
                });
                response.Data = lst;
                response.Success = true;
            }
            catch (Exception ex)
            {

                response.Success = false;
            }

            return response;
        }

        public async Task<IResponse<List<GetListOfSpecialistDto>>> GetListOfSpecialist(string lang)
        {
            var response = new Response<List<GetListOfSpecialistDto>>();
            var specialists = await _specialistRepository.GetAll().Where(o => o.ParentId == null && o.Inactive == false).ToListAsync();

            response.Data = _mapper.Map<List<GetListOfSpecialistDto>>(specialists, opts => opts.Items["Lang"] = lang).OrderBy(a => a.Name).ToList();
            return response;
        }

        public async Task<IResponse<List<GetListOfSubSpecialistDto>>> GetListOfSubSpecialist(int specialId, string lang)
        {
            var response = new Response<List<GetListOfSubSpecialistDto>>();

            try
            {
                if (specialId == 0)
                {
                    // جلب كل التخصصات الفرعية
                    var specialists = await _specialistRepository
                        .GetAll()
                        .Where(o => o.ParentId != null && o.Inactive == false)
                        .ToListAsync();

                    // استخدام List لتخزين التخصصات الفرعية
                    var subSpecialists = new List<GetListOfSubSpecialistDto>();

                    foreach (var specialist in specialists)
                    {
                        var mainSpeciality = await _specialistRepository.GetByIdAsync(specialist.ParentId.Value);

                        if (mainSpeciality != null && !mainSpeciality.Inactive) // تأكد أن التخصص الرئيسي ليس inactive
                        {
                            subSpecialists.Add(new GetListOfSubSpecialistDto
                            {
                                Id = specialist.Id,
                                Name = specialist.Name,
                                NameAr = specialist.NameAr,
                                MainSpeciality = mainSpeciality.Name,
                                MainSpecialityAr = mainSpeciality.NameAr,
                            });
                        }
                    }

                    // ترتيب حسب الاسم
                    response.Data = subSpecialists.OrderBy(a => lang == "ar" ? a.NameAr : a.Name).ToList();
                }
                else
                {
                    _specialistRepository.DisableFilter("InActive");
                    var specialists = _specialistRepository.Where(sp => sp.ParentId != null && sp.Inactive == false);

                    // استخدام List لتخزين التخصصات الفرعية
                    var subSpecialists = new List<GetListOfSubSpecialistDto>();

                    foreach (var specialist in specialists)
                    {
                        var mainSpeciality = await _specialistRepository.GetByIdAsync(specialist.ParentId.Value);

                        if (specialist.ParentId == specialId && mainSpeciality != null && !mainSpeciality.Inactive) // تأكد أن التخصص الرئيسي ليس inactive
                        {
                            subSpecialists.Add(new GetListOfSubSpecialistDto
                            {
                                Id = specialist.Id,
                                Name = specialist.Name,
                                NameAr = specialist.NameAr,
                                MainSpeciality = mainSpeciality.Name,
                                MainSpecialityAr = mainSpeciality.NameAr,
                            });
                        }
                    }

                    response.Data = subSpecialists.OrderBy(a => a.Name).ToList();
                }
            }
            catch (Exception ex)
            {
                // التعامل مع الأخطاء
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }




    }
}
