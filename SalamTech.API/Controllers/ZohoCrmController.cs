using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;

namespace SalamTech.API.Controllers
{
    /// <summary>
    /// Controller for managing Zoho CRM integration
    /// </summary>
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class ZohoCrmController : ControllerBase
    {
        private readonly IZohoCrmService _zohoCrmService;
        private readonly ILogger<ZohoCrmController> _logger;

        public ZohoCrmController(
            IZohoCrmService zohoCrmService,
            ILogger<ZohoCrmController> logger)
        {
            _zohoCrmService = zohoCrmService ?? throw new ArgumentNullException(nameof(zohoCrmService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }


        [HttpGet("/callback")]
        public async Task<IActionResult> Callback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest("Code not found in query string");
            }

            // هتبدّل الكود ده بـ AccessToken + RefreshToken
            using var client = new HttpClient();
            var values = new Dictionary<string, string>
             {
                 {"code", code},
              {"client_id", "1000.J5J6EZY13W1FSLJ0A4KEZCVOHDIYTA"},
              {"client_secret", "b7be8dd6a337a67b62940000fa6d919709ab48dbbe"},
              {"redirect_uri", "https://salamtechapi-staging.azurewebsites.net/callback"},
                {"grant_type", "authorization_code"}
              };

            var content = new FormUrlEncodedContent(values);
            var response = await client.PostAsync("https://accounts.zoho.com/oauth/v2/token", content);
            var responseString = await response.Content.ReadAsStringAsync();

            return Ok(responseString);
        }


        /// <summary>
        /// Sync all doctors to Zoho CRM
        /// </summary>
        /// <returns>Sync operation result</returns>
        /// <response code="200">Returns the sync operation result</response>
        /// <response code="500">If there was an error during sync</response>
        [HttpPost("sync-doctors")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> SyncDoctors()
        {
            try
            {
                _logger.LogInformation("Starting doctors sync to Zoho CRM");
                var result = await _zohoCrmService.SyncDoctorsToZohoAsync();

                return new Response<object>
                {
                    Success = result,
                    Message = result ? "Doctors synced successfully" : "Failed to sync some or all doctors",
                    Data = new { Success = result },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing doctors to Zoho CRM");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Data = new { Success = false },
                        Message = ex.Message, // هنا هيظهرلك Zoho Error كامل
                        MessageCode = StatusCodes.Status500InternalServerError,
                        Success = false
                    }
                );
            }

        }

        /// <summary>
        /// Get all doctors from Zoho CRM
        /// </summary>
        /// <returns>List of doctors from Zoho CRM</returns>
        /// <response code="200">Returns the list of doctors</response>
        /// <response code="500">If there was an error retrieving doctors</response>
        [HttpGet("doctors")]
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoDoctorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoDoctorDto>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<IEnumerable<ZohoDoctorDto>>>> GetDoctors()
        {
            try
            {
                _logger.LogInformation("Fetching doctors from Zoho CRM");
                var doctors = await _zohoCrmService.GetDoctorsFromZohoAsync();
                return new Response<IEnumerable<ZohoDoctorDto>>
                {
                    Success = true,
                    Message = "Doctors retrieved successfully",
                    Data = doctors,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctors from Zoho CRM");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<IEnumerable<ZohoDoctorDto>>
                    {
                        Success = false,
                        Message = "An error occurred while retrieving doctors: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }

        /// <summary>
        /// Create or update a doctor in Zoho CRM
        /// </summary>
        /// <param name="doctor">Doctor data to create or update</param>
        /// <returns>Operation result</returns>
        /// <response code="200">Doctor created/updated successfully</response>
        /// <response code="400">If the doctor data is invalid</response>
        /// <response code="500">If there was an error processing the request</response>
        [HttpPost("doctors")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> UpsertDoctor([FromBody] ZohoDoctorDto doctor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid doctor data provided");
                    return BadRequest(new Response<object>
                    {
                        Data = new { Success = false },
                        Message = "Invalid doctor data",
                        MessageCode = StatusCodes.Status400BadRequest,
                        Success = false
                    });
                }

                _logger.LogInformation("Upserting doctor with ID: {DoctorId}", doctor.DoctorCode);
                var result = await _zohoCrmService.UpsertDoctorAsync(doctor);

                if (result)
                {
                    return new Response<object>
                    {
                        Success = true,
                        Message = "Doctor processed successfully",
                        Data = true,
                        MessageCode = StatusCodes.Status200OK
                    };
                }

                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<bool>
                    {
                        Success = false,
                        Message = "Failed to process doctor",
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing doctor with ID: {DoctorId}", doctor?.DoctorCode);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<bool>
                    {
                        Success = false,
                        Message = "An error occurred while processing the doctor: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }


        /// <summary>
        /// Delete the first N doctors from Zoho CRM
        /// </summary>
        /// <param name="count">Number of doctors to delete</param>
        /// <returns>Operation result</returns>
        /// <response code="200">Doctors deleted successfully</response>
        /// <response code="400">If the count is invalid</response>
        /// <response code="500">If there was an error deleting doctors</response>
        [HttpDelete("doctors/delete-first/{count}")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> DeleteFirstNDoctors(int count)
        {
            try
            {
                if (count <= 0)
                {
                    _logger.LogWarning("Invalid count provided: {Count}", count);
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "Count must be greater than zero",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                _logger.LogInformation("Starting to delete first {Count} doctors from Zoho CRM", count);
                var result = await _zohoCrmService.DeleteFirstNDoctorsAsync(count);

                return new Response<object>
                {
                    Success = result,
                    Message = result
                        ? $"Successfully deleted {count} doctors from Zoho CRM"
                        : "Failed to delete some or all doctors",
                    Data = new { DeletedCount = result ? count : 0 },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting doctors from Zoho CRM");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = "An error occurred while deleting doctors: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }
    }
}
