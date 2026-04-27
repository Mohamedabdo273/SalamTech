using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class NursingServiceBLL : INursingServiceBLL
    {
        private readonly IRepository<NursingService> _nursingServiceRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Area> _areaRepository;
        private readonly IRepository<City> _cityRepository;
        private readonly IRepository<Gender> _genderRepository;
        private readonly IRepository<ServicePhase2> _servicePhase2Repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public NursingServiceBLL(
            IRepository<NursingService> nursingServiceRepository,
            IRepository<User> userRepository,
            IRepository<Area> areaRepository,
            IRepository<City> cityRepository,
            IRepository<Gender> genderRepository,
            IRepository<ServicePhase2> servicePhase2Repository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _nursingServiceRepository = nursingServiceRepository;
            _userRepository = userRepository;
            _areaRepository = areaRepository;
            _cityRepository = cityRepository;
            _genderRepository = genderRepository;
            _servicePhase2Repository = servicePhase2Repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        private static int GetUserIdFromToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadToken(token) as JwtSecurityToken;
                var userIdClaim = jwtToken?.Claims.FirstOrDefault(c => c.Type == "id" || c.Type == "sub" || c.Type == "nameid");

                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out var userId))
                    return userId;

                return 0;
            }
            catch
            {
                return 0;
            }
        }

        private async Task<User> GetUserFromTokenAsync(string token)
        {
            var userId = GetUserIdFromToken(token);
            if (userId == 0)
                return null;

            return await _userRepository.GetByIdAsync(userId);
        }

        private static int? NormalizeOptionalFk(int? value)
        {
            return value.HasValue && value.Value > 0 ? value : null;
        }

        private async Task<string> ValidateForeignKeysAsync(int? areaId, int? cityId, int? genderId, int? serviceId)
        {
            if (areaId.HasValue)
            {
                var areaExists = await _areaRepository.GetAllAsNoTracking().AnyAsync(x => x.Id == areaId.Value);
                if (!areaExists)
                    return $"AreaId '{areaId.Value}' does not exist";
            }

            if (cityId.HasValue)
            {
                var cityExists = await _cityRepository.GetAllAsNoTracking().AnyAsync(x => x.Id == cityId.Value);
                if (!cityExists)
                    return $"CityId '{cityId.Value}' does not exist";
            }

            if (genderId.HasValue)
            {
                var genderExists = await _genderRepository.GetAllAsNoTracking().AnyAsync(x => x.Id == genderId.Value);
                if (!genderExists)
                    return $"GenderId '{genderId.Value}' does not exist";
            }

            if (serviceId.HasValue)
            {
                var serviceExists = await _servicePhase2Repository.GetAllAsNoTracking().AnyAsync(x => x.Id == serviceId.Value);
                if (!serviceExists)
                    return $"ServiceId '{serviceId.Value}' does not exist";
            }

            return null;
        }

        private static GetNursingServiceDto MapToDto(NursingService entity, string lang)
        {
            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

            return new GetNursingServiceDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                MobailPhone = entity.MobailPhone,
                BuildingNumber = entity.BuildingNumber,
                Street = entity.Street,
                Floor = entity.Floor,
                Apartment = entity.Apartment,
                CityId = entity.CityId,
                CityName = isArabic ? entity.City?.NameAr : entity.City?.Name,
                AreaId = entity.AreaId,
                AreaName = isArabic ? entity.Area?.NameAr : entity.Area?.Name,
                FromDay = entity.FromDay.HasValue ? DateOnly.FromDateTime(entity.FromDay.Value) : null,
                ToDay = entity.ToDay.HasValue ? DateOnly.FromDateTime(entity.ToDay.Value) : null,
                FromHour = entity.FromHour.HasValue ? TimeOnly.FromTimeSpan(entity.FromHour.Value) : null,
                ToHour = entity.ToHour.HasValue ? TimeOnly.FromTimeSpan(entity.ToHour.Value) : null,
                GenderId = entity.GenderId,
                GenderName = isArabic ? entity.Gender?.NameAr : entity.Gender?.Name,
                ServiceId = entity.ServiceId,
                ServiceName = isArabic ? entity.ServiceNavigation?.NameAr : entity.ServiceNavigation?.Name,
                Service = entity.Service,
                SpecialRequiremets = entity.SpecialRequiremets,
                CreatedDate = entity.CreatedDate
            };
        }

        public async Task<IResponse<List<GetNursingServiceDto>>> GetAll(string token, string lang)
        {
            var response = new Response<List<GetNursingServiceDto>>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entities = await _nursingServiceRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Gender, x => x.ServiceNavigation)
                    .Where(x => x.UserId == user.Id)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                response.Data = entities.Select(x => MapToDto(x, lang)).ToList();
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<List<GetNursingServiceDto>>> GetAllWithoutUser(string lang)
        {
            var response = new Response<List<GetNursingServiceDto>>();
            try
            {
                var entities = await _nursingServiceRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Gender, x => x.ServiceNavigation)
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                response.Data = entities.Select(x => MapToDto(x, lang)).ToList();
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetNursingServiceDto>> GetById(int id, string token, string lang)
        {
            var response = new Response<GetNursingServiceDto>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _nursingServiceRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Gender, x => x.ServiceNavigation)
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing service not found";
                    return response;
                }

                response.Data = MapToDto(entity, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetNursingServiceDto>> Create(CreateNursingServiceDto dto, string token, string lang)
        {
            var response = new Response<GetNursingServiceDto>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = _mapper.Map<NursingService>(dto);
                dto.CityId = NormalizeOptionalFk(dto.CityId);
                dto.AreaId = NormalizeOptionalFk(dto.AreaId);
                dto.GenderId = NormalizeOptionalFk(dto.GenderId);
                dto.ServiceId = NormalizeOptionalFk(dto.ServiceId);

                var fkError = await ValidateForeignKeysAsync(dto.AreaId, dto.CityId, dto.GenderId, dto.ServiceId);
                if (!string.IsNullOrWhiteSpace(fkError))
                {
                    response.Success = false;
                    response.Message = fkError;
                    return response;
                }

                entity.CityId = dto.CityId;
                entity.AreaId = dto.AreaId;
                entity.GenderId = dto.GenderId;
                entity.ServiceId = dto.ServiceId;
                entity.FromDay = dto.FromDay.HasValue ? dto.FromDay.Value.ToDateTime(TimeOnly.MinValue) : null;
                entity.ToDay = dto.ToDay.HasValue ? dto.ToDay.Value.ToDateTime(TimeOnly.MinValue) : null;
                entity.FromHour = dto.FromHour.HasValue ? dto.FromHour.Value.ToTimeSpan() : null;
                entity.ToHour = dto.ToHour.HasValue ? dto.ToHour.Value.ToTimeSpan() : null;

                entity.UserId = user.Id;
                entity.CreatedDate = DateTime.Now;
                entity.Inactive = false;
                entity.IsDeleted = false;

                await _nursingServiceRepository.AddAsync(entity);
                _unitOfWork.Commit();

                var createdEntity = await _nursingServiceRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Gender, x => x.ServiceNavigation)
                    .FirstOrDefaultAsync(x => x.Id == entity.Id);

                response.Data = MapToDto(createdEntity ?? entity, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetNursingServiceDto>> Update(UpdateNursingServiceDto dto, string token, string lang)
        {
            var response = new Response<GetNursingServiceDto>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _nursingServiceRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Gender, x => x.ServiceNavigation)
                    .FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing service not found";
                    return response;
                }

                _mapper.Map(dto, entity);
                dto.CityId = NormalizeOptionalFk(dto.CityId);
                dto.AreaId = NormalizeOptionalFk(dto.AreaId);
                dto.GenderId = NormalizeOptionalFk(dto.GenderId);
                dto.ServiceId = NormalizeOptionalFk(dto.ServiceId);

                var fkError = await ValidateForeignKeysAsync(dto.AreaId, dto.CityId, dto.GenderId, dto.ServiceId);
                if (!string.IsNullOrWhiteSpace(fkError))
                {
                    response.Success = false;
                    response.Message = fkError;
                    return response;
                }

                entity.CityId = dto.CityId;
                entity.AreaId = dto.AreaId;
                entity.GenderId = dto.GenderId;
                entity.ServiceId = dto.ServiceId;
                entity.FromDay = dto.FromDay.HasValue ? dto.FromDay.Value.ToDateTime(TimeOnly.MinValue) : null;
                entity.ToDay = dto.ToDay.HasValue ? dto.ToDay.Value.ToDateTime(TimeOnly.MinValue) : null;
                entity.FromHour = dto.FromHour.HasValue ? dto.FromHour.Value.ToTimeSpan() : null;
                entity.ToHour = dto.ToHour.HasValue ? dto.ToHour.Value.ToTimeSpan() : null;
                entity.UserId = user.Id;
                _nursingServiceRepository.Update(entity);
                _unitOfWork.Commit();

                response.Data = MapToDto(entity, lang);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<bool>> Delete(int id, string token)
        {
            var response = new Response<bool>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    response.Data = false;
                    return response;
                }

                var entity = await _nursingServiceRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing service not found";
                    response.Data = false;
                    return response;
                }

                _nursingServiceRepository.Delete(entity);
                _unitOfWork.Commit();

                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Data = false;
                return response;
            }
        }
    }
}