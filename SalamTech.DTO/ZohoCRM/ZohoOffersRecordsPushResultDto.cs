using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    public class ZohoOffersRecordsPushResultDto
    {
        public bool Success { get; set; }
        public int TotalOffers { get; set; }
        public int SuccessCount { get; set; }
        public int FailedCount { get; set; }
        public List<ZohoOfferRecordPushItemDto> Items { get; set; } = new List<ZohoOfferRecordPushItemDto>();
        public string ErrorMessage { get; set; }
    }

    public class ZohoOfferRecordPushItemDto
    {
        public int OfferId { get; set; }
        public int HealthEntityId { get; set; }
        public int? DoctorId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ZohoId { get; set; }
    }
}
