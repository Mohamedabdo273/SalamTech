using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
using SalamTech.DTO.DoctorRate;

namespace SalamTech.BLL.Validation
{
    internal class DoctorRateDtoValidation:DtoValidationAbstractBase<DoctorRateDto>
    {
        public DoctorRateDtoValidation()
        { 
            RuleFor(r => r.Rate).NotEmpty().InclusiveBetween(1, 10);
           // RuleFor(r => r.StatusId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.DoctorId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.PatientId).NotEmpty().GreaterThan(0);

        }
    }
    
}
