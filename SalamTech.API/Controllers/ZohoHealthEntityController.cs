using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.Interfaces;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// API endpoints for syncing HealthEntities with Zoho CRM Products module
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class ZohoHealthEntityController : ControllerBase
    {
        private readonly IZohoProductService _zohoProductService;
        private readonly ILogger<ZohoHealthEntityController> _logger;

        public ZohoHealthEntityController(
            IZohoProductService zohoProductService,
            ILogger<ZohoHealthEntityController> logger)
        {
            _zohoProductService = zohoProductService;
            _logger = logger;
        }

        /// <summary>
        /// Upload a single HealthEntity to Zoho Products module
        /// </summary>
        /// <param name="healthEntityId">The ID of the HealthEntity to upload</param>
        /// <returns>Zoho Product ID if successful, null otherwise</returns>
        /// <response code="200">Successfully uploaded HealthEntity to Zoho</response>
        /// <response code="400">Invalid HealthEntity ID</response>
        /// <response code="404">HealthEntity not found</response>
        /// <response code="500">Error during upload to Zoho</response>
        [HttpPost("upload/{healthEntityId}")]
        public async Task<IActionResult> UploadHealthEntity(int healthEntityId)
        {
            try
            {
                if (healthEntityId <= 0)
                {
                    _logger.LogWarning("Invalid HealthEntity ID: {HealthEntityId}", healthEntityId);
                    return BadRequest(new { error = "Invalid HealthEntity ID" });
                }

                _logger.LogInformation("📤 Uploading HealthEntity {HealthEntityId} to Zoho", healthEntityId);

                var zohoProductId = await _zohoProductService.UploadHealthEntityToZohoAsync(healthEntityId);

                if (string.IsNullOrWhiteSpace(zohoProductId))
                {
                    _logger.LogWarning("Failed to upload HealthEntity {HealthEntityId}", healthEntityId);
                    return NotFound(new { error = "HealthEntity not found or upload failed" });
                }

                _logger.LogInformation("✅ Successfully uploaded HealthEntity {HealthEntityId} to Zoho Product {ZohoProductId}", 
                    healthEntityId, zohoProductId);

                return Ok(new
                {
                    success = true,
                    message = "HealthEntity successfully uploaded to Zoho",
                    zohoProductId = zohoProductId,
                    healthEntityId = healthEntityId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error uploading HealthEntity {HealthEntityId}", healthEntityId);
                return StatusCode(500, new { error = "Error uploading HealthEntity to Zoho", details = ex.Message });
            }
        }


        [HttpPost("upload-bulk")]
        public async Task<IActionResult> UploadHealthEntitiesBulk([FromBody] UploadBulkRequest request)
        {
            try
            {
                if (request?.HealthEntityIds == null || request.HealthEntityIds.Count == 0)
                {
                    _logger.LogWarning("Bulk upload request with empty HealthEntity IDs");
                    return BadRequest(new { error = "No HealthEntity IDs provided" });
                }

                _logger.LogInformation("📦 Uploading {Count} HealthEntities to Zoho in bulk", request.HealthEntityIds.Count);

                var successCount = await _zohoProductService.UploadHealthEntitiesToZohoBulkAsync(request.HealthEntityIds);

                _logger.LogInformation("✅ Bulk upload completed. Success: {SuccessCount}/{TotalCount}", 
                    successCount, request.HealthEntityIds.Count);

                return Ok(new
                {
                    success = true,
                    message = "Bulk upload completed",
                    successCount = successCount,
                    totalCount = request.HealthEntityIds.Count,
                    failedCount = request.HealthEntityIds.Count - successCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during bulk HealthEntity upload");
                return StatusCode(500, new { error = "Error during bulk upload", details = ex.Message });
            }
        }

  
        [HttpPost("sync-all")]
        public async Task<IActionResult> SyncAllHealthEntitiesToZoho(int Skip, int take)
        {
            try
            {
                _logger.LogInformation("🔄 Starting full sync of all HealthEntities to Zoho");

                var successCount = await _zohoProductService.SyncAllHealthEntitiesToZohoAsync(Skip, take);

                _logger.LogInformation("✅ Full sync completed. Successfully synced: {Count}", successCount);

                return Ok(new
                {
                    success = true,
                    message = "Full sync completed",
                    syncedCount = successCount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during full HealthEntity sync");
                return StatusCode(500, new { error = "Error during sync", details = ex.Message });
            }
        }

        /// <summary>
        /// Check sync status and get summary
        /// </summary>
        /// <returns>Status information about Zoho sync</returns>
        [HttpGet("status")]
        public IActionResult GetSyncStatus()
        {
            return Ok(new
            {
                status = "active",
                endpoints = new
                {
                    uploadSingle = "POST /api/zoho-health-entity/upload/{healthEntityId}",
                    uploadBulk = "POST /api/zoho-health-entity/upload-bulk",
                    syncAll = "POST /api/zoho-health-entity/sync-all"
                },
                limits = new
                {
                    maxBatchSize = 100,
                    delayBetweenBatches = "3 seconds",
                    bulkUploadNote = "For 4000 entities, expect 7-8 hours"
                }
            });
        }
    }

    /// <summary>
    /// Request model for bulk HealthEntity upload
    /// </summary>
    public class UploadBulkRequest
    {
        /// <summary>
        /// List of HealthEntity IDs to upload
        /// </summary>
        public List<int> HealthEntityIds { get; set; } = new List<int>();
    }

    /// <summary>
    /// Response model for single upload
    /// </summary>
    public class UploadResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ZohoProductId { get; set; }
        public int HealthEntityId { get; set; }
    }

    /// <summary>
    /// Response model for bulk upload
    /// </summary>
    public class BulkUploadResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public int SuccessCount { get; set; }
        public int TotalCount { get; set; }
        public int FailedCount { get; set; }
    }
}
