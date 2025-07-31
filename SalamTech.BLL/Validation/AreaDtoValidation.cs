using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace SalamTech.BLL.Validation
{
  
        internal class AreaDtoValidation : DtoValidationAbstractBase<AreaDto>
        {
            public AreaDtoValidation()
            {
                RuleFor(r => r.Name).NotEmpty();
                RuleFor(r => r.NameAr).NotEmpty();
                RuleFor(r => r.CityId).NotEmpty().GreaterThan(0);

            }
        }
    internal class UpdateAreaDtoValidation : CompositeValidator<UpdateAreaDto>
    {
        public UpdateAreaDtoValidation()
        {

            RegisterBaseValidator(new AreaDtoValidation());
            RuleFor(r => r.Id).GreaterThan(0);
        }
    }


}

