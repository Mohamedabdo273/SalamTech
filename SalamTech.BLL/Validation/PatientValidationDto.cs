using FluentValidation;
using SalamTech.DTO;
using SalamTech.DTO.Patient;
using SalamTech.DTO.PatientAccount;
using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.BLL.Validation
{


    internal class PatientProfileValidationFirstStepDto : DtoValidationAbstractBase<CreatePatientProfileDto>
    {
        public PatientProfileValidationFirstStepDto()
        {
            RuleFor(r => r.FullName).NotEmpty();
            RuleFor(r => r.FullNameAr).NotEmpty();
            //RuleFor(r => r.Birthdate).NotEmpty();
            //RuleFor(r => r.GenderId).NotEmpty().InclusiveBetween(1, 2);
            //RuleFor(r => r.OccupationId).NotEmpty();
            //RuleFor(r => r.NationalityId).NotEmpty().GreaterThan(0);

        }
    }
    internal class PatientProfileValidationSecondStepDto : DtoValidationAbstractBase<CreateExtraInfoInPatientProfileDto>
    {
        public PatientProfileValidationSecondStepDto()
        {
            //RuleFor(r => r.EmergencyContact).Length(0, 250);
            //RuleFor(r => r.Address).NotEmpty().Length(0, 250);
            RuleFor(r => r.CountryId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.CityId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.AreaId).NotEmpty().GreaterThan(0);

        }
    }
    internal class PatientUpdateProfileFirstStepValidationDto : DtoValidationAbstractBase<UpdatePatientProfileFirstStepDto>
    {
        public PatientUpdateProfileFirstStepValidationDto()
        {
            RuleFor(r => r.FullName).NotEmpty();
            RuleFor(r => r.FullNameAr).NotEmpty();
            //RuleFor(r => r.Birthdate).NotEmpty();
            //RuleFor(r => r.GenderId).NotEmpty().InclusiveBetween(1, 2);
            //RuleFor(r => r.OccupationId).NotEmpty();
            //RuleFor(r => r.NationalityId).NotEmpty().GreaterThan(0);
        }
    }
    internal class PatientProfileValidationDto : DtoValidationAbstractBase<profileDto>
    {
        public PatientProfileValidationDto()
        {
            RuleFor(r => r.FirstName).NotEmpty();
            RuleFor(r => r.FirstNameAr).NotEmpty();
            RuleFor(r => r.MiddelName).NotEmpty();
            RuleFor(r => r.MiddelNameAr).NotEmpty();
            RuleFor(r => r.FamilyName).NotEmpty();
            RuleFor(r => r.FamilyNameAr).NotEmpty();
            RuleFor(r => r.Birthdate).NotEmpty();
            RuleFor(r => r.GenderId).NotEmpty().InclusiveBetween(1, 2);
            //RuleFor(r => r.OccupationId).NotEmpty();
            //RuleFor(r => r.NationalityId).NotEmpty().GreaterThan(0);
            //RuleFor(r => r.EmergencyContact).Length(0, 250);
            RuleFor(r => r.Address).NotEmpty().Length(0, 250);
            //RuleFor(r => r.CountryId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.CityId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.AreaId).NotEmpty().GreaterThan(0);
           
           

        }
    }
    internal class PatientUpdateProfileValidationDto : DtoValidationAbstractBase<UpdatePatientProfileDto>
    {
        public PatientUpdateProfileValidationDto()
        {
            RuleFor(r => r.Id).NotEmpty();

        }
    }

    internal class PatientUpdateMedicalInfoValidationDto : DtoValidationAbstractBase<UpdatePatientMedicalInfo>
    {
        public PatientUpdateMedicalInfoValidationDto()
        {
            RuleFor(r => r.Id).NotEmpty();

        }
    }

    internal class PatientMediacalInfoValidation : DtoValidationAbstractBase<PatientMedicallInfoDto>
    {
        public PatientMediacalInfoValidation()
        {
            //RuleFor(r => r.Height).NotEmpty();
            //RuleFor(r => r.Weight).NotEmpty();
            //RuleFor(r => r.Pressure).NotEmpty();
            //RuleFor(r => r.SugarLevel).NotEmpty();
            //RuleFor(r => r.BloodTypeId).NotEmpty();
        
         


        }
    }
    internal class PatientFavoritDoctorValidation : DtoValidationAbstractBase<CreatePatientFavoirtDoctorDto>
    {
        public PatientFavoritDoctorValidation()
        {
            RuleFor(r => r.DoctorId).NotEmpty().GreaterThan(0); ;
        }
    }
    internal class PatientEmrDetailsValidation : DtoValidationAbstractBase<CreatePatientEmrDetailsDto>
    {
        public PatientEmrDetailsValidation()
        {
            RuleFor(r => r.Title).NotEmpty();
        }
    }
    //internal class PatientEmrDocumentValidation : DtoValidationAbstractBase<CreatePatientEmrDocumentDto>
    //{
    //    public PatientEmrDocumentValidation()
    //    {
    //        RuleFor(r => r.DocumentUrl).NotEmpty();
    //    }
    //}

    internal class editInvoiceValidation : DtoValidationAbstractBase<EditInvoiceItemDto>
    {
        public editInvoiceValidation()
        {
            RuleFor(r => r.Service).NotEmpty();
            RuleFor(r => r.InvoiceItemId).NotEmpty().GreaterThan(0);
            RuleFor(r => r.Paid).NotEmpty().GreaterThan(0);
            RuleFor(r => r.ServiceFee).NotEmpty().GreaterThan(0);
            RuleFor(r => r.Date).NotEmpty();

        }
    }
}
