using AutoMapper;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO.Patient;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class PatientRelationshipTypeBLL :  IPatientRelationshipTypeBLL
    {
        private readonly IRepository<PatientRelationshipType> _patientRelationshipTypeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;



        public PatientRelationshipTypeBLL(
            IRepository<PatientRelationshipType> patientRelationshipTypeRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _patientRelationshipTypeRepository = patientRelationshipTypeRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<List<GetPatientRelationshipTypeDto>>> GetAll(string lang = "en")
        {
            var response = new Response<List<GetPatientRelationshipTypeDto>>();
            try
            {
                var relationshipTypes = _patientRelationshipTypeRepository.GetAllAsNoTracking().ToList();
                var dtos = _mapper.Map<List<GetPatientRelationshipTypeDto>>(
                    relationshipTypes,
                    opts => 
                    {
                        opts.Items["Lang"] = lang.ToLower();
                    }
                );
                
                response.Data = dtos;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetPatientRelationshipTypeDto>> GetById(int id, string lang = "en")
        {
            var response = new Response<GetPatientRelationshipTypeDto>();
            try
            {
                var relationshipType = await _patientRelationshipTypeRepository.GetByIdAsync(id);
                if (relationshipType == null)
                {
                    response.Success = false;
                    response.Message = "Relationship type not found";
                    return response;
                }

                var dto = _mapper.Map<GetPatientRelationshipTypeDto>(
                    relationshipType,
                    opts => opts.Items["Lang"] = lang.ToLower()
                );

                response.Data = dto;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }
        public async Task<IResponse<GetPatientRelationshipTypeDto>> Create(CreatePatientRelationshipTypeDto dto)
        {
            var response = new Response<GetPatientRelationshipTypeDto>();
            try
            {
                var entity = _mapper.Map<PatientRelationshipType>(dto);
                await _patientRelationshipTypeRepository.AddAsync(entity);
                 _unitOfWork.Commit();

                var resultDto = _mapper.Map<GetPatientRelationshipTypeDto>(entity);
                response.Data = resultDto;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<GetPatientRelationshipTypeDto>> Update(UpdatePatientRelationshipTypeDto dto)
        {
            var response = new Response<GetPatientRelationshipTypeDto>();
            try
            {
                var existingEntity = await _patientRelationshipTypeRepository.GetByIdAsync(dto.Id);
                if (existingEntity == null)
                {
                    response.Success = false;
                    response.Message = "Relationship type not found";
                    return response;
                }

                _mapper.Map(dto, existingEntity);
                _patientRelationshipTypeRepository.Update(existingEntity);
                 _unitOfWork.Commit();

                var resultDto = _mapper.Map<GetPatientRelationshipTypeDto>(existingEntity);
                response.Data = resultDto;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }

        public async Task<IResponse<bool>> Delete(int id)
        {
            var response = new Response<bool>();
            try
            {
                var entity = await _patientRelationshipTypeRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Relationship type not found";
                    return response;
                }

                _patientRelationshipTypeRepository.Delete(entity);
                 _unitOfWork.Commit();

                response.Data = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                return response;
            }
        }
    }
}
