using System.ComponentModel.DataAnnotations;

namespace SalamTech.DTO
{
    public class RoyalMediaFormcsDto
    {
        public string FullName { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string MiddleName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string MobileOrPhone { get; set; }
        public string CountryCode { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Profession { get; set; }

        [Required]
        public string CompanyName { get; set; }

        [Required]
        public string FullCompanyAddress { get; set; }

        public string City { get; set; }
        public string Area { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }

        [Required]
        public int RequestTypeId { get; set; }

        [Required]
        [MaxLength(500)]
        public string RequestDetails { get; set; }

        [Required]
        [MaxLength(500)]
        public string AdditionalRequirementsOrSuggestionsOrComplaints { get; set; }
    }

    public class CreateRoyalMediaFormcsDto : RoyalMediaFormcsDto
    {

    }

    public class UpdateRoyalMediaFormcsDto : RoyalMediaFormcsDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class GetRoyalMediaFormcsDto : RoyalMediaFormcsDto
    {
        public int Id { get; set; }
        public string RequestTypeName { get; set; }
        public string RequestTypeNameAr { get; set; }
    }

    public class RequestTypeRoyalMediaDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string NameAr { get; set; }
    }

    public class CreateRequestTypeRoyalMediaDto : RequestTypeRoyalMediaDto
    {
    }

    public class UpdateRequestTypeRoyalMediaDto : RequestTypeRoyalMediaDto
    {
        [Required]
        public int Id { get; set; }
    }

    public class GetRequestTypeRoyalMediaDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}
