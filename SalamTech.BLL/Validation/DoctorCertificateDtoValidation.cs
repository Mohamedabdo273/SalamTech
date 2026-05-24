using FluentValidation;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
   
    internal class DoctorCertificateDtoValidation : DtoValidationAbstractBase<DoctorCertificateDto>
    {
        public DoctorCertificateDtoValidation()
        {
            //RuleFor(r => r.DoctorId).NotEmpty();
            RuleFor(r => r.Title).NotEmpty();
            //RuleFor(r => r.Description).NotEmpty();
            RuleFor(r => r.TitleAr).NotEmpty();
            //RuleFor(r => r.DescriptionAr).NotEmpty();
            //RuleFor(r => r.DocumentUrl).NotEmpty();
            RuleFor(r => r.Year.Value).GreaterThan(0).When(r => r.Year.HasValue);
          

        }
    }

        internal class UpdateDoctorCertificateDtoValidation : DtoValidationAbstractBase<UpdateDoctorCertificateDto>
        {
            public UpdateDoctorCertificateDtoValidation()
            {
                RuleFor(r => r.Title).NotEmpty();
                RuleFor(r => r.TitleAr).NotEmpty();
                RuleFor(r => r.Year.Value).GreaterThan(0).When(r => r.Year.HasValue);
            }
        }
}
