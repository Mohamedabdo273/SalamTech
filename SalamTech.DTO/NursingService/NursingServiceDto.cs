using System;
using System.Text.Json.Serialization;

namespace SalamTech.DTO
{
    public class CreateNursingServiceDto
    {
        public string FullName { get; set; }
        public string MobailPhone { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string Floor { get; set; }
        public string Apartment { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        [JsonConverter(typeof(NullableDateOnlyAsStringJsonConverter))]
        public DateOnly? FromDay { get; set; }
        [JsonConverter(typeof(NullableDateOnlyAsStringJsonConverter))]
        public DateOnly? ToDay { get; set; }
        [JsonConverter(typeof(NullableTimeOnlyAsStringJsonConverter))]
        public TimeOnly? FromHour { get; set; }
        [JsonConverter(typeof(NullableTimeOnlyAsStringJsonConverter))]
        public TimeOnly? ToHour { get; set; }
        public int? GenderId { get; set; }
        public int? ServiceId { get; set; }
        public string Service { get; set; }
        public string SpecialRequiremets { get; set; }
    }

    public class UpdateNursingServiceDto : CreateNursingServiceDto
    {
        public int Id { get; set; }
    }

    public class GetNursingServiceDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string MobailPhone { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string Floor { get; set; }
        public string Apartment { get; set; }
        public int? CityId { get; set; }
        public string CityName { get; set; }
        public int? AreaId { get; set; }
        public string AreaName { get; set; }
        [JsonConverter(typeof(NullableDateOnlyAsStringJsonConverter))]
        public DateOnly? FromDay { get; set; }
        [JsonConverter(typeof(NullableDateOnlyAsStringJsonConverter))]
        public DateOnly? ToDay { get; set; }
        [JsonConverter(typeof(NullableTimeOnlyAsStringJsonConverter))]
        public TimeOnly? FromHour { get; set; }
        [JsonConverter(typeof(NullableTimeOnlyAsStringJsonConverter))]
        public TimeOnly? ToHour { get; set; }
        public int? GenderId { get; set; }
        public string GenderName { get; set; }
        public int? ServiceId { get; set; }
        public string ServiceName { get; set; }
        public string Service { get; set; }
        public string SpecialRequiremets { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}