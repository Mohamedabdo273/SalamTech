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
        
         
        private IDoctorBLL _doctorbll;
        
       

        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
         
        public OffersBLL( 
            IMapper mapper, IUnitOfWork unitOfWork 
            , IRepository<ActiveOffers_Totals> activeOffers_Totals
            , IRepository<ActiveOffers> activeOffers
            , IRepository<HealthEntity> healthEntity
            
            , IDoctorBLL doctorbll



            )
        {
            
            _mapper = mapper;
            _unitOfWork = unitOfWork;

            _activeOffers_Totals = activeOffers_Totals;
            _activeOffers = activeOffers;
            _healthEntity = healthEntity;
             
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
    }
}
