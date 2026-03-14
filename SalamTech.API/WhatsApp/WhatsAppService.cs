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
                
                // Get the template content SID for Verification Codes
                var templateContentSid = _whatsAppSettings.VerificationCodeTemplateContentSid ?? 
                    _configuration["WhatsApp:VerificationCodeTemplateContentSid"];
                
                // Create message options with template
                var messageOptions = new CreateMessageOptions(
                    new PhoneNumber($"whatsapp:{toPhoneNumber}"))
                {
                    From = new PhoneNumber($"whatsapp:{_whatsAppSettings.FromNumber ?? _configuration["WhatsApp:FromNumber"]}"),
                    ContentSid = templateContentSid,
                    ContentVariables = $"{{\"1\":\"{request.OtpCode}\"}}"
                };

                // Create the WhatsApp message using template
                var message = await MessageResource.CreateAsync(messageOptions);

                return message.Status == MessageResource.StatusEnum.Queued || 
                       message.Status == MessageResource.StatusEnum.Sent;
            }
            catch (Exception ex)
            {
                // Log the error (you might want to inject ILogger in the constructor)
                Console.WriteLine($"Error sending WhatsApp OTP message: {ex.Message}");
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
        public string VerificationCodeTemplateContentSid { get; set; } // Template SID for OTP verification (e.g., HX229f5a04fd0510ce1b071852155d3e75)
    }
}
