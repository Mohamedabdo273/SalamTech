using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;
using System;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ZohoChangeLogController : ControllerBase
    {
        private readonly IZohoChangeLogService _changeLogService;
        private readonly ILogger<ZohoChangeLogController> _logger;

        public ZohoChangeLogController(
            IZohoChangeLogService changeLogService,
            ILogger<ZohoChangeLogController> logger)
        {
            _changeLogService = changeLogService ?? throw new ArgumentNullException(nameof(changeLogService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>Push all ChangeLog records for a specific doctor to Zoho.</summary>
        [HttpPost("push-by-doctor/{doctorId}")]
        public async Task<IActionResult> PushByDoctorId(int doctorId, [FromQuery] int statusId = 0)
        {
            if (doctorId <= 0)
                return BadRequest(new { success = false, message = "doctorId must be > 0" });

            try
            {
                var result = await _changeLogService.PushChangeLogByDoctorIdAsync(doctorId, statusId);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing ChangeLog to Zoho for doctorId={DoctorId}", doctorId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Push a single ChangeLog record to Zoho by local ChangeLog ID.</summary>
        [HttpPost("push/{changeLogId}")]
        public async Task<IActionResult> PushById(int changeLogId)
        {
            if (changeLogId <= 0)
                return BadRequest(new { success = false, message = "changeLogId must be > 0" });

            try
            {
                var pushed = await _changeLogService.PushChangeLogByIdAsync(changeLogId);
                if (!pushed)
                    return NotFound(new { success = false, message = "ChangeLog record not found or no linked doctor ZohoId" });

                return Ok(new { success = true, message = "ChangeLog pushed to Zoho successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing ChangeLog {ChangeLogId} to Zoho", changeLogId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Push ALL ChangeLog records to Zoho regardless of status.</summary>
        [HttpPost("push-all")]
        public async Task<IActionResult> PushAll([FromQuery] int skip = 0, [FromQuery] int take = 50)
        {
            if (take <= 0 || take > 200)
                return BadRequest(new { success = false, message = "take must be between 1 and 200" });

            try
            {
                var result = await _changeLogService.PushAllChangeLogsAsync(skip, take);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing all ChangeLogs to Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Push all pending (Status=0) ChangeLog records to Zoho in batch.</summary>
        [HttpPost("push-pending")]
        public async Task<IActionResult> PushPending([FromQuery] int skip = 0, [FromQuery] int take = 50)
        {
            if (take <= 0 || take > 200)
                return BadRequest(new { success = false, message = "take must be between 1 and 200" });

            try
            {
                var result = await _changeLogService.PushPendingChangeLogsAsync(skip, take);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing pending ChangeLogs to Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Fetch Notification from Zoho by ZohoId and update local ChangeLog_Details actions.</summary>
        [HttpPost("update-actions-from-zoho")]
        public async Task<IActionResult> UpdateActionsFromZoho([FromForm] string zohold)
        {
            if (string.IsNullOrWhiteSpace(zohold))
                return BadRequest(new { success = false, message = "zohold is required" });

            try
            {
                var result = await _changeLogService.UpdateActionsFromZohoByZohoIdAsync(zohold);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ChangeLog actions from Zoho ZohoId={ZohoId}", zohold);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Receive Approve/Reject actions from Zoho webhook and update ChangeLog_Details status.</summary>
        [HttpPost("update-actions")]
        public async Task<IActionResult> UpdateActions([FromBody] UpdateChangeLogActionsDto dto)
        {
            if (dto == null || dto.ChangeLogId <= 0)
                return BadRequest(new { success = false, message = "Change_Log_ID is required" });

            try
            {
                var result = await _changeLogService.UpdateActionsFromZohoAsync(dto);
                return Ok(new { success = true, data = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating ChangeLog actions from Zoho for ChangeLogId={Id}", dto?.ChangeLogId);
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Refresh Zoho access token manually.</summary>
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            try
            {
                await _changeLogService.RefreshAccessTokenAsync();
                return Ok(new { success = true, message = "Zoho token refreshed" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing Zoho token for ChangeLog service");
                return StatusCode(StatusCodes.Status500InternalServerError, new { success = false, message = ex.Message });
            }
        }
    }
}
