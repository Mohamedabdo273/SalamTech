namespace SalamTech.DTO.OTP
{
    public class SendOtpRequestDto
    {
        /// <summary>
        /// Phone number in local or E.164 format (e.g., 01012345678 or +201012345678)
        /// </summary>
        public string PhoneNumber { get; set; }
    }

    public class VerifyOtpRequestDto
    {
        /// <summary>
        /// Phone number (can be in local or E.164 format)
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// The OTP code received by the user (4 digits)
        /// </summary>
        public string Code { get; set; }
    }

    public class OtpResponseDto
    {
        /// <summary>
        /// Indicates if the operation was successful
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Response message
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// The generated OTP code (only populated for send OTP requests)
        /// </summary>
        public string Code { get; set; }
    }
}
