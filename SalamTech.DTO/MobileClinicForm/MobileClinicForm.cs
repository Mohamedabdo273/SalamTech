using System;

namespace SalamTech.DTO
{
    public class CreateMobileClinicFormDto
    {
        public string FullName { get; set; }
        public string MobailPhone { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string Floor { get; set; }
        public string Aparment { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public int? SpecialityId { get; set; }
        public int? SubSpecialistyId { get; set; }
        public int? GenderId { get; set; }
        public int? SeniorityLevelId { get; set; }
        public string Describtion { get; set; }
        public string Symptoms { get; set; }
        public string SepcialRecuirements { get; set; }
    }

    public class UpdateMobileClinicFormDto : CreateMobileClinicFormDto
    {
        public int Id { get; set; }
    }

    public class GetMobileClinicFormDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string MobailPhone { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string Floor { get; set; }
        public string Aparment { get; set; }
        public int? CityId { get; set; }
        public string CityName { get; set; }
        public int? AreaId { get; set; }
        public string AreaName { get; set; }
        public int? SpecialityId { get; set; }
        public string SpecialistName { get; set; }
        public int? SubSpecialistyId { get; set; }
        public string SubSpecialistName { get; set; }
        public int? GenderId { get; set; }
        public string GenderName { get; set; }
        public int? SeniorityLevelId { get; set; }
        public string SeniorityLevelName { get; set; }
        public string Describtion { get; set; }
        public string Symptoms { get; set; }
        public string SepcialRecuirements { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}