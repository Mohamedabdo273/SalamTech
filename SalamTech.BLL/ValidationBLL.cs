using Localization;
using SalamTech.BLL.BaseReponse;
using SalamTech.DTO.Validation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SalamTech.BLL
{
   public class ValidationBLL:IValidationBLL
    {
       public async Task<IResponse<ValidationImageDto>> GetImageValidation()
        {
            var response = new Response<ValidationImageDto>();
            ValidationImageDto validationImageDto = new ValidationImageDto();
            validationImageDto.ImageExtensions = new List<string>() { "jpg", "png", "jpeg" };
            validationImageDto.ImageSize = 5242880;
            validationImageDto.ExtensionErrorMessage = ErrorMessage.ImageExtensionError;
            validationImageDto.SizeErrorMessage = ErrorMessage.ImageSizeError;
            response.Data = validationImageDto;
            response.Success = true;
            return response;
        }

    }
}
