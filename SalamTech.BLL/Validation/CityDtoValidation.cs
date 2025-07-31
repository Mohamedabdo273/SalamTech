using FluentValidation;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
   
    internal class CityDtoValidation : DtoValidationAbstractBase<CityDto>
    {
        public CityDtoValidation()
        {
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.NameAr).NotEmpty();
            RuleFor(r => r.CountryId).NotEmpty().GreaterThan(0);

        }
    }
    internal class UpdateCityDtoValidation : CompositeValidator<UpdateCityDto>
    {
        public UpdateCityDtoValidation()
        {

            RegisterBaseValidator(new CityDtoValidation());
            RuleFor(r => r.Id).GreaterThan(0);
        }
    }
}
