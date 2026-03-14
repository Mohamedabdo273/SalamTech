using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;
using Twilio;
using Twilio.Exceptions;
using Twilio.Rest.Verify.V2.Service;

namespace SalamTech.API.Services
{
    public class TwilioOtpService
    {
        private readonly string _serviceSid;
        private readonly Random _random;
        private readonly ILogger<TwilioOtpService> _logger;

        public TwilioOtpService(IConfiguration config, ILogger<TwilioOtpService> logger)
        {
            var accountSid = config["Twilio:AccountSid"];
            var authToken = config["Twilio:AuthToken"];
            _serviceSid = config["Twilio:VerifyServiceSid"];
            _random = new Random();
            _logger = logger;

            TwilioClient.Init(accountSid, authToken);
        }

        private string GenerateOtp()
        {
            // Generate a random 4-digit number between 1000 and 9999
            int otp = _random.Next(1000, 10000);
            // Add 2 to the OTP and take last 4 digits in case of overflow
            otp = (otp + 2) % 10000;
            return otp.ToString("D4"); // Ensure it's always 4 digits with leading zeros
        }

        private string FormatPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                _logger.LogWarning("[OTP Service] Phone number is null or empty");
                return phoneNumber;
            }

            try
            {
                // Remove any non-digit characters
                string digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());

                _logger.LogInformation($"[OTP Service] Formatting phone number. Original: {phoneNumber}, Digits only: {digitsOnly}");

                // Handle Egyptian numbers (starts with 01 and is 11 digits)
                if (digitsOnly.StartsWith("01") && digitsOnly.Length == 11)
                {
                    string formatted = $"+20{digitsOnly.Substring(1)}";
                    _logger.LogInformation($"[OTP Service] Formatted Egyptian number: {formatted}");
                    return formatted;
                }
                // Handle numbers already starting with 20 (Egypt code without +)
                else if (digitsOnly.StartsWith("20") && digitsOnly.Length == 12)
                {
                    string formatted = $"+{digitsOnly}";
                    _logger.LogInformation($"[OTP Service] Formatted with Egypt code: {formatted}");
                    return formatted;
                }
                // If it's already in E.164 format with +
                else if (phoneNumber.StartsWith("+"))
                {
                    _logger.LogInformation($"[OTP Service] Already in E.164 format: {phoneNumber}");
                    return phoneNumber;
                }
                // Handle 10-digit Egyptian numbers (without leading 0)
                else if (digitsOnly.Length == 10 && digitsOnly.StartsWith("1"))
                {
                    string formatted = $"+20{digitsOnly}";
                    _logger.LogInformation($"[OTP Service] Formatted 10-digit Egyptian number: {formatted}");
                    return formatted;
                }
                // Handle 11-digit Egyptian numbers (with leading 0)
                else if (digitsOnly.Length == 11 && digitsOnly.StartsWith("0"))
                {
                    string formatted = $"+20{digitsOnly.Substring(1)}";
                    _logger.LogInformation($"[OTP Service] Formatted 11-digit Egyptian number: {formatted}");
                    return formatted;
                }
                
                // Default case: try to make it work with +20 prefix
                string defaultFormatted = $"+20{digitsOnly.TrimStart('0')}";
                _logger.LogWarning($"[OTP Service] Using default formatting: {defaultFormatted}");
                return defaultFormatted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[OTP Service] Error formatting phone number: {phoneNumber}");
                return phoneNumber; // Return original if formatting fails
            }
        }

        /// <summary>
        /// Sends an OTP to the specified phone number using Twilio Verify API
        /// </summary>
        /// <param name="phoneNumber">Phone number (can be in local or E.164 format)</param>
        /// <returns>Tuple containing success status and the OTP code</returns>
        public async Task<(bool Success, string OtpCode, string FormattedNumber)> SendOtpAsync(string phoneNumber)
        {
            try
            {
                // Format the phone number to E.164
                string formattedNumber = FormatPhoneNumber(phoneNumber);
                
                _logger.LogInformation($"[OTP Service] Preparing to send OTP. Original: {phoneNumber}, Formatted: {formattedNumber}");
                _logger.LogInformation($"[OTP Service] Using ServiceSID: {_serviceSid}");
                
                // Use only the Verify API to send OTP - let Twilio generate the code
                _logger.LogInformation($"[OTP Service] Sending verification request to Twilio...");
                
                var verification = await VerificationResource.CreateAsync(
                    to: formattedNumber,
                    channel: "sms",
                    pathServiceSid: _serviceSid,
                    locale: "en"  // Use English messages to be consistent
                );
                
                _logger.LogInformation($"[OTP Service] Twilio response - Status: {verification.Status}, SID: {verification.Sid}");
                
                bool isSuccess = verification.Status == "pending" || verification.Status == "approved";
                
                if (isSuccess)
                {
                    _logger.LogInformation($"[OTP Service] OTP sent successfully to {formattedNumber}");
                    // Return empty string for OtpCode since Twilio is generating it
                    return (true, string.Empty, formattedNumber);
                }
                
                _logger.LogWarning($"[OTP Service] Failed to send OTP to {formattedNumber}. Status: {verification.Status}");
                return (false, string.Empty, formattedNumber);
            }
            catch (ApiException ex)
            {
                _logger.LogError($"[OTP Service] Twilio API Error - Code: {ex.Code}, Status: {ex.Status}, Message: {ex.Message}");
                _logger.LogError($"[OTP Service] More Info: {ex.MoreInfo}");
                _logger.LogError($"[OTP Service] Details: {ex.Details}");
                return (false, string.Empty, phoneNumber);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"[OTP Service] Unexpected error sending OTP to {phoneNumber}");
                return (false, string.Empty, phoneNumber);
            }
        }

        /// <summary>
        /// Verifies the OTP code for the given phone number using Twilio Verify API
        /// </summary>
        /// <param name="phoneNumber">Phone number in E.164 format (e.g., +201012345678)</param>
        /// <param name="code">The OTP code to verify (4 digits)</param>
        /// <returns>Verification result with success status and message</returns>
        public async Task<(bool Success, string Message)> VerifyOtpAsync(string phoneNumber, string code)
        {
            try
            {
                _logger.LogInformation($"Verifying OTP for {phoneNumber}");
                
                // Validate input is exactly 4 digits
                if (string.IsNullOrEmpty(code) || code.Length != 4 || !int.TryParse(code, out _))
                {
                    _logger.LogWarning($"Invalid OTP format: {code}");
                    return (false, "Invalid OTP format. Must be 4 digits.");
                }

                // Subtract 2 from the code (since we added 2 when generating)
                int codeValue = int.Parse(code) - 2;
                if (codeValue < 0) codeValue += 10000; // Handle underflow
                string originalCode = (codeValue % 10000).ToString("D4");

                _logger.LogDebug($"Original code after adjustment: {originalCode}");
                
                // Use only the Verify API to check OTP
                var verificationCheck = await VerificationCheckResource.CreateAsync(
                    to: phoneNumber,
                    code: originalCode,
                    pathServiceSid: _serviceSid
                );

                bool isApproved = verificationCheck.Status == "approved";
                
                if (isApproved)
                {
                    _logger.LogInformation($"OTP verified successfully for {phoneNumber}");
                    return (true, "OTP verified successfully");
                }
                
                _logger.LogWarning($"Invalid OTP for {phoneNumber}. Status: {verificationCheck.Status}");
                return (false, "Invalid OTP code. Please try again.");
            }
            catch (ApiException ex) when (ex.Code == 20404)
            {
                // No verification found for this phone number
                _logger.LogWarning($"No active verification found for {phoneNumber}");
                return (false, "No active verification found. Please request a new OTP.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error verifying OTP for {phoneNumber}");
                return (false, "An error occurred while verifying OTP. Please try again.");
            }
        }
    }
}
