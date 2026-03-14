using System;
using System.Collections.Generic;

namespace SalamTech.DTO
{
    public class DoctorCompleteProfileDto
    {
        public int DoctorId { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string FirstNameAr { get; set; }
        public string MiddleNameAr { get; set; }
        public string LastNameAr { get; set; }
        public string SpecialistNameEn { get; set; }
        public string SpecialistNameAr { get; set; }
        public string SeniorityLevelNameEn { get; set; }
        public string SeniorityLevelNameAr { get; set; }
        public List<string> SubSpecialistNameEn { get; set; }
        public List<string> SubSpecialistNameAr { get; set; }
        public int? BirthdayDay { get; set; }
        public int? BirthdayMonth { get; set; }
        public int? BirthdayYear { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string GenderNameEn { get; set; }
        public string GenderNameAr { get; set; }
        public string DoctorInfo { get; set; }
        public string DoctorInfoAr { get; set; }
        public int? NationalityId { get; set; }
        public string NationalId { get; set; }
        public string SyndicateId { get; set; }
        public string LicenseNumber { get; set; }
        public string FacebookAccount { get; set; }
        public string Website { get; set; }
        public string NickName { get; set; }
        public string NickNameAr { get; set; }
        public int HasImage { get; set; }
        public List<DoctorDocumentInfoDto> Documents { get; set; }
        public List<DoctorHealthEntityInfoDto> HealthEntities { get; set; }
    }

    public class DoctorDocumentInfoDto
    {
        public int DocumentId { get; set; }
        public string LegalDocumentTypeNameEn { get; set; }
        public string LegalDocumentTypeNameAr { get; set; }
        public int HasImage { get; set; }
        public string DocumentUrl { get; set; }
    }

    public class DoctorHealthEntityInfoDto
    {
        public int HealthEntityId { get; set; }
        public string NameEn { get; set; }
        public string NameAr { get; set; }
        public string Email { get; set; }
        public string CountryNameEn { get; set; }
        public string CountryNameAr { get; set; }
        public string CityNameEn { get; set; }
        public string CityNameAr { get; set; }
        public string AreaNameEn { get; set; }
        public string AreaNameAr { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string BlockNo { get; set; }
        public string FloorNo { get; set; }
        public string ApartmentNo { get; set; }
        public string Street { get; set; }
        public string SubAreaNameEn { get; set; }
        public string SubAreaNameAr { get; set; }
        public int? PolyInfoId { get; set; }
        public List<string> Phones { get; set; }
        public List<HealthEntityFeatureInfoDto> Features { get; set; }
        public List<HealthEntityServiceInfoDto> Services { get; set; }
        public List<DoctorWorkingScheduleInfoDto> WorkingSchedules { get; set; }
    }

    public class HealthEntityFeatureInfoDto
    {
        public int FeatureId { get; set; }
        public string FeatureNameEn { get; set; }
        public string FeatureNameAr { get; set; }
    }

    public class HealthEntityServiceInfoDto
    {
        public int ServiceId { get; set; }
        public string ServiceNameEn { get; set; }
        public string ServiceNameAr { get; set; }
    }

    public class DoctorWorkingScheduleInfoDto
    {
        public int WorkingDayId { get; set; }
        public string DayNameEn { get; set; }
        public string DayNameAr { get; set; }
        public List<DoctorWorkingTimeInfoDto> Times { get; set; }
    }

    public class DoctorWorkingTimeInfoDto
    {
        public int WorkingTimeId { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
        public decimal? Fees { get; set; }
    }
}
