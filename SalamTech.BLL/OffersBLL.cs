using AutoMapper;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.DTO.Day;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SalamTech.DTO.CRM;
using SalamTech.DTO.Offers;
using SalamTech.DTO.HealthEntityDto;
using System.Linq;
namespace SalamTech.BLL
{

    public class OffersBLL : IOffersBLL
    {
       
        private IRepository<ActiveOffers_Totals> _activeOffers_Totals;
        private IRepository<ActiveOffers> _activeOffers;
        private IRepository<HealthEntity> _healthEntity;
        private IRepository<Offer_Categories> _offerCategoriesRepository;
        
         
        private IDoctorBLL _doctorbll;
        
       

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
         
        public OffersBLL( 
            IMapper mapper, IUnitOfWork unitOfWork 
            , IRepository<ActiveOffers_Totals> activeOffers_Totals
            , IRepository<ActiveOffers> activeOffers
            , IRepository<HealthEntity> healthEntity
            , IRepository<Offer_Categories> offerCategoriesRepository
            , IDoctorBLL doctorbll



            )
        {
            
            _mapper = mapper;
            _unitOfWork = unitOfWork;

            _activeOffers_Totals = activeOffers_Totals;
            _activeOffers = activeOffers;
            _healthEntity = healthEntity;
            _offerCategoriesRepository = offerCategoriesRepository;
             
            _doctorbll = doctorbll;
            
           

        }
       
 

        public async Task<IResponse<List<ActiveOffersCountDTO>>> GetActiveOffers(string lang)
        {
            var response = new Response<List<ActiveOffersCountDTO>>();

            var offers = await _activeOffers_Totals.GetAllListAsync();

            response.Data = _mapper.Map<List<ActiveOffersCountDTO>>(offers, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<List<ActiveOffersDTO>>> GetActiveOffersDetails(string lang,int OfferCategoryID)
        {
            var response = new Response<List<ActiveOffersDTO>>();

            var offers = await _activeOffers.GetManyAsync(a=>a.L1ID==OfferCategoryID || OfferCategoryID==0);

            var offersDTOs = _mapper.Map<List<ActiveOffersDTO>>(offers);
            foreach (var item in offersDTOs)
            {
                item.getDoctorWorkingSchedualDtos = _doctorbll._getDoctorClinicSchedualByClinicId(item.HealthEntityId, 1, lang);
                var HE = _healthEntity.GetById(item.HealthEntityId);

                var doctor = _mapper.Map<GetDoctorDto>(HE.HealthEntityDoctors.FirstOrDefault().Doctor, opts => opts.Items["Lang"] = lang);

                var health = _mapper.Map<GetHealthEntityDoctorDto>(HE, opts => opts.Items["Lang"] = lang);
              item.doctorDto = doctor;
                item.HealthEntityDTO = health;
            }
            response.Data = offersDTOs;
            return response;
        }
        public async Task<IResponse<ActiveOffersDTO>> GetActiveOffersByOfferID(string lang, int OfferID)
        {
            var response = new Response<ActiveOffersDTO>();

            var offers =   _activeOffers.GetById(OfferID);

            var offersDTOs = _mapper.Map<ActiveOffersDTO>(offers);

            offersDTOs.getDoctorWorkingSchedualDtos = _doctorbll._getDoctorClinicSchedualByClinicId(offersDTOs.HealthEntityId, 1, lang);
                var HE = _healthEntity.GetById(offersDTOs.HealthEntityId);

                var doctor = _mapper.Map<GetDoctorDto>(HE.HealthEntityDoctors.FirstOrDefault().Doctor, opts => opts.Items["Lang"] = lang);

                var health = _mapper.Map<GetHealthEntityDoctorDto>(HE, opts => opts.Items["Lang"] = lang);
            offersDTOs.doctorDto = doctor;
            offersDTOs.HealthEntityDTO = health;
            
            response.Data = offersDTOs;
            return response;
        }

        public async Task<IResponse<GetActiveOffers_TotalsDto>> CreateActiveOffers_Totals(CreateActiveOffers_TotalsDto dto)
        {
            var response = new Response<GetActiveOffers_TotalsDto>();
            try
            {
                var entity = new Offer_Categories
                {
                    NameEn = dto.NameEn,
                    NameAr = dto.NameAr,
                    image = dto.Image,
                    SpecID = dto.SpecID,
                    ParentID = null // Main category
                };

                var result = await _offerCategoriesRepository.AddAsync(entity);
                _unitOfWork.Commit();

                var mappedResult = new GetActiveOffers_TotalsDto
                {
                    Id = result.Entity.id,
                    NameEn = result.Entity.NameEn,
                    NameAr = result.Entity.NameAr,
                    Image = result.Entity.image,
                    SpecID = result.Entity.SpecID ?? 0,
                    OfferCount = 0 // Will be calculated from related offers
                };

                response.Data = mappedResult;
                response.Success = true;
                response.Message = "Offer category created successfully";
                return response;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
                return response;
            }
        }

        public async Task<IResponse<GetActiveOffers_TotalsDto>> UpdateActiveOffers_Totals(UpdateActiveOffers_TotalsDto dto)
        {
            var response = new Response<GetActiveOffers_TotalsDto>();
            try
            {
                var entity = await _offerCategoriesRepository.GetByIdAsync(dto.Id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Offer category not found";
                    response.MessageCode = 404;
                    return response;
                }

                if (!string.IsNullOrEmpty(dto.NameEn))
                    entity.NameEn = dto.NameEn;
                if (!string.IsNullOrEmpty(dto.NameAr))
                    entity.NameAr = dto.NameAr;
                if (!string.IsNullOrEmpty(dto.Image))
                    entity.image = dto.Image;
                if (dto.SpecID.HasValue)
                    entity.SpecID = dto.SpecID.Value;

                _offerCategoriesRepository.Update(entity);
                _unitOfWork.Commit();

                var mappedResult = new GetActiveOffers_TotalsDto
                {
                    Id = entity.id,
                    NameEn = entity.NameEn,
                    NameAr = entity.NameAr,
                    Image = entity.image,
                    SpecID = entity.SpecID ?? 0,
                    OfferCount = 0 // Will be calculated from related offers
                };

                response.Data = mappedResult;
                response.Success = true;
                response.Message = "Offer category updated successfully";
                return response;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
                return response;
            }
        }

        public async Task<IResponse<GetActiveOffers_TotalsDto>> GetActiveOffers_TotalsById(int id)
        {
            var response = new Response<GetActiveOffers_TotalsDto>();
            try
            {
                var entity = await _offerCategoriesRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Offer category not found";
                    response.MessageCode = 404;
                    return response;
                }

                var mappedResult = new GetActiveOffers_TotalsDto
                {
                    Id = entity.id,
                    NameEn = entity.NameEn,
                    NameAr = entity.NameAr,
                    Image = entity.image,
                    SpecID = entity.SpecID ?? 0,
                    OfferCount = entity.HealthEntityOffers?.Count ?? 0
                };

                response.Data = mappedResult;
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
                return response;
            }
        }

        public async Task<IResponse<List<GetActiveOffers_TotalsDto>>> GetAllActiveOffers_Totals()
        {
            var response = new Response<List<GetActiveOffers_TotalsDto>>();
            try
            {
                var entities = _offerCategoriesRepository.Where(x => x.ParentID == null).ToList();
                var mappedResult = entities.Select(entity => new GetActiveOffers_TotalsDto
                {
                    Id = entity.id,
                    NameEn = entity.NameEn,
                    NameAr = entity.NameAr,
                    Image = entity.image,
                    SpecID = entity.SpecID ?? 0,
                    OfferCount = entity.HealthEntityOffers?.Count ?? 0
                }).ToList();

                response.Data = mappedResult;
                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
                return response;
            }
        }

        public async Task<IResponse<bool>> DeleteActiveOffers_Totals(int id)
        {
            var response = new Response<bool>();
            try
            {
                var entity = await _offerCategoriesRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    response.Success = false;
                    response.Message = "Offer category not found";
                    response.MessageCode = 404;
                    return response;
                }

                _offerCategoriesRepository.Delete(entity);
                _unitOfWork.Commit();

                response.Data = true;
                response.Success = true;
                response.Message = "Offer category deleted successfully";
                return response;
            }
            catch (Exception ex)
            {
                _unitOfWork.Dispose();
                response.Success = false;
                response.Message = ex.Message;
                response.MessageCode = 500;
                return response;
            }
        }
    }
}
