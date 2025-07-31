using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using SalamTech.DTO.Services;

namespace SalamTech.BLL.Validation
{

    internal class ServicesDtoValidation : DtoValidationAbstractBase<ServicesDto>
    {
        public ServicesDtoValidation()
        {
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.NameAr).NotEmpty();
 
        }
    }
    internal class ServicesSpecialistDtoValidation : DtoValidationAbstractBase<CreateServicesSpecialistDto>
    {
        public ServicesSpecialistDtoValidation()
        {
            RuleFor(r => r.specialistId).NotEmpty();
            RuleFor(r => r.servicesID).NotEmpty().Must(li => li.Count > 0);
        
        }
    }
    internal class UpdateServicesDtoValidation : DtoValidationAbstractBase<UpdateServicesDto>
    {
        public UpdateServicesDtoValidation()
        {

            RuleFor(r => r.id).GreaterThan(0);

        }
    }
   

}
