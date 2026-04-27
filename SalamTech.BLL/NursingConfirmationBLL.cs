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
using System.Text.Json;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class NursingConfirmationBLL : INursingConfirmationBLL
    {
        private readonly IRepository<NursingConfirmation> _nursingConfirmationRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public NursingConfirmationBLL(
            IRepository<NursingConfirmation> nursingConfirmationRepository,
            IRepository<User> userRepository,
            IUnitOfWork unitOfWork)
        {
            _nursingConfirmationRepository = nursingConfirmationRepository;
            _userRepository = userRepository;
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

        private static string SerializeExtraFees(List<NursingConfirmationExtraFeeItemDto> items)
        {
            if (items == null || !items.Any())
                return null;

            return JsonSerializer.Serialize(items);
        }

        private static List<NursingConfirmationExtraFeeItemDto> DeserializeExtraFees(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return new List<NursingConfirmationExtraFeeItemDto>();

            try
            {
                return JsonSerializer.Deserialize<List<NursingConfirmationExtraFeeItemDto>>(json) ?? new List<NursingConfirmationExtraFeeItemDto>();
            }
            catch
            {
                return new List<NursingConfirmationExtraFeeItemDto>();
            }
        }

        private static NursingConfirmationDto MapToDto(NursingConfirmation entity, string lang)
        {
            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);

            return new NursingConfirmationDto
            {
                Id = entity.Id,
                UserId = entity.UserId ?? 0,
                UserName = entity.User?.Name,
                NursingServiceId = entity.NursingServiceId,
                Text = entity.Text,
                FullName = entity.FullName,
                GenderId = entity.GenderId,
                GenderName = isArabic ? entity.Gender?.NameAr : entity.Gender?.Name,
                NumberOfDays = entity.NumberOfDays,
                FromDay = entity.FromDay,
                ToDay = entity.ToDay,
                FromHour = entity.FromHour,
                ToHour = entity.ToHour,
                ServiceLevel = entity.ServiceLevel,
                FeesPerDay = entity.FeesPerDay,
                TotalFees = entity.TotalFees,
                ExtraMedicationAndEquipmentFees = DeserializeExtraFees(entity.ExtraMedicationAndEquipmentFees),
                PayNowUrl = entity.PayNowUrl,
                IsPaid = entity.IsPaid,
                IsShow = entity.IsShow,
                PaymentStatus = entity.IsPaid ? "Paid" : "Unpaid",
                CreatedDate = entity.CreatedDate ?? DateTime.UtcNow
            };
        }

        public async Task<IResponse<List<NursingConfirmationDto>>> GetAll(string token, string lang)
        {
            var response = new Response<List<NursingConfirmationDto>>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entities = await _nursingConfirmationRepository
                    .GetAllIncluding(x => x.User, x => x.Gender, x => x.NursingService)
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

        public async Task<IResponse<List<NursingConfirmationDto>>> GetAllForCS(string lang)
        {
            var response = new Response<List<NursingConfirmationDto>>();

            try
            {
                var entities = await _nursingConfirmationRepository
                    .GetAllIncluding(x => x.User, x => x.Gender, x => x.NursingService)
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

        public async Task<IResponse<NursingConfirmationDto>> GetById(int id, string token, string lang)
        {
            var response = new Response<NursingConfirmationDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _nursingConfirmationRepository
                    .GetAllIncluding(x => x.User, x => x.Gender, x => x.NursingService)
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing confirmation not found";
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

        public async Task<IResponse<NursingConfirmationDto>> GetByNursingServiceId(int nursingServiceId, string lang)
        {
            var response = new Response<NursingConfirmationDto>();

            try
            {
                var entity = await _nursingConfirmationRepository
                    .GetAllIncluding(x => x.User, x => x.Gender, x => x.NursingService)
                    .Where(x => x.NursingServiceId == nursingServiceId)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync();

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing confirmation not found for this NursingServiceId";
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

        public async Task<IResponse<NursingConfirmationDto>> Create(NursingConfirmationDto dto, string token, string lang)
        {
            var response = new Response<NursingConfirmationDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = new NursingConfirmation
                {
                    UserId = user.Id,
                    NursingServiceId = dto.NursingServiceId,
                    Text = dto.Text,
                    FullName = dto.FullName,
                    GenderId = dto.GenderId,
                    NumberOfDays = dto.NumberOfDays,
                    FromDay = dto.FromDay,
                    ToDay = dto.ToDay,
                    FromHour = dto.FromHour,
                    ToHour = dto.ToHour,
                    ServiceLevel = dto.ServiceLevel,
                    FeesPerDay = dto.FeesPerDay,
                    TotalFees = dto.TotalFees,
                    ExtraMedicationAndEquipmentFees = SerializeExtraFees(dto.ExtraMedicationAndEquipmentFees),
                    PayNowUrl = dto.PayNowUrl,
                    IsPaid = dto.IsPaid,
                    IsShow = dto.IsShow,
                    CreatedDate = DateTime.Now,
                    Inactive = false,
                    IsDeleted = false
                };

                await _nursingConfirmationRepository.AddAsync(entity);
                _unitOfWork.Commit();

                var createdEntity = await _nursingConfirmationRepository
                    .GetAllIncluding(x => x.User, x => x.Gender, x => x.NursingService)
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

        public async Task<IResponse<NursingConfirmationDto>> Update(NursingConfirmationDto dto, string token, string lang)
        {
            var response = new Response<NursingConfirmationDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _nursingConfirmationRepository
                    .GetAllIncluding(x => x.User, x => x.Gender, x => x.NursingService)
                    .FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing confirmation not found";
                    return response;
                }

                entity.UserId = user.Id;
                entity.NursingServiceId = dto.NursingServiceId;
                entity.Text = dto.Text;
                entity.FullName = dto.FullName;
                entity.GenderId = dto.GenderId;
                entity.NumberOfDays = dto.NumberOfDays;
                entity.FromDay = dto.FromDay;
                entity.ToDay = dto.ToDay;
                entity.FromHour = dto.FromHour;
                entity.ToHour = dto.ToHour;
                entity.ServiceLevel = dto.ServiceLevel;
                entity.FeesPerDay = dto.FeesPerDay;
                entity.TotalFees = dto.TotalFees;
                entity.ExtraMedicationAndEquipmentFees = SerializeExtraFees(dto.ExtraMedicationAndEquipmentFees);
                entity.PayNowUrl = dto.PayNowUrl;
                entity.IsPaid = dto.IsPaid;
                entity.IsShow = dto.IsShow;

                _nursingConfirmationRepository.Update(entity);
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

                var entity = await _nursingConfirmationRepository
                    .GetAllAsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Nursing confirmation not found";
                    response.Data = false;
                    return response;
                }

                _nursingConfirmationRepository.Delete(entity);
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
