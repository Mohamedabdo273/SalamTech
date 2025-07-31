using AutoMapper;
using Localization;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.SeniorityLevel;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    
    public class SeniorityLevelBLL : ISeniorityLevelBLL
    {
        private IRepository<SeniorityLevel> _seniorityLevelRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public SeniorityLevelBLL(IRepository<SeniorityLevel> seniorityLevelRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _seniorityLevelRepository = seniorityLevelRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<IResponse<List<GetSeniorityLevelDto>>> GetSeniorityLevel(string lang)
        {
            var response = new Response<List<GetSeniorityLevelDto>>();
            var cities = _seniorityLevelRepository.GetAll().Where(o => o.Inactive == false).OrderBy(o => o.SeniorityOrder ?? 999).ToList();
            response.Data = _mapper.Map<List<GetSeniorityLevelDto>>(cities, opts => opts.Items["Lang"] = lang).ToList();
            return response;
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new SeniorityLevel. </summary>
        ///
        /// <param name="seniorityLevelDto">  The seniorityLevel dto. </param>
        ///
        /// <returns>    SeniorityLevelDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetSeniorityLevelDto>> Create(CreateSeniorityLevelDto seniorityLevelDto)
        {
            var validator = new SeniorityLevelDtoValidation();
            var result = validator.Validate(seniorityLevelDto);

            var response = new Response<GetSeniorityLevelDto>();
            if (result.IsValid)
            {

                seniorityLevelDto.Inactive = false;
                var outputEntity = await _seniorityLevelRepository.AddAsync(_mapper.Map<SeniorityLevel>(seniorityLevelDto));

                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetSeniorityLevelDto>(outputEntity.Entity);
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 404;
                response.Message = errorMessages;
            }
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given seniorityLeveldto. </summary>
        ///
        /// <param name="seniorityLeveldto">  The seniorityLevel dto. </param>
        ///
        /// <returns>   SeniorityLevelDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetSeniorityLevelDto>> Update(UpdateSeniorityLevelDto seniorityLevelDto)
        {
            var response = new Response<GetSeniorityLevelDto>();
            var validator = new UpdateSeniorityLevelDtoValidation();
            var result = validator.Validate(seniorityLevelDto);

            if (result.IsValid)
            {
                _seniorityLevelRepository.DisableFilter("InActive");
                var seniorityLevel = await _seniorityLevelRepository.GetByIdAsync(seniorityLevelDto.Id);
                seniorityLevel = _mapper.Map(seniorityLevelDto, seniorityLevel);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetSeniorityLevelDto>(seniorityLevel);
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.Message = errorMessages;
                response.MessageCode = 404;
            }
            return response;
        }

        public async Task<IResponse<GetSeniorityLevel>> GetSeniorityLevelById(int Id)
        {
            var response = new Response<GetSeniorityLevel>();
            try
            {
                var outputEntity = await _seniorityLevelRepository.GetAsync(us => us.Id == Id && us.Inactive == false);
                response.Data = _mapper.Map<GetSeniorityLevel>(outputEntity);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<List<GetAllseniorityLevel>>> GetAllSenioritLevel()
        {
            var response = new Response<List<GetAllseniorityLevel>>();
            var seniorityLevels =  _seniorityLevelRepository.GetAll().Where(o=>o.Inactive==false);
            response.Data = _mapper.Map<List<GetAllseniorityLevel>>(seniorityLevels);
            return response;
        }
       

    }
}
