using AutoMapper;
using SalamTech.BLL.BaseReponse;
using SalamTech.Core.Entities;
using SalamTech.Core.Infrastructure;
using SalamTech.DTO;
using SalamTech.Repositroy.Base;
using System;
using System.Collections.Generic;
using System.Text;
using Localization;
using System.Threading.Tasks;
using SalamTech.DTO.BloodType;
using SalamTech.DTO.MedicineAllergy;
using SalamTech.DTO.FoodAllergy;


namespace SalamTech.BLL
{
     public class PatientLookUpBLL : IPatientLookUpBLL
      {
        private IRepository<BloodType>_bloodTypeRepository;
        private IRepository<MedicineAllergy> _medicineAllergyRepository;
        private IRepository<FoodAllergy> _foodAllergyRepository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public PatientLookUpBLL(IRepository<BloodType> bloodType,IRepository<MedicineAllergy>medicineAllergyRepository,IRepository<FoodAllergy> foodAllergyRepository,IUnitOfWork unitOfWork, IMapper mapper)
        {
            _bloodTypeRepository = bloodType;
            _medicineAllergyRepository = medicineAllergyRepository;
            _foodAllergyRepository = foodAllergyRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        
        }
        public async Task<IResponse<List<GetBloodTypeDto>>> BloodTypes()
        {

            var response = new Response<List<GetBloodTypeDto>>();

            var bloodTypes = await _bloodTypeRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetBloodTypeDto>>(bloodTypes);
            return response;
        }

        public async Task<IResponse<List<GetMedicineAllergy>>> GetMedicineAllergy(string lang )
        {
            var response = new Response<List<GetMedicineAllergy>>();

            var medicines = await _medicineAllergyRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetMedicineAllergy>>(medicines, opts => opts.Items["Lang"] = lang);
            return response;
        }

        public async Task<IResponse<List<GetFoodAllergyDto>>> GetFoodAllergy(string lang)
        {
            var response = new Response<List<GetFoodAllergyDto>>();

            var foods = await _foodAllergyRepository.GetAllListAsync();
            response.Data = _mapper.Map<List<GetFoodAllergyDto>>(foods, opts => opts.Items["Lang"] = lang);
            return response;
        }
    }
}
