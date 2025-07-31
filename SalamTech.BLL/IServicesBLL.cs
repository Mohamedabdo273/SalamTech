using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.Features;
using SalamTech.DTO.Services; 
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IServicesBLL
    {

        Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialistId(int SpecialistId, string lang);
        Task<IResponse<GetServicesDto>> Create(CreateServicesDto ServicesDto);
        Task<IResponse<CreateServicesSpecialistDto>> CreateServicesSpecialist(CreateServicesSpecialistDto servicesSpecialist);
        Task<IResponse<GetServicesDto>> Update(UpdateServicesDto servicesDto);
        Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialist(int userId, string lang);
        Task<IResponse<PagedResultDto<GetAllServicesDto>>> GetAllServicessPagedList(PagedResultRequestDto pagedResultRequestDto);
        Task<IResponse<GetServices>> GetServicesById(int Id );

        Task<IResponse<List<GetServicesDto>>> GetServices(string lang);
        Task<IResponse<List<GetFeaturesDto>>> GetFeatures(string lang);
        Task<IResponse<GetFeaturesDto>> CreateFeatures(CreateFeatureDto createFeatureDto);


        Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialistID(int ID,string lang);
        Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialityID(int userId, string lang);
        Task<IResponse<OperationStatues>> DeleteService(int serviceId);






    }
}
