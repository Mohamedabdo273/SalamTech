using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.QandA;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class MedicalConsultationFormBLL : IMedicalConsultationFormBLL
    {
        private readonly IRepository<SalamTech.Core.Entities.MedicalConsultationForm> _medicalConsultationFormRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Specialist> _specialistRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public MedicalConsultationFormBLL(
            IRepository<SalamTech.Core.Entities.MedicalConsultationForm> medicalConsultationFormRepository,
            IRepository<User> userRepository,
            IRepository<Specialist> specialistRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _medicalConsultationFormRepository = medicalConsultationFormRepository;
            _userRepository = userRepository;
            _specialistRepository = specialistRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        /// <summary>
        /// Extract UserId from JWT Token
        /// </summary>
        private int GetUserIdFromToken(string token)
        {
            try
            {
                var handler = new JwtSecurityTokenHandler();
                var jwtToken = handler.ReadToken(token) as JwtSecurityToken;
                var userIdClaim = jwtToken?.Claims.FirstOrDefault(c => c.Type == "id" || c.Type == "sub" || c.Type == "nameid");
                
                if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
                {
                    return userId;
                }
                
                return 0;
            }
            catch
            {
                return 0;
            }
        }

        /// <summary>
        /// Get User from Token
        /// </summary>
        private async Task<User> GetUserFromTokenAsync(string token)
        {
            var userId = GetUserIdFromToken(token);
            if (userId == 0)
                return null;

            return await _userRepository.GetByIdAsync(userId);
        }

        private string ResolveSpecialistName(Specialist specialist, string culture)
        {
            if (specialist == null) return null;
            return culture?.ToLower() == "ar" ? specialist.NameAr : specialist.Name;
        }

        public async Task<IResponse<List<GetMedicalConsultationFormDto>>> GetAll(string token, string culture)
        {
            var response = new Response<List<GetMedicalConsultationFormDto>>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entities = await _medicalConsultationFormRepository
                    .GetAllAsNoTracking()
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                var specialists = await _specialistRepository.GetAllAsNoTracking().ToListAsync();
                var specialistDict = specialists.ToDictionary(s => s.Id);

                var dtoList = _mapper.Map<List<GetMedicalConsultationFormDto>>(entities);
                foreach (var dto in dtoList)
                {
                    if (specialistDict.TryGetValue(dto.SpecialityId, out var specialist))
                        dto.SpecialistName = ResolveSpecialistName(specialist, culture);
                }

                response.Data = dtoList;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetMedicalConsultationFormDto>> GetById(int id, string token, string culture)
        {
            var response = new Response<GetMedicalConsultationFormDto>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _medicalConsultationFormRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Medical consultation form not found";
                    return response;
                }

                var dto = _mapper.Map<GetMedicalConsultationFormDto>(entity);
                var specialist = await _specialistRepository.GetByIdAsync(entity.SpecialityId);
                dto.SpecialistName = ResolveSpecialistName(specialist, culture);

                response.Data = dto;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetMedicalConsultationFormDto>> Create(CreateMedicalConsultationFormDto dto, string token)
        {
            var response = new Response<GetMedicalConsultationFormDto>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                if (!string.IsNullOrWhiteSpace(dto.FullName))
                {
                    dto.FullName = string.Join("*", dto.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries));
                }

                var entity = _mapper.Map<SalamTech.Core.Entities.MedicalConsultationForm>(dto);
                // Set UserId from token
                entity.UserId = user.Id;
                await _medicalConsultationFormRepository.AddAsync(entity);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetMedicalConsultationFormDto>(entity);
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetMedicalConsultationFormDto>> Update(UpdateMedicalConsultationFormDto dto, string token)
        {
            var response = new Response<GetMedicalConsultationFormDto>();
            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _medicalConsultationFormRepository.GetByIdAsync(dto.Id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Medical consultation form not found";
                    return response;
                }

                _mapper.Map(dto, entity);
                // Ensure UserId is set from token
                entity.UserId = user.Id;
                _medicalConsultationFormRepository.Update(entity);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetMedicalConsultationFormDto>(entity);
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

                var entity = await _medicalConsultationFormRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Medical consultation form not found";
                    response.Data = false;
                    return response;
                }

                _medicalConsultationFormRepository.Delete(entity);
                _unitOfWork.Commit();

                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }
    }
}
