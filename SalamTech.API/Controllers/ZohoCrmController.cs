using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.Core.Entities;
using SalamTech.DTO.ZohoCRM;
using SalamTech.Repositroy.Base;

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
        private readonly IZohoProductService _zohoProductService;
        private readonly IZohoOffersService _zohoOffersService;
        private readonly IZohoClinicScheduleService _zohoClinicScheduleService;
        private readonly IDoctorWebhookService _doctorWebhookService;
        private readonly IZohoPatientBookingService _zohoPatientBookingService;
        private readonly IConfiguration _configuration;

        public ZohoCrmController(
            IZohoCrmService zohoCrmService,
            ILogger<ZohoCrmController> logger,
            IZohoProductService zohoProductService,
            IZohoOffersService zohoOffersService,
            IZohoClinicScheduleService zohoClinicScheduleService,
            IDoctorWebhookService doctorWebhookService,
            IZohoPatientBookingService zohoPatientBookingService,
            IConfiguration configuration)
        {
            _zohoCrmService = zohoCrmService ?? throw new ArgumentNullException(nameof(zohoCrmService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._zohoProductService = zohoProductService;
            _zohoOffersService = zohoOffersService ?? throw new ArgumentNullException(nameof(zohoOffersService));
            _zohoClinicScheduleService = zohoClinicScheduleService ?? throw new ArgumentNullException(nameof(zohoClinicScheduleService));
            this._doctorWebhookService = doctorWebhookService;
            _zohoPatientBookingService = zohoPatientBookingService ?? throw new ArgumentNullException(nameof(zohoPatientBookingService));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }


        [HttpGet("/callback")]
        public async Task<IActionResult> Callback([FromQuery] string code)
        {
            if (string.IsNullOrEmpty(code))
                return BadRequest("Code not found in query string");

            var clientId     = _configuration["Zoho:ClientId"];
            var clientSecret = _configuration["Zoho:ClientSecret"];
            var redirectUri  = _configuration["Zoho:RedirectUri"] ?? "https://salamtakapi.salamtakgroup.com/callback";

            using var client = new HttpClient();
            var values = new Dictionary<string, string>
            {
                { "code",          code },
                { "client_id",     clientId },
                { "client_secret", clientSecret },
                { "redirect_uri",  redirectUri },
                { "grant_type",    "authorization_code" }
            };

            var response = await client.PostAsync("https://accounts.zoho.com/oauth/v2/token", new FormUrlEncodedContent(values));
            var responseString = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                return StatusCode((int)response.StatusCode, responseString);

            // حفظ الـ refresh token تلقائياً في appsettings.json
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(responseString);
                if (doc.RootElement.TryGetProperty("refresh_token", out var rt))
                {
                    var appSettingsPath = System.IO.Path.Combine(System.AppContext.BaseDirectory, "appsettings.json");
                    var json = System.IO.File.ReadAllText(appSettingsPath);
                    var node = System.Text.Json.Nodes.JsonNode.Parse(json);
                    node["Zoho"]["RefreshToken"] = rt.GetString();
                    System.IO.File.WriteAllText(appSettingsPath, node.ToJsonString(new System.Text.Json.JsonSerializerOptions { WriteIndented = true }));
                    _logger.LogInformation("Zoho refresh token updated successfully");
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Could not auto-save refresh token to appsettings.json");
            }

            return Ok(responseString);
        }


        /// <summary>
        /// Sync all doctors to Zoho CRM
        /// </summary>
        /// <returns>Sync operation result</returns>
        /// <response code="200">Returns the sync operation result</response>
        /// <response code="500">If there was an error during sync</response>
        [HttpPost("sync-doctors")]
        public async Task<ActionResult<Response<object>>> SyncDoctors([FromQuery] int skip, [FromQuery] int take)
        {
            try
            {
                var result = await _zohoCrmService.SyncDoctorsToZohoAsync(skip, take);
                _logger.LogInformation("Starting doctors sync to Zoho CRM");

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


        /// <response code="500">If there was an error during sync</response>
        [HttpPost("PushDoctor")]
        public async Task<ActionResult<Response<object>>> SyncDoctors2([FromQuery] int skip, [FromQuery] int take)
        {
            try
            {
                var result = await _zohoCrmService.SyncDoctorsToZohoAsync(skip, take);
                _logger.LogInformation("Starting doctors sync to Zoho CRM");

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



        [HttpPost("OnDoctorCreatedAsync")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> OnDoctorCreatedAsync([FromQuery] int Id)
        {
            try
            {
                _logger.LogInformation("Starting doctors sync to Zoho CRM");
                var result = await _doctorWebhookService.OnDoctorCreatedAsync(Id);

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

        [HttpPost("OnDoctorEditAsync")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> OnDoctorEditAsync([FromQuery] int Id)
        {
            try
            {
                _logger.LogInformation("Starting doctors sync to Zoho CRM");
                var result = await _doctorWebhookService.OnDoctorEditAsync(Id);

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
        /// Pull a single clinic (HealthEntity) from Zoho Products by ZohoId and upsert it locally
        /// </summary>
        /// <param name="zohoId">Zoho Product record Id</param>
        /// <returns>Local HealthEntity Id</returns>
        [HttpPost("health-entities/pull/{zohoId}")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Response<object>>> PullHealthEntityByZohoId(string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "zohoId is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });
            }

            try
            {
                var id = await _zohoProductService.UpsertHealthEntityFromProductAsync(zohoId);
                if (id == null)
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = $"Zoho Product not found or failed to upsert. ZohoId: {zohoId}",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<object>
                {
                    Success = true,
                    Message = "HealthEntity upserted successfully",
                    Data = new { HealthEntityId = id },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pulling HealthEntity from Zoho by ZohoId: {ZohoId}", zohoId);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success = false,
                    Message = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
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
        /// Push Specialists as picklist values into Zoho Subspecialties field (Contacts module)
        /// NOTE: Requires ZohoCRM.settings.fields.ALL scope - may return 401 if refresh token lacks permission
        /// </summary>
        [HttpPost("subspecialties/push")]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<bool>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<bool>>> PushSubspecialties()
        {
            try
            {
                var ok = await _zohoProductService.PushSubspecialtiesToZohoAsync();
                if (!ok)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response<bool>
                    {
                        Success = false,
                        Data = false,
                        Message = "Failed to push Subspecialties picklist to Zoho",
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
                }

                return new Response<bool>
                {
                    Success = true,
                    Data = true,
                    Message = "Subspecialties picklist updated in Zoho",
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing Subspecialties picklist to Zoho");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<bool>
                {
                    Success = false,
                    Data = false,
                    Message = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Push all local Service names to Zoho Offers module (CustomModule8) field Service_Name.
        /// </summary>
        [HttpPost("offers/services/push")]
        [ProducesResponseType(typeof(Response<ZohoOffersPushResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<ZohoOffersPushResultDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoOffersPushResultDto>>> PushOfferServiceNames(int Skip, int Take)
        {
            try
            {
                var pushResult = await _zohoOffersService.PushAllServiceNamesToOffersAsync( Skip,  Take);

                if (!pushResult.Success)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response<ZohoOffersPushResultDto>
                    {
                        Success = false,
                        Data = pushResult,
                        Message = string.IsNullOrWhiteSpace(pushResult.ErrorMessage)
                            ? "Failed to push all service names to Zoho CustomModule8."
                            : pushResult.ErrorMessage,
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
                }

                return new Response<ZohoOffersPushResultDto>
                {
                    Success = true,
                    Data = pushResult,
                    Message = "All service names were pushed to Zoho CustomModule8.",
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing service names to Zoho CustomModule8");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<ZohoOffersPushResultDto>
                {
                    Success = false,
                    Data = new ZohoOffersPushResultDto
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    },
                    Message = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Push all HealthEntity_Offers records to Zoho Offers module (CustomModule8).
        /// </summary>
        [HttpPost("offers/records/push")]
        [ProducesResponseType(typeof(Response<ZohoOffersRecordsPushResultDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<ZohoOffersRecordsPushResultDto>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoOffersRecordsPushResultDto>>> PushOfferRecords([FromQuery] int Skip = 0, [FromQuery] int Take = 1000)
        {
            try
            {
            var pushResult = await _zohoOffersService.PushAllHealthEntityOffersAsync(Skip, Take);

                if (!pushResult.Success)
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, new Response<ZohoOffersRecordsPushResultDto>
                    {
                        Success = false,
                        Data = pushResult,
                        Message = string.IsNullOrWhiteSpace(pushResult.ErrorMessage)
                            ? "Failed to push all HealthEntity_Offers records to Zoho CustomModule8."
                            : pushResult.ErrorMessage,
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
                }

                return new Response<ZohoOffersRecordsPushResultDto>
                {
                    Success = true,
                    Data = pushResult,
                    Message = "All HealthEntity_Offers records were pushed to Zoho CustomModule8.",
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error pushing HealthEntity_Offers records to Zoho CustomModule8");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<ZohoOffersRecordsPushResultDto>
                {
                    Success = false,
                    Data = new ZohoOffersRecordsPushResultDto
                    {
                        Success = false,
                        ErrorMessage = ex.Message
                    },
                    Message = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Get doctor from Zoho CRM by Mobile number
        /// </summary>
        /// <param name="mobile">Mobile number to search for</param>
        /// <returns>Doctor information from Zoho</returns>
        /// <response code="200">Returns the doctor information</response>
        /// <response code="404">If doctor not found with the given mobile</response>
        /// <response code="500">If there was an error during fetch</response>
        [HttpGet("doctor/by-mobile/{mobile}")]
        [ProducesResponseType(typeof(Response<ZohoDoctorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoDoctorDto>>> GetDoctorByMobile(string mobile)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(mobile))
                {
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "Mobile number is required",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                _logger.LogInformation("Fetching doctor from Zoho with Mobile: {Mobile}", mobile);
                var doctor = await _zohoCrmService.GetDoctorFromZohoByMobileAsync(mobile);

                if (doctor == null)
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = $"Doctor not found with mobile: {mobile}",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<ZohoDoctorDto>
                {
                    Success = true,
                    Message = "Doctor retrieved successfully",
                    Data = doctor,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctor from Zoho by mobile: {Mobile}", mobile);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = "An error occurred: " + ex.Message,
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

        /// <summary>
        /// Delete the first N health entities (Zoho Products) from Zoho CRM
        /// </summary>
        /// <param name="count">Number of products to delete</param>
        /// <returns>Operation result</returns>
        /// <response code="200">Health entities deleted successfully</response>
        /// <response code="400">If the count is invalid</response>
        /// <response code="500">If there was an error deleting health entities</response>
        [HttpDelete("health-entities/delete-first/{count}")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> DeleteFirstNHealthEntities(int count)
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

                _logger.LogInformation("Starting to delete first {Count} health entities (Products) from Zoho CRM", count);
                var result = await _zohoProductService.DeleteFirstNHealthEntitiesFromZohoAsync(count);

                return new Response<object>
                {
                    Success = result,
                    Message = result
                        ? $"Successfully deleted {count} health entities from Zoho CRM"
                        : "Failed to delete some or all health entities",
                    Data = new { DeletedCount = result ? count : 0 },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting health entities from Zoho CRM");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = "An error occurred while deleting health entities: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }

      
        /// <param name="webhookData">Webhook data from Zoho</param>
        [HttpPost("webhook/doctor")]
        public async Task<IActionResult> DoctorWebhook([FromForm] ZohoWebhookDto webhookData)
        {
            try
            {
                _logger.LogInformation(
    "ZOHO RAW FORM => Mobile:{Mobile}, Phone:{Phone}, Email:{Email}, Action:{Action}, EventType:{EventType}",
    webhookData?.Mobile,
    webhookData?.Phone,
    webhookData?.Email,
    webhookData?.Action,
    webhookData?.EventType
);

                _logger.LogInformation("Raw webhook data received: {@Webhook}", webhookData);

                var zohoId = !string.IsNullOrWhiteSpace(webhookData?.Id) ? webhookData.Id.Trim() :
                             !string.IsNullOrWhiteSpace(webhookData?.ZohoId) ? webhookData.ZohoId.Trim() : null;
                
                var mobile = !string.IsNullOrWhiteSpace(webhookData?.Mobile) ? webhookData.Mobile.Trim() : 
                             !string.IsNullOrWhiteSpace(webhookData?.Phone) ? webhookData.Phone.Trim() : null;

                var eventType = webhookData?.EventType?.ToUpperInvariant() ?? webhookData?.Action?.ToUpperInvariant();

                    _logger.LogInformation("Received Zoho webhook for doctor. Mobile: {Mobile}, EventType: {EventType}", 
                     mobile, eventType);

                // Validate we have at least one identifier
                if (string.IsNullOrWhiteSpace(mobile) && string.IsNullOrWhiteSpace(zohoId))
                {
                    _logger.LogWarning("Webhook received without ZohoId or Mobile - cannot identify doctor");
                    return Ok(new { success = false, message = "No identifier provided" });
                }

                // Process based on event type (fire and forget for quick response)
                _ = Task.Run(async () =>
                {
                    try
                    {
                        bool success = false;

                        if (eventType == "CREATE")
                        {
                            _logger.LogInformation("Processing CREATE event for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            success = await _zohoCrmService.CreateDoctorFromZohoAsync(zohoId, mobile);
                        }
                        else if (eventType == "UPDATE")
                        {
                            _logger.LogInformation("Processing UPDATE event for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            success = await _zohoCrmService.UpdateDoctorFromZohoAsync(zohoId, mobile);
                        }
                        else
                        {
                            // Default to Upsert if event type is unknown
                            _logger.LogInformation("Processing UPSERT (unknown event type) for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            success = await _zohoCrmService.UpsertDoctorFromZohoAsync(zohoId, mobile);
                        }

                        if (success)
                        {
                            _logger.LogInformation("Successfully processed webhook for doctor. Mobile: {Mobile}, EventType: {EventType}", 
                                mobile, eventType);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to process webhook for doctor. Mobile: {Mobile}, EventType: {EventType}", 
                                mobile, eventType);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing webhook in background. ZohoId: {ZohoId}, Mobile: {Mobile}, EventType: {EventType}", 
                            zohoId, mobile, eventType);
                    }
                });

                // Return 200 OK immediately
                return Ok(new { success = true, message = "Webhook received", event_type = eventType });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Zoho webhook");
                // Still return 200 to prevent Zoho from retrying
                return Ok(new { success = false, message = "Error processing webhook" });
            }
        }
        [HttpPost("PullDoctors")]
        public async Task<IActionResult> PullDoctors([FromForm] ZohoWebhookDto webhookData)
        {
            try
            {
                _logger.LogInformation(
    "ZOHO RAW FORM => Mobile:{Mobile}, Phone:{Phone}, Email:{Email}, Action:{Action}, EventType:{EventType}",
    webhookData?.Mobile,
    webhookData?.Phone,
    webhookData?.Email,
    webhookData?.Action,
    webhookData?.EventType
);

                _logger.LogInformation("Raw webhook data received: {@Webhook}", webhookData);

                var zohoId = !string.IsNullOrWhiteSpace(webhookData?.Id) ? webhookData.Id.Trim() :
                             !string.IsNullOrWhiteSpace(webhookData?.ZohoId) ? webhookData.ZohoId.Trim() : null;

                var mobile = !string.IsNullOrWhiteSpace(webhookData?.Mobile) ? webhookData.Mobile.Trim() :
                             !string.IsNullOrWhiteSpace(webhookData?.Phone) ? webhookData.Phone.Trim() : null;

                var eventType = webhookData?.EventType?.ToUpperInvariant() ?? webhookData?.Action?.ToUpperInvariant();

                _logger.LogInformation("Received Zoho webhook for doctor. Mobile: {Mobile}, EventType: {EventType}",
                 mobile, eventType);

                // Validate we have at least one identifier
                if (string.IsNullOrWhiteSpace(mobile) && string.IsNullOrWhiteSpace(zohoId))
                {
                    _logger.LogWarning("Webhook received without ZohoId or Mobile - cannot identify doctor");
                    return Ok(new { success = false, message = "No identifier provided" });
                }

               
                    try
                    {
                        bool success = false;

                        if (eventType == "CREATE")
                        {
                            _logger.LogInformation("Processing CREATE event for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            success = await _zohoCrmService.CreateDoctorFromZohoAsync(zohoId, mobile);
                        }
                        else if (eventType == "UPDATE")
                        {
                            _logger.LogInformation("Processing UPDATE event for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            success = await _zohoCrmService.UpdateDoctorFromZohoAsync(zohoId, mobile);
                        }
                        else
                        {
                            // Default to Upsert if event type is unknown
                            _logger.LogInformation("Processing UPSERT (unknown event type) for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            success = await _zohoCrmService.UpsertDoctorFromZohoAsync(zohoId, mobile);
                        }

                        if (success)
                        {
                            _logger.LogInformation("Successfully processed webhook for doctor. Mobile: {Mobile}, EventType: {EventType}",
                                mobile, eventType);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to process webhook for doctor. Mobile: {Mobile}, EventType: {EventType}",
                                mobile, eventType);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing webhook in background. ZohoId: {ZohoId}, Mobile: {Mobile}, EventType: {EventType}",
                            zohoId, mobile, eventType);
                    }
                

                // Return 200 OK immediately
                return Ok(new { success = true, message = "Webhook received", event_type = eventType });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Zoho webhook");
                // Still return 200 to prevent Zoho from retrying
                return Ok(new { success = false, message = "Error processing webhook" });
            }
        }
        /// <summary>
        /// Webhook endpoint for Zoho HealthEntity (Product) changes
        /// </summary>
        // ===================== Clinic Schedule Endpoint =====================
        /// <summary>
        /// Creates a doctor clinic schedule from Zoho by schedule Id (CustomModule2)
        /// </summary>
        /// <param name="zohoId">Zoho schedule Id</param>
        [HttpPost("clinic-schedule")]
        public async Task<ActionResult<Response<object>>> CreateClinicScheduleFromZoho([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
            {
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "zohoId is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });
            }

            ZohoClinicScheduleDto zohoSchedule = null;
            try
            {
                _logger.LogInformation("Fetching clinic schedule from Zoho. ZohoId: {ZohoId}", zohoId);

                zohoSchedule = await _zohoClinicScheduleService.GetScheduleByIdAsync(zohoId);

                if (zohoSchedule == null)
                {
                    _logger.LogWarning("Clinic schedule not found in Zoho. ZohoId: {ZohoId}", zohoId);
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = "Schedule not found in Zoho CRM",
                        Data = new { ZohoId = zohoId },
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                var createdId = await _zohoClinicScheduleService.CreateDoctorClinicScheduleFromZohoAsync(zohoSchedule);

                _logger.LogInformation("Clinic schedule created. DoctorWorkingDayTimeId: {Id}, ZohoId: {ZohoId}", createdId.Value, zohoId);

                return Ok(new Response<object>
                {
                    Success = true,
                    Message = "Clinic schedule created successfully",
                    Data = new
                    {
                        DoctorWorkingDayTimeId = createdId.Value,
                        ZohoId = zohoId,
                        ClinicName = zohoSchedule.GetClinicName(),
                        DoctorName = zohoSchedule.GetDoctorName(),
                        Day = zohoSchedule.Day,
                        TimeFrom = zohoSchedule.GetTimeFrom(),
                        TimeTo = zohoSchedule.GetTimeTo(),
                        SessionPeriod = zohoSchedule.GetSessionPeriod(),
                        Fees = zohoSchedule.Fees,
                        FollowUpFees = zohoSchedule.FollowUpFees,
                        MaxPatients = zohoSchedule.MaxNumberOfPatients
                    },
                    MessageCode = StatusCodes.Status200OK
                });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Mapping failure creating clinic schedule. ZohoId: {ZohoId} — {Message}", zohoId, ex.Message);
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = ex.Message,
                    Data = new
                    {
                        ZohoId = zohoId,
                        ClinicZohoId = zohoSchedule?.GetClinicZohoId(),
                        ClinicName = zohoSchedule?.GetClinicName(),
                        DoctorZohoId = zohoSchedule?.GetDoctorZohoId(),
                        DoctorName = zohoSchedule?.GetDoctorName(),
                        Day = zohoSchedule?.Day,
                        TimeFrom = zohoSchedule?.GetTimeFrom(),
                        TimeTo = zohoSchedule?.GetTimeTo()
                    },
                    MessageCode = StatusCodes.Status400BadRequest
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating clinic schedule from Zoho. ZohoId: {ZohoId}", zohoId);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = $"Error creating clinic schedule: {ex.Message}",
                        Data = new { ZohoId = zohoId },
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
            }
        }

        /// <summary>
        /// Upload a single local clinic schedule (DoctorWorkingDayTime) to Zoho
        /// </summary>
        /// <param name="doctorWorkingDayTimeId">Local DoctorWorkingDayTime Id</param>
        [HttpPost("clinic-schedule/upload/{doctorWorkingDayTimeId:int}")]
        public async Task<ActionResult<Response<object>>> UploadClinicScheduleToZoho(int doctorWorkingDayTimeId)
        {
            if (doctorWorkingDayTimeId <= 0)
            {
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "doctorWorkingDayTimeId must be greater than zero",
                    MessageCode = StatusCodes.Status400BadRequest
                });
            }

            try
            {
                var ok = await _zohoClinicScheduleService.UploadClinicScheduleAsync(doctorWorkingDayTimeId);

                if (!ok)
                {
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "Failed to upload clinic schedule to Zoho",
                        Data = new { DoctorWorkingDayTimeId = doctorWorkingDayTimeId },
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                return Ok(new Response<object>
                {
                    Success = true,
                    Message = "Clinic schedule uploaded to Zoho successfully",
                    Data = new { DoctorWorkingDayTimeId = doctorWorkingDayTimeId },
                    MessageCode = StatusCodes.Status200OK
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading clinic schedule to Zoho. DoctorWorkingDayTimeId: {Id}", doctorWorkingDayTimeId);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = $"Error uploading clinic schedule: {ex.Message}",
                        Data = new { DoctorWorkingDayTimeId = doctorWorkingDayTimeId },
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
            }
        }

        /// <summary>
        /// Upload multiple local clinic schedules (DoctorWorkingDayTime) to Zoho
        /// </summary>
        [HttpPost("clinic-schedule/upload-bulk")]
        public async Task<ActionResult<Response<object>>> UploadClinicSchedulesToZohoBulk([FromBody] UploadClinicSchedulesBulkRequest request)
        {
            if (request?.DoctorWorkingDayTimeIds == null || request.DoctorWorkingDayTimeIds.Count == 0)
            {
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "doctorWorkingDayTimeIds are required",
                    MessageCode = StatusCodes.Status400BadRequest
                });
            }

            try
            {
                var successCount = await _zohoClinicScheduleService.UploadClinicSchedulesBulkAsync(request.DoctorWorkingDayTimeIds);
                var total = request.DoctorWorkingDayTimeIds.Count;

                return Ok(new Response<object>
                {
                    Success = successCount > 0,
                    Message = "Clinic schedules bulk upload completed",
                    Data = new
                    {
                        TotalCount = total,
                        SuccessCount = successCount,
                        FailedCount = total - successCount
                    },
                    MessageCode = StatusCodes.Status200OK
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading clinic schedules in bulk to Zoho");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = $"Error uploading clinic schedules in bulk: {ex.Message}",
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
            }
        }

        /// <summary>
        /// Sync all eligible local clinic schedules to Zoho
        /// </summary>
        [HttpPost("clinic-schedule/sync-all")]
        public async Task<ActionResult<Response<object>>> SyncAllClinicSchedulesToZoho([FromQuery] int skip = 0, [FromQuery] int take = 0)
        {
            try
            {
                var successCount = await _zohoClinicScheduleService.SyncAllClinicSchedulesToZohoAsync(skip, take);

                return Ok(new Response<object>
                {
                    Success = successCount >= 0,
                    Message = "Clinic schedules sync completed",
                    Data = new { SuccessCount = successCount },
                    MessageCode = StatusCodes.Status200OK
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing all clinic schedules to Zoho");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = $"Error syncing clinic schedules: {ex.Message}",
                        MessageCode = StatusCodes.Status500InternalServerError
                    });
            }
        }

        /// <param name="webhookData">Webhook data from Zoho</param>
        [HttpPost("webhook/health-entity")]
        public async Task<IActionResult> HealthEntityWebhook([FromForm] ZohoWebhookDto webhookData)
        {
            try
            {
                _logger.LogInformation(
                    "ZOHO HEALTH-ENTITY WEBHOOK => Id:{Id}, ZohoId:{ZohoId}, Code:{Code}, Action:{Action}, EventType:{EventType}",
                    webhookData?.Id,
                    webhookData?.ZohoId,
                    webhookData?.Code,
                    webhookData?.Action,
                    webhookData?.EventType
                );

                _logger.LogInformation("Raw webhook data received: {@Webhook}", webhookData);

                // Get identifier (ZohoId or Code)
                var zohoId = !string.IsNullOrWhiteSpace(webhookData?.Id) ? webhookData.Id.Trim() : 
                             !string.IsNullOrWhiteSpace(webhookData?.ZohoId) ? webhookData.ZohoId.Trim() : null;
                
                var code = !string.IsNullOrWhiteSpace(webhookData?.Code) ? webhookData.Code.Trim() : null;

                var eventType = webhookData?.EventType?.ToUpperInvariant() ?? webhookData?.Action?.ToUpperInvariant();

                _logger.LogInformation("Received Zoho webhook for HealthEntity. ZohoId: {ZohoId}, Code: {Code}, EventType: {EventType}", 
                    zohoId ?? "NULL", code ?? "NULL", eventType);

                // Validate we have at least one identifier
                if (string.IsNullOrWhiteSpace(zohoId) && string.IsNullOrWhiteSpace(code))
                {
                    _logger.LogWarning("Webhook received without ZohoId or Code - cannot identify HealthEntity");
                    return Ok(new { success = false, message = "No identifier provided" });
                }

                // Process based on event type (fire and forget for quick response)
                _ = Task.Run(async () =>
                {
                    try
                    {   
                        int? healthEntityId = null;

                        if (eventType == "CREATE" || eventType == "UPDATE" || string.IsNullOrEmpty(eventType))
                        {
                            _logger.LogInformation("Processing {EventType} event for HealthEntity. ZohoId: {ZohoId}, Code: {Code}", 
                                eventType ?? "UPSERT", zohoId ?? "NULL", code ?? "NULL");
                            
                            // Try to upsert by ZohoId first, then by Code
                            if (!string.IsNullOrWhiteSpace(zohoId))
                            {
                                healthEntityId = await _zohoProductService.UpsertHealthEntityFromProductAsync(zohoId,code);
                            }
                            else if (!string.IsNullOrWhiteSpace(code))
                            {
                                healthEntityId = await _zohoProductService.UpsertHealthEntityByCodeAsync(code);
                            }
                        }

                        if (healthEntityId.HasValue)
                        {
                            _logger.LogInformation("Successfully processed webhook for HealthEntity. HealthEntityId: {HealthEntityId}, ZohoId: {ZohoId}, Code: {Code}, EventType: {EventType}", 
                                healthEntityId.Value, zohoId ?? "NULL", code ?? "NULL", eventType);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to process webhook for HealthEntity. ZohoId: {ZohoId}, Code: {Code}, EventType: {EventType}", 
                                zohoId ?? "NULL", code ?? "NULL", eventType);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing webhook in background. ZohoId: {ZohoId}, Code: {Code}, EventType: {EventType}", 
                            zohoId ?? "NULL", code ?? "NULL", eventType);
                    }
                });

                // Return 200 OK immediately
                return Ok(new { success = true, message = "Webhook received", event_type = eventType });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Zoho HealthEntity webhook");
               
                return Ok(new { success = false, message = "Error processing webhook" });
            }
        }
    }

    public class UploadClinicSchedulesBulkRequest
    {
        public List<int> DoctorWorkingDayTimeIds { get; set; } = new List<int>();
    }
}

// ─────────────────────────────────────────────────────────────────────────────
// Patient Booking sync controller  (CustomModule12)
// ─────────────────────────────────────────────────────────────────────────────
namespace SalamTech.API.Controllers
{
    [ApiController]
    [Route("api/v1")]
    [Produces("application/json")]
    public class ZohoPatientBookingController : ControllerBase
    {
        private readonly IZohoPatientBookingService _bookingService;
        private readonly ILogger<ZohoPatientBookingController> _logger;
        private readonly IZohoClinicScheduleService _scheduleService;
        private readonly IRepository<PatientAppointment> _appointmentRepository;
        private readonly IRepository<DoctorWorkingDayTime> _scheduleRepository;

        public ZohoPatientBookingController(
            IZohoPatientBookingService bookingService,
            ILogger<ZohoPatientBookingController> logger,
            IZohoClinicScheduleService scheduleService,
            IRepository<PatientAppointment> appointmentRepository,
            IRepository<DoctorWorkingDayTime> scheduleRepository)
        {
            _bookingService = bookingService;
            _logger = logger;
            _scheduleService = scheduleService;
            _appointmentRepository = appointmentRepository;
            _scheduleRepository = scheduleRepository;
        }

        /// <summary>
        /// Generates appointment slots for a schedule and pushes them to Zoho Appointment_Slots module.
        /// Called from Zoho Kiosk via Webhook.
        /// </summary>
        [HttpPost("generate-appointment-slots")]
        [AllowAnonymous]
        public async Task<IActionResult> GenerateAppointmentSlots([FromBody] GenerateSlotsRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.PatientBookingId))
                return BadRequest(new { success = false, message = "patientBookingId is required" });

            try
            {
                _logger.LogInformation("Generating slots for patient booking {PatientBookingId}", request.PatientBookingId);
                var scheduleId = await _scheduleService.GetScheduleIdByPatientBookingAsync(request.PatientBookingId);
                if (string.IsNullOrEmpty(scheduleId))
                    return BadRequest(new { success = false, message = "No schedule linked to this patient booking" });

                var slots = await _scheduleService.GenerateAndPushAppointmentSlotsAsync(scheduleId);
                return Ok(new { success = true, scheduleId, count = slots.Count, slots });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating slots for patient booking {PatientBookingId}", request.PatientBookingId);
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>
        /// Returns appointment slot times for a schedule WITHOUT saving to Zoho.
        /// Called from Zoho Client Script to populate the Appointment_Slot picklist.
        /// </summary>
        [HttpPost("get-slots-by-schedule")]
        [AllowAnonymous]
        public async Task<IActionResult> GetSlotsBySchedule([FromBody] GetSlotsByScheduleRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.ScheduleId))
                return BadRequest(new { success = false, message = "scheduleId is required" });

            try
            {
                var schedule = await _scheduleService.GetScheduleByIdAsync(request.ScheduleId);
                if (schedule == null)
                    return NotFound(new { success = false, message = "Schedule not found" });

                if (!schedule.DateFrom.HasValue || !schedule.DateTo.HasValue)
                    return BadRequest(new { success = false, message = "Schedule missing DateFrom or DateTo" });

                var maxPatients = schedule.MaxNumberOfPatients ?? 1;
                if (maxPatients <= 0) maxPatients = 1;

                var dateFrom = schedule.DateFrom.Value;
                var dateTo   = schedule.DateTo.Value;
                var totalMinutes = (dateTo - dateFrom).TotalMinutes;
                var slotDuration = totalMinutes / maxPatients;

                var slots = new List<string>();
                for (int i = 0; i < maxPatients; i++)
                {
                    var slotTime = dateFrom.AddMinutes(i * slotDuration);
                    slots.Add(slotTime.ToString("hh:mm tt"));
                }

                // Filter out already-booked slots for this schedule
                var localSchedule = await _scheduleRepository
                    .Where(s => s.ZohoScheduleId == request.ScheduleId)
                    .FirstOrDefaultAsync();

                if (localSchedule != null)
                {
                    var bookedSlots = await _appointmentRepository
                        .Where(a => a.DoctorWorkingDayTimeId == localSchedule.Id
                                 && !a.IsCancel
                                 && a.AppointmentSlot != null)
                        .Select(a => a.AppointmentSlot)
                        .ToListAsync();

                    slots = slots.Where(s => !bookedSlots.Contains(s)).ToList();
                }

                return Ok(slots);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting slots for schedule {ScheduleId}", request.ScheduleId);
                return StatusCode(500, new { success = false, message = ex.Message });
            }
        }

        /// <summary>Push Upcoming appointments to Zoho CustomModule12.</summary>
        [HttpPost("sync-upcoming-appointments")]
        public async Task<IActionResult> SyncUpcoming([FromQuery] int skip = 0, [FromQuery] int take = 200)
        {
            if (take <= 0) return BadRequest(new { Error = "take must be > 0" });
            var (synced, failed) = await _bookingService.SyncUpcomingAppointmentsAsync(skip, take);
            return Ok(new { Status = "Upcoming", Skip = skip, Take = take, Synced = synced, Failed = failed });
        }

        /// <summary>Push Completed appointments to Zoho CustomModule12.</summary>
        [HttpPost("sync-completed-appointments")]
        public async Task<IActionResult> SyncCompleted([FromQuery] int skip = 0, [FromQuery] int take = 200)
        {
            if (take <= 0) return BadRequest(new { Error = "take must be > 0" });
            var (synced, failed) = await _bookingService.SyncCompletedAppointmentsAsync(skip, take);
            return Ok(new { Status = "Complete", Skip = skip, Take = take, Synced = synced, Failed = failed });
        }

        /// <summary>Push Cancelled appointments to Zoho CustomModule12.</summary>
        [HttpPost("sync-cancelled-appointments")]
        public async Task<IActionResult> SyncCancelled([FromQuery] int skip = 0, [FromQuery] int take = 200)
        {
            if (take <= 0) return BadRequest(new { Error = "take must be > 0" });
            var (synced, failed) = await _bookingService.SyncCancelledAppointmentsAsync(skip, take);
            return Ok(new { Status = "Cancel", Skip = skip, Take = take, Synced = synced, Failed = failed });
        }

        /// <summary>
        /// Fetch a single Patient Booking from Zoho CustomModule12 by Zoho record ID and upsert into the local DB.
        /// Match priority: Code → ZohoId. Creates if not found, updates if found.
        /// </summary>
        [HttpPost("upsert-appointment-by-zoho-id")]
        public async Task<IActionResult> UpsertAppointmentByZohoId([FromForm]string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return BadRequest(new { Error = "zohoId is required" });

            var action = await _bookingService.UpsertAppointmentFromZohoByIdAsync(zohoId.Trim());

            if (action == "SKIPPED")
                return NotFound(new { Error = $"No booking found in Zoho CRM with id: {zohoId}" });

            if (action == "FAILED")
                return StatusCode(500, new { Error = "Failed to upsert appointment — check logs" });

            return Ok(new { Action = action, ZohoId = zohoId });
        }

        /// <summary>
        /// Pull Patient Booking records from Zoho CustomModule12 and create/update local PatientAppointment rows.
        /// Resolves Patient (Accounts), Doctor (CustomModule22), Clinic (CustomModule6), Schedule (CustomModule7).
        /// </summary>
        [HttpPost("import-appointments")]
        public async Task<IActionResult> ImportAppointments([FromQuery] int skip = 0, [FromQuery] int take = 200)
        {
            if (take <= 0) return BadRequest(new { Error = "take must be > 0" });
            var (created, updated, failed) = await _bookingService.ImportAppointmentsFromZohoAsync(skip, take);
            return Ok(new { Skip = skip, Take = take, Created = created, Updated = updated, Failed = failed });
        }

        /// <summary>
        /// Push all appointment types to Zoho CustomModule12.
        /// skip/take apply independently to each type (Upcoming, Complete, Cancel).
        /// </summary>
        [HttpPost("sync-all-appointments")]
        public async Task<IActionResult> SyncAll([FromQuery] int skip = 0, [FromQuery] int take = 200)
        {
            if (take <= 0) return BadRequest(new { Error = "take must be > 0" });
            var (upcomingSynced, upcomingFailed)   = await _bookingService.SyncUpcomingAppointmentsAsync(skip, take);
            var (completedSynced, completedFailed) = await _bookingService.SyncCompletedAppointmentsAsync(skip, take);
            var (cancelledSynced, cancelledFailed) = await _bookingService.SyncCancelledAppointmentsAsync(skip, take);
            return Ok(new
            {
                Skip  = skip,
                Take  = take,
                Upcoming  = new { Synced = upcomingSynced,  Failed = upcomingFailed },
                Completed = new { Synced = completedSynced, Failed = completedFailed },
                Cancelled = new { Synced = cancelledSynced, Failed = cancelledFailed },
                TotalSynced = upcomingSynced + completedSynced + cancelledSynced,
                TotalFailed = upcomingFailed + completedFailed + cancelledFailed,
            });
        }

        /// <summary>
        /// Fetches a Patient Booking from Zoho by ZohoId, resolves all lookups (Patient, Clinic, Doctor, Schedule),
        /// parses AppointmentDate from Schedule DateFrom + Appointment_Slot1 time, and creates a new PatientAppointment in the local DB.
        /// </summary>
        [HttpPost("create-appointment-from-zoho")]
        public async Task<IActionResult> CreateAppointmentFromZoho([FromForm] string zohoId)
        {
            if (string.IsNullOrWhiteSpace(zohoId))
                return BadRequest(new { Error = "zohoId is required" });

            var action = await _bookingService.CreateAppointmentFromZohoAsync(zohoId.Trim());

            if (action == "SKIPPED")
                return NotFound(new { Error = $"No booking found in Zoho CRM with id: {zohoId}" });

            if (action == "FAILED")
                return StatusCode(500, new { Error = "Failed to create appointment — check logs" });

            return Ok(new { Action = action, ZohoId = zohoId });
        }
    }

    [ApiController]
    [Route("api/v1/zoho-qanda")]
    [Authorize]
    public class ZohoQandAController : ControllerBase
    {
        private readonly IZohoQandAService _qandAService;
        private readonly ILogger<ZohoQandAController> _logger;

        public ZohoQandAController(IZohoQandAService qandAService, ILogger<ZohoQandAController> logger)
        {
            _qandAService = qandAService;
            _logger = logger;
        }

        /// <summary>Push a single QandA record (question + doctor answer) to Zoho CustomModule15.</summary>
        [HttpPost("push-qanda")]
        public async Task<IActionResult> PushQandA([FromForm] int qandAId)
        {
            if (qandAId <= 0)
                return BadRequest(new { Error = "qandAId is required" });

            var result = await _qandAService.PushQandAByIdAsync(qandAId);

            if (!result.Success)
                return StatusCode(500, new { Error = result.Message });

            return Ok(new { Success = true, Message = result.Message, QandAId = qandAId });
        }
    }

    public class GenerateSlotsRequest
    {
        public string PatientBookingId { get; set; }
    }

    public class GetSlotsByScheduleRequest
    {
        public string ScheduleId { get; set; }
    }
}
