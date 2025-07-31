using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.SeniorityLevel;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface ISeniorityLevelBLL
    {
       
        Task<IResponse<List<GetSeniorityLevelDto>>> GetSeniorityLevel(string lang);

        /// <summary>   Creates a new SeniorityLevel. </summary>
        ///
        /// <param name="SeniorityLevelDto">  The SeniorityLevel dto. </param>
        ///
        /// <returns>    SeniorityLevelDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        Task<IResponse<GetSeniorityLevelDto>> Create(CreateSeniorityLevelDto seniorityLevelDto);
        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Updates the given SeniorityLevelDto. </summary>
        ///
        /// <param name="SeniorityLevelDto">  The SeniorityLevel dto. </param>
        ///
        /// <returns>   SeniorityLevelDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        Task<IResponse<GetSeniorityLevelDto>> Update(UpdateSeniorityLevelDto  seniorityLevelDto);

        Task<IResponse<GetSeniorityLevel>> GetSeniorityLevelById(int Id);
        Task<IResponse<List<GetAllseniorityLevel>>> GetAllSenioritLevel();


    }

}
