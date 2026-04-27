using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class MobileClinicForm : EntityBase
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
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
        public DateTime? CreatedDate { get; set; }

        public virtual Area Area { get; set; }
        public virtual City City { get; set; }
        public virtual Gender Gender { get; set; }
        public virtual SeniorityLevel SeniorityLevel { get; set; }
        public virtual Specialist Speciality { get; set; }
        public virtual Specialist SubSpecialisty { get; set; }
        public virtual User User { get; set; }
    }
}