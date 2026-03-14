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
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class CityBLL : BaseBLL,ICityBLL
    {
        private IRepository<City> _cityRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public CityBLL(IRepository<City> cityRepository, IMapper mapper, IUnitOfWork unitOfWork):base(mapper)
        {
            _cityRepository = cityRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<IResponse<List<GetCityDto>>> GetCityByCountryId(int countryId, string lang)
        {
            var response = new Response<List<GetCityDto>>();
            var query = _cityRepository.GetAllAsNoTracking()
                .Where(ci => ci.CountryId == countryId && ci.Inactive == false);

            query = lang == "ar"
                ? query.OrderBy(ci => ci.NameAr)
                : query.OrderBy(ci => ci.Name);

            var cities = await query.ToListAsync();
            response.Data = _mapper.Map<List<GetCityDto>>(cities, opts => opts.Items["Lang"] = lang);
            return response;
        }
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new City. </summary>
        ///
        /// <param name="cityDto">  The city dto. </param>
        ///
        /// <returns>    CityDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetCityDto>> Create(CreateCityDto cityDto)
        {
            var validator = new CityDtoValidation();
            var result = validator.Validate(cityDto);

            var response = new Response<GetCityDto>();
            if (result.IsValid)
            {

                cityDto.Inactive = false;
                var outputEntity = await _cityRepository.AddAsync(_mapper.Map<City>(cityDto));

                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetCityDto>(outputEntity.Entity);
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
        /// <summary>   Updates the given citydto. </summary>
        ///
        /// <param name="citydto">  The city dto. </param>
        ///
        /// <returns>   CityDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetCityDto>> Update(UpdateCityDto cityDto)
        {
            var response = new Response<GetCityDto>();
            var validator = new UpdateCityDtoValidation();
            var result = validator.Validate(cityDto);

            if (result.IsValid)
            {
                _cityRepository.DisableFilter("InActive");
                var city = await _cityRepository.GetByIdAsync(cityDto.Id,true);
                city = _mapper.Map(cityDto, city);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetCityDto>(city);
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

        public async Task<IResponse<List<GetAllCitiesDto>>> GetAllCities()
        {
            var response = new Response<List<GetAllCitiesDto>>();
            var cities = await _cityRepository.GetAll().Where(o=>o.Inactive==false).ToListAsync();
            response.Data = _mapper.Map<List<GetAllCitiesDto>>(cities);
            return response;
        }


        public async Task<IResponse<GetAllCitiesDto>> GetCityById(GetCityInputDto getCityInputDto)
        {

           
            var response = new Response<GetAllCitiesDto>();
            var city = await _cityRepository.GetAsync(o=>o.Id==getCityInputDto.Id&&o.Inactive==false);
            response.Data = _mapper.Map<GetAllCitiesDto>(city);
            return response;
        }

        public async Task<IResponse<PagedResultDto<GetAllCitiesDto>>> GetAllCitiesPagedList(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetAllCitiesDto>>();
           
            var result = GetPagedList<GetAllCitiesDto, City, long>(pagedDto, _cityRepository, x => x.Id, o=>o.Inactive==false,"ASC",true);
            response.Data = result;
            return response;
        }

    }
}
