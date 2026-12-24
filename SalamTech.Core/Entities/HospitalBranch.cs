using System;

#nullable disable

namespace SalamTech.Core.Entities
{
    /// <summary>A physical location (branch) of a hospital.</summary>
    public partial class HospitalBranch : EntityBase
    {
        public int Id { get; set; }
        /// <summary>The hospital's HealthEntity.</summary>
        public int HealthEntityId { get; set; }
        public string Name { get; set; }
        public string NameAr { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string Address { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string Phone { get; set; }
        public bool IsMain { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime? CreatedDate { get; set; }

        public virtual HealthEntity HealthEntity { get; set; }
        public virtual City City { get; set; }
        public virtual Area Area { get; set; }
    }
}
