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
    public class MobileClinicFormBLL : IMobileClinicFormBLL
    {
        private readonly IRepository<MobileClinicForm> _mobileClinicFormRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public MobileClinicFormBLL(
            IRepository<MobileClinicForm> mobileClinicFormRepository,
            IRepository<User> userRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _mobileClinicFormRepository = mobileClinicFormRepository;
            _userRepository = userRepository;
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

        private static GetMobileClinicFormDto MapToDto(MobileClinicForm entity, string lang)
        {
            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

            return new GetMobileClinicFormDto
            {
                Id = entity.Id,
                FullName = entity.FullName,
                MobailPhone = entity.MobailPhone,
                BuildingNumber = entity.BuildingNumber,
                Street = entity.Street,
                Floor = entity.Floor,
                Aparment = entity.Aparment,
                CityId = entity.CityId,
                CityName = isArabic ? entity.City?.NameAr : entity.City?.Name,
                AreaId = entity.AreaId,
                AreaName = isArabic ? entity.Area?.NameAr : entity.Area?.Name,
                SpecialityId = entity.SpecialityId,
                SpecialistName = isArabic ? entity.Speciality?.NameAr : entity.Speciality?.Name,
                SubSpecialistyId = entity.SubSpecialistyId,
                SubSpecialistName = isArabic ? entity.SubSpecialisty?.NameAr : entity.SubSpecialisty?.Name,
                GenderId = entity.GenderId,
                GenderName = isArabic ? entity.Gender?.NameAr : entity.Gender?.Name,
                SeniorityLevelId = entity.SeniorityLevelId,
                SeniorityLevelName = isArabic ? entity.SeniorityLevel?.NameAr : entity.SeniorityLevel?.Name,
                Describtion = entity.Describtion,
                Symptoms = entity.Symptoms,
                SepcialRecuirements = entity.SepcialRecuirements,
                CreatedDate = entity.CreatedDate
            };
        }

        public async Task<IResponse<List<GetMobileClinicFormDto>>> GetAll(string token, string lang)
        {
            var response = new Response<List<GetMobileClinicFormDto>>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entities = await _mobileClinicFormRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Speciality, x => x.SubSpecialisty, x => x.Gender, x => x.SeniorityLevel)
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

        public async Task<IResponse<List<GetMobileClinicFormDto>>> GetAllWithoutUser(string lang)
        {
            var response = new Response<List<GetMobileClinicFormDto>>();

            try
            {
                var entities = await _mobileClinicFormRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Speciality, x => x.SubSpecialisty, x => x.Gender, x => x.SeniorityLevel)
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

        public async Task<IResponse<GetMobileClinicFormDto>> GetById(int id, string token, string lang)
        {
            var response = new Response<GetMobileClinicFormDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _mobileClinicFormRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Speciality, x => x.SubSpecialisty, x => x.Gender, x => x.SeniorityLevel)
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Mobile clinic form not found";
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

        public async Task<IResponse<GetMobileClinicFormDto>> Create(CreateMobileClinicFormDto dto, string token, string lang)
        {
            var response = new Response<GetMobileClinicFormDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = _mapper.Map<MobileClinicForm>(dto);
                entity.UserId = user.Id;
                entity.CreatedDate = DateTime.Now;
                entity.Inactive = false;
                entity.IsDeleted = false;

                await _mobileClinicFormRepository.AddAsync(entity);
                _unitOfWork.Commit();

                var createdEntity = await _mobileClinicFormRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Speciality, x => x.SubSpecialisty, x => x.Gender, x => x.SeniorityLevel)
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

        public async Task<IResponse<GetMobileClinicFormDto>> Update(UpdateMobileClinicFormDto dto, string token, string lang)
        {
            var response = new Response<GetMobileClinicFormDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _mobileClinicFormRepository
                    .GetAllIncluding(x => x.City, x => x.Area, x => x.Speciality, x => x.SubSpecialisty, x => x.Gender, x => x.SeniorityLevel)
                    .FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Mobile clinic form not found";
                    return response;
                }

                _mapper.Map(dto, entity);
                entity.UserId = user.Id;
                _mobileClinicFormRepository.Update(entity);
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

                var entity = await _mobileClinicFormRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Mobile clinic form not found";
                    response.Data = false;
                    return response;
                }

                _mobileClinicFormRepository.Delete(entity);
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