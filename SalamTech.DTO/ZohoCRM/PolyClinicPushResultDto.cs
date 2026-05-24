using System;
using System.Collections.Generic;

namespace SalamTech.DTO.ZohoCRM
{
    /// <summary>
    /// Result DTO for batch push of PolyClinic data to Zoho.
    /// </summary>
    public class PolyClinicPushBatchResultDto
    {
        public bool Success { get; set; }
        public int TotalProcessed { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<PolyClinicPushResultDto> PolyClinicResults { get; set; } = new();
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Result DTO for pushing a single PolyClinic to Zoho.
    /// </summary>
    public class PolyClinicPushResultDto
    {
        public int PolyInfoId { get; set; }
        public string PolyInfoCode { get; set; }
        public string PolyOwnerZohoId { get; set; }
        public bool PolyOwnerPushSuccess { get; set; }
        public string PolyOwnerPushMessage { get; set; }

        public List<HealthEntityPushResultDto> ClinicResults { get; set; } = new();
        public List<DoctorPushResultDto> DoctorResults { get; set; } = new();

        public int ImagesPushed { get; set; }
        public string ErrorMessage { get; set; }
    }

    /// <summary>
    /// Result DTO for pushing a HealthEntity (Clinic) to Zoho CustomModule3.
    /// </summary>
    public class HealthEntityPushResultDto
    {
        public int HealthEntityId { get; set; }
        public string HealthEntityCode { get; set; }
        public string ZohoId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ImagesPushed { get; set; }
    }

    /// <summary>
    /// Result DTO for pushing a Doctor to Zoho CustomModule4.
    /// </summary>
    public class DoctorPushResultDto
    {
        public int DoctorId { get; set; }
        public string DoctorCode { get; set; }
        public string ZohoId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public int ImagesPushed { get; set; }
        public int CertificatesPushed { get; set; }
        public List<CertificatePushResultDto> CertificateResults { get; set; } = new();
    }

    /// <summary>
    /// Result DTO for pushing a Certificate to Zoho CustomModule9.
    /// </summary>
    public class CertificatePushResultDto
    {
        public int CertificateId { get; set; }
        public string CertificateCode { get; set; }
        public string ZohoId { get; set; }
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool ImagePushed { get; set; }
    }
}
