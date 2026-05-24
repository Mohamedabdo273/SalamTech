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
    public class DailyInformationBLL : BaseBLL, IDailyInformationBLL
    {
        private static readonly object RotationLock = new object();
        private static long? _rotationStartMinuteUtc;

        private readonly IRepository<DailyInformation> _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public DailyInformationBLL(
            IRepository<DailyInformation> repository,
            IMapper mapper,
            IUnitOfWork unitOfWork) : base(mapper)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<List<GetDailyInformationDto>>> GetAll(string lang)
        {
            var response = new Response<List<GetDailyInformationDto>>();
            try
            {
                var entities = await _repository.GetAllAsNoTracking().ToListAsync();
                response.Data = _mapper.Map<List<GetDailyInformationDto>>(entities, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<GetDailyInformationDto>> GetById(int id, string lang)
        {
            var response = new Response<GetDailyInformationDto>();
            try
            {
                var entity = await _repository.GetAllAsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Not found";
                    return response;
                }

                response.Data = _mapper.Map<GetDailyInformationDto>(entity, opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<GetDailyInformationDto>> GetRotatingByMinute(string lang)
        {
            var response = new Response<GetDailyInformationDto>();
            try
            {
                var entities = await _repository.GetAllAsNoTracking()
                    .OrderBy(x => x.Id)
                    .ToListAsync();

                if (entities.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No data";
                    return response;
                }

                var currentMinuteUtc = DateTimeOffset.UtcNow.ToUnixTimeSeconds() / 60;

                if (!_rotationStartMinuteUtc.HasValue)
                {
                    lock (RotationLock)
                    {
                        if (!_rotationStartMinuteUtc.HasValue)
                        {
                            _rotationStartMinuteUtc = currentMinuteUtc;
                        }
                    }
                }

                var elapsedMinutes = currentMinuteUtc - _rotationStartMinuteUtc.Value;
                var index = (int)(elapsedMinutes % entities.Count);
                if (index < 0)
                {
                    index += entities.Count;
                }

                response.Data = _mapper.Map<GetDailyInformationDto>(entities[index], opts => opts.Items["Lang"] = lang);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<GetDailyInformationDto>> Create(CreateDailyInformationDto createDto)
        {
            var response = new Response<GetDailyInformationDto>();
            try
            {
                var entity = _mapper.Map<DailyInformation>(createDto);
                _repository.Add(entity);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetDailyInformationDto>(entity);
                response.Success = true;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<IResponse<GetDailyInformationDto>> Update(int id, CreateDailyInformationDto updateDto)
        {
            var response = new Response<GetDailyInformationDto>();
            try
            {
                var entity = await _repository.GetAll().FirstOrDefaultAsync(x => x.Id == id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Not found";
                    return response;
                }

                _mapper.Map(updateDto, entity);
                _repository.Update(entity);
                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetDailyInformationDto>(entity);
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
                var entity = await _repository.GetAll().FirstOrDefaultAsync(x => x.Id == id);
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
