using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;

namespace SalamTech.BLL.Validation
{
    internal class CreateUserDtoValidation : DtoValidationAbstractBase<CreateUserDto>
    {
        int i = 0;
        public CreateUserDtoValidation()
        {
            RuleFor(r => r.Password).NotEmpty().MinimumLength(6);
            //RuleFor(r => r.Email).NotEmpty();
            //RuleFor(r => r.Email).EmailAddress();
            RuleFor(r => r.Phone).NotEmpty();       
            RuleFor(x => x.Phone).Length(11, 11).Must(x => int.TryParse(x, out i));
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.UserTypeId).NotEmpty().InclusiveBetween(1,4);

        }
        
    }
    internal class CreateUserByCSDtoValidation : DtoValidationAbstractBase<CreateUserByCSDto>
    {
        int i = 0;
        public CreateUserByCSDtoValidation()
        {
            RuleFor(r => r.Password).NotEmpty().MinimumLength(6);
            RuleFor(r => r.Email).EmailAddress();
            RuleFor(r => r.Phone).NotEmpty();
            RuleFor(x => x.Phone).Length(11, 11).Must(x => int.TryParse(x, out i));
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.UserTypeId).NotEmpty().InclusiveBetween(1, 4);

        }

    }



}
