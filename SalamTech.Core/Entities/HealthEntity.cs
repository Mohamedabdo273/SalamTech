using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalamTech.Core.Entities
{
    public partial class HealthEntity : EntityBase
    {
        public HealthEntity()
        {
            HealthEntityDoctors = new HashSet<HealthEntityDoctor>();
            HealthEntityGalleries = new HashSet<HealthEntityGallery>();
            HealthEntityVideos = new HashSet<HealthEntityVideos>();

           
            HealthEntityPhones = new HashSet<HealthEntityPhone>();
            HealthEntityServices = new HashSet<HealthEntityService>();
            HealthEntityWorkingDays = new HashSet<HealthEntityWorkingDay>();
            HealthEntityOffers = new HashSet<HealthEntity_Offers>();
            HealthEntityFeatures = new HashSet<HealthEntityFeatures>();
            
            // ✅ Generate GUID automatically on creation
            Code = Guid.NewGuid();
        }

        public int Id { get; set; }
        public int HealthEntityTypeId { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        [MaxLength(500)]
        public string? Logo { get; set; }
        public string? Email { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string? Address { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public string? BlockNo { get; set; }
        public int? FloorNo { get; set; }
        public int? Area_PackageID { get; set; }
        public string? ApartmentNo { get; set; }
        public decimal?  FixedFee { get; set; }
        public bool? Inactive { get; set; }
        public bool? IsApproved { get; set; }
        public int? StatusId { get; set; }
        public virtual Status Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? Street { get; set; }
        public int? SubAreaID { get; set; }
        public int? Poly_infoID { get; set; }
        public int? Hospital_InfoID { get; set; }
        public int? FollowUp_Period { get; set; }
        public int? AvgServiceTimeMinutes { get; set; }
        public int? QueueGracePeriodMinutes { get; set; }
        public string? BioEn { get; set; }
        public string? BioAr { get; set; }
        public Guid Code { get; set; }
        public string? ZohoRecordId { get; set; }
        public virtual SubArea? SubArea { get; set; }
        public virtual Area? Area { get; set; }
        public virtual City? City { get; set; }
        public virtual Country? Country { get; set; }
        public virtual HealthEntityType HealthEntityType { get; set; }
        public virtual ICollection<HealthEntityDoctor> HealthEntityDoctors { get; set; }
        public virtual ICollection<HealthEntityGallery> HealthEntityGalleries { get; set; }
        public virtual ICollection<HealthEntityVideos> HealthEntityVideos { get; set; }
        public virtual ICollection<HealthEntityPhone> HealthEntityPhones { get; set; }
        public virtual ICollection<HealthEntityFeatures> HealthEntityFeatures { get; set; }
        public virtual ICollection<HealthEntityService> HealthEntityServices { get; set; }
        public virtual ICollection<HealthEntityWorkingDay> HealthEntityWorkingDays { get; set; }
        public virtual ICollection<HealthEntity_Offers> HealthEntityOffers { get; set; }
       // public virtual ICollection<HealthEntity_InsuranceCompanies> HealthEntity_InsuranceCompanies { get; set; }
    }
}
