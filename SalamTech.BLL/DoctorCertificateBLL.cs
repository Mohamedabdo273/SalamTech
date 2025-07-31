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

namespace SalamTech.BLL
{
   public class DoctorCertificateBLL:IDoctorCertificateBLL
    {
        private IRepository<DoctorCertificate> _certificateRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public DoctorCertificateBLL(IRepository<DoctorCertificate> certificateRepository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _certificateRepository = certificateRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }
        public async Task<IResponse<List<GetCertificateDto>>> GetCertificate()
        {
            var response = new Response<List<GetCertificateDto>>();
            var certificates = await _certificateRepository.GetAll().ToListAsync();
            
            response.Data= _mapper.Map<List<GetCertificateDto>>(certificates);
            return response;
        }

        ///-------------------------------------------------------------------------------------------------
        /// <summary>   Creates a new Certificate. </summary>
        ///
        /// <param name="certificateDto">  The certificate dto. </param>
        ///
        /// <returns>    CertificateDto. </returns>
        ///-------------------------------------------------------------------------------------------------

        public async Task<IResponse<GetDoctorCertificateDto>> Create(CreateDoctorCertificateDto certificateDto)
        {
            var validator = new DoctorCertificateDtoValidation();
            var result = validator.Validate(certificateDto);

            var response = new Response<GetCertificateDto>();
            if (result.IsValid)
            {

                var outputEntity = await _certificateRepository.AddAsync(_mapper.Map<DoctorCertificate>(certificateDto));

                _unitOfWork.Commit();

                response.Data = _mapper.Map<GetCertificateDto>(outputEntity.Entity);
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.Message = errorMessages;
            }
            return response;
        }

       
    }
}
