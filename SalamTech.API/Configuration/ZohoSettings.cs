namespace SalamTech.API.Configuration
{
    public class ZohoSettings
    {
        public string ClientId { get; set; }
        public string ClientSecret { get; set; }
        public string RefreshToken { get; set; }
        public string ApiBaseUrl { get; set; }
        public string OrganizationId { get; set; }
        public string AuthUrl { get; set; } = "https://accounts.zoho.com/oauth/v2/token";
        public string RedirectUri { get; set; }
        public string Scope { get; set; } = "ZohoCRM.modules.ALL,ZohoCRM.settings.ALL,ZohoCRM.users.READ";
        public string ClinicScheduleModuleName { get; set; } = "DoctorClinicSchedule1";
    }
}
