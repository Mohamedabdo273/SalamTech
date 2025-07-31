using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.SubArea;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IAreaBLL
    {
          Task<IResponse<List<GetAreaDto>>> GetAreaByCityId(int cityId,string lang);

        /// <summary>   Creates a new Area. </summary>
        ///
        /// <param name="areaDto">  The area dto. </param>
        ///
        /// <returns>    AreaDto. </returns>
        ///-------------------------------------------------------------------------------------------------

         Task<IResponse<GetAreaDto>> Create(CreateAreaDto areaDto);

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given areadto. </summary>
        ///
        /// <param name="areadto">  The area dto. </param>
        ///
        /// <returns>   AreaDto. </returns>
        ///-------------------------------------------------------------------------------------------------

         Task<IResponse<GetAreaDto>> Update(UpdateAreaDto areaDto);

        Task<IResponse<List<GetAllAreaDto>>> GetAllAreas();
        Task<IResponse<GetAllAreaDto>> GetAreaById(GetAreaInputDto getAreaInputDto);
        Task<IResponse<PagedResultDto<GetAllAreaDto>>> GetAllAreasPagedList(PagedResultRequestDto pagedResultRequestDto);
        Task<IResponse<List<GetSubAreaDto>>> GetSubAreaByAreaId(int areaId, string lang);
        Task<IResponse<GetSubAreaDto>> CreateSubArea(CreateSubArea createSubArea);
        Task<IResponse<GetSubAreaDto>> UpdateSubArea(UpdateSubAreaDto updateSubAreaDto);
        Task<IResponse<OperationStatues>> DeleteSubArea(int SubAreaId);
        Task<IResponse<PagedResultDto<GetAllSubAreaDto>>> GetAllSubAreasPagedList(subAreaSearchDto pagedResultRequestDto);
        Task<IResponse<GetAllSubAreaDto>> GetSubAreaById(GetSubAreaInputDto getSubAreaInputDto);
        Task<IResponse<List<GetAllAreaDto>>> getAreasBySubAreaID(int subareaId);


    }
}
