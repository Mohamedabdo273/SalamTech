using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
   public interface ICityBLL
    {
        Task<IResponse<List<GetCityDto>>> GetCityByCountryId(int countryId,string lang);

        /// <summary>   Creates a new City. </summary>
        ///
        /// <param name="cityDto">  The city dto. </param>
        ///
        /// <returns>    CityDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        Task<IResponse<GetCityDto>> Create(CreateCityDto cityDto);
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given cityDto. </summary>
        ///
        /// <param name="cityDto">  The city dto. </param>
        ///
        /// <returns>   CityDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        Task<IResponse<GetCityDto>> Update(UpdateCityDto cityDto);
        Task<IResponse<GetAllCitiesDto>> GetCityById(GetCityInputDto  getCityInputDto);

        Task<IResponse<List<GetAllCitiesDto>>> GetAllCities();
        Task<IResponse<PagedResultDto<GetAllCitiesDto>>> GetAllCitiesPagedList(PagedResultRequestDto pagedResultRequestDto);

    }
}
