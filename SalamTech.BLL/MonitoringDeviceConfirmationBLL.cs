using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class MonitoringDeviceConfirmationBLL : IMonitoringDeviceConfirmationBLL
    {
        private readonly IRepository<MonitoringDeviceConfirmation> _repository;
        private readonly IRepository<User> _userRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MonitoringDeviceConfirmationBLL(
            IRepository<MonitoringDeviceConfirmation> repository,
            IRepository<User> userRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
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

        private static MonitoringDeviceConfirmationDto MapToDto(MonitoringDeviceConfirmation entity, string lang)
        {
            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);
            var level = entity.MonitoringDeviceLevel ?? entity.MonitoringDeviceRequest?.MonitoringDevice?.MonitoringDeviceLevel;
            var monitoringDevice = entity.MonitoringDeviceRequest?.MonitoringDevice;

            var monitoringDeviceName = isArabic
                ? (monitoringDevice?.NameAr ?? monitoringDevice?.Name)
                : (monitoringDevice?.Name ?? monitoringDevice?.NameAr);

            var monitoringDeviceLevelName = isArabic
                ? (level?.Name ?? level?.NameEn)
                : (level?.NameEn ?? level?.Name);

            string FormatDate(DateTime? value)
            {
                if (!value.HasValue)
                    return null;

                var utc = value.Value.Kind == DateTimeKind.Utc
                    ? value.Value
                    : DateTime.SpecifyKind(value.Value, DateTimeKind.Utc);

                return utc.ToString("o");
            }

            string FormatTime(TimeSpan? value)
            {
                return value.HasValue ? value.Value.ToString("c") : null;
            }

            return new MonitoringDeviceConfirmationDto
            {
                Id = entity.Id,
                UserId = entity.UserId ?? 0,
                UserName = entity.User?.Name,
                MonitoringDeviceRequestId = entity.MonitoringDeviceRequestId,
                MonitoringDeviceId = entity.MonitoringDeviceRequest?.MonitoringDeviceId,
                MonitoringDeviceName = monitoringDeviceName,
                MonitoringDeviceLevelId = entity.MonitoringDeviceLevelId,
                MonitoringDeviceLevelName = monitoringDeviceLevelName,
                Text = entity.Text,
                DoctorOrAgentName = entity.DoctorOrAgentName,
                MonitoringDevicesLevel = entity.MonitoringDevicesLevel,
                NumberOfDays = entity.NumberOfDays,
                FromDay = FormatDate(entity.FromDay),
                ToDay = FormatDate(entity.ToDay),
                FromHour = FormatTime(entity.FromHour),
                ToHour = FormatTime(entity.ToHour),
                FeesPerDay = entity.FeesPerDay,
                TotalFees = entity.TotalFees,
                PayNowUrl = entity.PayNowUrl,
                IsPaid = entity.IsPaid,
                IsShow = entity.IsShow,
                PaymentStatus = entity.IsPaid ? "Paid" : "Unpaid",
                CreatedDate = entity.CreatedDate ?? DateTime.UtcNow
            };
        }

        public async Task<IResponse<List<MonitoringDeviceConfirmationDto>>> GetAll(string token, string lang)
        {
            var response = new Response<List<MonitoringDeviceConfirmationDto>>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entities = await _repository
                    .GetAllIncluding(
                        x => x.User,
                        x => x.MonitoringDeviceLevel,
                        x => x.MonitoringDeviceRequest,
                        x => x.MonitoringDeviceRequest.MonitoringDevice,
                        x => x.MonitoringDeviceRequest.MonitoringDevice.MonitoringDeviceLevel)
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

        private static DateTime? ParseNullableDate(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (DateTime.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out var parsed))
            {
                return parsed;
            }

            return null;
        }

        private static TimeSpan? ParseNullableTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            if (TimeSpan.TryParse(value, CultureInfo.InvariantCulture, out var parsed))
            {
                return parsed;
            }

            if (DateTime.TryParse(
                    value,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out var parsedDateTime))
            {
                return parsedDateTime.TimeOfDay;
            }

            return null;
        }

        public async Task<IResponse<List<MonitoringDeviceConfirmationDto>>> GetByUserId(string token, string lang)
        {
            return await GetAll(token, lang);
        }

        public async Task<IResponse<List<MonitoringDeviceConfirmationDto>>> GetAllForCS(string lang)
        {
            var response = new Response<List<MonitoringDeviceConfirmationDto>>();

            try
            {
                var entities = await _repository
                    .GetAllIncluding(
                        x => x.User,
                        x => x.MonitoringDeviceLevel,
                        x => x.MonitoringDeviceRequest,
                        x => x.MonitoringDeviceRequest.MonitoringDevice,
                        x => x.MonitoringDeviceRequest.MonitoringDevice.MonitoringDeviceLevel)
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

        public async Task<IResponse<MonitoringDeviceConfirmationDto>> GetById(int id, string token, string lang)
        {
            var response = new Response<MonitoringDeviceConfirmationDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _repository
                    .GetAllIncluding(
                        x => x.User,
                        x => x.MonitoringDeviceLevel,
                        x => x.MonitoringDeviceRequest,
                        x => x.MonitoringDeviceRequest.MonitoringDevice,
                        x => x.MonitoringDeviceRequest.MonitoringDevice.MonitoringDeviceLevel)
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Monitoring device confirmation not found";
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

        public async Task<IResponse<MonitoringDeviceConfirmationDto>> GetByMonitoringDeviceRequestId(int monitoringDeviceRequestId, string lang)
        {
            var response = new Response<MonitoringDeviceConfirmationDto>();

            try
            {
                var entity = await _repository
                    .GetAllIncluding(
                        x => x.User,
                        x => x.MonitoringDeviceLevel,
                        x => x.MonitoringDeviceRequest,
                        x => x.MonitoringDeviceRequest.MonitoringDevice,
                        x => x.MonitoringDeviceRequest.MonitoringDevice.MonitoringDeviceLevel)
                    .Where(x => x.MonitoringDeviceRequestId == monitoringDeviceRequestId)
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefaultAsync();

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Monitoring device confirmation not found for this request";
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

        public async Task<IResponse<MonitoringDeviceConfirmationDto>> Create(MonitoringDeviceConfirmationDto dto, string token, string lang)
        {
            var response = new Response<MonitoringDeviceConfirmationDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = new MonitoringDeviceConfirmation
                {
                    UserId = user.Id,
                    MonitoringDeviceRequestId = dto.MonitoringDeviceRequestId,
                    MonitoringDeviceLevelId = dto.MonitoringDeviceLevelId,
                    Text = dto.Text,
                    DoctorOrAgentName = dto.DoctorOrAgentName,
                    MonitoringDevicesLevel = dto.MonitoringDevicesLevel,
                    NumberOfDays = dto.NumberOfDays,
                    FromDay = ParseNullableDate(dto.FromDay),
                    ToDay = ParseNullableDate(dto.ToDay),
                    FromHour = ParseNullableTime(dto.FromHour),
                    ToHour = ParseNullableTime(dto.ToHour),
                    FeesPerDay = dto.FeesPerDay,
                    TotalFees = dto.TotalFees,
                    PayNowUrl = dto.PayNowUrl,
                    IsPaid = dto.IsPaid,
                    IsShow = dto.IsShow,
                    CreatedDate = DateTime.Now,
                    Inactive = false,
                    IsDeleted = false
                };

                await _repository.AddAsync(entity);
                _unitOfWork.Commit();

                var createdEntity = await _repository
                    .GetAllIncluding(
                        x => x.User,
                        x => x.MonitoringDeviceLevel,
                        x => x.MonitoringDeviceRequest,
                        x => x.MonitoringDeviceRequest.MonitoringDevice,
                        x => x.MonitoringDeviceRequest.MonitoringDevice.MonitoringDeviceLevel)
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

        public async Task<IResponse<MonitoringDeviceConfirmationDto>> Update(MonitoringDeviceConfirmationDto dto, string token, string lang)
        {
            var response = new Response<MonitoringDeviceConfirmationDto>();

            try
            {
                var user = await GetUserFromTokenAsync(token);
                if (user == null)
                {
                    response.Success = false;
                    response.Message = "Unauthorized - Invalid token";
                    return response;
                }

                var entity = await _repository
                    .GetAllIncluding(
                        x => x.User,
                        x => x.MonitoringDeviceLevel,
                        x => x.MonitoringDeviceRequest,
                        x => x.MonitoringDeviceRequest.MonitoringDevice,
                        x => x.MonitoringDeviceRequest.MonitoringDevice.MonitoringDeviceLevel)
                    .FirstOrDefaultAsync(x => x.Id == dto.Id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Monitoring device confirmation not found";
                    return response;
                }

                entity.MonitoringDeviceRequestId = dto.MonitoringDeviceRequestId;
                entity.MonitoringDeviceLevelId = dto.MonitoringDeviceLevelId;
                entity.Text = dto.Text;
                entity.DoctorOrAgentName = dto.DoctorOrAgentName;
                entity.MonitoringDevicesLevel = dto.MonitoringDevicesLevel;
                entity.NumberOfDays = dto.NumberOfDays;
                entity.FromDay = ParseNullableDate(dto.FromDay);
                entity.ToDay = ParseNullableDate(dto.ToDay);
                entity.FromHour = ParseNullableTime(dto.FromHour);
                entity.ToHour = ParseNullableTime(dto.ToHour);
                entity.FeesPerDay = dto.FeesPerDay;
                entity.TotalFees = dto.TotalFees;
                entity.PayNowUrl = dto.PayNowUrl;
                entity.IsPaid = dto.IsPaid;
                entity.IsShow = dto.IsShow;

                _repository.Update(entity);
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

                var entity = await _repository
                    .GetAllAsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id && x.UserId == user.Id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Monitoring device confirmation not found";
                    response.Data = false;
                    return response;
                }

                _repository.Delete(entity);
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
