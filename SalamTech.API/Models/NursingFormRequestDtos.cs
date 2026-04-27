using System;
using System.Globalization;

namespace SalamTech.API.Models
{
    public class CreateNursingFormRequestDto
    {
        public string FullName { get; set; }
        public string MobailPhone { get; set; }
        public string BuildingNumber { get; set; }
        public string Street { get; set; }
        public string Floor { get; set; }
        public string Apartment { get; set; }
        public int? CityId { get; set; }
        public int? AreaId { get; set; }
        public string FromDay { get; set; }
        public string ToDay { get; set; }
        public string FromHour { get; set; }
        public string ToHour { get; set; }
        public int? GenderId { get; set; }
        public int? ServiceId { get; set; }
        public string Service { get; set; }
        public string SpecialRequiremets { get; set; }

        public bool TryToDomain(out SalamTech.DTO.CreateNursingServiceDto dto, out string error)
        {
            dto = null;
            error = null;

            var fromDay = ParseDateOnly(FromDay, nameof(FromDay), out error);
            if (error != null) return false;

            var toDay = ParseDateOnly(ToDay, nameof(ToDay), out error);
            if (error != null) return false;

            var fromHour = ParseTimeOnly(FromHour, nameof(FromHour), out error);
            if (error != null) return false;

            var toHour = ParseTimeOnly(ToHour, nameof(ToHour), out error);
            if (error != null) return false;

            dto = new SalamTech.DTO.CreateNursingServiceDto
            {
                FullName = FullName,
                MobailPhone = MobailPhone,
                BuildingNumber = BuildingNumber,
                Street = Street,
                Floor = Floor,
                Apartment = Apartment,
                CityId = CityId,
                AreaId = AreaId,
                FromDay = fromDay,
                ToDay = toDay,
                FromHour = fromHour,
                ToHour = toHour,
                GenderId = GenderId,
                ServiceId = ServiceId,
                Service = Service,
                SpecialRequiremets = SpecialRequiremets
            };

            return true;
        }

        private static DateOnly? ParseDateOnly(string value, string fieldName, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            if (DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate))
            {
                return parsedDate;
            }

            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsedDateTime))
            {
                return DateOnly.FromDateTime(parsedDateTime);
            }

            error = fieldName + " must be in format yyyy-MM-dd";
            return null;
        }

        private static TimeOnly? ParseTimeOnly(string value, string fieldName, out string error)
        {
            error = null;
            if (string.IsNullOrWhiteSpace(value))
            {
                return null;
            }

            var normalized = value.Trim();
            if (normalized.EndsWith("Z", StringComparison.OrdinalIgnoreCase))
            {
                normalized = normalized.Substring(0, normalized.Length - 1);
            }

            var formats = new[] { "HH:mm", "HH:mm:ss", "HH:mm:ss.FFF" };
            if (TimeOnly.TryParseExact(normalized, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedTime))
            {
                return parsedTime;
            }

            if (DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var parsedDateTime))
            {
                return TimeOnly.FromDateTime(parsedDateTime);
            }

            error = fieldName + " must be in format HH:mm[:ss[.fff]] (optional Z)";
            return null;
        }
    }

    public class UpdateNursingFormRequestDto : CreateNursingFormRequestDto
    {
    }
}
