using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IDailyInformationBLL
    {
        Task<IResponse<List<GetDailyInformationDto>>> GetAll(string lang);

        Task<IResponse<GetDailyInformationDto>> GetById(int id, string lang);

        Task<IResponse<GetDailyInformationDto>> GetRotatingByMinute(string lang);

        Task<IResponse<GetDailyInformationDto>> Create(CreateDailyInformationDto createDto);

        Task<IResponse<GetDailyInformationDto>> Update(int id, CreateDailyInformationDto updateDto);

        Task<IResponse<bool>> Delete(int id);
    }
}
