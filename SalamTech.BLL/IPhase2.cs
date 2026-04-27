using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.DoctorSearchOutput;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IPhase2
{
    Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(DoctorSearchInputDtoPhase2 doctorSearchInputDto, string lang);
    Task<IResponse<List<GetSpecialistDto>>> GetSpecialist(string lang);
    Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> physicalTherapy(DoctorSearchInputDtoDocotorSpecialist input, string lang);
    Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> Psychotherapy(DoctorSearchInputDtoDocotorSpecialist input, string lang);
    Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> therapeuticNutrition(DoctorSearchInputDtoDocotorSpecialist input, string lang);
    Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> lifeCoach(DoctorSearchInputDtoDocotorSpecialist input, string lang);

}
}
