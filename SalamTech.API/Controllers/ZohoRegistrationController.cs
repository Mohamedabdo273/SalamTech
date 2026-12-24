using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using SalamTech.BLL.BaseReponse;
using SalamTech.BLL.Interfaces;
using SalamTech.DTO.ZohoCRM;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace SalamTech.API.Controllers
{
    public class ZohoRegistrationController : Controller
    {
        private readonly IZohoRegistrationService _zohoCrmService;
        private readonly ILogger<ZohoCrmController> _logger;
        private readonly IZohoProductService _zohoProductService;
        private readonly IZohoClinicScheduleService _zohoClinicScheduleService;
        private readonly IDoctorWebhookService _doctorWebhookService;

        public ZohoRegistrationController(
            IZohoRegistrationService zohoCrmService,
            ILogger<ZohoCrmController> logger,
            IZohoProductService zohoProductService,
            IZohoClinicScheduleService zohoClinicScheduleService,
            IDoctorWebhookService doctorWebhookService)
        {
            _zohoCrmService = zohoCrmService ?? throw new ArgumentNullException(nameof(zohoCrmService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this._zohoProductService = zohoProductService;
            _zohoClinicScheduleService = zohoClinicScheduleService ?? throw new ArgumentNullException(nameof(zohoClinicScheduleService));
            this._doctorWebhookService = doctorWebhookService;
        }


        [HttpGet("/registration-callback")]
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



        // ── Push Clinics (HealthEntity) → Zoho CustomModule6 ─────────────────────

        /// <summary>
        /// Sync clinics (HealthEntityTypeId=1) from local DB to Zoho CRM (CustomModule6).
        /// Duplicate check field: field1 (علامة مميزة — unique clinic code).
        /// </summary>
        [HttpPost("sync-clinics")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> SyncClinics(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50)
        {
            if (take <= 0)
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "take must be greater than zero",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("SyncClinics → Zoho CustomModule6. skip={Skip}, take={Take}", skip, take);
                var result = await _zohoCrmService.SyncClinicsToZohoAsync(skip, take);

                return new Response<object>
                {
                    Success     = result,
                    Message     = result ? "Clinics synced successfully" : "Some clinics failed to sync — check logs",
                    Data        = new { Success = result },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing clinics to Zoho CRM");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        // ── Push Schedules (DoctorWorkingDayTime) → Zoho CustomModule7 ───────────

        /// <summary>
        /// Sync schedules (DoctorWorkingDayTime, HealthEntityTypeId=1) from local DB to Zoho CRM (CustomModule7).
        /// Duplicate check field: Name (schedule Code).
        /// </summary>
        [HttpPost("sync-schedules")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> SyncSchedules(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50)
        {
            if (take <= 0)
                return BadRequest(new Response<object>
                {
                    Success = false,
                    Message = "take must be greater than zero",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation("SyncSchedules → Zoho CustomModule7. skip={Skip}, take={Take}", skip, take);
                var result = await _zohoCrmService.SyncSchedulesToZohoAsync(skip, take);

                return new Response<object>
                {
                    Success     = result,
                    Message     = result ? "Schedules synced successfully" : "Some schedules failed to sync — check logs",
                    Data        = new { Success = result },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing schedules to Zoho CRM");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Cleans duplicate schedules in Zoho CustomModule7 (records sharing the same Code).
        /// Keeps one copy per Code (linked in DB → most bookings → oldest), moves bookings (CustomModule12)
        /// from the other copies to it, then deletes the other copies.
        /// dryRun=true (default) only returns the report — call again with dryRun=false to really delete.
        /// </summary>
        [HttpPost("cleanup-duplicate-schedules")]
        [ProducesResponseType(typeof(Response<ZohoScheduleDuplicatesReportDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Response<ZohoScheduleDuplicatesReportDto>>> CleanupDuplicateSchedules([FromQuery] bool dryRun = true)
        {
            _logger.LogInformation("CleanupDuplicateSchedules — dryRun={DryRun}", dryRun);
            var report = await _zohoCrmService.CleanupDuplicateSchedulesAsync(dryRun);
            var ok = string.IsNullOrWhiteSpace(report.ErrorMessage) && report.Failed == 0;

            return new Response<ZohoScheduleDuplicatesReportDto>
            {
                Success = ok,
                Message = report.ErrorMessage
                          ?? (dryRun
                              ? $"Dry run: {report.DuplicateRecords} duplicate records in {report.DuplicateGroups} codes would be deleted"
                              : $"Deleted {report.Deleted}, failed {report.Failed}, bookings moved {report.BookingsRepointed}"),
                Data = report,
                MessageCode = ok ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError
            };
        }

        /// <summary>
        /// Deletes ALL schedules (CustomModule7) of one clinic from Zoho, by the clinic's Zoho id (CustomModule6).
        /// repush=true (default): then pushes the clinic's schedules again from the local DB (one clean copy each)
        /// and moves the clinic's bookings (CustomModule12) to the new schedules.
        /// dryRun=true (default) only returns the report — call again with dryRun=false to really delete.
        /// </summary>
        [HttpPost("delete-clinic-schedules")]
        [ProducesResponseType(typeof(Response<ZohoClinicSchedulesDeleteReportDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Response<ZohoClinicSchedulesDeleteReportDto>>> DeleteClinicSchedules(
            [FromQuery] string clinicZohoId,
            [FromQuery] bool dryRun = true,
            [FromQuery] bool repush = true)
        {
            if (string.IsNullOrWhiteSpace(clinicZohoId))
                return BadRequest(new Response<ZohoClinicSchedulesDeleteReportDto>
                {
                    Success = false,
                    Message = "clinicZohoId is required",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            _logger.LogInformation("DeleteClinicSchedules — clinic={Clinic}, dryRun={DryRun}, repush={Repush}", clinicZohoId, dryRun, repush);
            var report = await _zohoCrmService.DeleteClinicSchedulesFromZohoAsync(clinicZohoId.Trim(), dryRun, repush);
            var ok = string.IsNullOrWhiteSpace(report.ErrorMessage) && report.Failed == 0;

            return new Response<ZohoClinicSchedulesDeleteReportDto>
            {
                Success = ok,
                Message = report.ErrorMessage
                          ?? (dryRun
                              ? $"Dry run: {report.Found} schedules would be deleted ({report.BookingsLinked} bookings linked)"
                              : $"Deleted {report.Deleted}, failed {report.Failed}, re-pushed {report.Repushed}, bookings moved {report.BookingsRepointed}"),
                Data = report,
                MessageCode = ok ? StatusCodes.Status200OK : StatusCodes.Status500InternalServerError
            };
        }

        /// <summary>
        /// Pulls all schedules from Zoho CustomModule7 and creates/updates local
        /// DoctorWorkingDay + DoctorWorkingDayTime records.
        /// Match key: ZohoScheduleId (primary) → Code/Name (fallback).
        /// </summary>
        [HttpPost("import-schedules")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> ImportSchedules()
        {
            try
            {
                _logger.LogInformation("ImportSchedules ← Zoho CustomModule7");
                var count = await _zohoCrmService.ImportSchedulesFromZohoModule7Async();

                return new Response<object>
                {
                    Success     = true,
                    Message     = $"{count} schedule(s) imported/updated successfully",
                    Data        = new { Count = count },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing schedules from Zoho CRM");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
            }
        }

        /// <summary>
        /// Combined sync: pushes each clinic (HealthEntityTypeId=1) to CustomModule6,
        /// then immediately pushes all its DoctorWorkingDayTime records to CustomModule7.
        /// No need to call sync-clinics + sync-schedules separately.
        /// </summary>
        [HttpPost("sync-clinic-schedules")]
        public async Task<ActionResult<Response<object>>> SyncClinicSchedules(
            [FromQuery] int skip = 0,
            [FromQuery] int take = 50)
        {
            if (take <= 0)
                return BadRequest(new Response<object>
                {
                    Success     = false,
                    Message     = "take must be greater than 0",
                    MessageCode = StatusCodes.Status400BadRequest
                });

            try
            {
                _logger.LogInformation(
                    "SyncClinicSchedules → CustomModule6 + CustomModule7. skip={Skip}, take={Take}", skip, take);

                var result = await _zohoCrmService.SyncClinicsWithSchedulesToZohoAsync(skip, take);

                return new Response<object>
                {
                    Success     = result,
                    Message     = result
                        ? "Clinics and schedules synced successfully"
                        : "Some records failed to sync — check logs",
                    Data        = new { Success = result },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in SyncClinicSchedules");
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Success     = false,
                    Message     = ex.Message,
                    MessageCode = StatusCodes.Status500InternalServerError
                });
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
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoRegistrationDoctorDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoRegistrationDoctorDto>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<IEnumerable<ZohoRegistrationDoctorDto>>>> GetDoctors()
        {
            try
            {
                _logger.LogInformation("Fetching doctors from Zoho CRM");
                var doctors = await _zohoCrmService.GetDoctorsFromZohoAsync();
                return new Response<IEnumerable<ZohoRegistrationDoctorDto>>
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
                    new Response<IEnumerable<ZohoRegistrationDoctorDto>>
                    {
                        Success = false,
                        Message = "An error occurred while retrieving doctors: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }

        /// <summary>
        /// Get clinic registration from Zoho CRM (CustomModule6) by ZohoId
        /// </summary>
        /// <param name="zohoId">Zoho clinic registration record id</param>
        /// <returns>Clinic registration record(s) from Zoho CRM</returns>
        [HttpGet("clinics/registration/{zohoId}")]
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoClinicRegistrationDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoClinicRegistrationDto>>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<IEnumerable<ZohoClinicRegistrationDto>>>> GetClinicRegistrations(string zohoId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                {
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "ZohoId is required",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                _logger.LogInformation("Fetching clinic registration from Zoho CRM CustomModule6 with ZohoId: {ZohoId}", zohoId);
                var clinics = await _zohoCrmService.GetClinicRegistrationsFromZohoAsync(zohoId);

                if (clinics == null || !System.Linq.Enumerable.Any(clinics))
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = $"Clinic registration not found with ZohoId: {zohoId}",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<IEnumerable<ZohoClinicRegistrationDto>>
                {
                    Success = true,
                    Message = "Clinic registration retrieved successfully",
                    Data = clinics,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching clinic registration from Zoho CRM CustomModule6 by ZohoId: {ZohoId}", zohoId);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<IEnumerable<ZohoClinicRegistrationDto>>
                    {
                        Success = false,
                        Message = "An error occurred while retrieving clinic registration: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }

        /// <summary>
        /// Create local HealthEntity (clinic) from Zoho Clinic Registration (CustomModule6) by ZohoId.
        /// </summary>
        /// <param name="zohoId">Zoho clinic registration record id</param>
        /// <returns>Created or existing local HealthEntity id</returns>
        [HttpPost("clinics/registration/create-health-entity")]
        public async Task<ActionResult<Response<object>>> CreateHealthEntityFromClinicRegistration([FromForm] string zohoId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                {
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "ZohoId is required",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                var healthEntityId = await _zohoCrmService.CreateHealthEntityFromClinicRegistrationAsync(zohoId);
                if (!healthEntityId.HasValue)
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = "Could not create clinic. Missing clinic record or doctor mapping by NationalId.",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<object>
                {
                    Success = true,
                    Message = "HealthEntity created successfully from clinic registration",
                    Data = new { HealthEntityId = healthEntityId.Value, ZohoId = zohoId },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating HealthEntity from clinic registration ZohoId: {ZohoId}", zohoId);
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = "An error occurred while creating clinic from Zoho: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }

        /// <summary>
        /// Import doctor certificates from Zoho CustomModule5 and map them to local DoctorCertificate records.
        /// </summary>
        /// <returns>Import result with number of imported/updated records.</returns>
        /// <response code="200">Import completed successfully.</response>
        /// <response code="500">If there was an error during certificate import.</response>
        [HttpPost("certificates/import")]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<object>>> ImportDoctorCertificates([FromForm] string zohold)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohold))
                    return BadRequest(new { Success = false, Message = "zohoId is required" });

                _logger.LogInformation("Starting doctor certificates import from Zoho CustomModule5 for ZohoId {ZohoId}", zohold);
                var importedCount = await _zohoCrmService.ImportDoctorCertificatesFromZohoAsync(zohold);

                return new Response<object>
                {
                    Success = true,
                    Message = $"Doctor certificates import completed. Imported/Updated: {importedCount}",
                    Data = new { ImportedOrUpdatedCount = importedCount },
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing doctor certificates from Zoho CustomModule5");
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new Response<object>
                    {
                        Success = false,
                        Message = "An error occurred while importing doctor certificates: " + ex.Message,
                        MessageCode = StatusCodes.Status500InternalServerError
                    }
                );
            }
        }

        [HttpDelete("certificates/delete-all")]
        public async Task<IActionResult> DeleteAllCertificatesFromZoho()
        {
            try
            {
                var (deleted, failed) = await _zohoCrmService.DeleteAllCertificatesFromZohoAsync();
                return Ok(new
                {
                    Success = true,
                    Message = $"Deleted {deleted} records from CustomModule5. Failed: {failed}.",
                    Deleted = deleted,
                    Failed = failed
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting all certificates from Zoho CustomModule5");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }

        /// <summary>
        /// Get certificate record(s) from Zoho CustomModule5 by Zoho certificate Id.
        /// </summary>
        /// <param name="zohoId">Zoho certificate record id</param>
        /// <returns>Certificate record(s) from Zoho.</returns>
        /// <response code="200">Returns the certificate record(s).</response>
        /// <response code="404">If certificate is not found with the given ZohoId.</response>
        /// <response code="500">If there was an error during fetch.</response>
        [HttpGet("certificates/by-zoho-id/{zohoId}")]
        [ProducesResponseType(typeof(Response<IEnumerable<ZohoRegistrationCertificateDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<IEnumerable<ZohoRegistrationCertificateDto>>>> GetCertificateByZohoId([FromForm] string zohoId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                {
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "ZohoId is required",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                _logger.LogInformation("Fetching certificate from Zoho CustomModule5 with ZohoId: {ZohoId}", zohoId);
                var certificates = await _zohoCrmService.GetDoctorCertificatesFromZohoAsync(zohoId);

                if (certificates == null || !System.Linq.Enumerable.Any(certificates))
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = $"Certificate not found with ZohoId: {zohoId}",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<IEnumerable<ZohoRegistrationCertificateDto>>
                {
                    Success = true,
                    Message = "Certificate retrieved successfully",
                    Data = certificates,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching certificate from Zoho by ZohoId: {ZohoId}", zohoId);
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
        public async Task<ActionResult<Response<object>>> UpsertDoctor([FromBody] ZohoRegistrationDoctorDto doctor)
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
        /// Get doctor from Zoho CRM by Zoho Id
        /// </summary>
        /// <param name="zohoId">Zoho record id</param>
        /// <returns>Doctor information from Zoho</returns>
        /// <response code="200">Returns the doctor information</response>
        /// <response code="404">If doctor not found with the given ZohoId</response>
        /// <response code="500">If there was an error during fetch</response>
        [HttpGet("doctor/by-zoho-id/{zohoId}")]
        [ProducesResponseType(typeof(Response<ZohoRegistrationDoctorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoRegistrationDoctorDto>>> GetDoctorByZohoId(string zohoId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(zohoId))
                {
                    return BadRequest(new Response<object>
                    {
                        Success = false,
                        Message = "ZohoId is required",
                        MessageCode = StatusCodes.Status400BadRequest
                    });
                }

                _logger.LogInformation("Fetching doctor from Zoho with ZohoId: {ZohoId}", zohoId);
                var doctor = await _zohoCrmService.GetDoctorFromZohoByIdAsync(zohoId);

                if (doctor == null)
                {
                    return NotFound(new Response<object>
                    {
                        Success = false,
                        Message = $"Doctor not found with ZohoId: {zohoId}",
                        MessageCode = StatusCodes.Status404NotFound
                    });
                }

                return new Response<ZohoRegistrationDoctorDto>
                {
                    Success = true,
                    Message = "Doctor retrieved successfully",
                    Data = doctor,
                    MessageCode = StatusCodes.Status200OK
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching doctor from Zoho by ZohoId: {ZohoId}", zohoId);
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
        /// Get doctor from Zoho CRM by Mobile number
        /// </summary>
        /// <param name="mobile">Mobile number to search for</param>
        /// <returns>Doctor information from Zoho</returns>
        /// <response code="200">Returns the doctor information</response>
        /// <response code="404">If doctor not found with the given mobile</response>
        /// <response code="500">If there was an error during fetch</response>
        [HttpGet("doctor/by-mobile/{mobile}")]
        [ProducesResponseType(typeof(Response<ZohoRegistrationDoctorDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Response<ZohoRegistrationDoctorDto>>> GetDoctorByMobile(string mobile)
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

                return new Response<ZohoRegistrationDoctorDto>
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
        [HttpPost("DoctorRegisteration/doctor")]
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


                    try
                    {
                        bool success = false;

                        if (eventType == "CREATE")
                        {
                            _logger.LogInformation("Processing CREATE event for doctor. ZohoId: {ZohoId}, Mobile: {Mobile}", zohoId, mobile);
                            // CREATE webhook should still behave as upsert to avoid duplicate local records.
                            success = await _zohoCrmService.UpsertDoctorFromZohoAsync(zohoId, mobile);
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
                        // CREATE webhook should still behave as upsert to avoid duplicate local records.
                        success = await _zohoCrmService.UpsertDoctorFromZohoAsync(zohoId, mobile);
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
        // ===================== Doctor Image Upload =====================
        /// <summary>
        /// Upload all images for a specific doctor to Zoho Attachments.
        /// Fetches each image from Azure Blob and uploads via HTTPS multipart POST.
        /// Returns diagnostic details so you can see exactly which URLs succeeded or failed.
        /// </summary>
        [HttpPost("doctors/upload-images")]
        public async Task<IActionResult> UploadDoctorImages(
            [FromQuery] string doctorCode,
            [FromQuery] string zohoContactId)
        {
            if (string.IsNullOrWhiteSpace(doctorCode) || string.IsNullOrWhiteSpace(zohoContactId))
                return BadRequest(new { Success = false, Message = "doctorCode and zohoContactId are required" });

            try
            {
                var (uploaded, failed, details) = await _zohoCrmService.UploadDoctorImagesByCodeAsync(doctorCode, zohoContactId);
                return Ok(new
                {
                    Success = true,
                    Uploaded = uploaded,
                    Failed = failed,
                    Details = details
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading images for doctor {DoctorCode}", doctorCode);
                return StatusCode(500, new { Success = false, Message = ex.Message });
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
                                healthEntityId = await _zohoProductService.UpsertHealthEntityFromProductAsync(zohoId, code);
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
        [HttpGet("doctors/duplicates")]
        public async Task<ActionResult> GetZohoDuplicates()
        {
            try
            {
                var allDoctors = await _zohoCrmService.GetDoctorsLightAsync();
                if (allDoctors == null || !allDoctors.Any())
                    return Ok(new { TotalDuplicateGroups = 0, Groups = new List<object>() });

                var duplicates = allDoctors
                    .Where(d => !string.IsNullOrWhiteSpace(d.DoctorCode))
                    .GroupBy(d => d.DoctorCode.Trim())
                    .Where(g => g.Count() > 1)
                    .Select(g => new
                    {
                        Code    = g.Key,
                        Count   = g.Count(),
                        Records = g.Select(d => new
                        {
                            ZohoId   = d.Id,
                            FullName = d.FullName,
                            Phone    = d.Mobile ?? d.PhoneNumber,
                            Email    = d.Email,
                            Stage    = d.DoctorStage
                        }).ToList()
                    })
                    .OrderByDescending(g => g.Count)
                    .ToList();

                return Ok(new
                {
                    TotalRecords          = allDoctors.Count,
                    TotalDuplicateGroups  = duplicates.Count,
                    TotalDuplicateRecords = duplicates.Sum(g => g.Count),
                    Groups                = duplicates
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Zoho duplicates");
                return StatusCode(500, new { Success = false, Message = ex.Message });
            }
        }
    }


}

