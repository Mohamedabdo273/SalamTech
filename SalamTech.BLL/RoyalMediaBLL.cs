using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
    public class RoyalMediaBLL : IRoyalMediaBLL
    {
        private readonly IRepository<RoyalMediaFormcs> _royalMediaRepository;
        private readonly IRepository<RequestTypeRoyalMedia> _requestTypeRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public RoyalMediaBLL(
            IRepository<RoyalMediaFormcs> royalMediaRepository,
            IRepository<RequestTypeRoyalMedia> requestTypeRepository,
            IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _royalMediaRepository = royalMediaRepository;
            _requestTypeRepository = requestTypeRepository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IResponse<GetRoyalMediaFormcsDto>> CreateForm(CreateRoyalMediaFormcsDto dto)
        {
            var response = new Response<GetRoyalMediaFormcsDto>();

            dto.FullName = BuildFullName(dto.FirstName, dto.MiddleName, dto.LastName);

            var requestType = await _requestTypeRepository.GetByIdAsync(dto.RequestTypeId);
            if (requestType == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Request type not found";
                return response;
            }

            var entity = _mapper.Map<RoyalMediaFormcs>(dto);
            var result = await _royalMediaRepository.AddAsync(entity);
            _unitOfWork.Commit();

            response.Data = _mapper.Map<GetRoyalMediaFormcsDto>(result.Entity);
            response.Data.RequestTypeName = requestType.Name;
            response.Data.RequestTypeNameAr = requestType.NameAr;
            return response;
        }

        public async Task<IResponse<GetRoyalMediaFormcsDto>> UpdateForm(UpdateRoyalMediaFormcsDto dto)
        {
            var response = new Response<GetRoyalMediaFormcsDto>();

            dto.FullName = BuildFullName(dto.FirstName, dto.MiddleName, dto.LastName);

            var requestType = await _requestTypeRepository.GetByIdAsync(dto.RequestTypeId);
            if (requestType == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Request type not found";
                return response;
            }

            var entity = await _royalMediaRepository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Royal media form not found";
                return response;
            }

            entity = _mapper.Map(dto, entity);
            _unitOfWork.Commit();

            response.Data = _mapper.Map<GetRoyalMediaFormcsDto>(entity);
            response.Data.RequestTypeName = requestType.Name;
            response.Data.RequestTypeNameAr = requestType.NameAr;
            return response;
        }

        public async Task<IResponse<bool>> DeleteForm(int id)
        {
            var response = new Response<bool>();
            var entity = await _royalMediaRepository.GetByIdAsync(id);
            if (entity == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Royal media form not found";
                response.Data = false;
                return response;
            }

            _royalMediaRepository.Delete(entity);
            _unitOfWork.Commit();

            response.Data = true;
            return response;
        }

        public async Task<IResponse<GetRoyalMediaFormcsDto>> GetFormById(int id)
        {
            var response = new Response<GetRoyalMediaFormcsDto>();
            var entity = await _royalMediaRepository
                .GetAllIncluding(x => x.RequestTypeRoyalMedia)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (entity == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Royal media form not found";
                return response;
            }

            response.Data = _mapper.Map<GetRoyalMediaFormcsDto>(entity);
            return response;
        }

        public async Task<IResponse<List<GetRoyalMediaFormcsDto>>> GetAllForms()
        {
            var response = new Response<List<GetRoyalMediaFormcsDto>>();
            var entities = await _royalMediaRepository
                .GetAllIncluding(x => x.RequestTypeRoyalMedia)
                .OrderByDescending(x => x.Id)
                .ToListAsync();

            response.Data = _mapper.Map<List<GetRoyalMediaFormcsDto>>(entities);
            return response;
        }

        public async Task<IResponse<GetRequestTypeRoyalMediaDto>> CreateRequestType(CreateRequestTypeRoyalMediaDto dto, string lang)
        {
            var response = new Response<GetRequestTypeRoyalMediaDto>();
            var entity = _mapper.Map<RequestTypeRoyalMedia>(dto);
            var result = await _requestTypeRepository.AddAsync(entity);
            _unitOfWork.Commit();

            response.Data = MapRequestType(result.Entity, lang);
            return response;
        }

        public async Task<IResponse<GetRequestTypeRoyalMediaDto>> UpdateRequestType(UpdateRequestTypeRoyalMediaDto dto, string lang)
        {
            var response = new Response<GetRequestTypeRoyalMediaDto>();
            var entity = await _requestTypeRepository.GetByIdAsync(dto.Id);
            if (entity == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Request type not found";
                return response;
            }

            entity = _mapper.Map(dto, entity);
            _unitOfWork.Commit();

            response.Data = MapRequestType(entity, lang);
            return response;
        }

        public async Task<IResponse<bool>> DeleteRequestType(int id)
        {
            var response = new Response<bool>();
            var entity = await _requestTypeRepository.GetByIdAsync(id);
            if (entity == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Request type not found";
                response.Data = false;
                return response;
            }

            var isUsed = await _royalMediaRepository.GetAllAsNoTracking().AnyAsync(x => x.RequestTypeId == id);
            if (isUsed)
            {
                response.Success = false;
                response.MessageCode = 400;
                response.Message = "Cannot delete request type because it is used by forms";
                response.Data = false;
                return response;
            }

            _requestTypeRepository.Delete(entity);
            _unitOfWork.Commit();

            response.Data = true;
            return response;
        }

        public async Task<IResponse<GetRequestTypeRoyalMediaDto>> GetRequestTypeById(int id, string lang)
        {
            var response = new Response<GetRequestTypeRoyalMediaDto>();
            var entity = await _requestTypeRepository.GetByIdAsync(id);
            if (entity == null)
            {
                response.Success = false;
                response.MessageCode = 404;
                response.Message = "Request type not found";
                return response;
            }

            response.Data = MapRequestType(entity, lang);
            return response;
        }

        public async Task<IResponse<List<GetRequestTypeRoyalMediaDto>>> GetAllRequestTypes(string lang)
        {
            var response = new Response<List<GetRequestTypeRoyalMediaDto>>();
            var entities = await _requestTypeRepository.GetAllAsNoTracking().OrderBy(x => x.Id).ToListAsync();
            response.Data = entities.Select(x => MapRequestType(x, lang)).ToList();
            return response;
        }

        private static GetRequestTypeRoyalMediaDto MapRequestType(RequestTypeRoyalMedia entity, string lang)
        {
            var useArabic = !string.IsNullOrWhiteSpace(lang) && lang.ToLower() == "ar";
            return new GetRequestTypeRoyalMediaDto
            {
                Id = entity.Id,
                Name = useArabic ? entity.NameAr : entity.Name
            };
        }

        private static string BuildFullName(string firstName, string middleName, string lastName)
        {
            return $"{(firstName ?? string.Empty).Trim()}*{(middleName ?? string.Empty).Trim()}*{(lastName ?? string.Empty).Trim()}";
        }
    }
}
