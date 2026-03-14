using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.DTO;
using SalamTech.DTO.DoctorRate;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IDoctorRateBLL
    {
        Task<IResponse<OperationStatues>> CreateDoctorRate(CreateDoctorRateDto createDoctorRateDto, int userId);
        Task<IResponse<List<GetDoctorRateDto>>> GetDoctorRateById(int doctorId, string lang);
        Task<IResponse<PagedResultDto<GetDoctorRateDto>>> GetDoctorRateByDoctorIdPagedList(DoctorRatePagedList doctorRatePagedList, string lang);
     
        Task<IResponse<PagedResultDto<GetDoctorRateDto>>> GetAllDoctorRateByDoctorIdPagedList(DoctorRatePagedList doctorRatePagedList, string lang);
        Task<IResponse<PagedResultDto<GetDoctorRateDto>>> GetAllDoctorRateByDoctorIdPagedListCs(PagedResultRequestDto doctorRatePagedList, string lang);


        Task<IResponse<List<GetDoctorReviews>>> GetDoctorReviews(int doctorId, string lang);



    }
}
