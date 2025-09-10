using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SalamTech.DTO.WhatsAppRequest;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace SalamTech.API.WhatsApp
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly WhatsAppSettings _whatsAppSettings;
        private readonly IConfiguration _configuration;

        public WhatsAppService(IOptions<WhatsAppSettings> whatsAppSettings, IConfiguration configuration)
        {
            _whatsAppSettings = whatsAppSettings.Value;
            _configuration = configuration;
            
            // Initialize Twilio client
            TwilioClient.Init(
                _whatsAppSettings.AccountSid ?? _configuration["WhatsApp:AccountSid"],
                _whatsAppSettings.AuthToken ?? _configuration["WhatsApp:AuthToken"]
            );
        }

        public async Task<bool> SendOtpAsync(WhatsAppOtpRequestDto request)
        {
            try
            {
                // Format phone number to E.164 format (e.g., +201234567890)
                var toPhoneNumber = FormatPhoneNumber(request.PhoneNumber);
                
                // Get the verification message in the appropriate language
                var culture = System.Threading.Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
                var messageText = culture == "ar" ? 
                    $"مرحبا بك في تطبيق سلامتك كود التفعيل {request.OtpCode}" :
                    $"Welcome to SalamtakApp your Code is {request.OtpCode}";
                
                // Create the WhatsApp message
                var message = await MessageResource.CreateAsync(
                    body: messageText,
                    from: new PhoneNumber($"whatsapp:{_whatsAppSettings.FromNumber ?? _configuration["WhatsApp:FromNumber"]}"),
                    to: new PhoneNumber($"whatsapp:{toPhoneNumber}")
                );

                return message.Status == MessageResource.StatusEnum.Queued || 
                       message.Status == MessageResource.StatusEnum.Sent;
            }
            catch (Exception ex)
            {
                // Log the error (you might want to inject ILogger in the constructor)
                Console.WriteLine($"Error sending WhatsApp message: {ex.Message}");
                return false;
            }
        }

        private string FormatPhoneNumber(string phoneNumber)
        {
            // Remove any non-digit characters
            var digits = System.Text.RegularExpressions.Regex.Replace(phoneNumber ?? "", @"\D", "");
            
            // If number starts with 0, replace with country code
            if (digits.StartsWith("0"))
            {
                digits = $"20{digits[1..]}"; // Assuming Egypt (+20) as default
            }
            
            // Ensure it starts with a plus
            return digits.StartsWith("+") ? digits : $"+{digits}";
        }
    }

    public class WhatsAppSettings
    {
        public string AccountSid { get; set; }
        public string AuthToken { get; set; }
        public string FromNumber { get; set; } // Your Twilio WhatsApp number in format: +14155238886
    }
}
