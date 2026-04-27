using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class MonitoringDeviceRequestBLL : BaseBLL, IMonitoringDeviceRequestBLL
    {
        private readonly IRepository<MonitoringDeviceRequest> _repository;
        private readonly IRepository<MonitoringDevice> _monitoringDeviceRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public MonitoringDeviceRequestBLL(
            IRepository<MonitoringDeviceRequest> repository,
            IRepository<MonitoringDevice> monitoringDeviceRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork) : base(mapper)
        {
            _repository = repository;
            _monitoringDeviceRepository = monitoringDeviceRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<List<GetMonitoringDeviceRequestDto>>> GetAll(string lang)
        {
            var response = new Response<List<GetMonitoringDeviceRequestDto>>();
            try
            {
                var entities = await _repository.GetAllAsNoTracking()
                    .Include(x => x.MonitoringDevice)
                    .ThenInclude(x => x.MonitoringDeviceLevel)
                    .Include(x => x.City)
                    .Include(x => x.Area)
                    .ToListAsync();
                response.Data = _mapper.Map<List<GetMonitoringDeviceRequestDto>>(entities, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceRequestDto>> GetById(int id, string lang)
        {
            var response = new Response<GetMonitoringDeviceRequestDto>();
            try
            {
                var entity = await _repository.GetAllAsNoTracking()
                    .Include(x => x.MonitoringDevice)
                    .ThenInclude(x => x.MonitoringDeviceLevel)
                    .Include(x => x.City)
                    .Include(x => x.Area)
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Not found";
                    return response;
                }

                response.Data = _mapper.Map<GetMonitoringDeviceRequestDto>(entity, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<List<GetMonitoringDeviceRequestDto>>> GetByMonitoringDeviceId(int monitoringDeviceId, string lang)
        {
            var response = new Response<List<GetMonitoringDeviceRequestDto>>();
            try
            {
                var entities = await _repository.GetAllAsNoTracking()
                    .Where(x => x.MonitoringDeviceId == monitoringDeviceId)
                    .Include(x => x.MonitoringDevice)
                    .ThenInclude(x => x.MonitoringDeviceLevel)
                    .Include(x => x.City)
                    .Include(x => x.Area)
                    .ToListAsync();

                response.Data = _mapper.Map<List<GetMonitoringDeviceRequestDto>>(entities, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<List<GetMonitoringDeviceDto>>> GetMonitoringDevicesByLevelId(int levelId, string lang)
        {
            var response = new Response<List<GetMonitoringDeviceDto>>();
            try
            {
                var devices = await _monitoringDeviceRepository.GetAllAsNoTracking()
                    .Where(x => x.MonitoringDeviceLevelId == levelId)
                    .Include(x => x.MonitoringDeviceLevel)
                    .ToListAsync();

                response.Data = _mapper.Map<List<GetMonitoringDeviceDto>>(devices, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceRequestDto>> Create(CreateMonitoringDeviceRequestDto createDto, int userId)
        {
            var response = new Response<GetMonitoringDeviceRequestDto>();
            try
            {
                var entity = _mapper.Map<MonitoringDeviceRequest>(createDto);
                entity.UserId = userId;
                _repository.Add(entity);
                _unitOfWork.Commit();

                var createdEntity = await _repository.GetAllAsNoTracking()
                    .Include(x => x.MonitoringDevice)
                    .ThenInclude(x => x.MonitoringDeviceLevel)
                    .Include(x => x.City)
                    .Include(x => x.Area)
                    .FirstOrDefaultAsync(x => x.Id == entity.Id);

                response.Data = _mapper.Map<GetMonitoringDeviceRequestDto>(createdEntity);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceRequestDto>> Update(int id, CreateMonitoringDeviceRequestDto updateDto)
        {
            var response = new Response<GetMonitoringDeviceRequestDto>();
            try
            {
                var entity = await _repository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Not found";
                    return response;
                }

                _mapper.Map(updateDto, entity);
                _repository.Update(entity);
                _unitOfWork.Commit();

                var updatedEntity = await _repository.GetAllAsNoTracking()
                    .Include(x => x.MonitoringDevice)
                    .ThenInclude(x => x.MonitoringDeviceLevel)
                    .Include(x => x.City)
                    .Include(x => x.Area)
                    .FirstOrDefaultAsync(x => x.Id == id);

                response.Data = _mapper.Map<GetMonitoringDeviceRequestDto>(updatedEntity);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<bool>> Delete(int id)
        {
            var response = new Response<bool>();
            try
            {
                var entity = await _repository.GetAll()
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Not found";
                    return response;
                }

                _repository.Delete(entity);
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
