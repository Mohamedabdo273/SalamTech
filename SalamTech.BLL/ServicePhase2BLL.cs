using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.ServicePhase2;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class ServicePhase2BLL : IServicePhase2BLL
    {
        private readonly IRepository<ServicePhase2> _servicePhase2Repository;
        private readonly IRepository<NursingService> _nursingServiceRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ServicePhase2BLL(
            IRepository<ServicePhase2> servicePhase2Repository,
            IRepository<NursingService> nursingServiceRepository,
            IUnitOfWork unitOfWork)
        {
            _servicePhase2Repository = servicePhase2Repository;
            _nursingServiceRepository = nursingServiceRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<List<GetServicePhase2Dto>>> GetAll(string lang)
        {
            var response = new Response<List<GetServicePhase2Dto>>();

            var list = await _servicePhase2Repository
                .GetAllAsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.Id)
                .ToListAsync();

            response.Data = list.Select(x => MapToDto(x, lang)).ToList();
            return response;
        }

        public async Task<IResponse<GetServicePhase2Dto>> GetById(int id, string lang)
        {
            var response = new Response<GetServicePhase2Dto>();

            var entity = await _servicePhase2Repository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "ServicePhase2 not found";
                return response;
            }

            response.Data = MapToDto(entity, lang);
            return response;
        }

        public async Task<IResponse<GetServicePhase2Dto>> Create(CreateServicePhase2Dto dto, string lang)
        {
            var response = new Response<GetServicePhase2Dto>();

            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.NameAr))
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = "Name and NameAr are required";
                return response;
            }

            var entity = new ServicePhase2
            {
                Name = dto.Name.Trim(),
                NameAr = dto.NameAr.Trim(),
                Inactive = false,
                IsDeleted = false
            };

            await _servicePhase2Repository.AddAsync(entity);
            _unitOfWork.Commit();

            response.Data = MapToDto(entity, lang);
            return response;
        }

        public async Task<IResponse<GetServicePhase2Dto>> Update(UpdateServicePhase2Dto dto, string lang)
        {
            var response = new Response<GetServicePhase2Dto>();

            if (dto == null || dto.Id <= 0)
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = "Invalid Id";
                return response;
            }

            var entity = await _servicePhase2Repository.GetByIdAsync(dto.Id);
            if (entity == null || entity.IsDeleted)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "ServicePhase2 not found";
                return response;
            }

            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.NameAr))
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = "Name and NameAr are required";
                return response;
            }

            entity.Name = dto.Name.Trim();
            entity.NameAr = dto.NameAr.Trim();
            if (dto.Inactive.HasValue)
            {
                entity.Inactive = dto.Inactive.Value;
            }

            _servicePhase2Repository.Update(entity);
            _unitOfWork.Commit();

            response.Data = MapToDto(entity, lang);
            return response;
        }

        public async Task<IResponse<bool>> Delete(int id)
        {
            var response = new Response<bool>();

            var entity = await _servicePhase2Repository.GetByIdAsync(id);
            if (entity == null || entity.IsDeleted)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "ServicePhase2 not found";
                response.Data = false;
                return response;
            }

            var isUsed = await _nursingServiceRepository
                .GetAllAsNoTracking()
                .AnyAsync(x => x.ServiceId == id && !x.IsDeleted);

            if (isUsed)
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = "Cannot delete service because it is used by NursingService records";
                response.Data = false;
                return response;
            }

            entity.IsDeleted = true;
            entity.Inactive = true;
            _servicePhase2Repository.Update(entity);
            _unitOfWork.Commit();

            response.Data = true;
            return response;
        }

        private static GetServicePhase2Dto MapToDto(ServicePhase2 entity, string lang)
        {
            var isArabic = string.Equals(lang, "ar", StringComparison.OrdinalIgnoreCase);
            return new GetServicePhase2Dto
            {
                Id = entity.Id,
                Name = entity.Name,
                NameAr = entity.NameAr,
                DisplayName = isArabic ? entity.NameAr : entity.Name,
                Inactive = entity.Inactive
            };
        }
    }
}
