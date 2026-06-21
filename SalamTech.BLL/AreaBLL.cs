using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using Localization;
using System.Text;
using System.Threading.Tasks;
using SalamTech.DTO.SubArea;

namespace SalamTech.BLL
{
    public class AreaBLL : BaseBLL,IAreaBLL
    {
        private IRepository<Area> _areaRepository;
        private IRepository<SubArea> _subAreaRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public AreaBLL(IRepository<Area> areaRepository, IMapper mapper, IUnitOfWork unitOfWork ,IRepository<SubArea>subAreaRepository):base(mapper)
        {
            _areaRepository = areaRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _subAreaRepository = subAreaRepository;
        }
        public async Task<IResponse<List<GetAreaDto>>> GetAreaByCityId(int cityId,string lang)
        {
            var response = new Response<List<GetAreaDto>>();
            if (cityId <= 0)
            {
                response.Success = false;
                response.Message = ErrorMessage.PositiveCityId;
                return response;
            }

            // Determine the companion city (1↔2)
            int? companionCityId = cityId == 1 ? 2 : cityId == 2 ? 1 : (int?)null;

            var primaryAreas = await _areaRepository
                .Where(ar => ar.CityId == cityId && ar.Inactive == false)
                .OrderBy(a => a.Name)
                .ToListAsync();

            List<Area> companionAreas = new List<Area>();
            if (companionCityId.HasValue)
            {
                companionAreas = await _areaRepository
                    .Where(ar => ar.CityId == companionCityId.Value && ar.Inactive == false)
                    .OrderBy(a => a.Name)
                    .ToListAsync();
            }

            var allAreas = primaryAreas.Concat(companionAreas).ToList();

            if (allAreas.Count > 0)
            {
                response.Data = _mapper.Map<List<GetAreaDto>>(allAreas, opts => opts.Items["Lang"] = lang);
                return response;
            }

            response.Success = false;
            response.Message = ErrorMessage.NoData;
            return response;
        }
       

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new Area. </summary>
        ///
        /// <param name="areaDto">  The area dto. </param>
        ///
        /// <returns>    AreaDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetAreaDto>> Create(CreateAreaDto areaDto)
        {
            var validator = new AreaDtoValidation();
            var result = validator.Validate(areaDto);

            var response = new Response<GetAreaDto>();
            if (result.IsValid)
            {
                areaDto.Inactive = false;
                var outputEntity = await _areaRepository.AddAsync(_mapper.Map<Area>(areaDto));

                _unitOfWork.Commit();
                var data= _mapper.Map<GetAreaDto>(outputEntity.Entity);
                response.Data = data;
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.Message = errorMessages;
            }
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given areadto. </summary>
        ///
        /// <param name="areadto">  The area dto. </param>
        ///
        /// <returns>   AreaDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetAreaDto>> Update(UpdateAreaDto areaDto)
        {
            var response = new Response<GetAreaDto>();
            var validator = new UpdateAreaDtoValidation();
            var result = validator.Validate(areaDto);

            if (result.IsValid)
            {

                _areaRepository.DisableFilter("InActive");
                var area =await  _areaRepository.GetByIdAsync(areaDto.Id);
                area = _mapper.Map(areaDto, area);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetAreaDto>(area);
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
               response.Message = errorMessages;
            }
            return response;
        }

        public async Task<IResponse<List<GetAllAreaDto>>> GetAllAreas()
        {
            var response = new Response<List<GetAllAreaDto>>();
            var areas = await _areaRepository.GetAll().Where(o => o.Inactive == false).ToListAsync();
            response.Data = _mapper.Map<List<GetAllAreaDto>>(areas);
            return response;

        }


        public async Task<IResponse<PagedResultDto<GetAllAreaDto>>> GetAllAreasPagedList(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetAllAreaDto>>();
            var result = GetPagedList<GetAllAreaDto, Area, long>(pagedDto, _areaRepository, x => x.Id ,p=>p.Inactive==false,"ASC",true);
            response.Data = result;
            return response;

        }

        public async Task<IResponse<GetAllAreaDto>> GetAreaById(GetAreaInputDto getAreaInputDto)
        {
           
            var response = new Response<GetAllAreaDto>();
            var area = await _areaRepository.GetAsync(o=>o.Id==getAreaInputDto.Id && o.Inactive==false);
            response.Data = _mapper.Map<GetAllAreaDto>(area);
            return response;
        }
        public async Task<IResponse<List<GetSubAreaDto>>> GetSubAreaByAreaId(int areaId, string lang)
        {
            var response = new Response<List<GetSubAreaDto>>();
            if (areaId > 0)
            {
                var areas = await _subAreaRepository.Where(ar => ar.AreaId == areaId ).OrderBy(a => a.NameEn).ToListAsync();
                if (areas.Count > 0)
                {
                    response.Data = _mapper.Map<List<GetSubAreaDto>>(areas, opts => opts.Items["Lang"] = lang).OrderBy(a => a.Name).OrderBy(a => a.Name).ToList();

                    return response;
                }
                else
                {
                    response.Success = false;
                    response.Message = ErrorMessage.NoData;
                }
            }
            else
            {
                response.Success = false;
                response.Message = ErrorMessage.PositiveCityId;
            }
            return response;
        }

        public async Task<IResponse<GetSubAreaDto>> CreateSubArea(CreateSubArea createSubArea)
        {
 
            var response = new Response<GetSubAreaDto>();
             var outputEntity = await _subAreaRepository.AddAsync(_mapper.Map<SubArea>(createSubArea));
                _unitOfWork.Commit();
                var data = _mapper.Map<GetSubAreaDto>(outputEntity.Entity);
                response.Data = data;
         
            return response;
        }

        public async Task<IResponse<GetSubAreaDto>> UpdateSubArea(UpdateSubAreaDto updateSubAreaDto)
        {
            var response = new Response<GetSubAreaDto>();
                  var SubArea = await _subAreaRepository.GetByIdAsync(updateSubAreaDto.Id);
                           SubArea = _mapper.Map(updateSubAreaDto, SubArea);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetSubAreaDto>(SubArea);
            return response;
        }
        public async Task<IResponse<List<GetAllAreaDto>>> getAreasBySubAreaID(int subareaId)
        {
            var response = new Response<List<GetAllAreaDto>>();
            var subArea = _subAreaRepository.Where(a => a.Id == subareaId).FirstOrDefault();
            var cityID = subArea.Area.CityId;
            var Areas = _areaRepository.Where(a => a.CityId == cityID).ToList();
                     
          
            var retList = _mapper.Map< List<GetAllAreaDto>>(Areas);

            response.Data = retList;
            return response;
        }
        public async Task<IResponse<OperationStatues>> DeleteSubArea(int SubAreaId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var outputEntity = await _subAreaRepository.GetByIdAsync(SubAreaId);
                _subAreaRepository.Delete(outputEntity);
                _unitOfWork.Commit();

            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }

        public async Task<IResponse<PagedResultDto<GetAllSubAreaDto>>> GetAllSubAreasPagedList(subAreaSearchDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetAllSubAreaDto>>();
            var result2 = GetPagedList<GetAllSubAreaDto, SubArea, long>(pagedDto, _subAreaRepository, x => x.Area.CityId, x => (string.IsNullOrWhiteSpace(pagedResultRequestDto.search) || (x.NameEn.ToLower().Contains(pagedResultRequestDto.search.Trim().ToLower()) || x.NameAr.Contains(pagedResultRequestDto.search.Trim())))

                       , "ASC");


            response.Data = result2;
            return response;
        }

        public async Task<IResponse<GetAllSubAreaDto>> GetSubAreaById(GetSubAreaInputDto getSubAreaInputDto)
        {
            var response = new Response<GetAllSubAreaDto>();
            var area = await _subAreaRepository.GetAsync(o => o.Id == getSubAreaInputDto.Id );
            response.Data = _mapper.Map<GetAllSubAreaDto>(area);
            return response;
        }
    }
}
