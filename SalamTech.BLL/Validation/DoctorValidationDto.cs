using FluentValidation;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
    internal class DoctorProfileValidationDto : DtoValidationAbstractBase<ProfileDto>
    {
        public DoctorProfileValidationDto()
        {
            RuleFor(r => r.FirstName).NotEmpty();
            RuleFor(r => r.FirstNameAr).NotEmpty();
            RuleFor(r => r.MiddelName).NotEmpty();
            RuleFor(r => r.MiddelNameAr).NotEmpty();
            RuleFor(r => r.LastName).NotEmpty();
            RuleFor(r => r.LastNameAr).NotEmpty();
            //RuleFor(r => r.Birthday).NotEmpty();
            RuleFor(r => r.GenderId).NotEmpty().InclusiveBetween(1,2);
            //RuleFor(r => r.SeniorityLevelId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.SpecialistId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.NationalityId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.DoctorInfo).Length(0, 500);
            RuleFor(r => r.DoctorInfoAr).Length(0, 500);
            RuleFor(r => r.NationalId).Length(14);


        }
    }
    internal class ExtraDoctorProfileValidationDto : DtoValidationAbstractBase<CreateExtraInfo>
    {
        public ExtraDoctorProfileValidationDto()
        {
            RuleFor(r => r.SeniorityLevelId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.SpecialistId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.DoctorInfo).Length(0, 500);
            RuleFor(r => r.DoctorInfoAr).Length(0, 500);


        }
    }
    internal class DoctorUpdateProfileValidationDto : DtoValidationAbstractBase<UpdateDoctorProfileDto>
    {
        public DoctorUpdateProfileValidationDto()
        {
            RuleFor(r => r.DoctorInfo).Length(0,250);
            RuleFor(r => r.DoctorInfoAr).Length(0, 250);
            RuleFor(r => r.NationalId).Length(14);
            RuleFor(r => r.SyndicateId).NotEmpty().MaximumLength(8);
            
        }
    }


}
