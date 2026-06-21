using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.Interfaces;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ZohoPolyClinicRegistrationController : ControllerBase
    {
        private readonly IZohoPolyClinicRegistrationService _registrationService;
        private readonly ILogger<ZohoPolyClinicRegistrationController> _logger;

        public ZohoPolyClinicRegistrationController(
            IZohoPolyClinicRegistrationService registrationService,
            ILogger<ZohoPolyClinicRegistrationController> logger)
        {
            _registrationService = registrationService ?? throw new ArgumentNullException(nameof(registrationService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get PolyClinic registration raw data from Zoho CustomModule1 by Zoho Id.
        /// </summary>
        [HttpGet("by-zoho-id")]
        public async Task<IActionResult> GetByZohoId([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "zohoId is required"
                });
            }

            try
            {
                var record = await _registrationService.GetPolyClinicRegistrationByZohoIdAsync(zohoId);
                if (record == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "PolyClinic registration record not found"
                    });
                }

                return Ok(new
                {
                    success = true,
                    data = record
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PolyClinic registration by ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new
                    {
                        success = false,
                        message = ex.Message
                    });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Fetch from Zoho by Zoho Id and create/update local PolyClinic entities.
        /// </summary>
        [HttpPost("create-or-update-from-zoho")]
        public async Task<IActionResult> CreateOrUpdateFromZoho([FromForm] string zohold)
        {
            var zohoId = zohold;
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new
                {
                    success = false,
                    message = "zohoId is required"
                });
            }

            try
            {
                var result = await _registrationService.CreateOrUpdatePolyClinicFromZohoAsync(zohoId);
                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "PolyClinic registration record not found in Zoho"
                    });
                }

                return Ok(new
                {
                    success = true,
                    isNew = result.IsNew,
                    message = result.IsNew ? "PolyClinic created successfully" : "PolyClinic already exists, returned existing record",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating PolyClinic from Zoho. ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new
                    {
                        success = false,
                        message = ex.Message
                    });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        /// <summary>
        /// Get PolyClinic HealthEntity raw data from Zoho CustomModule3 by Zoho Id.
        /// </summary>
        [HttpGet("custommodule3/by-zoho-id")]
        public async Task<IActionResult> GetCustomModule3ByZohoId([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new { success = false, message = "zohoId is required" });
            }

            try
            {
                var record = await _registrationService.GetPolyClinicHealthEntityByZohoIdAsync(zohoId);
                if (record == null)
                {
                    return NotFound(new { success = false, message = "CustomModule3 record not found" });
                }

                return Ok(new { success = true, data = record });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting CustomModule3 by ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { success = false, message = ex.Message });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create HealthEntity from Zoho CustomModule3 record using HealthEntityTypeId=6 (Polyclinic).
        /// Equivalent to CreateHealthEntity?healthEntityTypeEnum=6.
        /// </summary>
        [HttpPost("custommodule3/create-health-entity")]
        public async Task<IActionResult> CreateHealthEntityFromCustomModule3([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new { success = false, message = "zohoId is required" });
            }

            try
            {
                var result = await _registrationService.CreateHealthEntityFromPolyClinicModuleAsync(zohoId);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "CustomModule3 record not found or failed to create HealthEntity" });
                }

                return Ok(new
                {
                    success = true,
                    isNew = result.IsNew,
                    message = result.IsNew ? "HealthEntity created successfully" : "HealthEntity already exists, returned existing record",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating HealthEntity from CustomModule3. ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { success = false, message = ex.Message });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get PolyClinic doctor raw data from Zoho CustomModule4 by Zoho Id.
        /// </summary>
        [HttpGet("custommodule4/by-zoho-id")]
        public async Task<IActionResult> GetCustomModule4ByZohoId([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new { success = false, message = "zohoId is required" });
            }

            try
            {
                var record = await _registrationService.GetPolyClinicDoctorByZohoIdAsync(zohoId);
                if (record == null)
                {
                    return NotFound(new { success = false, message = "CustomModule4 doctor record not found" });
                }

                return Ok(new { success = true, data = record });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting CustomModule4 doctor by ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { success = false, message = ex.Message });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create or update a PolyClinic doctor from Zoho CustomModule4 using ZohoId only.
        /// User is resolved by existing doctor identity (SyndicateId/NationalId),
        /// and clinic is resolved from PolyClinic lookup.
        /// </summary>
        [HttpPost("custommodule4/create-doctor")]
        public async Task<IActionResult> CreateDoctorFromCustomModule4([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new { success = false, message = "zohoId is required" });
            }

            try
            {
                var result = await _registrationService.CreateDoctorToPolyClinicFromZohoAsync(zohoId);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "CustomModule4 doctor record not found" });
                }

                return Ok(new
                {
                    success = true,
                    isNew = result.IsNew,
                    message = result.IsNew ? "Doctor created successfully" : "Doctor already exists, updated successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating doctor from CustomModule4. ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { success = false, message = ex.Message });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Get PolyClinic certificate raw data from Zoho CustomModule9 by Zoho Id.
        /// </summary>
        [HttpGet("custommodule9/by-zoho-id")]
        public async Task<IActionResult> GetCustomModule9ByZohoId([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new { success = false, message = "zohoId is required" });
            }

            try
            {
                var record = await _registrationService.GetPolyClinicCertificateByZohoIdAsync(zohoId);
                if (record == null)
                {
                    return NotFound(new { success = false, message = "CustomModule9 certificate record not found" });
                }

                return Ok(new { success = true, data = record });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting CustomModule9 certificate by ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { success = false, message = ex.Message });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Create or update PolyClinic certificate from Zoho CustomModule9 by Zoho Id.
        /// Upsert is matched by ZohoId or certificate Code.
        /// </summary>
        [HttpPost("custommodule9/create-certificate")]
        public async Task<IActionResult> CreateCertificateFromCustomModule9([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new { success = false, message = "zohoId is required" });
            }

            try
            {
                var result = await _registrationService.CreateOrUpdatePolyClinicCertificateFromZohoAsync(zohoId);
                if (result == null)
                {
                    return NotFound(new { success = false, message = "CustomModule9 certificate record not found" });
                }

                return Ok(new
                {
                    success = true,
                    isNew = result.IsNew,
                    message = result.IsNew ? "Certificate created successfully" : "Certificate already exists, updated successfully",
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating/updating certificate from CustomModule9. ZohoId: {ZohoId}", zohoId);

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new { success = false, message = ex.Message });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Push local PolyClinic data to Zoho in batches.
        /// Includes owner, clinics, doctors, and certificates.
        /// </summary>
        [HttpPost("push-to-zoho")]
        public async Task<IActionResult> PushToZoho([FromQuery] int skip = 0, [FromQuery] int take = 50)
        {
            if (skip < 0)
                return BadRequest(new { success = false, message = "skip must be >= 0" });

            if (take <= 0 || take > 500)
                return BadRequest(new { success = false, message = "take must be between 1 and 500" });

            try
            {
                var result = await _registrationService.PushPolyClinicDataToZhoAsync(skip, take);
                return Ok(new
                {
                    success = result.Success,
                    data = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing PolyClinic data to Zoho. skip={Skip}, take={Take}", skip, take);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Refresh Zoho access token manually.
        /// </summary>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            try
            {
                var token = await _registrationService.RefreshAccessTokenAsync();
                return Ok(new
                {
                    success = true,
                    message = "Zoho token refreshed",
                    token = string.IsNullOrWhiteSpace(token) ? null : "***"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing Zoho token for PolyClinic registration service");

                if (IsZohoRateLimitException(ex))
                {
                    return StatusCode(StatusCodes.Status429TooManyRequests, new
                    {
                        success = false,
                        message = ex.Message
                    });
                }

                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        private static bool IsZohoRateLimitException(Exception ex)
        {
            return ex?.Message?.IndexOf("rate-limit", StringComparison.OrdinalIgnoreCase) >= 0
                || ex?.Message?.IndexOf("rate limit", StringComparison.OrdinalIgnoreCase) >= 0
                || ex?.Message?.IndexOf("rate-limited", StringComparison.OrdinalIgnoreCase) >= 0
                || ex?.Message?.IndexOf("Retry after", StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}

