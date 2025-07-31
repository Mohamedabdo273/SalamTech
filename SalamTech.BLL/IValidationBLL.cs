using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
   public interface IValidationBLL
    {
        Task<IResponse<ValidationImageDto>> GetImageValidation();
    }
}
