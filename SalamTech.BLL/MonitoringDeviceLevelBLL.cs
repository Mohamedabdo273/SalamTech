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
    public class MonitoringDeviceLevelBLL : BaseBLL, IMonitoringDeviceLevelBLL
    {
        private readonly IRepository<MonitoringDeviceLevel> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public MonitoringDeviceLevelBLL(
            IRepository<MonitoringDeviceLevel> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork) : base(mapper)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<List<GetMonitoringDeviceLevelDto>>> GetAll(string lang)
        {
            var response = new Response<List<GetMonitoringDeviceLevelDto>>();
            try
            {
                var entities = await _repository.GetAllAsNoTracking().ToListAsync();
                response.Data = _mapper.Map<List<GetMonitoringDeviceLevelDto>>(entities, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceLevelDto>> GetById(int id, string lang)
        {
            var response = new Response<GetMonitoringDeviceLevelDto>();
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

                response.Data = _mapper.Map<GetMonitoringDeviceLevelDto>(entity, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceLevelDto>> Create(CreateMonitoringDeviceLevelDto createDto)
        {
            var response = new Response<GetMonitoringDeviceLevelDto>();
            try
            {
                var entity = _mapper.Map<MonitoringDeviceLevel>(createDto);
                _repository.Add(entity);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetMonitoringDeviceLevelDto>(entity);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<IResponse<GetMonitoringDeviceLevelDto>> Update(int id, CreateMonitoringDeviceLevelDto updateDto)
        {
            var response = new Response<GetMonitoringDeviceLevelDto>();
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

                response.Data = _mapper.Map<GetMonitoringDeviceLevelDto>(entity);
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
