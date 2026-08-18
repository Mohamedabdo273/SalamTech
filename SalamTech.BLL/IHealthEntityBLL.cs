using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IHealthEntityBLL
    {
        Task<IResponse<GetDoctorClinicIdDto>> CreateDoctorHealthEntity(CreateHealthEntityDoctorDto createHealthEntityDoctorDto, HealthEntityTypeEnum healthEntityTypeEnum, string clinicLogo,int UserID=0);
        Task<IResponse<List<GetHealthEntityDoctorDto>>> GetHealthEntity(HealthEntitySearchDto healthEntitySearchDto);
        Task<IResponse<PagedResultDto<GetHealthEntityDoctorDto>>> GetAllHealthEntity(HealthEntityRatePagedList pagedResultRequestDto, string lang, string searchByName, string searchedByAddress);
        Task<IResponse<PagedResultDto<GetDoctorDto>>> SearchDoctorInHealthEntity(string searchByDoctor, int? healthEntityTypeId, int? specialistId, int skipCount, int maxResultCount, string lang);
        Task<IResponse<PagedResultDto<GetHealthEntityDoctorDto>>> GetNewHealthEntity(HealthEntitySearchedResult pagedResultRequestDto, string lang);
        Task<IResponse<OwnerIdDto>> CreatePolyClinicOwner(OwnerDTO ownerDTO, string ID_Front);
        Task<IResponse<OwnerDTO>> UpdatePolyClinicOwner(OwnerDTO ownerDTO, string ID_Front);
        Task<IResponse<OwnerDTO>> GetPolyClinicOwner(int ownerID);
        Task<IResponse<OwnerIdDto>> CreatePolyClinicOwnerBackImg(OwnerIdDto ownerDTO, string ID_Back);

        Task<IResponse<InfoIDDto>> CreatePolyClinicInfo(InfoDto info, string TaxCertificateImage1);
        Task<IResponse<InfoDto>> UpdatePolyClinicInfo(InfoDto info, string TaxCertificateImage1);
        Task<IResponse<InfoDto>> GetPolyClinicInfo(int infoID);
        Task<IResponse<InfoIDDto>> CreatePolyClinicInfoImg2(InfoIDDto info, string TaxCertificateImage2);

        Task<IResponse<List<GetHealthEntityDoctorDto>>> GetPolyClinicList(int PolyInfoID,string lang);


        Task<IResponse<OperationStatues>> ChangeStatusPolyClinic(int PolyInfoID,int StatusID);
        Task<IResponse<List<InfoDto>>> GetPolyInfoList();
        Task<IResponse<List<GetServiceTestsDto>>> GetServicesByType(int typeId, string lang);
        Task<IResponse<List<LabBranchDto>>> GetAllLabs(int typeId, string lang, string labName = null, int? cityId = null, int? areaId = null, List<int> serviceIds = null);
        Task<IResponse<List<LabDto>>> GetLabsByTypeId(int typeId, string lang, string labName = null);
        Task<IResponse<List<LabBranchDto>>> GetLabsByServicesAndLocation(List<int> serviceIds, int typeId, string lang, int? cityId = null, int? areaId = null,string labName = null);
        Task<IResponse<List<LabBranchDto>>> GetLabBranchesByServicesAndLocation(int labId, List<int> serviceIds, int? cityId, int? areaId, int typeId, string lang);
        Task<IResponse<List<LabAvailabilityDto>>> GetLabAvailabilityByLabId(int labId, string lang);
        Task<IResponse<AppointmentDto>> CreateAppointmentAsync(int userId, int labAvailabilityId, int branchId, List<int> serviceIds, DateTime appointmentDate);
        Task<IResponse<GetLabDashboardDto>> GetLabDashboard(int userId, string lang , DateTime? dateFrom , DateTime? dateTo );
        Task<IResponse<List<BranchAppointmentsDto>>> GetBranchAppointments(int userId, string lang, string patientName = null, DateTime? dateFrom = null, DateTime? dateTo = null);
        Task<IResponse<OperationStatues>> ChangeAppointmentStatus(StatusDto appointmentStatusDto);
        Task<IResponse<OperationStatues>> CancelAppointmentAsync(CancelAppointment cancelRequest);
        Task<IResponse<List<AppointmentDto>>> GetAppointmentsByPatientIdAsync(int userId,string lang);
        Task<IResponse<List<BranchDto>>> GetBranches(int userId, string lang);
        Task<IResponse<BranchDetailsDto>> GetBranchDetails(int branchId, string lang);
        Task<IResponse<List<GetServiceTestsDto>>> GetLabServices(int labId, string lang);
        Task<IResponse<OperationStatues>> AddLabService(AddLabServiceDto service);
        Task<IResponse<OperationStatues>> UpdateLabService(UpdateLabServiceDto service);
        Task<IResponse<OperationStatues>> DeleteLabService(int labId, int serviceId);
        Task<IResponse<OperationStatues>> CreateLabAvailability(CreateLabAvailabilityDto createLabAvailabilityDto);
        Task<IResponse<OperationStatues>> EditLabAvailability(EditLabAvailabilityDto editLabAvailabilityDto);
        Task<IResponse<OperationStatues>> DeleteLabAvailability(int id);
        Task<IResponse<OperationStatues>> CreateHealthEntityFromImport(HealthEntity healthEntity);

        // Lab Registration
        Task<IResponse<LabOwnerIdDto>> CreateLabOwner(CreateLabOwnerDto dto, string idFrontImagePath, string idBackImagePath);
        Task<IResponse<LabInfoIdDto>> CreateLabInfo(CreateLabInfoDto dto, string logoPath);
        Task<IResponse<LabInfoIdDto>> UploadLabLogo(int labId, string logoPath);
        Task<IResponse<GetLabInfoDto>> GetLabInfo(int userId);
        Task<IResponse<UpdateHealthEntityAddressExcelResultDto>> UpdateHealthEntityAddressFromExcel(List<UpdateHealthEntityAddressDto> addressUpdates);
        Task<IResponse<UpdateDoctorHealthEntityAddressExcelResultDto>> UpdateDoctorHealthEntityAddressFromExcel(List<UpdateDoctorHealthEntityAddressDto> addressUpdates);
        Task<IResponse<UpdateHealthEntityNameExcelResultDto>> UpdateHealthEntityNameFromExcel(List<UpdateHealthEntityNameDto> nameUpdates);
        Task<IResponse<UpdateHealthEntityCityAreaExcelResultDto>> UpdateHealthEntityCityAreaFromExcel(List<UpdateHealthEntityCityAreaDto> cityAreaUpdates);
    }
}
