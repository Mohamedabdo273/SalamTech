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
    public class MonitoringDeviceBLL : BaseBLL, IMonitoringDeviceBLL
    {
        private readonly IRepository<MonitoringDevice> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public MonitoringDeviceBLL(
            IRepository<MonitoringDevice> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork) : base(mapper)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<List<GetMonitoringDeviceDto>>> GetAll(string lang)
        {
            var response = new Response<List<GetMonitoringDeviceDto>>();
            try
            {
                var entities =  _repository.GetAllAsNoTracking();                 
                response.Data = _mapper.Map<List<GetMonitoringDeviceDto>>(entities, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceDto>> GetById(int id, string lang)
        {
            var response = new Response<GetMonitoringDeviceDto>();
            try
            {
                var entity = await _repository.GetAllAsNoTracking()
                   
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Not found";
                    return response;
                }

                response.Data = _mapper.Map<GetMonitoringDeviceDto>(entity, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<List<GetMonitoringDeviceDto>>> GetByLevelId(int levelId, string lang)
        {
            var response = new Response<List<GetMonitoringDeviceDto>>();
            try
            {
                var entities = await _repository.GetAllAsNoTracking()
                    .Where(x => x.MonitoringDeviceLevelId == levelId)
                    .ToListAsync();

                response.Data = _mapper.Map<List<GetMonitoringDeviceDto>>(entities, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceDto>> Create(CreateMonitoringDeviceDto createDto, string imagePath)
        {
            var response = new Response<GetMonitoringDeviceDto>();
            try
            {
                var entity = _mapper.Map<MonitoringDevice>(createDto);
                entity.Image = imagePath;
                _repository.Add(entity);
                _unitOfWork.Commit();

                var createdEntity = await _repository.GetAllAsNoTracking()                  
                    .FirstOrDefaultAsync(x => x.Id == entity.Id);

                response.Data = _mapper.Map<GetMonitoringDeviceDto>(createdEntity);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceDto>> Update(int id, CreateMonitoringDeviceDto updateDto, string imagePath = null)
        {
            var response = new Response<GetMonitoringDeviceDto>();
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
                if (imagePath != null)
                    entity.Image = imagePath;
                _repository.Update(entity);
                _unitOfWork.Commit();

                var updatedEntity = await _repository.GetAllAsNoTracking()                   
                    .FirstOrDefaultAsync(x => x.Id == id);

                response.Data = _mapper.Map<GetMonitoringDeviceDto>(updatedEntity);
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
