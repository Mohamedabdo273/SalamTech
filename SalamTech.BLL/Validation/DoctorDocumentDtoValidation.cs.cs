using FluentValidation;
using SalamTech.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
    internal class DoctorDocumentDtoValidation : DtoValidationAbstractBase<CreateDoctorDocumentDto>
    {
        public DoctorDocumentDtoValidation()
        {
            //RuleFor(r => r.DoctorId).NotEmpty();
            //RuleFor(r => r.DocumentUrl).NotEmpty();
            RuleFor(r => r.LegalDocumentTypeId).NotEmpty().GreaterThan(0);
           

        }
    }
   
}
