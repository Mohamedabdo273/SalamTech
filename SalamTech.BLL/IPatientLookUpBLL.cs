using SalamTech.BLL.BaseReponse;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using SalamTech.DTO.BloodType;
using SalamTech.DTO.MedicineAllergy;
using SalamTech.DTO.FoodAllergy;

namespace SalamTech.BLL
{
    public interface IPatientLookUpBLL
    {
        Task<IResponse<List<GetBloodTypeDto>>> BloodTypes();
        Task<IResponse<List<GetMedicineAllergy>>> GetMedicineAllergy(string lang);
        Task<IResponse<List<GetFoodAllergyDto>>> GetFoodAllergy(string lang);




    }
}
