using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
   public interface ISpecialistBLL
    {
         Task<IResponse<List<GetSpecialistDto>>> GetSpecialist(string lang);
         Task<IResponse<List<GetListOfSpecialistDto>>> GetListOfSpecialist(string lang);
         Task<IResponse<List<GetSubSpecialistDto>>> GetSubSpecialist(string lang);
        Task<IResponse<List<GetListOfSubSpecialistDto>>> GetListOfSubSpecialist(int specialId, string lang);
        Task<IResponse<List<GetSpecialistDto>>> GetTop10Specialist(string lang);

        /// <summary>   Creates a new Specialist. </summary>
        ///
        /// <param name="specialistDto">  The specialist dto. </param>
        ///
        /// <returns>    SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

         Task<IResponse<GetSpecialistDto>> Create(CreateSpecialistDto specialistDto);

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given specialistdto. </summary>
        ///
        /// <param name="specialistdto">  The specialist dto. </param>
        ///
        /// <returns>   SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

         Task<IResponse<GetSpecialistDto>> Update(UpdateSpecialistDto specialistDto);


         Task<IResponse<List<GetSpecialistDto>>> GetSubSpecialistBySpecial(int specialId,int? UsertypeID, string lang);

        /// <summary>   Creates a new SubSpecialist. </summary>
        ///
        /// <param name="specialistDto">  The specialist dto. </param>
        ///
        /// <returns>    SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

         Task<IResponse<GetSpecialistDto>> CreateSubSpecialist(CreateSpecialistDto specialistDto);

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given specialistdto. </summary>
        ///
        /// <param name="specialistdto">  The specialist dto. </param>
        ///
        /// <returns>   SpecialistDto. </returns>
        ///-------------------------------------------------------------------------------------------------

         Task<IResponse<GetSpecialistDto>> UpdateSubSpecialist(UpdateSpecialistDto specialistDto);

        Task<IResponse<PagedResultDto<GetAllSpecialistsDto>>> GetAllSpecialistsPagedList(PagedResultRequestDto pagedResultRequestDto);
        Task<IResponse<PagedResultDto<GetSpecialist>>> GetAllSubSpecialistsPagedList(PagedResultRequestDto pagedResultRequestDto);


        Task<IResponse<GetSpecialist>> GetSpecialistById(int Id);



    }
}
