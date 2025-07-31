using FluentValidation;
using SalamTech.DTO.SeniorityLevel;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
 
    internal class SeniorityLevelDtoValidation : DtoValidationAbstractBase<SeniorityLevelDto>
    {
        public SeniorityLevelDtoValidation()
        {
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.NameAr).NotEmpty();
           

        }
    }
    internal class UpdateSeniorityLevelDtoValidation : CompositeValidator<UpdateSeniorityLevelDto>
    {
        public UpdateSeniorityLevelDtoValidation()
        {

            RegisterBaseValidator(new SeniorityLevelDtoValidation());
            RuleFor(r => r.Id).GreaterThan(0);
        }
    }
    
}
