using FluentValidation;
using SalamTech.DTO.HealthEntityDto;
using SalamTech.DTO.Offers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{
    
    internal class DoctorHealthEntityDtoValidation : DtoValidationAbstractBase<HealthEntityDto>
    {
        public DoctorHealthEntityDtoValidation()
        {
            //RuleFor(r => r.Address).NotEmpty();
            //RuleFor(r => r.AreaId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.CityId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.CountryId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.DoctorId).NotEmpty();
            //RuleFor(r => r.HealthEntityTypeId).NotEmpty();
            //RuleFor(r => r.Logo).NotEmpty();
            RuleFor(r => r.Name).NotEmpty();
            RuleFor(r => r.NameAr).NotEmpty();
           // RuleFor(r => r.FixedFee).NotNull();//.GreaterThan(0);
            RuleFor(r => r.Email).EmailAddress().When(r=>!string.IsNullOrEmpty( r.Email));
        }
    }
    internal class ExtraInfoInDoctorHealthEntityDtoValidation : DtoValidationAbstractBase<CreateExtraInfoInHealthEntityDto>
    {
        public ExtraInfoInDoctorHealthEntityDtoValidation()
        {
            RuleFor(r => r.Address).NotEmpty();
            RuleFor(r => r.AreaId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.CityId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.CountryId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.Street).NotEmpty();

        }
    }
    internal class CreateHealthEntityOffersDTOValidation : DtoValidationAbstractBase<CreateHealthEntityOffersDTO>
    {
        public CreateHealthEntityOffersDTOValidation()
        {
            //RuleFor(r => r.DiscountPerc).NotEmpty().GreaterThan(20);
            RuleFor(r => r.DiscountPerc).NotEmpty();
            RuleFor(r => r.EndDate).NotEmpty() ;
            RuleFor(r => r.StartDate).NotEmpty() ;
            RuleFor(r => r.HealthEntityId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.ServiceNameAr).NotEmpty();
            RuleFor(r => r.ServiceNameEn).NotEmpty();
            RuleFor(r => r.Offer_Categoriesid).NotEmpty().GreaterThan(0);

        }
    }
    internal class UpdateDoctorHealthEntityDtoValidation : CompositeValidator<UpdateHealthEntityDoctorDto>
    {
        public UpdateDoctorHealthEntityDtoValidation()
        {
            RegisterBaseValidator(new DoctorHealthEntityDtoValidation());
            RuleFor(r => r.ClinicId).GreaterThan(0);
        }
    }
    internal class UpdateDoctorHealthEntity2DtoValidation : CompositeValidator<UpdateDoctorClinicDto>
    {
        public UpdateDoctorHealthEntity2DtoValidation()
        {
            //RegisterBaseValidator(new DoctorHealthEntityDtoValidation());
            RuleFor(r => r.ClinicId).GreaterThan(0);
        }
    }
}
