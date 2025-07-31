using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IDoctorAccountBLL
    {
          Task<IResponse<PackageDTO>> GetClinicPackage(int ClinicID,int month,int year,string lang);
        Task<IResponse< List<GetPackageDTO>>> getPackagesBySpecAndArea(int specID, int areaID, string lang);
        Task<IResponse<OperationStatues>> AddClinicPackage(int ClinicID, int PackageID);
        Task<IResponse<List<GetPackageDTO>>> getOtherPackagesByClinicID(int clinicID, string lang);
        // Task <IResponse<List<GetPackageDTO>>>GetPatientDetails(int typeID, int month, int year, string lang);
        Task<IResponse<OperationStatues>> PayClinicPackage(int ClinicID, int Month, int Year);
    }
}
