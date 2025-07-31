using SalamTech.BLL.BaseReponse;
using SalamTech.DTO;
using SalamTech.DTO.DoctorSearchOutput;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IDoctorSearchBLL
    {
        Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched(DoctorSearchInputDto doctorSearchInputDto,string lang);
        //Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched2(DoctorSearchInputDto doctorSearchInputDto,string lang);
        Task<IResponse<GetFilteredFeesDto>> FillterByFees();
        Task<IResponse<List<GetDoctorProfiole>>> GetDoctorProfile(int doctorId, int healthEntityId, int medicalExaminationTypeId);
        Task<IResponse<DoctorDetailsDto>> GetDoctorDetails(DoctorDetailInputDto doctorDetailInputDto, string lang);
        //Task<IResponse<List<DoctorSchedualSlots>>> GetDoctorScheduleSlots(int scheduleId, DateTime schedualDay);
        Task<IResponse<PagedResultDto<DoctorSearchOutputDto>>> DoctorSearched3(DoctorSearchInputDto3 doctorSearchInputDto, string lang);

    }
}
