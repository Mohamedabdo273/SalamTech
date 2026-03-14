using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.Interfaces;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// Doctor Webhook Controller for Zoho CRM Synchronization
    /// </summary>
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorWebhookController : BaseController
    {
        private readonly IDoctorWebhookService _doctorWebhookService;
        private readonly ILogger<DoctorWebhookController> _logger;

        public DoctorWebhookController(
            IDoctorWebhookService doctorWebhookService,
            ILogger<DoctorWebhookController> logger)
        {
            _doctorWebhookService = doctorWebhookService;
            _logger = logger;
        }

        /// <summary>
        /// Webhook Endpoint: Doctor Created
        /// Syncs new doctor to Zoho CRM with all documents and images
        /// 
        /// Example: POST /api/doctorwebhook/create?doctorId=123
        /// </summary>
        /// <param name="doctorId">The ID of the newly created doctor</param>
        /// <returns>
        /// 200 OK: { success: true, message: "Doctor successfully synced to Zoho CRM", doctorId: 123 }
        /// 400 Bad Request: { error: "Invalid doctor ID", doctorId: 0 }
        /// 500 Internal Server Error: { success: false, message: "Error processing webhook", error: "..." }
        /// </returns>
        /// <response code="200">Successfully synced doctor to Zoho CRM</response>
        /// <response code="400">Invalid doctor ID or doctor not found</response>
        /// <response code="500">Error syncing to Zoho CRM</response>
        [HttpPost("OnDoctorCreated")]
        public async Task<IActionResult> OnDoctorCreated([FromQuery] int doctorId)
        {
            try
            {
                if (doctorId <= 0)
                {
                    _logger.LogWarning("Invalid doctor ID: {DoctorId}", doctorId);
                    return BadRequest(new 
                    { 
                        error = "Invalid doctor ID", 
                        doctorId 
                    });
                }

                _logger.LogInformation("🪝 Webhook triggered: Doctor Created - DoctorId: {DoctorId}", doctorId);

                var result = await _doctorWebhookService.OnDoctorCreatedAsync(doctorId);

                if (result)
                {
                    _logger.LogInformation("✅ Doctor {DoctorId} successfully synced to Zoho CRM", doctorId);
                    return Ok(new 
                    { 
                        success = true, 
                        message = "Doctor successfully synced to Zoho CRM",
                        doctorId = doctorId,
                        timestamp = DateTime.UtcNow
                    });
                }
                else
                {
                    _logger.LogWarning("⚠️ Failed to sync doctor {DoctorId} to Zoho CRM", doctorId);
                    return StatusCode(500, new 
                    { 
                        success = false, 
                        message = "Failed to sync doctor to Zoho CRM",
                        doctorId = doctorId
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnDoctorCreated webhook for doctor {DoctorId}", doctorId);
                return StatusCode(500, new 
                { 
                    success = false, 
                    message = "Error processing webhook",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// Webhook Endpoint: HealthEntity Created
        /// Syncs new health entity (clinic/hospital) to Zoho Products module
        /// 
        /// Example: POST /api/doctorwebhook/OnHealthEntityCreated?healthEntityId=123
        /// </summary>
        /// <param name="healthEntityId">The ID of the newly created health entity</param>
        /// <returns>
        /// 200 OK: { success: true, message: "Health entity successfully synced to Zoho Products", healthEntityId: 123 }
        /// 400 Bad Request: { error: "Invalid health entity ID", healthEntityId: 0 }
        /// 500 Internal Server Error: { success: false, message: "Error processing webhook", error: "..." }
        /// </returns>
        /// <response code="200">Successfully synced health entity to Zoho Products</response>
        /// <response code="400">Invalid health entity ID or health entity not found</response>
        /// <response code="500">Error syncing to Zoho Products</response>
        [HttpPost("OnHealthEntityCreated")]
        public async Task<IActionResult> OnHealthEntityCreated([FromQuery] int healthEntityId)
        {
            try
            {
                if (healthEntityId <= 0)
                {
                    _logger.LogWarning("Invalid health entity ID: {HealthEntityId}", healthEntityId);
                    return BadRequest(new 
                    { 
                        error = "Invalid health entity ID", 
                        healthEntityId 
                    });
                }

                _logger.LogInformation("🪝 Webhook triggered: HealthEntity Created - HealthEntityId: {HealthEntityId}", healthEntityId);

                var result = await _doctorWebhookService.OnHealthEntityCreatedAsync(healthEntityId);

                if (result)
                {
                    _logger.LogInformation("✅ HealthEntity {HealthEntityId} successfully synced to Zoho Products", healthEntityId);
                    return Ok(new 
                    { 
                        success = true, 
                        message = "Health entity successfully synced to Zoho Products",
                        healthEntityId = healthEntityId,
                        timestamp = DateTime.UtcNow
                    });
                }
                else
                {
                    _logger.LogWarning("⚠️ Failed to sync health entity {HealthEntityId} to Zoho Products", healthEntityId);
                    return StatusCode(500, new 
                    { 
                        success = false, 
                        message = "Failed to sync health entity to Zoho Products",
                        healthEntityId = healthEntityId
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnHealthEntityCreated webhook for health entity {HealthEntityId}", healthEntityId);
                return StatusCode(500, new 
                { 
                    success = false, 
                    message = "Error processing webhook",
                    error = ex.Message 
                });
            }
        }

        /// <summary>
        /// Webhook Endpoint: HealthEntity Edit/Updated
        /// Updates existing health entity in Zoho OR creates new if not found (true Upsert)
        /// 
        /// Example: POST /api/doctorwebhook/OnHealthEntityEdit?healthEntityId=123
        /// </summary>
        /// <param name="healthEntityId">The ID of the edited health entity</param>
        /// <returns>
        /// 200 OK: { success: true, message: "Health entity successfully updated in Zoho Products", healthEntityId: 123 }
        /// 400 Bad Request: { error: "Invalid health entity ID", healthEntityId: 0 }
        /// 500 Internal Server Error: { success: false, message: "Error processing webhook", error: "..." }
        /// </returns>
        /// <response code="200">Successfully updated health entity in Zoho Products</response>
        /// <response code="400">Invalid health entity ID or health entity not found</response>
        /// <response code="500">Error syncing to Zoho Products</response>
        [HttpPost("OnHealthEntityEdit")]
        public async Task<IActionResult> OnHealthEntityEdit([FromQuery] int healthEntityId)
        {
            try
            {
                if (healthEntityId <= 0)
                {
                    _logger.LogWarning("Invalid health entity ID: {HealthEntityId}", healthEntityId);
                    return BadRequest(new 
                    { 
                        error = "Invalid health entity ID", 
                        healthEntityId 
                    });
                }

                _logger.LogInformation("🪝 Webhook triggered: HealthEntity Edit - HealthEntityId: {HealthEntityId}", healthEntityId);

                var result = await _doctorWebhookService.OnHealthEntityEditAsync(healthEntityId);

                if (result)
                {
                    _logger.LogInformation("✅ HealthEntity {HealthEntityId} successfully updated in Zoho Products", healthEntityId);
                    return Ok(new 
                    { 
                        success = true, 
                        message = "Health entity successfully updated in Zoho Products",
                        healthEntityId = healthEntityId,
                        timestamp = DateTime.UtcNow
                    });
                }
                else
                {
                    _logger.LogWarning("⚠️ Failed to update health entity {HealthEntityId} in Zoho Products", healthEntityId);
                    return StatusCode(500, new 
                    { 
                        success = false, 
                        message = "Failed to update health entity in Zoho Products",
                        healthEntityId = healthEntityId
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error in OnHealthEntityEdit webhook for health entity {HealthEntityId}", healthEntityId);
                return StatusCode(500, new 
                { 
                    success = false, 
                    message = "Error processing webhook",
                    error = ex.Message 
                });
            }
        }
    }
}
