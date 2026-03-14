using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.Patient;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IPatientRelationshipTypeBLL
    {
        Task<IResponse<List<GetPatientRelationshipTypeDto>>> GetAll(string lang = "en");
        Task<IResponse<GetPatientRelationshipTypeDto>> GetById(int id, string lang = "en");
        Task<IResponse<GetPatientRelationshipTypeDto>> Create(CreatePatientRelationshipTypeDto dto);
        Task<IResponse<GetPatientRelationshipTypeDto>> Update(UpdatePatientRelationshipTypeDto dto);
        Task<IResponse<bool>> Delete(int id);
    }
}
