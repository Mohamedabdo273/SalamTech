using System;
using System.Collections.Generic;
using System.Text;

namespace SalamTech.Core.Entities
{
    public class RoyalMediaFormcs
    {
        public int Id { get; set; }

        public string FullName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }

        public string MobileOrPhone { get; set; }
        public string CountryCode { get; set; }
        public string Email { get; set; }

        public string Profession { get; set; }
        public string CompanyName { get; set; }

        public string FullCompanyAddress { get; set; }
        public string City { get; set; }
        public string Area { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }

        public int RequestTypeId { get; set; }
        public string RequestDetails { get; set; }
        public string AdditionalRequirementsOrSuggestionsOrComplaints { get; set; }

        public virtual RequestTypeRoyalMedia RequestTypeRoyalMedia { get; set; }
    }
}
