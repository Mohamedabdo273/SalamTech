using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
 

namespace SalamTech.BLL
{
    public class Insurance_CompaniesBLL : BaseBLL, IInsurance_CompaniesBLL
    {
        private IRepository<Insurance_Companies> _insurance_CompaniesRepository;
         private IRepository<HealthEntity_InsuranceCompanies> _HealthEntity_InsuranceCompaniesRepository;
        private IRepository<Patient_Insurance> _patient_InsuranceRepository;
        private IRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public Insurance_CompaniesBLL(IRepository<Insurance_Companies> insurance_CompaniesRepository,
            IRepository<HealthEntity_InsuranceCompanies> HealthEntity_InsuranceCompaniesRepository,
            IRepository<Patient_Insurance> patient_InsuranceRepository,
            IRepository<Patient> patientRepository,
            IMapper mapper,

            IUnitOfWork unitOfWork) : base(mapper)
        {
            _insurance_CompaniesRepository = insurance_CompaniesRepository;
            _HealthEntity_InsuranceCompaniesRepository = HealthEntity_InsuranceCompaniesRepository;
            _patient_InsuranceRepository = patient_InsuranceRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<IResponse<Insurance_CompaniesDto>> GetInsurance_CompaniesById(string Insurance_CompanyID, string lang)
        {
            var response = new Response<Insurance_CompaniesDto>();
            var insurance_Company = await _insurance_CompaniesRepository.Where(ci => ci.ID == Insurance_CompanyID).FirstOrDefaultAsync();
            response.Data = _mapper.Map<Insurance_CompaniesDto>(insurance_Company, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<Insurance_CompaniesDto>> CreateInsurance_Company(CreateInsurance_CompaniesDto insurance_CompaniesDto)
        {


            var response = new Response<Insurance_CompaniesDto>();

            var entity = _mapper.Map<Insurance_Companies>(insurance_CompaniesDto);
            entity.ID = Guid.NewGuid().ToString();
            var outputEntity = await _insurance_CompaniesRepository.AddAsync(entity);

            _unitOfWork.Commit();

            response.Data = _mapper.Map<Insurance_CompaniesDto>(outputEntity.Entity);

            return response;
        }
       
        public async Task<IResponse<List<Insurance_CompaniesDto>>> GetAllInsurance_CompaniesDto(string lang)
        {
            var response = new Response<List<Insurance_CompaniesDto>>();
            var Insurance_Companies = await _insurance_CompaniesRepository.GetAll().ToListAsync();
            var data = _mapper.Map<List<Insurance_CompaniesDto>>(Insurance_Companies, opts => opts.Items["Lang"] = lang).OrderBy(a=>a.Name).ToList();
            response.Data = data;

            return response;
        }

        public async Task<IResponse<OperationStatues>> AddInsuranceToHealthEntity(List<InsertHealthEntity_InsuranceCompaniesDTO> healthEntity_InsuranceCompanies)
        {
            var response = new Response<OperationStatues>();
            try
            {
                foreach (var item in healthEntity_InsuranceCompanies)
                {
                    var insurance_Company = await _insurance_CompaniesRepository.Where(ci => ci.ID == item.InsCompanyID).FirstOrDefaultAsync();
                    if (insurance_Company == null)
                    {
                        Insurance_Companies comp = new Insurance_Companies();
                        comp.ID = item.InsCompanyID;
                        comp.Name = item.InsuranceCompanyName;
                        await _insurance_CompaniesRepository.AddAsync(comp);

                        _unitOfWork.Commit();

                    }
                    await _HealthEntity_InsuranceCompaniesRepository.AddAsync(_mapper.Map<HealthEntity_InsuranceCompanies>(item));
                    _unitOfWork.Commit();
                }
                response.Success = true;
            }
            catch (Exception ex) { response.Success = false; }
            return response;
        }

        public async Task<IResponse<getPatient_InsuranceDTO>> CreatePatient_Insurance(CreatePatient_InsuranceDTO createPatient_InsuranceDTO,int UserID, string CardUrl)
            {
            var response = new Response<getPatient_InsuranceDTO>();
            try
            {

                var patient = await _patientRepository.GetAsync(pat => pat.UserId == UserID);
                var entity = _mapper.Map<Patient_Insurance>(createPatient_InsuranceDTO);
                entity.ImageURL = CardUrl;
                entity.PatientID = patient.Id;
                var outputEntity = await _patient_InsuranceRepository.AddAsync(entity);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<getPatient_InsuranceDTO>(outputEntity.Entity);
                response.Success = true;
                response.MessageCode = 200;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;


        }
        public async Task<IResponse<List<getPatient_InsuranceDTO>>> GetPatient_Insurance_ByUserID(int UserID)
        {
            var response = new Response<List<getPatient_InsuranceDTO>>();
            try
            {
                var patient = _patientRepository.Where(a => a.UserId == UserID).FirstOrDefault();
                if (patient == null)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = "Invalid Patient";
                }
                else
                {
                    var outputEntityList = await _patient_InsuranceRepository.Where(doc => doc.PatientID == patient.Id).ToListAsync();
                    response.Data = _mapper.Map<List<getPatient_InsuranceDTO>>(outputEntityList);
                }
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ex.Message;
            }
            return response;
        }

    }
}
