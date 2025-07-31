using FluentValidation;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
    

    internal class HealthEntityGallaryDtoValidation : DtoValidationAbstractBase<CreateHealthEntityGalleryDto>
    {
        public HealthEntityGallaryDtoValidation()
        {
            //RuleFor(r => r.HealthEntityId).NotEmpty();
            //RuleFor(r => r.ImageUrl).NotEmpty();
           
        }
    }
}
