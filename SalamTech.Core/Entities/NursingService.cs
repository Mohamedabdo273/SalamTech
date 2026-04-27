using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    public partial class NursingService : EntityBase
    {
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string FullName { get; set; }
        public string MobailPhone { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string Floor { get; set; }
        public string Apartment { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public DateTime? FromDay { get; set; }
        public DateTime? ToDay { get; set; }
        public TimeSpan? FromHour { get; set; }
        public TimeSpan? ToHour { get; set; }
        public int? GenderId { get; set; }
        public int? ServiceId { get; set; }
        public string Service { get; set; }
        public string SpecialRequiremets { get; set; }
        public DateTime? CreatedDate { get; set; }

        public virtual City City { get; set; }
        public virtual Area Area { get; set; }
        public virtual Gender Gender { get; set; }
        public virtual ServicePhase2 ServiceNavigation { get; set; }
        public virtual User User { get; set; }
    }
}