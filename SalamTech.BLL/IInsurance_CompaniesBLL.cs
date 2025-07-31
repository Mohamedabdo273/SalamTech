using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public interface IInsurance_CompaniesBLL
    {
        Task<IResponse<Insurance_CompaniesDto>> GetInsurance_CompaniesById(string Insurance_CompanyID, string lang);
        Task<IResponse<Insurance_CompaniesDto>> CreateInsurance_Company(CreateInsurance_CompaniesDto insurance_CompaniesDto);
        Task<IResponse<List<Insurance_CompaniesDto>>> GetAllInsurance_CompaniesDto(string lang);
        Task<IResponse<OperationStatues>> AddInsuranceToHealthEntity(List<InsertHealthEntity_InsuranceCompaniesDTO> healthEntity_InsuranceCompanies);
        Task<IResponse<getPatient_InsuranceDTO>> CreatePatient_Insurance(CreatePatient_InsuranceDTO createPatient_InsuranceDTO,int UserID, string CardUrl);
        Task<IResponse<List<getPatient_InsuranceDTO>>> GetPatient_Insurance_ByUserID(int UserID);

    }
}
