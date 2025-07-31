using AutoMapper;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Validation;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Services;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Localization;
using SalamTech.DTO.Features;

namespace SalamTech.BLL
{
    public class ServicesBLL : BaseBLL, IServicesBLL
    {
        private IRepository<Service> _serviceRepository;
        private IRepository<ServiceSpecialist> _serviceSpRepository;
        private IRepository<Doctor> _doctorRepository;
        private IRepository<Specialist> _SpecRepository;
        private IRepository<features> _feturesRepository;
        private IRepository<User> _userRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        public ServicesBLL(IRepository<Service> serviceRepository, IMapper mapper, IUnitOfWork unitOfWork,
            IRepository<ServiceSpecialist> serviceSpRepository,
            IRepository<User> userRepository,
            IRepository<Doctor> doctorRepository, IRepository<features> featuresRepository,
            IRepository<Specialist> SpecRepository
            ) : base(mapper)
        {
            _serviceRepository = serviceRepository;
            _SpecRepository = SpecRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _serviceSpRepository = serviceSpRepository;
            _doctorRepository = doctorRepository;
            _feturesRepository = featuresRepository;
            _userRepository = userRepository;
        }
        public async Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialistId(int SpecialistId, string lang)
        {
            var response = new Response<List<GetServicesDto>>();
            if (SpecialistId > 0)
            {
                var services = await _serviceRepository.Where(serv => serv.ServiceSpecialists.Any(sp => sp.SpecialistId == SpecialistId)).ToListAsync();
                //_serviceSpRepository.Where(sa => sa.SpecialistId == SpecialistId).Select(sa => sa.Service).ToListAsync();
                if (services.Count > 0)
                {
                    var outputEntity = await _serviceRepository.AddAsync(_mapper.Map<Service>(services));
                    response.Data = _mapper.Map<List<GetServicesDto>>(services, opts => opts.Items["Lang"] = lang);
                    return response;
                }
                else
                {
                    response.Success = false;
                    response.Message = ErrorMessage.NoData;
                }
            }
            else
            {
                response.Success = false;
            }
            return response;
        }


        public async Task<IResponse<GetServicesDto>> Create(CreateServicesDto ServicesDto)
        {

            var validator = new ServicesDtoValidation();
            var result = validator.Validate(ServicesDto);

            var response = new Response<GetServicesDto>();
            if (result.IsValid)
            {
                ServicesDto.Inactive = false;
                var serv = _mapper.Map<Service>(ServicesDto);
                serv.ServiceSpecialists = new List<ServiceSpecialist>();
                var servSp = new ServiceSpecialist();
                servSp.SpecialistId = ServicesDto.SpecialityID ?? 0;


                serv.ServiceSpecialists.Add(servSp);
                var outputEntity = await _serviceRepository.AddAsync(serv);

                _unitOfWork.Commit();
                // var ServiceID = outputEntity.Entity.Id;
                // CreateServicesSpecialistDto specialistDto = new CreateServicesSpecialistDto();
                // specialistDto.servicesID = new List<int>() { ServiceID };
                // specialistDto.specialistId = 
                //await CreateServicesSpecialist(specialistDto);
                response.Data = _mapper.Map<GetServicesDto>(outputEntity.Entity);
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.MessageCode = 404;
                response.Message = errorMessages;
            }
            return response;
        }

        public async Task<IResponse<CreateServicesSpecialistDto>> CreateServicesSpecialist(CreateServicesSpecialistDto servicesSpecialist)
        {
            var validator = new ServicesSpecialistDtoValidation();
            var result = validator.Validate(servicesSpecialist);
            var response = new Response<CreateServicesSpecialistDto>();

            if (result.IsValid)
            {
                var outputEntity = await _serviceSpRepository.AddAsync(_mapper.Map<ServiceSpecialist>(servicesSpecialist));
                _unitOfWork.Commit();
                response.Data = _mapper.Map<CreateServicesSpecialistDto>(outputEntity.Entity);
            }
            return response;
        }

        public async Task<IResponse<GetServicesDto>> Update(UpdateServicesDto servicesDto)
        {
            var response = new Response<GetServicesDto>();
            var validator = new UpdateServicesDtoValidation();
            var result = validator.Validate(servicesDto);
            if (result.IsValid)
            {
                _serviceRepository.DisableFilter("InActive");
                var service = await _serviceRepository.GetByIdAsync(servicesDto.id);
                service = _mapper.Map(servicesDto, service);
                if (servicesDto.SpecialityID != null)
                {
                    var sp = _serviceSpRepository.Where(a => a.ServiceId == service.Id).ToList();
                     
                        var exist = sp.Where(a => a.SpecialistId == servicesDto.SpecialityID).FirstOrDefault();
                        if (exist == null)
                        {
                            var sersp = new ServiceSpecialist();
                            sersp.SpecialistId = servicesDto.SpecialityID.Value;
                            sersp.ServiceId = service.Id;
                            _serviceSpRepository.Add(sersp);
                        }
                    
                }
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetServicesDto>(service);
            }
            else
            {
                string errorMessages = string.Join(",", result.Errors.Select(s => s.ErrorMessage).ToArray());
                response.Success = false;
                response.Message = errorMessages;
            }
            return response;


        }

        public async Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialist(int userId, string lang)
        {

            var response = new Response<List<GetServicesDto>>();
            try
            {
                var user =_userRepository.GetById(userId);
                if (user.UserTypeId == 4)
                {
                   
                    var result = await GetAllServices(lang);
                    response.Data = result.Data;
                }
                else
                {
                    var outputEntity = await _doctorRepository.GetAsync(s => s.UserId == userId && s.User.Inactive == false);
                    var specialId = outputEntity.SpecialistId;
                    //await GetServicesBySpecialistId(specialId,lang);
                    var result = await GetServicesBySpecialistId(specialId.Value, lang);
                    response.Data = result.Data;
                    //response.Data = _mapper.Map<List<GetServicesDto>>(await GetServicesBySpecialistId(specialId, lang), opts => opts.Items["Lang"] = lang);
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

        public async Task<IResponse<PagedResultDto<GetAllServicesDto>>> GetAllServicessPagedList(PagedResultRequestDto pagedResultRequestDto)
        {
            FilteredResultRequestDto pagedDto = new FilteredResultRequestDto();
            pagedDto.MaxResultCount = pagedResultRequestDto.MaxResultCount;
            pagedDto.SkipCount = pagedResultRequestDto.SkipCount;
            pagedDto.Lang = "en";
            var response = new Response<PagedResultDto<GetAllServicesDto>>();
            var result = GetPagedList<GetAllServicesDto, Service, long>(pagedDto, _serviceRepository, x => x.Id, null);
            var specs = _SpecRepository.GetAll();

            foreach (var item in result.Items)
            {
                var specServ = _serviceSpRepository.Where(a => a.ServiceId == item.Id).Include("Specialist").ToList();
                if (specServ.Count > 0)
                {
                    item.SpecialityID = specServ[0].Specialist.Id;
                    item.SpecialityName = specServ[0].Specialist.Name;
                    item.SpecialityNameAr = specServ[0].Specialist.NameAr;
                }
            }
            response.Data = result;
            return response;
        }

        public async Task<IResponse<GetServices>> GetServicesById(int Id)
        {

            var response = new Response<GetServices>();
            try
            {
                var outputEntity = await _serviceRepository.GetAsync(us => us.Id == Id);
                response.Data = _mapper.Map<GetServices>(outputEntity);
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }

            return response;
        }

        public async Task<IResponse<List<GetServicesDto>>> GetServices(string lang)
        {
            var response = new Response<List<GetServicesDto>>();
            var services = await _serviceRepository.GetAll().Where(o => o.ParentId == null).ToListAsync();

            response.Data = _mapper.Map<List<GetServicesDto>>(services, opts => opts.Items["Lang"] = lang);
            return response;
        }
        public async Task<IResponse<List<GetServicesDto>>> GetAllServices(string lang)
        {
            var response = new Response<List<GetServicesDto>>();
            var services = await _serviceRepository.GetAll() .ToListAsync();

            response.Data = _mapper.Map<List<GetServicesDto>>(services, opts => opts.Items["Lang"] = lang);
            return response;
        }
        public async Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialistID(int ID, string lang)
        {
            var response = new Response<List<GetServicesDto>>();
            try
            {
                var outputEntity = _serviceSpRepository.Where(s => s.SpecialistId == ID).ToList();
                response.Data = _mapper.Map<List<GetServicesDto>>(outputEntity, opts => opts.Items["Lang"] = lang);

            }
            catch (Exception ex)
            {
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;

            }
            return response;
        }

        public async Task<IResponse<List<GetServicesDto>>> GetServicesBySpecialityID(int userId, string lang)
        {
          
            var response = new Response<List<GetServicesDto>>();
            try
            {
                var user = _userRepository.GetById(userId);
                if (user.UserTypeId == 4)
                {

                    var result = await GetAllServices(lang);
                    response.Data = result.Data;
                }
                else
                {
                    var doctorEntity = await _doctorRepository.GetAsync(doc => doc.UserId == userId);
                    if (doctorEntity == null)
                    {
                        response.Success = false;
                        response.MessageCode = 202;
                        response.Message = "invalid doctor ";
                    }
                    else
                    {
                        var outputEntity = _serviceSpRepository.Where(s => s.SpecialistId == doctorEntity.SpecialistId).ToList();
                        response.Data = _mapper.Map<List<GetServicesDto>>(outputEntity, opts => opts.Items["Lang"] = lang);
                    }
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

        public async Task<IResponse<OperationStatues>> DeleteService(int serviceId)
        {
            var response = new Response<OperationStatues>();
            try
            {
                var SuboutputEntity = _serviceSpRepository.Where(a => a.ServiceId == serviceId).ToList();

                foreach (var item in SuboutputEntity)
                {
                    _serviceSpRepository.Delete(item);
                }
                var outputEntity = _serviceRepository.Where(a => a.Id == serviceId).FirstOrDefault();

                _serviceRepository.Delete(outputEntity);
                _unitOfWork.Commit();
                response.Data = new OperationStatues { Statues = true };
                response.Success = true;
                response.MessageCode = 200;
                response.Message = "";


            }
            catch
            {
                _unitOfWork.Dispose();
                response.Data = new OperationStatues { Statues = false };
                response.Success = false;
                response.MessageCode = 500;
                response.Message = ErrorMessage.InternalServerError;
            }
            return response;
        }



        public async Task<IResponse<List<GetFeaturesDto>>> GetFeatures(string lang)
        {
            var response = new Response<List<GetFeaturesDto>>();
            var services = await _feturesRepository.GetAllListAsync() ;

            response.Data = _mapper.Map<List<GetFeaturesDto>>(services, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<GetFeaturesDto>> CreateFeatures(CreateFeatureDto createFeatureDto)
        {
           

            var response = new Response<GetFeaturesDto>();
         
                 var serv = _mapper.Map<features>(createFeatureDto);

                var outputEntity = await _feturesRepository.AddAsync(serv);
                _unitOfWork.Commit();
                response.Data = _mapper.Map<GetFeaturesDto>(outputEntity.Entity);
       
            return response;
        }



        //private int GetDoctorIdByUSerId(int userId)
        //{
        //    return _doctorRepository.Get(doc => doc.UserId == userId).Id;
        //}

    }


}
