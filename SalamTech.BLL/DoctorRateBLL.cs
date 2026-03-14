using AutoMapper;
using Localization;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Enums;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.Repositroy.Base;
using System;
using Localization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using SalamTech.DTO.DoctorRate;

namespace SalamTech.BLL
{
    public class DoctorRateBLL:BaseBLL,IDoctorRateBLL
    {
        private IRepository<DoctorRate> _doctorRateRepository;
        private IRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPatientBLL _patientBLL ;
        public DoctorRateBLL(IUnitOfWork unitOfWork,IMapper mapper, IRepository<DoctorRate> doctorRateRepository, IRepository<Patient> patientRepository, IPatientBLL patientBLL):base(mapper)
        {
            _doctorRateRepository = doctorRateRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _patientBLL = patientBLL;
            _patientRepository = patientRepository;
        }
        /// <summary>
        /// Create Doctor Rate
        /// </summary>
        /// <param name="createDoctorRateDto"></param>


        public async Task<IResponse<OperationStatues>> CreateDoctorRate(CreateDoctorRateDto createDoctorRateDto, int userId)
        {
            var response = new Response<OperationStatues>();
            var validator = new DoctorRateDtoValidation();
            var result = validator.Validate(createDoctorRateDto);
            if (result.IsValid)
            {
                try
                {
                   
                        var doctorRate = _mapper.Map<DoctorRate>(createDoctorRateDto);
                        doctorRate.PatientId = _patientBLL.GetPatientIdByUSerId(userId);
                        
                        doctorRate.CreatedDate = DateTime.Now;
                        var outputEntity = await _doctorRateRepository.AddAsync(doctorRate);
                        _unitOfWork.Commit();
                        response.Data = new OperationStatues { Statues = true };
                        response.Success = true;
                        response.MessageCode = 200;
                 
                

                }
                catch(Exception ex)
                {
                    _unitOfWork.Dispose();
                    response.Success = false;
                    response.MessageCode = 500;
                    response.Message = ErrorMessage.InternalServerError;
                }
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 400;
                response.Message = errorMessages;
            }

            return response;
        }

        public async Task<IResponse<List<GetDoctorRateDto>>> GetDoctorRateById(int doctorId, string lang)
        {
            var response = new Response<List<GetDoctorRateDto>>();
            try
            {
                var patientRates = await _doctorRateRepository.Where(ra =>   ra.DoctorId==doctorId).ToListAsync();
                if (patientRates.Count > 0)
                {
                    response.Data = _mapper.Map<List<GetDoctorRateDto>>(patientRates, opts => opts.Items["Lang"] = lang);
                    return response;

                }
                else
                {
                    response.Success = false;
                    response.Message = ErrorMessage.NoData;
                }

            }
            catch(Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;

        }




        public async Task<IResponse<PagedResultDto<GetDoctorRateDto>>> GetDoctorRateByDoctorIdPagedList(DoctorRatePagedList doctorRatePagedList, string lang)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = doctorRatePagedList.MaxResultCount;
            pagedDto.SkipCount = doctorRatePagedList.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<GetDoctorRateDto>>();
            var result = GetPagedList<GetDoctorRateDto, DoctorRate, long>(pagedDto, _doctorRateRepository, x => x.Id, x =>  x.DoctorId==doctorRatePagedList.DoctorId);
            response.Data = result;
            return response;

        }

      

        public async Task<IResponse<PagedResultDto<GetDoctorRateDto>>> GetAllDoctorRateByDoctorIdPagedList(DoctorRatePagedList doctorRatePagedList, string lang)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = doctorRatePagedList.MaxResultCount;
            pagedDto.SkipCount = doctorRatePagedList.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<GetDoctorRateDto>>();
            var result = GetPagedList<GetDoctorRateDto, DoctorRate, long>(pagedDto, _doctorRateRepository, x => x.Id, x => x.DoctorId == doctorRatePagedList.DoctorId);
            response.Data = result;
            return response;

        }
        public async Task<IResponse<PagedResultDto<GetDoctorRateDto>>> GetAllDoctorRateByDoctorIdPagedListCs(PagedResultRequestDto doctorRatePagedList, string lang)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = doctorRatePagedList.MaxResultCount;
            pagedDto.SkipCount = doctorRatePagedList.SkipCount;
            pagedDto.Lang = lang;
            var response = new Response<PagedResultDto<GetDoctorRateDto>>();
            var result = GetPagedList<GetDoctorRateDto, DoctorRate, long>(pagedDto, _doctorRateRepository, x => x.Id, null);
            response.Data = result;
            return response;

        }
        public async Task<IResponse<List<GetDoctorReviews>>> GetDoctorReviews(int doctorId, string lang)
        {
            var response = new Response<List<GetDoctorReviews>>();
            try
            {
                var patientRates = await _doctorRateRepository.Where(ra =>  ra.DoctorId == doctorId).ToListAsync();
                if (patientRates.Count > 0)
                {
                    var mapped = _mapper.Map<List<GetDoctorReviews>>(patientRates, opts => opts.Items["Lang"] = string.IsNullOrWhiteSpace(lang) ? "en" : lang);
                    response.Data = mapped;
                    return response;

                }
                else
                {
                    response.Success = false;
                    response.Message = ErrorMessage.NoData;
                }

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }


        //public async Task<IResponse<OperationStatues>> CreateDoctorRate(CreateDoctorRateDto createDoctorRateDto, int userId)
        //{
        //    var response = new Response<OperationStatues>();
        //    var validator = new DoctorRateDtoValidation();
        //    var result = validator.Validate(createDoctorRateDto);
        //    if (result.IsValid)
        //    {
        //        try
        //        {
        //            //var patient = await _patientRepository.GetAsync(pa => pa.UserId == userId);

        //            //if (patient != null)
        //            //{
        //            var patientId = _patientBLL.GetPatientIdByUSerId(userId);
        //            var doctorRate = _mapper.Map<DoctorRate>(createDoctorRateDto);
        //            doctorRate.PatientId = patientId;
        //            doctorRate.StatueId = (int)DoctorStatus.InReview;
        //            var outputEntity = await _doctorRateRepository.AddAsync(doctorRate);
        //            _unitOfWork.Commit();
        //            // response.Data = _mapper.Map<OperationStatues>(outputEntity.Entity);
        //            response.Success = true;
        //            response.MessageCode = 200;
        //            //}

        //        }
        //        catch (Exception ex)
        //        {
        //            _unitOfWork.Dispose();
        //            response.Success = false;
        //            response.MessageCode = 500;
        //            response.Message = ErrorMessage.InternalServerError;
        //        }
        //    }
        //    else
        //    {
        //        string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
        //        response.Success = false;
        //        response.MessageCode = 400;
        //        response.Message = errorMessages;
        //    }

        //    return response;
        //}
    }
}
