using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace SalamTech.BLL.Validation
{
  
        internal class SpecialistDtoValidation : DtoValidationAbstractBase<SpecialistDto>
        {
            public SpecialistDtoValidation()
            {
                RuleFor(r => r.Name).NotEmpty();
                RuleFor(r => r.NameAr).NotEmpty();
           

            }
        }

    internal class SubSpecialistDtoValidation : DtoValidationAbstractBase<SpecialistDto>
    {
        public SubSpecialistDtoValidation()
        {
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.NameAr).NotEmpty(); 
            RuleFor(r => r.ParentId).NotEmpty().GreaterThan(0);


        }
    }

    internal class UpdateSpecialistDtoValidation : CompositeValidator<UpdateSpecialistDto>
    {
        public UpdateSpecialistDtoValidation()
        {

            RegisterBaseValidator(new SpecialistDtoValidation());
            RuleFor(r => r.Id).GreaterThan(0);
        }
    }

    internal class UpdateSubSpecialistDtoValidation : CompositeValidator<UpdateSpecialistDto>
    {
        public UpdateSubSpecialistDtoValidation()
        {

            RegisterBaseValidator(new SubSpecialistDtoValidation());
            RuleFor(r => r.Id).GreaterThan(0);
        }
    }



}

