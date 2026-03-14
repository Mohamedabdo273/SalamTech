using FluentValidation;
using SalamTech.DTO.HealthEntityDto;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace SalamTech.BLL.Validation
{
    

    internal class HealthEntityDoctorWorkingSchedualDtoValidation : DtoValidationAbstractBase<HealthEntityDoctorWorkingSchedualDto>
    {
        public HealthEntityDoctorWorkingSchedualDtoValidation()
        {
            RuleFor(r => r.DayId).NotEmpty().InclusiveBetween(0,7);
          //  RuleFor(r => r.DurationMedicalExaminationId).NotEmpty().GreaterThan(0);
           RuleFor(r => r.Fees).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.ClinicId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.TimeFrom).NotEmpty().Must(BeAValidTime)
    .WithMessage("Invalid From time ,time formate must be HH:mm "); ;
            RuleFor(r => r.TimeTo).NotEmpty().Must(BeAValidTime)
    .WithMessage("Invalid to time, time formate must be HH:mm "); ;

        }
        private bool BeAValidTime(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;
                
            string trimmedValue = value.Trim();
            return DateTime.TryParseExact(trimmedValue, "HH:mm", null, DateTimeStyles.None, out _);
        }
    }
    internal class CreateDoctorClinicWorkingSchedualDtoValidation : CompositeValidator<CreateDoctorClinicWorkingSchedualDto>
    {
        public CreateDoctorClinicWorkingSchedualDtoValidation()
        {
            RegisterBaseValidator(new HealthEntityDoctorWorkingSchedualDtoValidation());
            RuleFor(r => r.ClinicId).NotEmpty().GreaterThan(0);
        }
    }
    internal class UpdateDoctorClinicWorkingSchedualDtoValidation : CompositeValidator<UpdateDoctorClinicWorkingSchedualDto>
    {
        public UpdateDoctorClinicWorkingSchedualDtoValidation()
        {
            RegisterBaseValidator(new HealthEntityDoctorWorkingSchedualDtoValidation());
            RuleFor(r => r.SchedualId).NotEmpty().GreaterThan(0);
        }
    }
}
