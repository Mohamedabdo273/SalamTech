using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.DoctorDashboard;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
   public interface IDoctorDashboardBLL
    {
        Task<IResponse<GetDoctorDashboardDto>> GetDoctorDashboard(int userId,DateTime DateFrom,DateTime DateTo,int clinicID, string lang);
        Task<IResponse<GetDoctorDashboardDtoo>>GetDashboard(int userId, DateTime DateFrom, DateTime DateTo, string lang);
        Task<IResponse<OperationStatues>>  UpdateSeen(int userId);
        Task<IResponse<GetDoctorDashboardDto>> GetPolyClinicDashboard(int PolyInfoID, int? DoctorID, DateTime DateFrom, DateTime DateTo, int? clinicID, string lang);
        Task<IResponse<GetDoctorDashboardDto>> GetHospitalDashboard(int HospitalInfoID, int? DoctorID, DateTime DateFrom, DateTime DateTo, int? clinicID, string lang);


    }
}
